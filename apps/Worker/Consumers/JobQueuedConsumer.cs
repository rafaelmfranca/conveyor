using Application.Abstractions;
using Application.DTOs;
using Application.Messages;
using Core.Enums;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Worker.Consumers;

public class JobQueuedConsumer(IJobService jobService, ILogger<JobQueuedConsumer> logger) : IConsumer<JobQueued>
{
    public async Task Consume(ConsumeContext<JobQueued> context)
    {
        var jobId = context.Message.JobId;
        var job = await jobService.GetByIdAsync(jobId, context.CancellationToken);

        if (job is null)
        {
            logger.LogWarning("Job {JobId} not found", jobId);
            return;
        }
        
        logger.LogInformation("Processing job {JobId} ({JobName}) of type {JobType}", job.Id, job.Name, job.Type);

        var startTime = DateTime.UtcNow;
        var updateRequest = new UpdateJobRequest(
            Status: JobStatus.Processing,
            StartedAt: startTime,
            AttemptCount: job.AttemptCount + 1);
        
        await jobService.UpdateAsync(job.Id, updateRequest, context.CancellationToken);
        
        // Simulate work
        var executionTime = TimeSpan.FromSeconds(new Random().Next(1, 4));
        await Task.Delay(executionTime, context.CancellationToken);
        
        // Simulate 80% success rate
        var success = new Random().NextDouble() < 0.8;

        if (success)
        {
            var duration = DateTime.UtcNow - startTime;
            updateRequest = new UpdateJobRequest(
                Status: JobStatus.Completed,
                CompletedAt: DateTime.UtcNow,
                ExecutionDuration: duration,
                LastError: null);
            
            logger.LogInformation("Job {JobId} completed successfully in {Duration}ms", job.Id, duration.TotalMilliseconds);
        }
        else
        {
            const string lastError = "Simulated failure for testing";
            
            if (job.AttemptCount >= job.MaxAttempts)
            {
                updateRequest = new UpdateJobRequest(
                    Status: JobStatus.Failed,
                    CompletedAt: DateTime.UtcNow,
                    ExecutionDuration: DateTime.UtcNow - startTime,
                    LastError: lastError);
                
                logger.LogWarning("Job {JobId} failed permanently after {Attempts} attempts", job.Id, job.AttemptCount);
            }
            else
            {
                updateRequest = new UpdateJobRequest(Status: JobStatus.Retrying, LastError: lastError);
                logger.LogWarning("Job {JobId} failed (attempt {Current}/{Max}), will retry", job.Id, job.AttemptCount, job.MaxAttempts);

                await jobService.UpdateAsync(job.Id, updateRequest, context.CancellationToken);
                throw new Exception($"Job {job.Id} failed, triggering retry"); // Throw to trigger MassTransit's retry policy
            }
        }
        
        await jobService.UpdateAsync(job.Id, updateRequest, context.CancellationToken);
    }
}
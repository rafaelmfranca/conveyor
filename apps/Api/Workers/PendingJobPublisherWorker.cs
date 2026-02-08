using Application.Abstractions;
using Application.DTOs;
using Application.Messages;
using Core.Enums;

namespace Api.Workers;

public class PendingJobPublisherWorker(
    IServiceProvider serviceProvider,
    ILogger<PendingJobPublisherWorker> logger) : BackgroundService
{
    private const int PollingIntervalSeconds = 5; // TODO: Worker section in app settings

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation($"{nameof(PendingJobPublisherWorker)} started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PublishPendingJobsAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error publishing pending jobs");
            }

            await Task.Delay(TimeSpan.FromSeconds(PollingIntervalSeconds), stoppingToken);
        }

        logger.LogInformation($"{nameof(PendingJobPublisherWorker)} stopped");
    }

    private async Task PublishPendingJobsAsync(CancellationToken ct)
    {
        using var scope = serviceProvider.CreateScope();
        var jobService = scope.ServiceProvider.GetRequiredService<IJobService>();
        var messagePublisher = scope.ServiceProvider.GetRequiredService<IMessagePublisher>();
        
        var pendingJobs = await jobService.GetAllByStatusAsync(JobStatus.Pending, ct);

        if (pendingJobs.Count == 0)
            return;

        logger.LogInformation("Publishing {Count} pending jobs", pendingJobs.Count);
        foreach (var job in pendingJobs)
        {
            try
            {
                await messagePublisher.PublishAsync(new JobQueued(job.Id), ct);
                await jobService.UpdateAsync(job.Id, new UpdateJobRequest(Status: JobStatus.Queued), ct);
                logger.LogInformation("Published job {JobId} ({JobName})", job.Id, job.Name);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to publish job {JobId}", job.Id);
            }
        }
    }
}
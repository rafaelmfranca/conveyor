using Application.DTOs;
using Core.Entities;

namespace Application.Extensions;

public static class JobExtensions
{
    extension(Job job)
    {
        public JobResponse ToJobResponse()
            => new(
                job.Id,
                job.Name,
                job.Type,
                job.Payload,
                job.Status,
                job.AttemptCount,
                job.MaxAttempts,
                job.LastError,
                job.CreatedAt,
                job.ScheduledFor,
                job.StartedAt,
                job.CompletedAt,
                job.ExecutionDuration
            );

        public Job ApplyUpdate(UpdateJobRequest request)
        {
            if (request.Status is not null) job.Status = request.Status.Value;
            if (request.StartedAt is not null) job.StartedAt = request.StartedAt;
            if (request.LastError is not null) job.LastError = request.LastError;
            if (request.CompletedAt is not null) job.CompletedAt = request.CompletedAt;
            if (request.AttemptCount is not null) job.AttemptCount = request.AttemptCount.Value;
            if (request.ExecutionDuration is not null) job.ExecutionDuration = request.ExecutionDuration;
            return job;
        }
    }
}
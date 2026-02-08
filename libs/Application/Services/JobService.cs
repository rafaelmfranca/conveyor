using System.Text.Json;
using Application.Abstractions;
using Application.DTOs;
using Application.Extensions;
using Core.Entities;
using Core.Enums;

namespace Application.Services;

public class JobService(IJobRepository repository) : IJobService
{
    public async Task<JobResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => (await repository.GetByIdAsync(id, ct))?.ToJobResponse();

    public async Task<IReadOnlyCollection<JobResponse>> GetAllAsync(CancellationToken ct = default)
        => (await repository.GetAllAsync(ct)).Select(j => j.ToJobResponse()).ToList();

    public async Task<IReadOnlyCollection<JobResponse>> GetAllByStatusAsync(
        JobStatus status,
        CancellationToken ct = default)
        => (await repository.GetAllByStatusAsync(status, ct)).Select(j => j.ToJobResponse()).ToList();

    public async Task UpdateAsync(Guid id, UpdateJobRequest request, CancellationToken ct = default)
    {
        var job = await repository.GetByIdAsync(id, ct) ?? throw new InvalidOperationException($"Job {id} not found");
        job.ApplyUpdate(request);

        await repository.UpdateAsync(job, ct);
        await repository.SaveChangesAsync(ct);
    }

    public async Task<JobResponse> CreateAsync(CreateJobRequest request, CancellationToken ct = default)
    {
        var job = new Job
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Type = request.Type,
            Payload = JsonSerializer.Serialize(request.Payload),
            Status = JobStatus.Pending,
            MaxAttempts = request.MaxAttempts,
            CreatedAt = DateTime.UtcNow,
            ScheduledFor = request.ScheduledFor,
            AttemptCount = 0
        };

        await repository.AddAsync(job, ct);
        await repository.SaveChangesAsync(ct);

        return job.ToJobResponse();
    }
}
using Application.DTOs;
using Core.Enums;

namespace Application.Abstractions;

public interface IJobService
{
    Task<JobResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyCollection<JobResponse>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyCollection<JobResponse>> GetAllByStatusAsync(JobStatus status, CancellationToken ct = default);

    Task UpdateAsync(Guid id, UpdateJobRequest request, CancellationToken ct = default);
    Task<JobResponse> CreateAsync(CreateJobRequest request, CancellationToken ct = default);
}
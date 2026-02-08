using Core.Entities;
using Core.Enums;

namespace Application.Abstractions;

public interface IJobRepository
{
    Task<Job?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyCollection<Job>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyCollection<Job>> GetAllByStatusAsync(JobStatus status, CancellationToken ct = default);

    Task AddAsync(Job job, CancellationToken ct = default);
    Task UpdateAsync(Job job, CancellationToken ct = default);

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
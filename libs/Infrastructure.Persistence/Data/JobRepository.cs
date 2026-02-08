using Application.Abstractions;
using Core.Entities;
using Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Data;

public class JobRepository(ConveyorDbContext context) : IJobRepository
{
    public async Task<Job?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await context.Jobs.FindAsync([id], ct);

    public async Task<IReadOnlyCollection<Job>> GetAllAsync(CancellationToken ct = default)
        => await context.Jobs.OrderByDescending(j => j.CreatedAt).ToListAsync(ct);

    public async Task<IReadOnlyCollection<Job>> GetAllByStatusAsync(JobStatus status, CancellationToken ct = default)
        => await context.Jobs
            .Where(j => j.Status == status)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync(ct);

    public async Task AddAsync(Job job, CancellationToken ct = default)
        => await context.Jobs.AddAsync(job, ct);

    public async Task UpdateAsync(Job job, CancellationToken ct = default)
    {
        context.Jobs.Update(job);
        await Task.CompletedTask;
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}
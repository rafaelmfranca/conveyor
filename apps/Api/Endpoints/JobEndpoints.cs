using Application.Abstractions;
using Application.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Api.Endpoints;

public static class JobEndpoints
{
    public static RouteGroupBuilder MapJobEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/", CreateJobAsync)
            .WithName("CreateJob");

        group.MapGet("/", GetAllJobsAsync)
            .WithName("GetAllJobs");

        group.MapGet("/{id:guid}", GetJobByIdAsync)
            .WithName("GetJob");

        return group;
    }

    private static async Task<Results<Ok<JobResponse>, NotFound>> GetJobByIdAsync(
        [FromServices] IJobService jobService,
        [FromRoute] Guid id,
        CancellationToken ct)
    {
        var job = await jobService.GetByIdAsync(id, ct);
        return job is null ? TypedResults.NotFound() : TypedResults.Ok(job);
    }

    private static async Task<Ok<IReadOnlyCollection<JobResponse>>> GetAllJobsAsync(
        [FromServices] IJobService jobService,
        CancellationToken ct)
        => TypedResults.Ok(await jobService.GetAllAsync(ct));

    private static async Task<Created<JobResponse>> CreateJobAsync(
        [FromServices] IJobService jobService,
        [FromBody] CreateJobRequest request,
        CancellationToken ct)
    {
        var job = await jobService.CreateAsync(request, ct);
        return TypedResults.Created($"/api/jobs/{job.Id}", job);
    }
}
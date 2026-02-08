using Core.Enums;

namespace Application.DTOs;

public record JobResponse(
    Guid Id,
    string Name,
    string Type,
    string Payload,
    JobStatus Status,
    int AttemptCount,
    int MaxAttempts,
    string? LastError,
    DateTime CreatedAt,
    DateTime? ScheduledFor,
    DateTime? StartedAt,
    DateTime? CompletedAt,
    TimeSpan? ExecutionDuration
);
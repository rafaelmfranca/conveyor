using Core.Enums;

namespace Application.DTOs;

public record UpdateJobRequest(
    JobStatus? Status = null,
    int? AttemptCount = null,
    string? LastError = null,
    DateTime? StartedAt = null,
    DateTime? CompletedAt = null,
    TimeSpan? ExecutionDuration = null);
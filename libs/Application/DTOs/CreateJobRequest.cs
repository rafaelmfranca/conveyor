namespace Application.DTOs;

public record CreateJobRequest(string Name, string Type, object Payload, DateTime? ScheduledFor, int MaxAttempts = 3);
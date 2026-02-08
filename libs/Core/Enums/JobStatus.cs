namespace Core.Enums;

public enum JobStatus
{
    Pending,      // Created, waiting to be queued
    Queued,       // Sent to message queue
    Processing,   // Worker picked it up
    Completed,    // Successfully finished
    Failed,       // Exceeded max attempts
    Retrying,     // Failed but will retry
    DeadLetter    // Moved to DLQ after all retries exhausted
}
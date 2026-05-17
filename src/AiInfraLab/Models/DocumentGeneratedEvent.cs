namespace AiInfraLab.Models;

public sealed record DocumentGeneratedEvent(
    string EventId,
    string DocumentId,
    string Topic,
    string Format,
    string StorageProvider,
    string Bucket,
    string ObjectName,
    string Status,
    DateTime CreatedAtUtc);

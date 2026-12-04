namespace Car.Evidence.Application;

/// <summary>An attachment as the screens see it. The stored (disk) name is never shown.</summary>
public sealed record AttachmentItem(
    Guid Id,
    Guid CarId,
    string FileName,
    string ContentType,
    long SizeBytes,
    string UploadedBy,
    DateTimeOffset UploadedAt);

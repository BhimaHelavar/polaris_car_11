namespace Car.Domain.Evidence;

/// <summary>A file attached to a CAR. The file itself lives in the private file store under <see cref="StoredName"/>.</summary>
public sealed class Attachment
{
    public Guid Id { get; init; }

    public Guid CarId { get; init; }

    /// <summary>The name the user uploaded, for display only. Never used as a path.</summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>The generated name on disk.</summary>
    public string StoredName { get; init; } = string.Empty;

    public string ContentType { get; init; } = string.Empty;

    public long SizeBytes { get; init; }

    public string UploadedBy { get; init; } = string.Empty;

    public DateTimeOffset UploadedAt { get; init; }
}

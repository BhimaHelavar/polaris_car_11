namespace Car.Evidence.Domain;

/// <summary>
/// A file attached to a CAR. The bytes live in the file store under <see cref="StoredName"/> (a GUID the
/// server chose); <see cref="FileName"/> is only the label shown to people and is never used as a path.
/// </summary>
public sealed class Attachment
{
    public Guid Id { get; init; }

    public Guid CarId { get; init; }

    /// <summary>The name the user gave the file. Display only.</summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>The GUID name on disk (32 hex digits, no extension).</summary>
    public string StoredName { get; init; } = string.Empty;

    /// <summary>Taken from the allow-list for the extension, never from the upload.</summary>
    public string ContentType { get; init; } = string.Empty;

    public long SizeBytes { get; init; }

    public string UploadedBy { get; init; } = string.Empty;

    public DateTimeOffset UploadedAt { get; init; }
}

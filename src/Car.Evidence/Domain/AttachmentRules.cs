using Car.Domain.Common;

namespace Car.Evidence.Domain;

/// <summary>What the file passed the rules as: a clean display name and the content type to serve it with.</summary>
public sealed record ValidatedFile(string FileName, string ContentType);

/// <summary>
/// The business rules for attachments, as pure code: which files are accepted, how big they may be,
/// and when a CAR no longer takes changes to its evidence.
/// </summary>
public static class AttachmentRules
{
    public const long MaxBytes = 5 * 1024 * 1024;

    private const int MaxNameLength = 150;

    private static readonly byte[] ZipSignature = [0x50, 0x4B, 0x03, 0x04];
    private static readonly byte[] JpegSignature = [0xFF, 0xD8, 0xFF];

    // The allow-list. An extension that is not here is refused. A null signature means plain text.
    private static readonly Dictionary<string, AllowedType> Allowed = new(StringComparer.OrdinalIgnoreCase)
    {
        [".pdf"] = new("application/pdf", [0x25, 0x50, 0x44, 0x46]),
        [".png"] = new("image/png", [0x89, 0x50, 0x4E, 0x47]),
        [".jpg"] = new("image/jpeg", JpegSignature),
        [".jpeg"] = new("image/jpeg", JpegSignature),
        [".docx"] = new("application/vnd.openxmlformats-officedocument.wordprocessingml.document", ZipSignature),
        [".xlsx"] = new("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", ZipSignature),
        [".txt"] = new("text/plain", null),
        [".csv"] = new("text/csv", null),
    };

    private static readonly char[] ForbiddenInName = ['/', (char)92, ':', '*', '?', '"', '<', '>', '|']; // (char)92 is the backslash

    public static IReadOnlyCollection<string> AllowedExtensions => Allowed.Keys;

    /// <summary>Evidence is frozen once the CAR is finished.</summary>
    public static bool IsLocked(CarStatus status) => status is CarStatus.Closed or CarStatus.Cancelled;

    /// <summary>
    /// Checks the name, the size, the type and that the content really looks like that type.
    /// Names with path parts such as <c>../x.pdf</c> are refused, not cleaned up.
    /// </summary>
    public static Result<ValidatedFile> Validate(string? fileName, ReadOnlySpan<byte> content)
    {
        if (string.IsNullOrWhiteSpace(fileName)
            || fileName.Length > MaxNameLength
            || fileName.IndexOfAny(ForbiddenInName) >= 0
            || fileName.Any(char.IsControl)
            || fileName.Contains("..", StringComparison.Ordinal))
        {
            return Result.Failure<ValidatedFile>(
                Error.Validation("evidence.bad_name", "The file name is not valid. Use a plain name without folders."));
        }

        var name = fileName.Trim();

        if (Path.GetFileNameWithoutExtension(name).Length == 0)
        {
            return Result.Failure<ValidatedFile>(
                Error.Validation("evidence.bad_name", "The file name is not valid. Use a plain name without folders."));
        }

        if (!Allowed.TryGetValue(Path.GetExtension(name), out var type))
        {
            return Result.Failure<ValidatedFile>(Error.Validation(
                "evidence.type_not_allowed",
                $"This file type is not allowed. Allowed: {string.Join(", ", Allowed.Keys.Order())}."));
        }

        if (content.Length == 0)
        {
            return Result.Failure<ValidatedFile>(Error.Validation("evidence.empty", "The file is empty."));
        }

        if (content.Length > MaxBytes)
        {
            return Result.Failure<ValidatedFile>(Error.Validation("evidence.too_large", "The file is larger than 5 MB."));
        }

        if (!type.Matches(content))
        {
            return Result.Failure<ValidatedFile>(
                Error.Validation("evidence.content_mismatch", "The file content does not match its extension."));
        }

        return Result.Success(new ValidatedFile(name, type.ContentType));
    }

    private sealed record AllowedType(string ContentType, byte[]? Signature)
    {
        public bool Matches(ReadOnlySpan<byte> content) =>
            Signature is null
                ? !content.Contains((byte)0)
                : content.StartsWith(Signature);
    }
}

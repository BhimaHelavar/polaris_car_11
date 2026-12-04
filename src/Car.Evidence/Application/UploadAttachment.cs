using Car.Application.Abstractions;
using Car.Application.Messaging;
using Car.Domain.Common;
using Car.Evidence.Domain;
using Microsoft.EntityFrameworkCore;

namespace Car.Evidence.Application;

public sealed record UploadAttachmentCommand(Guid CarId, string? FileName, Stream Content);

public sealed class UploadAttachmentHandler(
    IAppDbContext db,
    IFileStore files,
    ICurrentUser user,
    IActivityRecorder activity,
    TimeProvider clock) : ICommandHandler<UploadAttachmentCommand, AttachmentItem>
{
    public async Task<Result<AttachmentItem>> HandleAsync(
        UploadAttachmentCommand command,
        CancellationToken cancellationToken)
    {
        if (user.Id is null)
        {
            return Result.Failure<AttachmentItem>(Error.Forbidden("evidence.not_signed_in", "Sign in to attach files."));
        }

        var status = await db.Set<CarRequest>()
            .Where(c => c.Id == command.CarId)
            .Select(c => (CarStatus?)c.Status)
            .FirstOrDefaultAsync(cancellationToken);

        if (status is null)
        {
            return Result.Failure<AttachmentItem>(Error.NotFound("evidence.car_not_found", "That CAR does not exist."));
        }

        if (AttachmentRules.IsLocked(status.Value))
        {
            return Result.Failure<AttachmentItem>(
                Error.Conflict("evidence.car_locked", "This CAR is closed or cancelled, so files can no longer be added."));
        }

        var bytes = await ReadAtMostAsync(command.Content, AttachmentRules.MaxBytes + 1, cancellationToken);

        var validated = AttachmentRules.Validate(command.FileName, bytes);
        if (validated.IsFailure)
        {
            return Result.Failure<AttachmentItem>(validated.Error!);
        }

        var attachment = new Attachment
        {
            Id = Guid.NewGuid(),
            CarId = command.CarId,
            FileName = validated.Value.FileName,
            StoredName = Guid.NewGuid().ToString("N"),
            ContentType = validated.Value.ContentType,
            SizeBytes = bytes.Length,
            UploadedBy = user.Id,
            UploadedAt = clock.GetUtcNow(),
        };

        await using (var stream = new MemoryStream(bytes, writable: false))
        {
            await files.SaveAsync(attachment.StoredName, stream, cancellationToken);
        }

        db.Set<Attachment>().Add(attachment);
        activity.Record(new ActivityEntry(command.CarId, "AttachmentAdded", "Attachment", null, attachment.FileName));

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            // Do not leave an orphan file behind when the row could not be saved.
            await files.DeleteAsync(attachment.StoredName, CancellationToken.None);
            throw;
        }

        return Result.Success(ListAttachmentsHandler.ToItem(attachment));
    }

    /// <summary>Reads up to <paramref name="limit"/> bytes, so an oversize upload is never fully buffered.</summary>
    private static async Task<byte[]> ReadAtMostAsync(Stream source, long limit, CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        var chunk = new byte[81920];

        while (buffer.Length < limit)
        {
            var wanted = (int)Math.Min(chunk.Length, limit - buffer.Length);
            var read = await source.ReadAsync(chunk.AsMemory(0, wanted), cancellationToken);
            if (read == 0)
            {
                break;
            }

            buffer.Write(chunk, 0, read);
        }

        return buffer.ToArray();
    }
}

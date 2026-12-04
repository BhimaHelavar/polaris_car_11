using Car.Application.Abstractions;
using Car.Application.Messaging;
using Car.Domain.Common;
using Car.Evidence.Domain;
using Microsoft.EntityFrameworkCore;

namespace Car.Evidence.Application;

public sealed record GetAttachmentFileQuery(Guid AttachmentId);

/// <summary>The bytes to send back. The caller owns <see cref="Content"/> and must dispose it.</summary>
public sealed record AttachmentFile(Stream Content, string FileName, string ContentType);

public sealed class GetAttachmentFileHandler(IAppDbContext db, IFileStore files)
    : ICommandHandler<GetAttachmentFileQuery, AttachmentFile>
{
    public async Task<Result<AttachmentFile>> HandleAsync(
        GetAttachmentFileQuery query,
        CancellationToken cancellationToken)
    {
        var attachment = await db.Set<Attachment>()
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == query.AttachmentId, cancellationToken);

        if (attachment is null)
        {
            return Result.Failure<AttachmentFile>(
                Error.NotFound("evidence.attachment_not_found", "That file does not exist."));
        }

        // Reading stays open on Closed and Cancelled CARs: only adding and removing are locked.
        var content = await files.OpenReadAsync(attachment.StoredName, cancellationToken);
        if (content is null)
        {
            return Result.Failure<AttachmentFile>(
                Error.NotFound("evidence.file_missing", "The file is no longer in storage."));
        }

        return Result.Success(new AttachmentFile(content, attachment.FileName, attachment.ContentType));
    }
}

using Car.Application.Abstractions;
using Car.Application.Messaging;
using Car.Domain.Common;
using Car.Domain.Security;
using Car.Evidence.Domain;
using Microsoft.EntityFrameworkCore;

namespace Car.Evidence.Application;

public sealed record RemoveAttachmentCommand(Guid AttachmentId);

public sealed class RemoveAttachmentHandler(
    IAppDbContext db,
    IFileStore files,
    ICurrentUser user,
    IActivityRecorder activity) : ICommandHandler<RemoveAttachmentCommand, AttachmentItem>
{
    public async Task<Result<AttachmentItem>> HandleAsync(
        RemoveAttachmentCommand command,
        CancellationToken cancellationToken)
    {
        if (user.Id is null)
        {
            return Result.Failure<AttachmentItem>(Error.Forbidden("evidence.not_signed_in", "Sign in to remove files."));
        }

        var attachment = await db.Set<Attachment>().FirstOrDefaultAsync(a => a.Id == command.AttachmentId, cancellationToken);
        if (attachment is null)
        {
            return Result.Failure<AttachmentItem>(Error.NotFound("evidence.attachment_not_found", "That file does not exist."));
        }

        // The person who added a file may remove it; so may an Owner or an Approver.
        var allowed = attachment.UploadedBy == user.Id || user.IsInRole(Roles.Owner) || user.IsInRole(Roles.Approver);
        if (!allowed)
        {
            return Result.Failure<AttachmentItem>(
                Error.Forbidden("evidence.not_allowed", "Only the person who added this file, or an owner, can remove it."));
        }

        var status = await db.Set<CarRequest>()
            .Where(c => c.Id == attachment.CarId)
            .Select(c => (CarStatus?)c.Status)
            .FirstOrDefaultAsync(cancellationToken);

        if (status is { } current && AttachmentRules.IsLocked(current))
        {
            return Result.Failure<AttachmentItem>(
                Error.Conflict("evidence.car_locked", "This CAR is closed or cancelled, so files can no longer be removed."));
        }

        db.Set<Attachment>().Remove(attachment);
        activity.Record(new ActivityEntry(attachment.CarId, "AttachmentRemoved", "Attachment", attachment.FileName, null));
        await db.SaveChangesAsync(cancellationToken);

        // The row and the history entry are already saved. A file that cannot be deleted now is only
        // an unreachable leftover (nothing points to it), so it must not turn the removal into a failure.
        try
        {
            await files.DeleteAsync(attachment.StoredName, CancellationToken.None);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }

        return Result.Success(ListAttachmentsHandler.ToItem(attachment));
    }
}

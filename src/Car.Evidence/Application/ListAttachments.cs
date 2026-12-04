using Car.Application.Abstractions;
using Car.Application.Messaging;
using Car.Domain.Common;
using Car.Evidence.Domain;
using Microsoft.EntityFrameworkCore;

namespace Car.Evidence.Application;

public sealed record ListAttachmentsQuery(Guid CarId);

public sealed class ListAttachmentsHandler(IAppDbContext db)
    : ICommandHandler<ListAttachmentsQuery, IReadOnlyList<AttachmentItem>>
{
    public async Task<Result<IReadOnlyList<AttachmentItem>>> HandleAsync(
        ListAttachmentsQuery query,
        CancellationToken cancellationToken)
    {
        var carExists = await db.Set<CarRequest>().AnyAsync(c => c.Id == query.CarId, cancellationToken);
        if (!carExists)
        {
            return Result.Failure<IReadOnlyList<AttachmentItem>>(
                Error.NotFound("evidence.car_not_found", "That CAR does not exist."));
        }

        var rows = await db.Set<Attachment>()
            .AsNoTracking()
            .Where(a => a.CarId == query.CarId)
            .OrderBy(a => a.UploadedAt)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<AttachmentItem>>(rows.Select(ToItem).ToList());
    }

    internal static AttachmentItem ToItem(Attachment a) =>
        new(a.Id, a.CarId, a.FileName, a.ContentType, a.SizeBytes, a.UploadedBy, a.UploadedAt);
}

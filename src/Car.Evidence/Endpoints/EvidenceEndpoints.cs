using Car.Application.Messaging;
using Car.Evidence.Application;
using Car.Evidence.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Routing;

namespace Car.Evidence.Endpoints;

internal static class EvidenceEndpoints
{
    // The body may be a little over the file limit (multipart framing); the use case enforces the exact limit.
    private const long MaxRequestBytes = AttachmentRules.MaxBytes + (64 * 1024);

    public static void Map(RouteGroupBuilder api)
    {
        api.MapPost(
                "/cars/{carId:guid}/attachments",
                async (
                    Guid carId,
                    IFormFile file,
                    ICommandHandler<UploadAttachmentCommand, AttachmentItem> handler,
                    CancellationToken cancellationToken) =>
                {
                    await using var content = file.OpenReadStream();
                    var result = await handler.HandleAsync(
                        new UploadAttachmentCommand(carId, file.FileName, content),
                        cancellationToken);
                    return result.ToHttpResult(item => Results.Created($"/api/v1/attachments/{item.Id}/file", item));
                })
            .DisableAntiforgery() // the session cookie is SameSite=Strict, which blocks cross-site posts
            .WithMetadata(new RequestSizeLimitMetadata(MaxRequestBytes))
            .WithTags("Evidence");

        api.MapGet(
                "/cars/{carId:guid}/attachments",
                async (
                    Guid carId,
                    ICommandHandler<ListAttachmentsQuery, IReadOnlyList<AttachmentItem>> handler,
                    CancellationToken cancellationToken) =>
                {
                    var result = await handler.HandleAsync(new ListAttachmentsQuery(carId), cancellationToken);
                    return result.ToHttpResult(items => Results.Ok(items));
                })
            .WithTags("Evidence");

        // Bytes only ever leave through this route, never from a folder the web server publishes.
        // Always an attachment (never shown inline), so an uploaded file cannot run in the page.
        api.MapGet(
                "/attachments/{id:guid}/file",
                async (
                    Guid id,
                    ICommandHandler<GetAttachmentFileQuery, AttachmentFile> handler,
                    CancellationToken cancellationToken) =>
                {
                    var result = await handler.HandleAsync(new GetAttachmentFileQuery(id), cancellationToken);
                    return result.ToHttpResult(file =>
                        Results.File(file.Content, file.ContentType, fileDownloadName: file.FileName));
                })
            .WithTags("Evidence");

        api.MapDelete(
                "/attachments/{id:guid}",
                async (
                    Guid id,
                    ICommandHandler<RemoveAttachmentCommand, AttachmentItem> handler,
                    CancellationToken cancellationToken) =>
                {
                    var result = await handler.HandleAsync(new RemoveAttachmentCommand(id), cancellationToken);
                    return result.ToHttpResult(_ => Results.NoContent());
                })
            .WithTags("Evidence");
    }

    private sealed class RequestSizeLimitMetadata(long maxRequestBodySize) : IRequestSizeLimitMetadata
    {
        public long? MaxRequestBodySize { get; } = maxRequestBodySize;
    }
}

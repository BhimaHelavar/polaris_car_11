using Car.Domain.Common;
using Microsoft.AspNetCore.Http;

namespace Car.Evidence.Endpoints;

/// <summary>
/// Turns a use case result into an HTTP response. Same RFC 9457 shape as the rest of the API
/// (Car.Web owns the shared version, which this project cannot reference).
/// </summary>
internal static class EvidenceHttp
{
    public static IResult ToHttpResult<T>(this Result<T> result, Func<T, IResult> onSuccess) =>
        result.IsSuccess ? onSuccess(result.Value) : ToProblem(result.Error!);

    private static IResult ToProblem(Error error) =>
        Results.Problem(
            title: error.Code,
            detail: error.Message,
            statusCode: error.Type switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError,
            });
}

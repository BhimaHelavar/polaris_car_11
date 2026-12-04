using Car.SharedKernel.Results;

namespace Car.SharedKernel.Tests;

public class ResultTests
{
    [Fact]
    public void Success_has_value_and_no_error()
    {
        var result = Result.Success(42);

        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
        Assert.Null(result.Error);
    }

    [Fact]
    public void Failure_has_error_and_refuses_value()
    {
        var result = Result.Failure<int>(Error.Conflict("car.stale", "Changed by someone else."));

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Conflict, result.Error!.Type);
        Assert.Throws<InvalidOperationException>(() => result.Value);
    }

    [Theory]
    [InlineData(ErrorType.Validation, 400)]
    [InlineData(ErrorType.Forbidden, 403)]
    [InlineData(ErrorType.NotFound, 404)]
    [InlineData(ErrorType.Conflict, 409)]
    public void Error_maps_to_the_expected_http_status(ErrorType type, int expectedStatus)
    {
        var problem = new Error("x", "y", type).ToProblem();

        var status = (problem as Microsoft.AspNetCore.Http.IStatusCodeHttpResult)?.StatusCode;
        Assert.Equal(expectedStatus, status);
    }
}

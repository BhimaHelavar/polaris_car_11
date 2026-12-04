using Car.Domain.Common;

namespace Car.Domain.Tests;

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
}

namespace Car.SharedKernel.Results;

public enum ErrorType
{
    Validation,
    Forbidden,
    NotFound,
    Conflict,
}

/// <summary>A business failure that is expected and can be shown to the user.</summary>
public sealed record Error(string Code, string Message, ErrorType Type)
{
    public static Error Validation(string code, string message) => new(code, message, ErrorType.Validation);

    public static Error Forbidden(string code, string message) => new(code, message, ErrorType.Forbidden);

    public static Error NotFound(string code, string message) => new(code, message, ErrorType.NotFound);

    public static Error Conflict(string code, string message) => new(code, message, ErrorType.Conflict);
}

namespace Car.SharedKernel.Abstractions;

/// <summary>Small argument checks that keep constructors short and failures clear.</summary>
public static class Guard
{
    public static string NotNullOrWhiteSpace(string? value, string paramName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, paramName);
        return value;
    }

    public static T NotNull<T>(T? value, string paramName)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(value, paramName);
        return value;
    }
}

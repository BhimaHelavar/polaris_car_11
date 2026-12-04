namespace Car.Evidence.Application;

/// <summary>
/// Where attachment bytes are kept. The adapter must keep them in a private place that the web server
/// never serves directly. Keys are server-made GUID names, never names given by a user.
/// </summary>
public interface IFileStore
{
    Task SaveAsync(string storedName, Stream content, CancellationToken cancellationToken);

    /// <summary>Opens the file for reading, or returns null when it is not there.</summary>
    Task<Stream?> OpenReadAsync(string storedName, CancellationToken cancellationToken);

    /// <summary>Removes the file. Does nothing when it is already gone.</summary>
    Task DeleteAsync(string storedName, CancellationToken cancellationToken);
}

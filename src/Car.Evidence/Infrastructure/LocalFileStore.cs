using Car.Evidence.Application;

namespace Car.Evidence.Infrastructure;

/// <summary>
/// Keeps attachments in one private folder on disk. Only 32-digit GUID names are accepted as keys,
/// so a name such as <c>../x</c> can never reach outside the folder.
/// </summary>
public sealed class LocalFileStore : IFileStore
{
    private readonly string _root;

    public LocalFileStore(string root)
    {
        _root = Path.GetFullPath(root);
        Directory.CreateDirectory(_root);
    }

    public async Task SaveAsync(string storedName, Stream content, CancellationToken cancellationToken)
    {
        // CreateNew: a stored file is never overwritten.
        await using var file = new FileStream(
            PathFor(storedName), FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
        await content.CopyToAsync(file, cancellationToken);
    }

    public Task<Stream?> OpenReadAsync(string storedName, CancellationToken cancellationToken)
    {
        var path = PathFor(storedName);
        Stream? stream = File.Exists(path)
            ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true)
            : null;
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string storedName, CancellationToken cancellationToken)
    {
        File.Delete(PathFor(storedName));
        return Task.CompletedTask;
    }

    private string PathFor(string storedName)
    {
        if (storedName.Length != 32 || !Guid.TryParseExact(storedName, "N", out _))
        {
            throw new ArgumentException("A stored file name must be a 32-digit GUID.", nameof(storedName));
        }

        return Path.Combine(_root, storedName);
    }
}

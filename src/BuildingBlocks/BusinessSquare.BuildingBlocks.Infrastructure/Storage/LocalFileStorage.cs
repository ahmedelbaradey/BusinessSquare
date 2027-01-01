using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace BusinessSquare.BuildingBlocks.Infrastructure.Storage;

/// <summary>Stores files on the server's disk. Suitable for one API instance; replace with object storage before scaling out.</summary>
public sealed class LocalFileStorage(IConfiguration configuration, IHostEnvironment environment) : IFileStorage
{
    private readonly string _root = Path.GetFullPath(
        configuration["Storage:LocalPath"] ?? "storage", environment.ContentRootPath);

    public async Task SaveAsync(string key, Stream content, CancellationToken ct)
    {
        var path = Resolve(key);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
            await content.CopyToAsync(file, ct);
        }
        catch (Exception cause) when (IsStorageFailure(cause))
        {
            throw new ServiceUnavailableException(CommonErrorCodes.StorageUnavailable, cause);
        }
    }

    public Task<Stream?> OpenReadAsync(string key, CancellationToken ct)
    {
        var path = Resolve(key);
        try
        {
            return Task.FromResult<Stream?>(File.Exists(path) ? File.OpenRead(path) : null);
        }
        catch (Exception cause) when (IsStorageFailure(cause))
        {
            throw new ServiceUnavailableException(CommonErrorCodes.StorageUnavailable, cause);
        }
    }

    /// <summary>A full or read-only disk, a lost mount, or missing rights.</summary>
    private static bool IsStorageFailure(Exception exception) => exception is IOException or UnauthorizedAccessException;

    private string Resolve(string key)
    {
        var path = Path.GetFullPath(key, _root);
        return path.StartsWith(_root + Path.DirectorySeparatorChar, StringComparison.Ordinal)
            ? path
            : throw new InvalidOperationException("Storage key escapes the storage root.");
    }
}

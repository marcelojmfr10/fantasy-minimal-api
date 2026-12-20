using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace Fantasy.Api.Common.Storage;

public interface IFileStorage
{
    Task<string> SaveFileAsync(byte[] content, string extension, string containerName);
}

public class FileStorage(IConfiguration configuration) : IFileStorage
{
    public async Task<string> SaveFileAsync(byte[] content, string extension, string containerName)
    {
        var client = new BlobContainerClient(configuration.GetConnectionString("AzureStorage"), containerName);
        await client.CreateIfNotExistsAsync(PublicAccessType.Blob);
        var blob = client.GetBlobClient($"{Guid.NewGuid()}{extension}");

        using var stream = new MemoryStream(content);
        await blob.UploadAsync(stream);

        return blob.Uri.ToString();
    }
}

public static class FileStorageExtensions
{
    public static Task<string> SaveImageAsync(this IFileStorage storage, string base64, string containerName) =>
        storage.SaveFileAsync(Convert.FromBase64String(base64), ".jpg", containerName);
}


using StudyMind.Application.Abstractions.Storage;

namespace StudyMind.Infrastructure.Storage;

public class LocalDocumentStorage : IDocumentStorage
{
    private readonly string _storagePath;

    public LocalDocumentStorage()
    {
        _storagePath = Path.Combine(
            AppContext.BaseDirectory,
            "Storage",
            "Documents");

        Directory.CreateDirectory(_storagePath);
    }

    public async Task<string> SaveAsync(
        Stream fileStream,
        string fileName,
        CancellationToken cancellationToken)
    {
        string storageKey = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}";

        string fullPath = Path.Combine(_storagePath, storageKey);

        await using var fileStreamOutput = new FileStream(
            fullPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true);

        await fileStream.CopyToAsync(
            fileStreamOutput,
            cancellationToken);

        return storageKey;
    }

    public Task DeleteAsync(
        string storageKey,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        string fullPath = Path.Combine(_storagePath, storageKey);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }
}

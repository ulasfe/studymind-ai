
namespace StudyMind.Application.Abstractions.Storage;

public interface IDocumentStorage
{
    Task<string> SaveAsync(
        Stream fileStream,
        string fileName,
        CancellationToken cancellationToken);

    Task DeleteAsync(
        string storageKey,
        CancellationToken cancellationToken);
}

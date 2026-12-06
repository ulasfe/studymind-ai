
using StudyMind.Domain.Documents.Entities;

namespace StudyMind.Application.Abstractions.Persistence;

public interface IDocumentRepository
{
    Task<bool> ExistsByHashAsync(
        string sha256Hash,
        CancellationToken cancellationToken);

    Task AddAsync(
        Document document,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Document>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<Document?> GetByIdAsync(Guid id,
        CancellationToken cancellationToken);

        Task DeleteAsync(
    Document document,
    CancellationToken cancellationToken);
}

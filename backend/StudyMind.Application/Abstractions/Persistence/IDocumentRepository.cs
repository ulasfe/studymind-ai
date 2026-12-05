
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
}

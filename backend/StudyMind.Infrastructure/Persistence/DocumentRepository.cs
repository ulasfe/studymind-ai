using StudyMind.Application.Abstractions.Persistence;
using StudyMind.Domain.Documents.Entities;

namespace StudyMind.Infrastructure.Persistence;

public class DocumentRepository : IDocumentRepository
{
    public Task<bool> ExistsByHashAsync(
        string sha256Hash,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task AddAsync(
        Document document,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
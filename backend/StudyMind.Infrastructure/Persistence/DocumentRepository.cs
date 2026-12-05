
using Microsoft.EntityFrameworkCore;
using StudyMind.Application.Abstractions.Persistence;
using StudyMind.Domain.Documents.Entities;

namespace StudyMind.Infrastructure.Persistence;

public class DocumentRepository : IDocumentRepository
{
    private readonly StudyMindDbContext _dbContext;

    public DocumentRepository(StudyMindDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> ExistsByHashAsync(
        string sha256Hash,
        CancellationToken cancellationToken)
    {
        return _dbContext.Documents
            .AnyAsync(
                document => document.SHA256Hash == sha256Hash, // Use the SHA256Hash property for comparison and block duplicate uploads
                cancellationToken);
    }

    public async Task AddAsync(
        Document document,
        CancellationToken cancellationToken)
    {
        await _dbContext.Documents.AddAsync(
            document,
            cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}

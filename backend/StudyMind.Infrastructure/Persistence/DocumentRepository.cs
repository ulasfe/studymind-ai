
using Microsoft.EntityFrameworkCore;
using StudyMind.Application.Abstractions.Persistence;
using StudyMind.Domain.Documents.Entities;
using StudyMind.Infrastructure.Persistence;
namespace StudyMind.Infrastructure.Persistence;

public class DocumentRepository : IDocumentRepository
{
    private readonly StudyMindDbContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;

    public DocumentRepository(StudyMindDbContext dbContext, IUnitOfWork unitOfWork)
    {
        _dbContext = dbContext;
        _unitOfWork = unitOfWork;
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
    }

    public async Task<IReadOnlyList<Document>> GetAllAsync(
    CancellationToken cancellationToken)
    {
        return await _dbContext.Documents
            .AsNoTracking()
            .OrderByDescending(document => document.UploadedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Document?> GetByIdAsync(Guid id,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Documents
            .AsNoTracking()
            .FirstOrDefaultAsync(
                document => document.Id == id,
                cancellationToken);
    }

    public async Task DeleteAsync(
    Document document,
    CancellationToken cancellationToken)
    {
        _dbContext.Documents.Remove(document);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

}

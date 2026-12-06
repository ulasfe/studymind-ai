using StudyMind.Application.Abstractions.Persistence;
using StudyMind.Domain.Documents.Entities;
using Microsoft.EntityFrameworkCore;
using StudyMind.Domain.Documents.Enums;

namespace StudyMind.Infrastructure.Persistence;

public class DocumentProcessingJobRepository
    : IDocumentProcessingJobRepository
{
    private readonly StudyMindDbContext _dbContext;

    public DocumentProcessingJobRepository(
        StudyMindDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(
        DocumentProcessingJob job,
        CancellationToken cancellationToken)
    {
        await _dbContext.DocumentProcessingJobs.AddAsync(
            job,
            cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<DocumentProcessingJob?> GetNextPendingAsync(
    CancellationToken cancellationToken)
    {
        return await _dbContext.DocumentProcessingJobs
            .Where(job => job.Status == ProcessingJobStatus.Pending)
            .OrderBy(job => job.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
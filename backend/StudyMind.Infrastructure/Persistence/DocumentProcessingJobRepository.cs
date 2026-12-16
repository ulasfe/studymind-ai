using StudyMind.Application.Abstractions.Persistence;
using StudyMind.Domain.Documents.Entities;
using Microsoft.EntityFrameworkCore;
using StudyMind.Domain.Documents.Enums;
using Microsoft.EntityFrameworkCore.Storage;

namespace StudyMind.Infrastructure.Persistence;

public class DocumentProcessingJobRepository
    : IDocumentProcessingJobRepository
{
    private readonly StudyMindDbContext _dbContext;
    private readonly IUnitOfWork _unitOfWork;

    public DocumentProcessingJobRepository(
        StudyMindDbContext dbContext, IUnitOfWork unitOfWork)
    {
        _dbContext = dbContext;
        _unitOfWork = unitOfWork;
    }

    public async Task AddAsync(
        DocumentProcessingJob job,
        CancellationToken cancellationToken)
    {
        await _dbContext.DocumentProcessingJobs.AddAsync(
            job,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    } 

    public async Task<DocumentProcessingJob?> GetDocumentAsync(
        Guid documentId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.DocumentProcessingJobs
            .AsNoTracking()
            .FirstOrDefaultAsync(
                job => job.DocumentId == documentId,
                cancellationToken);
    }

    public async Task<DocumentProcessingJob?> ClaimNextPendingAsync(
    CancellationToken cancellationToken)
    {
        await using var transaction = 
            await _dbContext.Database.BeginTransactionAsync(
            cancellationToken);

        var connection = _dbContext.Database.GetDbConnection();

        await using var command = connection.CreateCommand();

        command.Transaction = transaction.GetDbTransaction();

        command.CommandText =  """
        SELECT "Id"
        FROM "DocumentProcessingJobs"
        WHERE "Status" = 'Pending'
        ORDER BY "CreatedAt"
        LIMIT 1
        FOR UPDATE SKIP LOCKED;
        """;

        var result = await command.ExecuteScalarAsync(cancellationToken);

        if (result is null || result is DBNull)
        {
            await transaction.RollbackAsync(cancellationToken);
            return null;
        }

        var jobId = (Guid)result;

        var nextPendingJob = await _dbContext.DocumentProcessingJobs
            .FirstAsync(job => job.Id == jobId, cancellationToken);

        var document = await _dbContext.Documents
            .FirstOrDefaultAsync(
            document => document.Id == nextPendingJob.DocumentId,
            cancellationToken);

        nextPendingJob?.StartProcessing();
        document?.MarkAsProcessing();

        if (document is null)
        {
            throw new InvalidOperationException(
                $"Document {nextPendingJob?.DocumentId} was not found.");
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return nextPendingJob;
    }
}
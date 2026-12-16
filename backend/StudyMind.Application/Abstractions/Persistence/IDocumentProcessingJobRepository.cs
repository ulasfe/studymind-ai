using StudyMind.Domain.Documents.Entities;

namespace StudyMind.Application.Abstractions.Persistence;

public interface IDocumentProcessingJobRepository
{
    Task AddAsync(
        DocumentProcessingJob job,
        CancellationToken cancellationToken);
    Task<DocumentProcessingJob?> ClaimNextPendingAsync(
        CancellationToken cancellationToken);

    Task<DocumentProcessingJob?> GetDocumentAsync(
        Guid documentId,
        CancellationToken cancellationToken);
}
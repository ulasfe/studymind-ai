using StudyMind.Domain.Documents.Enums;

namespace StudyMind.Domain.Documents.Entities;

public class DocumentProcessingJob
{
    public Guid Id { get; private set; }

    public Guid DocumentId { get; private set; }

    public ProcessingJobStatus Status { get; private set; }

    public int Attempts { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime? StartedAt { get; private set; }

    public DateTime? CompletedAt { get; private set; }

    public string? ErrorMessage { get; private set; }

    private DocumentProcessingJob()
    {
    }

    public DocumentProcessingJob(Guid documentId)
    {
        if (documentId == Guid.Empty)
        {
            throw new ArgumentException(
                "Document ID is required.");
        }

        Id = Guid.NewGuid();
        DocumentId = documentId;
        Status = ProcessingJobStatus.Pending;
        Attempts = 0;
        CreatedAt = DateTime.UtcNow;
    }
}
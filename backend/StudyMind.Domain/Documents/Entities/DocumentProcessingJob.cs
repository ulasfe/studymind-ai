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

    public void StartProcessing()
    {
        if (Status != ProcessingJobStatus.Pending)
        {
            throw new InvalidOperationException(
                "Only pending jobs can be started.");
        }

        Status = ProcessingJobStatus.Processing;
        Attempts++;
        StartedAt = DateTime.UtcNow;
        ErrorMessage = null;
    }

    public void MarkAsCompleted()
    {
        if (Status != ProcessingJobStatus.Processing)
        {
            throw new InvalidOperationException(
                "Only processing jobs can be completed.");
        }

        Status = ProcessingJobStatus.Completed;
        CompletedAt = DateTime.UtcNow;
        ErrorMessage = null;
    }

    public void MarkAsFailed(string errorMessage)
    {
        if (Status != ProcessingJobStatus.Processing)
        {
            throw new InvalidOperationException(
                "Only processing jobs can be marked as failed.");
        }

        if (string.IsNullOrWhiteSpace(errorMessage))
        {
            throw new ArgumentException(
                "An error message is required.",
                nameof(errorMessage));
        }

        Status = ProcessingJobStatus.Failed;
        CompletedAt = DateTime.UtcNow;
        ErrorMessage = errorMessage.Length > 2000
            ? errorMessage[..2000]
            : errorMessage;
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
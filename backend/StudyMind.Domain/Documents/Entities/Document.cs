
using StudyMind.Domain.Documents.Enums;

namespace StudyMind.Domain.Documents.Entities;

public class Document
{
    public Guid Id { get; private set; }

    public string FileName { get; private set; }

    public string ContentType { get; private set; }

    public long FileSize { get; private set; }

    public string SHA256Hash { get; private set; }

    public string StorageKey { get; private set; }

    public DocumentStatus Status { get; private set; }

    public DateTime UploadedAt { get; private set; }

    private Document()
    {
        // Required for object-relational mapping tools.
    }

    public Document(
        string fileName,
        string contentType,
        long fileSize,
        string sha256Hash,
        string storageKey)
    {
        Id = Guid.NewGuid();
        FileName = fileName;
        ContentType = contentType;
        FileSize = fileSize;
        SHA256Hash = sha256Hash;
        StorageKey = storageKey;
        Status = DocumentStatus.Uploaded;
        UploadedAt = DateTime.UtcNow;
    }

    public void MarkAsProcessing()
    {
        if (Status != DocumentStatus.Uploaded)
        {
            throw new InvalidOperationException(
                "Only uploaded documents can be processed.");
        }

        Status = DocumentStatus.Processing;
    }
    public void MarkAsProcessed()
    {
        Status = DocumentStatus.Processed;
    }

    public void MarkAsFailed()
    {
        Status = DocumentStatus.Failed;
    }
}

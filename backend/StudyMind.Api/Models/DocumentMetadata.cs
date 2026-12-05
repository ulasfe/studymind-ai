
namespace StudyMind.Api.Models;

public class DocumentMetadata
{
    public Guid Id { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public string SHA256Hash { get; set; } = string.Empty;

    public string StorageKey { get; set; } = string.Empty;

    public string Status { get; set; } = "Uploaded";

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}


namespace StudyMind.Application.Documents.Commands;

public sealed record UploadDocumentCommand(
    Stream FileStream,
    string FileName,
    string ContentType,
    long FileSize
);

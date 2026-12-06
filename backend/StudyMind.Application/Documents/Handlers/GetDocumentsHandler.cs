
using StudyMind.Application.Abstractions.Persistence;
using StudyMind.Application.Documents.DTOs;
using StudyMind.Application.Documents.Queries;

namespace StudyMind.Application.Documents.Handlers;

public sealed class GetDocumentsHandler
{
    private readonly IDocumentRepository _documentRepository;

    public GetDocumentsHandler(
        IDocumentRepository documentRepository)
    {
        _documentRepository = documentRepository;
    }

    public async Task<IReadOnlyList<DocumentDto>> HandleAsync(
        GetDocumentsQuery query,
        CancellationToken cancellationToken)
    {
        var documents = await _documentRepository.GetAllAsync(
            cancellationToken);

        return documents
            .Select(document => new DocumentDto(
                document.Id,
                document.FileName,
                document.ContentType,
                document.FileSize,
                document.Status,
                document.UploadedAt))
            .ToList();
    }
}

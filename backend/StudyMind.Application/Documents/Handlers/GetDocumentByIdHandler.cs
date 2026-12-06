using StudyMind.Application.Abstractions.Persistence;
using StudyMind.Application.Documents.DTOs;
using StudyMind.Application.Documents.Queries;

namespace StudyMind.Application.Documents.Handlers;

public sealed class GetDocumentByIdHandler
{
    private readonly IDocumentRepository _documentRepository;

    public GetDocumentByIdHandler(
        IDocumentRepository documentRepository)
    {
        _documentRepository = documentRepository;
    }

    public async Task<DocumentDto?> HandleAsync(
        GetDocumentByIdQuery query,
        CancellationToken cancellationToken)
    {
        var document = await _documentRepository.GetByIdAsync(
            query.Id,
            cancellationToken);

        if (document is null)
        {
            return null;
        }

        return new DocumentDto(
            document.Id,
            document.FileName,
            document.ContentType,
            document.FileSize,
            document.Status,
            document.UploadedAt);
    }
}
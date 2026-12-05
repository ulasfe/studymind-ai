
using StudyMind.Application.Abstractions.Persistence;
using StudyMind.Application.Abstractions.Security;
using StudyMind.Application.Abstractions.Storage;
using StudyMind.Application.Documents.Commands;
using StudyMind.Domain.Documents.Entities;

namespace StudyMind.Application.Documents.Handlers;

public sealed class UploadDocumentHandler
{
    private readonly IDocumentRepository _documentRepository;
    private readonly IDocumentStorage _documentStorage;
    private readonly IFileHashService _fileHashService;

    public UploadDocumentHandler(
        IDocumentRepository documentRepository,
        IDocumentStorage documentStorage,
        IFileHashService fileHashService)
    {
        _documentRepository = documentRepository;
        _documentStorage = documentStorage;
        _fileHashService = fileHashService;
    }

    public async Task<Guid> HandleAsync(
        UploadDocumentCommand command,
        CancellationToken cancellationToken)
    {
        string hash = await _fileHashService.CalculateSha256Async(
            command.FileStream,
            cancellationToken);

        bool alreadyExists =
            await _documentRepository.ExistsByHashAsync(
                hash,
                cancellationToken);

        if (alreadyExists)
        {
            throw new InvalidOperationException(
                "This document has already been uploaded.");
        }

        string storageKey = await _documentStorage.SaveAsync(
            command.FileStream,
            command.FileName,
            cancellationToken);

        try
        {
            var document = new Document(
                command.FileName,
                command.ContentType,
                command.FileSize,
                hash,
                storageKey);

            await _documentRepository.AddAsync(
                document,
                cancellationToken);

            return document.Id;
        }
        catch
        {
            try
            {
                await _documentStorage.DeleteAsync(
                    storageKey,
                    CancellationToken.None);
            }
            catch
            {
                // Cleanup failed. Production logging will be added later.
            }

            throw;
        }
    }
}

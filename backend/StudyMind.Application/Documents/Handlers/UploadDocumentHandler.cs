
using StudyMind.Application.Abstractions.Persistence;
using StudyMind.Application.Abstractions.Security;
using StudyMind.Application.Abstractions.Storage;
using StudyMind.Application.Documents.Commands;
using StudyMind.Domain.Documents.Entities;

namespace StudyMind.Application.Documents.Handlers;

public sealed class UploadDocumentHandler
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDocumentRepository _documentRepository;
    private readonly IDocumentStorage _documentStorage;
    private readonly IFileHashService _fileHashService;
    private readonly IDocumentProcessingJobRepository _jobRepository;

    public UploadDocumentHandler(
        IUnitOfWork unitOfWork,
        IDocumentRepository documentRepository,
        IDocumentStorage documentStorage,
        IFileHashService fileHashService,
        IDocumentProcessingJobRepository jobRepository)
    {
        _unitOfWork = unitOfWork;
        _documentRepository = documentRepository;
        _documentStorage = documentStorage;
        _fileHashService = fileHashService;
        _jobRepository = jobRepository;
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

            var job = new DocumentProcessingJob(document.Id);

            await _jobRepository.AddAsync(
                job,
                cancellationToken);
            
            await _unitOfWork.SaveChangesAsync(cancellationToken);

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

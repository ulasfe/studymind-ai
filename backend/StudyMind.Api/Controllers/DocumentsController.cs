
using Microsoft.AspNetCore.Mvc;
using StudyMind.Application.Documents.Commands;
using StudyMind.Application.Documents.Handlers;
using StudyMind.Application.Documents.Queries;

namespace StudyMind.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly UploadDocumentHandler _uploadDocumentHandler;
    private readonly GetDocumentsHandler _getDocumentsHandler;
    private readonly GetDocumentByIdHandler _getDocumentByIdHandler;
    
    public DocumentsController(
        UploadDocumentHandler uploadDocumentHandler,
        GetDocumentsHandler getDocumentsHandler,
        GetDocumentByIdHandler getDocumentByIdHandler)
    {
        _uploadDocumentHandler = uploadDocumentHandler;
        _getDocumentsHandler = getDocumentsHandler;
        _getDocumentByIdHandler = getDocumentByIdHandler;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var document = await _getDocumentByIdHandler.HandleAsync(
            new GetDocumentByIdQuery(id),
            cancellationToken);

        if (document is null)
        {
            return NotFound();
        }

        return Ok(document);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
    CancellationToken cancellationToken)
    {
        var documents = await _getDocumentsHandler.HandleAsync(
        new GetDocumentsQuery(),
        cancellationToken);

        return Ok(documents);
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(25 * 1024 * 1024)]
    public async Task<IActionResult> Upload(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest("Please provide a non-empty file.");
        }

        const long maxFileSize = 25 * 1024 * 1024;

        if (file.Length > maxFileSize)
        {
            return BadRequest("Maximum file size is 25 MB.");
        }

        string extension = Path.GetExtension(file.FileName)
            .ToLowerInvariant();

        var allowedTypes = new Dictionary<string, string>
        {
            [".pdf"] = "application/pdf",
            [".ppt"] = "application/vnd.ms-powerpoint",
            [".pptx"] = "application/vnd.openxmlformats-officedocument.presentationml.presentation"
        };

        if (!allowedTypes.TryGetValue(extension, out string? expectedContentType))
        {
            return BadRequest("Only PDF, PPT and PPTX files are supported.");
        }

        if (!string.Equals(
                file.ContentType,
                expectedContentType,
                StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest("The file content type does not match its extension.");
        }

        try
        {
            await using var fileStream = file.OpenReadStream();

            var command = new UploadDocumentCommand(
                fileStream,
                Path.GetFileName(file.FileName),
                file.ContentType,
                file.Length);

            Guid documentId = await _uploadDocumentHandler.HandleAsync(
                command,
                cancellationToken);

            return Ok(new
            {
                Id = documentId,
                FileName = Path.GetFileName(file.FileName),
                Message = "Document uploaded successfully."
            });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { Message = exception.Message });
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { Message = exception.Message });
        }
    }
}

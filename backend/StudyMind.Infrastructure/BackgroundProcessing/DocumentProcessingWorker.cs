using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using StudyMind.Application.Abstractions.Persistence;
using StudyMind.Infrastructure.Persistence;

namespace StudyMind.Infrastructure.BackgroundProcessing;

public sealed class DocumentProcessingWorker : BackgroundService
{
    private readonly ILogger<DocumentProcessingWorker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    private readonly IUnitOfWork _unitOfWork;
 
    public DocumentProcessingWorker(
        ILogger<DocumentProcessingWorker> logger,
        IServiceScopeFactory scopeFactory,
        IUnitOfWork unitOfWork)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _unitOfWork = unitOfWork;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Document processing worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();

            var jobRepository = scope.ServiceProvider
                .GetRequiredService<IDocumentProcessingJobRepository>();

            var job = await jobRepository.ClaimNextPendingAsync(
                stoppingToken);
            if (job is null)
            {
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
                continue;
            }

            var document = await jobRepository.GetDocumentAsync(job.DocumentId, stoppingToken);
            try
            {

                if (job is not null)
                {
                    _logger.LogInformation(
                       "Claimed processing job {JobId} for document {DocumentId}",
                        job.Id,
                        job.DocumentId);
                }
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                job.MarkAsFailed(exception.Message);
                document?.MarkAsFailed();

                await _unitOfWork.SaveChangesAsync(stoppingToken);
            }

            await Task.Delay(
                TimeSpan.FromSeconds(10),
                stoppingToken);
        }
    }
}
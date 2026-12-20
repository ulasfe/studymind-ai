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
        _logger.LogInformation("Document processing worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var jobRepository = scope.ServiceProvider
                    .GetRequiredService<IDocumentProcessingJobRepository>();

                var job = await jobRepository.ClaimNextPendingAsync(
                    stoppingToken);

                if (job is null)
                {
                    await Task.Delay(
                        TimeSpan.FromSeconds(10),
                        stoppingToken);

                    continue;
                }

                _logger.LogInformation(
                    "Claimed processing job {JobId} for document {DocumentId}",
                    job.Id,
                    job.DocumentId);

                // 6. maddede eklenecek:
                // await processingService.ProcessAsync(job.DocumentId, stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "The document processing worker encountered an error.");

                try
                {
                    await Task.Delay(
                        TimeSpan.FromSeconds(10),
                        stoppingToken);
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
            }
        }

        _logger.LogInformation("Document processing worker stopped.");
    }
}
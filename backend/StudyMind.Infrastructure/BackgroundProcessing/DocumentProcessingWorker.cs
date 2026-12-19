using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using StudyMind.Application.Abstractions.Persistence;

namespace StudyMind.Infrastructure.BackgroundProcessing;

public sealed class DocumentProcessingWorker : BackgroundService
{
    private readonly ILogger<DocumentProcessingWorker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public DocumentProcessingWorker(
        ILogger<DocumentProcessingWorker> logger,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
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
                return;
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
                _logger.LogError(
                    exception,
                    "An error occurred while checking processing jobs.");

                    job.MarkAsFailed(exception.Message);
                    document?.MarkAsFailed(exception.Message);

            }

            await Task.Delay(
                TimeSpan.FromSeconds(10),
                stoppingToken);
        }
    }
}
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace StudyMind.Infrastructure.BackgroundProcessing;

public sealed class DocumentProcessingWorker : BackgroundService
{
    private readonly ILogger<DocumentProcessingWorker> _logger;

    public DocumentProcessingWorker(
        ILogger<DocumentProcessingWorker> logger)
    {
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Document processing worker started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation(
                "Background worker is checking for jobs.");

            await Task.Delay(
                TimeSpan.FromSeconds(10),
                stoppingToken);
        }
    }
}
using StudyMind.Application.Abstractions.Persistence;
using StudyMind.Application.Abstractions.Storage;
using StudyMind.Application.Abstractions.Security;

using StudyMind.Infrastructure.Persistence;
using StudyMind.Infrastructure.Storage;
using StudyMind.Infrastructure.Security;
using StudyMind.Application.Documents.Handlers;
using StudyMind.Infrastructure.BackgroundProcessing;

using Microsoft.EntityFrameworkCore;
using Serilog;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog((_, loggerConfiguration) =>
    loggerConfiguration
        .MinimumLevel.Information()
        .MinimumLevel.Override("Microsoft.AspNetCore", Serilog.Events.LogEventLevel.Warning)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File(
            path: Path.Combine(
                builder.Environment.ContentRootPath,
                "logs",
                "studymind-.log"),
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: null,
            retainedFileTimeLimit: TimeSpan.FromDays(7),
            fileSizeLimitBytes: 10 * 1024 * 1024,
            rollOnFileSizeLimit: true,
            restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Warning,
            outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {SourceContext} {Message:lj}{NewLine}{Exception}"));


builder.Services.AddDbContext<StudyMindDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Register controllers
builder.Services.AddControllers();

// Register OpenAPI
builder.Services.AddOpenApi();

// Register application services
builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<IDocumentStorage, LocalDocumentStorage>();
builder.Services.AddScoped<IFileHashService, FileHashService>();
builder.Services.AddScoped<IDocumentProcessingJobRepository, DocumentProcessingJobRepository>();

builder.Services.AddScoped<UploadDocumentHandler>();
builder.Services.AddScoped<GetDocumentsHandler>();
builder.Services.AddScoped<GetDocumentByIdHandler>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddHostedService<DocumentProcessingWorker>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.InjectStylesheet("/swagger/custom.css");
    });
}

// Configure HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();
app.UseStaticFiles();
app.MapControllers();

app.Run();

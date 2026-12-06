using StudyMind.Application.Abstractions.Persistence;
using StudyMind.Application.Abstractions.Storage;
using StudyMind.Application.Abstractions.Security;

using StudyMind.Infrastructure.Persistence;
using StudyMind.Infrastructure.Storage;
using StudyMind.Infrastructure.Security;
using StudyMind.Application.Documents.Handlers;
using StudyMind.Infrastructure.BackgroundProcessing;

using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);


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
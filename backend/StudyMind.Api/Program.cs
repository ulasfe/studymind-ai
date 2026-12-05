using StudyMind.Application.Abstractions.Persistence;
using StudyMind.Application.Abstractions.Storage;
using StudyMind.Application.Abstractions.Security;

using StudyMind.Infrastructure.Persistence;
using StudyMind.Infrastructure.Storage;
using StudyMind.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);

// Register controllers
builder.Services.AddControllers();

// Register OpenAPI
builder.Services.AddOpenApi();

// Register application services
builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<IDocumentStorage, LocalDocumentStorage>();
builder.Services.AddScoped<IFileHashService, FileHashService>();

var app = builder.Build();

// Configure HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
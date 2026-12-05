
namespace StudyMind.Application.Abstractions.Security;

public interface IFileHashService
{
    Task<string> CalculateSha256Async(
        Stream fileStream,
        CancellationToken cancellationToken);
}

using System.Security.Cryptography;
using StudyMind.Application.Abstractions.Security;

namespace StudyMind.Infrastructure.Security;

public class FileHashService : IFileHashService
{
    public async Task<string> CalculateSha256Async(
        Stream fileStream,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(fileStream);

        if (!fileStream.CanRead)
        {
            throw new ArgumentException(
                "The stream must be readable.",
                nameof(fileStream));
        }

        // Remember the original stream position.
        long originalPosition = fileStream.CanSeek
            ? fileStream.Position
            : 0;

        try
        {
            byte[] hashBytes = await SHA256.HashDataAsync(
                fileStream,
                cancellationToken);

            return Convert.ToHexString(hashBytes);
        }
        finally
        {
            // Restore the position so another operation
            // can read the file from the beginning.
            if (fileStream.CanSeek)
            {
                fileStream.Position = originalPosition;
            }
        }
    }
}

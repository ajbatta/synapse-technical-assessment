using TechnicalAssessment.FileSystem.Enums;

namespace TechnicalAssessment.FileSystem.Services
{
    internal interface IFileService
    {
        event EventHandler<string>? FileCreated;

        List<string> GetUnprocessedFiles();
        Task<string?> TryReadFileAsync(string filePath, CancellationToken cancellationToken);
        void AddPrefixToFile(string filePath, ProcessedPrefixEnum prefix);
    }
}

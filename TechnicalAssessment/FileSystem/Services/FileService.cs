using Microsoft.Extensions.Options;
using TechnicalAssessment.FileSystem.Enums;
using TechnicalAssessment.FileSystem.Settings;

namespace TechnicalAssessment.FileSystem.Services
{
    internal class FileService : IFileService
    {
        private readonly ILogger<FileService> _logger;
        private readonly IOptions<FileSystemSettings> _options;
        private readonly FileSystemWatcher _watcher;


        public FileService(ILogger<FileService> logger, IOptions<FileSystemSettings> options)
        {
            _logger = logger;
            _options = options;
            _watcher = new(_options.Value.FileWatcherPath, _options.Value.FileWatcherFilter)
            {
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.CreationTime
            };
            _watcher.Created += OnFileCreated;
            _watcher.EnableRaisingEvents = true;
        }


        public event EventHandler<string>? FileCreated;


        /// <summary>
        /// Gets files that were not processed during previous service run.
        /// </summary>
        public List<string> GetUnprocessedFiles()
        {
            return Directory.GetFiles(_options.Value.FileWatcherPath, _options.Value.FileWatcherFilter)
                .Where(f => !f.StartsWith(ProcessedPrefixEnum.Completed.ToString()))
                .Where(f => !f.StartsWith(ProcessedPrefixEnum.Failed.ToString()))
                .ToList();
        }

        public async Task<string?> TryReadFileAsync(string filePath, CancellationToken cancellationToken)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    _logger.LogWarning("Empty file path provided");
                    return string.Empty;
                }

                if (File.Exists(filePath))
                    return await File.ReadAllTextAsync(filePath, cancellationToken);

                _logger.LogWarning("File {FilePath} doesn't exist", filePath);
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Operation cancelled -- Failed to read file {FilePath}", filePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to read file {FilePath}", filePath);
            }

            return string.Empty;
        }

        public void AddPrefixToFile(string filePath, ProcessedPrefixEnum prefix)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    _logger.LogWarning("Unable to add prefix to file {File} because it does not exist", filePath);
                    return;
                }

                string fileName = Path.GetFileName(filePath);

                if (fileName.StartsWith(prefix.ToString()))
                    return;

                string newFileName = prefix + "-" + fileName;
                string newFilePath = Path.Combine(Directory.GetParent(filePath)!.FullName, newFileName);

                File.Move(filePath, newFilePath);
                filePath = newFilePath;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to add prefix {Prefix} to file {File}", prefix, filePath);
            }
        }

        private void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            //Ignore processed files
            if (string.IsNullOrEmpty(e.Name) || IsPrefixExcluded(e.Name))
                return;

            FileCreated?.Invoke(this, e.FullPath);
        }

        /// <summary>
        /// Checks if a file or directory name starts with an excluded prefix that indicates the file has been processed.
        /// </summary>
        private static bool IsPrefixExcluded(string name)
        {
            // Add all prefixes to exclude here
            string[] excludedPrefixes = { "Completed", "InProgress", "Failed" };
            foreach (var prefix in excludedPrefixes)
            {
                if (name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }
    }
}

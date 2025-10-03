namespace TechnicalAssessment.FileSystem.Settings
{
    internal class FileSystemSettings
    {
        public string FileWatcherPath { get; init; } = AppDomain.CurrentDomain.BaseDirectory;
        public string FileWatcherFilter { get; set; } = "*.txt";
    }
}

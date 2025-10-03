using Newtonsoft.Json.Linq;
using TechnicalAssessment.Features.PhysicianNoteParser;
using TechnicalAssessment.Features.PhysicianNoteParser.Services;
using TechnicalAssessment.FileSystem.Enums;
using TechnicalAssessment.FileSystem.Services;

namespace TechnicalAssessment.Workers
{
    internal class PatientNoteWorker : BackgroundService
    {
        private readonly ILogger<PatientNoteWorker> _logger;
        private readonly IFileService _fileService;
        private readonly IParserMediator _parserMediator;
        private readonly IAlertApiService _alertApiService;
        private readonly IHostApplicationLifetime _lifetime;
        private CancellationToken _cancellationToken;

        public PatientNoteWorker(
            ILogger<PatientNoteWorker> logger, 
            IFileService fileService, 
            IParserMediator parserMediator, 
            IAlertApiService alertApiService, 
            IHostApplicationLifetime lifetime)
        {
            _logger = logger;
            _fileService = fileService;
            _parserMediator = parserMediator;
            _alertApiService = alertApiService;
            _lifetime = lifetime;

            _fileService.FileCreated += FileService_FileCreated;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                _cancellationToken = stoppingToken;
                List<string> unprocessedNotes = _fileService.GetUnprocessedFiles();

                foreach(string unprocessedNote in unprocessedNotes)
                {
                    await ProcessNoteAsync(unprocessedNote);
                }
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Exception occurred while processing physician notes");
                _lifetime.StopApplication();
            }
           
        }

        private async Task ProcessNoteAsync(string unprocessedNote)
        {
            try
            {
                if (_cancellationToken.IsCancellationRequested)
                    return;

                string? note = await _fileService.TryReadFileAsync(unprocessedNote, _cancellationToken);
                _fileService.AddPrefixToFile(unprocessedNote, ProcessedPrefixEnum.InProgress);

                if (string.IsNullOrEmpty(note))
                {
                    _fileService.AddPrefixToFile(unprocessedNote, ProcessedPrefixEnum.Failed);
                    _logger.LogWarning("Failed to read note {File}", unprocessedNote);
                    return;
                }

                JObject request = _parserMediator.Parse(note);
                HttpResponseMessage response = await _alertApiService.PostDrExtract(request, _cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    _fileService.AddPrefixToFile(unprocessedNote, ProcessedPrefixEnum.Completed);
                    _logger.LogInformation("Patient note {File} successfully processed", unprocessedNote);
                    return;
                }

                _fileService.AddPrefixToFile(unprocessedNote, ProcessedPrefixEnum.Failed);
                _logger.LogError("Failed to post request {@Request}", request);
                _logger.LogError("Failed to process note {File}", unprocessedNote);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process note {File}", unprocessedNote);

                try
                {
                    _fileService.AddPrefixToFile(unprocessedNote, ProcessedPrefixEnum.Failed);
                }
                catch (Exception fx)
                {
                    _logger.LogError(fx, "Failed to add prefix {Prefix} to note {File}", ProcessedPrefixEnum.Failed, unprocessedNote);
                }
            }
        }


        private void FileService_FileCreated(object? sender, string e)
        {
            _ = Task.Run(async() => await ProcessNoteAsync(e));
        }

     
    }
}

using Newtonsoft.Json.Linq;
using System.Net.Http.Json;
using TechnicalAssessment.Features.PhysicianNoteParser.Constants;
using TechnicalAssessment.Service.Constants;

namespace TechnicalAssessment.Features.PhysicianNoteParser.Services
{
    internal class AlertApiService(ILogger<AlertApiService> logger, IHttpClientFactory httpClientFactory) : IAlertApiService
    {
        private readonly ILogger<AlertApiService> _logger = logger;
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;

        public async Task<HttpResponseMessage> PostDrExtract(JObject request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Posting request {@Request} to {Endpoint}", request.ToString(), PhysicianNoteParserConstants.DrExtractUrlRoute);

            using HttpClient httpClient = _httpClientFactory.CreateClient(ServiceConstants.AlertApiHttpClientName);
            using HttpResponseMessage response = await httpClient.PostAsJsonAsync(PhysicianNoteParserConstants.DrExtractUrlRoute, request, cancellationToken);
            return response;
        }
    }
}

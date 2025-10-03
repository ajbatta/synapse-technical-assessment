using Newtonsoft.Json.Linq;

namespace TechnicalAssessment.Features.PhysicianNoteParser.Services
{
    internal interface IAlertApiService
    {
        Task<HttpResponseMessage> PostDrExtract(JObject request, CancellationToken cancellationToken);
    }
}
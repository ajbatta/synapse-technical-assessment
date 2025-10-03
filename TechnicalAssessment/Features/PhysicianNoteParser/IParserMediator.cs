using Newtonsoft.Json.Linq;

namespace TechnicalAssessment.Features.PhysicianNoteParser
{
    internal interface IParserMediator
    {
        JObject Parse(string note);
    }
}
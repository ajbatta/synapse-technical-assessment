using Newtonsoft.Json.Linq;

namespace TechnicalAssessment.Features.PhysicianNoteParser.Parsers
{
    internal interface INoteParser
    {
        void Parse(string note, JObject result);
    }
}

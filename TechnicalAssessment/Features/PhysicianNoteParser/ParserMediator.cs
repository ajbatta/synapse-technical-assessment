using Newtonsoft.Json.Linq;
using TechnicalAssessment.Features.PhysicianNoteParser.Parsers;

namespace TechnicalAssessment.Features.PhysicianNoteParser
{
    internal sealed class ParserMediator(IEnumerable<INoteParser> parsers) : IParserMediator
    {
        private readonly IEnumerable<INoteParser> _parsers = parsers;

        public JObject Parse(string note)
        {
            var request = new JObject();
            foreach (var parser in _parsers)
            {
                parser.Parse(note, request);
            }
            return request;
        }
    }
}

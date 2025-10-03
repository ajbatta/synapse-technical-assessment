using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;

namespace TechnicalAssessment.Features.PhysicianNoteParser.Parsers
{
    public sealed partial class OxygenParser : INoteParser
    {
        private static readonly Regex LiterFlowPattern = OxygenRegex();

        public void Parse(string note, JObject result)
        {
            if (string.IsNullOrWhiteSpace(note)) return;

            if (note.Contains("oxygen", StringComparison.OrdinalIgnoreCase))
            {
                result["device"] = "Oxygen Tank";

                var m = LiterFlowPattern.Match(note);
                if (m.Success) result["liters"] = m.Groups[1].Value + " L";

                bool hasSleep = note.Contains("sleep", StringComparison.OrdinalIgnoreCase);
                bool hasExertion = note.Contains("exertion", StringComparison.OrdinalIgnoreCase);
                if (hasSleep && hasExertion) result["usage"] = "sleep and exertion";
                else if (hasSleep) result["usage"] = "sleep";
                else if (hasExertion) result["usage"] = "exertion";
            }
        }

        [GeneratedRegex(@"(\d+(?:\.\d+)?)\s*L", RegexOptions.IgnoreCase | RegexOptions.Compiled, "en-US")]
        private static partial Regex OxygenRegex();
    }
}

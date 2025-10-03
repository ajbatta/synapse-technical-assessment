using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;

namespace TechnicalAssessment.Features.PhysicianNoteParser.Parsers
{
    public sealed partial class CpapParser : INoteParser
    {
        private static readonly Regex AhiPattern = AhiRegex();

        public void Parse(string note, JObject result)
        {
            if (string.IsNullOrWhiteSpace(note)) return;

            if (note.Contains("CPAP", StringComparison.OrdinalIgnoreCase))
            {
                result["device"] = "CPAP";

                if (note.Contains("full face", StringComparison.OrdinalIgnoreCase))
                {
                    result["mask_type"] = "full face";
                }

                if (note.Contains("humidifier", StringComparison.OrdinalIgnoreCase))
                {
                    result["add_ons"] = new JArray("humidifier");
                }

                var ahi = AhiPattern.Match(note);
                if (ahi.Success)
                {
                    result["qualifier"] = $"AHI > {ahi.Groups[1].Value}";
                }
            }
        }

        [GeneratedRegex(@"AHI\s*[:>]\s*(\d+)", RegexOptions.IgnoreCase | RegexOptions.Compiled, "en-US")]
        private static partial Regex AhiRegex();
    }
}

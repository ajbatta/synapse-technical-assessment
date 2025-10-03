using Newtonsoft.Json.Linq;

namespace TechnicalAssessment.Features.PhysicianNoteParser.Parsers
{
    internal class CommonParser : INoteParser
    {
        public void Parse(string note, JObject result)
        {
            if (string.IsNullOrWhiteSpace(note)) return;

            string? provider = ExtractProvider(note);

            if (!string.IsNullOrEmpty(provider)) 
                result["ordering_provider"] = provider;

            string? patientName = ExtractLineValue(note, "Patient Name:");

            if (!string.IsNullOrEmpty(patientName)) 
                result["patient_name"] = patientName;

            string? dob = ExtractLineValue(note, "DOB: ");

            if (!string.IsNullOrEmpty(dob)) 
                result["dob"] = dob;

            string? diagnosis = ExtractLineValue(note, "Diagnosis:");

            if (!string.IsNullOrEmpty(diagnosis)) 
                result["diagnosis"] = diagnosis;
        }

        private static string? ExtractProvider(string note)
        {
            string? explicitLine = ExtractLineValue(note, "Ordering Physician:");

            if (!string.IsNullOrEmpty(explicitLine)) 
                return explicitLine;

            int idx = note.IndexOf("Dr.", StringComparison.Ordinal);
            if (idx >= 0)
            {
                string tail = note.Substring(idx);
                tail = tail.Replace("Ordered by ", string.Empty).Trim();
                tail = tail.TrimEnd('.');
                return tail;
            }
            return null;
        }

        private static string? ExtractLineValue(string note, string label)
        {
            foreach (var line in note.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None))
            {
                var trimmedLine = line.Trim();

                if (trimmedLine.StartsWith(label, StringComparison.OrdinalIgnoreCase))
                    return trimmedLine.Substring(label.Length).Trim();

            }
            return null;
        }
    }
}

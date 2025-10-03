using FluentAssertions;
using Newtonsoft.Json.Linq;
using TechnicalAssessment.Features.PhysicianNoteParser.Parsers;

namespace TechnicalAssessment.Tests.FeaturesTests.PhysicianNoteParserTests;

public class CommonParserTests
{
    [Fact]
    public void Parse_ShouldPopulateCommonFields_WhenPresent()
    {
        var note = @"Patient Name: John Doe
            DOB: 01/02/1980
            Diagnosis: Obstructive Sleep Apnea
            Ordering Physician: Dr. Jane Smith";

        var result = new JObject();
        var parser = new CommonParser();

        parser.Parse(note, result);

        result["patient_name"]!.Value<string>().Should().Be("John Doe");
        result["dob"]!.Value<string>().Should().Be("01/02/1980");
        result["diagnosis"]!.Value<string>().Should().Be("Obstructive Sleep Apnea");
        result["ordering_provider"]!.Value<string>().Should().Be("Dr. Jane Smith");
    }

    [Fact]
    public void Parse_ShouldInferProvider_WhenContainsDr()
    {
        var note = @"Follow up visit. Ordered by Dr. Emily Clark.";
        var result = new JObject();
        var parser = new CommonParser();

        parser.Parse(note, result);

        result["ordering_provider"]!.Value<string>().Should().Be("Dr. Emily Clark");
    }
}
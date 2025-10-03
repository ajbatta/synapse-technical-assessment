using FluentAssertions;
using Newtonsoft.Json.Linq;
using TechnicalAssessment.Features.PhysicianNoteParser;
using TechnicalAssessment.Features.PhysicianNoteParser.Parsers;

namespace TechnicalAssessment.Tests.FeaturesTests.PhysicianNoteParserTests;

public class ParserMediatorTests
{
    [Fact]
    public void Parse_ShouldAggregateResults_FromAllParsers()
    {
        var note = @"Patient Name: John Doe
            DOB: 01/01/1970
            Diagnosis: Hypoxemia
            oxygen 2 L with exertion
            CPAP with full face and humidifier AHI > 12";

        var parsers = new INoteParser[] { new CommonParser(), new OxygenParser(), new CpapParser() };
        var mediator = new ParserMediator(parsers);

        JObject result = mediator.Parse(note);

        result["patient_name"]!.Value<string>().Should().Be("John Doe");
        result["dob"]!.Value<string>().Should().Be("01/01/1970");
        result["diagnosis"]!.Value<string>().Should().Be("Hypoxemia");
        result["device"]!.Value<string>().Should().BeOneOf("Oxygen Tank", "CPAP");
        result.ContainsKey("liters").Should().BeTrue();
    }
}



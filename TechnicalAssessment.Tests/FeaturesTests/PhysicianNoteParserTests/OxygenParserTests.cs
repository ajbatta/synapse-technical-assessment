using FluentAssertions;
using Newtonsoft.Json.Linq;
using TechnicalAssessment.Features.PhysicianNoteParser.Parsers;

namespace TechnicalAssessment.Tests.FeaturesTests.PhysicianNoteParserTests;

public class OxygenParserTests
{
    [Fact]
    public void Parse_ShouldSetDeviceAndLitersAndUsage_WhenOxygenMentioned()
    {
        var note = "Patient to use oxygen 2.5 L during sleep and exertion";
        var result = new JObject();
        var parser = new OxygenParser();

        parser.Parse(note, result);

        result["device"]!.Value<string>().Should().Be("Oxygen Tank");
        result["liters"]!.Value<string>().Should().Be("2.5 L");
        result["usage"]!.Value<string>().Should().Be("sleep and exertion");
    }

    [Fact]
    public void Parse_ShouldSetUsage_SleepOnly()
    {
        var note = "oxygen 1 L at sleep";
        var result = new JObject();
        var parser = new OxygenParser();

        parser.Parse(note, result);

        result["usage"]!.Value<string>().Should().Be("sleep");
    }

    [Fact]
    public void Parse_ShouldSetUsage_ExertionOnly()
    {
        var note = "oxygen 3 L with exertion";
        var result = new JObject();
        var parser = new OxygenParser();

        parser.Parse(note, result);

        result["usage"]!.Value<string>().Should().Be("exertion");
    }
}



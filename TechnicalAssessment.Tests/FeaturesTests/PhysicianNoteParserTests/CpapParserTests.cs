using FluentAssertions;
using Newtonsoft.Json.Linq;
using TechnicalAssessment.Features.PhysicianNoteParser.Parsers;

namespace TechnicalAssessment.Tests.FeaturesTests.PhysicianNoteParserTests;

public class CpapParserTests
{
    [Fact]
    public void Parse_ShouldSetDeviceAndMaskAndAddOns_AndAhi()
    {
        var note = @"Patient requires CPAP with full face mask and humidifier. AHI: 18";
        var result = new JObject();
        var parser = new CpapParser();

        parser.Parse(note, result);

        result["device"]!.Value<string>().Should().Be("CPAP");
        result["mask_type"]!.Value<string>().Should().Be("full face");
        result["add_ons"]!.ToObject<string[]>()!.Should().ContainSingle().Which.Should().Be("humidifier");
        result["qualifier"]!.Value<string>().Should().Be("AHI > 18");
    }

    [Fact]
    public void Parse_ShouldNotSetFields_WhenNoteDoesNotMentionCpap()
    {
        var note = "Patient uses oxygen at night";
        var result = new JObject();
        var parser = new CpapParser();

        parser.Parse(note, result);

        result.ContainsKey("device").Should().BeFalse();
    }
}



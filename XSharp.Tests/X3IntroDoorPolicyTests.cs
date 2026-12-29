using XSharp.Engine.Content;
using System.Text.Json;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X3IntroDoorPolicyTests
{
    [Theory]
    [InlineData("X3", 0, 6136, 679, true, "{}", true)]
    [InlineData("X3", 0, 6392, 679, true, "{}", true)]
    [InlineData("X3", 0, 6392, 679, false, "{}", false)]
    [InlineData("X3", 0, 6392, 679, true, "{\"Style\":\"Standard\"}", false)]
    [InlineData("X3", 0, 6136, 679, true, "{\"style\":\"Room\"}", false)]
    [InlineData("X3", 0, 6135, 679, true, "{}", false)]
    [InlineData("X3", 0, 6136, 680, true, "{}", false)]
    [InlineData("X3", 0, 6648, 375, true, "{}", false)]
    [InlineData("X3", 1, 2552, 1431, true, "{}", false)]
    [InlineData("X2", 0, 6136, 679, true, "{}", false)]
    public void TheCompatibilityRuleRequiresAnUnstyledSourceMarker(string game, int stage, int x, int y,
        bool native, string metadata, bool expected)
    {
        using var events = JsonDocument.Parse("""
            [
              {"type":0, "id":7, "subtype":0, "x":6136, "y":679},
              {"type":0, "id":7, "subtype":1, "x":6392, "y":679},
              {"type":0, "id":7, "subtype":136, "x":6648, "y":375},
              {"type":0, "id":7, "subtype":0, "x":2552, "y":1431}
            ]
            """);
        using var properties = JsonDocument.Parse(metadata);
        Assert.Equal(expected, LevelEntityLoader.UsesLegacyX3IntroPanel(Enum.Parse<OriginalGame>(game),
            stage, native, events.RootElement, new Vector(x, y), properties.RootElement));
    }
}

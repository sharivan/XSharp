using XSharp.Engine.Games;
using XSharp.LevelSandbox;
using Xunit;

namespace XSharp.Tests;

public sealed class SandboxArmorOptionsTests
{
    [Theory]
    [InlineData(null, ArmorParts.None)]
    [InlineData("none", ArmorParts.None)]
    [InlineData("all", ArmorParts.Helmet | ArmorParts.Body | ArmorParts.Arms | ArmorParts.Legs)]
    [InlineData("Legs, body", ArmorParts.Legs | ArmorParts.Body)]
    [InlineData("helmet,arms", ArmorParts.Helmet | ArmorParts.Arms)]
    public void ParsesNamedArmorParts(string? value, ArmorParts expected)
    {
        Assert.Equal(expected, SandboxArmorOptions.ParseParts(value));
    }

    [Theory]
    [InlineData("")]
    [InlineData("16")]
    [InlineData("legs,")]
    [InlineData("none,arms")]
    [InlineData("arms,boots")]
    public void RejectsInvalidArmorCombinations(string value)
    {
        Assert.Throws<ArgumentException>(() => SandboxArmorOptions.ParseParts(value));
    }
}

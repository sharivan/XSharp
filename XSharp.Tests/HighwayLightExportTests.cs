using System.IO.Compression;
using System.Text.Json;

using Xunit;

namespace XSharp.Tests;

public sealed class HighwayLightExportTests
{
    [X1RomFact]
    public void TheThreeIntroEntrancesInstallOneHighwayLightWithItsNativeScrollPositions()
    {
        using var level = Export(0);
        using var events = JsonDocument.Parse(level.GetEntry("events/native.json")!.Open());
        var placements = events.RootElement.EnumerateArray()
            .Where(e => e.GetProperty("type").GetInt32() == 1 && e.GetProperty("id").GetInt32() == 0x19)
            .Select(e => (e.GetProperty("x").GetInt32(), e.GetProperty("y").GetInt32()));
        Assert.Equal(new[] { (128, 368), (3688, 352), (6768, 368) }, placements);

        using var entities = JsonDocument.Parse(level.GetEntry("entities/entities.json")!.Open());
        var light = Assert.Single(entities.RootElement.EnumerateArray(),
            e => e.GetProperty("ClassName").GetString() == "env_highway_light");
        var properties = light.GetProperty("Properties");
        var origin = properties.GetProperty("origin");
        Assert.Equal("128", origin.GetProperty("x").GetString());
        Assert.Equal("368", origin.GetProperty("y").GetString());
        Assert.Equal("367 623 879 1135 1391 1647 1903 2159 2927 3439 3823 4079 4975 5487 5743 5999",
            properties.GetProperty("Anchors").GetString());
        Assert.False(properties.TryGetProperty("subid", out _));
    }

    [X1RomFact]
    public void TheSameEventInStageOneUsesADifferentController()
    {
        using var level = Export(1);
        using var events = JsonDocument.Parse(level.GetEntry("events/native.json")!.Open());
        Assert.Contains(events.RootElement.EnumerateArray(),
            e => e.GetProperty("type").GetInt32() == 1 && e.GetProperty("id").GetInt32() == 0x19);
        using var entities = JsonDocument.Parse(level.GetEntry("entities/entities.json")!.Open());
        Assert.DoesNotContain(entities.RootElement.EnumerateArray(),
            e => e.GetProperty("ClassName").GetString() == "env_highway_light");
    }

    private static ZipArchive Export(ushort stage)
    {
        var writer = new XSharp.Exporter.LevelWriter();
        writer.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!, stage);
        var stream = new MemoryStream();
        writer.Save(stream);
        stream.Position = 0;
        return new ZipArchive(stream);
    }
}

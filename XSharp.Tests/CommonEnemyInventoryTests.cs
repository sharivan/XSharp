using System.Text.Json;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public class CommonEnemyInventoryTests
{
    [Fact]
    public void EveryInventoriedActorResolvesToAConcreteEntityAndNamesAreUniquePerGame()
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "common-enemy-inventory.json")));
        var keys = new HashSet<(string, string)>();
        foreach (var entry in doc.RootElement.GetProperty("Entries").EnumerateArray())
        {
            Assert.True(keys.Add((entry.GetProperty("Game").GetString()!, entry.GetProperty("Name").GetString()!)));
            var type = Type.GetType(entry.GetProperty("Actor").GetString()!, throwOnError: true)!;
            Assert.True(typeof(Sprite).IsAssignableFrom(type));
            Assert.False(type.IsAbstract);
            Assert.NotNull(type.GetConstructor(Type.EmptyTypes));
        }
        Assert.True(keys.Count > 100);
    }

    [Fact]
    public void NativeConversionLedgerTracksEveryNewActorWithoutClaimingRuntimeParity()
    {
        using var inventory = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "common-enemy-inventory.json")));
        using var progress = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies", "conversion-progress.json")));
        var expected = inventory.RootElement.GetProperty("Entries").EnumerateArray()
            .Where(e => e.GetProperty("Status").GetString() is "functional approximation" or "excluded invalid identification")
            .Select(e => (e.GetProperty("Game").GetString(), e.GetProperty("Name").GetString())).Order().ToArray();
        var actual = progress.RootElement.GetProperty("Entries").EnumerateArray()
            .Select(e => (e.GetProperty("Game").GetString(), e.GetProperty("Name").GetString())).Order().ToArray();
        Assert.Equal(expected, actual);
        Assert.Equal(104, actual.Length);
        Assert.Equal(0, progress.RootElement.GetProperty("CompleteNativeConversions").GetInt32());
        foreach (var entry in progress.RootElement.GetProperty("Entries").EnumerateArray())
            Assert.Equal("not verified", entry.GetProperty("NativeRuntimeParity").GetString());
    }
}

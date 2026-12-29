using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void DopplerMapMarkerRequiresOnePlacementForEachOfTheEightPads()
    {
        var source = DopplerHubStage.Value.Entries["events/native.json"];
        var pads = JsonNode.Parse(source.GetRawText())!.AsArray()
            .Where(e => (int?)e!["type"] == 0 && (int?)e["id"] == 13)
            .Select(e => e!.DeepClone()).OrderByDescending(e => (int?)e["subtype"]).ToArray();
        Vector[] Read() => LevelEntityLoader.ReadDopplerPads(JsonSerializer.SerializeToElement(pads));
        Assert.Equal(8, pads.Length);
        Assert.Equal(new Vector[] { (584, 1186), (744, 1138), (1032, 1138), (1192, 1186),
            (664, 1298), (808, 1330), (968, 1330), (1112, 1298) }, Read());
        pads[0]["x"] = 888;
        Assert.Equal(new Vector(888, 1298), Read()[7]);
        pads[0]["subtype"] = 7;
        Assert.Empty(Read());
        pads[0]["subtype"] = 9;
        Assert.Empty(Read());
        pads[0]["type"] = 1;
        Assert.Empty(Read());
    }

    [Fact]
    public void DopplerMapMarkerCannotRunWithAllFortyEffectSlotsReserved()
    {
        PrepareDopplerHub();
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(7000+i, out _));
        var pads = LevelEntityLoader.ReadDopplerPads(DopplerHubStage.Value.Entries["events/native.json"]);
        DopplerHubPatch.PlaceNative(engine, (896, 1088), []);
        Assert.Empty(engine.Entities.OfType<DopplerHubPatch>());
        DopplerHubPatch.PlaceNative(engine, (896, 1088), pads);
        var marker = Assert.Single(engine.Entities.OfType<DopplerHubPatch>());
        marker.Spawn();
        Assert.False(marker.Spawning || marker.Alive);
        pool.Release(7003, (10.5, 15.25));
        marker.Spawn();
        Assert.True(marker.Spawning);
        Assert.Equal(0x1878, marker.CameraEventSlotAddress);
        Assert.Equal(203, marker.ControllerPriority);
        FinishSpawn(marker);
        Assert.Equal(new Vector(896.5, 1088.25), marker.Origin);
        TickRecoveryActor(marker);
        Assert.True(marker.MarkedToRemove);
        Assert.Equal(1, pool.FreeCount);
        Assert.Equal(0, marker.CameraEventSlotAddress);
    }
}

using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Firefly = XSharp.Enemies.X1.Hotarion;
using LightMask = XSharp.Enemies.X1.HotarionLightMask;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // The old mask had only transient graphics fields. Exclude the new fields
    // on the positional wire. In named streams give them unknown IDs so the
    // normal compatibility reader skips their complete framed payloads.
    private sealed class BeforeSharedHotarionScratch(Stream stream) : EngineBinarySerializer(stream)
    {
        public override void WriteValue(Type type, object value, bool acceptNonSerializable = false,
            bool ignoreItems = false, bool nullable = true)
        {
            if (!MemberMetadata && (type == typeof(EntityReference<LightMask>) ||
                type == typeof(X1HotarionWindowScratch))) return;
            base.WriteValue(type, value, acceptNonSerializable, ignoreItems, nullable);
        }

        public override void WriteString(string value, bool nullable = true)
        {
            if (MemberMetadata && value != null && (value.EndsWith("/lightMask", StringComparison.Ordinal) ||
                value.EndsWith("/<Scratch>k__BackingField", StringComparison.Ordinal)))
                value += ".unavailable";
            base.WriteString(value, nullable);
        }
    }

    private (Firefly First, Firefly Last, LightMask Mask) PrepareHotarionSave(bool reverse = false)
    {
        Prepare(typeof(Firefly));
        engine.Camera.SetOrigin((128, 128), false);
        Target().Origin = (128, 32);
        Firefly SpawnLight(bool east)
        {
            Firefly body = engine.Entities.Create<Firefly>(new
            {
                Origin = east ? new Vector(52, 110) : new Vector(223, 112)
            });
            body.Spawn();
            body.CreateResources();
            body.NotifySpawn();
            body.PostSpawn();
            return body;
        }
        var first = SpawnLight(!reverse);
        var last = SpawnLight(reverse);
        var mask = Assert.Single(engine.Entities.OfType<LightMask>());
        Assert.True(mask.Spawning);
        Assert.NotEqual(HotarionDigest(first.OriginalControl), HotarionDigest(last.OriginalControl));
        return (first, last, mask);
    }

    private byte[] WriteHotarionScene(bool named, bool legacy)
    {
        using var stream = new MemoryStream();
        using EngineBinarySerializer writer = legacy
            ? new BeforeSharedHotarionScratch(stream) : new EngineBinarySerializer(stream);
        if (named) writer.WriteSnapshotHeader();
        engine.Entities.Serialize(writer);
        writer.WriteInt(0x217037);
        return stream.ToArray();
    }

    private void LoadHotarionScene(byte[] snapshot, bool named, int skipped)
    {
        using var stream = new MemoryStream(snapshot);
        var warnings = new List<string>();
        using var reader = new EngineBinarySerializer(stream) { CompatibilityWarning = warnings.Add };
        Assert.Equal(named, reader.ReadSnapshotHeader());
        engine.Entities.Deserialize(reader);
        reader.Resolve();
        foreach (var listener in engine.Entities.OfType<IEntitySnapshotListener>()) listener.OnSnapshotRestored();
        Assert.Equal(skipped, warnings.Count);
        Assert.All(warnings, warning => Assert.EndsWith(".unavailable", warning));
        Assert.Equal(0x217037, reader.ReadInt());
        Assert.Equal(stream.Length, stream.Position);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void HotarionRestoresBothLanesFromBeforeSharedScratch(bool named, bool reverse)
    {
        var (first, last, mask) = PrepareHotarionSave(reverse);
        int firstIndex = first.Index, lastIndex = last.Index;
        string firstEdges = HotarionDigest(first.OriginalControl);
        string lastEdges = HotarionDigest(last.OriginalControl);
        // Old controllers rasterized into their own saved arrays.
        foreach (var body in new[] { first, last })
        {
            body.OriginalControl.Prepare(body.Origin);
            body.OriginalControl.Advance(128, 0, 0, 0);
        }
        var old = WriteHotarionScene(named, legacy: true);
        if (!named) Assert.Equal(old, WriteHotarionScene(false, legacy: false));
        LoadHotarionScene(old, named, named ? 3 : 0);

        first = Assert.IsType<Firefly>(engine.Entities[firstIndex]);
        last = Assert.IsType<Firefly>(engine.Entities[lastIndex]);
        var restoredMask = Assert.Single(engine.Entities.OfType<LightMask>());
        Assert.NotSame(mask, restoredMask);
        Assert.Equal(firstEdges, HotarionDigest(first.OriginalControl));
        Assert.Equal(lastEdges, HotarionDigest(last.OriginalControl));
        restoredMask.NotifySpawn();
        restoredMask.PostSpawn();
        StepHotarion(first);
        StepHotarion(last);
        Assert.Equal(lastEdges, HotarionDigest(first.OriginalControl));
        Assert.Equal(lastEdges, HotarionDigest(last.OriginalControl));
        Assert.NotNull(restoredMask.Scratch);
        Assert.Single(engine.Entities.OfType<LightMask>());
    }

    [Fact]
    public void HotarionPendingMaskKeepsItsActualLastWriterAfterRemovalAndNamedRestore()
    {
        var (first, last, mask) = PrepareHotarionSave();
        int survivor = first.Index;
        string lastEdges = HotarionDigest(last.OriginalControl);
        last.Kill();
        engine.spawnedEntities.Remove(last);
        engine.removedEntities.Remove(last);
        last.Cleanup();
        last.Alive = false;
        engine.Entities.Remove(last);
        var saved = WriteHotarionScene(true, legacy: false);
        LoadHotarionScene(saved, true, 0);
        var restored = Assert.Single(engine.Entities.OfType<LightMask>());
        Assert.NotSame(mask.Scratch, restored.Scratch);
        Assert.True(restored.Spawning);
        restored.NotifySpawn();
        restored.PostSpawn();
        first = Assert.IsType<Firefly>(engine.Entities[survivor]);
        StepHotarion(first);
        Assert.Equal(lastEdges, HotarionDigest(first.OriginalControl));
        first.Kill();
        restored.PreThink();
        restored.DoFrame();
        restored.PostThink();
        Assert.True(restored.MarkedToRemove);
    }

    [Fact]
    public void HotarionReacquiresOneMaskAfterItsSlotIsReusedAndAPlacementRespawns()
    {
        var (first, last, mask) = PrepareHotarionSave();
        mask.NotifySpawn();
        mask.PostSpawn();
        int freed = mask.Index;
        string lastEdges = HotarionDigest(last.OriginalControl);
        mask.Kill();
        engine.spawnedEntities.Remove(mask);
        engine.removedEntities.Remove(mask);
        mask.Cleanup();
        mask.Alive = false;
        engine.Entities.Remove(mask);
        Assert.Equal(freed, engine.Entities.Create<Camera>().Target.Index);
        StepHotarion(first);
        StepHotarion(last);
        var replacement = Assert.Single(engine.Entities.OfType<LightMask>());
        Assert.NotSame(mask, replacement);
        Assert.True(replacement.Spawning);
        Assert.Equal(lastEdges, HotarionDigest(first.OriginalControl));
        Assert.Equal(lastEdges, HotarionDigest(last.OriginalControl));
        replacement.NotifySpawn();
        replacement.PostSpawn();

        last.Respawnable = true;
        last.Kill();
        engine.removedEntities.Remove(last);
        last.Cleanup();
        last.Alive = false;
        replacement.PreThink();
        replacement.DoFrame();
        replacement.PostThink();
        Assert.False(replacement.MarkedToRemove);
        last.Spawn();
        last.NotifySpawn();
        last.PostSpawn();
        Assert.Same(replacement, Assert.Single(engine.Entities.OfType<LightMask>()));
        Assert.Equal(2, last.OriginalControl.LightPhase);
        StepHotarion(first);
        StepHotarion(last);
        Assert.Equal(HotarionDigest(first.OriginalControl), HotarionDigest(last.OriginalControl));
    }
}

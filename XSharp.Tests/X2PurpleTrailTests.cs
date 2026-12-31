using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(12)]
    public void X2PurpleTrailReservesUpToThreeSmallReadersPerSatellite(int free)
    {
        var owner = PrepareX2ArmSlotHost();
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x0B48, 32, 12).Pool;
        var ram = new byte[8192];
        for (int i = free; i < 12; i++)
            ram[0xB48 + 32 * i + 1] = 2;
        effects.ImportInitialState(ram);
        Assert.True(engine.FireX2StoredArmShot(owner, true, 2, 132));
        var parts = engine.Entities.OfType<X2PurpleBuster>().ToArray();
        foreach (var part in parts)
            StartArmWeapon(part);
        Assert.Equal(3, parts.Length);
        var readers = engine.Entities.OfType<X2ArmTrailEffect>().ToArray();
        Assert.Equal(System.Math.Min(free, 6), readers.Length);
        for (int i = 0; i < readers.Length; i++)
        {
            Assert.Equal(2 - i % 3, readers[i].Ordinal);
            Assert.Equal(2 - i / 3, readers[i].Producer.Variant);
            Assert.Equal(0xB48 + 32 * i, readers[i].NativeSlot.Address);
        }
        Assert.Equal(System.Math.Max(0, free - 6), effects.FreeCount);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void X2PurpleTrailTracksDelayedImagesAndDrainsOnlyTheReflectedOrbit(bool bounded, bool right)
    {
        PrepareWeaponReflectionAudio();
        var owner = PrepareX2ArmSlotHost(bounded: bounded);
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        var effects = bounded ? SnesObjectPoolController.GetOrCreate(engine, 0xB48, 32, 12).Pool : null;
        var ram = new byte[8192];
        for (int i = 0; i < 6; i++)
        {
            ram[0xB48 + 32 * i + 4] = (byte)(128 + i * 2);
            ram[0xB48 + 32 * i + 7] = (byte)(64 + i);
        }
        effects?.ImportInitialState(ram);
        Assert.True(engine.FireX2StoredArmShot(owner, true, 2, 132));
        var parts = engine.Entities.OfType<X2PurpleBuster>().ToArray();
        foreach (var part in parts)
            StartArmWeapon(part);
        var readers = engine.Entities.OfType<X2ArmTrailEffect>().ToArray();
        Assert.Equal(6, readers.Length);
        foreach (var part in parts)
        {
            var details = X2MovieActor(part);
            Assert.Equal(29, details.GetProperty("dispatch").GetInt32());
            Assert.Equal(part.Variant, details.GetProperty("controller").GetProperty("variant").GetByte());
            if (part.Variant != 0)
                Assert.Equal(parts[0].Index, details.GetProperty("coreIndex").GetInt32());
        }
        foreach (var reader in readers)
        {
            Assert.Equal(bounded, reader.NativeSlot.Address != 0);
            reader.CreateResources();
            reader.NotifySpawn();
            reader.PostSpawn();
            Assert.False(reader.Visible);
            Assert.False(reader.CheckTouchingEntities);
            Assert.Equal(reader.NativeSlot.ApplyFractions(new Vector(0x7F00, 0x7F00)), reader.Origin);
        }

        static void Step(Entity actor)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        void Advance()
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            foreach (var part in parts)
                Step(part);
            foreach (var reader in readers)
                if (!reader.MarkedToRemove)
                    Step(reader);
        }

        var samples = new Dictionary<(int, int), (Vector Position, byte Selector)>();
        for (int visit = 1; visit <= 5; visit++)
        {
            Advance();
            foreach (var child in parts.Skip(1))
                samples[(child.Index, visit)] = (child.PixelOrigin, child.OriginalState.RenderClass);
            foreach (var reader in readers)
            {
                int age = visit - 1 - reader.Ordinal;
                Assert.Equal(age > 0, reader.Visible);
                Assert.Equal("X2/ArmTrail", reader.CurrentAnimation.Name);
                Assert.Equal(reader.Ordinal == 0 ? 1 : 0, reader.CurrentAnimation.CurrentFrame);
                Assert.False(reader.Animating);
                Assert.Equal(reader.Producer.Direction, reader.Direction);
                var details = X2MovieActor(reader);
                Assert.Equal(5, details.GetProperty("dispatch").GetInt32());
                Assert.Equal(reader.Producer.Index, details.GetProperty("producer").GetInt32());
                Assert.Equal(visit * 8, details.GetProperty("cursor").GetInt32());
                Assert.Equal(age > 0, details.GetProperty("submitted").GetBoolean());
                if (age <= 0) continue;
                var sample = samples[(reader.Producer.Index, age)];
                Assert.Equal(reader.NativeSlot.ApplyFractions(sample.Position), reader.Origin);
                Assert.Equal(sample.Selector, reader.Selector);
            }
        }

        parts[1].Reflect();
        for (int visit = 0; visit < 6; visit++)
        {
            Advance();
            foreach (var reader in readers)
                Assert.Equal(reader.Producer == parts[1] && visit >= 3 + reader.Ordinal, reader.MarkedToRemove);
        }
        if (bounded) Assert.Equal(9, effects.FreeCount);
        parts[2].Kill();
        foreach (var reader in readers.Skip(3))
        {
            Step(reader);
            Assert.True(reader.MarkedToRemove);
        }
        if (bounded) Assert.Equal(12, effects.FreeCount);
        Assert.Equal(1, owner.shots);
    }

    [Fact]
    public void X2PurpleTrailUsesTheCapturedPriorityOfEachImageInTheLiveLayer()
    {
        PrepareEventSpawning();
        var owner = PrepareX2ArmSlotHost();
        var rng = new RNG();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, rng);
        int advances = 0;
        rng.Advanced += (_, _) => advances++;

        // Target() supplies a live owner without going through level loading.
        // Include X in the real render list before the weapon actors spawn.
        var layer = Get<List<Sprite>[]>("sprites")[owner.Layer];
        Assert.DoesNotContain(owner, layer);
        owner.priority = layer.Count;
        layer.Add(owner);
        Assert.True(engine.FireX2StoredArmShot(owner, true, 2, 132));
        engine.CompleteGameplaySpawns();
        var parts = engine.Entities.OfType<X2PurpleBuster>().ToArray();
        var readers = engine.Entities.OfType<X2ArmTrailEffect>().ToArray();
        Assert.Equal(3, parts.Length);
        Assert.Equal(6, readers.Length);
        var order = parts.Cast<Sprite>().Concat(readers).ToArray();
        Assert.All(order, actor => Assert.Equal(owner.Layer, actor.Layer));
        foreach (var part in parts)
            part.CheckTouchingEntities = false;
        static byte Selector(Sprite sprite) => sprite is X2PurpleBuster part
            ? part.OriginalState.RenderClass : ((X2ArmTrailEffect)sprite).Selector;
        for (int visit = 0; visit < 16; visit++)
        {
            // Earlier records win each overlapping OBJ pixel in the native queue.
            // The player is emitted after selector 2 and before selector 4.
            // The two orbits exchange sides while the readers retain older selectors.
            var expected = order.Where(s => s.Visible).Append(owner)
                .OrderBy(s => s == owner ? 3 : Selector(s)).Reverse().ToArray();
            var drawn = layer.Where(s => s == owner || s.Visible && order.Contains(s)).ToArray();
            Assert.Equal(expected.Select(s => s.Index), drawn.Select(s => s.Index));
            for (int i = 0; i < layer.Count; i++)
                Assert.Equal(i, layer[i].Priority);
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            foreach (var actor in order)
            {
                actor.PreThink();
                actor.DoFrame();
                actor.PostThink();
            }
        }
        Assert.Equal(0, advances);
    }
}

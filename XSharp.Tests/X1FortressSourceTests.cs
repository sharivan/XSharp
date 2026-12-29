using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 0x40, 94, 1064)]
    [InlineData(4, 0, 162, 1384)]
    public void X1FortressEmitterRetainsBothPlacementOriginsAndEmitsOnlyOnTheHundredthVisit(
        int index, ushort parameter, int x, int y)
    {
        var package = LevelPackage.Read(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp.LevelSandbox", "Assets", "Levels", "X1", "12.xlevel"));
        var row = package.Entries["events/native.json"][index];
        Assert.Equal(3, row.GetProperty("type").GetInt32());
        Assert.Equal(0x68, row.GetProperty("id").GetInt32());
        Assert.Equal((int)parameter, row.GetProperty("subtype").GetInt32());
        Assert.Equal(x, row.GetProperty("x").GetInt32());
        Assert.Equal(y, row.GetProperty("y").GetInt32());

        PrepareEmitters(y);
        var origin = new Vector(x, y);
        var source = CreateEmitter(parameter, origin);
        Assert.Equal(origin, source.Origin);
        Assert.Equal(16, source.CurrentAnimation.CurrentFrame);
        Assert.Equal(parameter == 0 ? Direction.LEFT : Direction.RIGHT, source.Direction);
        Assert.Equal<byte?>(6, source.ReleasedQueue);
        Assert.Equal(100, source.Remaining);
        Assert.True(source.Invincible && source.IgnoreShots);
        Assert.Equal(FixedSingle.ZERO, source.ContactDamage);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool;
        // Both directions reuse an unrelated previous record.
        Assert.True(pool.TryAllocate(1000, out _));
        pool.WriteRetainedByte(1000, 0x1F, 2);
        pool.Release(1000, (FixedSingle.FromSubpixels(112), FixedSingle.FromSubpixels(23)));
        TickRecoveryActor(source);
        Assert.Equal(100, source.Remaining);
        var random = engine.RNG.Value;
        TickFortress(source, 99);
        Assert.Equal(1, source.Remaining);
        Assert.Empty(engine.Entities.OfType<FortressPatrol>());
        TickFortress(source);
        Assert.Equal(100, source.Remaining);
        Assert.Equal(random, engine.RNG.Value);
        var child = Assert.Single(engine.Entities.OfType<FortressPatrol>());
        Assert.True(child.InitializeInCurrentUpdate);
        Assert.Equal(0x0E68, child.Slot);
        Assert.Equal(2, child.RetainedDecrement);
        Assert.Equal(origin + (FixedSingle.FromSubpixels(112), FixedSingle.FromSubpixels(23)), child.Origin);
        engine.spawnedEntities.Remove(child);
        FinishSpawn(child);
        Assert.Equal(source.Direction, child.Direction);
        Assert.Equal<byte?>(4, child.ReleasedQueue);
        Assert.Equal(9, child.CurrentAnimation.CurrentFrame);
        Assert.Equal((FixedSingle)2, child.Health);
        Assert.Equal((FixedSingle)2, child.ContactDamage);
        TickFortress(source);
        Assert.Equal(99, source.Remaining);
        Assert.Single(engine.Entities.OfType<FortressPatrol>());
    }

    private FortressEmitter CreateEmitter(ushort parameter, Vector origin)
    {
        Assert.True(engine.Content.TryCreate(OriginalGame.X1, 0x68, engine, parameter, origin, out var source));
        var emitter = Assert.IsType<FortressEmitter>(source);
        emitter.Spawn();
        engine.spawnedEntities.Remove(emitter);
        FinishSpawn(emitter);
        return emitter;
    }

    private void PrepareEmitters(int y = 100)
    {
        PrepareEventSpawning();
        engine.PlayerProfile = PlayerProfile.X1Strict;
        engine.UseOriginalObjectSlots = true;
        engine.Content.RegisterModule(new X1EnemiesModule());
        Prepare(typeof(Creeper));
        var prepared = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (Type type in new[] { typeof(FortressEmitter), typeof(FortressPatrol) })
            prepared[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(128, y, false);
    }

    private void TickFortress(Entity actor, int count = 1)
    {
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int i = 0; i < count; i++)
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            TickRecoveryActor(actor);
        }
    }

    [Fact]
    public void X1FortressEmitterCountsOtherSourcesAndBusySlotsAndNeverRetriesEarly()
    {
        PrepareEmitters();
        Assert.Equal(typeof(MadPecker), engine.Content.GetDefaultActorType(OriginalGame.X1, 0x1E));
        Assert.Equal(typeof(Creeper), engine.Content.GetDefaultActorType(OriginalGame.X1, 0x1F));
        Assert.Equal(typeof(FortressEmitter), engine.Content.GetDefaultActorType(OriginalGame.X1, 0x68));
        var a = CreateEmitter(64, (80, 110));
        var b = CreateEmitter(0, (180, 90));
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool;
        for (int i = 0; i < 15; i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));
        TickFortress(a, 100);
        Assert.Empty(engine.Entities.OfType<FortressPatrol>());
        Assert.Equal(100, a.Remaining);
        foreach (var i in new[] { 0, 1, 2, 3 })
            pool.Release(1000 + i, Vector.NULL_VECTOR);
        TickFortress(a, 99);
        Assert.Empty(engine.Entities.OfType<FortressPatrol>());
        TickFortress(a);
        TickFortress(b, 100);
        TickFortress(a, 100);
        TickFortress(b, 100);
        var children = engine.Entities.OfType<FortressPatrol>().ToArray();
        Assert.Equal(3, children.Length);
        Assert.All(children, c => Assert.True(c.Spawning));
        Assert.Equal(1, pool.FreeCount);
        Assert.Equal(100, b.Remaining);
        a.Kill();
        Assert.All(children, c => Assert.False(c.MarkedToRemove));
        children[0].Kill();
        TickFortress(b, 99);
        Assert.Equal(1, b.Remaining);
        TickFortress(b);
        Assert.Equal(3, engine.Entities.OfType<FortressPatrol>().Count(c => !c.MarkedToRemove));
    }

    [Theory]
    [InlineData(319, 0, true)]
    [InlineData(320, 0, false)]
    [InlineData(0, 287, true)]
    [InlineData(0, 288, false)]
    [InlineData(-64, -64, true)]
    [InlineData(-65, 0, false)]
    [InlineData(0, -65, false)]
    public void X1FortressEmitterChecksWideBoundsAfterTheAttempt(int x, int y, bool retained)
    {
        PrepareEmitters();
        var source = CreateEmitter(64, (100, 100));
        TickFortress(source, 99);
        source.Origin = (engine.Camera.Left + x, engine.Camera.Top + y);
        TickFortress(source);
        Assert.Equal(!retained, source.MarkedToRemove);
        Assert.Equal(!retained, source.KilledOnOffscreen);
        var child = Assert.Single(engine.Entities.OfType<FortressPatrol>());
        Assert.Equal(source.Origin.RoundToFloor(), child.Origin);
        Assert.False(child.MarkedToRemove);
    }

    [Theory]
    [InlineData(false, 0, 171)]
    [InlineData(false, 127, 171)]
    [InlineData(true, 128, 170)]
    [InlineData(true, 255, 170)]
    public void X1FortressPatrolUsesMarkerCarryAndContactAfterTerrain(bool right, byte fraction, int falling)
    {
        var body = new FortressPatrolControl();
        int sign = right ? 1 : -1;
        Vector initial = (FixedSingle.FromPixelsAndSubPixels(112, 112), FixedSingle.FromPixelsAndSubPixels(104, fraction));
        body.Initialize(initial, right, 2);
        static byte Unexpected(X1TerrainSample _) => throw new InvalidOperationException("Premature terrain probe.");
        for (int i = 0; i < 32; i++)
        {
            Assert.Equal(FortressPatrolControl.Step.Opening, body.Phase);
            Assert.Equal(i < 16 ? 9 : 17, body.Image);
            Assert.Equal(16 - i % 16, body.Remaining);
            Assert.Equal(initial, body.Origin);
            body.Advance(Unexpected);
        }
        int x = 112 * 256 + 112 + sign * 4 * 256;
        int y = 104 * 256 + fraction;
        for (int i = 0; i < falling; i++)
        {
            Assert.Equal(FortressPatrolControl.Step.Vertical, body.Phase);
            Assert.Equal(13 + i / 7 % 3, body.Image);
            Assert.Equal(7 - i % 7, body.Remaining);
            Assert.Equal((x, y), (body.Origin.X.RawValue >> 8, body.Origin.Y.RawValue >> 8));
            body.Advance(Unexpected);
            y += 192;
        }
        for (int i = 1; i <= 20; i++)
        {
            Assert.Equal(FortressPatrolControl.Step.Accelerated, body.Phase);
            Assert.Equal(8 + (i - 1) / 2 % 3, body.Image);
            body.Advance(_ => 0);
            x += sign * 256 - 2 * i;
            y += 192 + 64 * i;
            Assert.Equal((x, y), (body.Origin.X.RawValue >> 8, body.Origin.Y.RawValue >> 8));
        }
        // Travel alone does not select patrol. A real floor at Y=304
        // corrects the center to 297 while preserving the fraction.
        Assert.Equal(FortressPatrolControl.Step.Accelerated, body.Phase);
        body.Advance(p => p.Phase == 3 && p.Y >= 304 ? (byte)0x34 : (byte)0);
        Assert.Equal(FortressPatrolControl.Step.Patrol, body.Phase);
        Assert.Equal(sign * 192, body.Horizontal);
        Assert.Equal(297, body.Origin.Y.Floor());
        var floor = body.Origin.Y;
        for (int i = 0; i < 56; i++)
        {
            int expected = i switch
            {
                < 5 => 11, < 11 => 12, < 15 => 7, < 19 => 5, < 35 => 7,
                _ => 5 + (i - 35) / 7
            };
            Assert.Equal(expected, body.Image);
            body.Advance(_ => 0);
            Assert.Equal(floor, body.Origin.Y);
        }
        for (int i = 0; i < 2 && body.Right == right; i++)
            body.Advance(p => p.Phase == 1 ? (byte)0x34 : (byte)0);
        Assert.Equal(!right, body.Right);
        Assert.Equal(-sign * 192, body.Horizontal);
    }
}

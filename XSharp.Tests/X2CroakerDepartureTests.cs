using System.Security.Cryptography;
using XSharp.Enemies.X2;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, true)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void CroakerDepartureReservesBeforeDrawingAndAdvancesTheSharedDustScript(bool full, bool enabled)
    {
        PrepareEventSpawning();
        PrepareMovieInventory(OriginalGame.X2);
        engine.UseOriginalObjectSlots = true;
        Prepare(typeof(CroakerHopper));
        Target().Origin = (500, 943);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((432, 948), false);
        PrepareFacingSprite<NativeWallSlideDust>("X Effects", "WallSlideEffect", 6);
        SpawnTestController<X2ActorDispatcher>();
        SpawnTestController<PlayerWeaponController>().EnableNativeDust = enabled;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        if (full)
            for (int i = 0; i < 40; i++)
                Assert.True(pool.TryAllocate(1000 + i, out _));

        var body = (CroakerHopper)Spawn(typeof(CroakerHopper));
        body.Origin = (432, 948);
        body.Condition = CroakerHopperCondition.Retreat;
        engine.RNG.UpdateSeed(0xA3E2);
        engine.AlignX2LogicClock(56);
        TickCroaker(body, 3);
        Assert.Equal(CroakerHopperAction.Retreat, body.Action);
        engine.AlignX2LogicClock(63);
        TickCroaker(body);
        Assert.Equal(0xA3E2, engine.RNG.Value);
        Assert.Empty(engine.Entities.OfType<NativeWallSlideDust>());

        engine.AlignX2LogicClock(64);
        TickCroaker(body);
        if (full || !enabled)
        {
            Assert.Equal(0xA3E2, engine.RNG.Value);
            Assert.Empty(engine.Entities.OfType<NativeWallSlideDust>());
            return;
        }

        // Basic Movements 1965. Both draws precede the ordinary weather visit.
        Assert.Equal(0xC390, engine.RNG.Value);
        var particle = Assert.Single(engine.Entities.OfType<NativeWallSlideDust>());
        FinishSpawn(particle);
        Assert.Equal(0x1818, particle.NativeSlotAddress);
        Assert.Equal(new Vector(437, 948), particle.Origin);
        using var data = new MemoryStream();
        using var writer = new BinaryWriter(data);
        for (int age = 0; age < 25; age++)
        {
            // Slot $1818, samples 1965..1989. X/Y words, timer, flags,
            // masked image and script address, including the terminal marker.
            Assert.False(particle.MarkedToRemove);
            Assert.Equal(new Vector(0, -1), particle.Velocity);
            var state = particle.OriginalState;
            writer.Write((ushort)particle.Origin.X.Floor());
            writer.Write((ushort)particle.Origin.Y.Floor());
            writer.Write(state.AnimationRemaining);
            writer.Write(state.AnimationFlags);
            writer.Write(state.AnimationFrame);
            writer.Write(state.AnimationScript);
            particle.PreThink();
            particle.DoFrame();
            particle.PostThink();
        }
        Assert.True(particle.MarkedToRemove);
        Assert.Equal("86FFFB47ED42DAE1F40E3035197A97F9CE9CEDF8C5854DF0EC588A1E657AA325",
            Convert.ToHexString(SHA256.HashData(data.ToArray())));
        Assert.Equal(0xC390, engine.RNG.Value);
    }
}

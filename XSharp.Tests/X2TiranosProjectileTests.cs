using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2TiranosReservesAProjectileBeforeTheLaunchCueAndBlinksOnTheSourceClock(bool full)
    {
        PrepareX2Health(out var player);
        PrepareSlidameDestruction();
        Prepare(typeof(Tiranos));
        player.Origin = (72, 175);
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        var shots = (IX2ProjectileSlotSource)dispatcher;
        var ram = new byte[8192];
        const int last = 0x14D8;
        for (int slot = 0x1318; slot < last; slot += 64)
            ram[slot] = 1;
        ram[last] = full ? (byte)1 : (byte)0;
        ram[last + 4] = 64;
        ram[last + 7] = 192;
        dispatcher.ImportInitialEnemyPool(ram);
        var body = (Tiranos)Spawn(typeof(Tiranos));
        int cues = 0;
        engine.NativeSoundRequested += request =>
        {
            if (request.Command != 0x13) return;
            Assert.False(shots.HasFreeProjectileSlot);
            cues++;
        };

        // 35 visits falling plus 24 from landing through the windup.
        for (int i = 0; i < 59; i++)
        {
            body.PreThink();
            body.DoFrame();
            body.PostThink();
        }
        Assert.Equal(full ? 0 : 1, cues);
        if (full)
        {
            Assert.Empty(engine.Entities.OfType<TiranosProjectile>());
            return;
        }

        var shot = Assert.Single(engine.Entities.OfType<TiranosProjectile>());
        Assert.True(shot.Spawning);
        Assert.Equal(new Vector(98.25, 177.75), shot.Origin);
        Assert.Equal(-93, shot.ControllerPriority);
        engine.spawnedEntities.Remove(shot);
        FinishSpawn(shot);
        player.Origin = (0, 20);
        engine.Camera.SetOrigin(0, 128, false);
        var start = engine.FrameCounter;
        dispatcher.AlignLogicClock(unchecked((byte)(start + 1)));
        for (int age = 1; age <= 59; age++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, start + age);
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
            Assert.Equal(new Vector(98.25 - age * 3, 177.75), shot.Origin);
            Assert.Equal(age == 59, shot.MarkedToRemove);
            Assert.Equal(age == 59, shots.HasFreeProjectileSlot);
            if (age < 59)
                Assert.Equal(age <= 42 || (dispatcher.CurrentLogicCounter & 1) != 0, shot.Visible);
        }
    }
}

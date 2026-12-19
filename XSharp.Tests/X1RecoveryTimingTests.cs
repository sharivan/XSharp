using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(OriginalGame.X1, 0x1628, true)]
    [InlineData(OriginalGame.X1, 0x1328, false)]
    [InlineData(OriginalGame.X2, 0x1628, false)]
    [InlineData(OriginalGame.X3, 0x1628, false)]
    public void X1RecoveryOnlyRecyclesStageSpeedsInItsOwnBank(OriginalGame game, int address, bool retain)
    {
        PrepareEventSpawning();
        var level = new Moq.Mock<XSharp.Engine.IO.IRomLevelRuntime>();
        level.SetupGet(r => r.Type).Returns((byte)game);
        Set("mmx", level.Object);
        engine.UseOriginalObjectSlots = true;
        var slots = SnesObjectPoolController.GetOrCreate(engine, address, 48, 16);
        var type = typeof(XSharp.Enemies.X1.HighwayCollapse);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        XSharp.Enemies.X1.HighwayCollapse slab = engine.Entities.Create<XSharp.Enemies.X1.HighwayCollapse>();
        Assert.True(slots.TryReserveUntilDeath(slab, out _));
        slab.Spawn();
        slab.Velocity = (0, FixedSingle.FromSubpixels(1968));
        slab.Kill();
        Assert.Equal(retain ? -1968 : 0, System.Buffers.Binary.BinaryPrimitives.ReadInt16LittleEndian(
            slots.Pool.VacantRecord(0)[28..]));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1RecoveryHealthHoldsItsFlightImageAndStartsItsPulseAfterSettling(bool large)
    {
        PrepareEventSpawning();
        PrepareBusterSheet();
        Floor();
        Target().Origin = (20, 160);
        var type = large ? typeof(BigHealthRecover) : typeof(SmallHealthRecover);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Item drop = large ? engine.DropBigHealthRecover((151, 103), 240) : engine.DropSmallHealthRecover((151, 103), 240);
        drop.UseX1RecoveryMotion = true;
        engine.spawnedEntities.Remove(drop);
        FinishSpawn(drop);
        for (int tick = 0; tick < 80; ++tick)
        {
            TickRecoveryActor(drop);
            Assert.Equal(tick != 1, drop.Visible && !drop.InvisibleOnNextFrame);
            int age = drop.DurationFrameCounter;
            // $82:E407 leaves the flight pose on the settlement tick.
            // $82:E46E selects the first two-tick cell, consuming one tick.
            Assert.Equal(age >= 3 ? 1 : 0, drop.CurrentAnimationIndex);
            Assert.Equal(age >= 3 ? (age - 3) % 8 : 0, drop.CurrentAnimation.CurrentFrame);
            if (age == 20)
            {
                int lastImage = drop.CurrentAnimation.CurrentFrame;
                engine.Camera.SetOrigin((128 + 151 + 65, 112), false);
                TickRecoveryActor(drop);
                Assert.False(drop.Animating);
                Assert.Equal(lastImage, drop.CurrentAnimation.CurrentFrame);
                Assert.True(drop.InvisibleOnNextFrame);
                return;
            }
        }
        Assert.Fail("The recovery never reached its supported animation.");
    }

    [Theory]
    [InlineData(-32, true)]
    [InlineData(-33, false)]
    [InlineData(287, true)]
    [InlineData(288, false)]
    public void X1RecoveryTestsTheDrawWindowWithoutDiscardingTheDrop(int x, bool shown)
    {
        var drop = DropIntroAmmo(false, out _, out _);
        engine.spawnedEntities.Remove(drop);
        FinishSpawn(drop);
        engine.Camera.SetOrigin((128 + 151 - x, 112), false);
        TickRecoveryActor(drop);
        Assert.Equal(shown, drop.Visible && !drop.InvisibleOnNextFrame);
        TickRecoveryActor(drop);
        Assert.True(drop.InvisibleOnNextFrame);
        engine.Camera.SetOrigin((128, 112), false);
        TickRecoveryActor(drop);
        Assert.True(drop.Visible && !drop.InvisibleOnNextFrame);
        Assert.False(drop.MarkedToRemove);
    }

    private BigAmmoRecover DropIntroAmmo(bool grounded, out Player player, out SnesObjectPoolController slots)
    {
        PrepareEventSpawning();
        PrepareBusterSheet();
        var type = typeof(BigAmmoRecover);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Floor();
        player = Target();
        player.Origin = (20, 160);
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        slots = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16);
        var ram = new byte[8192];
        // The previous stage object has retired. New pickups initially
        // overwrite neither its fractions nor its two speed words.
        ram[0x1628 + 7] = grounded ? (byte)0x34 : (byte)0x0A;
        ram[0x1628 + 28] = grounded ? (byte)0 : (byte)0x50;
        ram[0x1628 + 29] = grounded ? (byte)0xFB : (byte)0xF8;
        slots.Pool.RestoreVacantRecords(ram);
        engine.RNG.UpdateSeed(243);
        engine.DropOriginalX1Item((151, grounded ? 172 : 103), 1);
        return Assert.Single(engine.Entities.OfType<BigAmmoRecover>());
    }

    [Theory]
    [InlineData(false, 1968)] // Jamminger f96-97, +$1C = $F850
    [InlineData(true, 1280)]  // Falling highway f232-233, +$1C = $FB00
    public void X1RecoveryRetainsPriorSpeedUntilTheLaunchHandler(bool grounded, int speed)
    {
        var drop = DropIntroAmmo(grounded, out _, out _);
        var initial = drop.Origin;
        Assert.True(drop.Spawning);
        Assert.Equal(FixedSingle.FromSubpixels(speed), drop.Velocity.Y);
        engine.spawnedEntities.Remove(drop);
        FinishSpawn(drop);
        TickRecoveryActor(drop);
        Assert.Equal(FixedSingle.FromSubpixels(speed), drop.Velocity.Y);
        Assert.Equal(initial, drop.Origin);
        TickRecoveryActor(drop);
        Assert.Equal(FixedSingle.FromSubpixels(-0x2F5), drop.Velocity.Y);
        Assert.Equal(initial, drop.Origin);
    }

    [Theory]
    [InlineData(false, 97, 134, 2, 1210)] // Jamminger, collected in midair.
    [InlineData(true, 233, 299, 7, 990)]  // Falling highway, collected on the ground.
    public void X1RecoveryShowsTheNativeAmmoFrameThroughPickup(
        bool grounded, int first, int pickup, int terminalImageTick, int terminalSpeed)
    {
        var drop = DropIntroAmmo(grounded, out var player, out var slots);
        engine.spawnedEntities.Remove(drop);
        FinishSpawn(drop);
        int pose = 0;
        for (int i = first; i <= pickup; ++i)
        {
            if (i == pickup)
                player.Origin = drop.Origin;
            TickRecoveryActor(drop);
            // Rev 1 $AF:A819. No script advance on initialization, launch,
            // the transition from rise to fall or the collection branch.
            int age = i - first;
            if (age > 1 && age != 15 && i != pickup)
                pose = (pose + 1) % 8;
            Assert.Equal(pose, drop.CurrentAnimation.CurrentFrame);
            Assert.Equal(age != 1, drop.Visible && !drop.InvisibleOnNextFrame);
            Assert.Equal(i == pickup, drop.Collected);
            Assert.False(drop.MarkedToRemove);
        }
        Assert.Equal(terminalImageTick, drop.CurrentAnimation.CurrentFrame);
        Assert.Equal(FixedSingle.FromSubpixels(terminalSpeed), drop.Velocity.Y);
        Assert.Equal(15, slots.Pool.FreeCount);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        TickRecoveryActor(drop);
        Assert.True(drop.MarkedToRemove);
        Assert.Equal(16, slots.Pool.FreeCount);
        Assert.Equal(-terminalSpeed, System.Buffers.Binary.BinaryPrimitives.ReadInt16LittleEndian(
            slots.Pool.VacantRecord(0)[28..]));
    }
}

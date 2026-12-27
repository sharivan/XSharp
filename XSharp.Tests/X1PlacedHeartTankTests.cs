using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (HeartTank Item, Player Player, SnesObjectPoolController Slots) SpawnX1Heart(
        int fraction = 0, bool full = false, bool native = true)
    {
        PrepareEventSpawning();
        Floor();
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.PlayerProfile = native ? PlayerProfile.X1Strict : PlayerProfile.X1;
        engine.HealthCapacity = 16;
        var player = Target();
        player.Health = 11;
        player.Origin = (20, 160);
        PrepareFacingSprite<HeartTank>("X Weapons", "HeartTank", 44);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16);
        var ram = new byte[8192];
        ram[0x1628 + 7] = (byte)fraction;
        slots.Pool.RestoreVacantRecords(ram);
        if (full)
            for (int i = 0; i < 16; i++)
                Assert.True(slots.Pool.TryAllocate(2000 + i, out _));
        HeartTank item = engine.AddHeartTank((146, 186));
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        return (item, player, slots);
    }

    [Fact]
    public void X1PlacedHeartUsesAnObjectSlotAndItsRetainedFraction()
    {
        var (heart, _, slots) = SpawnX1Heart(0x80);
        Assert.True(heart.Alive);
        Assert.Equal(0x1628, heart.CameraEventSlotAddress);
        Assert.Equal(new Vector(146, 186.5), heart.Origin);
        Assert.False(slots.Pool.IsVacant(0));
    }

    [Fact]
    public void X1PlacedHeartCannotBypassAnExhaustedItemBank()
    {
        var (heart, _, _) = SpawnX1Heart(full: true);
        Assert.False(heart.Alive || heart.Spawning);
    }

    [Fact]
    public void X1PlacedHeartKeepsTheLegacyPathOutsideTheStrictProfile()
    {
        var (heart, _, slots) = SpawnX1Heart(0x80, native: false);
        Assert.True(heart.Alive);
        Assert.Equal(0, heart.CameraEventSlotAddress);
        Assert.Equal(new Vector(146, 186), heart.Origin);
        Assert.True(slots.Pool.IsVacant(0));
    }

    [Fact]
    public void X1PlacedHeartSettlesOnItsCenterAndKeepsTheLastDownwardSpeed()
    {
        // Iceless 159..228 translated to the fixture's row at Y=192.
        var (heart, _, _) = SpawnX1Heart();
        for (int tick = 0; tick < 69; tick++)
        {
            // The actor runs before the camera. At tick 3 the pre-contact
            // center is just inside the upper 16-pixel visibility margin.
            engine.Camera.Top = tick switch { 0 => 214, 1 => 210, 2 => 206, 3 => 202, _ => 198 };
            TickRecoveryActor(heart);
            int y = tick switch { < 2 => 186 * 256, 2 => 186 * 256 + 55, 3 => 183 * 256 + 110, _ => 183 * 256 + 220 };
            Assert.Equal(FixedSingle.FromSubpixels(y), heart.Origin.Y);
            Assert.Equal(FixedSingle.FromSubpixels(tick < 3 ? 0 : tick == 3 ? 55 : 110), heart.Velocity.Y);
            Assert.Equal(tick >= 3, heart.Visible);
            Assert.Equal(new Box(heart.Origin, (-6, -8), (6, 8)), heart.Hitbox);
            Assert.Equal(new Vector(0, 8), heart.CurrentAnimation.Offset);
            Assert.Equal(System.Math.Max(0, tick - 2) % 44, heart.CurrentAnimation.CurrentFrame);
        }
    }

    [Theory]
    [InlineData(16, 89, 0)]
    [InlineData(30, 89, 0)]
    [InlineData(31, 85, 1)]
    public void X1PlacedHeartKeepsItsSlotThroughTheFrozenUpdatesAndTheRestorePass(int initial, int restore, int unspent)
    {
        var (heart, player, slots) = SpawnX1Heart();
        engine.HealthCapacity = initial;
        var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
        if (fading.GetValue(engine) == null)
            fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
        if (engine.RNG == null)
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG());
        for (int tick = 0; tick < 69; tick++)
            TickRecoveryActor(heart);
        player.Origin = heart.Origin;
        TickRecoveryActor(heart);
        Assert.True(heart.Collected && engine.Freezing);
        Assert.True(heart.Visible && !heart.MarkedToRemove);
        Assert.Equal(22, heart.CurrentAnimation.CurrentFrame);
        var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.Instance | BindingFlags.NonPublic)!;
        for (int update = 1; update <= restore; update++)
        {
            engine.BeginEntityUpdateFrame();
            screen.Invoke(engine, null);
            if (!engine.Freezing) TickRecoveryActor(heart);
            Assert.Equal(update < restore, engine.Freezing);
            Assert.False(heart.MarkedToRemove || heart.Visible);
            Assert.False(slots.Pool.IsVacant(0));
            Assert.Equal(22, heart.CurrentAnimation.CurrentFrame);
            Assert.Equal(update < 84 ? 11 : update < 88 ? 12 : 13, (int)player.Health);
            if (update is 84 or 88)
                Assert.Equal(update == 84 ? 0x0104 : 0x0004, slots.Pool.ReadRetainedWord(heart.Index, 0x26));
        }
        TickRecoveryActor(heart);
        Assert.True(heart.MarkedToRemove);
        Assert.True(slots.Pool.IsVacant(0));
        Assert.Equal(4, slots.Pool.VacantRecord(0)[0x26]);
        Assert.Equal(unspent, slots.Pool.VacantRecord(0)[0x27]);
    }
}

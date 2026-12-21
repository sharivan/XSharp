using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Item PlaceX3Health(bool large, int y = 184, bool reuseSlot = false)
    {
        PrepareEventSpawning();
        PrepareBusterSheet();
        Floor();
        Target().Origin = (20, 160);
        var level = new Moq.Mock<XSharp.Engine.IO.IRomLevelRuntime>();
        level.SetupGet(r => r.Type).Returns((byte)OriginalGame.X3);
        Set("mmx", level.Object);
        var type = large ? typeof(BigHealthRecover) : typeof(SmallHealthRecover);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Item item = large ? engine.AddBigHealthRecover((152, y)) : engine.AddSmallHealthRecover((152, y));
        if (reuseSlot)
        {
            engine.UseOriginalObjectSlots = true;
            var slots = XSharp.Engine.Entities.SnesObjectPoolController.X3StageObjects(engine);
            var ram = new byte[8192];
            ram[0x1518 + 7] = 112;
            ram[0x1518 + 28] = 0xED;
            ram[0x1518 + 29] = 0xFE;
            slots.Pool.RestoreVacantRecords(ram);
            Assert.True(slots.TryReserveUntilDeath(item, out var slot));
            item.CameraEventSlotAddress = slot.Address;
            item.Origin = slot.ApplyFractions(item.Origin);
        }
        item.Spawn();
        engine.spawnedEntities.Remove(item);
        FinishSpawn(item);
        return item;
    }

    [Fact]
    public void X3PlacedRecoveryClearsInheritedSpeedOnlyOnSetup()
    {
        var item = PlaceX3Health(true, reuseSlot: true);
        TickRecoveryActor(item);
        Assert.Equal(FixedSingle.FromSubpixels(275), item.Velocity.Y);
        Assert.Equal(FixedSingle.FromSubpixels(184 * 256 + 112), item.Origin.Y);
        TickRecoveryActor(item);
        Assert.Equal(Vector.NULL_VECTOR, item.Velocity);
        Assert.Equal(FixedSingle.FromSubpixels(184 * 256 + 112), item.Origin.Y);
    }

    [Theory]
    [InlineData(true, 6)]
    [InlineData(false, 4)]
    public void X3PlacedRecoverySettlesFromItsCenterAndKeepsThePulse(bool large, int radius)
    {
        // Catfish opening $1518, translated to a floor at Y=192.
        int y = 190 - radius;
        var item = PlaceX3Health(large, y);
        int[] fractions = [0, 0, 55, 110, 220, 129, 93, 112];
        int[] speeds = [0, 0, 0, 55, 110, 165, 220, 275];
        for (int tick = 0; tick < fractions.Length; tick++)
        {
            TickRecoveryActor(item);
            Assert.Equal(FixedSingle.FromSubpixels((y + (tick >= 5 ? 1 : 0)) * 256 + fractions[tick]), item.Origin.Y);
            Assert.Equal(FixedSingle.FromSubpixels(speeds[tick]), item.Velocity.Y);
            Assert.Equal(tick != 1, item.Visible);
            Assert.Equal(0, item.CurrentAnimationIndex);
            Assert.Equal(0, item.CurrentAnimation.CurrentFrame);
        }

        var supported = item.Origin;
        for (int tick = 0; tick < 260; tick++)
        {
            TickRecoveryActor(item);
            Assert.Equal(supported, item.Origin);
            Assert.Equal(1, item.CurrentAnimationIndex);
            Assert.Equal(tick % 8, item.CurrentAnimation.CurrentFrame);
            Assert.False(item.MarkedToRemove);
            Assert.False(item.Blinking);
        }

        item.Origin = (152, 140);
        TickRecoveryActor(item);
        Assert.Equal(Vector.NULL_VECTOR, item.Velocity);
        TickRecoveryActor(item);
        Assert.Equal(FixedSingle.FromSubpixels(55), item.Velocity.Y);
    }

    [Theory]
    [InlineData(-65, false, true)]
    [InlineData(-64, false, false)]
    [InlineData(-33, false, false)]
    [InlineData(-32, true, false)]
    [InlineData(287, true, false)]
    [InlineData(288, false, false)]
    [InlineData(319, false, false)]
    [InlineData(320, false, true)]
    public void X3PlacedRecoverySeparatesDrawAndReleaseWindows(int x, bool visible, bool retired)
    {
        var item = PlaceX3Health(true);
        for (int i = 0; i < 10; i++) TickRecoveryActor(item);
        engine.Camera.SetOrigin((128 + 152 - x, 112), false);
        TickRecoveryActor(item);
        Assert.Equal(retired, item.MarkedToRemove);
        if (!retired) Assert.Equal(visible, item.Visible);
    }

    [Fact]
    public void X3RecoveryDroppedByEnemiesDoesNotUsePlacedMotion()
    {
        var item = PlaceX3Health(true);
        Assert.True(item.X3PlacedHealth);
        Assert.False(engine.DropBigHealthRecover((125, 150), 240).X3PlacedHealth);
        Assert.False(engine.DropBigHealthRecover((125, 150), 0).X3PlacedHealth);
    }
}

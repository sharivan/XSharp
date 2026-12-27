using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private X3TornadoFangWeapon SpawnSlotDrill(Probe player, bool charged)
    {
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var drill = Assert.Single(FangShots());
        drill.CreateResources();
        drill.NotifySpawn();
        drill.PostSpawn();
        return drill;
    }

    // Tornado Fang.bk2. The last invisible movement precedes the release.
    // A fixed camera reproduces each exit edge in the small test world.
    [Theory]
    [InlineData(643, 752, 1510, 374440, 296960, -2304, 0x8D60, 1, 1598)]
    [InlineData(1679, 1753, 1957, 575576, 282624, 448, 0x8D69, 2, 2035)]
    public void TornadoFangSlotCarriesTheLastOrdinaryUpdateIntoTheHeldDrill(
        int first, int stop, int cameraX, int x, int y, int vx, int cursor, int remaining, int playerX)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareTornadoFang();
        var row = DrillLaunches().Single(r => r[0] == first);
        ImportX3WeaponSlots([row]);
        var pool = engine.X3WeaponPool().Pool;
        var offset = new Vector(cameraX - 128, 896);
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (128, 128);
        PositionX3FiringPlayer(player, row, offset);
        var ordinary = SpawnSlotDrill(player, false);
        Assert.True(pool.TryGetOwnedSlot(ordinary.Index, out var slot));
        Assert.Equal(0x10D8, slot.Address);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[8]), FixedSingle.FromSubpixels(row[9])), ordinary.Origin + offset);
        for (int frame = first + 1; frame <= stop; frame++)
        {
            AdvanceSpecialSlot(ordinary);
            Assert.Equal(frame < stop, ordinary.OrdinaryState.Alive);
            Assert.Equal(frame + 1 < stop, ordinary.Visible);
        }

        Assert.Equal(new Vector(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y)), ordinary.Origin + offset);
        Assert.Equal(vx, ordinary.OrdinaryState.Vx);
        Assert.Equal(cursor, ordinary.OrdinaryState.Animation);
        Assert.Equal(remaining, ordinary.OrdinaryState.Remaining);
        Assert.True(pool.TryGetOwnedSlot(ordinary.Index, out _));
        AdvanceSpecialSlot(ordinary);
        Assert.False(pool.TryGetOwnedSlot(ordinary.Index, out _));

        // At 784 and 1820 the player is facing left in image 49. Only
        // the integer coordinates, selected image and active clocks change.
        player.SetFiringPose(PlayerState.STAND, Direction.LEFT, 0);
        player.Origin = new Vector(playerX, 1167) - offset;
        player.PushKeys(Keys.SHOT);
        var held = SpawnSlotDrill(player, true);
        Assert.True(pool.TryGetOwnedSlot(held.Index, out var reused));
        Assert.Equal(slot.Address, reused.Address);
        for (int age = 1; age <= 3; age++)
        {
            if (age > 1) AdvanceSpecialSlot(held);
            var state = held.ChargedState;
            Assert.True(state.Attached);
            Assert.Equal(vx, state.Vx);
            Assert.Equal(0, state.NativeVy);
            Assert.Equal(cursor, state.Animation);
            Assert.Equal(remaining, state.Remaining);
            Assert.Equal(12, state.Image);
            Assert.Equal(age, state.Age);
            Assert.Equal(age / 2, state.GraphicsClock);
            Assert.Equal(new Vector(FixedSingle.FromPixelsAndSubPixels(playerX - 15, x & 255), 1164), held.Origin + offset);
        }
    }

    [Fact]
    public void TornadoFangSlotHoldsSignedMotionAndAnUnrelatedCursorWithoutIntegratingThem()
    {
        var player = PrepareX3WeaponLaunch(BaseEngine.TornadoFangWeaponId);
        var pool = engine.X3WeaponPool().Pool;
        Assert.True(pool.TryAllocate(1000, out _));
        Assert.True(pool.TryAllocate(1001, out var slot));
        pool.WriteRetainedWord(1001, 0x1A, 0x0123);
        pool.WriteRetainedWord(1001, 0x1C, 0xFA80);
        pool.WriteRetainedWord(1001, 0x14, 0xD54E);
        pool.WriteRetainedByte(1001, 0x13, 16);
        pool.Release(1001, (0.5, 0.75));

        player.PushKeys(Keys.SHOT);
        var drill = SpawnSlotDrill(player, true);
        Assert.True(pool.TryGetOwnedSlot(drill.Index, out var reused));
        Assert.Equal(slot.Address, reused.Address);
        var initial = drill.Origin;
        player.Origin += new Vector(3, -1);
        AdvanceSpecialSlot(drill);
        var held = drill.ChargedState;
        Assert.True(held.Attached);
        Assert.Equal(0x123, held.Vx);
        Assert.Equal(-0x580, held.NativeVy);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(0x123), FixedSingle.FromSubpixels(0x580)), drill.Velocity);
        Assert.Equal(0xD54E, held.Animation);
        Assert.Equal(16, held.Remaining);
        Assert.Equal(initial + (3, -1), drill.Origin);
        Assert.Equal(new Vector(0.5, 0.75), drill.Origin - drill.PixelOrigin);
        Assert.Equal(1, pool.ReadRetainedByte(drill.Index, 0x3A));
    }
}

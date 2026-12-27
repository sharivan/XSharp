using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(0, 2)]     // Idle after a saturated hold.
    [InlineData(22, 2)]    // Idle after an early release.
    [InlineData(180, 6)]   // Highest valid count and last palette offset.
    public void X1MovieIdleChargeKeepsBothDormantBytesUntilTheirOwnWrites(byte count, byte next)
    {
        var player = PrepareEquippedX3Arms("x1-strict");
        engine.EquipArmor(ArmorParts.Arms, null);
        byte[] ram = new byte[8192];
        ram[0xBA9] = 2;
        ram[0xBFF] = count;
        ram[0xC2A] = next;
        player.ApplyBizHawkPlayer(RideStart(OriginalGame.X1, ram), player.Origin);
        var idle = new X1BusterChargeControl.State(count, 0, 0, 0, next, false);
        Assert.Equal(idle, player.X1BusterChargeState);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Equal(idle, player.X1BusterChargeState);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(new X1BusterChargeControl.State(180, 2, 0, 0, next, false), player.X1BusterChargeState);
        for (int held = 2; held <= 30; held++)
            TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(new X1BusterChargeControl.State(151, 2, 0, 0, next, false), player.X1BusterChargeState);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(new X1BusterChargeControl.State(149, 4, 3, 3, 0, true), player.X1BusterChargeState);
    }

    [Theory]
    [InlineData(0, 22, 2, 0)]
    [InlineData(2, 181, 2, 0)]
    [InlineData(2, 22, 3, 0)]
    [InlineData(2, 22, 2, 1)]
    public void X1MovieIdleChargeIgnoresUninitializedOrInconsistentResidue(
        byte initialized, byte count, byte next, byte level)
    {
        var player = PinnedX1Player(240);
        byte[] ram = new byte[8192];
        ram[0xBA9] = initialized;
        ram[0xBFF] = count;
        ram[0xC2A] = next;
        ram[0xC03] = level;
        player.ApplyBizHawkPlayer(RideStart(OriginalGame.X1, ram), player.Origin);
        Assert.Equal(default, player.X1BusterChargeState);
    }

    [Theory]
    [InlineData(2, true)]
    [InlineData(0, false)]
    public void X1MoviePreviousScrollIsImportedOnlyForFollowAndReplacedByTheNextMove(
        byte phase, bool follow)
    {
        PinnedX1Player(240);
        var camera = engine.Camera;
        var before = camera.PreviousScroll;
        byte[] ram = new byte[8192];
        void Word(int address, ushort value) => BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address), value);
        ram[0x1E49] = phase;
        Word(0x1E56, 128);
        Word(0x1E58, 128);
        Word(0x1E5A, 192);
        Word(0x1E5C, 192);
        Word(0x1E5E, 128);
        Word(0x1E60, 128);
        Word(0x1E68, 192);
        Word(0x1E6E, 192);
        Word(0x1E6A, 126);
        Word(0x1E6C, 195);
        engine.RestoreX1CameraState(ram, 128, 192, 240);
        camera.SetOrigin((256, 320), false);
        Assert.Equal(follow ? new Vector(126, 195) : before, camera.PreviousScroll);
        var current = camera.LeftTop;
        camera.PostThink();
        Assert.Equal(current, camera.PreviousScroll);
    }
}

using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using XSharp.Tools.Enemies;
using Xunit;
using Shell = XSharp.Bosses.X2.CrystalSnailShellControl;
using Motion = XSharp.Bosses.X2.CrystalSnailControl.Motion;

namespace XSharp.Tests;

public sealed class X2CrystalSnailShellTests
{
    private static CollisionData Arena(int x, int y) =>
        x < 5392 || x >= 5616 || y < 528 || y >= 704 ? (CollisionData)0x3B : CollisionData.NONE;

    private static Shell Start(bool right = false) =>
        Shell.At(new((5504 << 8) + 128, (682 << 8) + 64, 0, 0), right);

    [Theory]
    [InlineData(false, 23, 5595, -1)]
    [InlineData(true, 24, 5412, 1)]
    public void SlideUsesThePreviousSweepAndFirstWallOnlyMovesX(bool right, int steps, int wallX, int sign)
    {
        var s = Start(right);
        Assert.Equal(0, s.Advance(Arena));
        Assert.Equal(new Motion(5504 << 8, 682 << 8, (short)(-1024 * sign), 0), s.Position);
        for (int i = 0; i < steps; i++)
            Assert.Equal(0, s.Advance(Arena));
        Assert.Equal(Shell.Phase.Slide, s.State);
        Assert.Equal(wallX << 8, s.Position.X);
        Assert.Equal(1, s.Advance(Arena));
        Assert.True(s.Shake);
        Assert.Equal(new Motion((wallX + sign) << 8, 682 << 8, (short)(256 * sign), 1024), s.Position);
        Assert.Equal(3, s.Bounces);
        Assert.Equal(0, s.Advance(Arena));
        Assert.False(s.Shake);
        Assert.Equal(new Motion((wallX + 2 * sign) << 8, (682 << 8) - 960, (short)(256 * sign), 960), s.Position);
    }

    [Fact]
    public void GroundFlagPrecedesTheBounceAndThirdImpactLeavesTheShellAtRest()
    {
        var s = Start();
        for (int i = 0; i < 58; i++) s.Advance(Arena);
        Assert.Equal(new Motion(5561 << 8, (686 << 8) + 64, -256, -1088), s.Position);
        Assert.True(s.Status.Landed);
        Assert.Equal(0x14, s.Animation);
        var saved = BossSnapshot.Restore(s);
        foreach (var shell in new[] { s, saved })
        {
            Assert.Equal(1, shell.Advance(Arena));
            Assert.Equal(0x15, shell.Animation);
            Assert.False(shell.Status.Landed);
            Assert.Equal(512, shell.Position.Upward);
            for (int i = 0; i < 15; i++) shell.Advance(Arena);
            Assert.True(shell.Status.Landed);
            Assert.Equal(-448, shell.Position.Upward);
            Assert.Equal(1, shell.Advance(Arena));
            Assert.Equal(192, shell.Position.Upward);
            shell.Advance(Arena);
            shell.Advance(Arena);
            shell.Advance(Arena);
            Assert.Equal(1, shell.Advance(Arena));
            Assert.Equal(Shell.Phase.Rest, shell.State);
            Assert.Equal(new Motion(5541 << 8, (686 << 8) + 192, -256, 0), shell.Position);
            Assert.Equal(new CrystalSnailControl.Shell(5541, true), shell.Status);
            Assert.Equal(0, shell.Advance(Arena));
            Assert.True(shell.Status.Landed);
        }
    }

    [Theory]
    [InlineData(-513, true)]
    [InlineData(-512, false)]
    [InlineData(511, false)]
    [InlineData(512, true)]
    public void KickUsesSignedSpeedHighByteButLaunchesInPlayerFacingDirection(int speed, bool kick)
    {
        var s = Start();
        s.Advance(Arena);
        Shell.Player? Player() => new((s.Position.X >> 8) + 2, 682, 8, 16, speed, false);
        Assert.Equal(0, s.Advance(Arena, Player));
        Assert.Equal(kick ? Shell.Phase.Kick : Shell.Phase.Slide, s.State);
        if (!kick) return;
        var position = s.Position;
        Assert.Equal(30, s.Cooldown);
        Assert.Equal(1, s.Advance(Arena, Player));
        Assert.Equal(new Motion(position.X, position.Y, -512, 1536), s.Position);
        Assert.Equal(29, s.Cooldown);
        Assert.Equal(0, s.Advance(Arena, Player));
        Assert.Equal(1472, s.Position.Upward);
    }

    [Fact]
    public void PlayerPushUsesTheUpperBoxAndSeparatesDeepAndShallowOverlaps()
    {
        var s = Start();
        Assert.Equal(new Shell.Push(-6, 0), s.Displacement(new(5490, 680, 8, 16, 0, true)));
        Assert.Equal(new Shell.Push(6, 0), s.Displacement(new(5522, 680, 8, 16, 0, false)));
        Assert.Equal(new Shell.Push(0, -2), s.Displacement(new(5506, 647, 8, 16, 0, true)));
        Assert.Equal(new Shell.Push(0, 3), s.Displacement(new(5506, 713, 8, 16, 0, true)));
    }

    [SourceFact]
    public void SuppliedUsaProgramAndBothContactDescriptorsArePinned()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        Assert.Equal("984B5AB83021E9B6103C516F4D46BE1AF06216517A3294707D1F44EADA65A5F4",
            Convert.ToHexString(SHA256.HashData(rom.Read(0x02DC2D, 0x02DD9F - 0x02DC2D))));
        Assert.Equal("02FE12130002FE12130502041213FF", Convert.ToHexString(rom.Read(0x06DF17, 15)));
        Assert.Equal("742FA90160", Convert.ToHexString(rom.Read(0x08D265, 5)));
        Assert.Equal("10802CFDFF10802DFDFF", Convert.ToHexString(rom.Read(0x2FCB2E, 10)));
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the supplied X2 image.";
        }
    }
}

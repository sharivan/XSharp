using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static int X2ShotAge(Player player) => (int)typeof(Player)
        .GetField("shotFrameCounter", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(player)!;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2DashFiringTimerHoldsTheAirExitAndUsesTheRecoveryFallRow(bool steer)
    {
        var player = PrepareX2Departure(BaseEngine.CrystalHunterWeaponId);
        engine.PlayerBuster = BusterProfile.X2;
        engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X2));
        player.Origin = (128, 110);
        player.ClearFloorContact();
        player.Fall();
        for (int tick = 0; tick < 7; tick++) player.Tick(Keys.DASH | Keys.RIGHT, true);
        for (int tick = 0; tick < 5; tick++) player.Tick(Keys.DASH | Keys.RIGHT | Keys.SHOT, true);
        Assert.True(player.AirDashing && player.Shooting);
        Assert.Equal(5, X2ShotAge(player));
        var held = Keys.SHOT | (steer ? Keys.RIGHT : Keys.NONE);
        player.Tick(held, true);
        Assert.True(player.RecoveringAirDash);
        Assert.Equal(5, X2ShotAge(player));
        int age = 5;
        // Recovery moves through $B957 except on the steering or timer exit.
        if (!steer)
            for (int tick = 0; tick < 7; tick++)
            {
                player.Tick(held, true);
                Assert.True(player.RecoveringAirDash);
                Assert.Equal(++age, X2ShotAge(player));
            }
        player.Tick(held, true);
        Assert.False(player.RecoveringAirDash);
        Assert.Equal(age, X2ShotAge(player));
        for (; age < 16; age++)
        {
            player.Tick(held, true);
            Assert.True(player.Shooting);
            Assert.Equal((byte)0x1B, player.AirPresentation?.Image);
        }
        player.Tick(held, true);
        Assert.False(player.Shooting);
    }

    [Fact]
    public void X2DashFiringTimerHoldsOnlyTheJumpRequestBeforeRegularRise()
    {
        var player = PrepareX2Departure(BaseEngine.CrystalHunterWeaponId);
        engine.PlayerBuster = BusterProfile.X2;
        for (int x = 48; x < 256; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 128), CollisionData.SOLID);
        player.Origin = (128, 111);
        player.ConfirmFloorContact();
        const Keys dash = Keys.DASH | Keys.RIGHT;
        player.Tick(dash, true);
        player.Tick(dash, true);
        player.Tick(dash | Keys.SHOT, true);
        Assert.Equal(1, X2ShotAge(player));
        const Keys rise = dash | Keys.JUMP | Keys.SHOT;
        player.Tick(rise, true);
        Assert.True(player.Jumping);
        Assert.Equal(1, X2ShotAge(player));
        for (int age = 2; age <= 16; age++)
        {
            player.Tick(rise, true);
            Assert.Equal(age, X2ShotAge(player));
            Assert.True(player.Shooting);
        }
        Assert.Equal((byte)0x22, player.AirPresentation?.Image);
        player.Tick(rise, true);
        Assert.False(player.Shooting);
        Assert.Equal((byte)0x19, player.AirPresentation?.Image);
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(2, false)]
    [InlineData(3, true)]
    [InlineData(4, false)]
    [InlineData(5, true)]
    public void X2DashFiringTimerBurnerExitRetainsTheExactOutgoingCell(int movements, bool left)
    {
        var (player, shot) = LaunchBurnerInAir(left);
        for (int i = 0; i < movements; i++)
        {
            player.Tick(Keys.NONE, true);
            AdvanceSpecialSlot(shot);
        }
        var outgoing = player.HorizontalDashPresentation;
        Assert.NotNull(outgoing);
        player.Tick(left ? Keys.RIGHT : Keys.LEFT, true);
        Assert.False(shot.Burning);
        Assert.True(player.RecoveringAirDash);
        Assert.Equal(outgoing?.Image, player.HorizontalDashPresentation?.Image);
        Assert.Equal(outgoing?.Ticks, player.HorizontalDashPresentation?.Ticks);
    }
}

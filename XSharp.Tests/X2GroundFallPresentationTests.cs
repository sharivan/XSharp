using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X2DashFallRequestHoldsTheShotThroughTheLastFiringWalkCell()
    {
        // Gator Capsule 683..701, translated by (-928, -608). Start a new
        // shot on the outgoing dash, with no prior projectile blocking charge.
        using var sheet = X2LadderSheet();
        engine.PlayerProfile = PlayerProfile.X2;
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((208, 320), CollisionData.SOLID);
        for (int x = 224; x <= 272; x += 16)
            layout.AddMap((x, 336), CollisionData.SOLID);
        static Vector Point(int x, int y) => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Origin = Point(57958, 77794);
        player.Dash(Direction.RIGHT, 9);
        player.Velocity = (player.Physics.DashSpeed, 0);
        player.ConfirmFloorContact();
        Assert.True(player.Landed);
        const Keys dash = Keys.RIGHT | Keys.DASH;
        player.PushKeys(dash);
        player.PushKeys(dash);
        player.Tick(dash | Keys.SHOT, true);
        player.Tick(dash | Keys.SHOT, true);
        Assert.Equal(Point(59728, 77794), player.Origin);
        Assert.False(player.Landed);
        Assert.True(player.HorizontalDashPresentation is { Image: 59, Ticks: 1 });
        Assert.Equal((byte)1, player.NativeWeaponChargeCounter);

        // $08:9CD8 skips $B930. Charge still sees the held button.
        player.Tick(dash | Keys.SHOT, true);
        Assert.True(player.Falling);
        Assert.Equal(Point(59728, 77794), player.Origin);
        Assert.True(player.HorizontalDashPresentation is { Image: 59, Ticks: 1 });
        Assert.Equal((byte)2, player.NativeWeaponChargeCounter);
        for (int age = 1; age <= 11; age++)
            player.Tick(Keys.RIGHT | (age <= 5 ? Keys.DASH : Keys.NONE) | (age <= 6 ? Keys.SHOT : Keys.NONE), true);
        Assert.True(player.Landed);
        Assert.Equal(Point(69463, 81762), player.Origin);
        Assert.True(player.AirPresentation is { Image: 36, Ticks: 1 });

        // At +$50 = 0 the firing row still selects $0E for three ticks.
        // Only $00 -> $FF switches to $04, restoring +$13 before advancing.
        for (int step = 1; step <= 4; step++)
        {
            player.Tick(Keys.RIGHT, true);
            Assert.True(player.WalkingOnly);
            Assert.Equal(Point(69463 + 376 * step, 81762), player.Origin);
            Assert.Equal(step <= 3, player.Shooting);
            Assert.Equal((byte)(step <= 2 ? 3 - step : 6 - step), player.WalkingPresentationTicks);
            CheckX2StandingCell(player, sheet, step <= 3 ? "ShootWalking" : "Walking", step <= 2 ? 0 : 1);
        }
        Assert.Equal(PlayerWeaponKind.Lemon, Assert.Single(shots));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2WalkFallRequestKeepsTheLastPhaseAndAdmitsTheOutgoingShot(bool fire)
    {
        // Gator Capsule 888..890 holds $07/2 at $08:9800. A shot
        // accepted at $97D8 rebinds that same walk phase before the exit.
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Walk(Direction.RIGHT);
        for (int i = 0; i < 11; i++)
            player.Tick(Keys.RIGHT, true);
        Assert.Equal(9, player.WalkingPresentationIndex);
        Assert.Equal((byte)2, player.WalkingPresentationTicks);
        player.Origin = (128, 180);
        player.ClearFloorContact();
        var start = player.Origin;
        player.Tick(Keys.RIGHT | (fire ? Keys.SHOT : Keys.NONE), true);
        var held = new Player.X1AirPose((byte)(fire ? 17 : 7), 2, fire ? "ShootWalking" : "Walking", 9);
        Assert.True(player.Falling);
        Assert.Equal(start, player.Origin);
        Assert.Equal(held, player.X2GroundRequestPresentation);
        Assert.Equal(held.Ticks, player.X2MovementRequestTicks);
        Assert.Equal(fire ? 1 : 0, shots.Count);
        CheckX2StandingCell(player, sheet, held.Sequence, held.Index);
        Assert.Equal(held, RestoreX2Clock(player).X2GroundRequestPresentation);

        player.Tick(Keys.RIGHT, true);
        Assert.Null(player.X2GroundRequestPresentation);
        Assert.Null(player.MovementRequestPresentation);
        Assert.True(player.Origin.Y > start.Y);
        Assert.Equal((byte)(fire ? 34 : 25), player.AirPresentation?.Image);
        Assert.Equal((byte)3, player.AirPresentation?.Ticks);
    }

    [Theory]
    [InlineData(PlayerState.STAND)]
    [InlineData(PlayerState.PRE_WALK)]
    [InlineData(PlayerState.WALK)]
    [InlineData(PlayerState.DASH)]
    public void X2LossOfSupportDoesNotExpireAnActiveZeroShotTimer(PlayerState state)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        for (int i = 0; i < 16; i++)
            player.Tick(i == 0 ? Keys.SHOT : Keys.NONE, true);
        Assert.True(player.Shooting);
        if (state == PlayerState.DASH)
            player.Dash(Direction.RIGHT);
        else if (state != PlayerState.STAND)
            player.Walk(Direction.RIGHT, state == PlayerState.PRE_WALK);
        player.Origin = (128, 180);
        player.ClearFloorContact();
        var input = state == PlayerState.STAND ? Keys.NONE : Keys.RIGHT;
        player.Tick(input, true);
        Assert.True(player.Falling);
        Assert.True(player.Shooting);
        player.Tick(input, true);
        Assert.False(player.Shooting);
        Assert.True(player.AirPresentation is { Image: 25, Ticks: 3 });
        Assert.Single(shots);
    }
}

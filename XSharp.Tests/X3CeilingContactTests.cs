using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareX3CeilingRise(int age, int speedX, int speedUp, bool withArms = false)
    {
        var core = new MMXCoreLoader();
        typeof(MMXCore).GetProperty("Type")!.SetValue(core, (byte)OriginalGame.X3);
        Set("mmx", core);
        engine.PlayerProfile = PlayerProfile.X3;
        for (int x = 208; x <= 272; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 224), CollisionData.SOLID);
        var player = withArms ? PrepareEquippedX3Arms() : engine.Entities.Create<Probe>().Target;
        if (withArms)
        {
            engine.EquipArmor(ArmorParts.Legs, new(OriginalGame.X3));
            player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
        }
        else
            player.Prepare(PlayerPhysicsProfile.MegaManX3);
        player.ClearFloorContact();
        player.SetAirSpeed(FixedSingle.FromSubpixels(System.Math.Abs(speedX)));
        player.AscendingJump(age);
        player.Direction = speedX < 0 ? Direction.LEFT : Direction.RIGHT;
        if (age < 8)
            player.SetFiringPose(PlayerState.JUMP, player.Direction, 0);
        player.Velocity = (FixedSingle.FromSubpixels(speedX), FixedSingle.FromSubpixels(-speedUp));
        player.PushKeys(Keys.JUMP | (speedX < 0 ? Keys.LEFT : Keys.RIGHT));
        return player;
    }

    [Theory]
    [InlineData(240, 147, 258, 172, -376, 275, 217, 11, 0x19, true)]
    [InlineData(246, 173, 260, 107, 885, 979, 216, 7, 0x18, false)]
    [InlineData(243, 78, 261, 126, -885, 1235, 235, 3, 0x17, true)]
    [InlineData(246, 30, 261, 114, -885, 1235, 223, 3, 0x17, true)]
    [InlineData(252, 111, 261, 28, -885, 1235, 137, 3, 0x17, true)]
    public void X3CeilingContactRetainsTheRiseUntilTheFallRequestAndThenRestartsGravity(
        int x, int sx, int y, int sy, int speedX, int speedUp, int correctedFraction, int age, int image, bool held)
    {
        // Translated center probes at Catfish heart 233, neons 272 and
        // Frost Shield 498, 3694 and 5132. All hit material $3B.
        var player = PrepareX3CeilingRise(age, speedX, speedUp);
        var vx = FixedSingle.FromSubpixels(speedX);
        var start = new Vector(FixedSingle.FromPixelsAndSubPixels(x, sx), FixedSingle.FromPixelsAndSubPixels(y, sy));
        player.Origin = start;
        var direction = speedX < 0 ? Keys.LEFT : Keys.RIGHT;
        player.Tick(direction | Keys.JUMP);
        var impact = new Vector(start.X + vx, FixedSingle.FromPixelsAndSubPixels(258, correctedFraction));
        var speed = new Vector(vx, FixedSingle.FromSubpixels(64 - speedUp));
        Assert.Equal(impact, player.Origin);
        Assert.Equal(speed, player.Velocity);
        Assert.True(player.BlockedUp);
        var pose = player.AirPresentation;
        Assert.True(pose is { Ticks: 1 } && pose.Value.Image == image);

        var continuation = direction | (held ? Keys.JUMP : Keys.NONE);
        player.Tick(continuation);
        Assert.True(player.Falling);
        Assert.Equal(impact, player.Origin);
        Assert.Equal(speed, player.Velocity);
        Assert.Equal(pose, player.AirPresentation);

        player.Tick(continuation);
        var fall = new Vector(vx, FixedSingle.FromSubpixels(64));
        Assert.Equal(impact + fall, player.Origin);
        Assert.Equal(fall, player.Velocity);
        Assert.True(player.AirPresentation is { Image: 0x19, Ticks: 3 });
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3CeilingContactAdvancesTheChargeClockOnTheStationaryFallRequest(bool holding)
    {
        // Heart tank 233..235 keeps a single stored shot. Neons 272..274
        // continues charging even though Jump is released on the request.
        var player = PrepareX3CeilingRise(11, -376, 275, withArms: true);
        player.Origin = new Vector(240, FixedSingle.FromPixelsAndSubPixels(258, 172));
        player.Tick(Keys.LEFT | Keys.JUMP);
        Assert.True(player.BlockedUp);
        var impact = player.Origin;
        player.RestoreNativeBusterCharge(holding
            ? new(0x48, 4, 4, 2, 2)
            : new(0, 0, 1, 1, 4, 0, 2));
        var input = Keys.LEFT | (holding ? Keys.SHOT : Keys.JUMP);
        player.PushKeys(input | Keys.JUMP);
        player.Tick(input);
        Assert.True(player.Falling);
        Assert.Equal(impact, player.Origin);
        Assert.Equal(holding
            ? new SnesBusterChargeControl.State(0x49, 4, 4, 1, 2)
            : new SnesBusterChargeControl.State(0, 0, 1, 2, 6, 0, 2), player.NativeBusterChargeState);
        player.Tick(input);
        Assert.Equal(holding
            ? new SnesBusterChargeControl.State(0x4A, 4, 4, 2, 0)
            : new SnesBusterChargeControl.State(0, 0, 1, 1, 6, 0, 2), player.NativeBusterChargeState);
    }

    [Fact]
    public void X3CeilingContactLeavesKickAndDashClearanceQueriesImmediate()
    {
        var player = PrepareX3CeilingRise(11, -376, 147);
        player.Origin = (250, 258);
        Assert.True(player.WorldCollider.BlockedUp);
        Assert.False(player.BlockedUp);

        var dash = new ArmorAirDashControl();
        Assert.True(dash.TryBegin(new(OriginalGame.X3), player.Physics.WalkingSpeed, false, player.Velocity, upward: true));
        player.RestoreArmorAirDash(dash.Snapshot);
        Assert.True(player.BlockedUp);
        player.RestoreArmorAirDash(default);
        Assert.False(player.BlockedUp);

        var kick = typeof(Player).GetProperty(nameof(Player.WallJumping))!;
        kick.SetValue(player, true);
        Assert.True(player.BlockedUp);
        kick.SetValue(player, false);
        Assert.False(player.BlockedUp);
        engine.PlayerProfile = PlayerProfile.Custom;
        Assert.True(player.BlockedUp);
    }

    [Fact]
    public void X3CeilingContactRequiresActualPenetrationBeforeRequestingFall()
    {
        var player = PrepareX3CeilingRise(11, -376, 147);
        player.Origin = new Vector(250, FixedSingle.FromPixelsAndSubPixels(258, 211));
        player.Tick(Keys.LEFT | Keys.JUMP);
        Assert.True(player.GoingUp);
        Assert.False(player.BlockedUp);
        Assert.Equal(FixedSingle.FromPixelsAndSubPixels(258, 128), player.Origin.Y);
        player.Tick(Keys.LEFT | Keys.JUMP);
        Assert.True(player.GoingUp);
        Assert.False(player.BlockedUp);
        Assert.Equal(FixedSingle.FromPixelsAndSubPixels(258, 109), player.Origin.Y);
    }
}

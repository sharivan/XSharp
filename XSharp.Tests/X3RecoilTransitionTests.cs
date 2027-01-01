using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe BeginX3SparkRecoil(bool left, bool airborne, bool firing)
    {
        var (_, spark) = PrepareCrablasterSpark(0x1498, 208, 0xF4, 0x50, 22);
        // The spark host centers the camera over its own small test map.
        // The translated floor has to remain inside the active scene.
        engine.Camera.SetOrigin((128, 256), false);
        var sheet = X2LadderSheet();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.NONE);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        player.Health = 22;
        player.EnableDamage();
        if (firing)
            SetX3FiringTimer(player, 14);
        player.SetFiringPose(airborne ? PlayerState.FALL : PlayerState.JUMP, Direction.RIGHT, 0);
        player.Origin = airborne ? new Vector(72.92578125, 251.2265625) : new Vector(72.6484375, 303.234375);
        if (airborne)
            player.ClearFloorContact();
        else
            player.ConfirmFloorContact();
        player.Velocity = (0, FixedSingle.FromSubpixels(airborne ? 192 : -1363));
        var incoming = (player.State, player.Origin, player.Velocity);
        spark.Origin = player.Origin + (left ? -6 : 6, -20);
        spark.Hurt(player, spark.ContactDamage);
        Assert.Equal(19, player.Health.Floor());
        Assert.Equal(incoming, (player.State, player.Origin, player.Velocity));
        Assert.Same(sheet, player.CurrentAnimation.SpriteSheet);
        return player;
    }

    [Theory]
    [InlineData(false, false, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, true, true)]
    public void X3SparkRecoilOnFloorKeepsTheImpulseThroughTheIdleRequest(bool left, bool firing, bool animate)
    {
        var player = BeginX3SparkRecoil(left, false, firing);
        using var sheet = player.CurrentAnimation.SpriteSheet;
        var start = player.Origin;
        var vx = FixedSingle.FromSubpixels(left ? 138 : -138);
        for (int age = 1; age <= 30; age++)
        {
            player.Tick(Keys.NONE, animate);
            Assert.True(player.TakingDamage, $"Recoil age {age}");
            Assert.Equal(age, player.TakingDamageFrameCounter);
            Assert.Equal(firing, player.Shooting);
            // The two adjacent image-52 cells each run once. Entering
            // the last image ends recoil on the next controller visit.
            (int image, int ticks) = age switch
            {
                <= 4 => (51, 5 - age),
                <= 6 => (52, 1),
                <= 16 => (((age - 7) & 2) == 0 ? 53 : 52, 1 + (age & 1)),
                <= 29 => (52, 30 - age),
                _ => (51, 4)
            };
            var recoil = Assert.IsType<Player.X1AirPose>(player.X3RecoilPresentation);
            Assert.Equal(image, recoil.Image);
            Assert.Equal(ticks, recoil.Ticks);
            Assert.Equal(start.X + (age - 1) * vx, player.Origin.X);
            if (age == 1)
            {
                Assert.Equal(start, player.Origin);
                Assert.Equal(new Vector(vx, -2), player.Velocity);
            }
        }

        var last = player.Origin;
        var speed = player.Velocity;
        player.Tick(Keys.NONE, animate);
        Assert.True(player.Standing);
        Assert.Equal(last, player.Origin);
        Assert.Equal(speed, player.Velocity);
        Assert.Equal(60, player.RemainingInvincibilityFrames);
        Assert.True(player.MovementRequestPresentation is { Image: 51 });
        Assert.Equal((byte)4, player.X3MovementRequestTicks);
        Assert.Null(player.X3RecoilPresentation);
        CheckX2StandingCell(player, sheet, "TakingDamage", 26);
        player.Tick(Keys.NONE, animate: true);
        Assert.Null(player.MovementRequestPresentation);
        Assert.Equal(last, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(firing, player.Shooting);
        Assert.Equal(firing ? "Shooting" : "Stand", player.CurrentAnimationName);
        Assert.Equal(0, player.CurrentAnimation.CurrentFrame);
        player.Tick(Keys.NONE, animate: true);
        Assert.False(player.Shooting);
        Assert.Equal("Stand", player.CurrentAnimationName);
        Assert.Equal(0, player.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3SparkRecoilClearsGroundedVerticalSpeedBeforeGravity(bool left)
    {
        var player = BeginX3SparkRecoil(left, false, true);
        using var sheet = player.CurrentAnimation.SpriteSheet;
        for (int age = 1; age <= 17; age++)
            player.Tick(Keys.NONE);
        Assert.Equal((FixedSingle)2, player.Velocity.Y);
        var vx = FixedSingle.FromSubpixels(left ? 138 : -138);
        player.Tick(Keys.NONE);
        Assert.Equal(new Vector(vx, 0.25), player.Velocity);
        Assert.Equal((FixedSingle)303.484375, player.Origin.Y);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void X3SparkRecoilInAirResumesFallingWithoutAnExtraStep(bool left, bool animate)
    {
        var player = BeginX3SparkRecoil(left, true, false);
        using var sheet = player.CurrentAnimation.SpriteSheet;
        var start = player.Origin;
        var vx = FixedSingle.FromSubpixels(left ? 138 : -138);
        for (int age = 1; age <= 30; age++)
        {
            player.Tick(Keys.NONE, animate);
            Assert.True(player.TakingDamage, $"Recoil age {age}");
        }
        Assert.Equal(start + new Vector(29 * vx, 50.75), player.Origin);
        Assert.Equal(new Vector(vx, 5.25), player.Velocity);
        Assert.True(player.X3RecoilPresentation is { Image: 51, Ticks: 4 });
        var before = (player.Origin, player.Velocity);
        player.Tick(Keys.NONE, animate);
        Assert.True(player.Falling);
        Assert.Equal(before, (player.Origin, player.Velocity));
        Assert.Equal(60, player.RemainingInvincibilityFrames);
        Assert.True(player.AirPresentation is { Image: 25, Ticks: 4 });
        player.Tick(Keys.NONE, animate: true);
        Assert.Equal(new Vector(0, 5.5), player.Velocity);
        Assert.True(player.AirPresentation is { Image: 25, Ticks: 3 });
        Assert.Equal((FixedSingle)303.4765625, player.Origin.Y);
        player.Tick(Keys.NONE, animate: true);
        Assert.True(player.Landing);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3SparkRecoilInAirBindsNeutralFallBeforeClearingTheFiringSelector(bool lateArm)
    {
        var player = BeginX3SparkRecoil(left: false, airborne: true, firing: true);
        using var sheet = player.CurrentAnimation.SpriteSheet;
        for (int age = 1; age <= 30; age++)
        {
            player.Tick(Keys.NONE, animate: true);
            if (age == 1 && lateArm)
                SetX3FiringTimer(player, 1);
        }

        player.Tick(Keys.NONE, animate: true);
        Assert.True(player.Falling && player.Shooting);
        Assert.True(player.AirPresentation is { Image: 25, Ticks: 4 });
        player.RestoreX3ArmorFollowers(new byte[8192], engine.PlayerArmorEquipment);
        player.AdvanceX3ArmorFollowers();
        Assert.False(player.X3Followers.PlayerPending);
        player.Tick(Keys.NONE, animate: true);
        Assert.Equal(lateArm, player.Shooting);
        Assert.True(player.AirPresentation is { Image: 25, Ticks: 3 });
        player.AdvanceX3ArmorFollowers();
        Assert.Equal(!lateArm, player.X3Followers.PlayerPending);
        player.Tick(Keys.NONE, animate: true);
        Assert.True(player.Landing);
        Assert.False(player.Shooting);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3RecoilBlinkReadsProtectionBeforeThePlayerDispatch(bool airborne)
    {
        var player = BeginX3SparkRecoil(left: false, airborne, firing: false);
        using var sheet = player.CurrentAnimation.SpriteSheet;
        for (int age = 1; age <= 30; age++)
            player.Tick(Keys.NONE);
        for (int step = 0; step <= 61; step++)
        {
            player.PushKeys(Keys.NONE);
            AdvanceSparkActor(player);
            Assert.Equal(System.Math.Max(0, 60 - step), player.RemainingInvincibilityFrames);
            Assert.Equal(step < 60 && (step & 1) != 0, player.InvisibleOnNextFrame);
        }
    }

    [Fact]
    public void X3SparkRecoilProtectsTheExitPassBeforeAcceptingSteering()
    {
        // Frost Shield 3213..3215. The first leftward request reloads
        // the neutral row on +$50 underflow, holding its full 80 ticks.
        var player = BeginX3SparkRecoil(left: false, airborne: false, firing: false);
        using var sheet = player.CurrentAnimation.SpriteSheet;
        for (int age = 1; age <= 30; age++)
            player.Tick(Keys.NONE);
        var atRest = player.Origin;
        player.RestoreX3ArmorFollowers(new byte[8192], engine.PlayerArmorEquipment);
        for (int step = 0; step < 3; step++)
        {
            player.PushKeys(Keys.LEFT);
            // Use the complete actor pass here. A Probe.Tick skips
            // Sprite.OnPostThink, where invincibility normally advances.
            AdvanceSparkActor(player);
            Assert.Equal(60 - step, player.RemainingInvincibilityFrames);
            Assert.Equal(atRest, player.Origin);
            player.AdvanceX3ArmorFollowers();
            Assert.Equal(step == 2, player.X3Followers.PlayerPending);
            Assert.Equal(step < 2, player.Standing);
            Assert.Equal(step < 2 ? Direction.RIGHT : Direction.LEFT, player.Direction);
        }
        Assert.True(player.PreWalking);
        Assert.True(player.MovementRequestPresentation is { Image: 0 });
        Assert.Equal((byte)80, player.X3MovementRequestTicks);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3BodyRecoilKeepsTheTerminalCellUntilIdleInitializes(bool firing)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var manager = new DemoGameManager("recoil", new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X3));
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.NONE);
        if (firing) SetX3FiringTimer(player, 14);
        player.StartRecoil();
        for (int age = 1; age <= 21; age++)
        {
            player.Tick(Keys.NONE, animate: true);
            Assert.True(player.TakingDamage);
            if (age == 7) CheckX2StandingCell(player, sheet, "TakingDamage", 6);
        }
        var last = player.Origin;
        player.Tick(Keys.NONE, animate: true);
        Assert.True(player.Standing);
        Assert.Equal(last, player.Origin);
        Assert.True(player.MovementRequestPresentation is { Image: 0x4D });
        Assert.Equal((byte)4, player.X3MovementRequestTicks);
        CheckX2StandingCell(player, sheet, "TakingDamage", 26);
        player.Tick(Keys.NONE, animate: true);
        Assert.Null(player.MovementRequestPresentation);
        Assert.Equal(last, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(firing ? "Shooting" : "Stand", player.CurrentAnimationName);
        Assert.Equal(0, player.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData("x1", false)]
    [InlineData("x2", false)]
    [InlineData("x3", true)]
    public void OrdinaryX3SparkRecoilDoesNotReplaceOtherProfiles(string profile, bool body)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerProfile = PlayerProfile.FromName(profile);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        if (body)
        {
            var manager = new DemoGameManager("recoil", new LevelDefinition("stage", () => new MemoryStream()));
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
            engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X3));
        }
        var physics = profile == "x1" ? PlayerPhysicsProfile.MegaManXStrict : PlayerPhysicsProfile.FromName(profile);
        var player = StandingPlayer(physics, Keys.NONE);
        player.StartRecoil();
        player.Tick(Keys.NONE, animate: true);
        Assert.True(player.TakingDamage);
        Assert.Equal(profile == "x1", player.X1RecoilPresentation.HasValue);
        Assert.Null(player.X3RecoilPresentation);
        Assert.Null(player.MovementRequestPresentation);
    }
}

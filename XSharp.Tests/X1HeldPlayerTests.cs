using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Minibosses.ThunderSlimer;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Claw = XSharp.Enemies.X1.SkyClaw;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private T HeldField<T>(string name) => (T)typeof(BaseEngine)
        .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;

    private Probe PrepareHeldPlayer()
    {
        Set("playerProfile", PlayerProfile.X1);
        var actions = HeldField<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(Claw), typeof(ThunderSlimer), typeof(SlimerProjectile) })
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };

        var sheet = HeldField<List<SpriteSheet>>("spriteSheets")[0];
        foreach (string name in new[] { "TakingDamage", "Shooting", "ShootJumping", "ShootWalking", "ShootDashing", "ShootFalling" })
            sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 4, true);
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict, Keys.NONE);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        player.Visible = true;
        player.EnableDamage();
        player.Direction = Direction.RIGHT;
        return player;
    }

    private IX1SkyClawServices CaptureWithClaw(Probe player, bool place = true)
    {
        var claw = engine.Entities.Create<Claw>().Target;
        claw.Alive = true;
        var services = (IX1SkyClawServices)claw;
        Assert.True(services.CapturePlayer());
        if (place) services.PlaceCapturedPlayer(player.Origin, 0);
        Assert.Same(claw, player.CaptureOwner);
        return services;
    }

    [Fact]
    public void X1HeldSkyClawAcceptsBusterAndTurnWithoutLettingThePlayerMoveTheAnchor()
    {
        var player = PrepareHeldPlayer();
        var requests = ObserveX1LemonRequests();
        var claw = CaptureWithClaw(player);
        var held = player.Origin;
        player.Tick(Keys.LEFT | Keys.SHOT, true);
        Assert.Single(requests);
        Assert.True(player.Shooting);
        Assert.False(player.TakingDamage);
        Assert.Equal(Direction.LEFT, player.Direction);
        Assert.True(player.Visible && player.Static && player.Animating);
        Assert.Equal(held, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        var firing = player.CurrentAnimationName;
        claw.PlaceCapturedPlayer(held + (1, 0), 1);
        Assert.Equal(firing, player.CurrentAnimationName);
        Assert.True(player.Shooting);
        Assert.Equal(held + (1, 0), player.Origin);
        Assert.True(claw.NewPlayerInput);
        player.Tick(Keys.LEFT | Keys.SHOT, true);
        Assert.False(claw.NewPlayerInput);
        Assert.Single(requests);
        claw.ReleasePlayer();
        Assert.False(player.IsCaptured || player.Static);
        Assert.True(player.Falling);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
    }

    [Fact]
    public void X1HeldSkyClawAllowsAnEscapeGestureWithoutApplyingAJumpImpulse()
    {
        var player = PrepareHeldPlayer();
        var claw = CaptureWithClaw(player, place: false);
        var held = player.Origin;
        player.Tick(Keys.JUMP, true);
        Assert.True(player.Jumping);
        Assert.Equal(held, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        claw.PlaceCapturedPlayer(held, 0);
        Assert.False(player.TakingDamage);
        player.Tick(Keys.NONE, true);
        Assert.False(player.Jumping);
        Assert.True(player.IsCaptured && player.Animating);
    }

    [Theory]
    [InlineData(Keys.NONE)]
    [InlineData(Keys.LEFT)]
    [InlineData(Keys.RIGHT | Keys.SHOT)]
    public void X1HeldSkyClawKeepsTheFreeFallPoseAboveTheGround(Keys input)
    {
        var player = PrepareHeldPlayer();
        var requests = ObserveX1LemonRequests();
        var claw = CaptureWithClaw(player);
        var held = player.Origin - (0, 11);
        claw.PlaceCapturedPlayer(held, 0);
        for (int i = 0; i < 20; i++)
        {
            player.Tick(input, true);
            Assert.True(player.Falling);
            Assert.Equal(player.Shooting ? "ShootFalling" : "Falling", player.CurrentAnimationName);
            Assert.Equal(held, player.Origin);
            Assert.True(player.IsCaptured && player.Animating);
            claw.PlaceCapturedPlayer(held, i & 1);
        }
        Assert.Equal(input == (Keys.RIGHT | Keys.SHOT) ? 1 : 0, requests.Count);
        claw.ReleasePlayer();
        Assert.False(player.IsCaptured);
        Assert.True(player.Falling);
    }

    private SlimerProjectile LaunchSlime(Probe player)
    {
        var sheets = HeldField<List<SpriteSheet>>("spriteSheets");
        void SheetFor(string key, int frames)
        {
            var sheet = new Sheet();
            var sequence = sheet.AddFrameSquence("Original");
            for (int i = 0; i < frames; i++)
                sequence.AddFrame(new Box(0, 0, 16, 16), new Box(-8, -8, 16, 16));
            HeldField<Dictionary<string, int>>("spriteSheetsByName")[key] = sheets.Count;
            sheets.Add(sheet);
        }
        SheetFor(BaseEngine.SlimerSheet, 32);
        SheetFor(BaseEngine.SlimerGooSheet, 24);
        using var stream = typeof(ThunderSlimerTests).Assembly.GetManifestResourceStream("Objects/X1/ThunderSlimer.bin");
        using var palette = typeof(ThunderSlimerTests).Assembly.GetManifestResourceStream("Objects/X1/ThunderSlimerPalette.bin");
        Set("slimerScripts", BaseEngine.ReadSlimer(stream!, palette!).Scripts);
        var actor = engine.Entities.Create<ThunderSlimer>().Target;
        actor.Alive = true;
        actor.Origin = player.Origin + (20, 22);
        Assert.True(SlimerProjectile.Emit(actor, 0, false));
        var shot = Assert.Single(engine.Entities.OfType<SlimerProjectile>());
        shot.NotifySpawn();
        shot.PostSpawn();
        return shot;
    }

    private static void VisitSlime(SlimerProjectile shot)
    {
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
    }

    [Fact]
    public void X1HeldSlimeRetainsTheBusterAndSteeringFromTheFirstPlayerVisit()
    {
        var player = PrepareHeldPlayer();
        var requests = ObserveX1LemonRequests();
        var shot = LaunchSlime(player);
        VisitSlime(shot);
        Assert.Same(shot, player.CaptureOwner);
        var held = player.Origin;
        player.Tick(Keys.LEFT | Keys.SHOT | Keys.JUMP, true);
        Assert.Single(requests);
        Assert.True(player.Shooting && player.Jumping && player.Animating);
        Assert.Equal(Direction.LEFT, player.Direction);
        Assert.Equal(held, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.True(player.Visible && player.Static);
        VisitSlime(shot);
        Assert.Same(shot, player.CaptureOwner);
        Assert.True(player.Shooting);
        Assert.Equal(shot.Origin.RoundToFloor() - (0, 8), player.Origin.RoundToFloor());
        shot.Kill();
        player.Tick(Keys.NONE);
        Assert.False(player.IsCaptured || player.Static);
        Assert.True(player.Visible && player.Animating);
    }

    [Fact]
    public void X1HeldSlimeCopiesIntegerWordsAndPreservesEachActorsOwnFractions()
    {
        var player = PrepareHeldPlayer();
        player.Origin += (0.25, 0.125);
        var shot = LaunchSlime(player);
        VisitSlime(shot);
        Assert.Same(shot, player.CaptureOwner);
        var fractions = shot.Origin - shot.Origin.RoundToFloor();
        VisitSlime(shot);
        Assert.Equal(fractions, shot.Origin - shot.Origin.RoundToFloor());
        Assert.Equal(new Vector(0.25, 0.125), player.Origin - player.Origin.RoundToFloor());
        Assert.Equal(shot.Origin.RoundToFloor() - (0, 8), player.Origin.RoundToFloor());
    }

    [Theory]
    [InlineData(Keys.JUMP)]
    [InlineData(Keys.NONE)]
    [InlineData(Keys.LEFT)]
    public void X1HeldSlimeReturnsToTheFloorEvenWithJumpHeld(Keys next)
    {
        var player = PrepareHeldPlayer();
        var shot = LaunchSlime(player);
        VisitSlime(shot);
        for (int i = 0; i < 30 && shot.Hitbox.Width == 14; i++)
            VisitSlime(shot);
        Assert.Equal(18, shot.Hitbox.Width.Floor());
        for (int i = 0; i < 9; i++)
        {
            player.Tick(i == 0 ? Keys.JUMP : next, true);
            VisitSlime(shot);
            Assert.True(player.IsCaptured);
            Assert.Equal(303, player.Origin.Y.Floor());
            Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
            Assert.Equal(i == 0 ? PlayerState.JUMP : i == 1 ? PlayerState.FALL :
                next == Keys.LEFT ? PlayerState.WALK : i < 5 ? PlayerState.LAND : PlayerState.STAND, player.State);
        }
        player.Tick(Keys.NONE, true);
        VisitSlime(shot);
        player.Tick(Keys.JUMP, true);
        Assert.True(player.Jumping);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1HeldSlimeGroundBoxAndEscapeCounterUseTheNativeByteOrder(bool press)
    {
        var player = PrepareHeldPlayer();
        var shot = LaunchSlime(player);
        VisitSlime(shot);
        Assert.Same(shot, player.CaptureOwner);
        Assert.Equal(14, shot.Hitbox.Width.Floor());
        for (int i = 0; i < 30 && shot.Hitbox.Width == 14; i++) VisitSlime(shot);
        Assert.Equal(new Box(-9, 0, 18, 10), shot.Hitbox - shot.Origin);
        // First hold dispatch already spent one. Count down to six.
        for (int i = 0; i < 113; i++) VisitSlime(shot);
        Assert.Same(shot, player.CaptureOwner);
        if (press)
        {
            player.PushKeys(Keys.JUMP);
            VisitSlime(shot); // DEC to 5 then subtracting five reaches 0, without setting bit 7.
            Assert.Same(shot, player.CaptureOwner);
            player.PushKeys(Keys.JUMP);
            VisitSlime(shot); // No edge. DEC wraps from 0 to 255.
            Assert.Same(shot, player.CaptureOwner);
            player.PushKeys(Keys.LEFT);
            VisitSlime(shot); // Subtracting five from 254 sets bit 7.
        }
        else
        {
            for (int i = 0; i < 5; i++) VisitSlime(shot);
            Assert.Same(shot, player.CaptureOwner);
            VisitSlime(shot);
        }
        Assert.False(player.IsCaptured || player.Static);
        Assert.True(player.Visible);
    }
}

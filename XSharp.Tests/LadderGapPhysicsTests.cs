using Moq;
using Moq.Protected;
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

/// <summary>Runs production player input/physics and ROM collision cells with device-free animation resources.</summary>
public sealed partial class LadderGapPhysicsTests : IDisposable
{
    private readonly BaseEngine engine;

    public sealed class Probe : Player
    {
        internal override void PlaySound(string name, bool ignoreUpdatesUntilFinished = false)
        {
        }
        internal void DrawPose() => RenderAnimation(null!, CurrentAnimation);

        internal void EnableVehicleCollisions()
        {
            CheckCollisionWithWorld = true;
            CheckCollisionWithSolidSprites = true;
            CheckTouchingEntities = true;
        }

        internal void EnableDamage()
        {
            breakable = true;
        }

        internal void Prepare(PlayerPhysicsProfile profile)
        {
            OnCreateResources();
            CapturePhysics(profile);
            Health = 16;
            Alive = true;
            Animating = true;
            SetStandState();
        }
        internal void Fall()
        {
            SetState(PlayerState.FALL, Direction.RIGHT, 0);
        }

        internal void BeginTeleport(byte delay)
        {
            SpawnCollisionDelay = delay;
            OnSpawn();
        }
        internal void ClingToLadder()
        {
            SetState(PlayerState.LADDER, Direction.LEFT, 0);
        }

        internal void Slide(Direction direction)
        {
            SetState(PlayerState.WALL_SLIDE, direction, 0);
        }

        internal void StartLadderMount()
        {
            SetState(PlayerState.PRE_LADDER_CLIMB, Direction.LEFT, 0);
        }

        internal void Walk(Direction direction, bool preparing = false)
        {
            Direction = direction;
            SetState(preparing ? PlayerState.PRE_WALK : PlayerState.WALK, direction, 0);
            var speed = preparing ? Physics.PreWalkingSpeed : Physics.WalkingSpeed;
            SetAirSpeed(speed);
            Velocity = (direction == Direction.LEFT ? -speed : speed, 0);
        }
        internal void SetFiringPose(PlayerState state, Direction direction, int frame)
        {
            Direction = direction;
            SetState(state, direction, frame);
            CurrentAnimation.Start(frame);
        }
        internal void Dash(Direction direction, int age = 10)
        {
            Direction = direction;
            SetState(PlayerState.DASH, direction, 0);
            SetAirSpeed(Physics.DashSpeed);
            typeof(Player).GetField("dashFrameCounter", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(this, age);
            typeof(Player).GetField("dashReleased", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(this, false);
        }
        internal void SetAirSpeed(FixedSingle speed)
        {
            typeof(Player).GetField("baseHSpeed", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(this, speed);
        }

        internal int LandingUpdatesRemaining => (int) typeof(Player).GetField("landingFramesRemaining", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(this)!;
        internal FixedSingle AirSpeed => (FixedSingle) typeof(Player).GetField("baseHSpeed", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(this)!;
        internal void ClearFloorContact()
        {
            WasLanded = false;
        }

        internal void ConfirmFloorContact()
        {
            WasLanded = true;
        }

        internal Direction ResolvedWallContact
        {
            get => (Direction) typeof(Player).GetField("originalWallContact", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(this)!;
            set => typeof(Player).GetField("originalWallContact", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(this, value);
        }
        internal int WalkingResumeUpdates
        {
            get => WalkingResumeUpdatesRemaining;
            set => typeof(Player).GetProperty(nameof(WalkingResumeUpdatesRemaining))!.SetValue(this, value);
        }
        internal void AscendingJump(int age)
        {
            SetState(PlayerState.GOING_UP, Direction.RIGHT, 0);
            typeof(Player).GetField("jumping", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(this, true);
            typeof(Player).GetField("jumpingFrames", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(this, age);
        }
        internal void WalkingTransition(Direction direction, bool firing = false)
        {
            Direction = direction;
            SetState(PlayerState.PRE_WALK, direction, 0);
            if (firing)
                typeof(Player).GetProperty(nameof(Player.Shooting))!.SetValue(this, true);
            Velocity = (direction == Direction.LEFT ? -Physics.PreWalkingSpeed : Physics.PreWalkingSpeed, 0);
            OnAnimationEnd(CurrentAnimation);
            DoPhysics();
        }
        internal void StartRecoil()
        {
            Velocity = (Physics.RecoilSpeedX, Physics.RecoilSpeedY);
            SetState(PlayerState.TAKING_DAMAGE, Direction.RIGHT, 0);
        }

        internal void Tick(Keys input, bool animate = false)
        {
            PushKeys(input);
            OnThink();
            if (animate)
                OnPostRender();
            DoPhysics();
        }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void StrictX1WalkingStartWhileShootingUsesTheResumeTimer(bool left, bool resume)
    {
        ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Direction = left ? Direction.LEFT : Direction.RIGHT;
        player.Tick(Keys.SHOT, true);
        Assert.True(player.Shooting);
        player.WalkingResumeUpdates = resume ? 10 : 0;
        var origin = player.Origin;
        var input = Keys.SHOT | (left ? Keys.LEFT : Keys.RIGHT);
        player.Tick(input, true);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(!resume, player.PreWalking);
        Assert.Equal(resume, player.WalkingOnly);
        int sign = left ? -1 : 1;
        if (!resume)
        {
            for (int i = 1; i <= 4; i++)
            {
                player.Tick(input, true);
                Assert.True(player.PreWalking);
                Assert.Equal(origin.X + sign * i, player.Origin.X);
            }
            player.Tick(input, true);
            Assert.True(player.WalkingOnly);
            Assert.Equal(origin.X + sign * 4, player.Origin.X);
            Assert.Equal(sign * player.Physics.PreWalkingSpeed, player.Velocity.X);
        }
        var before = player.Origin;
        player.Tick(input, true);
        Assert.Equal(before.X + sign * player.Physics.WalkingSpeed, player.Origin.X);
        Assert.True(player.Shooting);
    }

    [Theory]
    [InlineData(2, 58)]
    [InlineData(4, 58)]
    [InlineData(5, 0)]
    public void StrictX1GroundGunUsesIdleHealthBeforeTheWalkRequest(int hp, byte expected)
    {
        var poses = new List<byte>();
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.X1ArmGunPose));
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        engine.HealthCapacity = 16;
        player.Health = hp;
        player.Tick(Keys.SHOT | Keys.RIGHT, true);
        Assert.True(player.PreWalking);
        Assert.Equal(expected, Assert.Single(poses));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StrictX1GroundGunSamplesWalkBeforeReleaseOrJump(bool jump)
    {
        var poses = new List<byte>();
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.X1ArmGunPose));
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Walk(Direction.RIGHT);
        // TAScar 68..83. The first shot changes tables at flag 2.
        for (int i = 68; i <= 82; i++)
            player.Tick(Keys.RIGHT | (i is 72 or 77 ? Keys.SHOT : Keys.NONE), true);
        player.Tick(Keys.SHOT | (jump ? Keys.JUMP | Keys.RIGHT : Keys.NONE), true);
        Assert.Equal(new byte[] { 22, 26, 30 }, poses);
        if (jump)
            Assert.True(player.Jumping);
        else
            Assert.True(player.Standing);
    }

    [Fact]
    public void StrictX1WalkKeepsTheRemainingPoseDurationWhenFiringMidFrame()
    {
        var poses = new List<byte>();
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.X1ArmGunPose));
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Walk(Direction.RIGHT);
        // TAScar 160..175. The first shot changes tables with two ticks left.
        for (int i = 160; i <= 175; i++)
            player.Tick(Keys.RIGHT | (i is 165 or 169 or 175 ? Keys.SHOT : Keys.NONE), true);
        Assert.Equal(new byte[] { 22, 26, 30 }, poses);
    }

    [Theory]
    [InlineData(3, 8)]
    [InlineData(4, 10)]
    [InlineData(7, 10)]
    [InlineData(8, 12)]
    [InlineData(12, 12)]
    public void StrictX1FallSamplesTheGunFlagBeforeTheNextAnimationStep(int elapsed, byte expected)
    {
        var poses = new List<byte>();
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.X1ArmGunPose));
        Probe player = engine.Entities.Create<Probe>(new { Origin = new Vector(128, 64) });
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Fall();
        for (int i = 0; i < elapsed; i++)
            player.Tick(Keys.NONE, true);
        player.Tick(Keys.SHOT, true);
        Assert.True(player.Falling);
        Assert.Equal(expected, Assert.Single(poses));
    }

    [Fact]
    public void StrictX1GroundGunKeepsTheFiringWalkClockWhenTheButtonIsPressedAgain()
    {
        var poses = new List<byte>();
        ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.X1ArmGunPose));
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Tick(Keys.SHOT, true);
        player.Walk(Direction.LEFT);
        // Cars before Vile 437..448. Repeated shots do not restart the pose.
        for (int i = 437; i <= 448; i++)
            player.Tick(Keys.LEFT | (i is 440 or 444 or 448 ? Keys.SHOT : Keys.NONE), true);
        Assert.Equal(new byte[] { 0, 20, 22, 26 }, poses);
    }

    [Theory]
    [InlineData("x1-strict", true)]
    [InlineData("x1-strict", false)]
    [InlineData("x3", true)]
    [InlineData("x3", false)]
    public void WalkAgainstASideCancelsFastResume(string profile, bool left)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.FromName(profile));
        var direction = left ? Direction.LEFT : Direction.RIGHT;
        var keys = left ? Keys.LEFT : Keys.RIGHT;
        player.Walk(direction);
        player.WalkingResumeUpdates = 8;
        player.ResolvedWallContact = direction;
        player.PushKeys(keys);
        player.PushKeys(keys);
        var origin = player.Origin;
        player.Tick(keys);
        Assert.True(player.Standing);
        Assert.Equal(0, player.WalkingResumeUpdates);
        player.ResolvedWallContact = Direction.NONE;
        player.Tick(keys);
        Assert.True(player.PreWalking);
        Assert.Equal(origin, player.Origin);
    }

    [Fact]
    public void StrictX1RecoilAdvancesHeldBusterCharge()
    {
        engine.PlayerBuster = XSharp.Engine.Players.BusterProfile.X1;
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        PutCommandPlayerOnFloor(player);
        player.StartRecoil();
        for (int tick = 0; tick < 10; tick++)
            player.Tick(Keys.SHOT);

        Assert.True(player.TakingDamage);
        Assert.Equal(171, player.X1BusterChargeState.Countdown);
    }

    [Fact]
    public void StrictX1RecoilExitUsesTheControllerClockAndRetainsIncomingSpeed()
    {
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        PutCommandPlayerOnFloor(player);
        player.StartRecoil();
        for (int tick = 1; tick <= 30; tick++)
        {
            player.Tick(Keys.NONE, animate: true);
            Assert.True(player.TakingDamage, $"Recoil ended at tick {tick}");
        }

        var previous = player.Origin;
        var speed = player.Velocity;
        player.Tick(Keys.NONE, animate: true);
        Assert.True(player.Standing);
        Assert.Equal(previous, player.Origin);
        Assert.Equal(speed, player.Velocity);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PenguinDashEdgeTestsJumpBeforeSupportLoss(bool jump)
    {
        // Ending input 96, translated by whole tiles. The dash has cleared the lip.
        engine.World.ForegroundLayout.AddMap((112, 144), CollisionData.SOLID);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Dash(Direction.RIGHT, 9);
        player.Velocity = (player.Physics.DashSpeed, 0);
        player.Origin = (FixedSingle.FromSubpixels(1575331) - 6016, FixedSingle.FromSubpixels(143354) - 432);
        var start = player.Origin;
        Assert.False(player.Landed);
        var held = Keys.RIGHT | Keys.DASH;
        player.PushKeys(held);
        player.PushKeys(held);
        player.Tick(jump ? held | Keys.JUMP : held);
        Assert.Equal(start, player.Origin);
        if (!jump)
        {
            Assert.True(player.Falling);
            player.Tick(held | Keys.JUMP);
            Assert.True(player.Falling);
            Assert.Equal(start + (FixedSingle.FromSubpixels(885), FixedSingle.FromSubpixels(64)), player.Origin);
            return;
        }
        Assert.True(player.Jumping);
        Assert.Equal(FixedSingle.FromSubpixels(-1363), player.Velocity.Y);
        Assert.Equal((FixedSingle)0, player.Velocity.X);
        player.Tick(held | Keys.JUMP);
        Assert.Equal(start + (FixedSingle.FromSubpixels(885), FixedSingle.FromSubpixels(-1299)), player.Origin);
    }

    private sealed class Sheet : SpriteSheet
    {
        public override Frame AddFrame(Box box, Box hitbox)
        {
            var frame = CreateFrame(frames.Count, box, hitbox, null!, true);
            frames.Add(frame);
            return frame;
        }
    }

    public LadderGapPhysicsTests()
    {
        var mock = new Mock<BaseEngine>();
        mock.Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        engine = mock.Object;
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        typeof(BaseEngine).GetProperty("Entities")!.SetValue(engine, new EntityFactory());
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(3, 3));
        Set("precachedPalettesByName", new Dictionary<string, int>());
        var sheet = new Sheet();
        foreach (string name in new[] { "Spawn", "SpawnEnd", "Stand", "PreWalking", "Walking", "Jumping", "GoingUp", "Falling", "Landing", "LadderMoving", "PreLadderClimbing", "TopLadderClimbing", "TopLadderDescending", "WallSliding", "WallJumping", "PreDashing", "Dashing", "PostDashing", "Dying" })
            sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX,
                name is "PreLadderClimbing" or "PostDashing" or "TopLadderDescending" or "TopLadderClimbing" ? 8 : name == "PreWalking" ? 5 : 4,
                name is not ("PreLadderClimbing" or "PostDashing" or "TopLadderDescending" or "TopLadderClimbing"));
        var effects = new Sheet();
        effects.AddFrameSquence("DashSmokeEffect").AddFrame(new Box(0, 0, 16, 16), Consts.HITBOX, 4, true);
        effects.AddFrameSquence("WallKickEffect").AddFrame(new Box(0, 0, 16, 16), Consts.HITBOX, 4, true);
        effects.AddFrameSquence("PreDashSparkEffect").AddFrame(new Box(0, 0, 16, 16), Consts.HITBOX, 2, true);
        effects.AddFrameSquence("DashSparkEffect").AddFrame(new Box(0, 0, 16, 16), Consts.HITBOX, 4, true);
        Set("spriteSheetsByName", new Dictionary<string, int> { ["X"] = 0, ["X Effects"] = 1 });
        Set("spriteSheets", new List<SpriteSheet> { sheet, effects });
        Set("spawnedEntities", new EntitySet<Entity>());
        Set("removedEntities", new EntitySet<Entity>());
        Set("partition", new Partition<Entity>(new Box(0, 0, 768, 768), 3, 3));
        Set("precacheActions", new Dictionary<string, PrecacheAction>
        {
            [typeof(Probe).AssemblyQualifiedName!] = new PrecacheAction(typeof(Probe)) { Called = true },
            [typeof(Camera).AssemblyQualifiedName!] = new PrecacheAction(typeof(Camera)) { Called = true },
            [typeof(DashSmokeEffect).AssemblyQualifiedName!] = new PrecacheAction(typeof(DashSmokeEffect)) { Called = true },
            [typeof(WallKickEffect).AssemblyQualifiedName!] = new PrecacheAction(typeof(WallKickEffect)) { Called = true },
            [typeof(SpriteEffect).AssemblyQualifiedName!] = new PrecacheAction(typeof(SpriteEffect)) { Called = true },
            [typeof(DashSparkEffect).AssemblyQualifiedName!] = new PrecacheAction(typeof(DashSparkEffect)) { Called = true }
        });
        Camera camera = engine.Entities.Create<Camera>(new
        {
            Width = (FixedSingle) 512,
            Height = (FixedSingle) 512
        });
        camera.NoConstraints = true;
        camera.SetOrigin(new Vector(256, 384), false);
        Set("camera", engine.Entities.GetReferenceTo(camera));
        engine.NoCameraConstraints = true;
    }

    private void Set(string name, object value)
    {
        typeof(BaseEngine).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, value);
    }

    [Theory]
    [InlineData(6, 32, 160, true)]
    [InlineData(7, 64, 176, true)]
    [InlineData(6, 32, 160, false)]
    [InlineData(7, 64, 176, false)]
    public void X1CheckpointTeleportDelayPassesTheUpperPlatformAndLandsOnTheIntendedFloor(int level, int upper, int lower, bool applyDelay)
    {
        using var data = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X1", "checkpoint-spawn.json")));
        var stage = data.RootElement.GetProperty("stages").EnumerateArray().Single(s => s.GetProperty("level").GetInt32() == level);
        foreach (var cell in stage.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX;
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = new Vector(128, 0)
        });
        player.Prepare(PlayerPhysicsProfile.MegaManX);
        player.Origin = (128, 0);
        player.BeginTeleport(applyDelay ? (byte) stage.GetProperty("delay").GetInt32() : (byte) 0);
        for (int frame = 0; frame < 40 && player.PlayerSpawning; frame++)
        {
            player.Tick(Keys.NONE);
            if (applyDelay && frame < 8)
                Assert.False(player.CheckCollisionWithWorld);
        }
        Assert.False(player.PlayerSpawning);
        Assert.True(player.Landed);
        // The existing collider keeps one pixel of separation from flat world cells.
        Assert.Equal((FixedSingle) ((applyDelay ? lower : upper) - 1), player.CollisionBox.Bottom);
        if (applyDelay)
            Assert.True(player.Hitbox.Top > upper);
    }

    [Theory]
    [InlineData("x1")]
    [InlineData("x2")]
    [InlineData("x3")]
    [InlineData("legacy")]
    public void X1IntroTeleportLandsWhenTheCollisionDelayExpiresAtTheFloor(string profile)
    {
        using var data = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X1", "checkpoint-spawn.json")));
        var stage = data.RootElement.GetProperty("stages").EnumerateArray().Single(s => s.GetProperty("level").GetInt32() == 0);
        foreach (var cell in stage.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        engine.PlayerPhysics = PlayerPhysicsProfile.FromName(profile);
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = new Vector(128, 0)
        });
        player.Prepare(engine.PlayerPhysics);
        player.Origin = (128, 0);
        player.BeginTeleport((byte) stage.GetProperty("delay").GetInt32());
        var trace = new List<string>();
        for (int frame = 0; frame < 40 && player.PlayerSpawning; frame++)
        {
            player.Tick(Keys.NONE);
            trace.Add($"{frame}: y={player.Origin.Y}, bottom={player.CollisionBox.Bottom}, collision={player.CheckCollisionWithWorld}, landed={player.Landed}, vy={player.Velocity.Y}");
        }
        Assert.True(!player.PlayerSpawning, string.Join(Environment.NewLine, trace));
        Assert.True(player.Landed);
        Assert.Equal((FixedSingle) 127, player.CollisionBox.Bottom);
    }

    [Theory]
    [InlineData(14, 128)]
    [InlineData(0, 128)]
    [InlineData(14, 160)]
    public void StrictX1TeleportClampsOnContactAndEndsBeamOnFollowingTick(byte delay, int floor)
    {
        engine.World.ForegroundLayout.AddMap((128, floor), CollisionData.SOLID);
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
        Probe player = engine.Entities.Create<Probe>(new { Origin = new Vector(128, 0) });
        player.Prepare(engine.PlayerPhysics);
        player.Origin = (128, 0);
        player.BeginTeleport(delay);

        // X1 Intro 248..250: timer 1 -> 0, contact at Y=367,
        // then transition from step 2 to step 4 with VY still +8.
        int contact = (floor - 16) / 8;
        for (int tick = 1; tick <= contact + 1; tick++)
        {
            player.Tick(Keys.NONE, true);
            Assert.Equal((FixedSingle)System.Math.Min(tick * 8, floor - 17), player.Origin.Y);
            Assert.Equal(tick >= delay, player.CheckCollisionWithWorld);
            Assert.Equal(tick > contact ? PlayerState.SPAWN_END : PlayerState.SPAWN, player.State);
            Assert.Equal((FixedSingle)8, player.Velocity.Y);
        }
    }

    [Fact]
    public void TeleportWithoutSupportDiesAtTheOrdinaryAbyssBoundary()
    {
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = new Vector(128, 0)
        });
        player.Prepare(PlayerPhysicsProfile.MegaManX);
        player.Origin = (128, 0);
        player.BeginTeleport(14);
        for (int frame = 0; frame < 100 && !player.Dying; frame++)
            player.Tick(Keys.NONE);
        Assert.True(player.DeadByAbiss);
        Assert.True(player.Dying);
        Assert.Equal((FixedSingle) 0, player.Health);
    }

    [Fact]
    public void ZeroTeleportDelayRetainsImmediateFloorCollision()
    {
        engine.World.ForegroundLayout.AddMap((128, 64), CollisionData.SOLID);
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = new Vector(128, 0)
        });
        player.Prepare(PlayerPhysicsProfile.Legacy);
        player.Origin = (128, 0);
        player.BeginTeleport(0);
        for (int frame = 0; frame < 16 && player.PlayerSpawning; frame++)
            player.Tick(Keys.NONE);
        Assert.False(player.PlayerSpawning);
        Assert.Equal((FixedSingle) 63, player.CollisionBox.Bottom);
    }

    private JsonDocument LoadGeometry()
    {
        var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-jumps.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        return fixture;
    }

    private static Keys Input(JsonElement row)
    {
        string buttons = row.GetProperty("buttons").GetString()!;
        return (buttons[7] == '.' ? Keys.NONE : Keys.JUMP) |
               (buttons[9] == '.' ? Keys.NONE : Keys.DASH) |
               (buttons[2] == '.' ? Keys.NONE : Keys.LEFT) |
               (buttons[3] == '.' ? Keys.NONE : Keys.RIGHT);
    }

    private Probe FallingPlayer(JsonElement initial, PlayerPhysicsProfile profile)
    {
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = new Vector(
            FixedSingle.FromSubpixels(initial.GetProperty("x").GetInt32()), FixedSingle.FromSubpixels(initial.GetProperty("y").GetInt32()))
        });
        player.Prepare(profile);
        // Preparation briefly uses standing support rules. An airborne source snapshot must retain its exact origin.
        player.Origin = (FixedSingle.FromSubpixels(initial.GetProperty("x").GetInt32()),
            FixedSingle.FromSubpixels(initial.GetProperty("y").GetInt32()));
        player.Fall();
        if (initial.GetProperty("vy").GetInt32() != 0)
            player.ClearFloorContact();
        player.Velocity = (FixedSingle.FromSubpixels(initial.GetProperty("vx").GetInt32()), -FixedSingle.FromSubpixels(initial.GetProperty("vy").GetInt32()));
        if (initial.TryGetProperty("wall_contact", out var contact))
            player.ResolvedWallContact = WallContact(contact.GetInt32());
        if (initial.TryGetProperty("walking_resume", out var resume))
            player.WalkingResumeUpdates = resume.GetInt32();
        player.PushKeys(Input(initial));
        player.PushKeys(Input(initial));
        return player;
    }

    private static Direction WallContact(int mask)
    {
        return ((mask & 1) != 0 ? Direction.RIGHT : Direction.NONE) | ((mask & 2) != 0 ? Direction.LEFT : Direction.NONE);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void X2GapWallKickMatchesRecordedVerticalPositionAndSpeed(int caseIndex)
    {
        using var fixture = LoadGeometry();
        var trace = fixture.RootElement.GetProperty("cases")[caseIndex].GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        Assert.NotEqual(Direction.NONE, player.GetWallJumpDir());
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            int frame = row.GetProperty("frame").GetInt32();
            var expectedY = FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32());
            var expectedSpeed = -FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32());
            Assert.True(player.Origin.Y == expectedY, $"Movie frame {frame}: expected Y {expectedY.ToString()}, got {player.Origin.Y.ToString()}.");
            Assert.True(player.Velocity.Y == expectedSpeed, $"Movie frame {frame}: expected VY {expectedSpeed.ToString()}, got {player.Velocity.Y.ToString()}.");
        }
    }

    [Theory]
    [InlineData("x2")]
    [InlineData("x3")]
    public void FirstLandingMatchesOriginalDelayedContactAndPreservedFraction(string profile)
    {
        using var geometry = LoadGeometry();
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-first-landing.json")));
        engine.Camera.SetOrigin((256, 512), false);
        var trace = fixture.RootElement.GetProperty("trace");
        // Reuse the same flat-floor geometry for the X3 policy independently
        // verified at Catfish landings 323, 376 and 473.
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.FromName(profile));
        player.SetAirSpeed(player.Physics.DashSpeed);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            // This focused case ends before the recorded dash input starts another effect.
            if (row.GetProperty("frame").GetInt32() > 106)
                break;
            player.Tick(Input(row));
            Assert.Equal(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()), player.Origin.X);
            Assert.Equal(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()), player.Origin.Y);
            Assert.Equal(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()), player.Velocity.X);
            Assert.Equal(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()), player.Velocity.Y);
            Assert.Equal(row.GetProperty("floor_contact").GetBoolean(), player.Landed);
        }
    }

    [Fact]
    public void StagPlatformOverlapAcquiresContactBeforeTheFollowingWalkingUpdate()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "stag-platform-contact.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.AscendingJump(7);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            // Stop before the next dash creates effects; this case isolates floor acquisition.
            if (row.GetProperty("frame").GetInt32() > 137)
                break;
            player.Tick(Input(row));
            string frame = $"Stag movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + " X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
            Assert.True(row.GetProperty("floor_contact").GetBoolean() == player.Landed, frame + " floor contact");
        }
    }

    [Fact]
    public void StagSimultaneousDashJumpPreemptsTheImmediateWalkingJump()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "stag-platform-contact.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("dash_jump_trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.Walk(Direction.LEFT);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            string frame = $"Stag movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + " X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
        }
    }

    [Fact]
    public void StagRightmostFloorPixelAcquiresThePlatformOnTheOriginalUpdate()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "stag-right-floor-probe.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.AscendingJump(20);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            string frame = $"Stag movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + " X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
            Assert.True(row.GetProperty("floor_contact").GetBoolean() == player.Landed, frame + " floor contact");
        }
    }

    [Fact]
    public void StagLandingAgainstTheWallRetainsTheBlockedWalkingSpeedForOneUpdate()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "stag-right-floor-probe.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("blocked_landing_trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.AscendingJump(11);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            int frame = row.GetProperty("frame").GetInt32();
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, $"Stag {frame} X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, $"Stag {frame} Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, $"Stag {frame} VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, $"Stag {frame} VY");
            if (frame == 363)
                Assert.False(player.Standing);
            if (frame == 364)
                Assert.True(player.Standing);
        }
    }

    [Fact]
    public void StagDashLeavingThePlatformRequestsFallingWithoutMovingOnThatUpdate()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "stag-platform-contact.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("dash_edge_trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.Dash(Direction.LEFT, 1);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            int frame = row.GetProperty("frame").GetInt32();
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, $"Stag {frame} X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, $"Stag {frame} Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, $"Stag {frame} VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, $"Stag {frame} VY");
        }
    }

    [Fact]
    public void StagVerticalFallFromInsideTheFloorResolvesTheFullIntegerOverlap()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "stag-platform-contact.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("vertical_overlap_trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.AscendingJump(11);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            int frame = row.GetProperty("frame").GetInt32();
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, $"Stag {frame} X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, $"Stag {frame} Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, $"Stag {frame} VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, $"Stag {frame} VY");
        }
    }

    [Theory]
    [InlineData("wall_floor_snap_trace", 18, 1177)]
    [InlineData("wall_floor_touch_trace", 8, 1256)]
    public void StagWallSlideEntryAcquiresFloorAndRequestsIdleOnTheFollowingUpdate(string traceName, int jumpAge, int slideFrame)
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "stag-platform-contact.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty(traceName);
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.AscendingJump(jumpAge);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            int frame = row.GetProperty("frame").GetInt32();
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, $"Stag {frame} X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, $"Stag {frame} Y expected {row.GetProperty("y").GetInt32()}, actual {player.Origin.Y.RawValue >> 8}; state {player.State}, landed {player.Landed}, worldFloor {player.WorldCollider.Landed}");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, $"Stag {frame} VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, $"Stag {frame} VY");
            if (frame == slideFrame)
                Assert.True(player.WallSliding);
            if (frame > slideFrame && row.GetProperty("state").GetInt32() == 0)
                Assert.True(player.Standing);
            Assert.Equal(row.GetProperty("walking_resume").GetInt32(), player.WalkingResumeUpdates);
        }
    }

    [Fact]
    public void StagLandingWithoutDirectionPreservesBothStoredVelocitiesUntilIdleInitializes()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "stag-platform-contact.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("landing_speed_trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.SetAirSpeed(player.Physics.DashSpeed);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row), animate: true);
            int frame = row.GetProperty("frame").GetInt32();
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, $"Stag {frame} X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, $"Stag {frame} Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, $"Stag {frame} VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, $"Stag {frame} VY");
            Assert.Equal(row.GetProperty("state").GetInt32() == 10, player.Landing);
        }
    }

    [Fact]
    public void StagLandingCompletionPrecedesTheNewWalkingRequest()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "stag-platform-contact.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("landing_completion_trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2 with
        {
            AllowHeldDashGroundJumps = false
        });
        // Stag 2410 executes $08:D618 and probes -7 at $08:D620.
        // The generic falling helper faces right, toward the adjacent wall.
        player.Direction = Direction.LEFT;
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row), animate: true);
            int frame = row.GetProperty("frame").GetInt32();
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, $"Stag {frame} X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, $"Stag {frame} Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, $"Stag {frame} VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, $"Stag {frame} VY");
            Assert.Equal(row.GetProperty("state").GetInt32() == 10, player.Landing);
            if (player.Landing)
                Assert.Equal(row.GetProperty("landing_timer").GetInt32(), player.LandingUpdatesRemaining);
        }
    }

    [Fact]
    public void StagFirstSlideUpdatePreparesItsSpeedsBeforeAcceptingAWallKick()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "stag-upper-wall-kick.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2 with
        {
            AllowHeldDashGroundJumps = false
        });
        player.SetAirSpeed(player.Physics.DashSpeed);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            int frame = row.GetProperty("frame").GetInt32();
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, $"Stag {frame} X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, $"Stag {frame} Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, $"Stag {frame} VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, $"Stag {frame} VY");
        }
    }

    private List<PlayerWeaponKind> ObserveWeaponRequestsWithoutAllocatingEntities(Action<Player> observe = null)
    {
        var core = new MMXCoreLoader();
        typeof(MMXCore).GetProperty("Type")!.SetValue(core, (byte) OriginalGame.X2);
        Set("mmx", core);
        var requests = new List<PlayerWeaponKind>();
        foreach (var kind in Enum.GetValues<PlayerWeaponKind>())
            engine.Content.RegisterPlayerWeapon(OriginalGame.X2, kind, (_, shooter, _, _) =>
            {
                observe?.Invoke(shooter);
                requests.Add(kind);
                return null!; // Exercise the normal handled/full-pool path without creating video/audio resources.
            });
        return requests;
    }

    [Fact]
    public void StagNewShotOnWalkingReleasePreservesTheNativeIdleRequestSpeed()
    {
        var requests = ObserveWeaponRequestsWithoutAllocatingEntities();
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "stag-right-floor-probe.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("shot_walking_stop_trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.Walk(Direction.LEFT);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            var input = Input(row) | (row.GetProperty("buttons").GetString()![6] == '.' ? Keys.NONE : Keys.SHOT);
            player.Tick(input);
            int frame = row.GetProperty("frame").GetInt32();
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, $"Stag {frame} X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, $"Stag {frame} Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, $"Stag {frame} VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, $"Stag {frame} VY");
        }
        Assert.Equal(PlayerWeaponKind.Lemon, Assert.Single(requests));
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 0)]
    [InlineData(false, 4)]
    [InlineData(true, 4)]
    [InlineData(false, 60)]
    [InlineData(true, 60)]
    public void ShotPoseChangesPreserveBothWalkingReleaseDirectionsAndChargeKinds(bool left, int chargeFrames)
    {
        var requests = ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        var direction = left ? Direction.LEFT : Direction.RIGHT;
        player.Walk(direction);
        var previousInput = (left ? Keys.LEFT : Keys.RIGHT) | (chargeFrames == 0 ? Keys.NONE : Keys.SHOT);
        player.PushKeys(previousInput);
        player.PushKeys(previousInput);
        if (chargeFrames > 0)
        {
            typeof(Player).GetField("charging", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, true);
            typeof(Player).GetField("chargingFrameCounter", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, chargeFrames);
        }
        var origin = player.Origin;
        var speed = player.Velocity;
        player.Tick(chargeFrames == 0 ? Keys.SHOT : Keys.NONE);
        Assert.True(player.Standing);
        Assert.True(player.Shooting);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(speed, player.Velocity);
        Assert.Equal(chargeFrames == 0 ? PlayerWeaponKind.Lemon : chargeFrames < 60 ?
            PlayerWeaponKind.SemiCharged : PlayerWeaponKind.Charged, Assert.Single(requests));
        player.Tick(Keys.NONE);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
    }

    [Fact]
    public void StagRejectedDashAtTheWallDoesNotAccelerateTheFollowingGroundJump()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "stag-right-floor-probe.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("blocked_dash_jump_trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2 with
        {
            AllowHeldDashGroundJumps = false
        });
        player.SetStandState(0, false);
        player.SetAirSpeed(player.Physics.WalkingSpeed);
        Assert.True(player.BlockedRight);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            // +5C is the native air-control speed; the engine reuses its base speed for ground control too.
            if (row.GetProperty("state").GetInt32() == 6)
                Assert.Equal(FixedSingle.FromSubpixels(row.GetProperty("air_speed").GetInt32()), player.AirSpeed);
            int frame = row.GetProperty("frame").GetInt32();
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, $"Stag {frame} X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, $"Stag {frame} Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, $"Stag {frame} VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, $"Stag {frame} VY");
        }
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, true, false)]
    [InlineData(false, false, true)]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, true, true)]
    public void PreparedGroundJumpRespectsDashAdmissionUnlessTheExtensionIsEnabled(bool left, bool blocked, bool enabled)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2 with
        {
            AllowHeldDashGroundJumps = enabled
        });
        if (blocked)
            for (int y = 256; y <= 304; y += 16)
                engine.World.ForegroundLayout.AddMap((left ? 48 : 80, y), CollisionData.SOLID);
        player.Origin = (left ? 70 : 73, 303);
        player.Direction = left ? Direction.LEFT : Direction.RIGHT;
        player.ConfirmFloorContact();
        var origin = player.Origin;
        var input = (left ? Keys.LEFT : Keys.RIGHT) | Keys.DASH | Keys.JUMP;
        player.Tick(input);
        Assert.Equal(origin, player.Origin);
        var speed = blocked && !enabled ? player.Physics.WalkingSpeed : player.Physics.DashSpeed;
        Assert.Equal(speed, player.AirSpeed);
        Assert.Equal(FixedSingle.ZERO, player.Velocity.X);
        player.Tick(input);
        Assert.Equal(left ? -speed : speed, player.Velocity.X);
        Assert.Equal(-player.Physics.JumpSpeed + player.Physics.Gravity, player.Velocity.Y);
        Assert.True(player.Origin.Y < origin.Y);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, true, false)]
    [InlineData(false, false, true)]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, true, true)]
    public void HeldDashGroundJumpExtensionIsIndependentOfNativeJumpTiming(bool left, bool enabled, bool walking)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2 with
        {
            AllowHeldDashGroundJumps = enabled
        });
        player.Direction = left ? Direction.LEFT : Direction.RIGHT;
        if (walking)
            player.Walk(player.Direction);
        // Holding Dash on previous updates represents a completed earlier dash;
        // it must not become a new dash request when Jump is pressed.
        var input = (left ? Keys.LEFT : Keys.RIGHT) | Keys.DASH;
        player.PushKeys(input);
        player.PushKeys(input);
        var origin = player.Origin;
        var speed = enabled ? player.Physics.DashSpeed : player.Physics.WalkingSpeed;
        player.Tick(input | Keys.JUMP);
        if (!walking)
        {
            Assert.Equal(origin, player.Origin);
            player.Tick(input | Keys.JUMP);
        }
        Assert.Equal(left ? -speed : speed, player.Velocity.X);
        Assert.Equal(-player.Physics.JumpSpeed + player.Physics.Gravity, player.Velocity.Y);
        Assert.True(player.Origin.Y < origin.Y);
        Assert.Equal(speed, player.AirSpeed);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FirstSlideWallKickRetainsInitializedContactSpeedsInBothDirections(bool left)
    {
        for (int y = 208; y <= 320; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 192 : 240, y), CollisionData.SOLID);
        var direction = left ? Direction.LEFT : Direction.RIGHT;
        var input = (left ? Keys.LEFT : Keys.RIGHT) | Keys.JUMP;
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Origin = (left ? 214 : 233, 250);
        player.Slide(direction);
        player.ClearFloorContact();
        player.ResolvedWallContact = direction;
        player.Velocity = (left ? -player.Physics.DashSpeed : player.Physics.DashSpeed, FixedSingle.FromSubpixels(320));
        player.PushKeys(input & ~Keys.JUMP);
        player.PushKeys(input & ~Keys.JUMP);
        var origin = player.Origin;
        var contactSpeed = new Vector(left ? -player.Physics.PreWalkingSpeed : player.Physics.PreWalkingSpeed, player.Physics.WallSlideSpeed);
        for (int update = 1; update <= 5; update++)
        {
            player.Tick(input);
            Assert.True(player.WallJumping);
            Assert.False(player.AirborneForEnemyReaction);
            Assert.Equal(origin, player.Origin);
            Assert.Equal(contactSpeed, player.Velocity);
        }
        player.Tick(input);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(new Vector(left ? player.Physics.WalkingSpeed : -player.Physics.WalkingSpeed, -player.Physics.JumpSpeed), player.Velocity);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2WallKickDirectionIsRetainedByTheSharedIdleResumeCounter(bool left)
    {
        for (int y = 208; y <= 320; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 192 : 240, y), CollisionData.SOLID);
        var direction = left ? Direction.LEFT : Direction.RIGHT;
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Origin = (left ? 214 : 233, 250);
        player.Fall();
        player.ClearFloorContact();
        player.ResolvedWallContact = direction;
        player.PushKeys(left ? Keys.LEFT : Keys.RIGHT);
        player.PushKeys(left ? Keys.LEFT : Keys.RIGHT);
        player.Tick((left ? Keys.LEFT : Keys.RIGHT) | Keys.JUMP);
        Assert.True(player.WallJumping);
        Assert.True(player.AirborneForEnemyReaction);
        Assert.Equal(left ? 0 : 0x40, player.WalkingResumeUpdates);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void IdleReversalAtAWallSeparatesBothWalkingRequestsFromTheirFirstMovement(bool leftWall, bool fastResume)
    {
        for (int y = 256; y <= 304; y += 16)
            engine.World.ForegroundLayout.AddMap((leftWall ? 192 : 240, y), CollisionData.SOLID);
        for (int x = 208; x <= 224; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 320), CollisionData.SOLID);
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Origin = (leftWall ? 214 : 233, 303);
        player.ConfirmFloorContact();
        player.Direction = leftWall ? Direction.LEFT : Direction.RIGHT;
        player.WalkingResumeUpdates = fastResume ? 10 : 0;
        player.PushKeys(Keys.NONE);
        player.PushKeys(Keys.NONE);
        var input = leftWall ? Keys.RIGHT : Keys.LEFT;
        var origin = player.Origin;
        player.Tick(input);
        Assert.Equal(origin, player.Origin);
        player.Tick(input);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(fastResume, player.WalkingOnly);
        Assert.Equal(!fastResume, player.PreWalking);
        player.Tick(input);
        var speed = fastResume ? player.Physics.WalkingSpeed : player.Physics.PreWalkingSpeed;
        Assert.Equal(origin.X + (leftWall ? speed : -speed), player.Origin.X);
        Assert.Equal(origin.Y, player.Origin.Y);
    }

    [Theory]
    [InlineData(false, 1, true)]
    [InlineData(true, 1, true)]
    [InlineData(false, 5, true)]
    [InlineData(true, 5, true)]
    [InlineData(false, 6, false)]
    [InlineData(true, 6, false)]
    [InlineData(false, 7, false)]
    [InlineData(true, 7, false)]
    public void X2WallSlideFloorSnapCountsTheFirstFootPixelInTheSixPixelProbe(bool left, int gap, bool snaps)
    {
        for (int y = 208; y <= 256; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 192 : 240, y), CollisionData.SOLID);
        for (int x = 208; x <= 224; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 272), CollisionData.SOLID);
        var direction = left ? Direction.LEFT : Direction.RIGHT;
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Origin = (left ? 214 : 233, 255 - gap);
        player.Slide(direction);
        player.ClearFloorContact();
        player.ResolvedWallContact = direction;
        player.Tick(left ? Keys.LEFT : Keys.RIGHT);
        Assert.True(player.WallSliding);
        Assert.Equal((FixedSingle) (snaps ? 255 : 255 - gap), player.Origin.Y);
        Assert.Equal(snaps, player.Landed);
    }

    [Theory]
    [InlineData("legacy", 0)]
    [InlineData("common", 0)]
    [InlineData("x1", 0)]
    [InlineData("x2", 1)]
    [InlineData("x3", 1)]
    public void NativeFloorPixelOnlyExtendsTheSelectedWorldDownProbe(string profile, int extension)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.FromName(profile));
        Assert.Equal(player.WorldCollider.Box.Right + extension, player.WorldCollider.DownCollider.Right);
        Assert.Equal(player.WorldCollider.Box.Width, player.WorldCollider.UpCollider.Width);
        Assert.Equal(player.SpriteCollider.Box.Width, player.SpriteCollider.DownCollider.Width);
        Assert.Equal(player.Physics.CollisionBox.Width, player.CollisionBox.Width);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, true, false)]
    [InlineData(false, false, true)]
    [InlineData(true, false, true)]
    [InlineData(false, true, true)]
    [InlineData(true, true, true)]
    public void WalkingJumpOnlyUsesDashPreparationForANewDashPress(bool left, bool alreadyHeld, bool enabled)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2 with
        {
            AllowHeldDashGroundJumps = enabled
        });
        Direction facing = left ? Direction.LEFT : Direction.RIGHT;
        Keys direction = left ? Keys.LEFT : Keys.RIGHT;
        player.Walk(facing);
        player.PushKeys(direction | (alreadyHeld ? Keys.DASH : Keys.NONE));
        player.PushKeys(direction | (alreadyHeld ? Keys.DASH : Keys.NONE));
        Vector origin = player.Origin;
        player.Tick(direction | Keys.DASH | Keys.JUMP);
        if (!alreadyHeld)
        {
            Assert.Equal(origin, player.Origin);
            Assert.Equal(Vector.UP_VECTOR * player.Physics.JumpSpeed, player.Velocity);
            player.Tick(direction | Keys.DASH | Keys.JUMP);
            Assert.Equal(left ? -player.Physics.DashSpeed : player.Physics.DashSpeed, player.Velocity.X);
        }
        else
        {
            var speed = enabled ? player.Physics.DashSpeed : player.Physics.WalkingSpeed;
            Assert.Equal(origin.X + (left ? -speed : speed), player.Origin.X);
            Assert.Equal(origin.Y - player.Physics.JumpSpeed + player.Physics.Gravity, player.Origin.Y);
        }
    }

    [Fact]
    public void FirstWallSlideAndFollowingKickMatchAllFourOriginalMotionValues()
    {
        using var geometry = LoadGeometry();
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-first-wall-slide.json")));
        engine.Camera.SetOrigin((256, 512), false);
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.AscendingJump(7);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + " X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
            if (index == 1)
                Assert.True(player.WallSliding);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StrictX1ImmediateSlideReleaseStoresSpeedsWithoutMovement(bool left)
    {
        for (int y = 128; y < 448; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 96 : 224, y), CollisionData.SOLID);
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = new Vector(left ? 130 : 206, 300)
        });
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Fall();
        var toward = left ? Keys.LEFT : Keys.RIGHT;
        player.PushKeys(toward);
        player.PushKeys(toward);
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.Velocity = (left ? -player.Physics.DashSpeed : player.Physics.DashSpeed, 1);
        // Approach from open air. Release on the first slide update,
        // independent of the subpixel position at which contact was made.
        for (int i = 0; i < 8 && !player.WallSliding; i++)
            player.Tick(toward);
        Assert.True(player.WallSliding);
        Assert.True(left ? player.BlockedLeft : player.BlockedRight);
        Vector contact = player.Origin;
        player.Tick(Keys.NONE);
        Assert.False(player.WallSliding);
        Assert.Equal(contact, player.Origin);
        Assert.Equal(left ? -player.Physics.PreWalkingSpeed : player.Physics.PreWalkingSpeed, player.Velocity.X);
        Assert.Equal(player.Physics.WallSlideSpeed, player.Velocity.Y);
        player.Tick(Keys.NONE);
        Assert.Equal(player.Physics.Gravity, player.Velocity.Y);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2WallSlideHangsForEightUpdatesThenDescendsAndPausesOnRelease(bool left)
    {
        for (int y = 128; y < 448; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 96 : 224, y), CollisionData.SOLID);
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = new Vector(left ? 119 : 217, 300)
        });
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Fall();
        var toward = left ? Keys.LEFT : Keys.RIGHT;
        player.PushKeys(toward);
        player.PushKeys(toward);
        player.Velocity = (left ? -player.Physics.WalkingSpeed : player.Physics.WalkingSpeed, 1);
        player.Tick(toward);
        Assert.False(player.WallSliding);
        Assert.True(left ? player.BlockedLeft : player.BlockedRight);
        player.Tick(toward);
        Assert.True(player.WallSliding);
        Vector contact = player.Origin;
        for (int age = 1; age <= 8; age++)
        {
            player.Tick(toward);
            Assert.Equal(contact, player.Origin);
            Assert.Equal(left ? -player.Physics.PreWalkingSpeed : player.Physics.PreWalkingSpeed, player.Velocity.X);
            Assert.Equal(FixedSingle.ZERO, player.Velocity.Y);
        }
        player.Tick(toward);
        Assert.Equal(contact.Y + player.Physics.WallSlideSpeed, player.Origin.Y);
        Vector beforeRelease = player.Origin, slideSpeed = player.Velocity;
        player.Tick(Keys.NONE);
        Assert.False(player.WallSliding);
        Assert.Equal(beforeRelease, player.Origin);
        Assert.Equal(slideSpeed, player.Velocity);
        player.Tick(Keys.NONE);
        Assert.Equal(beforeRelease.Y + player.Physics.Gravity, player.Origin.Y);
        Assert.Equal(player.Physics.Gravity, player.Velocity.Y);
    }

    [Fact]
    public void NewlyAcquiredWallContactPreservesOneMoreFallingUpdate()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-second-wall-slide.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        engine.Camera.SetOrigin((384, 256), false);
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.SetAirSpeed(player.Physics.DashSpeed);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X,
                frame + $" X: expected {FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()).ToString()}, got {player.Origin.X.ToString()}; state {player.State}; right {player.BlockedRight}; wall {player.GetWallJumpDir()}");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
            // Engine wall-kick preparation retains the slide animation until its third update.
            Assert.Equal(row.GetProperty("wall_slide").GetBoolean(), player.WallSliding && !player.WallJumping);
        }
    }

    [Fact]
    public void LeftWallSlideUsesResolvedContactRatherThanAdjacentGeometry()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-left-wall-slide.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("trace");
        engine.Camera.SetOrigin((384, 256), false);
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.Direction = Direction.LEFT;
        player.SetAirSpeed(player.Physics.DashSpeed);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X,
                frame + $" X: expected {FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()).ToString()}, got {player.Origin.X.ToString()}; Y {player.Origin.Y.ToString()}, speed {player.Velocity}, contact {player.ResolvedWallContact}, state {player.State}");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
            Assert.Equal(WallContact(row.GetProperty("wall_contact").GetInt32()), player.ResolvedWallContact);
            Assert.Equal(row.GetProperty("state").GetInt32() == 18, player.WallSliding && !player.WallJumping);
            if (row.GetProperty("frame").GetInt32() == 1432)
            {
                Assert.True(player.BlockedLeft);
                Assert.Equal(Direction.NONE, player.ResolvedWallContact);
            }
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AdjacentWallWithoutHorizontalMotionDoesNotSupplySlideContact(bool left)
    {
        for (int y = 128; y < 448; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 96 : 224, y), CollisionData.SOLID);
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = new Vector(left ? 118 : 217, 300)
        });
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Fall();
        player.Velocity = (0, 1);
        player.Tick(Keys.NONE);
        Assert.True(left ? player.BlockedLeft : player.BlockedRight);
        Assert.Equal(Direction.NONE, player.ResolvedWallContact);
        var toward = left ? Keys.LEFT : Keys.RIGHT;
        player.Tick(toward);
        Assert.Equal(left ? -player.Physics.WalkingSpeed : player.Physics.WalkingSpeed, player.Velocity.X);
        Assert.Equal(left ? Direction.LEFT : Direction.RIGHT, player.ResolvedWallContact);
        Assert.False(player.WallSliding);
        player.Tick(toward);
        Assert.True(player.WallSliding);
    }

    [Fact]
    public void WallKickUnderLedgePreservesContactSpeedsAndDelaysTheFallingTransition()
    {
        using var geometry = LoadGeometry();
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-first-ceiling.json")));
        engine.Camera.SetOrigin((256, 512), false);
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + " X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LadderMountMatchesOriginalRequestInitializationAndMovementOrder(bool rising)
    {
        using var geometry = LoadGeometry();
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", rising ? "gap-rising-ladder-mount.json" : "gap-first-ladder-mount.json")));
        engine.Camera.SetOrigin((256, 512), false);
        if (rising)
            foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
                engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        if (rising)
        {
            player.AscendingJump(13);
            player.SetAirSpeed(player.Physics.WalkingSpeed);
        }
        else
            player.SetAirSpeed(player.Physics.DashSpeed);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            string buttons = row.GetProperty("buttons").GetString()!;
            var input = Input(row) | (buttons[0] == '.' ? Keys.NONE : Keys.UP);
            player.Tick(input, animate: true);
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X,
                frame + $" X: expected {row.GetProperty("x").GetInt32()}, got {player.Origin.X.RawValue >> 8} ({player.State}).");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
            Assert.Equal(row.GetProperty("state").GetInt32() == 36, player.PreLadderClimbing);
            Assert.Equal(row.GetProperty("state").GetInt32() == 42, player.OnLadderOnly);
        }
    }

    [Fact]
    public void JumpReleasesLadderWithOneStationaryUpdateAndWalkingAirSpeed()
    {
        using var geometry = LoadGeometry();
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-first-ladder-release.json")));
        engine.Camera.SetOrigin((256, 512), false);
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.ClingToLadder();
        player.SetAirSpeed(player.Physics.DashSpeed);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + " X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
        }
    }

    [Theory]
    [InlineData("gap-first-dash-stop.json")]
    [InlineData("gap-idle-dash-stop.json")]
    public void DashStopRetainsStoredSpeedThroughItsOriginalIdleOrWalkingTransition(string name)
    {
        using var geometry = LoadGeometry();
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", name)));
        engine.Camera.SetOrigin((256, 512), false);
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.Dash(player.Velocity.X < 0 ? Direction.LEFT : Direction.RIGHT);
        player.Origin = (FixedSingle.FromSubpixels(trace[0].GetProperty("x").GetInt32()),
            FixedSingle.FromSubpixels(trace[0].GetProperty("y").GetInt32()));
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row), animate: true);
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + " X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
        }
    }

    [Fact]
    public void RisingPastPlatformRetainsTheLastLowerSideProbeContact()
    {
        using var geometry = LoadGeometry();
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-platform-side-exit.json")));
        engine.Camera.SetOrigin((256, 512), false);
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.AscendingJump(18);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X,
                frame + $" X: expected {row.GetProperty("x").GetInt32()}, got {player.Origin.X.RawValue >> 8}.");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
        }
    }

    [Fact]
    public void RisingIntoTheLastCeilingPixelAcquiresContactBeforeFalling()
    {
        using var geometry = LoadGeometry();
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-late-ceiling.json")));
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.AscendingJump(12);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            if (row.GetProperty("frame").GetInt32() == 2002)
                Assert.Equal(FixedSingle.FromSubpixels(57629), player.RequestedPhysicsOrigin.Y);
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + " X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y,
                frame + $" Y: expected {row.GetProperty("y").GetInt32()}, got {player.Origin.Y.RawValue >> 8}");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
        }
    }

    [Fact]
    public void CatfishWalkUsesTheLastRightFootPixelBeforeRequestingFall()
    {
        // X3 Catfish opening 1064..1067, translated by (-1408, -1856).
        engine.World.ForegroundLayout.AddMap((144, 320), CollisionData.SOLID);
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManX3);
        player.Origin = new Vector(FixedSingle.FromPixelsAndSubPixels(138, 115),
            FixedSingle.FromPixelsAndSubPixels(303, 77));
        player.Walk(Direction.LEFT);
        player.ConfirmFloorContact();
        var input = Keys.LEFT | Keys.DASH;
        player.PushKeys(input);
        player.PushKeys(input);
        Assert.True(player.Landed);
        player.Tick(input);
        var edge = new Vector(FixedSingle.FromPixelsAndSubPixels(136, 251),
            FixedSingle.FromPixelsAndSubPixels(303, 77));
        Assert.Equal(edge, player.Origin);
        Assert.True(player.Walking);
        Assert.False(player.Landed);
        player.Tick(input);
        Assert.Equal(PlayerState.FALL, player.State);
        Assert.Equal(edge, player.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(-376), 0), player.Velocity);
        player.Tick(input);
        Assert.Equal(edge + new Vector(FixedSingle.FromSubpixels(-376), FixedSingle.FromSubpixels(64)), player.Origin);
    }

    [Fact]
    public void WalkingOffSupportEntersFallingWithoutMotionAndPreservesStoredSpeed()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-walking-support-loss.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.Walk(Direction.LEFT);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + " X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
        }
    }

    [Fact]
    public void StandingTurnDoesNotAddASecondWalkingEntryPause()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-standing-turn.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.Walk(Direction.LEFT);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            Assert.Equal(row.GetProperty("facing_right").GetBoolean() ? Direction.RIGHT : Direction.LEFT, player.Direction);
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + " X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
        }
    }

    [Fact]
    public void TopLadderDescentClearsTheOldShootingPoseBeforeOrdinaryLadderMotion()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-shooting-ladder-descent.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.SetStandState(Direction.LEFT, 0, false);
        typeof(Player).GetProperty("Shooting")!.SetValue(player, true);
        typeof(Player).GetField("shotFrameCounter", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(player, 4);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row) | Keys.DOWN, animate: true);
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + " X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
            if (row.GetProperty("frame").GetInt32() >= 2683)
                Assert.False(player.Shooting);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WalkingJumpDispatchDistinguishesFullWalkingFromPreWalking(bool preparing)
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", preparing ? "gap-prewalking-jump.json" : "gap-walking-jump.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.Walk(Direction.RIGHT, preparing);
        engine.Camera.SetOrigin(new Vector(256, 512), false);
        Assert.True(player.Alive);
        Assert.True(player.Landed, $"Initial source contact: floor {player.WorldCollider.Landed}, latch {player.Landed}");
        Assert.False(player.BlockedUp, "Initial source ceiling contact");
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + " X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + $" Y expected {row.GetProperty("y").GetInt32()}, actual {player.Origin.Y.RawValue >> 8}; VY {player.Velocity.Y.RawValue >> 8}, requested {player.RequestedPhysicsOrigin.Y.RawValue >> 8}; state {player.State}, landed {player.Landed}, up {player.BlockedUp}, jump {player.PressingJump}, pressed {player.PressedJump}");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void WalkingResumeWindowMatchesGroundReleaseAndLandingInsteadOfRecentAirborneSpeed(int caseIndex)
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-walking-after-landing.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("cases")[caseIndex].GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        if (trace[0].GetProperty("state").GetInt32() == 4)
            player.Walk(trace[0].GetProperty("vx").GetInt32() < 0 ? Direction.LEFT : Direction.RIGHT);
        engine.Camera.SetOrigin(new Vector(256, 512), false);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row), animate: true);
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + $" X ({player.State})");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LadderExitMatchesOriginalAnchorPixelsAndControllerPhases(bool top)
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", top ? "gap-ladder-top-climb.json" : "gap-ladder-bottom-exit.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.ClingToLadder();
        engine.Camera.SetOrigin(new Vector(256, 512), false);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row) | (row.GetProperty("buttons").GetString()![1] == '.' ? Keys.NONE : Keys.DOWN) | (row.GetProperty("buttons").GetString()![0] == '.' ? Keys.NONE : Keys.UP), animate: true);
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + " X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + $" Y ({player.State})");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
        }
    }

    [Fact]
    public void MovingIntoLadderOpeningDoesNotResolveCeilingAtPreviousHorizontalPosition()
    {
        using var geometry = LoadGeometry();
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-upward-opening.json")));
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.AscendingJump(20);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + " X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
        }
    }

    [Fact]
    public void ReleasingJumpInsideLadderTopPreservesTheNewFractionAndDefersLanding()
    {
        using var geometry = LoadGeometry();
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-top-ladder-contact.json")));
        var trace = fixture.RootElement.GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        player.AscendingJump(17);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            Assert.Equal(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()), player.Origin.X);
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y,
                $"Frame {row.GetProperty("frame").GetInt32()} Y");
            Assert.Equal(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()), player.Velocity.X);
            Assert.Equal(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()), player.Velocity.Y);
        }
    }

    [Theory]
    [InlineData("legacy")]
    [InlineData("x1")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void UpAfterRecordedGapJumpDoesNotMountTheLadderTopBelowThePlayer(string profile)
    {
        using var geometry = LoadGeometry();
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "ladder-air-mount.json")));
        var source = fixture.RootElement.GetProperty("trace").EnumerateArray().Single(row => row.GetProperty("frame").GetInt32() == 140);
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.FromName(profile));
        player.Origin = (FixedSingle.FromRawValue(source.GetProperty("x").GetInt32()) - 5344,
            FixedSingle.FromRawValue(source.GetProperty("y").GetInt32()));
        player.Velocity = (FixedSingle.FromRawValue(source.GetProperty("vx").GetInt32()),
            FixedSingle.FromRawValue(source.GetProperty("vy").GetInt32()));
        player.AscendingJump(source.GetProperty("jumping_frames").GetInt32());
        player.ClearFloorContact();
        player.PushKeys(Keys.UP | Keys.JUMP);
        player.PushKeys(Keys.UP | Keys.JUMP);
        Assert.True(engine.World.GetCollisionFlags(player.Hitbox.ClipTop(15)).IsTopLadder());
        player.Tick(Keys.UP | Keys.JUMP);
        Assert.False(player.OnLadder);
        for (int step = 0; step < 30; step++)
        {
            player.Tick(Keys.UP, animate: true);
            Assert.False(player.OnLadder);
        }
    }

    [Theory]
    [InlineData("legacy", 185)]
    [InlineData("legacy", 200)]
    [InlineData("legacy", 212)]
    [InlineData("x2", 185)]
    [InlineData("x2", 200)]
    [InlineData("x2", 212)]
    public void UpAcquiresTheRealLadderAtCenterOrEitherEightPixelSideProbe(string profile, int x)
    {
        using var geometry = LoadGeometry();
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.FromName(profile));
        player.Origin = (x, 355);
        player.Fall();
        player.ClearFloorContact();
        player.PushKeys(Keys.UP);
        player.PushKeys(Keys.UP);
        player.Tick(Keys.UP);
        Assert.True(player.PreLadderClimbing);
        if (profile == "x2")
        {
            // Native falling control moves before requesting the mount; the
            // following mount initializer aligns X while retaining the new Y.
            Assert.Equal((FixedSingle) x, player.Origin.X);
            Assert.Equal((FixedSingle) 355 + player.Physics.Gravity, player.Origin.Y);
            player.Tick(Keys.UP);
        }
        Assert.Equal((FixedSingle) 200, player.Origin.X);
        Assert.Equal((FixedSingle) 355 + (profile == "x2" ? player.Physics.Gravity : 0), player.Origin.Y);
    }

    [Theory]
    [InlineData("legacy", true, false)]
    [InlineData("legacy", false, false)]
    [InlineData("x2", true, false)]
    [InlineData("x2", false, false)]
    [InlineData("legacy", true, true)]
    [InlineData("legacy", false, true)]
    [InlineData("x2", true, true)]
    [InlineData("x2", false, true)]
    public void LadderStateWithoutGeometryReleasesInsteadOfClimbingOrHangingInAir(string profile, bool up, bool mounting)
    {
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.FromName(profile));
        player.Origin = (200, 256);
        if (mounting)
            player.StartLadderMount();
        else
            player.ClingToLadder();
        player.PushKeys(up ? Keys.UP : Keys.NONE);
        player.PushKeys(up ? Keys.UP : Keys.NONE);
        player.Tick(up ? Keys.UP : Keys.NONE);
        Assert.False(player.OnLadder);
        Assert.True(player.Velocity.Y >= 0);
    }

    [Fact]
    public void CameraTracksOriginalVerticalScreenTargetAndClampsAtStageBottom()
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-camera-vertical.json")));
        var trace = fixture.RootElement.GetProperty("trace");
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = new Vector(128, FixedSingle.FromSubpixels(trace[0].GetProperty("y").GetInt32()))
        });
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        engine.NoCameraConstraints = false;
        engine.Camera.NoConstraints = false;
        engine.CameraConstraintsBox = (0, 0, 768, 504);
        engine.Camera.Size = (256, 224);
        engine.CameraFocusScreenBounds = (128, 96, 0, 32);
        engine.Camera.SetOrigin((128, 408), false);
        engine.Camera.FocusOn = player;
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            // Isolated camera test: the recorded player trajectory is the controller's input, not a replay correction.
            player.Origin = (128, FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()));
            engine.Camera.PostThink();
            Assert.Equal((FixedSingle) row.GetProperty("camera_y").GetInt32(), engine.Camera.Top);
        }
    }

    [Theory]
    [InlineData("legacy")]
    [InlineData("x1")]
    public void OtherProfilesRetainAdjacentFloorLandingTiming(string name)
    {
        using var geometry = LoadGeometry();
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-first-landing.json")));
        engine.Camera.SetOrigin((256, 512), false);
        var player = FallingPlayer(fixture.RootElement.GetProperty("trace")[0], PlayerPhysicsProfile.FromName(name));
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.Tick(Keys.RIGHT);
        Assert.True(player.Landed);
        Assert.Equal(player.Physics.WalkingSpeed, player.Velocity.X);
        Assert.Equal(FixedSingle.FromSubpixels(110559), player.Origin.Y);
    }

    private Probe AdjacentFallingPlayer(PlayerPhysicsProfile profile, int fraction)
    {
        engine.Camera.SetOrigin((256, 512), false);
        for (int x = 0; x < 256; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 448), CollisionData.SOLID);
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = new Vector(128, FixedSingle.FromSubpixels(431 * 256 + fraction))
        });
        player.Prepare(profile);
        player.Fall();
        player.ClearFloorContact();
        player.Velocity = (0, 4);
        return player;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(31)]
    [InlineData(127)]
    [InlineData(128)]
    [InlineData(223)]
    [InlineData(255)]
    public void FloorPushoutRetainsTheNewMovementFractionIncludingCarry(int fraction)
    {
        var player = AdjacentFallingPlayer(PlayerPhysicsProfile.MegaManX2, fraction);
        Assert.False(player.Landed);
        player.Tick(Keys.NONE);
        Assert.Equal(FixedSingle.FromSubpixels(431 * 256 + (fraction + 64) % 256), player.Origin.Y);
        Assert.Equal(FixedSingle.FromSubpixels(1088), player.Velocity.Y);
        Assert.True(player.Landed);
        player.Tick(Keys.NONE);
        Assert.True(player.Landing);
        Assert.Equal(FixedSingle.FromSubpixels(1088), player.Velocity.Y);
    }

    [Theory]
    [InlineData("x2", false)]
    [InlineData("legacy", true)]
    public void FloorAdjacencyDoesNotAcceptAnEarlyGroundJumpInX2(string profile, bool launches)
    {
        var player = AdjacentFallingPlayer(PlayerPhysicsProfile.FromName(profile), 223);
        player.Tick(Keys.JUMP);
        player.Tick(Keys.JUMP);
        Assert.Equal(launches, player.Velocity.Y < 0);
    }

    [Fact]
    public void NewJumpPressAfterContactStartsX2PreparationThenLaunches()
    {
        var player = AdjacentFallingPlayer(PlayerPhysicsProfile.MegaManX2, 223);
        player.Tick(Keys.NONE);
        var landedOrigin = player.Origin;
        player.Tick(Keys.JUMP);
        Assert.Equal(landedOrigin, player.Origin);
        Assert.Equal(-player.Physics.JumpSpeed, player.Velocity.Y);
        player.Tick(Keys.JUMP);
        Assert.Equal(FixedSingle.FromSubpixels(-1299), player.Velocity.Y);
        Assert.Equal(landedOrigin.Y + player.Velocity.Y, player.Origin.Y);
    }

    [Fact]
    public void LegacyWallKickRetainsItsExistingLaunchAndExitTiming()
    {
        using var fixture = LoadGeometry();
        var initial = fixture.RootElement.GetProperty("cases")[0].GetProperty("trace")[0];
        var player = FallingPlayer(initial, PlayerPhysicsProfile.Legacy);
        var initialY = player.Origin.Y;
        Assert.Equal(0, player.WallJumpAge);
        for (int age = 1; age <= 6; age++)
        {
            player.Tick(Keys.JUMP);
            Assert.Equal(age, player.WallJumpAge);
            Assert.Equal(initialY, player.Origin.Y);
            Assert.Equal(FixedSingle.ZERO, player.Velocity.Y);
        }
        player.Tick(Keys.JUMP);
        Assert.True(player.Origin.Y < initialY);
        for (int age = 8; age <= player.Physics.WallJumpDuration; age++)
            player.Tick(Keys.JUMP);
        Assert.True(player.WallJumping);
        var previousY = player.Origin.Y;
        player.Tick(Keys.JUMP);
        Assert.False(player.WallJumping);
        Assert.Equal(0, player.WallJumpAge);
        Assert.True(player.Origin.Y < previousY);
    }

    [Theory]
    [InlineData(72)]
    [InlineData(74)]
    [InlineData(76)]
    [InlineData(78)]
    public void GroundJumpCanRiseThroughTopLadder(int x)
    {
        var layout = engine.World.ForegroundLayout;
        for (int column = 2; column < 10; column++)
            layout.AddMap((column * 16, 320), CollisionData.SOLID);
        layout.AddMap((64, 256), CollisionData.LADDER);
        layout.AddMap((64, 240), CollisionData.LADDER);
        layout.AddMap((64, 224), CollisionData.TOP_LADDER);
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = new Vector(x, 304)
        });
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        for (int frame = 0; frame < 8; frame++)
            player.Tick(Keys.JUMP);
        Assert.True(player.Origin.Y < 300);
    }

    [Theory]
    [InlineData(Keys.LEFT, -1)]
    [InlineData(Keys.RIGHT, 1)]
    public void X2IdleRequestsWalkingImmediatelyAndMovesOnTheFollowingUpdate(Keys direction, int sign)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.PushKeys(Keys.NONE);
        player.PushKeys(Keys.NONE);
        var origin = player.Origin;
        player.Tick(direction, animate: true);
        Assert.True(player.PreWalking);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        player.Tick(direction, animate: true);
        Assert.Equal(origin + new Vector(sign, 0), player.Origin);
        Assert.Equal(new Vector(sign, 0), player.Velocity);
    }

    [Fact]
    public void X2TeleportExitCanDashInsteadOfTakingTheFirstWalkingStep()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        var origin = player.Origin;
        player.Tick(Keys.RIGHT, animate: true);
        Assert.Equal(origin, player.Origin);
        player.Tick(Keys.RIGHT | Keys.DASH, animate: true);
        Assert.True(player.Dashing);
        Assert.Equal(origin + new Vector(FixedSingle.FromSubpixels(885), 0), player.Origin);
    }

    private Probe StandingPlayer(PlayerPhysicsProfile profile, Keys held = Keys.RIGHT)
    {
        for (int column = 2; column < 10; column++)
            engine.World.ForegroundLayout.AddMap((column * 16, 320), CollisionData.SOLID);
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = new Vector(72, 303)
        });
        player.Prepare(profile);
        player.PushKeys(held);
        player.PushKeys(held);
        return player;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void WalkingReleaseAndFollowingIdleMatchOriginalSpongeMotion(int caseIndex)
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-walking-stop.json")));
        var testCase = fixture.RootElement.GetProperty("cases")[caseIndex];
        foreach (var cell in testCase.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = testCase.GetProperty("trace");
        var first = trace[0];
        Vector initial = (FixedSingle.FromSubpixels(first.GetProperty("x").GetInt32()), FixedSingle.FromSubpixels(first.GetProperty("y").GetInt32()));
        engine.Camera.SetOrigin((384, initial.Y + 64), false);
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = initial
        });
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Walk(first.GetProperty("vx").GetInt32() < 0 ? Direction.LEFT : Direction.RIGHT);
        player.Origin = initial;
        player.Velocity = (FixedSingle.FromSubpixels(first.GetProperty("vx").GetInt32()), -FixedSingle.FromSubpixels(first.GetProperty("vy").GetInt32()));
        player.PushKeys(Input(first));
        player.PushKeys(Input(first));
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row));
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + " X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
            Assert.Equal(row.GetProperty("state").GetInt32() == 0, player.Standing);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LandingAnimationAndItsIdleOrWalkingTransitionMatchOriginalMotion(bool resumeWalking)
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-landing-hold.json")));
        var testCase = resumeWalking ? fixture.RootElement.GetProperty("direction_case") : fixture.RootElement;
        foreach (var cell in testCase.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = testCase.GetProperty("trace");
        engine.Camera.SetOrigin((384, FixedSingle.FromSubpixels(trace[0].GetProperty("y").GetInt32()) + 64), false);
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row), animate: true);
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X,
                frame + $" X: expected {FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()).ToString()}, got {player.Origin.X.ToString()}; state {player.State}; velocity {player.Velocity}; direction {player.Direction}");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
            Assert.Equal(row.GetProperty("state").GetInt32() == 10, player.Landing);
            Assert.Equal(row.GetProperty("state").GetInt32() == 0, player.Standing);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DownWaitsForLandingOrWalkingAndTopLadderDescentMatchesOriginalMotion(bool walking)
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", walking ? "gap-walking-ladder-descent.json" : "gap-landing-ladder-descent.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("trace");
        engine.Camera.SetOrigin((384, walking ? 512 : 320), false);
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2);
        if (walking)
        {
            player.Walk(Direction.RIGHT);
            player.Origin = (FixedSingle.FromSubpixels(trace[0].GetProperty("x").GetInt32()), FixedSingle.FromSubpixels(trace[0].GetProperty("y").GetInt32()));
        }
        else
        {
            player.Direction = Direction.LEFT;
            player.SetAirSpeed(player.Physics.DashSpeed);
        }
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            string buttons = row.GetProperty("buttons").GetString()!;
            player.Tick(Input(row) | (buttons[1] == '.' ? Keys.NONE : Keys.DOWN), animate: true);
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X,
                frame + $" X: expected {FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()).ToString()}, got {player.Origin.X.ToString()}; state {player.State}");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y,
                frame + $" Y: expected {FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()).ToString()}, got {player.Origin.Y.ToString()}; state {player.State}");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
            Assert.Equal(row.GetProperty("state").GetInt32() == 10, player.Landing);
            Assert.Equal(row.GetProperty("state").GetInt32() == 40, player.TopLadderDescending);
            Assert.Equal(row.GetProperty("state").GetInt32() == 42, player.OnLadderOnly);
        }
    }

    private Probe BeginLanding(PlayerPhysicsProfile profile, Action<Player>? onLanded = null)
    {
        var player = StandingPlayer(profile);
        player.PushKeys(Keys.NONE);
        player.PushKeys(Keys.NONE);
        player.Fall();
        player.Velocity = (0, player.Physics.MaximumFallSpeed);
        if (onLanded != null)
            player.LandedEvent += sprite => onLanded((Player) sprite);
        player.Tick(Keys.NONE, animate: true);
        Assert.True(player.Landing);
        return player;
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(2, false)]
    [InlineData(4, false)]
    [InlineData(6, false)]
    [InlineData(1, true)]
    [InlineData(2, true)]
    [InlineData(4, true)]
    [InlineData(6, true)]
    public void NativeLandingCountdownDoesNotDependOnVisualAnimationLength(int duration, bool animate)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2 with
        {
            LandingDuration = duration
        });
        player.PushKeys(Keys.NONE);
        player.PushKeys(Keys.NONE);
        player.Fall();
        player.Velocity = (0, player.Physics.MaximumFallSpeed);
        var origin = player.Origin;
        for (int update = 1; update <= duration; update++)
        {
            player.Tick(Keys.NONE, animate);
            Assert.Equal(origin, player.Origin);
            Assert.Equal(player.Physics.MaximumFallSpeed, player.Velocity.Y);
            Assert.Equal(duration - update, player.LandingUpdatesRemaining);
            Assert.Equal(update < duration, player.Landing);
            Assert.Equal(update == duration, player.Standing);
        }
        player.Tick(Keys.NONE, animate);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
    }

    [Theory]
    [InlineData(Keys.LEFT)]
    [InlineData(Keys.RIGHT)]
    [InlineData(Keys.JUMP)]
    public void LandingCompletionTakesPriorityOverMovementAndJumpRequests(Keys input)
    {
        var player = BeginLanding(PlayerPhysicsProfile.MegaManX2);
        for (int i = 0; i < 2; i++)
            player.Tick(Keys.NONE, animate: true);
        Assert.True(player.Landing);
        var origin = player.Origin;
        player.Tick(input, animate: true);
        Assert.True(player.Standing);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(new Vector(0, player.Physics.MaximumFallSpeed), player.Velocity);
        player.Tick(Keys.NONE, animate: true);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
    }

    [Fact]
    public void PreservedLandingSpeedDoesNotReportRepeatedFloorAcquisition()
    {
        int contacts = 0;
        var player = BeginLanding(PlayerPhysicsProfile.MegaManX2, _ => contacts++);
        var origin = player.Origin;
        for (int tick = 0; tick < 3; tick++)
        {
            player.Tick(Keys.NONE, animate: true);
            Assert.Equal(origin, player.Origin);
            Assert.Equal(player.Physics.MaximumFallSpeed, player.Velocity.Y);
            Assert.Equal(1, contacts);
        }
        Assert.True(player.Standing);
        player.Tick(Keys.NONE, animate: true);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(1, contacts);
    }

    [Fact]
    public void DisablingLandingPolicyRetainsThePreviousImmediateVelocityClear()
    {
        var player = BeginLanding(PlayerPhysicsProfile.MegaManX2 with
        {
            UseOriginalLandingTiming = false
        });
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
    }

    [Fact]
    public void JumpDuringLandingIsNotSuppressedByTheStationaryLandingPhase()
    {
        var player = BeginLanding(PlayerPhysicsProfile.MegaManX2);
        var origin = player.Origin;
        player.Tick(Keys.JUMP, animate: true);
        Assert.Equal(PlayerState.JUMP, player.State);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(-player.Physics.JumpSpeed, player.Velocity.Y);
        player.Tick(Keys.JUMP, animate: true);
        Assert.True(player.Origin.Y < origin.Y);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OppositeDirectionDuringLandingImmediatelyResumesWalking(bool left)
    {
        var player = BeginLanding(PlayerPhysicsProfile.MegaManX2);
        player.Direction = left ? Direction.RIGHT : Direction.LEFT;
        var origin = player.Origin;
        player.Tick(left ? Keys.LEFT : Keys.RIGHT, animate: true);
        Assert.True(player.WalkingOnly);
        Assert.Equal(left ? Direction.LEFT : Direction.RIGHT, player.Direction);
        Assert.Equal(origin.X + (left ? -player.Physics.WalkingSpeed : player.Physics.WalkingSpeed), player.Origin.X);
        Assert.Equal(origin.Y, player.Origin.Y);
        Assert.Equal(FixedSingle.ZERO, player.Velocity.Y);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void VerticalLadderInputWaitsUntilTheLandingAnimationHasCompleted(bool down)
    {
        var player = BeginLanding(PlayerPhysicsProfile.MegaManX2);
        var layout = engine.World.ForegroundLayout;
        if (down)
        {
            layout.AddMap((64, 320), CollisionData.TOP_LADDER);
            layout.AddMap((64, 336), CollisionData.LADDER);
        }
        else
        {
            layout.AddMap((64, 288), CollisionData.LADDER);
            layout.AddMap((64, 304), CollisionData.LADDER);
        }
        var origin = player.Origin;
        var input = down ? Keys.DOWN : Keys.UP;
        for (int tick = 0; tick < 3; tick++)
        {
            player.Tick(input, animate: true);
            Assert.False(player.OnLadder);
            Assert.Equal(origin, player.Origin);
            Assert.Equal(player.Physics.MaximumFallSpeed, player.Velocity.Y);
        }
        Assert.True(player.Standing);
        player.Tick(input, animate: true);
        Assert.True(down ? player.TopLadderDescending : player.PreLadderClimbing);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
    }

    [Theory]
    [InlineData(58, false)]
    [InlineData(67, true)]
    public void X2TopLadderDescentRequiresThePlayersOwnMapColumn(int x, bool entersLadder)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((64, 320), CollisionData.TOP_LADDER);
        for (int y = 336; y <= 384; y += 16)
            layout.AddMap((64, y), CollisionData.LADDER);
        var fraction = FixedSingle.FromSubpixels(202);
        player.PushKeys(Keys.NONE);
        player.PushKeys(Keys.NONE);
        player.Origin = (x + fraction, player.Origin.Y);
        Vector before = player.Origin;

        Assert.True(player.LandedOnTopLadder);
        player.Tick(Keys.DOWN, animate: true);
        Assert.Equal(entersLadder, player.TopLadderDescending);
        for (int tick = 0; tick < 20; tick++)
            player.Tick(Keys.DOWN, animate: true);

        if (entersLadder)
        {
            Assert.True(player.OnLadderOnly);
            Assert.Equal(72 + fraction, player.Origin.X);
            Assert.True(player.Origin.Y > before.Y + 24);
        }
        else
        {
            Assert.True(player.Standing);
            Assert.Equal(before, player.Origin);
        }
    }

    [Theory]
    [InlineData("x1-strict", false, false)]
    [InlineData("x1-strict", true, false)]
    [InlineData("x1-strict", false, true)]
    [InlineData("x1-strict", true, true)]
    [InlineData("x2", false, false)]
    [InlineData("x2", true, false)]
    [InlineData("x2", false, true)]
    [InlineData("x2", true, true)]
    public void NativeWalkingReleaseStopsOnItsInputFrameAndRetainsSpeedUntilTheNextIdleUpdate(string profile, bool left, bool preparing)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.FromName(profile));
        var direction = left ? Direction.LEFT : Direction.RIGHT;
        var input = left ? Keys.LEFT : Keys.RIGHT;
        player.Walk(direction, preparing);
        player.PushKeys(input);
        player.PushKeys(input);
        Vector origin = player.Origin, speed = player.Velocity;
        player.Tick(Keys.NONE);
        Assert.Equal(PlayerState.STAND, player.State);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(speed, player.Velocity);
        player.Tick(Keys.NONE);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
    }

    [Theory]
    [InlineData("legacy")]
    [InlineData("x1")]
    public void OtherPresetsRetainTheirDelayedWalkingRelease(string profile)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.FromName(profile));
        player.Walk(Direction.RIGHT);
        var origin = player.Origin;
        player.Tick(Keys.NONE);
        Assert.True(player.Walking);
        Assert.True(player.Origin.X > origin.X);
        player.Tick(Keys.NONE);
        Assert.True(player.Standing);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
    }

    [Fact]
    public void WalkingStopPolicyDoesNotRequireTheDashStopPolicy()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2 with
        {
            UseOriginalDashStopTiming = false
        });
        player.Walk(Direction.RIGHT);
        Vector origin = player.Origin, speed = player.Velocity;
        player.Tick(Keys.NONE);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(speed, player.Velocity);
        player.Tick(Keys.NONE);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public void DashExpiryAndFollowingGroundContactMatchOriginalControllerPhases(bool holdAgainstWall, bool wallSlideTiming)
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-dash-expiry.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = (holdAgainstWall ? fixture.RootElement.GetProperty("wall_hold_control") : fixture.RootElement).GetProperty("trace");
        var player = FallingPlayer(trace[0], PlayerPhysicsProfile.MegaManX2 with
        {
            UseOriginalWallSlideTiming = wallSlideTiming
        });
        if (holdAgainstWall)
            player.Walk(Direction.LEFT);
        else
            player.Dash(Direction.LEFT, 28);
        engine.Camera.SetOrigin(new Vector(256, 384), false);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick(Input(row), animate: true);
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + " X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
            int state = row.GetProperty("state").GetInt32();
            Assert.Equal(state == 4, player.WalkingOnly);
            Assert.Equal(state == 0, player.Standing);
            Assert.Equal(state == 32, player.PostDashing);
            if (!holdAgainstWall && index <= 6)
            {
                // The duration request moves, but $08:9CF4 skips the dash
                // clock. Next, walking is requested with the full stop clock.
                Assert.Equal((byte)(index == 6 ? 54 : 56), player.HorizontalDashPresentation?.Image);
                Assert.Equal((byte)(index is 1 or 3 ? 1 : 2), player.HorizontalDashPresentation?.Ticks);
            }
        }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X2IdleDashChecksOppositeInputBeforeChangingFacing(bool left, bool reverse)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Direction = left ? Direction.LEFT : Direction.RIGHT;
        player.Tick(Keys.NONE);
        var start = player.Origin;
        var initial = player.Direction;
        var speed = left ? -player.Physics.DashSpeed : player.Physics.DashSpeed;
        var input = Keys.DASH | (left != reverse ? Keys.LEFT : Keys.RIGHT);
        player.Tick(input, animate: true);
        Assert.Equal(initial, player.Direction);
        Assert.Equal(speed, player.Velocity.X);
        if (!reverse)
        {
            Assert.True(player.Dashing);
            Assert.Equal(start.X + speed, player.Origin.X);
            return;
        }

        Assert.True(player.PostDashing);
        Assert.Equal(start, player.Origin);
        player.Tick(input, animate: true);
        Assert.True(player.WalkingOnly);
        Assert.Equal(start, player.Origin);
        Assert.Equal(speed, player.Velocity.X);
        player.Tick(input, animate: true);
        Assert.Equal(left ? Direction.RIGHT : Direction.LEFT, player.Direction);
        Assert.Equal(start.X + (left ? player.Physics.WalkingSpeed : -player.Physics.WalkingSpeed), player.Origin.X);
    }

    [Fact]
    public void WalkingJumpLaunchesOnDirectionReleaseAndStopsHorizontalMotion()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Walk(Direction.RIGHT);
        var origin = player.Origin;
        player.Tick(Keys.JUMP);
        Assert.Equal(PlayerState.JUMP, player.State);
        // $08:97DB..97EA dispatches the jump on this update. The jump's
        // ordinary air control still clears VX when no horizontal input is held.
        Assert.Equal(origin + new Vector(0, -player.Physics.JumpSpeed + player.Physics.Gravity), player.Origin);
        Assert.Equal(FixedSingle.ZERO, player.Velocity.X);
        Assert.Equal(-player.Physics.JumpSpeed + player.Physics.Gravity, player.Velocity.Y);
        player.Tick(Keys.JUMP);
        Assert.True(player.Origin.Y < origin.Y);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2GroundJumpPreparationStopsHorizontalMotionAndStoredSpeed(bool dash)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        var origin = player.Origin;
        player.Velocity = (dash ? player.Physics.DashSpeed : player.Physics.WalkingSpeed, 0);
        player.Tick(Keys.RIGHT | Keys.JUMP | (dash ? Keys.DASH : Keys.NONE));
        Assert.Equal(origin, player.Origin);
        Assert.Equal(FixedSingle.ZERO, player.Velocity.X);
        Assert.Equal(-player.Physics.JumpSpeed, player.Velocity.Y);
        Assert.Equal(PlayerState.JUMP, player.State);
        player.Tick(Keys.RIGHT | Keys.JUMP | (dash ? Keys.DASH : Keys.NONE));
        Assert.True(player.Origin.X > origin.X);
        Assert.Equal(FixedSingle.FromSubpixels(-1299), player.Velocity.Y);
    }

    [Theory]
    [InlineData("x1-strict", true, 1)]
    [InlineData("x1-strict", true, -1)]
    [InlineData("x2", true, 1)]
    [InlineData("x2", true, -1)]
    [InlineData("x3", true, 1)]
    [InlineData("x3", true, -1)]
    [InlineData("legacy", false, 1)]
    [InlineData("legacy", false, -1)]
    public void ReviewedWalkingTransitionPausesMotionAndPreservesSpeed(string profile, bool preserve, int sign)
    {
        var held = sign < 0 ? Keys.LEFT : Keys.RIGHT;
        var player = StandingPlayer(PlayerPhysicsProfile.FromName(profile), held);
        var origin = player.Origin;
        player.WalkingTransition(sign < 0 ? Direction.LEFT : Direction.RIGHT);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(preserve ? sign * player.Physics.PreWalkingSpeed : FixedSingle.ZERO, player.Velocity.X);
        player.Tick(held);
        Assert.Equal(origin.X + sign * player.Physics.WalkingSpeed, player.Origin.X);
    }

    [Theory]
    [InlineData("x2", -1, false)]
    [InlineData("x2", 1, false)]
    [InlineData("x2", -1, true)]
    [InlineData("x2", 1, true)]
    [InlineData("x3", -1, false)]
    [InlineData("x3", 1, false)]
    [InlineData("x3", -1, true)]
    [InlineData("x3", 1, true)]
    public void WalkingTransitionKeepsOutgoingCellUntilTheFirstWalkUpdate(string profile, int sign, bool firing)
    {
        var held = sign < 0 ? Keys.LEFT : Keys.RIGHT;
        var player = StandingPlayer(PlayerPhysicsProfile.FromName(profile), held);
        player.WalkingTransition(sign < 0 ? Direction.LEFT : Direction.RIGHT, firing);
        Assert.Equal(PlayerState.WALK, player.State);
        Assert.Null(player.X1RequestPresentation);
        var expected = firing ? new Player.X1RequestPose(0x31, "Shooting", 0) : new Player.X1RequestPose(0x51, "PreWalking", 0);
        Assert.Equal(expected, player.MovementRequestPresentation);
        player.Tick(held);
        Assert.Null(player.MovementRequestPresentation);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void NativeCornerRecordingRejectsCeilingBlockedKicksAndRetainsValidOnes(int caseIndex)
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "walljump-corner-native.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var testCase = fixture.RootElement.GetProperty("cases")[caseIndex];
        var trace = testCase.GetProperty("trace");
        const int offset = 5120 << 16;
        var initial = trace[0];
        Vector position = (FixedSingle.FromRawValue(initial.GetProperty("x").GetInt32() - offset),
            FixedSingle.FromRawValue(initial.GetProperty("y").GetInt32()));
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = position
        });
        player.Prepare(PlayerPhysicsProfile.Legacy);
        player.Origin = position;
        player.Fall();
        player.ClearFloorContact();
        player.SetAirSpeed(player.Physics.WalkingSpeed);
        player.Velocity = (FixedSingle.FromRawValue(initial.GetProperty("vx").GetInt32()),
            FixedSingle.FromRawValue(initial.GetProperty("vy").GetInt32()));
        player.PushKeys((Keys) initial.GetProperty("input").GetInt32());
        player.PushKeys((Keys) initial.GetProperty("input").GetInt32());
        bool valid = testCase.GetProperty("expected_wall_jump").GetBoolean();
        Assert.NotEqual(Direction.NONE, player.GetWallJumpDir()); // Geometry alone also finds the ledge in the bad cases.
        Assert.Equal(valid, player.CanWallJump);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            player.Tick((Keys) row.GetProperty("input").GetInt32());
            Assert.Equal(valid, player.WallJumping);
            if (valid)
            {
                Assert.Equal(FixedSingle.FromRawValue(row.GetProperty("x").GetInt32() - offset), player.Origin.X);
                Assert.Equal(FixedSingle.FromRawValue(row.GetProperty("y").GetInt32()), player.Origin.Y);
                Assert.Equal(FixedSingle.FromRawValue(row.GetProperty("vy").GetInt32()), player.Velocity.Y);
            }
            else
            {
                // A rejected attempt keeps falling; it must not freeze for six updates then lose its impulse.
                Assert.True(player.Origin.Y > position.Y);
                Assert.True(player.Velocity.Y > 0);
            }
        }
    }

    [Theory]
    [InlineData("legacy", false)]
    [InlineData("legacy", true)]
    [InlineData("x1", false)]
    [InlineData("x1", true)]
    [InlineData("x2", false)]
    [InlineData("x2", true)]
    [InlineData("x3", false)]
    [InlineData("x3", true)]
    public void WallKickClearanceUsesImmediateGeometryOnBothSides(string profile, bool left)
    {
        // A wall ends at Y=368. The body is below it, but a head corner remains underneath it.
        for (int y = 320; y <= 352; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 208 : 240, y), CollisionData.SOLID);
        Vector position = (left ? 225.125 : 238.875, 384.1328125);
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = position
        });
        player.Prepare(PlayerPhysicsProfile.FromName(profile));
        player.Origin = position;
        player.Fall();
        player.ClearFloorContact();
        var input = left ? Keys.LEFT : Keys.RIGHT;
        player.PushKeys(input);
        player.PushKeys(input);
        player.Velocity = (left ? -player.Physics.WalkingSpeed : player.Physics.WalkingSpeed, 1.75);
        Assert.NotEqual(Direction.NONE, player.GetWallJumpDir());
        Assert.False(player.CanWallJump);
        player.Tick(input | Keys.JUMP);
        Assert.False(player.WallJumping);
        Assert.True(player.Velocity.Y > 0);
        Assert.True(player.Origin.Y > position.Y);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WallKickClearanceIncludesTheNativeSecondPixelWithoutAdjacentCeilingContact(bool left)
    {
        // At Y=387 the ordinary adjacent ceiling query is clear. The native
        // Y=367 probe still finds the ledge (Y=366 in the offset world layout).
        engine.World.ForegroundLayout.AddMap((left ? 208 : 240, 352), CollisionData.SOLID);
        engine.World.ForegroundLayout.AddMap((left ? 192 : 256, 384), CollisionData.SOLID);
        Vector position = (left ? 214 : 250, 387);
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = position
        });
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Origin = position;
        player.Fall();
        player.ClearFloorContact();
        Assert.False(player.WorldCollider.BlockedUp);
        Assert.NotEqual(Direction.NONE, player.GetWallJumpDir());
        Assert.Equal(CollisionData.SOLID, engine.World.ForegroundLayout.GetMapFrom((player.Origin.X, 366))?.CollisionData);
        Assert.False(player.CanWallJump);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void JumpWhileDescendingALadderRetainsSpeedOnTheRequestThenInitializesFalling(bool useWallSlideTiming)
    {
        using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "gap-held-ladder-release.json")));
        foreach (var cell in fixture.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(), cell[1].GetInt32()), (CollisionData) cell[2].GetInt32());
        var trace = fixture.RootElement.GetProperty("trace");
        var initial = trace[0];
        Vector position = (FixedSingle.FromSubpixels(initial.GetProperty("x").GetInt32()),
            FixedSingle.FromSubpixels(initial.GetProperty("y").GetInt32()));
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = position
        });
        player.Prepare(PlayerPhysicsProfile.MegaManX2 with
        {
            UseOriginalWallSlideTiming = useWallSlideTiming
        });
        player.Origin = position;
        player.ClingToLadder();
        player.ClearFloorContact();
        player.Velocity = (0, -FixedSingle.FromSubpixels(initial.GetProperty("vy").GetInt32()));
        player.PushKeys(Keys.DOWN);
        player.PushKeys(Keys.DOWN);
        for (int index = 1; index < trace.GetArrayLength(); index++)
        {
            var row = trace[index];
            var input = Input(row) | (row.GetProperty("buttons").GetString()![1] == '.' ? Keys.NONE : Keys.DOWN);
            player.Tick(input);
            string frame = $"Movie frame {row.GetProperty("frame").GetInt32()}";
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()) == player.Origin.X, frame + " X");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()) == player.Origin.Y, frame + " Y");
            Assert.True(FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) == player.Velocity.X, frame + " VX");
            Assert.True(-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()) == player.Velocity.Y, frame + " VY");
        }
    }

    public void Dispose()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, null);
    }
}

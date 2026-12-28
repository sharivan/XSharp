using Moq;
using Moq.Protected;
using System.Reflection;
using XSharp.Engine.Sound;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private void PrepareVictorySound(OriginalGame game = OriginalGame.X1)
    {
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 4).ToList());
        string key = game == OriginalGame.X1 ? "Boss Defeated" : $"Native/{game}/Music/24";
        if (game != OriginalGame.X1)
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.WaveStreamUtil))!.SetValue(engine, new Mock<WaveStreamFactory>().Object);
        Set("precachedSounds", new List<PrecachedSound> { new(key, "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { [key] = 0 });
    }

    [Theory]
    [InlineData(OriginalGame.X2, 0)]
    [InlineData(OriginalGame.X2, 8)]
    [InlineData(OriginalGame.X2, 9)]
    [InlineData(OriginalGame.X3, 1)]
    public void VictoryCommandsRespectTheStageRouteAndActiveGameAtTheFourthVisit(OriginalGame game, ushort stage)
    {
        var (player, signal) = game switch
        {
            OriginalGame.X2 => StartX2(),
            _ => StartX3()
        };
        (Probe, Action) StartX2()
        {
            var room = PrepareX2VictoryRoom(stage);
            return (room.Player, room.Boss.Visit);
        }
        (Probe, Action) StartX3()
        {
            var room = PrepareX3VictoryRoom(stage);
            return (room.Player, room.Boss.Visit);
        }
        int tick = 0;
        List<(int Tick, OriginalGame Game, byte Command)> music = [];
        engine.NativeMusicRequested += (source, command) => music.Add((tick, source, command));
        signal();
        for (tick = 1; tick <= 10; tick++) player.Tick(Keys.NONE);
        if (game == OriginalGame.X2 && stage == 0) Assert.Empty(music);
        else Assert.Equal([(4, game, (byte)0x24)], music);
    }

    private void DefeatBoss(Probe player)
    {
        PrepareVictorySound();
        var demo = new DemoGameManager("victory", new LevelDefinition("stage", () => new MemoryStream()));
        demo.OnBossDefeated(engine, player);
    }

    // Drive the real placed-room subscription, including the distinct
    // rematch exit. Isolate the last two ordinary body visits after R+580.
    private sealed class X2VictoryBoss : Boss
    {
        public override OriginalGame SoundGame => OriginalGame.X2;
        protected override void OnCreate() { }
        public void Visit() => base.OnThink();
    }

    private (Probe Player, X2VictoryBoss Boss) PrepareX2VictoryRoom(ushort stage)
    {
        PrepareVictorySound(OriginalGame.X2);
        var runtime = new Mock<XSharp.Engine.IO.IRomLevelRuntime>();
        runtime.SetupGet(r => r.Type).Returns((byte) OriginalGame.X2);
        Set("mmx", runtime.Object);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, stage);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        PutCommandPlayerOnFloor(player);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var type = typeof(X2VictoryBoss);
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var boss = engine.Entities.Create<X2VictoryBoss>().Target;
        boss.Alive = true;
        Assert.True(engine.TryBeginPlacedBoss(boss, stage == 12));
        engine.FinishBossIntroduction();
        boss.Explode();
        typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!.SetValue(boss, 580);
        boss.Visit();
        Assert.True(boss.Exploding);
        Assert.False(player.StageExitActive);
        Assert.Null(engine.DelayedAction);
        return (player, boss);
    }

    // X2 USA $00:990B, $08:95DC and $08:B0C2 are separate visits.
    // The native midpoint uses integer X relative to the left edge.
    [Theory]
    [InlineData(6, -1, Direction.RIGHT, 376)]
    [InlineData(6, 0, Direction.LEFT, -376)]
    [InlineData(6, 1, Direction.LEFT, -376)]
    [InlineData(9, -1, Direction.RIGHT, 376)]
    [InlineData(10, 0, Direction.LEFT, -376)]
    [InlineData(11, 1, Direction.LEFT, -376)]
    public void X2RoomSignalAndVictoryRequestPrecedeTheGroundedSetup(ushort stage, int dx, Direction facing, int speed)
    {
        var (player, boss) = PrepareX2VictoryRoom(stage);
        player.Origin = (engine.Camera.Left.Floor() + 128 + dx + FixedSingle.FromSubpixels(255), player.Origin.Y);
        var origin = player.Origin;
        var incoming = facing == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
        player.Direction = incoming;
        boss.Visit();
        Assert.False(boss.Exploding);
        Assert.True(player.StageExitActive && player.InputLocked && player.Invincible);
        Assert.False(player.X1VictoryActive || player.TeleportSequenceActive || player.VictoryPosing);
        Assert.Equal(480, player.VictoryTimer);
        Assert.Equal(incoming, player.Direction);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.ControllerVelocity);

        player.Tick(Keys.JUMP | Keys.RIGHT);
        Assert.Equal(479, player.VictoryTimer);
        Assert.Equal(incoming, player.Direction);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.ControllerVelocity);

        player.Tick(Keys.JUMP | Keys.LEFT);
        Assert.Equal(478, player.VictoryTimer);
        Assert.Equal(facing, player.Direction);
        Assert.Equal(origin, player.Origin);
        Assert.True(player.Standing);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(speed), 0), player.ControllerVelocity);
    }

    [Fact]
    public void X2VictoryAirborneSetupDefersMotionAndRetriesAfterFloorContact()
    {
        var (player, boss) = PrepareX2VictoryRoom(7);
        player.Origin -= new Vector(16, 24);
        player.Fall();
        player.Direction = Direction.LEFT;
        var origin = player.Origin;
        boss.Visit();
        player.Tick(Keys.NONE);
        player.Tick(Keys.NONE);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Direction.LEFT, player.Direction);
        Assert.Equal(Vector.NULL_VECTOR, player.ControllerVelocity);
        player.Tick(Keys.NONE);
        Assert.Equal(origin + (0, FixedSingle.FromSubpixels(64)), player.Origin);
        for (int i = 0; i < 60 && !player.HasFloorContact; i++)
            player.Tick(Keys.NONE);
        Assert.True(player.HasFloorContact);
        player.Tick(Keys.NONE);
        Assert.Equal(Direction.LEFT, player.Direction);
        player.Tick(Keys.NONE);
        Assert.Equal(Direction.RIGHT, player.Direction);
        Assert.Equal(FixedSingle.FromSubpixels(376), player.ControllerVelocity.X);
        Assert.Equal(origin.X, player.Origin.X);
    }

    [Fact]
    public void X2RematchReleasesThePlayerWithoutRequestingVictory()
    {
        var (player, boss) = PrepareX2VictoryRoom(12);
        boss.Visit();
        Assert.False(engine.BossBattle);
        Assert.False(player.StageExitActive || player.InputLocked || player.Invincible);
        Assert.Null(engine.DelayedAction);
        player.Tick(Keys.NONE);
        player.Tick(Keys.NONE);
        Assert.False(player.StageExitActive);
        Assert.Equal(0, player.VictoryTimer);
    }

    [Theory]
    [InlineData("x1")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void DefaultVictoryTurnsInPlace(string profile)
    {
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.FromName(profile));
        PutCommandPlayerOnFloor(player);
        player.Direction = Direction.LEFT;
        DefeatBoss(player);
        Assert.False(player.X1VictoryActive);
        Assert.Equal(Direction.RIGHT, player.Direction);
        Assert.Equal(128, player.Origin.X.Floor());
    }

    [Fact]
    public void RoadAttackerIntroExitWalksAndTeleportsWithoutTheBossPose()
    {
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        PutCommandPlayerOnFloor(player);
        // Clip 6, 2720. Normalize the pinned camera center 7379 to 256.
        player.Origin += (63 + 206 / 256.0, 0);
        var origin = player.Origin;
        player.BeginX1IntroExit();
        for (int frame = 2721; frame <= 2808; frame++)
        {
            player.Tick(Keys.LEFT);
            Assert.Equal(frame switch
            {
                < 2766 => Player.X1VictoryPhase.Walk,
                2766 => Player.X1VictoryPhase.Centered,
                < 2799 => Player.X1VictoryPhase.Wait,
                < 2807 => Player.X1VictoryPhase.Depart,
                _ => Player.X1VictoryPhase.Rise
            }, player.VictoryPhase);
            if (frame is >= 2766 and < 2799)
                Assert.Equal(System.Math.Min(32, 2799 - frame), player.VictoryTimer);
            int steps = System.Math.Clamp(frame - 2721, 0, 44);
            Assert.Equal(origin.X + XSharp.Math.Fixed.FixedSingle.FromSubpixels(376 * steps), player.Origin.X);
            if (frame < 2799)
                Assert.False(player.Teleporting);
            if (frame == 2807)
                Assert.Equal(XSharp.Math.Fixed.FixedSingle.FromSubpixels(-2726), player.Velocity.Y);
        }
        Assert.Equal(origin.Y - XSharp.Math.Fixed.FixedSingle.FromSubpixels(2726), player.Origin.Y);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StrictVictoryWalksToCenterWithoutDependingOnBossType(bool airborne)
    {
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        PutCommandPlayerOnFloor(player);
        if (airborne)
        {
            player.Origin -= new XSharp.Math.Fixed.Geometry.Vector(0, 32);
            player.Fall();
        }
        DefeatBoss(player);
        Assert.True(player.X1VictoryActive);
        Assert.True(player.InputLocked);
        Assert.True(player.Invincible);
        for (int i = 0; i < 120 && System.Math.Abs(player.Origin.X.Floor() - 256) >= 2; i++)
        {
            player.Tick(Keys.NONE);
            if (player.Origin.X > 128)
                Assert.True(player.Landed);
        }
        Assert.InRange(player.Origin.X.Floor(), 255, 257);
    }
}

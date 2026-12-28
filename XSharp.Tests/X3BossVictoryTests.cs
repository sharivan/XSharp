using System.Reflection;

using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private sealed class X3VictoryBoss : Boss
    {
        public override OriginalGame SoundGame => OriginalGame.X3;
        protected override void OnCreate() { }
        public void Visit() => base.OnThink();
    }

    // Use the production room subscriptions. S is the completion visit,
    // after the final worker status, independent of each caller's lead-in.
    private (Probe Player, X3VictoryBoss Boss) PrepareX3VictoryRoom(ushort stage)
    {
        PrepareVictorySound(OriginalGame.X3);
        var runtime = new Mock<XSharp.Engine.IO.IRomLevelRuntime>();
        runtime.SetupGet(r => r.Type).Returns((byte) OriginalGame.X3);
        Set("mmx", runtime.Object);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, stage);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX3);
        PutCommandPlayerOnFloor(player);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var type = typeof(X3VictoryBoss);
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var boss = engine.Entities.Create<X3VictoryBoss>().Target;
        boss.Alive = true;
        Assert.True(engine.TryBeginPlacedBoss(boss, stage == 12));
        engine.FinishBossIntroduction();
        boss.Explode();
        typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!.SetValue(boss, boss.X3Defeat.ExitVisit - 2);
        boss.Visit(); // S-1
        Assert.True(boss.Exploding);
        Assert.False(player.StageExitActive);
        Assert.Equal(0, player.VictoryTimer);
        Assert.Null(engine.DelayedAction);
        return (player, boss);
    }

    // X3 USA $00:9C8A, $04:81D0 and $04:9D12 are three separate dispatches.
    // The comparison subtracts the integer camera left before testing $0080.
    [Theory]
    [InlineData(1, 127, Direction.RIGHT, 376)]
    [InlineData(2, 128, Direction.LEFT, -376)]
    [InlineData(8, 129, Direction.LEFT, -376)]
    public void X3VictoryDefersFacingAndKeepsTheGroundRegisterWithoutWalking(
        ushort stage, int x, Direction facing, int speed)
    {
        var (player, boss) = PrepareX3VictoryRoom(stage);
        player.Origin = (engine.Camera.Left.Floor() + x + FixedSingle.FromSubpixels(255), player.Origin.Y);
        var origin = player.Origin;
        var incoming = facing == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
        player.Direction = incoming;

        boss.Visit(); // S
        Assert.False(boss.Exploding);
        Assert.True(player.StageExitActive && player.InputLocked && player.Invincible);
        Assert.False(player.X1VictoryActive || player.TeleportSequenceActive || player.VictoryPosing);
        Assert.Equal(480, player.VictoryTimer);
        Assert.Equal(incoming, player.Direction);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.ControllerVelocity);

        player.Tick(Keys.JUMP | Keys.LEFT); // S+1 only requests $1A/$00
        Assert.Equal(479, player.VictoryTimer);
        Assert.Equal(incoming, player.Direction);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.ControllerVelocity);

        for (int visit = 2; visit <= 5; visit++)
        {
            player.Tick(Keys.JUMP | Keys.RIGHT);
            Assert.Equal(480 - visit, player.VictoryTimer);
            Assert.Equal(facing, player.Direction);
            Assert.Equal(origin, player.Origin);
            Assert.True(player.Standing);
            Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(speed), 0), player.ControllerVelocity);
        }
    }

    [Fact]
    public void X3VictoryLoadsTheAirRowBeforeMotionAndRetriesSetupAfterTheLandingPoll()
    {
        var (player, boss) = PrepareX3VictoryRoom(6);
        player.Origin -= new Vector(16, 24);
        player.AscendingJump(4);
        player.Direction = Direction.LEFT;
        var origin = player.Origin;
        player.Velocity = (2, -3);
        boss.Visit();
        Assert.Equal(new Vector(2, -3), player.ControllerVelocity);
        player.Tick(Keys.RIGHT);
        Assert.Equal(new Vector(2, -3), player.ControllerVelocity);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Direction.LEFT, player.Direction);

        player.Tick(Keys.NONE); // $04:9D46 -> $06:B2C0
        Assert.True(player.Falling);
        Assert.Equal(Vector.NULL_VECTOR, player.ControllerVelocity);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(Direction.LEFT, player.Direction);
        Assert.Equal(478, player.VictoryTimer);

        // The action uses its own $40 acceleration, even in a gravity field.
        player.FieldGravity = 21;
        for (int step = 1; step <= 2; step++)
        {
            player.Tick(Keys.LEFT | Keys.JUMP);
            Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(64 * step)), player.ControllerVelocity);
            Assert.Equal(origin + (0, FixedSingle.FromSubpixels(32 * step * (step + 1))), player.Origin);
            Assert.Equal(Direction.LEFT, player.Direction);
        }
        for (int i = 0; i < 60 && !player.HasFloorContact; i++)
            player.Tick(Keys.NONE);
        Assert.True(player.HasFloorContact);
        var landing = player.Origin;
        var landingSpeed = player.ControllerVelocity;
        Assert.Equal(origin.X, landing.X);
        Assert.Equal(Direction.LEFT, player.Direction);
        player.Tick(Keys.NONE); // $04:9D90 clears the substate, without reentering it.
        Assert.Equal(landing, player.Origin);
        Assert.Equal(landingSpeed, player.ControllerVelocity);
        Assert.Equal(Direction.LEFT, player.Direction);
        player.Tick(Keys.NONE);
        Assert.Equal(landing, player.Origin);
        Assert.True(player.Falling); // $04:9D86 refreshes the descriptor only.
        Assert.Equal(Direction.RIGHT, player.Direction);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(376), landingSpeed.Y), player.ControllerVelocity);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        player.Tick(Keys.NONE); // $04:9DE4 selects idle on the following visit.
        Assert.True(player.Standing);
        Assert.Equal(landing, player.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(376), landingSpeed.Y), player.ControllerVelocity);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3ZeroHealthBlocksBothTheRoomSignalAndTheNextPlayerRequest(bool afterSignal)
    {
        var (player, boss) = PrepareX3VictoryRoom(7);
        player.EnableDamage();
        if (afterSignal)
        {
            boss.Visit();
            Assert.True(player.StageExitActive);
        }
        player.Die();
        Assert.True(player.Dying);
        if (!afterSignal)
            boss.Visit();
        player.Tick(Keys.NONE);
        Assert.False(boss.Exploding);
        Assert.True(player.Dying);
        Assert.False(player.StageExitActive);
        Assert.Null(engine.DelayedAction);
        Assert.Equal(0, player.VictoryTimer);
    }

    [Fact]
    public void X3RematchReleasesControlWithoutAStageVictory()
    {
        var (player, boss) = PrepareX3VictoryRoom(12);
        boss.Visit(); // $04:D8EF sets $80, rejected by $04:81D5.
        Assert.False(engine.BossBattle || engine.BossIntroducing);
        Assert.False(player.StageExitActive || player.InputLocked || player.Invincible);
        Assert.Null(engine.DelayedAction);
        player.Tick(Keys.NONE);
        player.Tick(Keys.NONE);
        Assert.False(player.StageExitActive);
        Assert.Equal(0, player.VictoryTimer);
    }
}

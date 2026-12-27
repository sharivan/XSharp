using System.IO.Compression;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1TopLadderExitFollowsTheOriginalIcelessClipIncludingRequestAndFinalMotion()
        =>ReplayX1InitialClip("iceless-ladder.json");

    [Fact]
    public void X1GroundWalkingStartFollowsTheNativeRequestAndInitializationAfterLadderExit()
        =>ReplayX1InitialClip("iceless-walking.json");

    [Fact]
    public void X1StrictDashJumpPreparesTheCapturedImpulseBeforeItsFirstDisplacement()
    {
        using var data=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/X1/iceless-ground-jump.json")));
        foreach(var cell in data.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(),cell[1].GetInt32()),(CollisionData)cell[2].GetInt32());
        Probe player=engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        var rows=data.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        var first=rows[0];
        player.Origin=(FixedSingle.FromSubpixels(first.GetProperty("x").GetInt32()),FixedSingle.FromSubpixels(first.GetProperty("y").GetInt32()));
        player.Dash(Direction.LEFT,31);
        // Native111 has floor contact04 in both current and retained flags.
        // A clip initialized mid-dash must import that latch as well as velocity.
        player.ConfirmFloorContact();
        player.Velocity=(FixedSingle.FromSubpixels(first.GetProperty("vx").GetInt32()),-FixedSingle.FromSubpixels(first.GetProperty("vy").GetInt32()));
        player.PushKeys((Keys)first.GetProperty("input").GetInt32());
        player.PushKeys((Keys)first.GetProperty("input").GetInt32());
        for(int index=1;index<rows.Length;index++)
        {
            var row=rows[index];player.Tick((Keys)row.GetProperty("input").GetInt32());
            int frame=row.GetProperty("frame").GetInt32();
            Assert.True(player.Origin.X==FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()),$"Frame{frame}: X={player.Origin.X}");
            Assert.True(player.Origin.Y==FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()),$"Frame{frame}: Y={player.Origin.Y}");
            Assert.True(player.Velocity.X==FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()),$"Frame{frame}: VX={player.Velocity.X}");
            Assert.True(player.Velocity.Y==-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()),$"Frame{frame}: VY={player.Velocity.Y}");
            Assert.True(player.Jumping || player.GoingUp);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1StrictFullWalkingJumpDispatchesImmediatelyButPrewalkingPrepares(bool preparing)
    {
        var player=StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Walk(Direction.RIGHT,preparing);
        player.PushKeys(Keys.RIGHT);
        player.PushKeys(Keys.RIGHT);
        var origin=player.Origin;
        player.Tick(Keys.RIGHT|Keys.JUMP);
        Assert.True(player.Jumping);
        Assert.Equal(preparing ? origin : origin+new XSharp.Math.Fixed.Geometry.Vector(player.Physics.WalkingSpeed,-player.Physics.JumpSpeed+player.Physics.Gravity),player.Origin);
        Assert.Equal(preparing ? FixedSingle.ZERO : player.Physics.WalkingSpeed,player.Velocity.X);
        Assert.Equal(-player.Physics.JumpSpeed+(preparing ? FixedSingle.ZERO : player.Physics.Gravity),player.Velocity.Y);
    }

    [Fact]
    public void X1StrictWallSlideRequestAndKickFollowTheOriginalConsecutiveMotion()
    {
        using var data=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/X1/iceless-wall.json")));
        foreach(var cell in data.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(),cell[1].GetInt32()),(CollisionData)cell[2].GetInt32());
        Probe player=engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        var rows=data.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        var first=rows[0];
        player.Origin=(FixedSingle.FromSubpixels(first.GetProperty("x").GetInt32()),FixedSingle.FromSubpixels(first.GetProperty("y").GetInt32()));
        player.AscendingJump(9);
        player.Direction=Direction.LEFT;
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.Velocity=(FixedSingle.FromSubpixels(first.GetProperty("vx").GetInt32()),-FixedSingle.FromSubpixels(first.GetProperty("vy").GetInt32()));
        player.PushKeys((Keys)first.GetProperty("input").GetInt32());
        player.PushKeys((Keys)first.GetProperty("input").GetInt32());
        using var scene = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs/parity/iceless/native/scene.bin.gz")), CompressionMode.Decompress);
        var ram = new byte[8192];
        for (int i = 0; i <= first.GetProperty("frame").GetInt32(); ++i)
            scene.ReadExactly(ram);
        for(int index=1;index<rows.Length;index++)
        {
            scene.ReadExactly(ram);
            var row=rows[index];player.Tick((Keys)row.GetProperty("input").GetInt32());
            int frame=row.GetProperty("frame").GetInt32();
            Assert.True(player.Origin.X==FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()),$"Frame{frame}: X={player.Origin.X}, state={player.State}");
            Assert.True(player.Origin.Y==FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()),$"Frame{frame}: Y={player.Origin.Y}, state={player.State}");
            Assert.True(player.Velocity.X==FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()),$"Frame{frame}: VX={player.Velocity.X}");
            Assert.True(player.Velocity.Y==-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()),$"Frame{frame}: VY={player.Velocity.Y}");
            var slot = ram.AsSpan(0xBA8, 0x80);
            Assert.Equal(row.GetProperty("state").GetInt32(), (int)slot[2]);
            Assert.Equal(slot[2] == 0x12, player.WallSliding);
            Assert.Equal(slot[2] == 0x10 ? (byte?)slot[3] : null, player.X1WallKickSubstate);
            if (slot[2] == 0x10)
            {
                Assert.True(player.WallJumping);
                Assert.Equal(PlayerState.WALL_JUMP, player.State);
                Assert.Equal((slot[0x11] & 0x40) == 0 ? Direction.LEFT : Direction.RIGHT, player.Direction);
                Assert.False(player.Falling);
                Assert.Equal(slot[3] == 0 ? "WallSliding" : "WallJumping", player.CurrentAnimationName);
                if (slot[3] != 0)
                {
                    Assert.Equal(slot[0x17], player.X1AirPresentation?.Image);
                    Assert.Equal(slot[0x13], player.X1AirPresentation?.Ticks);
                }
            }
            else if (player.WallJumpAge != 0)
                Assert.Equal(PlayerState.GOING_UP, player.State);
            var timers = player.X1MovementClocks;
            Assert.Equal((int)slot[0x4F], timers?.WalkingResume);
            Assert.Equal(slot[2] == 0x12 && slot[3] == 2 ? (int?)slot[0x77] : null, timers?.SlideTimer);
            Assert.Equal(slot[2] == 0x10 && slot[3] is 2 or 4 ? (int?)slot[0x4E] : null, timers?.ActionTimer);
            if (slot[2] == 0x12 && slot[3] == 0)
            {
                Assert.Equal(slot[0x17], player.X1RequestPresentation?.Image);
                Assert.Equal(slot[0x13], player.X1MovementRequestTicks);
            }
            else if (slot[2] == 0x12 || slot[2] == 0x10 && slot[3] == 0)
            {
                Assert.Equal(slot[0x17], player.X1WallSlidePresentation?.Image);
                Assert.Equal(slot[0x13], player.X1WallSlideTicks);
            }
            else
                Assert.Null(player.X1WallSlideTicks);
        }
    }

    [Fact]
    public void X1StrictLedgeClearanceUsesTheFinalHorizontalPositionBeforeTheCeilingProbe()
    {
        using var data=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/X1/iceless-ceiling.json")));
        foreach(var cell in data.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(),cell[1].GetInt32()),(CollisionData)cell[2].GetInt32());
        Probe player=engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        var rows=data.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        var first=rows[0];
        player.Origin=(FixedSingle.FromSubpixels(first.GetProperty("x").GetInt32()),FixedSingle.FromSubpixels(first.GetProperty("y").GetInt32()));
        player.AscendingJump(23);
        player.Direction=Direction.RIGHT;
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.Velocity=(FixedSingle.FromSubpixels(first.GetProperty("vx").GetInt32()),-FixedSingle.FromSubpixels(first.GetProperty("vy").GetInt32()));
        player.PushKeys((Keys)first.GetProperty("input").GetInt32());
        player.PushKeys((Keys)first.GetProperty("input").GetInt32());
        for(int index=1;index<rows.Length;index++)
        {
            var row=rows[index];player.Tick((Keys)row.GetProperty("input").GetInt32());
            int frame=row.GetProperty("frame").GetInt32();
            Assert.True(player.Origin.X==FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()),$"Frame{frame}: X={player.Origin.X}");
            Assert.True(player.Origin.Y==FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()),$"Frame{frame}: Y={player.Origin.Y}");
            Assert.True(player.Velocity.X==FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()),$"Frame{frame}: VX={player.Velocity.X}");
            Assert.True(player.Velocity.Y==-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()),$"Frame{frame}: VY={player.Velocity.Y}");
        }
    }

    [Fact]
    public void X1StrictActualCeilingContactStillStopsTheJumpOnTheNextControllerUpdate()
    {
        engine.World.ForegroundLayout.AddMap((64,256),CollisionData.SOLID);
        Probe player=engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Origin=(72,292);
        player.AscendingJump(5);
        player.Velocity=(0,-3);
        player.PushKeys(Keys.JUMP);
        player.PushKeys(Keys.JUMP);
        player.Tick(Keys.JUMP);
        var contact=player.Origin;
        var retained=player.Velocity;
        Assert.True(retained.Y<0);
        Assert.True(contact.Y>292+retained.Y);
        player.Tick(Keys.JUMP);
        Assert.Equal(contact,player.Origin);
        Assert.Equal(retained,player.Velocity);
        Assert.True(player.Falling);
        player.Tick(Keys.JUMP);
        Assert.True(player.Velocity.Y>=0);
        Assert.True(player.Origin.Y>=contact.Y);
    }

    private void ReplayX1InitialClip(string file)
    {
        using var data=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/X1",file)));
        foreach(var cell in data.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(),cell[1].GetInt32()),(CollisionData)cell[2].GetInt32());
        Probe player=engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Direction=Direction.LEFT;
        var rows=data.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        var first=rows[0];
        player.Origin=(FixedSingle.FromSubpixels(first.GetProperty("x").GetInt32()),FixedSingle.FromSubpixels(first.GetProperty("y").GetInt32()));
        player.ClingToLadder();
        for(int frame=1;frame<rows.Length;frame++)
        {
            var row=rows[frame];player.Tick((Keys)row.GetProperty("input").GetInt32(),animate:true);
            Assert.True(player.Origin.X==FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()),$"Frame{frame}: X={player.Origin.X}");
            Assert.True(player.Origin.Y==FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()),$"Frame{frame}: Y={player.Origin.Y}");
            Assert.True(player.Velocity.X==FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()),$"Frame{frame}: VX={player.Velocity.X}, pre={player.PreWalking}, walk={player.WalkingOnly}, anim={player.CurrentAnimation?.CurrentFrame}");
            Assert.True(player.Velocity.Y==-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()),$"Frame{frame}: VY={player.Velocity.Y}");
            Assert.Equal(row.GetProperty("state").GetInt32()==38,player.TopLadderClimbing);
            Assert.Equal(row.GetProperty("state").GetInt32()==42,player.OnLadderOnly);
            Assert.Equal(row.GetProperty("state").GetInt32()==0,player.Standing);
            Assert.Equal(row.GetProperty("state").GetInt32()==2,player.PreWalking);
            Assert.Equal(row.GetProperty("state").GetInt32()==4,player.WalkingOnly);
        }
    }

    [Fact]
    public void X1HeartHoldRetainsTheRiseCellAndSavesTheActionOnlyOnce()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.AscendingJump(11);
        var animation = player.CurrentAnimation;
        var pose = new Player.X1AirPose(0x19, 2, "GoingUp", 0);
        Assert.Equal(pose, player.X1AirPresentation);

        player.BeginX1HeartHold();
        player.BeginX1HeartHold();
        Assert.Equal(PlayerState.HEART_HOLD, player.State);
        Assert.Equal(PlayerState.GOING_UP, player.X1SavedController);
        Assert.Equal(pose, player.X1AirPresentation);
        Assert.Same(animation, player.CurrentAnimation);

        player.EndX1HeartHold();
        Assert.Equal(PlayerState.GOING_UP, player.State);
        Assert.Null(player.X1SavedController);
        Assert.Equal(pose, player.X1AirPresentation);
        Assert.Same(animation, player.CurrentAnimation);
    }

    [Fact]
    public void X1StrictFallAndLandingPreserveTheOriginalFractionAndStoredSpeedUntilIdle()
    {
        using var data=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Fixtures/X1/iceless-landing.json")));
        foreach(var cell in data.RootElement.GetProperty("cells").EnumerateArray())
            engine.World.ForegroundLayout.AddMap((cell[0].GetInt32(),cell[1].GetInt32()),(CollisionData)cell[2].GetInt32());
        Probe player=engine.Entities.Create<Probe>();
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        var rows=data.RootElement.GetProperty("frames").EnumerateArray().ToArray();
        var first=rows[0];
        // The native platform's stale-slot carry on319 is an actor-pool effect,
        // not a falling-controller displacement. Initialize this clip after it.
        player.Origin=(FixedSingle.FromSubpixels(first.GetProperty("x").GetInt32()),FixedSingle.FromSubpixels(first.GetProperty("y").GetInt32()));
        player.Fall();
        player.Velocity=(FixedSingle.FromSubpixels(first.GetProperty("vx").GetInt32()),-FixedSingle.FromSubpixels(first.GetProperty("vy").GetInt32()));
        player.PushKeys(Keys.NONE);player.PushKeys(Keys.NONE);
        for(int i=1;i<rows.Length;i++)
        {
            var row=rows[i];player.Tick((Keys)row.GetProperty("input").GetInt32(),animate:true);
            int frame=row.GetProperty("frame").GetInt32();
            Assert.True(player.Origin.X==FixedSingle.FromSubpixels(row.GetProperty("x").GetInt32()),$"Frame{frame}: X={player.Origin.X}");
            Assert.True(player.Origin.Y==FixedSingle.FromSubpixels(row.GetProperty("y").GetInt32()),$"Frame{frame}: Y={player.Origin.Y}");
            Assert.True(player.Velocity.X==FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()),$"Frame{frame}: VX={player.Velocity.X}");
            Assert.True(player.Velocity.Y==-FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()),$"Frame{frame}: VY={player.Velocity.Y}");
            Assert.Equal(row.GetProperty("state").GetInt32()==10,player.Landing);
        }
    }

    [Fact]
    public void X1LadderPolicyHasImmediateInputAndMoveBeforeTimerWithoutChangingOtherProfiles()
    {
        var x1=PlayerPhysicsProfile.MegaManX;
        Assert.True(x1.UseOriginalLadderTiming);Assert.True(x1.TopLadderClimbMovesBeforeTimer);
        Assert.Equal(0,x1.LadderMovementInputLatency);Assert.Equal(0,x1.LadderDescentInputLatency);
        Assert.Equal(7,x1.LadderMountDuration);Assert.Equal(24,x1.TopLadderDescendOffset);
        Assert.False(PlayerPhysicsProfile.MegaManX2.TopLadderClimbMovesBeforeTimer);
        Assert.False(PlayerPhysicsProfile.MegaManX3.TopLadderClimbMovesBeforeTimer);
        Assert.False(PlayerPhysicsProfile.Legacy.UseOriginalLadderTiming);
        var strict=PlayerPhysicsProfile.MegaManXStrict;
        Assert.IsType<StrictMegaManXPhysicsProfile>(strict);
        Assert.Equal("x1-strict",strict.Name);
        Assert.True(strict.UseOriginalWalkingStartTiming);Assert.True(strict.UseOriginalWalkingStopTiming);
        Assert.True(strict.UseOriginalWalkingResumeTiming);Assert.True(strict.PreserveWalkingTransitionVelocity);
        Assert.True(strict.PauseAfterWalkingAnimation);Assert.False(strict.PauseOnGroundTurn);
        Assert.Equal(0,strict.MovementInputLatency);
        Assert.True(strict.PrepareGroundJumpImpulse);Assert.True(strict.LaunchWalkingJumpImmediately);
        Assert.True(strict.UseOriginalWallSlideTiming);Assert.True(strict.UseOriginalWallJumpTiming);
        Assert.Equal(13,strict.WallJumpDuration);Assert.False(strict.PauseOnAirTurn);
        Assert.True(strict.DeferWorldCeilingContact);Assert.False(x1.DeferWorldCeilingContact);
        Assert.True(strict.CompletePlayerPhysicsBeforeActors);Assert.False(x1.CompletePlayerPhysicsBeforeActors);
        Assert.True(strict.UseOriginalLandingTiming);Assert.False(x1.UseOriginalLandingTiming);
        Assert.True(strict.DeferFlatFloorContact);Assert.False(x1.DeferFlatFloorContact);
        Assert.True(strict.DeferTopLadderContact);Assert.False(x1.DeferTopLadderContact);
        Assert.True(strict.UseInclusiveWorldFloorProbes);Assert.False(x1.UseInclusiveWorldFloorProbes);
        Assert.False(x1.UseOriginalWallSlideTiming);Assert.False(x1.UseOriginalWallJumpTiming);
        Assert.Equal(14,x1.WallJumpDuration);Assert.True(x1.PauseOnAirTurn);
        Assert.False(x1.PrepareGroundJumpImpulse);Assert.False(x1.LaunchWalkingJumpImmediately);
        Assert.False(x1.UseOriginalWalkingStartTiming);Assert.False(x1.UseOriginalWalkingStopTiming);
        Assert.False(x1.UseOriginalWalkingResumeTiming);Assert.False(x1.PreserveWalkingTransitionVelocity);
        Assert.False(x1.PauseAfterWalkingAnimation);Assert.True(x1.PauseOnGroundTurn);
        Assert.Equal(1,x1.MovementInputLatency);
        Assert.True(PlayerPhysicsProfile.MegaManX2.UseOriginalWalkingStartTiming);
        Assert.True(PlayerPhysicsProfile.MegaManX3.UseOriginalWalkingStartTiming);
        Assert.False(PlayerPhysicsProfile.Legacy.UseOriginalWalkingStartTiming);
    }
}

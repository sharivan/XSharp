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
        Assert.False(x1.UseOriginalWalkingStartTiming);Assert.False(x1.UseOriginalWalkingStopTiming);
        Assert.False(x1.UseOriginalWalkingResumeTiming);Assert.False(x1.PreserveWalkingTransitionVelocity);
        Assert.False(x1.PauseAfterWalkingAnimation);Assert.True(x1.PauseOnGroundTurn);
        Assert.Equal(1,x1.MovementInputLatency);
        Assert.False(PlayerPhysicsProfile.MegaManX2.UseOriginalWalkingStartTiming);
        Assert.False(PlayerPhysicsProfile.MegaManX3.UseOriginalWalkingStartTiming);
        Assert.False(PlayerPhysicsProfile.Legacy.UseOriginalWalkingStartTiming);
    }
}

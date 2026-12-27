using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Gameplay.X2;

internal sealed class X2PlayerAnimationParityAudit
{
    public int? FirstDifference { get; private set; }
    public int ComparedStates { get; private set; }
    public int ExactStates { get; private set; }
    public List<object> FirstDifferences { get; }=[];
    private readonly List<string> controlTrace=["frame,before,after,before_vy,vy,moved,landed,wall_jump,wall_age,ladder_moving,shots,remaining,flags,frame_flags,script,cached_frame,jump_held,direction_held,previous_facing_blocked,logic_counter,walking_resume_updates,dash_pressed"];
    public void WriteControlTrace(string path)=>File.WriteAllLines(path,controlTrace);
    public string Scope => "Player sprite-00 animation countdown, entry flags, pending image flag, script address and cached tile image. Original controller commands are not supplied during hosted replay. Transfer timing, pixels and other player sprite variants remain separate acceptance work.";
    public void Observe(int frame,ReadOnlySpan<byte> memory,BaseEngine engine)
    {
        const int p=0x9D8;
        var actor=engine.Entities.OfType<PlayerAnimationController>().Single();var state=actor.OriginalState;
        int[] expected=[memory[p+0x13],memory[p+0x0F],memory[p+0x17],BinaryPrimitives.ReadUInt16LittleEndian(memory[(p+0x14)..]),memory[p+0xA4]];
        int[] actual=[state.Remaining,state.Flags,state.FrameFlags,state.ScriptAddress,actor.CachedFrame];
        var input=actor.LastInput;
        controlTrace.Add(string.Join(",",frame,(int)input.Before,(int)input.After,input.BeforeVelocityY.RawValue>>8,
            input.VelocityY.RawValue>>8,input.Moved?1:0,input.Landed?1:0,input.WallJumping?1:0,input.WallJumpAge,
            input.LadderMoving?1:0,string.Join(";",actor.LastShotPoses),string.Join(",",expected),input.JumpHeld?1:0,
            input.DirectionHeld?1:0,input.PreviousFacingBlocked?1:0,memory[0x9CC],input.WalkingResumeUpdates,input.DashPressed?1:0));
        ComparedStates++;
        if(expected.SequenceEqual(actual)) ExactStates++;
        else
        {
            FirstDifference??=frame;
            if(FirstDifferences.Count<16) FirstDifferences.Add(new {frame,expected,actual,playerState=engine.Player.State.ToString(),
                input=new {before=input.Before.ToString(),after=input.After.ToString(),beforeVy=input.BeforeVelocityY.RawValue>>8,
                    vy=input.VelocityY.RawValue>>8,input.Moved,input.Landed,input.WallJumping,input.WallJumpAge,input.LadderMoving,
                    input.JumpHeld,input.DirectionHeld,input.PreviousFacingBlocked,input.WalkingResumeUpdates,input.DashPressed}});
        }
    }
}

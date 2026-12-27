using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

[Serializable]
public readonly record struct X2PlayerAnimationInput(PlayerState Before, PlayerState After,
    FixedSingle BeforeVelocityY, FixedSingle VelocityY, bool Moved, bool Landed, bool WallJumping, int WallJumpAge, bool LadderMoving,
    bool JumpHeld = true, bool DirectionHeld = false, bool PreviousFacingBlocked = false, int WalkingResumeUpdates = 0)
{
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public bool DashPressed { get; init; }
}

/// <summary>
/// Experimental adapter from resolved engine player control to native animation commands.
/// Independent of devices and reference traces; hosted control parity is audited separately.
/// </summary>
[Serializable]
public sealed class X2PlayerAnimationControl
{
    private enum Mode : byte
    {
        Idle, Turn, Walk, Rising, Falling, Landing, Dash, DashStop, Wall, WallKick, Mount, Ladder, TopUp, TopDown
    }
    private Mode mode;
    private X2PlayerAnimationClock clock = new();
    private X2SpriteGraphicsControl graphics = new();
    private byte bias = 73;
    private int shooting = -1;
    private byte[] pendingShots = [];
    private bool pendingGroundJump;
    private bool topClimbWasMoving;
    public X2PlayerAnimationState State => clock.State;
    public byte CachedFrame => graphics.CachedFrame;
    public X2SpriteTileTransfer[] LastTransfers { get; private set; } = [];
    /// <summary>Aligns the supported idle player and graphics page once. Subsequent updates use typed control inputs.</summary>
    public void ImportInitialState(ReadOnlySpan<byte> memory)
    {
        const int player = 0x9D8;
        // $08:B97C selects sheet $18 for a helmet. The $2F:A000 and
        // $2F:A048 animation entries both point to $2F:A222. The draw
        // tables differ, so this only admits the same default transfer page.
        if (memory.Length != 0x2000 || memory[player + 0x02] != 0 || memory[player + 0x10] != 255 ||
            (memory[player + 0x16] != 0 && (memory[player + 0x16] != 0x18 || (memory[0x1FD0] & 1) == 0)) ||
            memory[player + 0x18] != 0 || (memory[player + 0x31] | memory[player + 0x32] << 8) != 0x9609)
            throw new ArgumentException("Expected the documented idle player sheet and default graphics page.", nameof(memory));
        clock.ImportInitialState((ushort) (memory[player + 0x14] | memory[player + 0x15] << 8), memory[player + 0x13], memory[player + 0x17]);
        graphics.Reset(memory[player + 0xA4]);
        bias = memory[player + 0x6F];
        shooting = unchecked((sbyte) memory[player + 0x50]);
        mode = Mode.Idle;
        pendingShots = [];
        pendingGroundJump = false;
        topClimbWasMoving = false;
        LastTransfers = [];
    }
    /// <summary>Queues a successfully allocated weapon's native doubled gun-pose index.</summary>
    public void QueueShot(byte poseIndex)
    {
        if ((poseIndex & 1) != 0)
            throw new ArgumentOutOfRangeException(nameof(poseIndex), "Native gun-pose indices are even.");
        pendingShots = [.. pendingShots, (byte) (poseIndex / 2)];
    }

    internal byte QueueStrikeChainPose()
    {
        // $08:C43E injects Shot while the hook is attached. $B781
        // takes the phase from the outgoing script before motion. A
        // renewed request sets the pending bit even on a repeated image.
        int phase = mode is Mode.Walk or Mode.Rising or Mode.Falling or Mode.Landing or
            Mode.Dash or Mode.Wall or Mode.WallKick ? clock.State.Flags & 15 : 0;
        byte pose = (byte)(2 * (Base(mode) + phase));
        QueueShot(pose);
        return pose;
    }

    public void Step(X2PlayerAnimationInput input)
    {
        bool idleInitialization = input.Before == PlayerState.STAND && mode != Mode.Idle;
        if (idleInitialization)
        {
            mode = Mode.Idle;
            clock.Set((byte) (bias));
        }
        bool shotThisUpdate = pendingShots.Length != 0;
        foreach (byte sequence in pendingShots)
        {
            clock.Set(sequence);
            if (mode != Mode.Idle)
                clock.RestorePreviousCountdown();
            shooting = 16;
            bias = 0;
        }
        pendingShots = [];
        bool advance = true;
        if (input.Before == PlayerState.PRE_WALK && input.After == PlayerState.WALK)
            advance = false; // Walking initialization installs speed before selecting its sequence next update.
        else if (input.Before == PlayerState.STAND && input.After == PlayerState.STAND && input.DirectionHeld && !input.PreviousFacingBlocked &&
            (input.WalkingResumeUpdates > 0 || shooting >= 0))
            advance = false; // Current input requests walking before idle's animation helper, even if buffered motion follows later.
        else if (input.Before == PlayerState.STAND && input.After == PlayerState.WALK && !input.Moved)
            advance = false;
        else if (mode == Mode.Turn && input.Before == PlayerState.WALK && input.After == PlayerState.STAND)
        {
            mode = Mode.Walk;
            clock.Set((byte) (9 + bias));
            advance = false;
        }
        else if (input.Before is PlayerState.PRE_DASH or PlayerState.DASH && input.After == PlayerState.POST_DASH)
            advance = false; // The stop request returns before running its own controller.
        else if (input.Before == PlayerState.POST_DASH && mode != Mode.DashStop)
        {
            mode = Mode.DashStop;
            clock.Set((byte) (23 + bias));
            advance = input.After == PlayerState.POST_DASH;
        }
        else if (input.After == PlayerState.JUMP && !input.Moved && input.Before is not (PlayerState.JUMP or PlayerState.GOING_UP or PlayerState.FALL))
        {
            // $08:BB49 admits a fresh dash from $00/$02/$04/$0A. $9C88
            // selects that sequence before $9CCC prepares the jump, then
            // returns without advancing the first cell.
            if (input.Before is (PlayerState.STAND or PlayerState.PRE_WALK or PlayerState.WALK or PlayerState.LAND) &&
                input.DashPressed && !input.PreviousFacingBlocked)
            {
                mode = Mode.Dash;
                clock.Set((byte) (Base(mode) + bias));
            }
            pendingGroundJump = true;
            advance = false;
        }
        else if (input.WallJumping && input.WallJumpAge < 2)
        {
            // The first wall dispatch may already request the kick.
            // It still binds and advances the slide before takeoff.
            if (input.Before == PlayerState.WALL_SLIDE && mode != Mode.Wall)
            {
                mode = Mode.Wall;
                clock.Set((byte)(Base(mode) + bias));
            }
            advance = mode == Mode.Wall;
        }
        else if (input.After == PlayerState.STAND && input.Before is PlayerState.PRE_WALK or PlayerState.WALK or PlayerState.LAND or PlayerState.POST_DASH or PlayerState.TOP_LADDER_CLIMB)
            advance = false;
        else if (mode == Mode.WallKick && (!input.WallJumping || input.WallJumpAge >= 14))
        {
            if (input.WallJumping && !input.JumpHeld || input.After == PlayerState.FALL && input.Before == PlayerState.WALL_JUMP)
                advance = false; // Cancellation requests falling without running its initialization yet.
            else if (input.VelocityY >= 0)
            {
                mode = Mode.Falling;
                clock.Set((byte) (4 + bias));
            }
            else
            {
                mode = Mode.Rising;
                clock.Set((byte) (3 + bias));
                advance = false;
            }
        }
        else if (input.After == PlayerState.WALL_SLIDE && input.Before != PlayerState.WALL_SLIDE)
        {
            // Late wall contact requests the wall controller after the current air animation.
            if (mode == Mode.Rising && input.VelocityY > 0)
            {
                mode = Mode.Falling;
                clock.Set((byte) (4 + bias));
            }
        }
        else if (input.After == PlayerState.PRE_LADDER_CLIMB && input.Before != PlayerState.PRE_LADDER_CLIMB)
        {
            if (mode == Mode.Rising && input.BeforeVelocityY < 0 && input.VelocityY > 0)
            {
                mode = Mode.Falling;
                clock.Set((byte) (4 + bias));
            }
            advance = false; // The mount request returns before advancing the preceding air animation.
        }
        else if (input.Before == PlayerState.PRE_LADDER_CLIMB && input.After == PlayerState.LADDER)
            advance = false; // Preserve the completed mount while ordinary ladder initialization is pending.
        else if (input.Before == PlayerState.LADDER && input.After == PlayerState.FALL)
            advance = false; // B362..B380 requests falling before the ladder animation/shooting helper.
        else if (input.After is PlayerState.TOP_LADDER_DESCEND or PlayerState.TOP_LADDER_CLIMB && input.Before != input.After)
            advance = false; // Request the top controller; its sequence starts on the next update.
        else if (input.Before == PlayerState.GOING_UP && input.After == PlayerState.FALL && !input.Moved && input.VelocityY < 0)
            advance = false; // A retained ceiling latch requests falling without advancing the old air script.
        else if (input.Before == PlayerState.WALL_SLIDE && input.After == PlayerState.FALL)
        {
            // Wall control requests falling after its current animation update.
        }
        else if (input.After == PlayerState.FALL && input.Before is PlayerState.WALK or PlayerState.PRE_WALK)
        {
            advance = false; // Support loss requests falling before the animation helper.
        }
        else
        {
            Mode next = Select(input);
            if (pendingGroundJump && input.Moved)
            {
                next = Mode.Rising;
                pendingGroundJump = false;
            }
            if ((mode is Mode.Rising or Mode.Falling or Mode.WallKick) && (next is Mode.Idle or Mode.Walk or Mode.Landing) && input.Landed)
                clock.Set((byte) (7 + bias));
            if (next != mode)
            {
                mode = next;
                if (mode is Mode.Mount or Mode.TopUp or Mode.TopDown)
                {
                    bias = 73;
                    shooting = -1;
                    clock.Set((byte) (Base(mode) + bias));
                    advance = false;
                    if (mode == Mode.Mount)
                        clock.Set(104);
                }
                else
                {
                    clock.Set((byte) (Base(mode) + bias));
                    if (mode == Mode.Ladder && !input.LadderMoving)
                        advance = false;
                }
            }
            if (mode == Mode.Ladder && !input.LadderMoving)
                advance = false;
        }
        if (mode == Mode.TopUp)
        {
            if (input.Moved)
            {
                topClimbWasMoving = true;
                advance = false;
            }
            else if (topClimbWasMoving)
            {
                topClimbWasMoving = false;
                clock.Set(105);
                advance = false;
            }
        }
        if (idleInitialization && input.After == PlayerState.STAND && shotThisUpdate)
            advance = false;
        if (input.WallJumping && input.WallJumpAge == 6)
            advance = false;
        if (advance && shooting >= 0 && --shooting < 0)
        {
            bias = 73;
            if (mode is Mode.Idle or Mode.Mount or Mode.Ladder or Mode.TopUp or Mode.TopDown or Mode.DashStop)
            {
                clock.Set((byte) (mode == Mode.DashStop ? 80 : Base(mode) + bias));
                advance = false;
            }
            else
            {
                clock.Set((byte) (Base(mode) + bias + (clock.State.Flags & 15)));
                clock.RestorePreviousCountdown();
            }
        }
        if (advance)
            clock.Advance();
        var update = graphics.Step(clock.State.FrameFlags, false, 0, 0x9609, 0, X2PlayerGraphicsData.Bank05);
        clock.ApplyGraphicsUpdate(update.FrameFlags);
        LastTransfers = update.Transfers.ToArray();
    }

    private Mode Select(X2PlayerAnimationInput input)
    {
        if (input.WallJumping)
            return Mode.WallKick;
        return input.After switch
        {
            // $08:970C requests $02/00 then idle still runs $B957. Only
            // $9753 initializes the turn script once pre-walk itself runs.
            PlayerState.PRE_WALK when input.Before == PlayerState.STAND && !input.Moved => Mode.Idle,
            PlayerState.PRE_WALK => Mode.Turn,
            PlayerState.WALK => Mode.Walk,
            PlayerState.JUMP or PlayerState.GOING_UP =>
                input.VelocityY > 0 && (input.BeforeVelocityY > 0 || input.VelocityY == FixedSingle.FromSubpixels(64)) ||
                mode == Mode.Falling && input.VelocityY >= 0 ? Mode.Falling : Mode.Rising,
            PlayerState.FALL => Mode.Falling,
            PlayerState.LAND => Mode.Landing,
            PlayerState.PRE_DASH or PlayerState.DASH => Mode.Dash,
            PlayerState.POST_DASH => Mode.DashStop,
            PlayerState.WALL_SLIDE => Mode.Wall,
            PlayerState.PRE_LADDER_CLIMB => Mode.Mount,
            PlayerState.LADDER => Mode.Ladder,
            PlayerState.TOP_LADDER_CLIMB => Mode.TopUp,
            PlayerState.TOP_LADDER_DESCEND => Mode.TopDown,
            _ => Mode.Idle
        };
    }
    private static int Base(Mode mode)
    {
        return mode switch
        {
            Mode.Idle => 0,
            Mode.Turn => 29,
            Mode.Walk => 9,
            Mode.Rising => 1,
            Mode.Falling => 4,
            Mode.Landing => 7,
            Mode.Dash => 19,
            Mode.DashStop => 23,
            Mode.Wall => 24,
            Mode.WallKick => 27,
            Mode.Mount => 31,
            Mode.Ladder => 34,
            Mode.TopUp => 32,
            Mode.TopDown => 33,
            _ => 0
        };
    }
}

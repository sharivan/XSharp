using System;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

/// <summary>Player movement parameters in pixels and frames, captured when a player spawns.</summary>
[XSharp.Serialization.Serializable]
public record PlayerPhysicsProfile
{
    /// <summary>Shared X movement defaults; game-specific profiles derive from this record.</summary>
    public static PlayerPhysicsProfile Common { get; } = new() { Name = "common" };
    public static PlayerPhysicsProfile Legacy { get; } = new();
    public static PlayerPhysicsProfile MegaManX { get; } = new MegaManXPhysicsProfile();
    public static PlayerPhysicsProfile MegaManXStrict { get; } = new StrictMegaManXPhysicsProfile();
    public static PlayerPhysicsProfile MegaManX2 { get; } = new MegaManX2PhysicsProfile();
    public static PlayerPhysicsProfile MegaManX3 { get; } = new MegaManX3PhysicsProfile();

    /// <summary>Walk to the viewport center before playing the victory cue.</summary>
    public virtual bool WalkToCenterAfterBossDefeat => false;

    /// <summary>Expose this update's resolved player/weapon motion to later actor controllers.</summary>
    public bool CompletePlayerPhysicsBeforeActors
    {
        get; init;
    }

    public string Name { get; init; } = "legacy";
    public FixedSingle Gravity { get; init; } = Consts.GRAVITY;
    public FixedSingle WaterGravity { get; init; } = Consts.UNDERWATER_GRAVITY;
    public FixedSingle MaximumFallSpeed { get; init; } = Consts.TERMINAL_DOWNWARD_SPEED;
    public FixedSingle WaterMaximumFallSpeed { get; init; } = Consts.UNDERWATER_TERMINAL_DOWNWARD_SPEED;
    public FixedSingle JumpSpeed { get; init; } = Consts.INITIAL_UPWARD_SPEED_FROM_JUMP;
    public FixedSingle SlopeJumpSpeed1 { get; init; } = Consts.INITIAL_UPWARD_SPEED_FROM_SLOPE_JUMP_1;
    public FixedSingle SlopeJumpSpeed2 { get; init; } = Consts.INITIAL_UPWARD_SPEED_FROM_SLOPE_JUMP_2;
    public FixedSingle WalkingSpeed { get; init; } = Consts.WALKING_SPEED;
    public FixedSingle PreWalkingSpeed { get; init; } = Consts.PRE_WALKING_SPEED;
    public FixedSingle SlopeWalkingSpeed1 { get; init; } = Consts.SLOPE_DOWNWARD_WALKING_SPEED_1;
    public FixedSingle SlopeWalkingSpeed2 { get; init; } = Consts.SLOPE_DOWNWARD_WALKING_SPEED_2;
    public FixedSingle DashSpeed { get; init; } = Consts.DASH_SPEED;
    public FixedSingle LadderSpeed { get; init; } = Consts.LADDER_CLIMB_SPEED;
    /// <summary>Mount controller updates before the following ladder-entry update.</summary>
    public int LadderMountDuration { get; init; } = 8;
    public FixedSingle LadderMoveOffset { get; init; } = Consts.LADDER_MOVE_OFFSET;
    /// <summary>Optional separate top-ladder descent displacement; X2 adds 24 pixels before normal ladder motion.</summary>
    public FixedSingle? TopLadderDescendOffset
    {
        get; init;
    }
    public FixedSingle WallSlideSpeed { get; init; } = Consts.WALL_SLIDE_SPEED;
    public FixedSingle WaterWallSlideSpeed { get; init; } = Consts.UNDERWATER_WALL_SLIDE_SPEED;
    public FixedSingle TeleportSpeed { get; init; } = Consts.TELEPORT_SPEED;
    public FixedSingle RecoilSpeedX { get; init; } = Consts.INITIAL_DAMAGE_RECOIL_SPEED_X;
    public FixedSingle RecoilSpeedY { get; init; } = Consts.INITIAL_DAMAGE_RECOIL_SPEED_Y;
    public FixedSingle FallAnimationMinimumSpeed { get; init; } = Consts.FALL_ANIMATION_MINIMAL_SPEED;
    public int DashDuration { get; init; } = Consts.DASH_DURATION;
    public int WallJumpDuration { get; init; } = Consts.WALL_JUMP_DURATION;
    public int WalkingSpeedPreservationFrames { get; init; } = Consts.MAX_FRAMES_TO_PRESERVE_WALKING_SPEED;
    public int MovementInputLatency { get; init; } = Consts.INPUT_MOVEMENT_LATENCY;
    /// <summary>Optional horizontal input delay while airborne, independent of ground start/turn timing.</summary>
    public int? AirMovementInputLatency
    {
        get; init;
    }
    /// <summary>Optional Up/Down input delay once attached to a ladder.</summary>
    public int? LadderMovementInputLatency
    {
        get; init;
    }
    /// <summary>Optional Down input delay before entering a ladder from its top, separate from walking/Up input.</summary>
    public int? LadderDescentInputLatency
    {
        get; init;
    }
    /// <summary>Retain fraction/speeds during the ladder mount and pause the transition when releasing it with Jump (X2).</summary>
    public bool UseOriginalLadderTiming
    {
        get; init;
    }
    /// <summary>Complete the top-exit controller's final displacement before
    /// clearing its stored velocity when its movement timer expires (X1).</summary>
    public virtual bool TopLadderClimbMovesBeforeTimer => false;
    /// <summary>Retain the dash-stop speed while motion pauses, and accept a walking transition on its input frame (X2).</summary>
    public bool UseOriginalDashStopTiming
    {
        get; init;
    }
    /// <summary>Read walking direction on the current update and retain stored speed while stopping without displacement (X2).</summary>
    public bool UseOriginalWalkingStopTiming
    {
        get; init;
    }
    /// <summary>Use the native idle resume counter, including its retained wall-kick direction value when a slide reaches the floor.</summary>
    public bool UseOriginalWalkingResumeTiming
    {
        get; init;
    }
    /// <summary>Request walking from current idle input without displacement;
    /// initialize its selected speed and animation on the following update (strict X1 and X2).</summary>
    public virtual bool UseOriginalWalkingStartTiming => false;

    /// <summary>Use the native center-foot probe and integer surface height when following world slopes.</summary>
    public virtual bool UseOriginalSlopeContact => true;

    /// <summary>Enter falling without displacement on the update after grounded walking loses support.</summary>
    public bool UseOriginalGroundSupportLossTiming
    {
        get; init;
    }

    /// <summary>Retain the incoming fall speed during landing and the idle transition without displacement; read landing direction immediately (X2).</summary>
    public bool UseOriginalLandingTiming
    {
        get; init;
    }
    /// <summary>Controller updates in the native landing phase, independent of visual animation duration.</summary>
    public int LandingDuration { get; init; } = 4;
    public bool PauseOnAirTurn { get; init; } = true;
    /// <summary>Insert an additional stationary facing turn beyond the selected input latency.</summary>
    public bool PauseOnGroundTurn { get; init; } = true;
    public bool PauseAfterWalkingAnimation { get; init; } = Consts.PAUSE_AFTER_WALKING_SPEED_ENDS;
    /// <summary>Prepare the ground-jump impulse one update before displacement; strict X1, X2 and X3 can cancel it on release.</summary>
    public bool PrepareGroundJumpImpulse
    {
        get; init;
    }
    /// <summary>Allow ground jumps at dash speed whenever Dash is held, including after an earlier dash ends. Disable for native movie comparisons.</summary>
    public bool AllowHeldDashGroundJumps { get; init; } = true;
    /// <summary>Reviewed strict X1/X2 full-walking control runs jump initialization and motion on the button update.</summary>
    public bool LaunchWalkingJumpImmediately
    {
        get; init;
    }
    /// <summary>Preserve pending wall-kick speeds, prepare on update 6, and pause on the exit substate (X2).</summary>
    public bool UseOriginalWallJumpTiming
    {
        get; init;
    }
    /// <summary>Select wall sliding from pre-motion contact, retain entry-frame motion/speeds, and hang for eight updates (X2).</summary>
    public bool UseOriginalWallSlideTiming
    {
        get; init;
    }
    /// <summary>World-floor probe extension after a wall slide clears the native airborne flag; zero disables snapping.</summary>
    public int WallSlideFloorSnapDistance
    {
        get; init;
    }
    /// <summary>Pause walking-transition displacement without clearing the stored slow-walk speed (X2).</summary>
    public bool PreserveWalkingTransitionVelocity
    {
        get; init;
    }
    /// <summary>Acquire flat world-floor contact during collision, consume it on the next player update, and preserve Y's fraction (X2).</summary>
    public bool DeferFlatFloorContact
    {
        get; init;
    }
    /// <summary>Apply the same delayed, fraction-preserving floor acquisition to ladder tops while airborne (X2).</summary>
    public bool DeferTopLadderContact
    {
        get; init;
    }
    /// <summary>Resolve world-ceiling penetration after both axes move and consume the contact on the next update (X2).</summary>
    public bool DeferWorldCeilingContact
    {
        get; init;
    }
    public Box CollisionBox { get; init; } = Consts.COLLISION_BOX;
    /// <summary>World-collision hull during grounded dash and its post-dash request.
    /// Profiles retain the ordinary hull until a distinct native hull is verified.</summary>
    public virtual Box GroundDashCollisionBox => CollisionBox;
    /// <summary>Insets for the world's horizontal contact probes, interpreted by SpriteCollider.</summary>
    public FixedSingle SideCollisionHeadHeight { get; init; } = 8;
    public FixedSingle SideCollisionLegsHeight { get; init; } = 8;
    /// <summary>Include the native rightmost integer pixel in world-floor detection without widening body/side probes.</summary>
    public bool UseInclusiveWorldFloorProbes
    {
        get; init;
    }

    public static PlayerPhysicsProfile FromName(string name)
    {
        return name?.Trim().ToLowerInvariant() switch
        {
            null or "" or "legacy" => Legacy,
            "common" => Common,
            "x1" => MegaManX,
            "x1-strict" => MegaManXStrict,
            "x2" => MegaManX2,
            "x3" => MegaManX3,
            _ => throw new ArgumentException($"Unknown physics profile '{name}'. Expected common, legacy, x1, x1-strict, x2 or x3.", nameof(name))
        };
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new ArgumentException("The physics profile requires a name.");
        foreach (var value in new[]
        {
            Gravity, WaterGravity, MaximumFallSpeed, WaterMaximumFallSpeed, JumpSpeed,
            SlopeJumpSpeed1, SlopeJumpSpeed2, WalkingSpeed, PreWalkingSpeed, SlopeWalkingSpeed1,
            SlopeWalkingSpeed2, DashSpeed, LadderSpeed, LadderMoveOffset, WallSlideSpeed,
            WaterWallSlideSpeed, TeleportSpeed, FallAnimationMinimumSpeed, TopLadderDescendOffset ?? LadderMoveOffset
        })
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(PlayerPhysicsProfile), "Movement speeds and gravity must be positive.");
        if (DashDuration < 1 || WallJumpDuration < 7 || WalkingSpeedPreservationFrames < 0 || LadderMountDuration < 1 || LandingDuration < 1)
            throw new ArgumentOutOfRangeException(nameof(PlayerPhysicsProfile), "Invalid movement duration.");
        if (WallSlideFloorSnapDistance is < 0 or >= Consts.MAP_SIZE)
            throw new ArgumentOutOfRangeException(nameof(WallSlideFloorSnapDistance));
        if (MovementInputLatency < 0 || MovementInputLatency >= Consts.KEY_BUFFER_COUNT - 1)
            throw new ArgumentOutOfRangeException(nameof(MovementInputLatency));
        if (AirMovementInputLatency is < 0 or >= Consts.KEY_BUFFER_COUNT - 1)
            throw new ArgumentOutOfRangeException(nameof(AirMovementInputLatency));
        if (LadderMovementInputLatency is < 0 or >= Consts.KEY_BUFFER_COUNT - 1)
            throw new ArgumentOutOfRangeException(nameof(LadderMovementInputLatency));
        if (LadderDescentInputLatency is < 0 or >= Consts.KEY_BUFFER_COUNT - 1)
            throw new ArgumentOutOfRangeException(nameof(LadderDescentInputLatency));
        if (CollisionBox.Width <= 0 || CollisionBox.Height <= 0)
            throw new ArgumentException("The player collision box must have positive dimensions.");
        if (SideCollisionHeadHeight < 0 || SideCollisionLegsHeight < 0 ||
            SideCollisionHeadHeight + SideCollisionLegsHeight >= CollisionBox.Height)
            throw new ArgumentOutOfRangeException(nameof(SideCollisionHeadHeight));
    }
}

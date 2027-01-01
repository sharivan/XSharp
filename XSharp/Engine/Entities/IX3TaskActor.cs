namespace XSharp.Engine.Entities;

/// <summary>Pool dispatch information supplied by the active X3 enemy
/// assembly. The scheduler reads it before the next actor sweep.</summary>
public interface IX3TaskActor
{
    X3TaskActor Visit { get; }
}

public readonly record struct X3TaskActor(byte Family, byte Phase = 0, int Volley = 0,
    ushort Parent = 0, byte Stage = 0)
{
    // $07:9B5E can retire a live body without the breakup dispatch.
    public bool CommanderReleasing { get; init; }
    public X3CommanderFlight Flight { get; init; }
    public byte? ArcSegment { get; init; }
    // A late allocation already has its launch side before OnSpawn.
    public bool ArcMirrored { get; init; }
    // A rotating arc can outlive the commander's slot by one pass.
    public (short Vx, short Vy)? ReleasedArcVelocity { get; init; }
    // +$37 counts down separately from the volley after the shell breaks.
    public byte? DischargeTicks { get; init; }
    // Crablaster patrol. Zero denotes a stride, 1..9 the
    // stationary countdown and null a different dispatch.
    public byte? PatrolPause { get; init; }
    public byte PatrolSteps { get; init; }
    // +$35 prevents a second displacement in the same patrol cell.
    public bool PatrolShifted { get; init; }
}

/// <summary>Controller fields needed before the Earth Commander flies.
/// Coordinates and velocities come from the ordinary actor snapshot.</summary>
public readonly record struct X3CommanderFlight(ushort Home, byte Side, byte Angle, byte TurnDelay, byte Wait);

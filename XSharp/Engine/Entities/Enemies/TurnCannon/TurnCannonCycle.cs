using System;

namespace XSharp.Engine.Entities.Enemies.TurnCannon;

/// <summary>Observable X1 USA cannon cycle, indexed from the first initialized object update.</summary>
public static class TurnCannonCycle
{
    public const int TurningToDiagonalFrames = 49;
    public const int ShootingFrames = 69;
    public const int TurningToHorizontalFrames = 40;
    public const int ShotDelay = 32;
    public const int Period = TurningToDiagonalFrames + ShootingFrames * 2 + TurningToHorizontalFrames;

    /// <summary>No independent timer is needed: entity age is already serialized and advances only on simulation ticks.</summary>
    public static TurnCannonCycleFrame Sample(long age)
    {
        if (age < 0)
            throw new ArgumentOutOfRangeException(nameof(age));
        int tick = (int)(age % Period);
        if (tick < TurningToDiagonalFrames)
            return new(TurnCannonState.TURNING_TO_SHOT_DIAGONALLY, tick, (2 + tick / 8) % 4, false, false, false);
        tick -= TurningToDiagonalFrames;
        if (tick < ShootingFrames)
            // The first update sets the animation and returns before writing the parent's pause flag.
            return new(TurnCannonState.SHOOTING_DIAGONALLY, tick, tick is >= 32 and < 37 ? 4 : 0, tick > 0, tick == ShotDelay, false);
        tick -= ShootingFrames;
        if (tick < TurningToHorizontalFrames)
            return new(TurnCannonState.TURNING_TO_SHOT_HORIZONTALLY, tick, (1 + tick / 8) % 4, false, false, false);
        tick -= TurningToHorizontalFrames;
        return new(TurnCannonState.SHOOTING_HORIZONTALLY, tick, tick is >= 32 and < 37 ? 5 : 2, true, false, tick == ShotDelay);
    }
}

/// <summary>Image is the logical normal-orientation frame ID 0..5, before upside-down rendering.</summary>
public readonly record struct TurnCannonCycleFrame(TurnCannonState State, int PhaseFrame, int Image,
    bool PauseBase, bool ShootDiagonal, bool ShootHorizontal);

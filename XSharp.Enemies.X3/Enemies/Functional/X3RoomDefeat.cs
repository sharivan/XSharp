using XSharp.Engine.Entities.Enemies.Bosses;

namespace XSharp.Enemies.X3;

// $3F:E1C9 with the normal palette task at $00:96F6. The visible
// destruction ends before the actor releases its room and slot.
internal static class X3RoomDefeat
{
    internal static readonly X3DefeatSchedule Schedule = new(1 + 30 + 1);
    internal enum Step { Active, Hide, Done }

    internal static Step Advance(ref int defeatTick, ref int nextBurst, out int radius)
    {
        int visit = defeatTick++;
        // Phases three and four share a row at $06:B799.
        radius = Schedule.NextBurst(visit, ref nextBurst) is byte phase
            ? 8 * (1 + System.Math.Min(3, (int)phase)) : 0;
        if (visit == Schedule.HideVisit) return Step.Hide;
        if (visit < Schedule.DoneVisit) return Step.Active;
        defeatTick = -1;
        return Step.Done;
    }
}

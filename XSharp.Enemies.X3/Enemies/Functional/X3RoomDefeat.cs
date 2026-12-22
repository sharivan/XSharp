namespace XSharp.Enemies.X3;

// $3F:E1C9 with the normal palette task at $00:96F6. The visible
// destruction ends before the actor releases its room and slot.
internal static class X3RoomDefeat
{
    internal enum Step { Active, Hide, Done }

    internal static Step Advance(ref int defeatTick, ref int nextBurst, out int radius)
    {
        radius = 0;
        const int startTask = 1 + 30 + 1 + 60 + 1;
        const int ramp = 31 * 2;
        const int flash = 3 * (8 + 2); // $00:9948
        const int band = ramp + flash;
        const int burstDuration = 2 * band + ramp + 60 + ramp + 120;
        int tick = defeatTick++ - startTask;
        if (tick <= 0) return Step.Active;
        if (tick <= burstDuration)
        {
            if (--nextBurst != 0) return Step.Active;
            int stage = tick <= band ? 0 : tick <= 2 * band ? 1 :
                tick <= 2 * band + ramp ? 2 : tick <= burstDuration - 120 ? 3 : 4;
            // $06:B799 and $06:B7C1, indexed by the task's phase.
            radius = 8 * (1 + System.Math.Min(stage, 3));
            nextBurst = 16 - 2 * System.Math.Min(stage, 3);
            return Step.Active;
        }
        if (tick == burstDuration + 1) return Step.Hide;
        if (tick <= burstDuration + 32 + 60) return Step.Active;
        defeatTick = -1;
        return Step.Done;
    }
}

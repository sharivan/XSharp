namespace XSharp.Bosses.X1;

internal static class X1BossCombat
{
    // $86:F031 shared by Storm Eagle and the three Rangda receivers.
    internal static ReadOnlySpan<byte> Row7 =>
        [1, 1, 2, 2, 32, 2, 2, 1, 3, 1, 1, 1, 1, 1, 1, 1, 2, 0, 2, 2, 2, 2, 2, 2, 1, 1, 1, 127, 1, 1];

    internal static int Distance(int dx, int dy) => Engine.Entities.Enemies.X1Targeting.Distance(dx, dy);
}

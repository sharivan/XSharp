using XSharp.Engine.Entities.Enemies.Bosses;

internal static class X3BossFlashCheck
{
    // $02:DF64 clears the bank on impact, then tests $09CC bit 1 until
    // the controller releases its recovery timer. The ordinary palette
    // may change during that window (for instance, while Tiger charges).
    internal static void Verify(Boss boss, int previous, int remaining, int clock)
    {
        if (boss.Health <= 0 || previous == 0 && remaining == 0) return;
        // Hornet's Gravity Well pulse ($39:9BE3) and release ($39:9C42)
        // load 120 then call $02:DF64 immediately. Only its ordinary hit
        // ($39:9E3F) starts with an unconditional flash at 60.
        bool immediate = remaining > previous && (boss is not XSharp.Bosses.X3.BlastHornet || remaining == 60);
        bool flash = immediate || remaining > 0 && clock % 4 < 2;
        string expected = flash ? boss switch
        {
            XSharp.Bosses.X3.BlastHornet => "X3.BlastHornet.Hit",
            XSharp.Bosses.X3.BlizzardBuffalo => "X3.BlizzardBuffalo.Hit",
            _ => "flashingPalette"
        } : boss.PaletteName;
        if (boss.Palette?.Name != expected)
            throw new InvalidOperationException(
                $"{boss.GetType().Name} at clock {clock}, recovery {previous}->{remaining}: expected {expected}, got {boss.Palette?.Name}.");
    }
}

namespace XSharp.Enemies.X1;

internal sealed partial class FortressAmbushControl
{
    internal readonly record struct BurstRequest(bool Shake = false, bool Scatter = false,
        bool Impact = false, bool Load = false, bool Release = false);

    public byte Brightness { get; private set; }
    public byte Fade { get; private set; }

    public byte Contact { get; private set; }
    private byte airborne;

    internal BurstRequest BreakFree(int clock, bool loading, Func<X1TerrainSample, byte> read)
    {
        if (Phase != 2 || Action != 12) return default;
        var previous = Origin;
        var request = Burst(clock, loading);
        Terrain(previous, false, read);
        return request;
    }

    // $88:D533..D671. The effect attempt also happens on the dispatch
    // that ends the first wait. The second wait moves on ticks 175..1.
    private BurstRequest Burst(int clock, bool loading)
    {
        switch (Step)
        {
            case 0:
                Step = 2;
                Delay = 255;
                break;
            case 2:
                if (--Delay == 0) Step = 4;
                Tick();
                return new(Shake: (clock & 31) == 0, Scatter: true);
            case 4:
                Step = 6;
                Brightness = 1;
                Delay = 192;
                break;
            case 6:
                if ((clock & 1) == 0 && Brightness < 31) Brightness++;
                if (--Delay == 0)
                {
                    Step = 12;
                    Fade = 31;
                    return new(Load: true);
                }
                if (Delay >= 176) break;
                if (Delay == 175)
                {
                    Select(11);
                    Horizontal = Upward = 512;
                }
                Move(16);
                return new(Impact: Delay == 175);
            case 12:
                if (loading) break;
                Step = 8;
                return new(Release: true);
            case 8:
                if ((clock & 1) == 0 && --Fade == 0) Step = 10;
                break;
            case 10:
                Action = 14;
                Step = 0;
                break;
        }
        return default;
    }
}

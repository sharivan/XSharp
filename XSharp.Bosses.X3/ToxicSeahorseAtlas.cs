using XSharp.Engine;

namespace XSharp.Bosses.X3;

/// <summary>Load the authored pose origins and indexed colors during level precache only.</summary>
internal static class ToxicSeahorseAtlas
{
    internal const string Sheet = "X3.ToxicSeahorse";
    internal const string ShotPalette = Sheet + ".Liquid";

    internal static void Precache(BaseEngine engine)
    {
        X3DynamicBossAtlas.Precache(engine, Sheet, "ToxicSeahorse", ToxicSeahorseControl.EventId,
            0x99, ToxicSeahorsePalette.Resource, 0x92, 42, 10);
        engine.PrecachePalette(ShotPalette, ToxicSeahorsePalette.LiquidColors());
    }
}

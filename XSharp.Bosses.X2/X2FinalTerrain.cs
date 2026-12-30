using XSharp.Engine;
using XSharp.Engine.Games;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>$2A:A800 uses absolute strips. $2A:A811 also takes displacement words.</summary>
internal static class X2FinalTerrain
{
    public static void Apply(int command, Vector origin = default) =>
        X2HunterScene.Apply(BaseEngine.Engine, X2HunterScene.FinalStage(command), origin);
}

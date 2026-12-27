namespace XSharp.Engine.Entities.Effects;

/// <summary>The shared group $1A, selector three starts directly on the four repeating poses.</summary>
public static class WaterBubbleArt
{
    public static string Sheet => X3WaterSplash.Sheet;
    public static void Precache(BaseEngine engine) => engine.PrecacheEntityAssets<X3WaterSplash>();
    public static int FrameAt(int elapsed) => CurrentParticle.Image(20 + elapsed) - 7;
}

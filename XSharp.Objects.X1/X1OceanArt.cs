using XSharp.Engine;

namespace XSharp.Objects.X1;

internal static class X1OceanArt
{
    internal static void PrepareNative(BaseEngine engine, string key, int group) =>
        engine.PrecacheX1OceanGroup(typeof(X1OceanArt).Assembly, key, group);
}

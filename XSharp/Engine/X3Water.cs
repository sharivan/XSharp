namespace XSharp.Engine;

internal static class X3Water
{
    // $02:DF16 uses the scroll position, not the actor's X.
    internal static int? Surface(int stage, int cameraX, bool enabled) => !enabled ? null : stage switch
    {
        4 => 0x3C0,
        11 => cameraX < 0x1000 ? 0x830 : 0x200,
        _ => null
    };
}

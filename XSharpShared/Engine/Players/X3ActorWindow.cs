namespace XSharp.Gameplay;

/// <summary>One axis of the X3 actor windows. The subtraction and margin
/// addition wrap to a word before the unsigned upper-bound comparison.</summary>
internal static class X3ActorWindow
{
    internal static bool Contains(int origin, int camera, int extent, int margin) =>
        unchecked((ushort)(origin - camera + margin)) < extent + 2 * margin;
}

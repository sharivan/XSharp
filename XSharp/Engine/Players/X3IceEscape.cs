namespace XSharp.Engine.Players;

/// <summary>X3 $08:BE57 and $01:D114. Call once per held update after the
/// effect-specific startup. A zero remainder signals release.</summary>
public static class X3IceEscape
{
    public const int Window = 30;

    public static (int Remaining, int Presses) Advance(int remaining, int presses, bool pressed)
    {
        if (pressed) presses++;
        if (--remaining == 0 && presses < 8)
            return (Window, 0);
        return (remaining, presses);
    }
}

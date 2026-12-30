namespace XSharp.Gameplay;

/// <summary>Native X3 16.8 positions and signed 8.8 velocities. Positive vertical
/// speed points up. The acceleration is applied before integrating each axis.</summary>
internal readonly record struct X3ActorMotion(int X, int Y, short Vx, short Vy)
{
    public X3ActorMotion Advance(int addX = 0, int addY = 0, bool horizontal = true, bool vertical = true)
    {
        short vx = unchecked((short)(Vx + addX));
        short vy = unchecked((short)(Vy + addY));
        return new(horizontal ? (X + vx) & 0xFFFFFF : X, vertical ? (Y - vy) & 0xFFFFFF : Y, vx, vy);
    }
}

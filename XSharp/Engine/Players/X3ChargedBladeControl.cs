using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

// X3 USA $01:B423, weapon $13. A missing socket releases the blade.
[Serializable]
internal sealed class X3ChargedBladeControl
{
    internal enum Phase { Extend, Wait, Rotate, Retract, Free, Done }

    // $06:BA86 and $06:E18E use different radii and rounding.
    internal static System.ReadOnlySpan<sbyte> Orbit =>
    [
        0,-80, 15,-78, 29,-74, 44,-66, 56,-56, 65,-43, 71,-28, 75,-15,
        77,0, 75,15, 71,28, 65,43, 56,56, 44,66, 29,74, 15,78,
        0,80, -15,78, -29,74, -44,66, -56,56, -65,43, -71,28, -75,15,
        -77,0, -75,-15, -71,-28, -65,-43, -56,-56, -44,-66, -29,-74, -15,-78
    ];
    internal static System.ReadOnlySpan<short> Launch =>
    [
        0,512, 124,496, 228,457, 307,409, 361,361, 409,307, 457,228, 496,124,
        512,0, 496,-124, 457,-228, 409,-307, 361,-361, 307,-409, 228,-457, 124,-496,
        0,-512, -124,-496, -228,-457, -307,-409, -361,-361, -409,-307, -457,-228, -496,-124,
        -512,0, -496,124, -457,228, -409,307, -361,361, -307,409, -228,457, -124,496
    ];

    public Phase State { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public int Angle { get; private set; }
    public int Count { get; private set; }
    public bool Right { get; private set; }
    public bool Attached => State < Phase.Free;
    private int time, animation, turn, timeout;

    // Selector 4 alternates a two-update blade and a one-update flash.
    public int Image => animation % 3 == 2 ? 26 + animation / 3 % 4 : 18 + animation / 3;
    public int HubImage => 39 + ((time / 2 % 4) switch { 3 => 1, var v => v });
    public int CableImage => State == Phase.Rotate ? 42 + Angle / 2 :
        State == Phase.Wait ? 38 : Count < 2 || !Attached ? -1 : 28 + Count;

    public void Begin(Vector socket, bool right)
    {
        State = Phase.Extend;
        Count = time = animation = turn = timeout = 0;
        Right = right;
        Angle = right ? 16 : 48;
        Origin = socket;
        Velocity = (right ? 8 : -8, 0);
    }

    public void Reflect()
    {
        State = Phase.Free;
        Velocity = (Right ? -8 : 8, -8);
    }

    public void Step(Vector? socket, bool up, bool down)
    {
        if (State == Phase.Done) return;
        bool odd = (++time & 1) != 0;
        if (State == Phase.Free)
        {
            Origin += Velocity;
            Advance();
            return;
        }

        switch (State)
        {
            case Phase.Extend:
                if (odd)
                {
                    if (Count == 10) { State = Phase.Wait; timeout = 120; }
                    else Count++;
                }
                break;
            case Phase.Wait:
                if (--timeout == 0) { State = Phase.Retract; return; }
                if (up || down)
                {
                    State = Phase.Rotate;
                    Count = 32;
                    turn = up == Right ? -2 : 2;
                    return;
                }
                break;
            case Phase.Rotate:
                if (odd)
                {
                    if (--Count == 0) { State = Phase.Retract; Count = 10; }
                    Angle = (Angle + turn) & 63;
                }
                if (!socket.HasValue)
                {
                    State = Phase.Free;
                    Velocity = new(FixedSingle.FromSubpixels(2 * Launch[Angle]),
                        FixedSingle.FromSubpixels(-2 * Launch[Angle + 1]));
                }
                else Origin = socket.Value + (Orbit[Angle], Orbit[Angle + 1]);
                Advance();
                return;
            case Phase.Retract:
                if (odd && Count == 0) { State = Phase.Done; return; }
                if (odd) Count--;
                break;
        }
        if (!socket.HasValue) { State = Phase.Free; return; }
        Origin = socket.Value + (Right ? 8 * Count : -8 * Count, 0);
        Advance();
    }

    private void Advance() => animation = (animation + 1) % 24;
}

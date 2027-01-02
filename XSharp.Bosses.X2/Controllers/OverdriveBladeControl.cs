using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Boss = XSharp.Bosses.X2.OverdriveOstrichControl;

namespace XSharp.Bosses.X2;

/// <summary>One X2 USA projectile $17 slot ($08:FB06). Speed components use 1/256 of a pixel.</summary>
[XSharp.Serialization.Serializable]
public sealed class OverdriveBladeControl
{
    public const int Group = 0x4B;
    public readonly record struct Contact(Vector Origin, int HalfWidth, int HalfHeight, int Damage);
    public enum State { Inactive, Starting, SpinUp, Flight, Rising, Falling, Impact }
    public enum Steering { SeekHeight, Level, SeekColumn, Climb, Hold }

    public State Mode { get; private set; }
    public Steering Turn { get; private set; }
    public bool Active => Mode != State.Inactive;
    public bool Right { get; private set; }
    public bool FlipY { get; private set; }
    public bool Visible { get; private set; }
    public int Damage => 2;
    public int Subtype { get; private set; }
    public int Script { get; private set; }
    public int Frame { get; private set; }
    public int Remaining { get; private set; }
    public int Angle { get; private set; }
    public int Magnitude { get; private set; }
    public Vector Origin => new(FixedSingle.FromRawValue(x << 8), FixedSingle.FromRawValue(y << 8));
    public Vector Velocity => new(FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(downward));

    private int x, y, horizontal, downward;
    private int X => unchecked((short)(x >> 8));
    private int Y => unchecked((short)(y >> 8));
    private static readonly int[] Columns = [-112, -60, -8, 44, 96];

    // $2F:CE1E. Each of these four programs has constant durations and contiguous image IDs.
    private static readonly (int First, int Last, int Duration)[] Scripts =
        [(0, 5, 2), (6, 8, 3), (9, 14, 4), (15, 20, 2)];

    /// <summary>Use the body's unmodified emission. For FiveBlades pass attempt 0..4 even when slots were skipped.</summary>
    public void Initialize(Boss.Output shot, int index = 0)
    {
        bool single = shot.Spawn == Boss.Emission.SingleBlade;
        if (!single && shot.Spawn != Boss.Emission.FiveBlades)
            throw new ArgumentException("Expected a single blade or a five-blade volley.", nameof(shot));
        if ((uint)index >= (single ? 1u : 5u))
            throw new ArgumentOutOfRangeException(nameof(index));

        x = shot.SpawnOrigin.X.RawValue >> 8;
        y = shot.SpawnOrigin.Y.RawValue >> 8;
        Right = shot.SpawnRight;
        Subtype = single ? 0 : (index << 4) | 2;
        horizontal = downward = Angle = Magnitude = 0;
        Turn = Steering.SeekHeight;
        Visible = FlipY = false;
        Mode = State.Starting;
        Select(single ? 1 : 2);
    }

    /// <summary>
    /// Advance one admitted shot update. The host tests the supplied integer box against the
    /// eligible player or vehicle and returns true on a positive contact result ($08:D752).
    /// Base damage is supplied before armor adjustment. There is no terrain probe.
    /// </summary>
    public void Advance(int playerX, int playerY, int cameraLeft, int cameraTop,
        Func<Contact, bool>? touch = null)
    {
        switch (Mode)
        {
            case State.Inactive:
                return;
            case State.Starting:
                if (Subtype == 0)
                {
                    Angle = Right ? 0x0030 : 0x00D0;
                    Magnitude = 0x0280;
                    Mode = State.SpinUp;
                    Animate(); // $08:FB82 falls through on admission. $08:FC93 returns instead.
                }
                else
                {
                    downward = -0x0680;
                    Mode = State.Rising;
                }
                break;
            case State.SpinUp:
                if (AtLastFrame)
                {
                    Select(0);
                    Mode = State.Flight;
                }
                Animate();
                break;
            case State.Flight:
                Steer(playerX, playerY);
                Project();
                x = unchecked(x + horizontal);
                y = unchecked(y + downward);
                TryContact(touch); // The horizontal blade ignores the return code.
                if (Outside(X, cameraLeft, 64, 384) || Outside(Y, cameraTop, 64, 352))
                    Retire();
                else
                    Animate();
                break;
            case State.Rising:
            case State.Falling:
                y = unchecked(y + downward);
                if (TryContact(touch))
                {
                    Mode = State.Impact;
                    Select(3);
                    Animate();
                    break;
                }

                if (Mode == State.Rising)
                {
                    if (unchecked((short)(cameraTop - 64 - Y)) >= 0)
                    {
                        // Store just the integer X word. The slot fraction survives the relocation.
                        x = ((playerX + Columns[Subtype >> 4]) << 8) | (x & 255);
                        downward = 0x0680;
                        FlipY = true;
                        Mode = State.Falling;
                    }
                }
                else if (unchecked((short)(Y - 240 - cameraTop)) >= 0)
                {
                    Retire();
                    return;
                }
                Animate();
                break;
            case State.Impact:
                if (AtLastFrame) Retire();
                else Animate();
                break;
        }

        // $00:D859 sets the visibility latch after motion. $08:D752 reads its previous value.
        Visible = Active && !Outside(X, cameraLeft, 32, 320) && !Outside(Y, cameraTop, 16, 256);
    }

    private static bool Outside(int position, int camera, int bias, int width) =>
        unchecked((ushort)(position - camera + bias)) >= width;

    private bool TryContact(Func<Contact, bool>? touch)
    {
        if (!Visible || touch is null)
            return false;
        bool single = Subtype == 0;
        return touch(new Contact(new Vector(X, single ? Y + 1 : Y), single ? 14 : 6, 6, Damage));
    }

    // $08:FBBF..FC2E. Compare the complete word on the last turn, even though the
    // Cx4 projection uses nine bits. For example $FFE0 differs from the target $01E0.
    private void Steer(int playerX, int playerY)
    {
        switch (Turn)
        {
            case Steering.SeekHeight:
                if (unchecked((short)(Y - playerY)) >= 0)
                    Turn = Steering.Level;
                break;
            case Steering.Level:
                Angle = (Angle + (Right ? -2 : 2)) & 0xFFFF;
                if ((Angle & 255) == 0)
                    Turn = Steering.SeekColumn;
                break;
            case Steering.SeekColumn:
                int delta = unchecked((short)(X - playerX));
                if (System.Math.Abs(delta) < 32)
                    Turn = Steering.Climb;
                break;
            case Steering.Climb:
                Angle = (Angle + (Right ? -2 : 2)) & 0xFFFF;
                if (Angle == (Right ? 0x01E0 : 0x0120))
                    Turn = Steering.Hold;
                break;
        }
    }

    // Cx4 command $10. Match the folded quadrant and signed shifts of X2Cx4Geometry
    // without a reference from the boss module to the optional enemy assembly.
    private static readonly int[] Sine = Enumerable.Range(0, 128)
        .Select(i => (int)(System.Math.Sin(i * System.Math.PI / 256) * (1 << 24))).ToArray();

    private static int Component(int angle)
    {
        int index = angle & 127;
        int value = Sine[(angle & 128) == 0 ? index : 127 - index];
        return ((angle & 256) == 0 ? value : -value) >> 8;
    }

    private void Project()
    {
        horizontal = (Magnitude * Component(Angle + 128)) >> 16;
        // $08:FD30 negates the Cx4 result before the native subtract-upward integrator.
        downward = (Magnitude * Component(Angle)) >> 16;
        // $08:FD3F branches on the sign of the 16-bit difference after INC.
        // The first projection uses $0280, the next uses $0500, then $0501.
        int next = unchecked((ushort)(Magnitude + 1));
        Magnitude = unchecked((short)(next - 0x0300)) < 0 ? 0x0500 : next;
    }

    private void Select(int script)
    {
        Script = script;
        Frame = Scripts[script].First;
        Remaining = Scripts[script].Duration;
    }

    private bool AtLastFrame => Frame == Scripts[Script].Last;

    private void Animate()
    {
        if (--Remaining != 0)
            return;
        Frame = AtLastFrame ? Scripts[Script].First : Frame + 1;
        Remaining = Scripts[Script].Duration;
    }

    private void Retire()
    {
        Mode = State.Inactive;
        Visible = false;
    }
}

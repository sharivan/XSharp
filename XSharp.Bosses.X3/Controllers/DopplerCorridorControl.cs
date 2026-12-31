using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Bosses.X3;

/// <summary>X3 $03:C142 / $3F:ECA2. Runs after the player. The dedicated
/// $0CC8 record runs before the player and can change both shared signals.</summary>
[Serializable]
public sealed class DopplerCorridorControl
{
    public const int Trigger = 0x07F0;
    public const int Destination = 0x0ADB;
    public const int ReturnTo = 0x0A70;
    internal const int SigmaProgram = 0x3FE10C;
    internal const int DopplerProgram = 0x3FE17A;
    internal const int ZeroProgram = 0x3FCC74;
    internal const int SlashProgram = 0x3FD0E8;
    internal const int Offsets = 0x06CF11;
    private NativeSpriteAnimation body = new();
    private NativeSpriteAnimation partner = new();
    private int timer, sample, shift = 1;
    private int wait, x, y, vx, vy;
    private int signals;
    public int Action { get; private set; }
    public int PartnerAction { get; private set; }
    public bool Paired { get; private set; }
    public bool Doppler { get; private set; }
    public bool Ready { get; private set; }
    public Vector Origin { get; private set; } = new(0x07B0, 0x0640);
    public Vector Partner => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    public Vector Reflection { get; private set; }
    public bool BodyVisible { get; private set; }
    public bool ReflectionVisible { get; private set; }
    public bool PartnerVisible => PartnerAction is >= 6 and < 24 or >= 26;
    public int Image => body.Frame;
    public int PartnerImage => partner.Frame + (PartnerAction == 8 ? 112 : 0);
    public bool RequestsBlade => PartnerAction == 8 && (partner.Flags & 0x40) != 0;
    public bool FaceLeft => Action >= 10;
    public DopplerCorridorWindow Window { get; private set; } = new();
    public byte? Message { get; private set; }
    public bool ShowPartnerText => PartnerAction is 12 or 38;

    public static bool AtTrigger(int x) => unchecked((short)(x - Trigger)) >= 0;

    public void AdvanceBody(bool stationary, bool printing, bool zeroUnavailable, byte clock,
        Func<int, bool, int> read)
    {
        Message = null;
        if (!Ready)
        {
            Ready = true;
            signals = 3;
            body.Set(SigmaProgram, 2, read);
            return;
        }
        BodyVisible = true;
        ReflectionVisible = false;
        switch (Action)
        {
            case 0:
                BodyVisible = false;
                if (stationary)
                {
                    Action = 2;
                    Message = 0x50;
                }
                return;
            case 2:
                BodyVisible = false;
                if (!printing) { timer = 90; Action = 4; }
                return;
            case 4:
                if (--timer != 0) { BodyVisible = false; return; }
                Action = 6;
                break;
            case 6:
                sample = (sample + 1) & 31;
                if (sample == 0 && ++shift == 5)
                {
                    Action = 8;
                    Origin = (2702, 1651);
                    timer = 60;
                    return;
                }
                break;
            case 8:
                if (--timer == 0)
                {
                    Action = 10;
                    Message = 0x18;
                }
                return;
            case 10:
                if (!printing) { timer = 90; Action = 12; }
                return;
            case 12:
                if (--timer != 0) return;
                Paired = true;
                Doppler = zeroUnavailable;
                Action = Doppler ? 18 : 14;
                return;
            case 14:
            case 18:
                if ((signals & 2) != 0) return;
                Action += 2;
                body.Set(SigmaProgram, 1, read);
                return;
            case 16:
            case 20:
                if (Action == 20) Origin = ((x >> 8), (y >> 8) - 8);
                if ((signals & 1) == 0 && !printing)
                {
                    timer = 180;
                    Action = 22;
                    body.Set(SigmaProgram, 0, read);
                }
                break;
            case 22:
                if (--timer == 0) { timer = 240; Action = 24; }
                break;
            case 24:
                if (timer != 0) timer--;
                else signals |= 1;
                break;
        }
        if (Action == 6)
        {
            // $3F:EF70. Both signed offsets use the same arithmetic shift.
            Vector Point(int index)
            {
                int at = Offsets + index * 4;
                return new(2702 + ((short)read(at, false) >> shift),
                    1651 + ((short)read(at + 2, false) >> shift));
            }
            Origin = Point(sample);
            Reflection = Point(sample ^ 16);
            BodyVisible = (clock & 1) == 0;
            ReflectionVisible = !BodyVisible;
        }
        else body.Advance(0x3F0000, read);
    }

    public enum Request { None, Command, Burst, Dialogue, WalkBack, Jump, Beam, Launch, Finish }

    // $03:B570. The two gravity clamps straddle $02:D6F8 on different
    // visits. Retain the fractional component when the floor snaps.
    private bool Move(int floorY, bool clampAfter = false)
    {
        if (!clampAfter) vy = System.Math.Max(-0x580, vy);
        vy -= 0x40;
        x += vx;
        y -= vy;
        if (clampAfter) vy = System.Math.Max(-0x580, vy);
        if (vy >= 0 || (y >> 8) < floorY - 3) return false;
        y = (floorY << 8) | (y & 255);
        return true;
    }

    // $04:CC5C treats touching rectangle edges as a hit.
    public static bool Intersects(int x, int y, int bodyX, int bodyY) =>
        System.Math.Abs(x - bodyX) <= 8 + 11 && System.Math.Abs(y - 6 - bodyY) <= 30 + 12;

    public Request AdvancePartner(int cameraTop, int floorY, bool stationary, bool printing,
        bool speaking, byte visible, Func<int, bool, int> read)
    {
        if (!Paired) return Request.None;
        void Set(int action, int selector)
        {
            PartnerAction = action;
            partner.Set(action == 8 ? SlashProgram : Doppler ? DopplerProgram : ZeroProgram, selector, read);
        }
        void Animate() => partner.Advance(0x3F0000, read);
        switch (PartnerAction)
        {
            case 0:
                PartnerAction = 2;
                wait = 60;
                return Request.Command;
            case 2:
                if (--wait != 0) break;
                PartnerAction = 4;
                x = ReturnTo << 8;
                y = cameraTop << 8;
                return Request.Burst;
            case 4:
                Set(Doppler ? 26 : 6, Doppler ? 0 : 0x57);
                return Request.Burst;
            case 6:
                if (Move(floorY)) Set(8, 0);
                else Animate();
                break;
            case 8:
                if (partner.Flags == 6) signals &= ~2;
                if (partner.Flags >= 128)
                {
                    vx = -0x178;
                    vy = 0x553;
                    Set(10, 0x51);
                }
                else Animate();
                break;
            case 10:
                if (Move(floorY, true))
                {
                    signals &= ~1;
                    Set(12, 0x87);
                    return Request.Dialogue;
                }
                Animate();
                break;
            case 12:
            case 38:
                if (printing)
                {
                    if (partner.Flags != 0 || !speaking && visible == (Doppler ? 3 : 1)) Animate();
                }
                else if (Doppler) PartnerAction = 40;
                else Set(14, 0x50);
                break;
            case 14:
                if ((signals & 1) != 0)
                {
                    PartnerAction = 16;
                    wait = 30;
                    vx = 0x178;
                }
                Animate();
                break;
            case 16:
                if (--wait != 0) Animate();
                else
                {
                    wait = 30;
                    Set(18, 0x5C);
                }
                break;
            case 18:
                bool walk = wait != 0 && --wait == 0;
                x += vx;
                if ((x >> 8) > ReturnTo)
                {
                    x = (ReturnTo << 8) | (x & 255);
                    vy = 0xAA6;
                    Set(20, 0x7F);
                    return Request.Jump;
                }
                Animate();
                if (walk) return Request.WalkBack;
                break;
            case 20:
                if (partner.Flags < 128) Animate();
                else
                {
                    Set(22, 0x7D);
                    return Request.Beam;
                }
                break;
            case 22:
                y -= vy;
                if ((y >> 8) < cameraTop - 48) PartnerAction = 24;
                if (stationary) return Request.Launch;
                break;
            case 26:
                if (Move(floorY)) PartnerAction = 28;
                break;
            case 28:
                if (partner.Flags >= 128)
                {
                    Set(30, 1);
                    vx = 0x178;
                    vy = 0x553;
                }
                Animate();
                break;
            case 30:
                if (partner.Flags >= 128) PartnerAction = 32;
                Animate();
                break;
            case 32:
                x += vx;
                vy -= 0x40;
                y -= vy;
                if (Intersects(x >> 8, y >> 8, Origin.X.Floor(), Origin.Y.Floor()))
                {
                    signals &= ~2;
                    vx = vy = 0;
                    Set(34, 3);
                }
                break;
            case 34:
                if (Move(floorY)) PartnerAction = 36;
                break;
            case 36:
                bool post = partner.Flags >= 128;
                if (post)
                {
                    PartnerAction = 38;
                    signals &= ~1;
                }
                Animate();
                if (post) return Request.Dialogue;
                break;
            case 40:
                if ((signals & 1) != 0) break;
                wait = 240;
                PartnerAction = 42;
                break;
            case 42:
                if (--wait != 0) break;
                PartnerAction = 44;
                return Request.Launch;
            case 24:
            case 44:
                if (Window.Advance(Origin)) return Request.Finish;
                if (!Doppler && stationary) return Request.Launch;
                break;
        }
        return Request.None;
    }
}

/// <summary>$03:B867..BA32. Expand horizontally, then vertically.
/// The positive stage request starts another player dispatch while X
/// is already above the screen. The negative signal ends the stage.</summary>
[Serializable]
public sealed class DopplerCorridorWindow
{
    public int Step { get; private set; }
    public int Left { get; private set; }
    public int Top { get; private set; }
    public int Right { get; private set; }
    public int Bottom { get; private set; }
    public int Timer { get; private set; }
    public int Exit { get; private set; }

    public bool Advance(Vector origin)
    {
        switch (Step)
        {
            case 0:
                Left = origin.X.Floor() & 255;
                Right = Left + 1;
                Bottom = origin.Y.Floor() & 255;
                Top = Bottom - 1;
                Step = 2;
                break;
            case 2:
                Left = System.Math.Max(0, Left - 4);
                Right = System.Math.Min(255, Right + 4);
                if (Left == 0 && Right == 255) Step = 4;
                break;
            case 4:
                Top = System.Math.Max(0, Top - 4);
                Bottom = System.Math.Min(255, Bottom + 4);
                if (Top == 0 && Bottom == 255)
                {
                    Timer = 240;
                    Step = 6;
                }
                break;
            case 6:
                if (Timer != 0) Timer--;
                else if (Exit < 44) return ++Exit == 44;
                break;
        }
        return false;
    }
}

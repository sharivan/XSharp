using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

public enum DopplerEffect : byte { Lens, Absorption = 2, Thruster = 4 }

/// <summary>
/// $03:DBEB. Small effects follow the body. The issuing visit selects
/// the first cell. The next visit performs movement and submission.
/// </summary>
[XSharp.Serialization.Serializable]
public sealed class DoctorDopplerEffectControl
{
    private NativeSpriteAnimation animation = new();
    private int cycle, gravityX;
    public DopplerEffect Kind { get; private set; }
    public int State { get; private set; }
    public int Step { get; private set; }
    public int Timer { get; private set; }
    public bool Right { get; private set; }
    public Vector Origin { get; private set; }
    public int SpeedX { get; private set; }
    public int SpeedY { get; private set; }
    public bool Submitted { get; private set; }
    public int Pose => animation.Frame;
    public int Remaining => animation.Remaining;
    public int Flags => animation.Flags;

    public DoctorDopplerEffectControl() { }

    public DoctorDopplerEffectControl(DopplerEffect kind, Vector origin, bool right, ushort ownerAddress,
        Func<int, bool, int> read)
    {
        Kind = kind;
        State = 2;
        Origin = origin;
        Right = right;
        switch (kind)
        {
            case DopplerEffect.Lens:
                // $13:DC99 wrote the owner pointer. $03:DC1F replaces
                // only its low byte with the vertical acceleration.
                gravityX = ownerAddress >> 8;
                Timer = 16;
                SpeedX = -256;
                SpeedY = 512;
                animation.Set(DoctorDopplerControl.Scripts, 3, read);
                break;
            case DopplerEffect.Absorption:
                SetY(origin.Y.Floor() - 32);
                animation.Set(DoctorDopplerShotControl.Scripts, 15, read);
                break;
            case DopplerEffect.Thruster:
                animation.Set(DoctorDopplerShotControl.Scripts, 7, read);
                break;
        }
    }

    private void SetY(int value)
    {
        int y = Origin.Y.Floor();
        Origin += new Vector(0, DoctorDopplerShotControl.Low(y, value) - y);
    }

    public void Advance(Vector owner, int ownerStep, bool ownerDying, Vector camera,
        int clock, Func<int, bool, int> read)
    {
        Submitted = false;
        if (State == 4) return;
        if (Kind == DopplerEffect.Lens)
        {
            SpeedX = unchecked((short)(SpeedX - gravityX));
            SpeedY = unchecked((short)(SpeedY - 32));
            Origin += new Vector(FixedSingle.FromSubpixels(SpeedX), FixedSingle.FromSubpixels(-SpeedY));
            if (Timer > 0) Timer--;
            else
            {
                SpeedX = unchecked((short)(SpeedX + 32));
                if (SpeedX == 0) { State = 4; return; }
                if ((clock & 1) != 0) return;
            }
            Submitted = X3ProjectileWindow.Contains(Origin, camera);
            return;
        }
        if (ownerDying) { State = 4; return; }
        if (Kind == DopplerEffect.Absorption)
        {
            switch (Step)
            {
                case 0:
                    if ((Flags & 128) == 0) break;
                    Step = 2;
                    Select(16);
                    break;
                case 2:
                    int dy = -32;
                    if (ownerStep == 8)
                    {
                        Step = 4;
                        Select(17);
                    }
                    else
                    {
                        dy = cycle switch { 0 => -16, 2 => 16, _ => 0 };
                        cycle = (cycle + 1) & 3;
                    }
                    Origin += new Vector(0, owner.Y.Floor() + dy - Origin.Y.Floor());
                    break;
                case 4:
                    if ((Flags & 128) != 0) State = 4;
                    break;
            }
        }
        else switch (ownerStep)
        {
            case 8:
                SetY(owner.Y.Floor() + 32);
                break;
            case 10:
                if (Timer == 0) { Timer++; Select(8); }
                return;
            case 12:
                SetY(owner.Y.Floor() + 18);
                int x = DoctorDopplerShotControl.Low(Origin.X.Floor(), owner.X.Floor() + (Right ? -16 : 16));
                Origin += new Vector(x - Origin.X.Floor(), 0);
                break;
            case 14:
                State = 4;
                return;
            default:
                return;
        }
        Submitted = X3ProjectileWindow.Contains(Origin, camera);
        animation.Advance(0x3F0000, read);
        void Select(int selector) => animation.Set(DoctorDopplerShotControl.Scripts, selector, read);
    }
}

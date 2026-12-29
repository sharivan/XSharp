using XSharp.Enemies.Common.Native;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>
/// $05:B1DB. The projectile pass precedes the owner pass. A newly reserved
/// projectile waits one visit for initialization and one more for collision.
/// </summary>
[XSharp.Serialization.Serializable]
public sealed class DoctorDopplerShotControl
{
    public const int Scripts = 0x3FC687;
    private NativeSpriteAnimation animation = new();
    public int State { get; private set; }
    public int Step { get; private set; }
    public bool Linked { get; private set; }
    public bool Right { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity { get; private set; }
    public int Damage => Linked ? 8 : 6;
    public bool Submitted { get; private set; }
    public bool OnScreen { get; private set; }
    public bool Contacts { get; private set; }
    public int Pose => animation.Frame;
    public int Remaining => animation.Remaining;
    public int Flags => animation.Flags;

    public DoctorDopplerShotControl() { }

    public DoctorDopplerShotControl(Vector origin, bool right, bool linked)
    {
        Origin = origin;
        Right = right;
        Linked = linked;
    }

    // The writes at $B22E and $B325 deliberately preserve both the high
    // integer byte and the slot fraction. Neither follows a carry.
    internal static int Low(int current, int value) => (current & ~255) | (value & 255);

    public void Advance(Vector player, Vector owner, int ownerStep, bool ownerDying,
        Vector camera, int clock, Func<int, bool, int> read)
    {
        Submitted = Contacts = false;
        var previous = Origin.RoundToFloor();
        var fraction = Origin - previous;
        if (State == 0)
        {
            State = 2;
            if (Linked) Select(3);
            else
            {
                int y = Origin.Y.Floor();
                Origin = new Vector(Origin.X.Floor() + (Right ? 19 : -19), Low(y, y - 5)) + fraction;
                int angle = NativeAim32.SelectX1((ushort)Origin.X.Floor(), (ushort)Origin.Y.Floor(),
                    (ushort)player.X.Floor(), (ushort)player.Y.Floor());
                Velocity = X3BossProjectiles.DirectionVector(angle);
                Select(2);
            }
            return;
        }
        if (State != 2) return;
        if (ownerDying || (Linked && Step == 4 && ownerStep == 16))
        {
            State = 4;
            return;
        }
        Contacts = Submitted = true;
        if (!Linked) Origin += Velocity;
        else switch (Step)
        {
            case 0:
                if ((Flags & 128) != 0)
                {
                    Step = 2;
                    Select(4);
                }
                break;
            case 2:
                Origin = owner.RoundToFloor() + fraction;
                if (ownerStep == 12)
                {
                    Step = 4;
                    Select(6);
                }
                else Submitted = (clock & 1) != 0;
                break;
            case 4:
                int x = Low(Origin.X.Floor(), owner.X.Floor() + (Right ? 18 : -18));
                Origin = new Vector(x, Origin.Y.Floor()) + fraction;
                break;
        }
        if (Submitted) OnScreen = X3ProjectileWindow.Contains(Origin, camera);
        if (!Linked && !OnScreen)
        {
            State = 4;
            return;
        }
        animation.Advance(0x3F0000, read);
        void Select(int selector) => animation.Set(Scripts, selector, read);
    }
}

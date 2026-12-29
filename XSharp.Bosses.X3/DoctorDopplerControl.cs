using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

public enum DopplerAction : byte { Watch, Volley = 2, Traverse = 4 }
public enum DopplerRequest { None, Aim, Link, Absorb, Lift, Impact }

public readonly record struct DopplerContact(Vector Origin, byte Flags);

/// <summary>
/// X3 $13:D762..DA21. Action handlers run before weapon reception and
/// advance the pose on the same update, including the first cell after a change.
/// Velocities use signed 8.8 units with positive Y upward.
/// </summary>
[XSharp.Serialization.Serializable]
public sealed class DoctorDopplerControl
{
    public const int Scripts = 0x3FC527;
    private NativeSpriteAnimation animation = new();
    private bool marker;
    private int counter;

    public DopplerAction Action { get; private set; }
    public DopplerAction Queued { get; private set; } = DopplerAction.Volley;
    public int Step { get; private set; }
    public int Timer { get; private set; }
    public int Counter => counter & 255;
    public bool Latched => marker;
    public Vector Origin { get; private set; }
    public bool Right { get; private set; }
    public int SpeedX { get; private set; }
    public int SpeedY { get; private set; }
    public int Health { get; private set; }
    public int Pose => animation.Frame;
    public byte Flags => animation.Flags;
    public byte Remaining => animation.Remaining;
    public bool InFlight { get; private set; }
    public bool Absorbing => Action == DopplerAction.Watch && Step == 6;
    public bool Linked => Action == DopplerAction.Traverse && Step >= 4;
    private bool End => (animation.Flags & 128) != 0;

    public DoctorDopplerControl() { }

    public DoctorDopplerControl(Vector start)
    {
        Origin = start;
    }

    public DopplerRequest Advance(Vector player, int hp, bool firing, int logicFrame,
        Func<Vector, Vector, DopplerContact> resolve, Func<int, bool, int> read)
    {
        Health = hp;
        DopplerRequest request = default;
        switch (Action)
        {
            case DopplerAction.Watch: Watch(); break;
            case DopplerAction.Volley: Volley(); break;
            case DopplerAction.Traverse: Traverse(); break;
        }
        animation.Advance(0x3F0000, read);
        return request;

        void Enter(int state, int selector)
        {
            Step = state;
            animation.Set(Scripts, selector, read);
        }

        void Face() => Right = unchecked((short)(player.X.Floor() - Origin.X.Floor())) >= 0;

        void Switch(DopplerAction action)
        {
            Action = action;
            Step = 0;
        }

        void Watch()
        {
            switch (Step)
            {
                case 0:
                    Face();
                    Timer = 120;
                    Enter(2, 4);
                    break;
                case 2:
                    if (!firing)
                    {
                        if (--Timer == 0) Switch(Queued);
                        break;
                    }
                    counter = Health;
                    marker = false;
                    Enter(4, 17);
                    break;
                case 4:
                    if (!marker && (animation.Flags & 64) != 0)
                    {
                        marker = true;
                        request = DopplerRequest.Absorb;
                    }
                    else if (End)
                    {
                        Timer = 90;
                        marker = false;
                        Enter(6, 19);
                    }
                    break;
                case 6:
                    // The countdown pauses while the field refunds a hit.
                    // The amount lost is added to the previous target, even
                    // when the hit is larger than a single life point.
                    if (marker)
                    {
                        if ((logicFrame & 3) == 0 && ++Health == counter)
                            marker = false;
                    }
                    else if (--Timer == 0) Enter(8, 20);
                    else if (Health != counter)
                    {
                        counter = System.Math.Min(32, counter + counter - Health);
                        marker = true;
                    }
                    break;
                case 8:
                    if (End) Switch(Queued);
                    break;
            }
        }

        void Volley()
        {
            switch (Step)
            {
                case 0:
                    counter = 2;
                    Aim();
                    break;
                case 2:
                    if (!marker && (animation.Flags & 64) != 0)
                    {
                        marker = true;
                        request = DopplerRequest.Aim;
                    }
                    else if (End) Enter(4, 20);
                    break;
                case 4:
                    if (!End) break;
                    if (--counter >= 0) Aim();
                    else
                    {
                        Queued = DopplerAction.Traverse;
                        Switch(DopplerAction.Watch);
                    }
                    break;
            }

            void Aim()
            {
                Face();
                marker = false;
                Enter(2, 15);
            }
        }

        byte Move(int dx, int dy)
        {
            var delta = new Vector(FixedSingle.FromSubpixels(dx), FixedSingle.FromSubpixels(-dy));
            var contact = resolve(Origin + delta, delta);
            Origin = contact.Origin;
            return contact.Flags;
        }

        void Traverse()
        {
            switch (Step)
            {
                case 0:
                    Enter(2, 17);
                    break;
                case 2:
                    if (!End) break;
                    request = DopplerRequest.Link;
                    Timer = 60;
                    Enter(4, 18);
                    break;
                case 4:
                    if (--Timer == 0) Enter(6, 25);
                    break;
                case 6:
                    if (!End) break;
                    request = DopplerRequest.Lift;
                    SpeedY = 256;
                    InFlight = true;
                    Enter(8, 6);
                    break;
                case 8:
                    byte contact = Move(0, SpeedY);
                    int distance = unchecked((ushort)(player.Y.Floor() - Origin.Y.Floor() + 16));
                    if ((contact & 8) != 0 || distance < 32) Enter(10, 23);
                    else if (SpeedY != 768) SpeedY += 64;
                    break;
                case 10:
                    if (!End) break;
                    SpeedX = Right ? 64 : -64;
                    Enter(12, 24);
                    break;
                case 12:
                    if ((Move(SpeedX, 0) & 3) != 0)
                    {
                        Timer = 60;
                        Step = 14;
                        request = DopplerRequest.Impact;
                    }
                    else if (System.Math.Abs(SpeedX) != 768)
                        SpeedX += SpeedX < 0 ? -64 : 64;
                    break;
                case 14:
                    if (--Timer >= 0) break;
                    Timer = 255;
                    SpeedX = SpeedY = 0;
                    Enter(16, 6);
                    break;
                case 16:
                    SpeedY -= 64;
                    if ((Move(SpeedX, SpeedY) & 4) == 0) break;
                    InFlight = false;
                    Enter(18, 7);
                    break;
                case 18:
                    if (!End) break;
                    Queued = DopplerAction.Volley;
                    Switch(DopplerAction.Watch);
                    break;
            }
        }
    }
}

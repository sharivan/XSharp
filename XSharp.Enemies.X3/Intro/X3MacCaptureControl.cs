using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>$03:AA02. Fixed actor $0CC8 is visited before the regular
/// actors and their shots. In particular, it sees the preceding position
/// of $1C/80 and wakes the waiting actor before that actor's turn.</summary>
[XSharp.Serialization.Serializable]
internal sealed class X3MacCaptureControl
{
    internal enum Step
    {
        Start = 0, Catch = 2, Delay = 4, Speaking = 6, Approach = 8,
        Wait = 10, Bind = 12, Lift = 14, Carry = 16, Away = 18,
        Ceiling = 20, BeforeEntry = 22, Enter = 24, Load = 26,
        WaitForLoad = 28, BeforeRelease = 30, WaitForFloor = 32
    }

    internal const int HeroScripts = 0x3FCB64;
    internal const int CapturedScripts = 0x3FD09E;
    private NativeSpriteAnimation animation = new();
    private NativeSpriteAnimation shock = new();
    private int flashClock;
    internal int ShockImage => shock.Frame;
    internal int BeamAge { get; private set; }
    private bool movingLeft;
    internal Step Phase { get; private set; }
    internal int Timer { get; private set; }
    internal Vector Origin { get; private set; }
    internal Vector Beam { get; private set; }
    internal bool Visible { get; private set; }
    internal bool Flash { get; private set; }
    internal bool ShowBeam { get; private set; }
    internal bool Bound { get; private set; }
    internal bool RetireShot { get; private set; }
    internal bool RequestsTiles { get; private set; }
    internal bool StartMessage { get; private set; }
    internal bool Wake { get; private set; }
    internal bool OpenCeiling { get; private set; }
    internal bool StartEntry { get; private set; }
    internal bool LoadObjects { get; private set; }
    internal bool LoadBackground { get; private set; }
    internal bool Completed { get; private set; }
    internal int Group { get; private set; }
    internal int Pose => animation.Frame;
    internal int Remaining => animation.Remaining;
    internal int Flags => animation.Flags;

    internal void Advance(Vector player, Vector camera, X3MacShotControl? shot, bool printing, bool loadBusy,
        bool grounded, Func<int, bool, int> read)
    {
        RequestsTiles = false;
        int oldPose = Pose;
        int oldGroup = Group;
        RetireShot = StartMessage = Wake = OpenCeiling = StartEntry = LoadObjects = LoadBackground = false;
        if (Completed) return;
        // $3F:DFB8 ticks on hidden visits as well. $3F:E040 switches
        // back to the normal hanging sequence on the attachment visit.
        if (Phase is >= Step.Delay and <= Step.Wait) shock.Advance(0x3F0000, read);
        if (ShowBeam) BeamAge++;
        switch (Phase)
        {
            case Step.Start:
                Origin = player.RoundToFloor();
                Group = 0;
                animation.Set(HeroScripts, 0x50, read);
                flashClock = 3;
                Visible = true;
                Phase = Step.Catch;
                goto case Step.Catch;
            case Step.Catch:
                if (shot?.Overlaps(Origin) != true) break;
                RetireShot = true;
                shock.Set(X3MacEntranceControl.Scripts, 8, read);
                Phase = Step.Delay;
                Timer = 120;
                Group = 0x33;
                animation.Set(CapturedScripts, 0x1C, read);
                Flash = true;
                break;
            case Step.Delay:
                Blink();
                if (--Timer != 0) break;
                StartMessage = true;
                Phase = Step.Speaking;
                break;
            case Step.Speaking:
                Blink();
                if (printing) break;
                Beam = camera.RoundToFloor() + new Vector(256, 64);
                ShowBeam = movingLeft = true;
                Phase = Step.Approach;
                break;
            case Step.Approach:
                Blink();
                Beam += new Vector(movingLeft ? -4 : 0, 1);
                if (Beam.X <= Origin.X) movingLeft = false;
                if (Beam.Y < 0x68F) break;
                Beam = (Beam.X, 0x68F);
                Phase = Step.Wait;
                Timer = 60;
                break;
            case Step.Wait:
                Blink();
                if (--Timer != 0) break;
                Phase = Step.Bind;
                Bound = true;
                BeamAge = 0;
                Timer = 120;
                break;
            case Step.Bind:
                Blink();
                if (--Timer != 0) break;
                Phase = Step.Lift;
                Group = 0;
                animation.Set(HeroScripts, 0x7B, read);
                RequestsTiles = true;
                return; // $03:BB04 submits the first cell at full duration.
            case Step.Lift:
                if (Origin.Y < 0x680) Phase = Step.Carry;
                Origin += new Vector(0, -2);
                Beam = Origin - new Vector(0, 32);
                break;
            case Step.Carry:
                Origin += new Vector(3, 0);
                Beam = Origin - new Vector(0, 32);
                break;
            case Step.Away:
            case Step.BeforeEntry:
            case Step.BeforeRelease:
                if (--Timer == 0) Phase += 2;
                return;
            case Step.Ceiling:
                OpenCeiling = true;
                Phase = Step.BeforeEntry;
                Timer = 158;
                return;
            case Step.Enter:
                StartEntry = true;
                Phase = Step.Load;
                Timer = 60;
                return;
            case Step.Load:
                LoadObjects = true;
                Phase = Step.WaitForLoad;
                return;
            case Step.WaitForLoad:
                if (loadBusy) return;
                LoadBackground = true;
                Phase = Step.BeforeRelease;
                return;
            case Step.WaitForFloor:
                Completed = grounded;
                return;
        }
        animation.Advance(0x3F0000, read);
        // $03:BB1E queues the new cell when either pose or transfer
        // table changes. The idle blink's last image inherits its page.
        RequestsTiles = (oldPose != Pose || oldGroup != Group) && (Group != 0 || Pose != 2);
        if (Phase is Step.Lift or Step.Carry && !X3MacShotControl.InView(Origin, camera))
        {
            Phase = Step.Away;
            Visible = ShowBeam = false;
            Wake = true;
            Timer = 180;
        }
    }

    private void Blink()
    {
        if (--flashClock != 0) return;
        flashClock = 3;
        Flash = !Flash;
    }
}

/// <summary>$08:D4A2. $1C/80 is a horizontal projectile with its
/// owner's sprite table. Only the earlier fixed actor tests contact.</summary>
[XSharp.Serialization.Serializable]
internal sealed class X3MacShotControl
{
    private NativeSpriteAnimation animation = new();
    internal int Phase { get; private set; }
    internal Vector Origin { get; private set; }
    internal int Pose => animation.Frame;
    internal int Remaining => animation.Remaining;
    internal bool Visible { get; private set; }

    internal void Start(Vector owner) => Origin = owner.RoundToFloor() + new Vector(-24, 4);

    internal void Advance(Vector camera, bool retire, Func<int, bool, int> read)
    {
        if (retire || Phase == 4)
        {
            Visible = false;
            Phase = 6;
            return;
        }
        if (Phase == 0)
        {
            Phase = 2;
            animation.Set(X3MacEntranceControl.Scripts, 9, read);
        }
        else if (Phase == 2)
        {
            Origin -= new Vector(8, 0);
            if (!Visible)
            {
                Phase = 4;
                return;
            }
            animation.Advance(0x3F0000, read);
        }
        else return;
        Visible = InView(Origin, camera);
    }

    // $06:B404 has centre (0,-1), half extents (6,14).
    // $06:D4C7 has centre (0,0), half extents (8,8).
    internal bool Overlaps(Vector player) =>
        Phase == 2 && System.Math.Abs(Origin.X.Floor() - player.X.Floor()) <= 14
        && System.Math.Abs(Origin.Y.Floor() - player.Y.Floor() + 1) <= 22;

    internal static bool InView(Vector origin, Vector camera) =>
        (uint) (origin.X.Floor() - camera.X.Floor() + 32) < 320 &&
        (uint) (origin.Y.Floor() - camera.Y.Floor() + 32) < 288;
}

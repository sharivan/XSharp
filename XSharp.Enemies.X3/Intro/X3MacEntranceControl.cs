using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Stage 00 $62/00. $08:B7B1 owns the entrance and the
/// departure. The fixed scene in $0CC8 can wake its owner before the
/// ordinary actor list runs, including on the last visible update.</summary>
[XSharp.Serialization.Serializable]
internal sealed class X3MacEntranceControl
{
    internal const int Scripts = 0x3FDF4D;
    internal const int WalkGoal = 0x1140;
    private NativeSpriteAnimation animation = new();

    internal enum Stage
    {
        Enter = 0, Wait = 2, Speak = 4, Talking = 6, Aim = 8,
        Fire = 10, Watch = 12, Leave = 14, Depart = 16, WaitForRelease = 18
    }

    internal Stage Phase { get; private set; }
    // $08:B95F writes mode and action $04 together when the fixed
    // slot clears. This exits the entrance table, including its action $04.
    internal int Action => Completed ? 4 : (int)Phase;
    internal int Timer { get; private set; }
    internal Vector Origin { get; private set; }
    internal bool Submitted { get; private set; }
    internal bool StartMessage { get; private set; }
    internal bool Launch { get; private set; }
    internal bool Completed { get; private set; }
    internal int Pose => animation.Frame;
    internal int Remaining => animation.Remaining;
    internal int Flags => animation.Flags;

    internal void Start(Vector placement, Func<int, bool, int> read)
    {
        Origin = (placement.X, 0);
        Phase = Stage.Enter;
        animation.Set(Scripts, 0, read);
    }

    internal void Advance(bool printing, bool mouthOpen, bool projectileAvailable, bool leave, bool fixedBusy,
        Func<int, bool, int> read)
    {
        Launch = StartMessage = Submitted = false;
        if (Completed) return;
        if (leave && Phase == Stage.Watch) Phase = Stage.Leave;
        switch (Phase)
        {
            case Stage.Enter:
                // $08:B83D locks the horizontal camera boundaries.
                Origin = new Vector(0x11F0, 0x06A0) + (Origin - Origin.RoundToFloor());
                Timer = 120;
                Phase = Stage.Wait;
                break;
            case Stage.Wait:
                if (--Timer == 0) Phase = Stage.Speak;
                break;
            case Stage.Speak:
                StartMessage = true;
                Phase = Stage.Talking;
                break;
            case Stage.Talking:
                if (printing) break;
                Timer = 60;
                Phase = Stage.Aim;
                break;
            case Stage.Aim:
                if (--Timer != 0) break;
                Phase = Stage.Fire;
                animation.Set(Scripts, 11, read);
                break;
            case Stage.Fire:
                // $08:B8AD reads the new event, not the one from last time.
                animation.Advance(0x3F0000, read);
                Launch = (Flags & 64) != 0 && projectileAvailable;
                if ((Flags & 128) == 0) break;
                Phase = Stage.Watch;
                animation.Set(Scripts, 1, read);
                break;
            case Stage.Watch:
                if (mouthOpen || Flags != 0) animation.Advance(0x3F0000, read);
                break;
            case Stage.Leave:
                Phase = Stage.Depart;
                animation.Set(Scripts, 7, read);
                goto case Stage.Depart;
            case Stage.Depart:
                if ((Flags & 128) != 0)
                {
                    Phase = Stage.WaitForRelease;
                    return;
                }
                animation.Advance(0x3F0000, read);
                break;
            case Stage.WaitForRelease:
                Completed = !fixedBusy;
                return;
        }
        Submitted = true;
    }
}

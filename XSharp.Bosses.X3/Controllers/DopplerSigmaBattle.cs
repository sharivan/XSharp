using XSharp.Engine.Collision;
using XSharp.Engine.World;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Bosses.X3.DopplerSigmaOpening;

namespace XSharp.Bosses.X3;

/// <summary>Enemy walk at $05:9518 and $05:9B4D. The projectile walk
/// is separate. It supplies the shield flag, window reply and free slots.</summary>
[XSharp.Serialization.Serializable]
public sealed class DopplerSigmaBattle
{
    private NativeSpriteAnimation pose = new();
    private int horizontal, vertical, next = 2, supply, side, periodic;
    private bool moving, latch;
    public int Action { get; private set; }
    public int Step { get; private set; }
    public int Timer { get; private set; }
    public Vector Origin { get; private set; }
    public bool Right { get; private set; }
    public int Image => pose.Frame;
    public int Flags => pose.Flags;
    public int Remaining => pose.Remaining;
    public int Aim { get; private set; }
    public bool ShieldActive { get; set; }
    public bool Landing { get; private set; }
    public int Sound { get; private set; }
    public int VerticalSpeed => vertical;
    public int BackgroundX { get; private set; } = 0x4C;
    public int BackgroundY { get; private set; }
    public int LeftPart { get; private set; } = 6;
    public int RightPart { get; private set; } = 9;
    public int CenterPart { get; private set; }
    public int Feedback { get; set; }
    public int Window { get; set; }
    public int Periodic => periodic;

    public void PrepareKaiser(int seed) => periodic = seed & 3;

    public void Start(Vector position, bool kaiser, Func<int, bool, int> read)
    {
        Origin = position;
        pose.Set(kaiser ? KaiserScripts : CapScripts, kaiser ? 0x17 : 0, read);
    }

    public void AdvanceCap(Vector player, int health, Layout layout,
        Func<int, bool, int> read, Func<int, int, bool> fire)
    {
        Sound = 0;
        switch (Action)
        {
            case 0:
                Right = (Origin.X.Floor() & 128) == 0;
                if (Step == 0)
                {
                    Timer = 60;
                    Step = 1;
                }
                if (--Timer == 0)
                {
                    Action = next;
                    Step = 0;
                }
                break;
            case 2:
                if (Step == 0)
                {
                    supply = 5;
                    Step = 2;
                    pose.Set(CapScripts, 6, read);
                }
                else if (Step == 2 && (Flags & 64) != 0)
                {
                    // $05:9853 PLX sets Z from ±2. The apparently
                    // conditional position write never runs.
                    Step = 4;
                    if (fire(2, supply)) supply--;
                    Sound = 1;
                }
                else if (Step == 4 && (Flags & 128) != 0)
                {
                    if (supply >= 0) Step = 2;
                    else Reset(ShieldActive ? 2 : 4, read);
                }
                break;
            case 4:
                Jump(player.X.Floor(), health, layout, read, fire);
                break;
            case 6:
                if (Step == 0)
                {
                    Step = 2;
                    pose.Set(CapScripts, 8, read);
                }
                else if ((Flags & 128) != 0) Reset(2, read);
                break;
        }
        pose.Advance(0x3F0000, read);
    }

    private void Reset(int following, Func<int, bool, int> read)
    {
        next = following;
        Action = Step = 0;
        pose.Set(CapScripts, 0, read);
    }

    // $02:DA99 uses word windows, $05:9804 compares only the low bytes.
    public static int AirAim(int x, int player, bool right)
    {
        int distance = unchecked((short)(player - x));
        if (distance is < -96 or >= 96) return 0;
        if (distance is >= -32 and < 32) return 1;
        return ((player & 255) >= (x & 255)) == right ? 2 : 3;
    }

    public static int AfterLanding(int health) => ((health - 16) & 128) == 0 ? 2 : 6;

    private void Jump(int player, int health, Layout layout,
        Func<int, bool, int> read, Func<int, int, bool> fire)
    {
        switch (Step)
        {
            case 0:
                Step = 2;
                vertical = -0x600;
                horizontal = Right ? 0x400 : -0x400;
                moving = latch = false;
                Aim = 0;
                pose.Set(CapScripts, 2, read);
                break;
            case 2:
                if (!moving)
                {
                    if ((Flags & 128) == 0) return;
                    moving = true;
                    pose.Set(CapScripts, 2, read);
                }
                vertical += 0x40;
                Origin += new Vector(FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(vertical));
                if (vertical <= 0) return;
                Aim = AirAim(Origin.X.Floor(), player, Right);
                Step = Aim == 0 ? 8 : 4;
                if (Aim != 0) pose.Set(CapScripts, Aim switch { 1 => 4, 2 => 3, _ => 5 }, read);
                break;
            case 4:
                if ((Flags & 128) != 0)
                {
                    Step = 6;
                    pose.Set(CapScripts, 2, read);
                }
                else if ((Flags & 64) == 0) latch = false;
                else if (!latch)
                {
                    latch = true;
                    Sound = 1;
                    fire(4, Aim);
                }
                break;
            case 6:
                if ((Flags & 128) == 0) return;
                Step = 8;
                pose.Set(CapScripts, 2, read);
                break;
            case 8:
                vertical += 0x40;
                var hit = X3ProjectileTerrain.ProbeBothAxes(layout, Origin,
                    new(FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(vertical)),
                    DopplerSigmaBattle.CapBox, 8);
                Origin = hit.Position;
                if ((hit.Flags & 3) != 0) horizontal = 0;
                if ((hit.Flags & 4) == 0) return;
                Step = 10;
                pose.Set(CapScripts, 0, read);
                break;
            case 10:
                if ((Flags & 128) != 0) Reset(AfterLanding(health), read);
                break;
        }
    }

    public static readonly Box CapBox = ((0, 0), (-24, -32), (24, 32));

    public void AdvanceKaiser(int playerY, int clock, Func<int> random,
        Func<int, bool, int> read, Func<int, int, bool> fire)
    {
        Sound = 0;
        Landing = false;
        switch (Action)
        {
            case 0: MoveKaiser(read); break;
            case 2: Burst(random, fire); break;
            case 4: WindowAttack(playerY); break;
        }
        // $05:9F10 runs after the burst and never retries a failed
        // reservation until the low clock bits match again.
        if ((clock & 127) == 0 && fire(6, periodic)) periodic = (periodic + 1) & 3;
        pose.Advance(0x3F0000, read);
    }

    private void MoveKaiser(Func<int, bool, int> read)
    {
        switch (Step)
        {
            case 0:
                (LeftPart, RightPart, CenterPart) = (8, 12, 1);
                Step = 2;
                pose.Set(KaiserScripts, 0x18, read);
                break;
            case 2:
                if ((Feedback & 128) == 0) return;
                (LeftPart, RightPart, CenterPart) = (6, 9, 2);
                Step = 4;
                pose.Set(KaiserScripts, 0x17, read);
                break;
            case 4:
                BackgroundY++;
                Origin -= new Vector(0, 1);
                if ((Origin.Y.Floor() & 255) >= 0x40) return;
                vertical = 0;
                CenterPart = 3 + side;
                Step = side == 0 ? 6 : 8;
                if (side != 0) pose.Set(KaiserScripts, 0x1A, read);
                break;
            case 6:
                BackgroundX++;
                Origin -= new Vector(1, 0);
                if ((Origin.X.Floor() & 255) >= 0x60) return;
                Origin += new Vector(1, 0);
                Step = 10;
                break;
            case 8:
                BackgroundX--;
                Origin += new Vector(1, 0);
                if ((Origin.X.Floor() & 255) < 0xB4) return;
                BackgroundX = 0x4C;
                CenterPart = 0;
                Step = 10;
                pose.Set(KaiserScripts, 0x17, read);
                break;
            case 10:
                int previous = Origin.Y.Floor();
                vertical += 0x40;
                Origin += new Vector(0, FixedSingle.FromSubpixels(vertical));
                BackgroundY += previous - Origin.Y.Floor();
                int low = Origin.Y.Floor() & 255;
                if (low < 0x80) return;
                Origin -= new Vector(0, low - 0x80);
                BackgroundY = 0;
                Landing = true;
                Sound = 0x49;
                Timer = 60;
                (LeftPart, RightPart, CenterPart) = (8, 12, 1);
                latch = false;
                Step = 12;
                pose.Set(KaiserScripts, 0x18, read);
                break;
            case 12:
                if (!latch)
                {
                    if ((Feedback & 128) == 0) return;
                    latch = true;
                    (LeftPart, RightPart, CenterPart) = (6, 9, 0);
                    pose.Set(KaiserScripts, 0x17, read);
                }
                if (--Timer != 0) return;
                side ^= 1;
                Step = 0;
                Action = side == 0 ? 4 : 2;
                break;
        }
    }

    private void Burst(Func<int> random, Func<int, int, bool> fire)
    {
        switch (Step)
        {
            case 0:
                supply = 3;
                Step = ((random() & 1) + 1) * 2;
                break;
            case 2:
                for (; supply >= 0; supply--) fire(8, supply);
                Step = 6;
                break;
            case 4:
                if (Timer > 0) { Timer--; return; }
                fire(8, supply);
                Timer = 20;
                if (--supply < 0) Step = 6;
                break;
            case 6:
                Timer = (Timer - 1) & 255;
                if (Timer == 0) Action = Step = 0;
                break;
        }
    }

    private void WindowAttack(int y)
    {
        switch (Step)
        {
            case 0:
                RightPart = (y & 255) < 0x60 ? 10 : 14;
                Timer = 60;
                Window = 0;
                Sound = 0x73;
                Step = 2;
                break;
            case 2:
                if (--Timer >= 0) return;
                RightPart += RightPart == 10 ? -1 : 1;
                Window = 1;
                Sound = 0x72;
                Timer = 120;
                Step = 4;
                break;
            case 4:
                if ((Window & 128) == 0) return;
                Timer = 60;
                Action = Step = 0;
                break;
        }
    }
}

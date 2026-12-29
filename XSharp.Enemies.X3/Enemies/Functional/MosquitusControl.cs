using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

public enum MosquitusPhase : byte { Entry, Combat = 2, Defeat = 4 }
public enum MosquitusAttack : byte { None, Returning, FirstPair = 2, SecondPair = 4, ThirdPair = 6, Drop = 8 }

/// <summary>X3 $08:91F2. Actor state is separate from the room's helper,
/// projectile and fixed-character dispatches. Positions retain the low
/// byte when an original instruction only replaces an integer word.</summary>
[XSharp.Serialization.Serializable]
public sealed partial class MosquitusControl
{
    public delegate (Vector Position, int Contact) ResolveTerrain(Vector position, Vector velocity);
    public const int Scripts = 0x3FA103;
    private NativeSpriteAnimation pose = new();
    private Vector origin;
    private int left, top;
    private int vx, up, ax, ay;
    private int turnDelay = 8;
    private byte[] cells = new byte[15];

    public MosquitusPhase Phase { get; private set; }
    public int Action { get; private set; }
    public int Step { get; private set; }
    public int Steering { get; private set; }
    public int Latch { get; private set; }
    public int Timer { get; private set; }
    public int Pulses { get; private set; }
    public int Escape { get; private set; }
    public int Window { get; private set; }
    public int HeldType { get; private set; }
    public int LastType { get; private set; }
    public int Cell { get; private set; }
    public int Flash { get; private set; }
    public int Drain { get; private set; }
    public bool FacingRight { get; private set; }
    public bool Lock { get; private set; }
    public bool Release { get; private set; }
    public bool Submit { get; private set; }
    public bool SpawnHelper { get; private set; }
    public bool Captured { get; private set; }
    public int CapturedY { get; private set; }
    public MosquitusAttack Attack { get; private set; }
    public Vector Origin => origin;
    internal Vector CellCenter => new(left + 32 + (Cell << 5), top + 176);
    internal int NextTurnDelay()
    {
        if (turnDelay != 2) turnDelay--;
        return turnDelay;
    }
    public Vector Velocity => new(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-up));
    public int HorizontalChange => ax;
    public int VerticalChange => ay;
    public int Image => pose.Frame;
    public int Flags => pose.Flags;
    public int Remaining => pose.Remaining;
    public int Script => pose.ScriptAddress;

    public MosquitusControl()
    {
        for (int i = 0; i < cells.Length; i++) cells[i] = (byte)(i % 3 + 1);
    }

    // $08:9231. The busy check applies only to the first action. The
    // approach ends on a word comparison after the horizontal move.
    public bool AdvanceEntry(Vector camera, Vector player, bool busy, Func<byte> random, Func<int, bool, int> read)
    {
        Lock = Release = Submit = SpawnHelper = false;
        if (Phase != MosquitusPhase.Entry) return false;
        if (Action == 0)
        {
            if (busy) return false;
            Action = 2;
            Timer = 30;
            Lock = true;
            return false;
        }
        if (Action == 2)
        {
            if (Timer != 0)
            {
                Timer--;
                return false;
            }
            left = camera.X.Floor();
            top = camera.Y.Floor();
            origin = (left + 320, top + 64);
            vx = -768;
            Action = 4;
            SpawnHelper = true;
            pose.Set(Scripts, 0, read);
        }
        else
        {
            origin += Velocity;
            if (origin.X.Floor() <= camera.X.Floor() + 192)
            {
                Phase = MosquitusPhase.Combat;
                Release = true;
                PatrolStart(player, random);
            }
        }
        AdvancePose(read);
        return true;
    }

    private void AdvancePose(Func<int, bool, int> read)
    {
        pose.Advance(0x3F0000, read);
        Submit = true;
    }

    private void Face(Vector player) => FacingRight = player.X.Floor() >= origin.X.Floor();

    private void PatrolStart(Vector player, Func<byte> random)
    {
        Face(player);
        ax = FacingRight ? 64 : -64;
        ay = 32;
        Action = Steering = vx = up = 0;
        Timer = ((random() & 3) + 1) * 30;
    }

    private void Aim(int angle, int scale)
    {
        var v = X3Aim32.Velocity(angle);
        vx = (v.X.RawValue >> 8) * scale;
        up = -(v.Y.RawValue >> 8) * scale;
    }

    // $02:DA99 and $02:DAB8 use an unsigned half-open interval.
    private static bool Near(int delta, int range) => (ushort)(delta + range) < range * 2;

    private void Patrol(Vector player)
    {
        origin += Velocity;
        if (System.Math.Abs(up) >= 256) ay = -ay;
        up += ay;
        switch (Steering)
        {
            case 0:
                if (System.Math.Abs(vx) >= 512) Steering = 2;
                else vx += ax;
                break;
            case 2:
                if (vx < 0 ? origin.X.Floor() < left + 64 : origin.X.Floor() >= left + 448)
                {
                    ax = -ax;
                    Steering = 4;
                }
                break;
            case 4:
                if (vx != 0) vx += ax;
                else
                {
                    FacingRight = !FacingRight;
                    Steering = 0;
                }
                break;
        }
        if (Timer != 0)
        {
            Timer--;
            return;
        }
        if (player.Y.Floor() < origin.Y.Floor())
        {
            Aim(X3Aim32.Select(origin, player), 1);
            Action = 10;
            Step = 0;
        }
        else if (Near(player.X.Floor() - origin.X.Floor(), 48))
        {
            Face(player);
            int angle = X3Aim32.Select(origin, player);
            if (((angle + 8) & 16) == 0) return;
            Aim(angle, 2);
            Action = 2;
        }
    }

    private void Rise()
    {
        Action = 8;
        up = 512;
        vx = Latch = 0;
    }

    private void Dive(Vector player, Func<Vector, bool> capture, ResolveTerrain terrain,
        Func<int, bool, int> read)
    {
        origin += Velocity;
        if (capture(origin))
        {
            Action = 4;
            Timer = Window = 30;
            Pulses = 8;
            Escape = Latch = 0;
            Captured = true;
            CapturedY = player.Y.Floor();
            Drain = 4;
            pose.Set(Scripts, 1, read);
            return;
        }
        var (corrected, contact) = terrain(origin, Velocity);
        origin = corrected;
        if ((contact & 3) != 0) vx = 0;
        if ((contact & 4) != 0)
        {
            int cell = (origin.X.Floor() + (FacingRight ? 16 : -16) - left - 16) >> 5;
            if ((uint)cell < cells.Length && cells[cell] != 0)
            {
                Cell = cell;
                LastType = cells[cell];
                Action = HeldType == 0 ? 12 : 14;
                if (HeldType == 0) HeldType = LastType;
                pose.Set(Scripts, 1, read);
                return;
            }
        }
        else if (origin.Y.Floor() < top + 160) return;
        Rise();
    }

    private void Hold(int health, bool pressed, Func<int, bool, int> read)
    {
        if ((pose.Flags & 128) != 0)
        {
            if (Latch == 0)
            {
                Latch = 1;
                Timer = 60;
            }
            pose.Set(Scripts, HeldType == 0 ? 12 : 13, read);
        }
        if (HeldType != 0)
        {
            Action = 16;
            Step = 0;
            return;
        }
        bool done = false;
        if (--Timer == 0)
        {
            Timer = 90;
            done = --Pulses == 0;
            if (!done)
            {
                Drain = 4;
                done = health <= Drain;
            }
        }
        if (!done)
        {
            if (pressed) Escape++;
            if (--Window != 0) return;
            if (Escape < 8)
            {
                Window = 30;
                Escape = 0;
                return;
            }
        }
        EndCapture(read);
    }

    private void EndCapture(Func<int, bool, int> read)
    {
        Captured = false;
        Release = true;
        Action = 6;
        pose.Set(Scripts, 3, read);
    }

    private void Floor(bool paletteDone, Func<int, bool, int> read)
    {
        bool paired = Action != 12;
        if (Step == 0)
        {
            if ((pose.Flags & 128) == 0) return;
            Step = 2;
            Timer = 4;
            pose.Set(Scripts, paired ? 13 : 12, read);
            return;
        }
        if (--Timer != 0) return;
        Timer = 4;
        if (!paletteDone) return;
        if (paired)
        {
            if (HeldType != LastType)
                Attack = (HeldType + LastType) switch
                {
                    3 => MosquitusAttack.FirstPair,
                    4 => MosquitusAttack.SecondPair,
                    _ => MosquitusAttack.ThirdPair
                };
            HeldType = 0;
        }
        Step = 0;
        EndCapture(read);
    }

    public void Returned()
    {
        if (Action == 10 && Step == 4) Latch = 128;
    }

    internal void SetCell(int index, byte value)
    {
        if ((uint)index < cells.Length) cells[index] = value;
    }

    private void Launch(Vector player, ResolveTerrain terrain, Func<byte> random,
        Func<int, bool, int> read)
    {
        switch (Step)
        {
            case 0:
                Face(player);
                if (Near(player.X.Floor() - origin.X.Floor(), 160) &&
                    Near(player.Y.Floor() - origin.Y.Floor(), 160))
                {
                    Step = 2;
                    Latch = 0;
                    pose.Set(Scripts, 4, read);
                }
                else
                {
                    origin += Velocity;
                    var (corrected, contact) = terrain(origin, Velocity);
                    origin = corrected;
                    if (contact != 0) Step = Latch = 6;
                }
                break;
            case 2:
                if (Latch == 0 && (pose.Flags & 64) != 0)
                {
                    Attack = MosquitusAttack.Returning;
                    Latch = 1;
                }
                else if (Latch != 0 && (pose.Flags & 128) != 0)
                {
                    Step = 4;
                    pose.Set(Scripts, 5, read);
                }
                break;
            case 4:
                if (Latch == 128)
                {
                    Latch = 0;
                    Step = 6;
                    pose.Set(Scripts, 6, read);
                }
                break;
            case 6:
                if (Latch == 0 && (pose.Flags & 128) != 0)
                {
                    Latch = 1;
                    pose.Set(Scripts, 0, read);
                    break;
                }
                if (origin.Y.Floor() <= top + 64) origin += (0, 2);
                else
                {
                    origin += (0, top + 64 - origin.Y.Floor());
                    if (Latch != 0)
                    {
                        Step = Latch = 0;
                        PatrolStart(player, random);
                    }
                }
                break;
        }
    }

    // $08:92F6. Movement and requests precede the accepting receiver.
    // The separate FinishCombat method consumes that visit's result.
    public void BeginCombat(Vector player, int health, bool pressed, bool paletteDone,
        Func<Vector, bool> capture, ResolveTerrain terrain, Func<byte> random,
        Func<int, bool, int> read)
    {
        Lock = Release = Submit = SpawnHelper = false;
        Attack = MosquitusAttack.None;
        Drain = 0;
        if (Phase != MosquitusPhase.Combat) return;
        if (Flash > 0) Flash--;
        switch (Action)
        {
            case 0: Patrol(player); break;
            case 2: Dive(player, capture, terrain, read); break;
            case 4: Hold(health, pressed, read); break;
            case 6:
                if ((pose.Flags & 128) != 0)
                {
                    pose.Set(Scripts, 0, read);
                    Rise();
                }
                break;
            case 8:
                origin += (0, FixedSingle.FromSubpixels(-up));
                if (origin.Y.Floor() < top + 64) PatrolStart(player, random);
                break;
            case 10: Launch(player, terrain, random, read); break;
            case 12:
            case 14:
            case 16: Floor(paletteDone, read); break;
        }
    }

    public void FinishCombat(bool received, bool dead, Func<int, bool, int> read)
    {
        if (Phase != MosquitusPhase.Combat) return;
        if (dead)
        {
            Phase = MosquitusPhase.Defeat;
            Action = Step = Escape = 0;
            Captured = false;
            Lock = true;
        }
        else if (received) Flash = 60;
        AdvancePose(read);
    }
}

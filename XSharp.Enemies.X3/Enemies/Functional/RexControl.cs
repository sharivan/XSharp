using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

public enum RexPhase : byte
{
    Approach, Combat = 2, Defeat = 4, Released = 0xFF
}

public enum RexShotKind : byte { None, Horizontal, Steering }

/// <summary>
/// X3 $3C:CA25..CE34. The body reads the shared countdown before
/// the three terrain writers publish. The caller owns sprite slots,
/// the player's solid correction and the two separate contact passes.
/// </summary>
[XSharp.Serialization.Serializable]
public sealed class RexControl
{
    public const int Scripts = 0x3FA884;
    private NativeSpriteAnimation pose = new();
    private bool attempted;
    private Vector origin;
    private int speed;
    private byte marker;

    public RexPhase Phase { get; private set; }
    public int Action { get; private set; }
    public int Step { get; private set; }
    public int Counter { get; private set; }
    public int DirectionOrExit { get; private set; }
    public int Flash { get; private set; }
    public RexShotKind Shot { get; private set; }
    public int MovementCommand { get; private set; }
    public bool SendPartner { get; private set; }
    public bool Returning { get; private set; }
    public bool RequestBurst { get; private set; }
    public bool Submit { get; private set; }
    public Vector Origin => origin;
    public FixedSingle Velocity => FixedSingle.FromSubpixels(speed);
    public bool Attempted => attempted;
    public byte PreviousMarker => marker;
    public int Image => pose.Frame;
    public int Flags => pose.Flags;
    public int Remaining => pose.Remaining;
    public int Script => pose.ScriptAddress;

    public void Start(Vector camera, Vector fractions, Func<int, bool, int> read)
    {
        origin = camera.RoundToFloor() + (288, 160) + fractions;
        speed = -128;
        marker = 16;
        Phase = RexPhase.Approach;
        Action = 2;
        Step = Counter = DirectionOrExit = Flash = MovementCommand = 0;
        attempted = SendPartner = Returning = RequestBurst = false;
        Shot = RexShotKind.None;
        Submit = true;
        pose.Set(Scripts, 0, read);
    }

    // Returns true when the ordinary weapon scanner must run. A silent
    // room still permits contact while the patrol and pose are suspended.
    public bool BeginPass(int cameraX, int correctedPlayerX, int countdown,
        bool alternate, bool transitionBusy, Func<int, bool, int> read)
    {
        Shot = RexShotKind.None;
        MovementCommand = 0;
        SendPartner = Returning = RequestBurst = false;
        Submit = true;
        switch (Phase)
        {
            case RexPhase.Approach:
                if (Action == 2)
                {
                    Move();
                    if ((ushort)(cameraX + 128) >= (ushort)origin.X.Floor())
                    {
                        Action = 4;
                        DirectionOrExit = 0;
                        pose.Set(Scripts, 22, read);
                    }
                }
                else
                {
                    SendPartner = !alternate;
                    Returning = alternate;
                    Action = Step = 0;
                    Phase = RexPhase.Combat;
                }
                pose.Advance(0x3F0000, read);
                return false;
            case RexPhase.Combat:
                if (Flash != 0) Flash--;
                if (countdown >= 4)
                {
                    if (Action == 0) Patrol(read);
                    else Attack(correctedPlayerX, read);
                }
                return true;
            case RexPhase.Defeat:
                Defeat(alternate, transitionBusy);
                return false;
            default:
                Submit = false;
                return false;
        }
    }

    // $3C:CB47. The zero-result path alone checks the timeout. A
    // surviving hit establishes the protected receiver for later scans.
    public bool FinishPass(int countdown, bool hit, bool defeated, Func<int, bool, int> read)
    {
        if (Phase != RexPhase.Combat) return false;
        if (defeated || !hit && countdown == 2)
        {
            Phase = RexPhase.Defeat;
            Action = Step = DirectionOrExit = 0;
        }
        else if (hit) Flash = 60;
        if (countdown >= 4) pose.Advance(0x3F0000, read);
        return !hit && Phase == RexPhase.Combat;
    }

    private void Move()
    {
        origin += (Velocity, 0);
        // $3C:CD75 compares the old pose before $04:B94A consumes a tick.
        byte next = (byte)(pose.Flags & 0x30);
        if (next != marker && next != 0)
            MovementCommand = (next & 0x10) == 0 ? 0x32 : 0x33;
        marker = next;
    }

    private void Patrol(Func<int, bool, int> read)
    {
        if (Step == 0)
        {
            Step = 2;
            marker = 16;
            // The patrol writes only the high byte of the stored speed.
            speed = (speed & 255) - (DirectionOrExit != 0 ? 256 : 0);
            pose.Set(Scripts, DirectionOrExit != 0 ? 0 : 23, read);
            return;
        }
        Move();
        int x = (ushort)origin.X.Floor();
        if (DirectionOrExit == 0 ? x < 0xB20 : x >= 0xA80) return;
        DirectionOrExit ^= 1;
        Action = 2;
        Step = 0;
        attempted = false;
        pose.Set(Scripts, 3, read);
    }

    private void Attack(int playerX, Func<int, bool, int> read)
    {
        bool end = (pose.Flags & 128) != 0;
        switch (Step)
        {
            case 0:
            case 8:
            case 10:
                if (!attempted)
                {
                    if ((pose.Flags & 64) == 0) return;
                    attempted = true;
                    Shot = RexShotKind.Steering;
                }
                if (!end) return;
                attempted = false;
                if (Step == 0)
                {
                    // $3C:CC34 samples X after the solid correction.
                    if ((ushort)playerX < (ushort)origin.X.Floor())
                    {
                        Step = 2;
                        Counter = 120;
                        pose.Set(Scripts, 1, read);
                    }
                    else
                    {
                        Step = 10;
                        Counter = 4;
                    }
                }
                else if (Step == 8 || --Counter == 0)
                    Action = Step = 0;
                break;
            case 2 when end:
                Step = 4;
                attempted = false;
                pose.Set(Scripts, 2, read);
                break;
            case 4:
                if (--Counter == 0)
                {
                    attempted = false;
                    Step = 6;
                    pose.Set(Scripts, 24, read);
                }
                else if (attempted)
                {
                    if (end) attempted = false;
                }
                else if ((pose.Flags & 64) != 0)
                {
                    // The latch records an attempt, including a rejected
                    // allocation on a full hostile projectile list.
                    attempted = true;
                    Shot = RexShotKind.Horizontal;
                }
                break;
            case 6 when end:
                Step = 8;
                attempted = false;
                pose.Set(Scripts, 3, read);
                break;
        }
    }

    private void Defeat(bool alternate, bool transitionBusy)
    {
        if (DirectionOrExit == 0)
        {
            DirectionOrExit = 2;
            Counter = 120;
            return;
        }
        if (DirectionOrExit == 2)
        {
            if (--Counter != 0)
            {
                RequestBurst = (Counter & 7) == 0;
                Submit = (Counter & 1) == 0;
                return;
            }
            DirectionOrExit = 4;
        }
        Submit = false;
        if (DirectionOrExit == 4 && alternate)
        {
            DirectionOrExit = 6;
            return;
        }
        if (DirectionOrExit == 6 && transitionBusy) return;
        Phase = RexPhase.Released;
    }
}

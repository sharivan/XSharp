namespace XSharp.Bosses.X2;

/// <summary>$29:BCE6. The choice uses a signed vertical comparison and
/// only the low byte of the magnitude of the horizontal distance.</summary>
public sealed partial class X2FinalZeroControl
{
    public enum Attack { Choose, Shot = 2, Volley = 4, Carry = 6, Smash = 8, Defend = 10 }
    public Attack Action { get; private set; }
    public int Flash { get; private set; }
    public bool Rushing => Action is Attack.Carry or Attack.Smash && Step == 4;
    public int Receiver { get; private set; } = 26;
    private int wave;
    private bool damaged;

    public static byte Response(int row, int column)
    {
        if (row != 26) return CrystalSnailContact.Response(row, column);
        if ((uint)column >= CrystalSnailContact.ColumnCount) return 0;
        return column switch
        {
            1 or 2 or 3 or 23 or 25 or 26 or 29 => 1,
            14 or 35 => 2,
            4 => 16,
            36 => 7,
            37 => 127,
            _ => CrystalSnailContact.Reflect
        };
    }

    public bool ReceiveAppliedDamage(int amount, X2HunterAnimation bank)
    {
        if (State != Phase.Fight || amount <= 0) return false;
        damaged = true;
        Health = System.Math.Max(1, Health - amount);
        if (Health > 1)
        {
            // $29:C59F consumes the first countdown on the hit visit.
            Flash = 59;
            return false;
        }
        // $29:BD52 leaves one point for the controlled retreat.
        Right = false;
        Flash = 0;
        Cursor = bank.Select(12);
        Step = 0;
        Timer = 60;
        State = Phase.Shattered;
        return true;
    }

    // The overflow flag returned by $08:D79A requests the guard even
    // during a carry. Hits and ignored projectiles do not take this branch.
    public void Reflect(bool right)
    {
        if (State != Phase.Fight) return;
        Right = right;
        Begin(Attack.Defend);
    }

    public static Attack Choose(int dx, int dy)
    {
        if (dy >= 40) return Attack.Smash;
        return (System.Math.Abs(dx) & 255) switch
        {
            < 48 => Attack.Carry,
            < 96 => Attack.Shot,
            _ => Attack.Volley
        };
    }

    private void Begin(Attack next, int step = 0)
    {
        Action = next;
        Step = step;
    }

    private void AdvanceFight(Input input, X2HunterAnimation bank, ref Output output)
    {
        int dx = input.PlayerX - X;
        bool eventCell = (Cursor.Flags & 64) != 0;
        switch (Action)
        {
            case Attack.Choose:
                if (Step == 0)
                {
                    Step = 2;
                    Cursor = bank.Select(9);
                    Timer = 8;
                }
                if (input.Grounded && input.Shooting && (input.Clock & 31) == 0)
                {
                    Begin(Attack.Defend);
                    Right = dx >= 0;
                }
                else if (--Timer == 0)
                {
                    Begin(Choose(dx, Y - input.PlayerY));
                    if (Action == Attack.Smash && (System.Math.Abs(dx) & 255) < 32)
                    {
                        Step = 6;
                        Cursor = bank.Select(8);
                    }
                    Right = dx >= 0;
                }
                if (input.PlayerDead) Begin(Attack.Choose);
                break;
            case Attack.Shot:
                if (Step == 0)
                {
                    Right = dx >= 0;
                    Cursor = bank.Select(2);
                    Step = 2;
                    eventCell = (Cursor.Flags & 64) != 0;
                }
                if (Step == 2 && eventCell)
                {
                    output.Shot = 0;
                    Step = 4;
                }
                else if (Step == 4 && Cursor.Marker) Begin(Attack.Choose);
                break;
            case Attack.Volley:
                if (Step == 0)
                {
                    Right = dx >= 0;
                    Cursor = bank.Select(3);
                    Step = 2;
                    eventCell = (Cursor.Flags & 64) != 0;
                }
                if (Step < 8 && eventCell)
                {
                    output.Shot = Step == 6 ? 4 : 2;
                    output.Low = Step == 4;
                    Step += 2;
                }
                else if (Step == 8 && Cursor.Marker) Begin(Attack.Choose);
                break;
            case Attack.Carry:
            case Attack.Smash:
                if (Step == 0)
                {
                    Right = dx >= 0;
                    Horizontal = Right ? 0x380 : -0x380;
                    Upward = 0;
                    Cursor = bank.Select(4);
                    Step = 2;
                }
                else if (Step == 2)
                {
                    if (!eventCell && Cursor.Marker)
                    {
                        Step = 4;
                        Cursor = bank.Select(5);
                    }
                }
                else if (Step == 4)
                {
                    if (Action == Attack.Smash && (System.Math.Abs(dx) & 255) < 32)
                    {
                        Step = 6;
                        Cursor = bank.Select(8);
                    }
                    else
                    {
                        if (Action == Attack.Carry)
                            output.Grab = CanGrab(Right ? dx : -dx, input.PlayerY - Y);
                        Horizontal += Right ? 56 : -56;
                        int previousX = X256;
                        X256 += Horizontal;
                        output.CarryX = X;
                        var support = X2FlatTerrain.Resolve(X256, Y256, previousX, Y256, Upward,
                            Right ? 6 : -6, 0, 36, 22, 8, input.MaterialAt);
                        X256 = support.X256;
                        Y256 = support.Y256;
                        if (support.Wall || support.Ceiling)
                        {
                            if (Action == Attack.Carry)
                            {
                                output.Slam = true;
                                Begin(Attack.Choose);
                            }
                            else
                            {
                                Step = 6;
                                Cursor = bank.Select(8);
                            }
                        }
                    }
                }
                else if (Step == 6 && eventCell)
                {
                    Step = 8;
                    Timer = 1;
                    wave = 0;
                    output.Sound = 0x22;
                    output.Tremor = true;
                    output.ClearFloor = !Cleared;
                    Cleared = true;
                }
                else if (Step == 8 && --Timer == 0)
                {
                    if (++wave < 4)
                    {
                        output.Wave = 16 * wave;
                        Timer = 4;
                    }
                    else
                    {
                        Step = 10;
                        Timer = 30;
                    }
                }
                else if (Step == 10 && --Timer == 0) Begin(Attack.Choose);
                break;
            case Attack.Defend:
                if (Step == 0)
                {
                    Step = 2;
                    Cursor = bank.Select(12);
                    Timer = 32;
                }
                if (damaged || --Timer == 0) Begin(Attack.Choose);
                break;
        }
        damaged = false;
        Receiver = Action == Attack.Defend ? 0 : Flash == 0 ? 26 : 5;
        if (Flash != 0) Flash--;
        Cursor = bank.Advance(Cursor);
    }

    public static bool CanGrab(int forward, int dy) => forward is >= 13 and <= 47 && dy is >= -10 and <= 40;
}

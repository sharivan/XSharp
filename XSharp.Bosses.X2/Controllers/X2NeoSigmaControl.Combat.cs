using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

public sealed partial class X2NeoSigmaControl
{
    public int Receiver { get; private set; } = 27;
    public int Flash { get; private set; }
    private int shape;

    public static byte Response(int row, int column)
    {
        if (row != 27) return CrystalSnailContact.Response(row, column);
        if ((uint)column >= CrystalSnailContact.ColumnCount) return 0;
        return column switch
        {
            0 or 6 or 15 => 1,
            1 or 2 or 3 or 5 or 11 or 29 => 2,
            4 => 16,
            20 => 4,
            36 => 7,
            37 => 127,
            _ => CrystalSnailContact.Reflect
        };
    }

    private (int X, int Y, int Width, int Height) BoxAt(bool terrain) => (shape, terrain) switch
    {
        (10, false) => (0, 8, 11, 22),
        (10, true) => (0, 8, 17, 22),
        (20, false) => (-26, 4, 24, 26),
        (20, true) => (0, 8, 16, 22),
        (30, false) => (-30, -1, 21, 33),
        (40, false) => (0, 0, 16, 54),
        (40, true) => (0, 0, 8, 31),
        (_, true) => (2, 5, 16, 27),
        _ => (1, 6, 18, 26)
    };

    private Box Bounds(bool terrain)
    {
        var (x, y, rx, ry) = BoxAt(terrain);
        if (Right) x = -x;
        return new(x - rx, y - ry, 2 * rx, 2 * ry);
    }

    public Box Hitbox => Bounds(false);
    public Box TerrainBox => Bounds(true);

    public bool ReceiveAppliedDamage(int amount)
    {
        if (State != Phase.Fight || amount <= 0) return false;
        Health = System.Math.Max(0, Health - amount);
        if (Health == 0)
        {
            Flash = Charge = 0;
            State = Phase.Defeat;
            return true;
        }
        Receiver = 5;
        Flash = 60;
        return false;
    }

    public enum Attack { Choose, Rush = 2, Slash = 4, Beam = 6, Leap = 8, Fan = 10 }
    public Attack Action { get; private set; }
    public int Step { get; private set; }
    public int Signals { get; private set; }
    public bool Contact => Action is not (Attack.Rush or Attack.Slash);
    public int Charge { get; private set; }
    private int trail;

    // $2A:E1DF uses the unsigned HP byte and an asymmetric central band.
    public static Attack Choose(int x, int y, int hp, int draw)
    {
        int region = y >= 3456 ? 0 : x is < 3632 or >= 3792 ? 1 : 2;
        ReadOnlySpan<byte> thresholds = [12, 14, 16, 2, 6, 16, 2, 14, 16, 2, 4, 8, 2, 4, 12, 3, 7, 10];
        int at = 3 * region + (hp < 16 ? 9 : 0);
        int value = draw & 15;
        return value < thresholds[at] ? Attack.Rush :
            value < thresholds[at + 1] ? Attack.Leap :
            value < thresholds[at + 2] ? Attack.Fan : Attack.Beam;
    }

    public void Signal()
    {
        if (State == Phase.Fight) Signals++;
    }

    private void ResetAttack()
    {
        Action = Attack.Choose;
        Step = 0;
    }

    private static int Draw(Input input) => input.Random?.Invoke() ??
        throw new InvalidOperationException("Neo Sigma needs the shared X2 random source.");

    private void Begin(Input input, X2HunterAnimation bank, ref Output result)
    {
        Receiver = 27;
        Action = Choose(input.PlayerX, input.PlayerY, Health, Draw(input));
        Step = 2;
        switch (Action)
        {
            case Attack.Rush:
                Right = input.PlayerX >= X;
                Horizontal = Right ? 768 : -768;
                Upward = trail = 0;
                Cursor = bank.Select(4);
                shape = 10;
                result.Sound = 0x74;
                break;
            case Attack.Leap:
                Right = X >= 3712;
                Horizontal = Right ? 1024 : -1024;
                Upward = 896;
                Cursor = bank.Select(4);
                shape = 10;
                break;
            case Attack.Beam:
                Right = input.PlayerX >= X;
                Cursor = bank.Select(8);
                Receiver = Flash = shape = Charge = 0;
                break;
            case Attack.Fan:
                Right = input.PlayerX >= X;
                Cursor = bank.Select(16);
                shape = 0;
                break;
        }
    }

    private X2FlatTerrain.Contact Resolve(Input input, int previousX, int previousY)
    {
        var (dx, dy, rx, ry) = BoxAt(true);
        var contact = X2FlatTerrain.Resolve(X256, Y256, previousX, previousY, Upward,
            Right ? -dx : dx, dy, rx, ry, 0, input.MaterialAt);
        X256 = contact.X256;
        Y256 = contact.Y256;
        return contact;
    }

    private void Approach(Input input, X2HunterAnimation bank, ref Output result)
    {
        int previousX = X256;
        // $2A:E27F moves first. A speed overshoot is clamped only in storage.
        Horizontal += Horizontal < 0 ? -8 : 8;
        X256 += Horizontal;
        if ((input.Clock & 3) == 0)
        {
            result.Trail = trail;
            trail ^= 1;
        }
        Horizontal = System.Math.Clamp(Horizontal, -1536, 1536);
        if (System.Math.Abs(input.PlayerX - X) < 40)
        {
            result.Weapon = 0;
            Action = Attack.Slash;
            Cursor = bank.Select(5);
            shape = 20;
            Receiver = 0;
            result.Sound = 0x72;
        }
        else if (Resolve(input, previousX, Y256).Wall)
        {
            // Only +$03 is cleared. Redispatch the same rush without another random draw.
            Right = input.PlayerX >= X;
            Horizontal = Right ? 768 : -768;
            trail = 0;
            result.Sound = 0x74;
        }
    }

    private void Leap(Input input, X2HunterAnimation bank, ref Output result)
    {
        int previousX = X256, previousY = Y256;
        switch (Step)
        {
            case 2:
                Upward -= 28;
                X256 += Horizontal;
                Y256 -= Upward;
                var hit = Resolve(input, previousX, previousY);
                if (!hit.Wall && !hit.Floor && !hit.Ceiling) break;
                Cursor = bank.Select(7);
                Right = !Right;
                result.Sound = 0x12;
                Step = 4;
                break;
            case 4:
                Cursor = bank.Advance(Cursor);
                if (!Cursor.Marker) break;
                Horizontal = -Horizontal;
                Upward = 896;
                Cursor = bank.Select(4);
                Timer = 20;
                Step = 6;
                break;
            case 6:
                Upward -= 28;
                X256 += Horizontal;
                Y256 -= Upward;
                if (--Timer != 0) break;
                result.Projection = 6;
                Y256 -= 256 << 8;
                ReadOnlySpan<byte> waits = [60, 70, 90, 120, 80, 60, 100, 150];
                Timer = waits[Draw(input) & 7];
                result.Sound = 0x73;
                Step = 8;
                break;
            case 8:
                if (--Timer != 0) break;
                X256 = (input.PlayerX << 8) | (X256 & 255);
                Y256 = (3392 << 8) | (Y256 & 255);
                Horizontal = 0;
                Upward = -1152;
                shape = 40;
                // $2A:E623 pushes an entry at a side wall back inside the arena.
                var wall = Resolve(input, previousX, previousY);
                if (wall.Wall) X256 += (X256 < previousX ? 16 : -16) << 8;
                result.Projection = 8;
                Signals = 0;
                Y256 -= 256 << 8;
                result.Sound = 0x74;
                Step = 10;
                break;
            case 10:
                if (Signals != 2) break;
                Y256 = (3392 << 8) | (Y256 & 255);
                Cursor = bank.Select(10);
                Step = 12;
                break;
            case 12:
                Upward -= 64;
                Y256 -= Upward;
                if (!Resolve(input, previousX, previousY).Floor) break;
                Right = input.PlayerX >= X;
                Cursor = bank.Select(11);
                shape = 0;
                Step = 14;
                break;
            case 14:
                Cursor = bank.Advance(Cursor);
                if (Cursor.Marker) ResetAttack();
                break;
        }
    }

    private void Beam(Input input, X2HunterAnimation bank, ref Output result)
    {
        switch (Step)
        {
            case 2:
                if (++Charge == 31) Step = 4;
                break;
            case 4:
                Charge -= 2;
                if (Charge >= 0) break;
                Charge = 0;
                Right = input.PlayerX >= X;
                Receiver = 27;
                Step = 6;
                break;
            case 6:
                Cursor = bank.Advance(Cursor);
                if (Cursor.Flags == 0) break;
                shape = 30;
                Cursor = Cursor with { Flags = 0 };
                Step = 8;
                break;
            case 8:
                Cursor = bank.Advance(Cursor);
                if (Cursor.Marker)
                {
                    Timer = 16;
                    Step = 10;
                }
                else if (Cursor.Flags != 0)
                {
                    result.Sound = 0x2B;
                    result.Weapon = 2;
                }
                break;
            case 10:
                if (--Timer == 0) ResetAttack();
                break;
        }
    }

    private void Fan(X2HunterAnimation bank, ref Output result)
    {
        switch (Step)
        {
            case 2:
                Cursor = bank.Advance(Cursor);
                if (!Cursor.Marker) break;
                Signals = 0;
                result.Weapon = 4;
                result.Sound = 0x70;
                Step = 4;
                break;
            case 4:
                if (Signals != 5) break;
                Timer = 32;
                Step = 6;
                break;
            case 6:
                if (--Timer == 0) ResetAttack();
                break;
        }
    }

    private void AdvanceFight(Input input, X2HunterAnimation bank, ref Output result)
    {
        switch (Action)
        {
            case Attack.Rush:
                Approach(input, bank, ref result);
                break;
            case Attack.Slash:
                Cursor = bank.Advance(Cursor);
                if (Cursor.Marker) ResetAttack();
                break;
            case Attack.Leap:
                Leap(input, bank, ref result);
                break;
            case Attack.Beam:
                Beam(input, bank, ref result);
                break;
            case Attack.Fan:
                Fan(bank, ref result);
                break;
        }

        // $2A:E1BF repeats the table read while the substate is zero.
        if (Action == Attack.Choose) Begin(input, bank, ref result);
    }

    // The actor visits $2A:E644 after movement, including the initial draw.
    // A hit writes 60 before this visit decrements it for the first time.
    public void FinishScan()
    {
        if (Flash > 0 && --Flash == 0) Receiver = 27;
    }
}

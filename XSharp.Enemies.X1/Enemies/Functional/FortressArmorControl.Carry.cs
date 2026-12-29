using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

internal sealed partial class FortressArmorControl
{
    internal readonly record struct Request(Vector? Attachment = null, bool Grip = false,
        bool SetDown = false, bool Signal = false);

    public byte Queue { get; private set; }
    public byte Hold { get; private set; }
    public byte Delay { get; private set; }

    // The still, lift and carry are different from the Intro. On the
    // terminal marker the dispatcher selects another pose immediately.
    private readonly record struct Cell(byte Time, byte Image, byte Flags = 0);
    private static readonly Cell[] Lift =
        [new(8, 0), new(6, 9), new(6, 33, 64), new(6, 32, 66)];
    private static readonly Cell[] Carry =
    [
        new(6, 58, 68), new(6, 59, 72), new(1, 60, 90), new(5, 60, 74), new(6, 61, 72),
        new(6, 62, 68), new(6, 63, 72), new(1, 64, 106), new(5, 64, 74), new(6, 65, 200)
    ];
    private static readonly Cell[] Drop =
        [new(6, 32, 66), new(5, 33, 64), new(1, 33, 80), new(6, 32, 70), new(6, 9)];
    private static readonly Cell[] SignalWait =
        [new(2, 16), new(2, 0), new(2, 13), new(2, 14), new(2, 15), new(2, 14), new(2, 13)];
    private int frame;
    private byte flags;

    private void Select(Cell[] animation, int index = 0)
    {
        frame = index;
        var cell = animation[index];
        flags = cell.Flags;
        Combat.Pose(cell.Image, cell.Time);
    }

    private bool Tick(Cell[] animation, bool repeat = false)
    {
        if (--Combat.ImageTime != 0) return false;
        if (frame + 1 == animation.Length && !repeat) return true;
        Select(animation, (frame + 1) % animation.Length);
        return false;
    }

    // $83:EECE reads the low nibble of the animation flags, even on the
    // last carry step. Only the integer words are replaced on the player.
    private Request Attach(bool grip = false, bool setDown = false)
    {
        var offset = (flags & 15) switch
        {
            0 => new Vector(45, 9),
            2 => new Vector(41, 3),
            4 => new Vector(22, -4),
            6 => new Vector(46, 21),
            8 => new Vector(22, -5),
            _ => new Vector(22, -6)
        };
        var anchor = Combat.Position.RoundToFloor();
        return new(anchor + (Combat.Right ? offset.X : -offset.X, offset.Y), grip, setDown);
    }

    // $83:EC91..EE50. If X is already by the left wall the return to
    // the center starts without the pickup, carrying walk or drop.
    private Request AdvanceCarry(int playerX, Func<X1TerrainSample, byte> terrain, bool partnerDone)
    {
        var body = Combat;
        int x = body.Position.X.Floor();
        switch (body.Step)
        {
            case 0:
                if ((ushort)playerX < 2736)
                {
                    body.Step = 12;
                    body.Right = x < 2864;
                    body.Horizontal = body.Right ? 376 : -376;
                    body.BeginCarryWalk();
                    break;
                }
                body.Step = 2;
                body.Horizontal = playerX + 32 >= x ? 376 : -376;
                Delay = 120;
                body.Pose(0, 8);
                break;
            case 2:
                if (--Delay != 0) break;
                body.Step = 4;
                body.Right = playerX + 32 >= x;
                body.BeginCarryWalk();
                break;
            case 4:
                if (playerX + 32 - x is >= -8 and < 8)
                {
                    body.Right = false;
                    body.Step = Hold = 6;
                    Queue = 2;
                    Select(Lift);
                }
                else
                    body.CarryStep(terrain, walking: true);
                break;
            case 6:
                if (Tick(Lift))
                {
                    body.Step = 8;
                    body.Horizontal = -376;
                    Select(Carry);
                    return Attach();
                }
                if ((flags & 64) != 0) return Attach(grip: true);
                break;
            case 8:
                Tick(Carry, repeat: true);
                if ((ushort)x < 2768)
                {
                    body.Step = 10;
                    body.Right = false;
                    Select(Drop);
                }
                body.CarryStep(terrain, walking: false);
                return Attach();
            case 10:
                if (Tick(Drop))
                {
                    body.Step = 12;
                    body.Right = true;
                    body.Horizontal = 376;
                    body.BeginCarryWalk();
                    break;
                }
                if ((flags & 64) != 0) return Attach(setDown: flags == 80);
                break;
            case 12:
                if (System.Math.Abs(x - 2864) < 2)
                {
                    body.Position += (2864 - x, 0);
                    Delay = 60;
                    body.Right = false;
                    body.Step = 14;
                    Select(SignalWait);
                }
                // $83:EE20 runs even when the integer X was just snapped.
                body.CarryStep(terrain, walking: body.Step == 12);
                if (body.Step == 14) Tick(SignalWait, repeat: true);
                break;
            case 14:
                if (--Delay == 0) body.Step = 16;
                Tick(SignalWait, repeat: true);
                return new(Signal: body.Step == 16);
            case 16:
                Retired = partnerDone;
                break;
        }
        return default;
    }
}

using System.Buffers.Binary;
using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

public enum KurageilPhase { Approach, Fill, Tracking, Opening, Volley, Cooldown, Closing, Returning, Defeated }
public enum KurageilPort { None, UpperLeft, UpperRight, Bottom, LowerLeft, LowerRight }
public enum KurageilShot { None, Homing, Spiral, Returning }
public readonly record struct KurageilStep(KurageilShot Shot = KurageilShot.None, int Index = 0,
    byte Sound = 0, int? Patch = null, bool Started = false);

/// <summary>X3 $3C:B5FD. Positions are relative to the 512-pixel chamber, not the current camera.</summary>
[XSharp.Serialization.Serializable]
public sealed class VoltKurageilControl
{
    public const int Event = 0x4A, Script = 0x3FAD3A, LowerScript = 0x3FADD9, MissileScript = 0x3FAE56;
    private NativeSpriteAnimation animation = new();
    private int remaining;
    public KurageilPhase Phase { get; private set; }
    public KurageilPort Port { get; private set; }
    public int X { get; private set; } = 256;
    public const int Y = 280;
    public int Fill { get; private set; }
    public int Timer { get; private set; }
    public int Frame => animation.Frame;
    public bool Fighting => Phase is >= KurageilPhase.Tracking and < KurageilPhase.Defeated;

    // $3C:BE48 copies runs of VRAM words. Every close must undo the
    // corresponding open exactly, so the five ports can share the idle page.
    public static ushort[][] BackgroundPages(ReadOnlySpan<byte> page, ReadOnlySpan<byte> table)
    {
        var pages = new ushort[6][];
        pages[0] = new ushort[1024];
        for (int i = 0; i < 1024; i++)
            pages[0][i] = BinaryPrimitives.ReadUInt16LittleEndian(page[(i * 2)..]);
        for (int patch = 0; patch < 10; patch++)
        {
            var cells = (ushort[])pages[patch < 5 ? 0 : patch - 4].Clone();
            int p = BinaryPrimitives.ReadUInt16LittleEndian(table[(2 * patch)..]) - 0xC984;
            while (table[p] != 0)
            {
                int count = table[p++];
                int first = BinaryPrimitives.ReadUInt16LittleEndian(table[p..]) - 0x5800;
                if ((count & 1) != 0 || first < 0 || first + count / 2 > cells.Length)
                    throw new InvalidDataException("Invalid Kurageil port transfer.");
                p += 2;
                for (int j = 0; j < count / 2; j++, p += 2)
                    cells[first + j] = BinaryPrimitives.ReadUInt16LittleEndian(table[p..]);
            }
            if (patch < 5) pages[patch + 1] = cells;
            else if (!cells.AsSpan().SequenceEqual(pages[0]))
                throw new InvalidDataException("Kurageil closing transfer did not restore BG2.");
        }
        return pages;
    }

    public static int Damage(int column)
    {
        ReadOnlySpan<byte> row = [1,1,16,2,8,4,1,1,1,3,1,1,0,3,128,5,1,1,1,1,1,0,5,128,1,2,3,2,1,2,128,3,2,3,2,1,1,0];
        return (uint)column < row.Length ? row[column] : 0;
    }

    // $06:C95E. The ports follow the core while it moves between attacks.
    public Vector Position(KurageilPort port) => port switch
    {
        KurageilPort.UpperLeft => new(X - 37, Y - 19),
        KurageilPort.UpperRight => new(X + 37, Y - 19),
        KurageilPort.Bottom => new(X, Y + 74),
        KurageilPort.LowerLeft => new(X - 32, Y + 28),
        KurageilPort.LowerRight => new(X + 32, Y + 28),
        _ => new(X, Y)
    };

    // $3C:BC91 compares integer coordinates. Same height goes to the lower ports.
    public KurageilPort Choose(Vector player)
    {
        int dx = player.X.Floor() - X;
        if (player.Y.Floor() < Y) return dx < 0 ? KurageilPort.UpperLeft : KurageilPort.UpperRight;
        if (System.Math.Abs(dx) < 64) return KurageilPort.Bottom;
        return dx < 0 ? KurageilPort.LowerLeft : KurageilPort.LowerRight;
    }

    public void Defeat()
    {
        Phase = KurageilPhase.Defeated;
        Port = KurageilPort.None;
    }

    public KurageilStep Advance(Vector player, Func<int, bool, int> read, bool returned = false)
    {
        bool bottom = Port == KurageilPort.Bottom;
        bool lower = Port is KurageilPort.LowerLeft or KurageilPort.LowerRight;
        bool end = (animation.Flags & 0x80) != 0;
        switch (Phase)
        {
            case KurageilPhase.Approach:
                // $3C:B708 waits until the forced walk crosses $11F8.
                if (player.X.Floor() > 248) { Phase = KurageilPhase.Fill; Timer = 2; }
                break;
            case KurageilPhase.Fill:
                if (--Timer != 0) break;
                Timer = 2;
                if (Fill < 32) { Fill++; return new(Sound: 0x15); }
                Phase = KurageilPhase.Tracking;
                Timer = 30;
                return new(Started: true);
            case KurageilPhase.Tracking:
                if (--Timer != 0)
                {
                    // $3C:BDEF holds the horizontal axis in both vertical aim sectors.
                    int angle = BlastHornetControl.Aim(new(X, Y), player);
                    if (angle is not (0 or 16)) X = System.Math.Clamp(X + (angle < 16 ? 1 : -1), 160, 368);
                    break;
                }
                Port = Choose(player);
                lower = Port >= KurageilPort.LowerLeft;
                bottom = Port == KurageilPort.Bottom;
                Phase = KurageilPhase.Opening;
                animation.Set(lower ? LowerScript : Script, lower ? 0 : bottom ? 4 : 1, read);
                return new(Patch: bottom ? 4 : (int)Port - (lower ? 2 : 1));
            case KurageilPhase.Opening:
                if (!end)
                {
                    bool launch = lower && animation.Flags == 1;
                    animation.Advance(0x3F0000, read);
                    if (launch) return new(KurageilShot.Returning);
                    break;
                }
                if (lower) { Phase = KurageilPhase.Returning; break; }
                animation.Set(Script, bottom ? 5 : 2, read);
                Phase = KurageilPhase.Volley;
                Timer = bottom ? 16 : 48;
                if (bottom) remaining = 6;
                else return new(KurageilShot.Spiral, Sound: 0x38);
                break;
            case KurageilPhase.Volley:
                if (--Timer != 0) break;
                if (!bottom) { Phase = KurageilPhase.Cooldown; Timer = 112; break; }
                Timer = 32;
                if (--remaining == 0) { Phase = KurageilPhase.Cooldown; Timer = 81; }
                return new(KurageilShot.Homing, remaining, 0x50);
            case KurageilPhase.Cooldown:
                if (--Timer != 0) break;
                animation.Set(Script, bottom ? 8 : 7, read);
                Phase = KurageilPhase.Closing;
                break;
            case KurageilPhase.Closing:
                if (!end) { animation.Advance(0x3F0000, read); break; }
                return Close();
            case KurageilPhase.Returning:
                if (returned) return Close();
                break;
        }
        return default;

        KurageilStep Close()
        {
            int patch = (int)Port + (lower ? 3 : bottom ? 6 : 4);
            Port = KurageilPort.None;
            Phase = KurageilPhase.Tracking;
            Timer = 112;
            return new(Patch: patch);
        }
    }
}

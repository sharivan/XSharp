using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

public static class ViolenRoom
{
    internal const string Body = "X2.Violen";
    internal const string Flail = "X2.Violen.Flail";
    internal const string Shot = "X2.Violen.Shot";
    internal const string Sequence = "Original";

    public static void Precache(BaseEngine engine)
    {
        const string body = "Objects/X2/Violen.bin", volley = "Objects/X2/ViolenVolley.bin";
        if (engine.AssetExistsForPrecache(body))
            engine.PrecacheObjectBank(body, [Body, Flail], 226, 27, 0, 0, 80, 2);
        if (engine.AssetExistsForPrecache(volley))
            engine.PrecacheObjectBank(volley, [Shot, "X2.Violen.Shot.Alternate"], 5, 8, 0, 0, 16, 2);
    }

    // $2A:A800 selects the stage 09 commands at $04:E90C..E9C8.
    // Coordinates below are the authored map cells relative to this room.
    // Resolve each map through the loaded package so graphics and solidity
    // always change together. The hidden command restores the room art.
    public static void Edit(BaseEngine engine, Vector room, int command)
    {
        if ((uint)command >= 9) throw new ArgumentOutOfRangeException(nameof(command));
        int state = command % 3;
        switch (command / 3)
        {
            case 0:
                Change(8, 6, 0);
                Change(2, 7, 0x53);
                break;
            case 1:
                Change(4, 4, 0x28);
                Change(12, 5, 0x4F);
                break;
            case 2:
                Change(4, 3, 0x4F);
                Change(6, 8, 0xC1);
                Change(12, 6, 0x4F);
                break;
        }

        void Change(int column, int row, int background)
        {
            int id = state switch { 0 => 0x10E, 1 => background, _ => 0x10D };
            var map = engine.ResolveLevelMap("ForegroundTilemap", id);
            engine.World.ForegroundLayout.SetMapLocal(room + (column * 16, row * 16), map);
        }
    }

    // The links use a tree of rounded half-sums. A single interpolation
    // changes some intermediate pixels and can swap adjacent link positions.
    public static Vector Link(Vector body, Vector weapon, int index)
    {
        if ((uint)index >= 7) throw new ArgumentOutOfRangeException(nameof(index));
        int Axis(int a, int b)
        {
            static int Half(int x, int y) => ((x + y) & 65535) >> 1;
            int middle = Half(a, b);
            int near = Half(a, middle);
            int far = Half(middle, b);
            return index switch
            {
                0 => Half(a, near), 1 => near, 2 => Half(near, middle),
                3 => middle, 4 => Half(middle, far), 5 => far, _ => Half(far, b)
            };
        }
        return (Axis(body.X.Floor(), weapon.X.Floor()), Axis(body.Y.Floor() - 12, weapon.Y.Floor()));
    }

    public static byte Response(int receiver, int column)
    {
        if ((uint)column >= 38) return 0;
        if (receiver != 0x1F) return WireSpongeContact.Response(receiver, column);
        return column switch
        {
            0 or 1 or 2 or 6 or 15 or 29 => 1,
            3 or 4 or 8 => 2,
            17 => 4,
            _ => 0x80
        };
    }
}

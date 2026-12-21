using XSharp.Enemies.Common.Native;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

[XSharp.Serialization.Serializable]
internal sealed class X3RideArmorShotControl
{
    private int ticks, delay, seek;
    internal byte TargetSector { get; private set; }
    internal int Sector { get; private set; }
    internal Vector Velocity { get; private set; }
    internal bool Hawk { get; private set; }

    internal static bool CanFire(int active) => active < 6;
    internal static int Offset(bool hawk, int index) => hawk
        ? index == 1 ? 6 : 48
        : index == 1 ? 2 : 28;

    internal Vector Launch(RideArmorModels model, int index, int sign, byte initialAim = 0)
    {
        Hawk = model == RideArmorModels.Hawk;
        Sector = sign > 0 ? 4 : 12;
        Velocity = (sign * (Hawk ? 6 : 4), 0);
        ticks = 0;
        TargetSector = initialAim;
        delay = 16;
        // $01:C9AC stores $012C, but $01:CA00 tests and decrements only the low byte.
        seek = 0x2C;
        return (sign * Offset(Hawk, index), Hawk ? 2 : -2);
    }

    // Only the even directions of $06:E18E are indexed by these rockets.
    internal static (int X, int Y) Components(int sector)
    {
        static int Sin(int n) => (n & 7) switch
        {
            0 => 0, 1 or 7 => 228, 2 or 6 => 361, 3 or 5 => 457, _ => 512
        } * ((n & 8) == 0 ? 1 : -1);
        return (Sin(sector), Sin(sector - 4));
    }

    // $01:CAE0 builds the candidate list in enemy slot order. $01:CB4C
    // seeds both distances with $7FFF and BMI skips the replacement on
    // smaller deltas. In map coordinates this retains candidate zero.
    internal static int SlotOrder(int address, int index) =>
        address == 0 ? 0x10000 + index :
        address is >= 0x0D18 and < 0x10D8 && (address - 0x0D18) % 64 == 0 ? address : int.MaxValue;

    // $02:D636 compares integer coordinates with a 32-pixel margin.
    internal static bool InView(Vector origin, Vector camera, int width, int height)
    {
        int x = origin.X.Floor() - camera.X.Floor();
        int y = origin.Y.Floor() - camera.Y.Floor();
        return x >= -32 && x < width + 32 && y >= -32 && y < height + 32;
    }

    internal bool NeedsTarget => !Hawk && delay == 0 && seek > 1 && ((ticks + 1) & 15) == 0;

    internal void Step(bool wet, Vector position, Vector? target)
    {
        if (Hawk) return;
        ticks = (ticks + 1) & 255;
        if (seek > 0) seek--;
        if (delay > 0)
        {
            delay--;
            return;
        }
        if (wet)
        {
            if (seek > 0 && (ticks & 15) == 0)
            {
                if (!target.HasValue) return;
                TargetSector = (byte)(NativeAim32.SelectX1((ushort)position.X.Floor(), (ushort)position.Y.Floor(),
                    (ushort)target.Value.X.Floor(), (ushort)target.Value.Y.Floor()) >> 1);
            }
            if ((ticks & 3) != 0) return;
            // $01:CA43 uses the sign flag of an 8-bit CMP, then masks the new heading.
            Sector = (Sector - System.Math.Sign(unchecked((sbyte)(Sector - TargetSector)))) & 15;
        }
        else
        {
            if ((ticks & 7) != 0 || Sector == 8) return;
            Sector = (Sector + (Velocity.X < 0 ? -1 : 1)) & 15;
        }
        var (x, y) = Components(Sector);
        Velocity = (FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    }
}

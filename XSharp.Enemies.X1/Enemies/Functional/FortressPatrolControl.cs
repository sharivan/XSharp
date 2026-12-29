using XSharp.Enemies.Common.Native;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

// $88:D9B4..DAD1. The first two phases never probe the terrain. Once
// accelerated, the patrol test reads Y after the terrain correction.
[XSharp.Serialization.Serializable]
internal sealed class FortressPatrolControl
{
    internal enum Step : byte { Opening = 2, Vertical = 4, Accelerated = 6, Patrol = 8 }
    internal Step Phase { get; private set; }
    internal Vector Origin { get; private set; }
    internal bool Right { get; private set; }
    internal short Horizontal { get; private set; }
    internal short Upward { get; private set; }
    internal Vector Velocity => (FixedSingle.FromSubpixels(Horizontal), FixedSingle.FromSubpixels(-Upward));

    private int initialY;
    private byte horizontalDecrement, gravity, below, side, airborne;
    private byte cell, remaining;
    private NativeSpriteAnimation script = new();

    // The existing $2C sheet contains all of these cells. The opening
    // script has two timed cells before its marker. The descent loops
    // independently, and selectors 3 and 4 reuse the reviewed $2C data.
    internal byte Image => Phase switch
    {
        Step.Opening => cell == 0 ? (byte)9 : (byte)17,
        Step.Vertical => (byte)(13 + cell),
        _ => script.Frame
    };
    internal byte Remaining => Phase is Step.Opening or Step.Vertical ? remaining : script.Remaining;
    internal ushort Cursor => Phase switch
    {
        Step.Opening => (ushort)(0xB99C + 3 * cell),
        Step.Vertical => (ushort)(0xB98C + 3 * cell),
        _ => script.ScriptAddress
    };
    internal byte Flags => Phase switch
    {
        Step.Opening => 0,
        Step.Vertical => cell == 2 ? (byte)128 : (byte)0,
        _ => script.Flags
    };

    internal void Initialize(Vector origin, bool right, byte retainedDecrement)
    {
        Origin = origin;
        initialY = origin.Y.Floor();
        Right = right;
        horizontalDecrement = retainedDecrement;
        Horizontal = Upward = 0;
        below = side = airborne = gravity = cell = 0;
        Phase = Step.Opening;
        remaining = 16;
    }

    internal void Advance(Func<X1TerrainSample, byte> sample)
    {
        switch (Phase)
        {
            case Step.Opening:
                if (--remaining != 0)
                    break;
                if (cell == 0)
                {
                    cell = 1;
                    remaining = 16;
                    break;
                }
                // $88:D9EA changes the integer coordinate only. Vertical
                // speed is installed here but integrated on the next call.
                Origin += (Right ? 4 : -4, 0);
                Upward = -192;
                Phase = Step.Vertical;
                cell = 0;
                remaining = 7;
                break;

            case Step.Vertical:
                Origin += (0, FixedSingle.FromSubpixels(-Upward));
                if (--remaining == 0)
                {
                    remaining = 7;
                    cell = (byte)((cell + 1) % 3);
                }
                if (Distance < 128)
                    break;
                Horizontal = Right ? (short)256 : (short)-256;
                gravity = 64;
                Phase = Step.Accelerated;
                script.Set(MadPeckerData.AnimationTable, 3, MadPeckerData.Read);
                break;

            case Step.Accelerated:
                Horizontal = unchecked((short)(Horizontal - horizontalDecrement));
                Upward = unchecked((short)(Upward - gravity));
                byte contact = Move(Velocity, new(0, 0, 6, 6, 0), sample);
                if (Distance >= 192 && (contact & 4) != 0)
                {
                    Phase = Step.Patrol;
                    Face(Right);
                    script.Set(MadPeckerData.AnimationTable, 4, MadPeckerData.Read);
                }
                break;

            case Step.Patrol:
                byte wall = Move((FixedSingle.FromSubpixels(Horizontal), 0), new(0, 0, 7, 6, 0), sample);
                if ((wall & 2) != 0)
                    Face(true);
                else if ((wall & 1) != 0)
                    Face(false);
                break;
        }
    }

    private ushort Distance => unchecked((ushort)(Origin.Y.Floor() - initialY));

    private void Face(bool right)
    {
        Right = right;
        Horizontal = right ? (short)192 : (short)-192;
    }

    private byte Move(Vector displacement, X1TerrainCollider box, Func<X1TerrainSample, byte> sample)
    {
        var result = X1EnemyTerrain.Resolve(Origin + displacement, unchecked((ushort)Origin.X.Floor()),
            unchecked((ushort)Origin.Y.Floor()), Upward, gravity, airborne, Right, box, sample, below, side);
        Origin = result.Origin;
        below = result.Below;
        side = result.Side;
        gravity = result.Gravity;
        airborne = result.Airborne;
        script.Advance(0xAF0000, MadPeckerData.Read);
        return result.Contact;
    }
}

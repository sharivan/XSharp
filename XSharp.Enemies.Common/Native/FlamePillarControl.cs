using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.Common.Native;

public enum FlamePillarPhase
{
    Waiting, Rising, Returning
}

public readonly record struct FlamePillarStep(byte? SoundCommand, byte? TerrainPatch,
    bool ResetAnimation, bool AdvanceAnimation);

/// <summary>X1 USA $87:BDB5..BEF2 movement and sound gate, independent of graphics,
/// audio and map mutation. Warning/debris effects and native culling are host services.</summary>
[XSharp.Serialization.Serializable]
public sealed class FlamePillarControl
{
    public FlamePillarPhase Phase
    {
        get; private set;
    }
    public Vector Origin
    {
        get; private set;
    }
    public FixedSingle BaseY
    {
        get; private set;
    }
    public short UpwardSpeed
    {
        get; private set;
    }
    public byte Wait
    {
        get; private set;
    }
    public byte TerrainPause
    {
        get; private set;
    }
    public byte NextTerrainPatch
    {
        get; private set;
    }

    /// <summary>The original events use Y=$03A5 and the hidden base is $0423.
    /// Express the same 126-pixel displacement relative to the placed event for custom levels.</summary>
    public void Initialize(Vector eventOrigin, FixedSingle emergenceDepth)
    {
        BaseY = eventOrigin.Y + emergenceDepth;
        Origin = (eventOrigin.X, BaseY);
        Phase = FlamePillarPhase.Waiting;
        Wait = 48;
        UpwardSpeed = 0;
        TerrainPause = NextTerrainPatch = 0;
    }

    // $87:BE14 checks the remaining wait after decrement, also on repeat cycles.
    public byte WarningSelector => Phase == FlamePillarPhase.Waiting ? (byte)(Wait switch
    {
        19 => 8,
        18 => 6,
        16 => 4,
        7 => 7,
        _ => 0
    }) : (byte)0;

    public FlamePillarStep Step(Func<Vector, byte> collisionAt)
    {
        ArgumentNullException.ThrowIfNull(collisionAt);
        if (Phase == FlamePillarPhase.Waiting)
        {
            if (--Wait != 0)
                return default;
            Phase = FlamePillarPhase.Rising;
            UpwardSpeed = 0x100;
            return new(0x3F, null, true, false); // $87:BDF8: before the first movement update.
        }

        byte? patch = null;
        if (Phase == FlamePillarPhase.Rising)
        {
            bool checkHeight = true;
            if (TerrainPause != 0)
            {
                if (--TerrainPause == 0)
                    patch = NextTerrainPatch++;
                else
                    checkHeight = false;
            }
            else
            {
                if (UpwardSpeed != 0x200)
                    UpwardSpeed = unchecked((short) (UpwardSpeed + 0x80));
                Origin += (0, -FixedSingle.FromSubpixels(UpwardSpeed));
                // $8490A4 uses signed offsets $29=0, $2A=$DB (-37).
                byte collision = collisionAt(Origin + (0, -37));
                if (collision is not (0 or 0x3F or 0x3E or 0x33))
                {
                    if (NextTerrainPatch == 0)
                    {
                        TerrainPause = 2;
                        checkHeight = false;
                    }
                    else
                        patch = NextTerrainPatch++;
                }
            }
            if (checkHeight && unchecked((ushort) (BaseY.Floor() - Origin.Y.Floor())) >= 128)
            {
                UpwardSpeed = -0x200;
                Phase = FlamePillarPhase.Returning;
            }
        }
        else
        {
            Origin += (0, -FixedSingle.FromSubpixels(UpwardSpeed));
            // The unsigned subtraction wraps after descending below the base. Testing a
            // signed distance here would leave the pillar returning forever ($87:BED6).
            if (unchecked((ushort) (BaseY.Floor() - Origin.Y.Floor())) >= 128)
            {
                // $87:BEE2 restores only the integer Y word. The fraction at $07
                // survives into the next rise, and $1C is overwritten on emergence.
                Origin += (0, BaseY.Floor() - Origin.Y.Floor());
                Phase = FlamePillarPhase.Waiting;
                Wait = 90;
            }
        }
        return new(null, patch, false, true);
    }
}

using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X3.BlizzardBuffaloControl.Phase;

namespace XSharp.Bosses.X3;

/// <summary>Small effects $1C/00 (attached helper) and $10, state $10 (rising trail).</summary>
[XSharp.Serialization.Serializable]
public sealed class BlizzardMovementControl
{
    public bool Active { get; private set; }
    public bool Visible { get; private set; }
    public bool IsHelper { get; private set; }
    public int Age { get; private set; }
    public Direction Facing { get; private set; }
    public Vector Origin { get; private set; }
    public Vector Velocity => IsHelper ? default : new Vector(0, FixedSingle.FromSubpixels(-192));
    public int Group => IsHelper ? 0x62 : 0x17;
    public int Selector => IsHelper ? 2 : 0;

    // $3F:B5E1 and $3F:A98E. Both clocks below expose the post-dispatch pose.
    public int Frame => IsHelper ? 8 + Age / 2 : Age switch
    {
        < 6 => 3, < 11 => 4, < 16 => 5, < 19 => 6, < 22 => 7, _ => 31
    };

    public void InitializeHelper()
    {
        Active = IsHelper = true;
        Visible = false;
        Age = 0;
        Facing = Direction.LEFT;
        Origin = default;
    }

    /// <summary>Use the already offset point captured by the body's movement routine.</summary>
    public void InitializeTrail(Vector trailOrigin)
    {
        Active = true;
        Visible = IsHelper = false;
        Age = 0;
        Facing = Direction.LEFT;
        Origin = trailOrigin.RoundToFloor();
    }

    // Owner $3D bit 1 remains set throughout the pause at a charge wall
    // and the short impact hold after a carry. A hidden helper keeps its slot.
    private static bool HelperEnabled(Phase state) => state is
        Phase.Entering or Phase.Charging or Phase.ChargePause or
        Phase.GrabRun or Phase.Carrying or Phase.ReleasedRun or Phase.Slam;

    public void Advance(Vector camera, Phase ownerPhase = Phase.Finished,
        Vector ownerOrigin = default, Direction ownerFacing = Direction.LEFT)
    {
        if (!Active) return;
        Visible = false;
        if (IsHelper)
        {
            // $01:CFC2..D024. Reset the loop when its activation latch drops.
            if (ownerPhase is Phase.Defeated or Phase.Finished)
            {
                Active = false;
                return;
            }
            if (!HelperEnabled(ownerPhase))
            {
                Age = 0;
                return;
            }
            Facing = ownerFacing;
            Origin = ownerOrigin.RoundToFloor() + (Facing == Direction.RIGHT ? -26 : 26, -4);
            Age = (Age + 1) % 6;
        }
        else
        {
            // $02:F35B checks the previous terminal marker. The update
            // reaching it still advances position and submits the final frame.
            if (Age == 24)
            {
                Active = false;
                return;
            }
            Age++;
            Origin += Velocity;
        }

        // $02:D636 culls submissions without killing an offscreen effect.
        Visible = unchecked((ushort)(Origin.X.Floor() - camera.X.Floor() + 32)) < 320 &&
            unchecked((ushort)(Origin.Y.Floor() - camera.Y.Floor() + 32)) < 288;
    }

    /// <summary>$02:D859 scans the 40 small-effect slots in ascending order.</summary>
    public static int FirstFreeSlot(ulong used)
    {
        for (int slot = 0; slot < BlizzardFragmentControl.SlotCount; slot++)
            if ((used & (1UL << slot)) == 0)
                return slot;
        return -1;
    }
}

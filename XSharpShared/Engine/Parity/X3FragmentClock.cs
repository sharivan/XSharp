using XSharp.Gameplay;
using XSharp.Gameplay.X2;

namespace XSharp.Engine.Parity;

/// <summary>State sampled before the transfer to $D6F8 or $D928.</summary>
internal readonly record struct X3FragmentState(byte Active, byte Age, ushort Y, ushort Limit, short Vy, byte Count);

/// <summary>
/// X3 $02:FD23 and $02:FD2B after creation. Include calls and the final
/// jump, excluding lifetime, motion, animation, flicker and slot release.
/// </summary>
internal readonly record struct X3FragmentClock(ushort Page, bool Checked, byte Family, byte Flags,
    ushort X, ushort CameraX, ushort CameraY, byte Gravity)
{
    public (X3FragmentState State, bool Moves) Advance(X3FragmentState before, out int clocks)
    {
        if (Checked && (Flags & 0x40) != 0)
        {
            clocks = 150;
            return (RemoveIce(before), false);
        }

        int penalty = (Page & 255) == 0 ? 0 : 6;
        clocks = (Checked ? 54 : 0) + 64 + penalty;
        // $FD95 uses only the low acceleration byte. It tests the high
        // speed byte for sign before examining the complete word.
        short vy = before.Vy;
        byte active = before.Active;
        if (Gravity != 0 && vy > 0)
            clocks += 126 + 3 * penalty;
        else
        {
            clocks += Gravity == 0 ? 46 + penalty : vy < 0 ? 86 + 2 * penalty : 120 + 3 * penalty;
            if (Family == 0x37)
                clocks += 62 + penalty;
            else
            {
                active |= 0x40;
                clocks += 110 + 2 * penalty;
            }
        }

        ushort y = before.Y, limit = before.Limit;
        if (X2CrystalHunterFragmentControl.TryApplyVerticalLimit(limit, ref y, ref vy))
        {
            limit = 0;
            clocks += 298 + 6 * penalty;
        }
        else clocks += limit == 0 ? 76 + penalty : 124 + 2 * penalty;

        // $D58A sees the corrected height before $D6F8 applies gravity.
        clocks += 122 + penalty;
        var next = new X3FragmentState(active, unchecked((byte)(before.Age + 1)), y, limit, vy, before.Count);
        if (X3ActorWindow.Contains(X, CameraX, 256, 64) && X3ActorWindow.Contains(y, CameraY, 224, 64))
        {
            clocks += 146;
            return (next, true);
        }

        clocks += (Family == 0x37 ? 150 : 110) + penalty;
        return (Family == 0x37 ? RemoveIce(next) : next, false);
    }

    private static X3FragmentState RemoveIce(X3FragmentState state) =>
        state with { Count = unchecked((byte)(state.Count - 1)) };
}

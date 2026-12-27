using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

public readonly record struct X2DashBusterWork(int HandlerMasterCycles, X2Cx4SpriteRecord Sprite);

/// <summary>
/// Optional $00:F977 / $01:884B handler for a single right-facing dash
/// buster. The pool scan and jump are charged by X2MainActorWorkPlanner.
/// The live buster control owns movement, animation and culling.
/// </summary>
[Serializable]
public sealed class X2DashBusterTask
{
    private X2BusterControl control = new();
    private SnesObjectSlot slot;
    public int XRaw => (control.Origin.X.RawValue >> 8) & 0xFFFFFF;
    public int YRaw => (control.Origin.Y.RawValue >> 8) & 0xFFFFFF;
    public byte Flags11 { get; private set; }
    public X2BusterState State => control.OriginalState;

    public X2DashBusterTask(byte fractionX, byte fractionY)
    {
        slot = new(0x10D8, fractionX, fractionY);
    }

    /// <summary>Use the post-$9428 player and the camera before $CF26.</summary>
    public X2DashBusterWork Visit(X2PlayerDispatchWork work, ushort cameraX, ushort cameraY)
    {
        var player = work.Player;
        if (player.Shot.Active35 != 1)
            throw new NotSupportedException("Expected one active X2 dash shot.");
        var position = new Vector(FixedSingle.FromRawValue(unchecked(player.Motion.XRaw << 8)),
            FixedSingle.FromRawValue(unchecked(player.Motion.YRaw << 8)));
        int clocks = 136; // $884B..8850 including JSR (table,X) and RTL.
        if (work.FiredPose is byte pose)
        {
            if (control.Alive || pose is not (2 or 4 or 6) || (player.Flags11 & 0x40) == 0)
                throw new NotSupportedException("Expected the right-facing rising gun pose in a vacant slot.");
            // $88CD writes only integer +5 and +8. The two old fractions
            // are still in the vacant record, independently of the player.
            var origin = X2BusterControl.GunOrigin(position, pose, true);
            Flags11 = (byte) ((player.Flags11 & 0x70) | 4);
            control.Initialize(6, pose, true, slot.ApplyFractions(origin));
            clocks += 646 + 1090 + 1178; // $885B plus $88CD and $C690.
        }
        else
        {
            if (!control.CanDamage || State.Routine != 2)
                throw new NotSupportedException("Expected a live X2 dash buster in flight.");
            // $888B plus $D919. $C673 decrements the old countdown and
            // loads the next entry only on expiry, following signed loops.
            clocks += 274 + 1152 + (State.AnimationRemaining != 1 ? 232 :
                806 + ((State.AnimationFlags & 128) != 0 ? 108 : 0));
            control.Step(position, cameraX, cameraY);
        }
        if (!control.Alive || unchecked((ushort) ((XRaw >> 8) - cameraX + 32)) >= 320 ||
            unchecked((ushort) ((YRaw >> 8) - cameraY + 16)) >= 256)
            throw new NotSupportedException("The X2 shot left the visible sprite range.");
        clocks += 842; // $D859 priority zero.
        return new(X2MainActorWorkPlanner.LongHandler(clocks),
            new(8, State.AnimationFrame, (byte) (Flags11 & 0xC0), (ushort) (YRaw >> 8)));
    }
}

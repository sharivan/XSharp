using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

public readonly record struct X2WallKickDustRequest(Vector Origin, bool FacingRight);

/// <summary>X2 USA D673 probe selection followed by C375 on the next wall-kick update.</summary>
[Serializable]
public sealed class X2WallKickDustControl
{
    private int pendingSide, pendingHeight;

    public X2WallKickDustRequest? Step(int wallJumpAge, Vector playerOrigin, bool freeSlot, Func<int, int, byte> tile)
    {
        if (wallJumpAge == 0)
        {
            pendingSide = 0;
            return null;
        }
        if (wallJumpAge == 1)
        {
            pendingSide = 0;
            // The native routine tests the right wall first. The three probes
            // use normal collision definition A153; the effect has separate Y offsets.
            foreach (int side in new[] { 1, -1 })
                for (int probe = 0; probe < 3; probe++)
                {
                    int dy = probe == 0 ? 8 : probe == 1 ? -1 : -18;
                    int type = tile((playerOrigin.X.Floor() + side * 14) & 65535,
                        (playerOrigin.Y.Floor() + dy) & 65535) & 63;
                    if (type < 51)
                        continue;
                    if (type == 54)
                        break; // Unclimbable: reject this side, not just this sample.
                    pendingSide = side;
                    pendingHeight = probe == 0 ? 18 : probe == 1 ? 0 : -16;
                    return null;
                }
            return null;
        }
        if (wallJumpAge != 2 || pendingSide == 0)
            return null;
        int selectedSide = pendingSide;
        pendingSide = 0;
        if (!freeSlot)
            return null; // The original drops the request without retrying or drawing RNG.
        return new(new Vector(playerOrigin.X.Floor() + selectedSide * 14,
            playerOrigin.Y.Floor() + pendingHeight), selectedSide > 0);
    }
}

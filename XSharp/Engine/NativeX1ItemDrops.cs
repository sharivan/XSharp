using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    /// <summary>Execute a reviewed X1 drop row, including its RNG draw before item allocation.</summary>
    public void DropOriginalX1Item(Vector origin, byte argument)
    {
        // Validate the supported source row before changing runtime state.
        _ = X1ItemDrops.GetWeights(argument);
        var kind = X1ItemDrops.Select(argument, unchecked((byte) RNG.NextValue()));
        if (kind == X1ItemDropKind.None || Entities.Count >= Consts.MAX_ENTITIES - 1)
            return;

        switch (kind)
        {
            case X1ItemDropKind.SmallHealth:
                DropSmallHealthRecover(origin, Consts.ITEM_DURATION_FRAMES);
                break;
            case X1ItemDropKind.BigHealth:
                DropBigHealthRecover(origin, Consts.ITEM_DURATION_FRAMES);
                break;
            case X1ItemDropKind.SmallAmmo:
                DropSmallAmmoRecover(origin, Consts.ITEM_DURATION_FRAMES);
                break;
            case X1ItemDropKind.BigAmmo:
                DropBigAmmoRecover(origin, Consts.ITEM_DURATION_FRAMES);
                break;
            case X1ItemDropKind.Life:
                DropLifeUp(origin, Consts.ITEM_DURATION_FRAMES);
                break;
        }
    }
}

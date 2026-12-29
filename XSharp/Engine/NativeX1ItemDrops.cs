using XSharp.Gameplay.X1;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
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

        // $84:A3F7 asks the same item bank for a life. It retains
        // the slot fractions without switching to the recovery controller.
        bool life = kind == X1ItemDropKind.Life;
        var slots = UseOriginalObjectSlots && UpdatePlayerPhysicsBeforeActors &&
            (!life || CurrentGame == XSharp.Engine.Content.OriginalGame.X1)
            ? SnesObjectPoolController.GetOrCreate(this, 0x1628, 48, 16) : null;
        if (slots is { Pool.HasFree: false })
            return;
        Item drop = kind switch
        {
            X1ItemDropKind.Life => DropLifeUp(origin, Consts.ITEM_DURATION_FRAMES),
            X1ItemDropKind.SmallHealth => SpawnUnreservedHealth<SmallHealthRecover>(origin, Consts.ITEM_DURATION_FRAMES),
            X1ItemDropKind.BigHealth => SpawnUnreservedHealth<BigHealthRecover>(origin, Consts.ITEM_DURATION_FRAMES),
            X1ItemDropKind.SmallAmmo => DropSmallAmmoRecover(origin, Consts.ITEM_DURATION_FRAMES),
            X1ItemDropKind.BigAmmo => DropBigAmmoRecover(origin, Consts.ITEM_DURATION_FRAMES),
            _ => null
        };
        if (drop == null || !UpdatePlayerPhysicsBeforeActors)
            return;
        if (!life) drop.UseX1RecoveryMotion = true;
        if (slots != null && slots.TryReserveUntilDeath(drop, out var slot))
        {
            drop.ApplyLevelProperty(nameof(Item.Origin), slot.ApplyFractions(origin));
            if (!life && CurrentGame == XSharp.Engine.Content.OriginalGame.X1 && slots.Pool.UsesNativeSlots)
                drop.ApplyLevelProperty(nameof(Item.Velocity), slots.RetainedVelocity(drop));
        }
    }
}

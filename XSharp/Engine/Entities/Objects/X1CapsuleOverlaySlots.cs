using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>The acquisition overlay ($4E) competes with $5C and ordinary enemies.
/// Its caller selects the part and animation. The first visit samples X.</summary>
internal static class X1CapsuleOverlaySlots
{
    private static BaseEngine Engine => BaseEngine.Engine;

    internal static bool TryCreate(Player player, ArmorCapsule capsule, X1CapsuleReward reward, bool outbound,
        out EntityReference<X1ArmorCapsuleOverlayEffect> child)
    {
        child = null;
        ContentObjectSlotPool pool = null;
        // $87:CECD calls the first-free allocator before publishing the request.
        if (Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1 &&
            !SnesObjectPoolController.TryGetEffectPool(Engine, 0x0E68, 64, 15, out pool))
            return false;
        if (!Engine.Entities.TryCreate(out child,
            new { PlayerOwner = player, CapsuleOwner = capsule, Reward = reward, Outbound = outbound }))
            return false;
        if (pool == null) return true;

        var actor = child.Target;
        var bank = SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15);
        if (!bank.TryReserveUntilDeath(actor, out var slot))
            throw new System.InvalidOperationException("Overlay record changed during allocation.");
        actor.CameraEventSlotAddress = slot.Address;
        actor.InitializeOnAllocation = slot.Address > (capsule?.CameraEventSlotAddress ?? 0);
        int id = actor.Index;
        int part = reward == X1CapsuleReward.Hadouken ? (int)X1CapsuleReward.Arms : (int)reward;
        pool.WriteRetainedWord(id, 10, (ushort)(0x4E | part << 8));
        // No position write occurs before $87:D049. Preserve the prior
        // owner's coordinates even if the scene is cancelled before setup.
        actor.Origin = slot.ApplyFractions(new Vector(pool.ReadRetainedWord(id, 5), pool.ReadRetainedWord(id, 8)));
        return true;
    }

    // $86:D3C5 and $86:D3CD, also published in x1-capsule-overlay-source.json.
    private static (int Key, int Table) Binding(ArmorParts part) => part switch
    {
        ArmorParts.Helmet => (0x1C, 0xB19C),
        ArmorParts.Arms => (0x7B, 0xB1ED),
        ArmorParts.Body => (0x7A, 0xB23E),
        ArmorParts.Legs => (0x3C, 0xB28F),
        _ => throw new System.ArgumentOutOfRangeException(nameof(part))
    };

    internal static Vector Initialize(X1ArmorCapsuleOverlayEffect actor, ArmorParts part, Vector origin, Direction facing)
    {
        if (actor.CameraEventSlotAddress == 0 || actor.OwnedX1ObjectPool(0x0E68, 64, 15) is not { } pool ||
            !pool.TryGetOwnedSlot(actor.Index, out var slot) || slot.Address != actor.CameraEventSlotAddress)
            return origin;

        // $87:D01D writes only the integer coordinates. Unlike $5C,
        // this controller never calls the common speed-clearing header.
        int id = actor.Index;
        var (key, table) = Binding(part);
        pool.WriteRetainedWord(id, 5, unchecked((ushort)origin.X.Floor()));
        pool.WriteRetainedWord(id, 8, unchecked((ushort)origin.Y.Floor()));
        pool.WriteRetainedByte(id, 0x10, 0x7C);
        pool.WriteRetainedByte(id, 0x12, 2);
        pool.WriteRetainedByte(id, 0x16, (byte)X1CapsulePresentation.OverlayAssembly(part));
        pool.WriteRetainedByte(id, 0x18, 0x20);
        pool.WriteRetainedByte(id, 0x26, 0);
        pool.WriteRetainedWord(id, 0x31, (ushort)table);
        if (Engine.CurrentLevelPackage is { Game: OriginalGame.X1, NativeControllersEnabled: true } package &&
            package.Stage == Engine.CurrentStage && X1ObjectSlotResources.TryResolve(package.Stage,
                Engine.CurrentResourceState.ObjectTile, key, out _, out byte flags))
        {
            if (facing == Direction.RIGHT) flags |= 0x40;
            pool.WriteRetainedByte(id, 0x11, flags);
            pool.WriteRetainedByte(id, 0x34, flags);
            actor.HasOverlayAttributes = true;
        }
        return slot.ApplyFractions(origin);
    }

    internal static void Submit(X1ArmorCapsuleOverlayEffect actor, X1ArmorCapsuleOverlayControl control,
        X1ArmorCapsuleOverlayControl.Update step)
    {
        if (actor.CameraEventSlotAddress == 0 || actor.OwnedX1ObjectPool(0x0E68, 64, 15) is not { } pool)
            return;
        int id = actor.Index;
        var state = control.Snapshot;
        // $87:D065 restores the palette on every visit. The reward marker
        // clears the palette bits for that visit only. Bit 0 switches the
        // uploader from the common sheet to the part-specific graphics.
        if (actor.HasOverlayAttributes)
        {
            byte flags = pool.ReadRetainedByte(id, 0x34);
            pool.WriteRetainedByte(id, 0x11, step.RequestReward ? (byte)(flags & 0xF1) : flags);
        }
        if ((step.AnimationFlags & 1) != 0)
            pool.WriteRetainedByte(id, 0x10, (byte)Binding(control.Part).Key);
        pool.WriteRetainedByte(id, 0x13, state.Remaining);
        pool.WriteRetainedWord(id, 0x14, (ushort)((state.Outbound ? 0xB181 : 0xB119) + 3 * state.Entry));
        pool.WriteRetainedByte(id, 0x17, step.Image);
        pool.WriteRetainedWord(id, 0x22, pool.ReadRetainedWord(id, 5));
        pool.WriteRetainedWord(id, 0x24, pool.ReadRetainedWord(id, 8));
    }
}

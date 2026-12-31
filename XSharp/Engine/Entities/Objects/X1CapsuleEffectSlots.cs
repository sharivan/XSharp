using System.Collections.Generic;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Stage capsule windows and beam particles compete for the same
/// small-effect records. Each request is admitted before consuming RNG.</summary>
internal static class X1CapsuleEffectSlots
{
    private static BaseEngine Engine => BaseEngine.Engine;

    private static bool TrySelect(out ContentObjectSlotPool pool, out int index)
    {
        pool = null;
        index = -1;
        if (!Engine.UseOriginalObjectSlots || Engine.CurrentGame != OriginalGame.X1)
            return true;
        if (!SnesObjectPoolController.TryGetEffectPool(Engine, 0x1928, 32, 31, out pool) ||
            Engine.FindFreeX1SmallEffectSlot(31) is not int free)
            return false;
        index = free;
        return true;
    }

    internal static bool TryReserveParticle(X1CapsulePlayerScene scene, List<X1ArmorCapsuleParticleEffect> reserved)
    {
        if (scene == null || !TrySelect(out var pool, out int slot) ||
            !Engine.Entities.TryCreate<X1ArmorCapsuleParticleEffect>(out var child, new { SceneOwner = scene }))
            return false;
        var particle = child.Target;
        if (pool != null)
        {
            // $87:CE77 allocates each record before the position draw. The
            // whole burst is reserved before any of its actors are spawned.
            particle.NativeSlot = slot;
            Engine.RetainX1SmallEffectPosition(particle, slot);
        }
        reserved.Add(particle);
        return true;
    }

    internal static bool TrySpawnEmergence(ArmorCapsule body, out EntityReference<X1CapsuleEmergenceEffect> mask)
    {
        mask = null;
        if (!TrySelect(out var pool, out int slot) || !Engine.Entities.TryCreate(out mask)) return false;
        var effect = mask.Target;
        effect.Origin = body.PixelOrigin;
        if (pool != null)
        {
            effect.NativeSlot = slot;
            Engine.RetainX1SmallEffectPosition(effect, slot);
        }
        effect.Spawn();
        return true;
    }

    internal static bool TrySpawnCrystal(Player player, out EntityReference<X1CapsuleCrystalEffect> crystal)
    {
        crystal = null;
        if (!TrySelect(out var pool, out int slot) ||
            !Engine.Entities.TryCreate(out crystal, new { player.Direction, player.Layer }))
            return false;
        var effect = crystal.Target;
        // $81:9ABD copies +05 and +08. The last beam particle can
        // leave fractions in both coordinates of this record.
        effect.Origin = player.Origin.RoundToFloor();
        if (pool != null)
        {
            effect.NativeSlot = slot;
            Engine.RetainX1SmallEffectPosition(effect, slot);
        }
        effect.Spawn();
        return true;
    }

    internal static bool TryOpenWindow(int stage, byte message, out EntityReference<X1CapsuleDialogueHUD> hud)
    {
        hud = null;
        if (!TrySelect(out var pool, out int slot) ||
            !Engine.Entities.TryCreate(out hud, new { Stage = stage, InitialMessageId = (byte?)message, Layer = 0 }))
            return false;
        // $88:A844 selects the world hologram's next image just before it
        // opens this window. $84:9018..20 bills the object transfer to
        // $1F25. The window's $83:F525 resource check sees that same request.
        hud.Target.HologramTransferFrame = Engine.FrameCounter;
        if (pool == null) return true;

        // $83:F74A stores a message ID and a rectangle where sprite
        // positions usually live. +09 and +0B belong to the previous owner.
        var panel = hud.Target;
        int owner = panel.Index;
        if (!pool.TryAllocateAt(owner, slot, out _))
            throw new System.InvalidOperationException("Dialogue record changed during allocation.");
        var bounds = X1CapsuleDialogueWindowControl.BoundsFor(stage);
        pool.WriteRetainedByte(owner, 4, bounds.CenterX);
        pool.WriteRetainedWord(owner, 5, (ushort)(bounds.CenterY | message << 8));
        pool.WriteRetainedByte(owner, 7, bounds.HalfWidth);
        pool.WriteRetainedByte(owner, 8, bounds.HalfHeight);
        pool.WriteRetainedByte(owner, 10, 0x2A);
        panel.DeathEvent += ReleaseWindow;
        return true;
    }

    private static void ReleaseWindow(Entity actor)
    {
        actor.DeathEvent -= ReleaseWindow;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1928, 32, 31).Pool;
        if (!pool.TryGetOwnedSlot(actor.Index, out var slot)) return;
        if (actor is X1CapsuleDialogueHUD { WindowState: { } state } &&
            state.Phase is not (X1CapsuleDialogueWindowControl.Phase.WaitForResources or
                X1CapsuleDialogueWindowControl.Phase.Initialize))
            pool.WriteRetainedWord(actor.Index, 0x1A, (ushort)(state.HalfWidth | state.HalfHeight << 8));
        var words = new Vector(pool.ReadRetainedWord(actor.Index, 5), pool.ReadRetainedWord(actor.Index, 8));
        pool.Release(actor.Index, slot.ApplyFractions(words));
    }
}

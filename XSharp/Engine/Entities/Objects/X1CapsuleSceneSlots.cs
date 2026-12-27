using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Both forms of $5C share the normal enemy dispatcher. The portrait
/// is drawn by the HUD but its record stays in the world coordinate system.</summary>
internal static class X1CapsuleSceneSlots
{
    private static BaseEngine Engine => BaseEngine.Engine;

    internal static bool TryCreateHologram(ArmorCapsule capsule, int stage,
        out EntityReference<X1ArmorCapsuleHologramEffect> child)
    {
        // $87:CFEA writes only the integer words, ten pixels below the body.
        if (!TryCreate(capsule, new { Stage = stage, capsule.Layer },
            capsule.Origin.RoundToFloor() + (0, 10), out child, out bool current))
            return false;
        child.Target.InitializeOnAllocation = current;
        return true;
    }

    internal static bool TryCreatePortrait(X1ArmorCapsuleHologramEffect light, X1CapsuleDialogueHUD dialogue,
        out EntityReference<X1CapsulePortraitHUD> child)
    {
        // $88:A953 samples the camera on allocation, not on retirement.
        if (!TryCreate(light, new { light.Stage, DialogueSource = dialogue, Layer = 1 },
            Engine.Camera.LeftTop.RoundToFloor() + (192, 56), out child, out bool current))
            return false;
        child.Target.InitializeOnAllocation = current;
        return true;
    }

    private static bool TryCreate<T>(Entity source, object init, Vector position,
        out EntityReference<T> child, out bool current) where T : Sprite, new()
    {
        child = null;
        current = true;
        ContentObjectSlotPool pool = null;
        if (Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1 &&
            !SnesObjectPoolController.TryGetEffectPool(Engine, 0x0E68, 64, 15, out pool))
            return false;
        if (!Engine.Entities.TryCreate(out child, init))
            return false;
        var actor = child.Target;
        actor.Origin = position;
        if (pool == null) return true;

        if (!pool.TryAllocate(actor.Index, out var slot))
            throw new System.InvalidOperationException("Hologram record changed during allocation.");
        actor.CameraEventSlotAddress = slot.Address;
        actor.Origin = slot.ApplyFractions(position);
        current = slot.Address > source.CameraEventSlotAddress;
        pool.WriteRetainedWord(actor.Index, 5, unchecked((ushort)position.X.Floor()));
        pool.WriteRetainedWord(actor.Index, 8, unchecked((ushort)position.Y.Floor()));
        pool.WriteRetainedWord(actor.Index, 10, actor is X1CapsulePortraitHUD ? (ushort)0x015C : (ushort)0x005C);
        actor.DeathEvent += Release;
        return true;
    }

    private static void Release(Entity actor)
    {
        actor.DeathEvent -= Release;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15).Pool;
        int id = actor.Index;
        if (!pool.TryGetOwnedSlot(id, out var slot)) return;
        var position = slot.ApplyFractions(new Vector(pool.ReadRetainedWord(id, 5), pool.ReadRetainedWord(id, 8)));
        var state = actor switch
        {
            X1ArmorCapsuleHologramEffect light => light.ControlState,
            X1CapsulePortraitHUD portrait => portrait.ControlState,
            _ => null
        };
        if (state.HasValue)
            Retain(pool, id, state.Value);
        actor.CameraEventSlotAddress = 0;
        pool.Release(id, position);
    }

    private static void Retain(ContentObjectSlotPool pool, int owner, X1ArmorCapsuleHologramControl.State state)
    {
        // $82:827D and $88:A79E. $5C never integrates motion or changes
        // the camera-relative portrait's original +05/+08 after allocation.
        pool.WriteRetainedWord(owner, 0x22, pool.ReadRetainedWord(owner, 5));
        pool.WriteRetainedWord(owner, 0x24, pool.ReadRetainedWord(owner, 8));
        pool.WriteRetainedByte(owner, 0x10, state.Stage == 3 ? (byte)0x9E : (byte)0x92);
        pool.WriteRetainedByte(owner, 0x12, 4);
        pool.WriteRetainedByte(owner, 0x16, state.Stage == 3 ? (byte)0xAC : (byte)0x9A);
        pool.WriteRetainedByte(owner, 0x18, 0x20);
        pool.WriteRetainedWord(owner, 0x1A, 0);
        pool.WriteRetainedWord(owner, 0x1C, 0);
        pool.WriteRetainedWord(owner, 0x1E, 0);
        pool.WriteRetainedByte(owner, 0x28, 3);
        pool.WriteRetainedByte(owner, 0x30, 0);
        if (!state.IsPortrait)
        {
            pool.WriteRetainedWord(owner, 0x31, 0xB307);
            pool.WriteRetainedWord(owner, 0x34, (ushort)(state.BlinkRemaining | (state.BlinkHidden ? 0x100 : 0)));
        }
        if (state.Animation < 0 || state.Entry < 0) return;
        // docs/parity/x1-capsule-hologram-source.json. $84:8FCA consumes
        // the world image request bit. The portrait bypasses that uploader.
        System.ReadOnlySpan<ushort> starts = [0xE34E, 0xE365, 0xE36A, 0xE372, 0xE37A, 0xE394];
        var frame = X1CapsuleHologramData.Animations[state.Animation][state.Entry];
        pool.WriteRetainedByte(owner, 0x13, state.AnimationRemaining);
        pool.WriteRetainedWord(owner, 0x14, (ushort)(starts[state.Animation] + 3 * state.Entry));
        pool.WriteRetainedByte(owner, 0x17, (byte)(frame.Image | (state.IsPortrait ? 0x80 : 0)));
        if (state.Animation >= 2)
            pool.WriteRetainedByte(owner, 0x36, state.PreviousMouth);
    }
}

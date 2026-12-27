using XSharp.Engine.Entities.Objects;
using XSharp.Gameplay.X2;

namespace XSharp.Engine.Entities.Effects;

// X3 $03:A63D -> $02:D9C0 -> effect $2B. The four model groups share
// selectors $13..$19 at $3F:D589 and use the vehicle's own frame sequence.
internal sealed class X3RideArmorFragment : X3WeaponFragment
{
    [Graphics.Precache] internal new static void Precache() { }
    protected override string Sheet => nameof(ChimeraRideArmor);
    protected override int Image => RideArmorArt.Image(Engine.RideArmorScripts, (RidePose)Selector, 0);

    internal static void Emit(ChimeraRideArmor armor)
    {
        for (byte selector = 0x13; selector <= 0x19; selector++)
        {
            // Each request scans from slot zero. No velocity draws until
            // the small-effect sweep initializes the admitted children.
            if (!SnesObjectPoolController.TryGetEffectPool(Engine, 0x1818, 32, 40, out var pool))
                continue;
            var piece = Engine.Entities.Create<X3RideArmorFragment>().Target;
            if (pool != null)
            {
                if (!pool.TryAllocate(piece.Index, out var slot))
                    throw new System.InvalidOperationException("Ride Armor fragment slot changed during allocation.");
                piece.NativeSlot = slot;
            }
            piece.Selector = selector;
            piece.AlternateSlot = ((selector - 0x13) & 1) != 0;
            piece.Origin = piece.NativeSlot.ApplyFractions(armor.Origin);
            piece.Layer = armor.Layer;
            // $02:D9F9 XORs the parent's orientation with itself.
            piece.InitialDirection = Direction.LEFT;
            piece.SetAnimationNames(armor.Model.ToString());
            piece.Spawn();
        }
    }

    protected override void BeforeMotion(X2CrystalHunterFragmentControl control)
    {
        if (NativeSlot.Address == 0) return;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (control.TryApplyVerticalLimit(pool.ReadRetainedWord(Index, 0x0C)))
            pool.WriteRetainedWord(Index, 0x0C, 0);
    }
}

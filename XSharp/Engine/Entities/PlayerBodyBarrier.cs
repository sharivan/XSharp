using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;

namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NotSerializable]
    private X3BodyBarrierControl bodyBarrier;
    internal X3BodyBarrierControl BodyBarrier => bodyBarrier ??= new();
    internal X3BodyBarrierControl.State BodyBarrierState => bodyBarrier?.Snapshot ?? default;
    internal void RestoreBodyBarrier(X3BodyBarrierControl.State state)
    {
        BodyBarrier.Restore(state);
    }

    private bool UsesX3Body => Engine.PlayerArmorEquipment.Body?.Game == OriginalGame.X3 &&
        (Engine.GameManager?.Context.ArmorEquipment != null || Engine.PlayerArmor.UseSourceDamageRules);

    private FixedSingle ApplyArmorDamage(FixedSingle damage)
    {
        if (UsesX3Body)
            return BodyBarrier.ApplyDamage(System.Math.Max(1, damage.Floor()), Engine.PlayerArmorEquipment.Body.Enhanced);
        return Engine.ApplyPlayerArmorDamage(damage);
    }

    // $04:D065 applies damage directly, bypassing the ordinary hurt reaction.
    internal void ApplyFortressTimeout()
    {
        if (Alive && !Dying && !GodMode && !NoClip)
            Health = FixedSingle.Max(0, Health - ApplyArmorDamage(0x7F));
    }

    internal void ResetBodyBarrier()
    {
        bodyBarrier?.Reset();
        foreach (var effect in Engine.Entities.OfType<X3BodyBarrierEffect>().Where(e => e.PlayerOwner == this).ToArray())
            effect.Kill();
    }

    // Native $04:8691/86C4/8771 call the allocator when hurt recovery ends.
    // Calling it on every frame would clear the request immediately after spawning.
    private void RecoverBodyBarrier()
    {
        if (!UsesX3Body || bodyBarrier == null)
            return;
        if (!BodyBarrier.TryAllocate(Engine.Entities.Count < Consts.MAX_ENTITIES))
            return;
        X3BodyBarrierEffect effect = Engine.Entities.Create<X3BodyBarrierEffect>(new
        {
            PlayerOwner = this
        });
        // A door can move the player before the queued spawn gets its first update.
        effect.Parent = this;
        effect.Origin = Origin;
        effect.Spawn();
    }

    internal void AdvanceBodyBarrier()
    {
        BodyBarrier.Advance(!UsesX3Body || Dying || Health <= 0);
    }
}

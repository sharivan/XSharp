using System;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;

namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NotSerializable]
    private X3HelmetRecoveryControl helmetRecovery;
    internal X3HelmetRecoveryControl.State HelmetRecoveryState => helmetRecovery?.Snapshot ?? default;
    internal void RestoreHelmetRecovery(X3HelmetRecoveryControl.State state)
    {
        (helmetRecovery ??= new()).Restore(state);
    }

    internal void ResetHelmetRecovery()
    {
        helmetRecovery?.Reset();
    }

    internal void AdvanceHelmetRecovery()
    {
        if (Engine.Paused || Freezed)
            return; // A paused simulation does not consume or reset the clock.
        bool chip = Engine.PlayerArmorEquipment.Helmet is { Game: OriginalGame.X3, Enhanced: true };
        if (!chip)
        {
            ResetHelmetRecovery();
            return;
        }
        var campaign = Engine.GameManager?.Context;
        string[] ids = campaign?.OrderedSubTanks().Take(4).ToArray() ?? [];
        Span<byte> reserves = stackalloc byte[4];
        reserves.Clear();
        for (int i = 0; i < ids.Length; i++)
            reserves[i] = (byte) (128 | campaign.GetSubTankEnergy(ids[i]));
        // State00 is native idle. Air/ladder/vehicle/capture and scripted states
        // must not inherit STAND's projection and accidentally admit recovery.
        bool idle = Alive && !MarkedToRemove && Standing && !NoClip && !spawning && !teleporting &&
            !Dying && !TakingDamage && MountedVehicle == null && !IsCaptured && !ScriptedWalking &&
            !CrossingBossDoor && ForcedState == PlayerState.NONE;
        var result = (helmetRecovery ??= new()).Advance(chip, false, idle ? (byte) 0 : (byte) 2,
            (ushort) Keys, (byte) System.Math.Clamp(Health.Floor(), 0, 127),
            (byte) System.Math.Clamp(Engine.HealthCapacity.Floor(), 0, 127), reserves);
        if (result.Kind == X3HelmetRecoveryControl.Recovery.None)
            return;
        if (result.Kind == X3HelmetRecoveryControl.Recovery.Health)
            Health++;
        else
        {
            string id = ids[result.ReserveIndex];
            campaign.SubTankEnergy[id] = campaign.GetSubTankEnergy(id) + 1;
        }
        // Both HP and reserves use native16, including the last reserve point.
        Engine.PlayNativeSound(OriginalGame.X3, 0x16, "Helmet chip recovery", "Player");
        SpawnHelmetRecoveryFlash();
    }

    private EntityReference<X3HelmetRecoveryFlashEffect> SpawnHelmetRecoveryFlash()
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return null;
        X3HelmetRecoveryFlashEffect effect = Engine.Entities.Create<X3HelmetRecoveryFlashEffect>(new
        {
            PlayerOwner = this
        });
        effect.Spawn();
        return Engine.Entities.GetReferenceTo(effect);
    }
}

using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using System;

namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NotSerializable] private FightingTechniqueCommandControl hadoukenCommand;
    [XSharp.Serialization.NotSerializable] private X1HadoukenActionControl hadoukenAction;
    [XSharp.Serialization.NotSerializable] private bool hadoukenMotionPrepared;
    [XSharp.Serialization.NotSerializable] private byte hadoukenImage;
    internal readonly record struct TechniqueState(FightingTechniqueCommandControl.State Command,
        X1HadoukenActionControl.State? Action, byte Image, bool MotionPrepared);
    internal TechniqueState TechniqueSnapshot => new(hadoukenCommand?.Snapshot ?? default, hadoukenAction?.Snapshot, hadoukenImage, hadoukenMotionPrepared);
    internal void RestoreTechniques(TechniqueState value)
    {
        var command = new FightingTechniqueCommandControl(OriginalGame.X1); command.Restore(value.Command);
        X1HadoukenActionControl action = null;
        if (value.Action is { } state)
        {
            action = new(); action.Restore(state);
            if (!action.Active || value.Image is < 82 or > 84) throw new ArgumentException("Invalid active Hadouken action.");
        }
        hadoukenCommand = command; hadoukenAction = action; hadoukenImage = value.Image; hadoukenMotionPrepared = value.MotionPrepared;
    }
    private bool UpdateFightingTechnique()
    {
        if (Engine.Paused) return false;
        bool inhibited = InputLocked || NoClip || TakingDamage || Dying || spawning || teleporting || CrossingBossDoor || MountedVehicle != null || IsCaptured || ForcedState != PlayerState.NONE;
        if (inhibited) { hadoukenAction = null; return false; }
        if (hadoukenAction == null)
        {
            byte action = Standing ? (byte)0 : PreWalking ? (byte)2 : WalkingOnly ? (byte)4 : Jumping ? (byte)10 : (byte)255;
            var gate = new FightingTechniqueCommandControl.Admission(Engine.PlayerHasHadouken && Engine.HadoukenPrepared,
                (byte)System.Math.Clamp(Health.Floor(), 0, 127), action, ChargedProjectileActive: shootingCharged,
                SpecialWeaponSelected: Engine.SelectedSpecialWeapon != null);
            if (!(hadoukenCommand ??= new(OriginalGame.X1)).Advance(Keys, LastKeys, (Keys & ~LastKeys) | ForcedPressedKeys, Direction == Direction.RIGHT, gate)) return false;
            CancelBusterCharge(); nativeArmFiring?.Cancel(); armorAirDashControl?.Cancel();
            hadoukenAction = new();
        }
        if (PressedStart) Engine.PauseGame();
        var update = hadoukenAction.Advance(Engine.SelectedSpecialWeapon == null);
        hadoukenMotionPrepared = true;
        if (update.Complete) { hadoukenAction = null; SetState(Landed ? PlayerState.STAND : PlayerState.FALL, Direction, 0); return true; }
        hadoukenImage = update.Image;
        if (update.EmitProjectile) Engine.FireHadouken(this);
        return true;
    }
}

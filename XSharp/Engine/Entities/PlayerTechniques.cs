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
    [XSharp.Serialization.NotSerializable] private bool hadoukenIdlePending;
    internal byte NativeFightingAction => Standing ? (byte)0 : PreWalking ? (byte)2 : WalkingOnly ? (byte)4 :
        Landing ? (byte)10 : Dashing || PostDashing ? (byte)20 : (byte)255;
    internal readonly record struct TechniqueState(FightingTechniqueCommandControl.State Command,
        X1HadoukenActionControl.State? Action, byte Image, bool MotionPrepared,
        FightingTechniqueCommandControl.State ShoryukenCommand = default, X2ShoryukenActionControl.State? ShoryukenAction = null,
        byte ShoryukenImage = 0, int ShoryukenMotionX = 0, int ShoryukenMotionY = 0, bool ShoryukenMotionPrepared = false,
        X3SaberActionControl.State? SaberAction=null,byte SaberImage=0,int SaberMotionX=0,int SaberMotionY=0,bool SaberMotionPrepared=false,
        bool HadoukenIdlePending = false);
    internal TechniqueState TechniqueSnapshot => new(hadoukenCommand?.Snapshot ?? default, hadoukenAction?.Snapshot, hadoukenImage, hadoukenMotionPrepared,
        shoryukenCommand?.Snapshot ?? default, shoryukenAction?.Snapshot, shoryukenImage, shoryukenMotion.X.RawValue >> 8, shoryukenMotion.Y.RawValue >> 8, shoryukenMotionPrepared,
        saberAction?.Snapshot,saberImage,saberMotion.X.RawValue>>8,saberMotion.Y.RawValue>>8,saberMotionPrepared, hadoukenIdlePending);
    internal void RestoreTechniques(TechniqueState value)
    {
        if (value.ShoryukenMotionX is < short.MinValue or > short.MaxValue || value.ShoryukenMotionY is < short.MinValue or > short.MaxValue)
            throw new ArgumentException("Invalid Shoryuken motion.");
        var command = new FightingTechniqueCommandControl(OriginalGame.X1); command.Restore(value.Command);
        if (value.HadoukenIdlePending && (value.Action.HasValue || value.ShoryukenAction.HasValue || value.SaberAction.HasValue))
            throw new ArgumentException("Conflicting Hadouken idle request.");
        X3SaberActionControl saber=null;
        if(value.SaberAction is {} saberState)
        {
            saber=new();saber.Restore(saberState);
            if(!saber.Active||value.Action.HasValue||value.ShoryukenAction.HasValue||saber.Image!=value.SaberImage)
                throw new ArgumentException("Conflicting saber player action.");
        }
        if(value.SaberImage>21 || value.SaberMotionX is <short.MinValue or >short.MaxValue || value.SaberMotionY is <short.MinValue or >short.MaxValue)
            throw new ArgumentException("Invalid saber player motion.");
        var secondCommand = new FightingTechniqueCommandControl(OriginalGame.X2); secondCommand.Restore(value.ShoryukenCommand);
        X2ShoryukenActionControl second = null;
        if (value.ShoryukenAction is { } other)
        {
            second = new(other.Right); second.Restore(other);
            if (!second.Active || value.Action.HasValue || value.ShoryukenImage != second.Image) throw new System.ArgumentException("Conflicting player techniques.");
        }
        X1HadoukenActionControl action = null;
        if (value.Action is { } state)
        {
            action = new(); action.Restore(state);
            if (!action.Active || value.Image is < 82 or > 84) throw new ArgumentException("Invalid active Hadouken action.");
        }
        hadoukenCommand = command; hadoukenAction = action; hadoukenImage = value.Image; hadoukenMotionPrepared = value.MotionPrepared;
        hadoukenIdlePending = value.HadoukenIdlePending;
        shoryukenCommand = secondCommand; shoryukenAction = second; shoryukenImage = value.ShoryukenImage;
        shoryukenMotion = new(XSharp.Math.Fixed.FixedSingle.FromSubpixels(value.ShoryukenMotionX), XSharp.Math.Fixed.FixedSingle.FromSubpixels(value.ShoryukenMotionY)); shoryukenMotionPrepared = value.ShoryukenMotionPrepared;
        saberAction=saber;saberImage=value.SaberImage;saberMotionPrepared=value.SaberMotionPrepared;
        saberMotion=new(XSharp.Math.Fixed.FixedSingle.FromSubpixels(value.SaberMotionX),XSharp.Math.Fixed.FixedSingle.FromSubpixels(value.SaberMotionY));
    }
    internal void InterruptFightingTechnique()
    {
        hadoukenAction = null;
        shoryukenAction = null;
        finishingShoryuken = hadoukenIdlePending = false;
        shoryukenMotionPrepared = hadoukenMotionPrepared = false;
    }

    private bool UpdateFightingTechnique()
    {
        if (Engine.Paused) return false;
        bool inhibited = (InputLocked && !(finishingShoryuken && Shoryukening)) ||
            NoClip || TakingDamage || Dying || spawning || teleporting || CrossingBossDoor ||
            MountedVehicle != null || IsCaptured || ForcedState != PlayerState.NONE || SaberSlashing;
        if (inhibited)
        {
            InterruptFightingTechnique();
            return false;
        }
        if (hadoukenIdlePending)
        {
            // 81:95CC requests idle without changing speed. On the next player
            // update, 82F2 initializes idle motion through 992A before reading
            // normal input. Keep that deferred reset in the technique envelope.
            hadoukenIdlePending = false;
            Velocity = Vector.NULL_VECTOR;
            baseHSpeed = Physics.WalkingSpeed;
            jumping = WallJumping = false;
        }
        if (Shoryukening) return UpdateShoryuken();
        if (hadoukenAction == null)
        {
            byte action = NativeFightingAction;
            var gate = new FightingTechniqueCommandControl.Admission(Engine.PlayerHasHadouken && Engine.HadoukenPrepared,
                (byte)System.Math.Clamp(Health.Floor(), 0, 127), action, ActorInhibited: Engine.HadoukenInFlight,
                ChargedProjectileActive: shootingCharged || Engine.ShoryukenWeaponActive,
                SpecialWeaponSelected: Engine.SelectedSpecialWeapon != null);
            if (!(hadoukenCommand ??= new(OriginalGame.X1)).Advance(Keys, LastKeys, (Keys & ~LastKeys) | ForcedPressedKeys, Direction == Direction.RIGHT, gate)) return UpdateShoryuken();
            CancelBusterCharge(); nativeArmFiring?.Cancel(); armorAirDashControl?.Cancel();
            hadoukenAction = new();
        }
        if (PressedStart) Engine.PauseGame();
        var update = hadoukenAction.Advance(Engine.SelectedSpecialWeapon == null);
        hadoukenMotionPrepared = true;
        if (update.Complete)
        {
            hadoukenAction = null; hadoukenIdlePending = true;
            SetState(Landed ? PlayerState.STAND : PlayerState.FALL, Direction, 0); return true;
        }
        hadoukenImage = update.Image;
        if (update.EmitProjectile) Engine.FireHadouken(this);
        return true;
    }
}

using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NotSerializable] private FightingTechniqueCommandControl shoryukenCommand;
    [XSharp.Serialization.NotSerializable] private X2ShoryukenActionControl shoryukenAction;
    [XSharp.Serialization.NotSerializable] private Vector shoryukenMotion;
    [XSharp.Serialization.NotSerializable] private bool shoryukenMotionPrepared;
    [XSharp.Serialization.NotSerializable] private byte shoryukenImage;
    [XSharp.Serialization.NamedSnapshotOnly] private bool finishingShoryuken;
    public bool Shoryukening => shoryukenAction?.Active == true;
    internal bool ShoryukenDamaging => Shoryukening && shoryukenAction.Snapshot.Vy >= 0 && shoryukenAction.Snapshot.Phase is
        X2ShoryukenActionControl.Phase.Diagonal or X2ShoryukenActionControl.Phase.Rise;
    // $08:DC64 saves action $42. $DC9C restores that action even though
    // $DCDD locks out commands. Other locks still interrupt the technique.
    internal bool ContinueShoryukenOnDefeat()
    {
        if (!Shoryukening || Health <= 0 || Dying)
            return false;

        finishingShoryuken = true;
        InputLocked = Invincible = true;
        return true;
    }

    private bool UpdateShoryuken()
    {
        if (shoryukenAction == null)
        {
            var gate = new FightingTechniqueCommandControl.Admission(Engine.PlayerHasShoryuken && Engine.ShoryukenPrepared,
                (byte)System.Math.Clamp(Health.Floor(), 0, 127), NativeFightingAction, ActorInhibited: Engine.HadoukenInFlight,
                ChargedProjectileActive: shootingCharged || Engine.ShoryukenWeaponActive,
                SpecialWeaponSelected: Engine.SelectedSpecialWeapon != null);
            if (!(shoryukenCommand ??= new(OriginalGame.X2)).Advance(Keys, LastKeys, (Keys & ~LastKeys) | ForcedPressedKeys, Direction == Direction.RIGHT, gate)) return false;
            CancelBusterCharge(); armorAirDashControl?.Cancel();
            shoryukenAction = new(Direction == Direction.RIGHT, Velocity);
        }
        if (PressedStart) Engine.PauseGame();
        short terminal=unchecked((short)(-((Underwater?Physics.WaterMaximumFallSpeed:Physics.MaximumFallSpeed).RawValue>>8)));
        // $08:B489 initializes +$1E, but the late field pass ($D0D0)
        // replaces it before the first movement and on subsequent visits.
        var step = Physics is MegaManX2PhysicsProfile
            ? shoryukenAction.Advance(Landed, terminal, MovementGravity(FieldGravity).RawValue >> 8)
            : shoryukenAction.Advance(Landed, terminal);
        shoryukenImage = step.Image; shoryukenMotion = step.Motion; shoryukenMotionPrepared = true; Velocity = step.Velocity;
        if (step.Complete)
        {
            finishingShoryuken = false;
            shoryukenAction = null;
            SetState(PlayerState.STAND, Direction, 0);
            return true;
        }
        if (step.EmitWeapon)
        {
            jumping = WallJumping = false; SetState(PlayerState.FALL, Direction, -1);
            Engine.FireShoryuken(this);
        }
        return true;
    }
}

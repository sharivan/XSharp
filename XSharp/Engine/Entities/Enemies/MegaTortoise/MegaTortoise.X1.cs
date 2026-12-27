using System;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Enemies.MegaTortoise;

public partial class MegaTortoise : IMovieActorState
{
    private bool? startsRight;
    private bool checkApproach;
    private long initializedFrame;
    internal X1MegaTortoiseControl OriginalControl { get; private set; }

    // The optional X1 module already owns the native $4A actor and sheet.
    // Reuse the same type prepared for Bomb Been without adding an assembly dependency.
    internal static Type OriginalBlastType => Engine.Content.Modules.Contains("XSharp.Enemies.X1")
        ? Type.GetType(BombBeen.BombBeen.BlastSheet + ", XSharp.Enemies.X1") : null;

    internal void ConfigureX1Placement(ushort subtype)
    {
        if (Engine.CurrentGame != OriginalGame.X1 || Engine.CurrentLevelPackage?.NativeControllersEnabled == false ||
            (subtype & ~0x41) != 0) return;
        startsRight = (subtype & 0x40) != 0;
        checkApproach = (subtype & 1) != 0;
        if (Engine.UseOriginalObjectSlots && OriginalBlastType is { } blast)
            Engine.PrecacheEntityAssets(blast);
    }

    internal bool MatchesX1Placement(byte subtype) =>
        (subtype & ~0x41) == 0 && startsRight == ((subtype & 0x40) != 0) && checkApproach == ((subtype & 1) != 0);

    private void InitializeX1Body()
    {
        OriginalControl = null;
        if (!UseX1CameraEventSlot || startsRight is not bool right) return;
        initializedFrame = Engine.FrameCounter;
        OriginalControl = new();
        OriginalControl.Initialize(Origin, right);
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Animating = false;
        Direction = right ? Direction.RIGHT : Direction.LEFT;
    }

    internal void RestoreX1Body(X1MegaTortoiseControl control, ReadOnlySpan<byte> row)
    {
        OriginalControl = control;
        Health = row[39];
        Visible = (row[14] & 128) != 0;
        SyncX1Body();
        LastOrigin = Origin;
    }

    protected override bool AutomaticallyRetireOffscreen => OriginalControl == null;
    public override bool OwnsWeaponCollisionPass => OriginalControl != null && Engine.UpdatePlayerPhysicsBeforeActors;

    public override bool OwnsPlayerCollisionPass => OriginalControl != null && Engine.UpdatePlayerPhysicsBeforeActors;

    protected override void DropItems()
    {
        // $87:EC13 requests the common drop row after an accepted lethal shot.
        if (OriginalControl != null) Engine.DropOriginalX1Item(Origin, 1);
        else base.DropItems();
    }

    protected override void DoPhysics()
    {
        if (OriginalControl == null) base.DoPhysics();
    }

    public override FixedSingle GetGravity() => OriginalControl == null ? base.GetGravity() : 0;

    private void UpdateX1Body()
    {
        var body = OriginalControl;
        int targetX = Engine.Player?.Origin.X.Floor() ?? Origin.X.Floor();
        if (Engine.FrameCounter == initializedFrame)
        {
            // $87:EC3A checks bit zero only on the spawn dispatch.
            if (checkApproach && Origin.X.Floor() < targetX)
            {
                RetireForProximity();
                return;
            }
        }
        else if (body.Advance(targetX) is { } muzzle)
            LaunchX1Bomb(muzzle);

        // $87:EC07..EC25 checks the previous submission before updating
        // visibility. Check weapons before contact with the player.
        if (Engine.FrameCounter != initializedFrame && Visible)
        {
            if (OwnsWeaponCollisionPass) CheckOriginalWeapons();
            if (MarkedToRemove) return;
            if (OwnsPlayerCollisionPass && Engine.Player is { Alive: true, MarkedToRemove: false, MountedVehicle: null } player &&
                IntersectsHitboxes(player))
                OnContactDamage(player);
        }
        Visible = body.InRange(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
        if (!Visible && KillOnOffscreen)
        {
            RetireForProximity();
            return;
        }
        SyncX1Body();
    }

    private void SyncX1Body()
    {
        Origin = OriginalControl.Origin;
        Velocity = Vector.NULL_VECTOR;
        Direction = OriginalControl.Right ? Direction.RIGHT : Direction.LEFT;
        bool idle = OriginalControl.Phase == 2;
        State = idle ? MegaTortoiseState.IDLE : MegaTortoiseState.ATTACKING;
        // The existing atlas expands holds and in-between poses. Its indices
        // are independent of the script cursor used for gameplay.
        int frame = OriginalControl.Animation.Frame switch
        {
            0 => 0, 1 => 6, 2 => 24, 3 => 32, 4 => 85, 5 => 68, 6 => 56, 7 => 104, _ => 0
        };
        SetCurrentAnimationByName(idle ? "Idle" : "Attacking", frame);
        Animating = false;
    }

    private void LaunchX1Bomb(Vector muzzle)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var slots = SnesObjectPoolController.GetOrCreate(Engine, 0x1428, 64, 8);
        if (!slots.Pool.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var bomb = Engine.Entities.Create<X1MegaTortoiseBomb>().Target;
        if (!slots.TryReserveUntilDeath(bomb, out var slot))
            throw new InvalidOperationException("The Mega Tortoise projectile allocation changed.");
        bomb.CameraEventSlotAddress = slot.Address;
        bomb.Origin = slot.ApplyFractions(muzzle);
        bomb.Spawn();
        bomb.Direction = Direction;
        bomb.Visible = false;
        bomb.Velocity = slots.RetainedVelocity(bomb);
        // $87:ED40 reserves the cosmetic slot after the shot. Failure
        // suppresses the cue while leaving the projectile allocated.
        if (X1MegaTortoiseLaunch.Emit(this, muzzle, OriginalControl.Animation.Flags == 2) != null &&
            !PlayNativeSound(0x1E, "Mega Tortoise bomb launch"))
            Engine.PlaySound(4, "Torpedo");
    }

    object IMovieActorState.DescribeMovieActor()
    {
        if (OriginalControl is not { } body) return null;
        var clock = body.Animation;
        return new
        {
            body.Phase, body.Subphase, body.Counter,
            script = new { image = clock.Frame, clock.Remaining, cursor = clock.ScriptAddress, clock.Flags }
        };
    }
}

using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // Sample once before player AI. Actors update later, so changing contacts
    // cannot leak into this update's physics in the legacy dispatcher order.
    // Enum fields participate in the ordinary player save-state serialization.
    private Direction solidContactSides, solidWallJumpSide;
    private EntitySet<Sprite> controllerResolvedSolids = new();
    [XSharp.Serialization.NotSerializable] private bool carriedUp;

    // X1 $84:91ED..91F5 compares integer Y after the actors move.
    // A rising support selects only the head probe, even when the feet
    // are still crossing a solid or spike row.
    private bool UsesX1CarriedCeiling => carriedUp && Physics is StrictMegaManXPhysicsProfile &&
        HasSolidContact(Direction.DOWN);

    private bool CanUseSolidContacts => CheckCollisionWithSolidSprites && !NoClip &&
        !PlayerSpawning && !Dying && !IsCaptured && MountedVehicle == null;
    private bool HasSolidContact(Direction side) => CanUseSolidContacts && (solidContactSides & side) != 0;
    private Direction SolidWallJumpSide => CanUseSolidContacts ? solidWallJumpSide : Direction.NONE;
    private Direction PreviousHorizontalContact => originalWallContact |
        (CanUseSolidContacts ? solidContactSides & Direction.BOTH_HORIZONTAL : Direction.NONE);

    // X2 +$2B is the last terrain sweep. Solid actors supply +$2C
    // independently, before the next controller combines the two at $08:9436.
    internal Direction? X2TerrainSides => Physics is MegaManX2PhysicsProfile && CheckCollisionWithWorld && !NoClip
        ? originalWallContact : null;

    // X3 $04:D308 reads $09DD during the actor pass. The wall probe
    // at $00:D9F7 has not pushed X out of the wall yet.
    public Vector X3PursuitTarget =>
        Physics is MegaManX3PhysicsProfile && Engine.UpdatePlayerPhysicsBeforeActors &&
        armMotionIntegrated && CheckCollisionWithWorld && !NoClip && resolvedWallContact != Direction.NONE
            ? new(RequestedPhysicsOrigin.X, Origin.Y)
            : Origin;

    /// <summary>Both horizontal contacts were present at the start of this update.</summary>
    public bool HadOpposingWallContacts =>
        (PreviousHorizontalContact & Direction.BOTH_HORIZONTAL) == Direction.BOTH_HORIZONTAL;

    internal void RefreshSolidContacts()
    {
        if (Engine.Paused) return;
        controllerResolvedSolids.Clear();
        x2TerrainFields?.Clear();
        var contacts = CanUseSolidContacts ? Engine.GetPlayerSolidContact(this, controllerResolvedSolids) : default;
        solidContactSides = contacts.BlockingSides;
        solidWallJumpSide = contacts.WallJumpSide;
        carriedUp = contacts.CarriesUp;
    }

    /// <summary>End a controller's exclusion from the player's movement sweep.
    /// Subsequent contact probes use the sprite's current position.</summary>
    public void ResumeSolidCollision(Sprite solid) => controllerResolvedSolids.Remove(solid);

    internal override void AddIgnoredSolidSprites(EntitySet<Sprite> solids)
    {
        if (CanUseSolidContacts)
            solids.UnionWith(controllerResolvedSolids);
    }

    public override bool BlockedLeft => HasSolidContact(Direction.LEFT) || base.BlockedLeft;
    public override bool BlockedRight => HasSolidContact(Direction.RIGHT) || base.BlockedRight;
}

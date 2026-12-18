namespace XSharp.Engine.Entities;

public partial class Player
{
    // Sample once before player AI. Actors update later, so changing contacts
    // cannot leak into this update's physics in the legacy dispatcher order.
    // Enum fields participate in the ordinary player save-state serialization.
    private Direction solidContactSides, solidWallJumpSide;
    private EntitySet<Sprite> controllerResolvedSolids = new();

    private bool CanUseSolidContacts => CheckCollisionWithSolidSprites && !NoClip &&
        !PlayerSpawning && !Dying && !IsCaptured && MountedVehicle == null;
    private bool HasSolidContact(Direction side) => CanUseSolidContacts && (solidContactSides & side) != 0;
    private Direction SolidWallJumpSide => CanUseSolidContacts ? solidWallJumpSide : Direction.NONE;
    private Direction PreviousHorizontalContact => originalWallContact |
        (CanUseSolidContacts ? solidContactSides & Direction.BOTH_HORIZONTAL : Direction.NONE);

    internal void RefreshSolidContacts()
    {
        if (Engine.Paused) return;
        controllerResolvedSolids.Clear();
        var contacts = CanUseSolidContacts ? Engine.GetPlayerSolidContact(this, controllerResolvedSolids) : default;
        solidContactSides = contacts.BlockingSides;
        solidWallJumpSide = contacts.WallJumpSide;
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

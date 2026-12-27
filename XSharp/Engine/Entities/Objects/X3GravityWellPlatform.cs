using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

/// <summary>Catfish's $37 platform keeps its enemy record outside the camera.
/// Its stationary top face supports the player. Charged motion and artwork
/// require separate controllers.</summary>
public sealed class X3GravityWellPlatform : Sprite, IPlayerSolidContactSource
{
    [XSharp.Serialization.NamedSnapshotOnly] private Vector restingOrigin;
    [XSharp.Serialization.NamedSnapshotOnly] private bool initialized;
    [XSharp.Serialization.NamedSnapshotOnly] private bool suspended;
    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<Player> rider;

    // An imported owner that we cannot restore still prevents a later
    // camera crossing from starting a second, stationary instance.
    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal bool UnresolvedImportedOwner { get; set; }

    public override bool CanSpawnFromProximity() =>
        !UnresolvedImportedOwner && base.CanSpawnFromProximity();

    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Static = Invincible = true;
        Visible = Animating = false;
        KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = CheckTouchingEntities = false;
        restingOrigin = Origin;
        initialized = suspended = false;
        rider = null;
    }

    internal void ResumeStationary()
    {
        // The imported 02/00 record already completed $01:CBBB..CBE6.
        restingOrigin = Origin;
        initialized = true;
    }

    public PlayerSolidContact GetPlayerSolidContact(Player player) =>
        new(player != null && rider?.Target == player ? Direction.DOWN : Direction.NONE);

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        rider = null;
        if (suspended || !UseX3CameraEventSlot || CameraEventSlotAddress == 0) return;
        // A charged field requests a separate rise, hold and return. A zero
        // speed after that request does not prove that the deck is back home.
        if (Origin != restingOrigin || Velocity != Vector.NULL_VECTOR || ChargedFieldActive())
        {
            suspended = true;
            return;
        }
        if (!initialized)
        {
            initialized = true;
            return;
        }
        if (Engine.Player is not { Alive: true, MarkedToRemove: false, Dying: false, NoClip: false,
                PlayerSpawning: false, IsCaptured: false, MountedVehicle: null, CheckCollisionWithSolidSprites: true } player ||
            player.Health <= 0 || !ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(player)))
            return;

        // $01:CC73 -> $01:CCBB presets $80, then $04:BFAE uses $06:C5D4.
        // Only the top branch at $04:C01E sets the actor's support bit.
        int x = player.Origin.X.Floor(), y = player.Origin.Y.Floor();
        var box = player.Hitbox;
        var target = new X3CapsuleCollisionControl.Rectangle(
            (short)(box.Center.X.Floor() - x), (short)(box.Center.Y.Floor() - y),
            (byte)(box.Width.Floor() / 2), (byte)(box.Height.Floor() / 2));
        var overlap = X3CapsuleCollisionControl.Intersect(
            unchecked((ushort)Origin.X.Floor()), unchecked((ushort)Origin.Y.Floor()), new(0, 0, 32, 16),
            unchecked((ushort)x), unchecked((ushort)y), target);
        var step = X3CapsuleCollisionControl.Resolve(overlap, suppressCrush: true);
        if (!step.Rider) return;
        if (step.DeltaY != 0) player.Origin += (0, step.DeltaY);
        rider = Engine.Entities.GetReferenceTo(player);
    }

    private bool ChargedFieldActive()
    {
        foreach (var entity in Engine.Entities)
            if (entity is X3GravityWellWeapon { Alive: true, MarkedToRemove: false, Charged: true, FieldActive: true } &&
                ReferenceEquals(Engine.EntityLayout(this), Engine.EntityLayout(entity)))
                return true;
        return false;
    }
}

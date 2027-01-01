using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>
/// X2 USA $08:FD4C. This positive, non-drawing projectile owns a slot even
/// outside mode eight. Displacement precedes the next small-slot visit.
/// </summary>
public sealed class X2WeatherHelper : Entity
{
    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<Entity>? unboundedOwner;

    internal void Bind(Entity owner, ushort address)
    {
        Restore(address, 0);
        if (address == 0) unboundedOwner = Engine.Entities.GetReferenceTo<Entity>(owner);
    }

    internal ushort OwnerSlot { get; private set; }
    internal byte Response { get; private set; }

    internal void Restore(ushort owner, byte response)
    {
        OwnerSlot = owner;
        Response = response;
    }

    // $08:FD8A changes the player's 24-bit X before $08:C314 tests
    // support. Join the pre-motion pass, not the weather owner's visit.
    protected override bool UpdateBeforePlayerMotion => true;
    // The projectile visit precedes the weather owner's small-pool visit.
    public override int ControllerPriority => 99;
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        Response = 0;
        var owner = OwnerSlot == 0 ? unboundedOwner?.Target : IX2WeatherSource.AtAddress(OwnerSlot);
        if (owner is not IX2WeatherSource weather || !owner.Alive || owner.MarkedToRemove)
        {
            Kill();
            return;
        }
        if (!weather.MovesAir || Engine.Player is not { Alive: true } player ||
            (player.Health.Floor() & 0x7F) == 0 || player.WallJumping || player.WallSliding ||
            player.IsGroundArmFiring || player.Velocity == Vector.NULL_VECTOR)
            return;
        // $08:FD8A subtracts directly from the 24-bit position. No
        // additional velocity, terrain probe or change to either speed.
        player.Origin -= new Vector(FixedSingle.FromSubpixels(128), 0);
    }
}

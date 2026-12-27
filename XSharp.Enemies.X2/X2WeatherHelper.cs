using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>
/// X2 USA $08:FD4C. This positive, non-drawing projectile owns a slot even
/// outside mode eight. Only its link, response and lifetime are modeled here.
/// The player displacement during high weather is not part of this controller.
/// </summary>
public sealed class X2WeatherHelper : Entity
{
    internal ushort OwnerSlot { get; private set; }
    internal byte Response { get; private set; }

    internal void Restore(ushort owner, byte response)
    {
        OwnerSlot = owner;
        Response = response;
    }

    public override bool UpdateAfterCamera => true;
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
        if (!X2WeatherSlots.HasOwner(Engine, OwnerSlot))
            Kill();
    }
}

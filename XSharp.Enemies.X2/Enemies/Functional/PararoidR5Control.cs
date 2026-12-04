using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Serializable actor state and optional player input interference. The old body
/// keeps its saved field layout and never owns the player's global input lock.</summary>
internal sealed class PararoidR5Control : Entity, IPlayerInputEffect, IEntityUpdateOwner
{
    public Entity UpdateOwner => Body?.Target;
    internal EntityReference<PararoidR5> Body { get; private set; } = null!;
    internal PararoidR5Motion Motion { get; private set; } = null!;
    internal Keys Physical
    {
        get; private set;
    }
    internal Keys PreviousPhysical
    {
        get; private set;
    }
    internal void Initialize(PararoidR5 body)
    {
        Body = Engine.Entities.GetReferenceTo(body);
        Motion = new(body.Origin, body.Subtype);
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }
    protected override void OnThink()
    {
        base.OnThink();
        if (Body.Target is not { Alive: true, MarkedToRemove: false })
            Kill();
    }
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    public void ReadPhysicalInput(Player player, Keys physical)
    {
        if (player != Engine.Player)
            return;
        PreviousPhysical = Physical;
        Physical = physical;
    }
    public PlayerInputOverlay GetInputOverlay(Player player)
    {
        return player == Engine.Player &&
        Body.Target is { Alive: true, MarkedToRemove: false, IsCrystallized: false } ? new(Motion.ForcedHeld, Motion.ForcedPressed) : default;
    }
}

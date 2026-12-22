using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

// X1 $3A runs in the small-effect pass before the type 2 markers.
internal sealed class PowerPlantPulse : Entity, IX1SmallPoolEffect
{
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    internal EntityReference<PowerPlantLight> Area { get; set; }
    public int NativeSlot { get; internal set; }
    internal EntityReference<PowerPlantLight> Owner { get; set; }
    internal PowerPlantLightControl Control { get; private set; } = new();
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + NativeSlot;
    protected override bool AutomaticallyRetireOffscreen => false;
    private bool outage;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false } || Area?.Target is not { } area)
        {
            Kill();
            return;
        }
        outage = !string.IsNullOrEmpty(area.OutageWeapon) && Engine.HasStageWeapon(area.OutageWeapon);
        Control.Initialize(outage);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false } || Area?.Target is not { } area)
        {
            Kill();
            return;
        }
        if (FrameCounter == 0 || Engine.Player is not { Alive: true } player) return;
        int x = player.Origin.X.Floor();
        bool inside = outage ? x >= area.OutageLeft && x < area.OutageRight
            : x >= area.DarkLeft && x < area.DarkRight;
        Control.Advance(inside, outage, player.Dying || player.Health <= 0);
    }
}

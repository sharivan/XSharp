using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Power plant area marker. The lighter and darker routes share the
/// same controller and use independent horizontal limits.</summary>
[Entity("env_power_plant_light")]
public sealed class PowerPlantLight : LogicalEntity
{
    // Markers on the same circuit are alternate entry points, including
    // checkpoint starts. The first admitted marker manages every region.
    [Property] public string Circuit { get; set; } = string.Empty;
    [Property] public int ActivationLeft { get; set; }
    [Property] public int ActivationRight { get; set; }
    [Property] public int DarkLeft { get; set; }
    [Property] public int DarkRight { get; set; }
    [Property] public int OutageLeft { get; set; }
    [Property] public int OutageRight { get; set; }
    [Property] public string OutageWeapon { get; set; } = "storm_tornado";
    [Property] public Vector EffectOrigin { get; set; }
    private EntityReference<PowerPlantPulse> pulse;
    public int Subtraction => Enabled && Alive && !MarkedToRemove &&
        pulse?.Target is { Alive: true, MarkedToRemove: false } active ? active.Control.Subtraction : 0;

    // $80:8270/8277/827E send the previous $CB..CD before the next $3A
    // dispatch. The late effect can run before or after drawing depending
    // on the physics profile. Presentation-only draws must reuse this value.
    [XSharp.Serialization.NamedSnapshotOnly] private int? displayedSubtraction;
    internal int DisplayedSubtraction => Enabled && Alive && !MarkedToRemove
        ? displayedSubtraction ?? Subtraction : 0;

    protected override bool OnPreThink()
    {
        if (!base.OnPreThink()) return false;
        displayedSubtraction = Subtraction;
        return true;
    }

    protected override bool AutomaticallyRetireOffscreen => false;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 250;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<PowerPlantPulse>();
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
    }

    public override bool CanSpawnFromProximity()
    {
        if (!base.CanSpawnFromProximity()) return false;
        if (!string.IsNullOrEmpty(Circuit))
            foreach (var marker in Engine.PowerPlantLights)
                if (marker != this && marker.Circuit == Circuit && !marker.MarkedToRemove &&
                    (marker.Alive || marker.Spawning))
                    return false;
        return true;
    }

    private PowerPlantLight FindArea(int x)
    {
        if (x >= ActivationLeft && x < ActivationRight) return this;
        if (!string.IsNullOrEmpty(Circuit))
            foreach (var area in Engine.PowerPlantLights)
                if (area.Circuit == Circuit && area.Enabled && x >= area.ActivationLeft && x < area.ActivationRight)
                    return area;
        return null;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Player is not { Alive: true } player) return;
        int x = player.Origin.X.Floor();
        var area = Enabled ? FindArea(x) : null;
        if (area == null)
        {
            Release();
            return;
        }
        if (pulse?.Target is { MarkedToRemove: false } current && (current.Alive || current.Spawning))
        {
            if (current.Area?.Target == area) return;
            Release();
        }

        if (Engine.FindFreeX1SmallEffectSlot(Engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES) is not int slot ||
            !Engine.Entities.TryCreate<PowerPlantPulse>(out pulse))
            return;
        var effect = pulse.Target;
        effect.Owner = this;
        effect.Area = area;
        effect.NativeSlot = slot;
        effect.Origin = area.EffectOrigin;
        Engine.RetainX1SmallEffectPosition(effect, slot);
        effect.Spawn();
    }

    private void Release()
    {
        pulse?.Target?.Kill();
        pulse = null;
    }

    protected override void OnDeath()
    {
        Release();
        base.OnDeath();
    }
}

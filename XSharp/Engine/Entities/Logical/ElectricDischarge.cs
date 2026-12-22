using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Camera-activated source of independent, delayed electric arcs.</summary>
[Entity("env_electric_discharge")]
public sealed class ElectricDischarge : LogicalEntity
{
    private ElectricDischargeControl control = new();
    [Property] public Direction TravelDirection { get; set; } = Direction.LEFT;
    [Property] public byte Interval { get; set; } = 64;
    [Property] public byte LaunchDelay { get; set; } = 64;
    [Property] public string DisabledByWeapon { get; set; } = string.Empty;
    public byte Remaining => control.Remaining;
    protected override bool AutomaticallyRetireOffscreen => false;
    public override int ControllerPriority => -1;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<ElectricArc>();
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        control.Reset();
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (DisabledByWeapon.Length != 0 && Engine.HasStageWeapon(DisabledByWeapon))
        {
            Kill();
            return;
        }
        if (Enabled && FrameCounter != 0)
            control.Advance(Interval, Emit);

        var camera = Engine.Camera;
        if ((uint)(Origin.X.Floor() - camera.Left.Floor() + 64) >= camera.Width.Floor() + 128 ||
            (uint)(Origin.Y.Floor() - camera.Top.Floor() + 64) >= camera.Height.Floor() + 128)
            RetireForProximity();
    }

    private bool Emit()
    {
        if (TravelDirection is not (Direction.LEFT or Direction.RIGHT or Direction.UP or Direction.DOWN))
            return false;
        var slots = Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15) : null;
        if (slots is { Pool.HasFree: false } || !Engine.Entities.TryCreate<ElectricArc>(out var reference))
            return false;

        var arc = reference.Target;
        arc.Origin = Origin.RoundToFloor();
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(arc, out var slot))
                throw new System.InvalidOperationException("Enemy slot changed during discharge allocation.");
            arc.CameraEventSlotAddress = slot.Address;
            arc.Origin = slot.ApplyFractions(arc.Origin);
        }
        arc.Control.Initialize(arc.Origin, TravelDirection, LaunchDelay);
        arc.Spawn();
        return true;
    }
}

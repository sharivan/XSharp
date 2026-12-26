using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>Owns an X1 $1E placement for as long as the marker remains in the camera's live area.</summary>
[Entity("logic_slide_cannon_spawner")]
public sealed class SlideCannonSpawner : Entity, IX1CameraEventController
{
    [Property] public bool FacesRight { get; set; } = true;

    private int remaining;
    private bool linked;
    private static bool Bounded => Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X1;

    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 300 + (CameraEventSlotAddress == 0 ? 0 : (CameraEventSlotAddress - 0x1D08) / 16);
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<SlideCannonBase>();
        Engine.PrecacheEntityAssets<SlideCannon>();
        Engine.PrecacheEntityAssets<SlideCannonAnchor>();
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        remaining = 2;
        linked = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        int x = Origin.X.Floor() - Engine.Camera.Left.Floor();
        int y = Origin.Y.Floor() - Engine.Camera.Top.Floor();
        if (x is < -64 or >= 320 || y is < -64 or >= 288)
        {
            RetireForProximity();
            return;
        }

        // $82:FE93 consumes the attempt before checking for a vacancy.
        // A failed platform defers the gun until the next update.
        while (remaining > 0)
        {
            bool platform = --remaining == 1;
            if (!(platform ? TryPlace<SlideCannonBase>(32, 0) : TryPlace<SlideCannon>(48, 16)))
                break;
        }

        if (!linked)
            linked = TryLink();
    }

    private bool TryPlace<T>(int dx, int dy) where T : SlideCannonPart, new()
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return false;
        var pool = Bounded ? SnesObjectPoolController.GetOrCreate(Engine, 0x0E68, 64, 15) : null;
        if (pool is { Pool.HasFree: false } || !Engine.Entities.TryCreate<T>(out var reference))
            return false;

        var part = reference.Target;
        part.Origin = Origin.RoundToFloor() + (FacesRight ? -dx : dx, -dy);
        part.FacesRight = FacesRight;
        part.Emitter = Engine.Entities.GetReferenceTo(this);
        part.OwnerAddress = CameraEventSlotAddress;
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(part, out var slot))
                throw new InvalidOperationException("Slide Cannon slot changed during allocation.");
            part.Origin = slot.ApplyFractions(part.Origin);
        }
        part.Spawn();
        return true;
    }

    private bool TryLink()
    {
        // The small pool may need one additional slot for its own controller.
        if (Bounded && Engine.Entities.Count == Consts.MAX_ENTITIES - 1 &&
            !Engine.Entities.OfType<SnesObjectPoolController>().Any(c => c.StartAddress == 0x1928))
            return false;
        if (Engine.FindFreeX1SmallEffectSlot(Bounded ? 31 : Consts.MAX_ENTITIES) is not int index ||
            !Engine.Entities.TryCreate<SlideCannonAnchor>(out var reference))
            return false;
        var anchor = reference.Target;
        anchor.Origin = Origin.RoundToFloor() + (-36, -8);
        anchor.Emitter = Engine.Entities.GetReferenceTo(this);
        anchor.OwnerAddress = CameraEventSlotAddress;
        anchor.NativeSlot = index;
        Engine.RetainX1SmallEffectPosition(anchor, index);
        anchor.Spawn();
        return true;
    }

    // $87:B269 and $87:F509 check the active event kind at an address, not
    // the identity of the placement that held the address at creation.
    internal static bool IsActive(EntityReference<SlideCannonSpawner> reference, ushort address)
    {
        if (reference?.Target is { Alive: true, MarkedToRemove: false } owner &&
            (address == 0 || address == owner.CameraEventSlotAddress))
            return true;
        return address != 0 && Engine.Entities.OfType<SlideCannonSpawner>().Any(candidate =>
            (candidate.Alive || candidate.Spawning) && !candidate.MarkedToRemove && candidate.CameraEventSlotAddress == address);
    }
}

// $38 linked mode occupies its own slot even when both regular children fail.
// Only the lifetime and position are known. No substitute art is drawn.
internal sealed class SlideCannonAnchor : Entity, IX1SmallPoolEffect
{
    internal EntityReference<SlideCannonSpawner> Emitter;
    internal ushort OwnerAddress;
    public int NativeSlot { get; internal set; }
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + NativeSlot;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnThink()
    {
        base.OnThink();
        if (!SlideCannonSpawner.IsActive(Emitter, OwnerAddress))
            Kill();
    }
}

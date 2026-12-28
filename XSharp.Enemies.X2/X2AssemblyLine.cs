using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>$04:DC0E. Both camera markers request the same type-2 controller.</summary>
internal sealed class X2AssemblyMarker : Entity, IX2CameraControllerPlacement
{
    private int state;
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    private int Slot => CameraEventSlotAddress == 0 ? 0 : (CameraEventSlotAddress - 0x1D18) / 16;
    public override int ControllerPriority => 300 + Slot;

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<X2AssemblyLine>();
        Engine.PrecacheEntityAssets<AssemblyBelt>();
        Engine.PrecacheEntityAssets<Scrambler>();
        Engine.PrecacheEntityAssets<AssemblyCover>();
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
        Engine.PrecacheNativeSoundContext(OriginalGame.X2, "Song-19");
    }

    internal static Entity PlaceNative(BaseEngine engine, Vector origin)
    {
        X2EnemyFactories.EnsureDispatcher(engine);
        X2AssemblyMarker marker = engine.Entities.Create<X2AssemblyMarker>(new { Origin = origin, SpawnOnCameraColumn = true });
        marker.Place();
        return marker;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        state = 0;
        KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (state == 0)
        {
            state = Engine.Entities.OfType<X2AssemblyLine>().Any(line =>
                (line.Alive || line.Spawning) && !line.MarkedToRemove) ? 4 : 2;
            return;
        }
        if (state == 4)
        {
            Kill();
            return;
        }

        var events = SnesObjectPoolController.X2StageControllers(Engine);
        if (!events.Pool.HasFree || !Engine.Entities.TryCreate<X2AssemblyLine>(out var reference))
            return;
        var child = reference.Target;
        if (!events.TryReserveUntilDeath(child, out var slot))
            throw new InvalidOperationException("Factory event slot changed during admission.");
        child.Origin = Origin;
        // The event bank walks upward. A recycled earlier record waits for the next pass.
        child.Initialize(slot.Address == 0 ? Slot + 1 : (slot.Address - 0x1D18) / 16, Slot);
        child.Spawn();
        state = 4;
    }
}

/// <summary>$04:DB31. A batch must fit in its entirety. Its children outlive the event.</summary>
internal sealed class X2AssemblyLine : Entity
{
    private int slot;
    private bool pending;
    internal int Group { get; private set; }
    internal int Remaining { get; private set; }
    public override int ControllerPriority => 300 + slot;
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;

    [Precache]
    internal static void Precache() { }

    internal void Initialize(int childSlot, int parentSlot)
    {
        slot = childSlot;
        pending = childSlot <= parentSlot;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        if (!pending) ResetLine();
    }

    private void ResetLine()
    {
        pending = false;
        Group = Remaining = 0;
        X2EnemyFactories.EnsureDispatcher(Engine).ScramblerCount = 0;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (pending)
        {
            ResetLine();
            return;
        }

        if (Remaining == 0)
        {
            if (TryStartBatch()) Remaining = 300;
        }
        else if (--Remaining == 0)
            Group = (Group + 1) & 15;
        if (Engine.Player?.PixelOrigin.X.Floor() is < 5376 or >= 6400)
            Kill();
    }

    private bool TryStartBatch()
    {
        var items = SnesObjectPoolController.GetOrCreate(Engine, 0x1518, 48, 16);
        // Preflight is equivalent to $04:DBC7 rolling back every partial reservation.
        if (items.Pool.FreeCount < 5 || Engine.Entities.Count + 5 > Consts.MAX_ENTITIES) return false;
        var batch = new AssemblyBatch { Index = Group };
        for (int i = 0; i < 5; i++)
        {
            AssemblyBelt item = Engine.Entities.Create<AssemblyBelt>();
            if (!items.TryReserveUntilDeath(item, out var allocated))
                throw new InvalidOperationException("Factory item capacity changed during admission.");
            item.Initialize(new AssemblyMotion(i, batch), allocated.Address == 0 ? i : (allocated.Address - 0x1518) / 48);
            item.Spawn();
        }
        return true;
    }
}

using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher
{
    private static void StartRoad()
    {
        // The road marker occupies a real small slot before either bike.
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (!pool.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        X2IntroRoad road = Engine.Entities.Create<X2IntroRoad>();
        if (!pool.TryAllocate(road.Index, out var slot))
            throw new InvalidOperationException("Small object allocation changed during the road setup.");
        road.Start(slot);
    }
}

/// <summary>Stage zero $12, $04:D722. The two bands are built from the
/// last published scroll before the controller tests for the handoff.</summary>
internal sealed class X2IntroRoad : Entity
{
    private SnesObjectSlot slot;
    internal ushort Address => slot.Address;
    internal int Timer { get; private set; }
    internal bool Enabled { get; private set; }
    internal byte Signals { get; private set; }
    internal int Horizon { get; private set; }
    internal int Upper { get; private set; }
    internal int Lower { get; private set; }
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 200 + (slot.Address == 0 ? 0 : (slot.Address - 0x1818) / 32);

    internal void Start(SnesObjectSlot allocated)
    {
        slot = allocated;
        Origin = slot.ApplyFractions((128, 640));
        Spawn();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = KillOnOffscreen = false;
        Enabled = true;
        Timer = Signals = 0;
        ReadBands();
    }

    private void ReadBands()
    {
        int left = Engine.Camera.EventScroll.X.Floor();
        Horizon = 0x298 - Engine.Camera.EventScroll.Y.Floor();
        Upper = left >> 1;
        Lower = left << 1;
    }

    protected override void OnThink()
    {
        base.OnThink();
        ReadBands();
        if (Engine.Player.Origin.X.Floor() >= 0x10C0)
        {
            if (Enabled)
            {
                Enabled = false;
                Timer = 60;
                var prior = Engine.CameraConstraintsBox;
                Engine.SetCameraConstraints(Engine.CameraConstraintsOrigin, Engine.CameraConstraints.ToArray(),
                    new CameraConstraintRequest(0x1040, prior.Right, prior.Top, prior.Bottom, CameraConstraintEdges.Left));
                return;
            }
            if (--Timer != 0) return;
            Kill();
        }
        int x = Engine.Camera.EventScroll.X.Floor();
        if (x >= 0xE80) Signals |= 0x10;
        if (x >= 0xF00) Signals |= 0x20;
    }

    protected override void OnDeath()
    {
        SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool.Release(Index, Origin);
        base.OnDeath();
    }
}

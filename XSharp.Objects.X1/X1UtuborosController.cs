using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

public sealed partial class X1ObjectsModule
{
    private static void RegisterUtuboros(EnemyContentRegistry registry)
    {
        foreach (bool horizontal in new[] { false, true })
            registry.RegisterEntityFactory(horizontal ? "logic_utuboros_horizontal" : "logic_utuboros_vertical",
                (engine, origin) =>
                {
                    var controller = engine.Entities.Create<X1UtuborosController>(
                        new { Origin = origin, Horizontal = horizontal, SpawnOnCameraColumn = true }).Target;
                    controller.Place(respawnable: false);
                    return controller;
                });
    }
}

// $82:FE49. Two distinct controller visits follow the regular actor pass.
public sealed class X1UtuborosController : Entity, IX1CameraEventController, IMovieActorState
{
    public bool Horizontal { get; set; }
    public bool Cleared { get; private set; }
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 300 + (CameraEventSlotAddress == 0 ? 0 : (CameraEventSlotAddress - 0x1D08) / 16);
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    object IMovieActorState.DescribeMovieActor() => new { Horizontal, Cleared };

    [Precache]
    internal static void Precache()
    {
        Engine.PrecacheEntityAssets<X1Utuboros>();
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        Cleared = false;
        KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        if (!Cleared)
        {
            var slots = Engine.UseOriginalObjectSlots
                ? SnesObjectPoolController.GetOrCreate(Engine, 0xE68, 64, 15).Pool : null;
            // $84:A187 clears only the regular bank. Stage objects, shots
            // and small effects retain their separate owners.
            foreach (var actor in Engine.Entities)
                if (actor.Alive && (slots != null ? slots.TryGetOwnedSlot(actor.Index, out _) :
                    actor is Enemy and not IX1StageObject and not IX1SmallPoolEffect))
                    actor.Kill();
            Cleared = true;
            return;
        }
        X1OceanActors.Create<X1Utuboros>(Engine, Origin, new { Horizontal });
        Kill();
    }
}

/// <summary>Dynamic event $12 at $82:FDC6. The event pass follows the
/// small effects, so the first motion of each grain belongs to the next tick.</summary>
public sealed class X1UtuborosSandEmitter : Entity, IX1CameraEventController, IMovieActorState
{
    public int EventSlot { get; internal set; }
    private int remaining;
    public override bool UpdateAfterCamera => true;
    public override int ControllerPriority => 300 + EventSlot;
    protected override bool ContactsEnabledByDefault => false;
    protected override bool AutomaticallyRetireOffscreen => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    object IMovieActorState.DescribeMovieActor() => new { EventSlot, remaining };

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        remaining = 120;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Engine.Paused) return;
        if (--remaining == 0)
        {
            Kill();
            return;
        }
        if ((X1Utuboros.Clock & 7) != 0) return;
        var grain = X1OceanActors.CreateSmall<X1AnglergeSand>(Engine, PixelOrigin, i => new { NativeSlot = i });
        if (grain is not null)
        {
            grain.Target.Origin += (Engine.RNG.NextValue() & 31, 0);
            grain.Target.Visible = false;
        }
    }
}

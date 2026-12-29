using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X3.GravityBeetleControl;

namespace XSharp.Bosses.X3;

/// <summary>Admission and cleanup for the three X3 projectile $22 roles.</summary>
[XSharp.Serialization.Serializable]
public sealed class GravityBeetleProjectiles
{
    public Body.Input Prepare(Body.Input input) => Prepare(input, X3BossProjectiles.FreeSlots());

    // $13:F83A consumes the attempt. Failed field allocation still sets the
    // body's latch, so the absence of a field entity cannot imply FieldCleared.
    public Body.Input Prepare(Body.Input input, int freeSlots) =>
        input with { ProjectilePoolFull = freeSlots <= 0 };

    public bool Launch(GravityBeetle body, Body.Projectile? request)
    {
        if (request is not { Allocated: true } shot ||
            !X3BossProjectiles.TryCreate(shot.Origin, out GravityBeetleProjectile actor))
            return false;
        actor.Launch(body, shot with { Origin = actor.Origin });
        return true;
    }

    // Forced removal only. On a normal defeat $08:A6FF and $08:A714 own
    // the final projectile passes and the field window closes separately.
    public void Interrupt(GravityBeetle body)
    {
        foreach (var shot in Entity.Engine.Entities.OfType<GravityBeetleProjectile>().ToArray())
            if (shot.Owner == body && !shot.MarkedToRemove)
                shot.Kill();
        foreach (var effect in Entity.Engine.Entities.OfType<GravityBeetleFieldEffect>().ToArray())
            if (effect.Owner == body && !effect.MarkedToRemove)
                effect.Kill();
    }
}

/// <summary>Lifetime of the $23/0 small effect at $01:D175. The field itself has no timeout.</summary>
[XSharp.Serialization.Serializable]
public sealed class GravityBeetleFieldWindow
{
    public int Expansion { get; private set; } = 80;
    public int Closing { get; private set; }

    // $06:DA01..DA1B. $01:D175 writes both directions from the center.
    // $01:D1F2 widens each edge by one pixel for 80 visits. The first
    // arithmetic wraps at eight bits. Movement afterwards saturates.
    private static ReadOnlySpan<byte> Insets =>
        [64, 56, 48, 40, 36, 32, 28, 24, 22, 20, 18, 17, 15, 14, 12, 11,
         10, 9, 8, 7, 6, 6, 5, 5, 4, 4, 4];

    private static int CloseDuration(int x) =>
        System.Math.Max(1, x - System.Math.Max(0, ((x + 4) & 255) - 80));

    public (byte Left, byte Right) Edges(int centerX, int centerY, int row)
    {
        if ((uint)row > 88) return (255, 0);
        int x = centerX & 255, distance = System.Math.Abs(row - (centerY & 255));
        int left = 255, right = 0;
        if (distance < Insets.Length)
        {
            int inset = Insets[Insets.Length - 1 - distance];
            left = (x + inset) & 255;
            right = (x - inset) & 255;
        }
        int opened = 80 - Expansion;
        int closed = Closing > 0 ? CloseDuration(x) - Closing : 0;
        return ((byte)System.Math.Min(255, System.Math.Max(0, left - opened) + closed),
                (byte)System.Math.Max(0, System.Math.Min(255, right + opened) - closed));
    }

    /// <summary>Return true on the dispatch that releases the slot.</summary>
    public bool Advance(int centerX, bool defeated)
    {
        if (Expansion > 0)
        {
            Expansion--;
            return false;
        }
        if (Closing > 0) return --Closing == 0;
        if (defeated)
        {
            // $01:D21B polls only after expansion. The arena's center line
            // starts at low X + 4 and moves left for 80 updates, saturating at 0.
            Closing = CloseDuration(centerX & 255);
        }
        return false;
    }
}

/// <summary>Reserves the independent small-effect slot and issues its initialization sound.</summary>
public sealed class GravityBeetleFieldEffect : Entity, IBackgroundWindowSource
{
    private EntityReference<GravityBeetle> owner;
    internal GravityBeetle? Owner => owner?.Target;
    public GravityBeetleFieldWindow Window { get; private set; } = new();
    public (byte Left, byte Right) BackgroundWindow(int row) =>
        Window.Edges(Origin.X.Floor(), Origin.Y.Floor(), row);

    public override bool UpdateAfterCamera => true;
    public override bool InitializeInCurrentUpdate => true;

    [Precache]
    internal static void Precache() { }

    internal static void TryStart(GravityBeetle body, Vector center)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var pool = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (pool is { Pool.HasFree: false } ||
            !Engine.Entities.TryCreate<GravityBeetleFieldEffect>(out var reference))
            return;

        var effect = reference.Target;
        effect.owner = Engine.Entities.GetReferenceTo(body);
        effect.Origin = center;
        effect.Spawn();
        if (pool != null && !pool.TryReserveUntilDeath(effect, out _))
            effect.Kill();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = CheckTouchingEntities = false;
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        GravityBeetleProjectile.PlayCue(0x71);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Owner is not { Alive: true, MarkedToRemove: false } body)
        {
            Kill();
            return;
        }

        // A logical entity still gets after-camera callbacks while sprites are frozen.
        if (body.HoldsFieldWindow) return;
        if (Window.Advance(Origin.X.Floor(), body.Exploding || body.Control.State == Body.Phase.Defeated))
            Kill();
    }
}

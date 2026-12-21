using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Camera-driven spray for one or two adjacent rows of leftward current volumes.</summary>
[Entity("env_current_particles")]
public sealed class CurrentParticles : LogicalEntity
{
    [Property] public string UpperCurrent { get; set; }
    [Property] public string LowerCurrent { get; set; }
    [Property] public int MinimumPlayerX { get; set; } = int.MinValue;
    [Property] public int MaximumPlayerX { get; set; } = int.MaxValue;

    [Precache]
    internal static void Precache() => Engine.PrecacheEntityAssets<CurrentParticle>();

    public override bool UpdateAfterCamera => true;
    protected override bool AutomaticallyRetireOffscreen => false;

    // $00:DB07 runs the small-effect pool before $00:DB5D allocates new particles.
    public override int ControllerPriority => 1;

    private TriggerPush Sample(string name, int x, ref int end)
    {
        if (string.IsNullOrEmpty(name) || Engine.Entities.GetEntitiesByTargetName(name) is not { } fields)
            return null;

        TriggerPush selected = null;
        foreach (var actor in fields)
        {
            if (actor is not TriggerPush { Alive: true, Enabled: true, MarkedToRemove: false } field ||
                Engine.EntityLayout(field) != Engine.EntityLayout(this)) continue;
            var bounds = field.Hitbox;
            end = System.Math.Max(end, bounds.Right.Floor());
            if (bounds.Left <= x && x < bounds.Right) selected = field;
        }
        return selected;
    }

    // The last byte of each $06:E06B row is the emission mask.
    internal static int RateMask(FixedSingle speed) =>
        speed <= -8 ? 7 : speed <= -4 ? 15 : speed <= -1 ? 31 :
        speed <= -FixedSingle.HALF ? 63 : 127;

    internal static int HeightOffset(ushort sample, int height) =>
        (height & (height - 1)) == 0 ? sample & (height - 1) : sample % height;

    protected override void OnThink()
    {
        base.OnThink();
        if (!Enabled || Engine.Player is not { Alive: true } player ||
            player.Origin.X < MinimumPlayerX || player.Origin.X >= MaximumPlayerX ||
            Engine.EntityLayout(player) != Engine.EntityLayout(this)) return;

        var camera = Engine.Camera;
        int center = camera.Center.X.Floor(), end = int.MinValue;
        var upper = Sample(UpperCurrent, center, ref end);
        var lower = Sample(LowerCurrent, center, ref end);
        var strip = upper ?? lower;
        if (strip == null || strip.Push.X >= 0) return;

        // $39:BBF2 samples once for both halves, even when X is above the water.
        int top = strip.Hitbox.Top.Floor();
        int height = (lower ?? strip).Hitbox.Bottom.Floor() - top;
        if (height <= 0 || (Engine.RNG.NextValue() & RateMask(strip.Push.X)) != 0) return;
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var slots = Engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40) : null;
        if (slots is { Pool.HasFree: false } || !Engine.Entities.TryCreate<CurrentParticle>(out var reference)) return;

        var particle = reference.Target;
        Vector origin = (System.Math.Min(camera.Right.Floor() + 16, end), top);
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(particle, out var slot))
                throw new System.InvalidOperationException("Current particle slot allocation changed.");
            origin = slot.ApplyFractions(origin);
        }
        // The second random draw only occurs on successful allocation.
        particle.Origin = origin + (0, HeightOffset(Engine.RNG.NextAccumulatorValue(), height));
        particle.Drift = strip.Push.X;
        particle.Spawn();
    }
}

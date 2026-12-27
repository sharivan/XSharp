using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X2;

/// <summary>The optional $2F pilot owns the shared stage fragment sheet and
/// small-object actors. The vehicle can also run with object content alone.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public abstract class RabbitRideArmorEffectsAttribute : Attribute
{
    /// <summary>Return false only for unavailable materials. A full pool
    /// still consumes the request without substituting an unbounded effect.</summary>
    public abstract bool TryStart(BaseEngine engine, RabbitRideArmor armor);
    public abstract void Burst(BaseEngine engine, Vector origin, byte command);
}

public sealed partial class RabbitRideArmor
{
    private bool useFragmentBursts;

    private static RabbitRideArmorEffectsAttribute Effects =>
        Engine.Content.GetDefaultActorType(OriginalGame.X2, 0x2F)?.GetCustomAttribute<RabbitRideArmorEffectsAttribute>();

    private static void PrecacheDestruction()
    {
        if (Engine.Content.GetDefaultActorType(OriginalGame.X2, 0x2F) is { } pilot &&
            pilot.IsDefined(typeof(RabbitRideArmorEffectsAttribute), inherit: false))
            Engine.PrecacheEntityAssets(pilot);
    }

    // $03:89BE runs after the ordinary motion, rider and contact pass.
    private void AdvanceDestruction()
    {
        if (PhaseAge == 0)
        {
            useFragmentBursts = Effects?.TryStart(Engine, this) == true;
            if (!useFragmentBursts && Engine.Entities.Count < Consts.MAX_ENTITIES)
                Engine.SpawnExplosion(Origin, ExplosionEffectSound.ENEMY_DIE_1, OriginalGame.X2);
            return;
        }
        if (!useFragmentBursts)
            return;

        if (PhaseAge == 30)
        {
            // $08:E0F0 always requests sound and the centered burst, even
            // outside the narrower periodic window. Retirement is next tick.
            Effects?.Burst(Engine, Origin.RoundToFloor(), 0x23);
            return;
        }

        // $00:D813, then $08:E10B. Every sixteenth tick a sound draw
        // precedes both position draws. All draws precede slot admission.
        long clock = ILogicClockSource.GetTick(this);
        if ((clock & 7) != 0 ||
            unchecked((ushort) (Origin.X.Floor() - Engine.Camera.Left.Floor() + 64)) >= 384 ||
            unchecked((ushort) (Origin.Y.Floor() - Engine.Camera.Top.Floor() + 64)) >= 352 ||
            Effects is not { } effects)
            return;
        byte sound = 0;
        if ((clock & 15) == 0)
            sound = (byte) ((Random.NextValue() & 1) == 0 ? 0x23 : 0x26);
        // $03:89D9 saves zero after a forced launch and thirteen for an
        // already empty cockpit. $03:8A00 mirrors before subtracting.
        int dx = Control.OccupiedAtBreakup ? -13 : Direction == Direction.RIGHT ? -26 : 0;
        var spread = new Vector(dx + (Random.NextValue() & 31), Random.NextValue() & 31);
        effects.Burst(Engine, Origin.RoundToFloor() + spread, sound);
    }
}

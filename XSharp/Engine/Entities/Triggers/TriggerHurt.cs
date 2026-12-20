using System.Collections.Generic;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Math.Fixed;

namespace XSharp.Engine.Entities.Triggers;

public enum TriggerDamageModel
{
    Normal,
    DoubleForgiveness
}

[Entity("trigger_hurt")]
public class TriggerHurt : ContactTrigger
{
    private readonly Dictionary<int, long> nextDamage = [];

    [Output, XSharp.Serialization.NotSerializable] public event TriggerEvent OnHurt;
    [Output, XSharp.Serialization.NotSerializable] public event TriggerEvent OnHurtPlayer;

    /// <summary>Health units per pulse by default. Negative values restore health.</summary>
    [Property] public FixedSingle Damage { get; set; } = 1;
    [Property] public double DamageInterval { get; set; } = 0.5;

    [Property]
    public bool DamagePerSecond
    {
        get => GetConfigurationValue(nameof(DamagePerSecond), false);
        set => SetConfigurationValue(nameof(DamagePerSecond), value);
    }

    [Property]
    public TriggerDamageModel DamageModel
    {
        get => GetConfigurationValue(nameof(DamageModel), TriggerDamageModel.Normal);
        set => SetConfigurationValue(nameof(DamageModel), value);
    }

    [Property]
    public FixedSingle DamageCap
    {
        get => GetConfigurationValue(nameof(DamageCap), (FixedSingle)20);
        set => SetConfigurationValue(nameof(DamageCap), value);
    }

    /// <summary>Maximum health for receivers without a built-in capacity.</summary>
    [Property]
    public FixedSingle HealingLimit
    {
        get => GetConfigurationValue(nameof(HealingLimit), (FixedSingle)0);
        set => SetConfigurationValue(nameof(HealingLimit), value);
    }

    // Keep the ramp in the existing snapshot dictionary, separate from per-actor cooldowns.
    public long LastPulseFrame
    {
        get => GetConfigurationValue(nameof(LastPulseFrame), -1L);
        private set => SetConfigurationValue(nameof(LastPulseFrame), value);
    }

    public FixedSingle LastPulseDamage
    {
        get => GetConfigurationValue(nameof(LastPulseDamage), (FixedSingle)0);
        private set => SetConfigurationValue(nameof(LastPulseDamage), value);
    }

    [Input]
    public void SetDamage(FixedSingle damage)
    {
        Damage = damage;
        LastPulseFrame = -1;
    }

    private FixedSingle PulseStrength()
    {
        if (DamageModel != TriggerDamageModel.DoubleForgiveness || Damage <= 0 ||
            LastPulseFrame < 0 || FrameCounter - LastPulseFrame > 3 * Consts.TICKRATE)
            return Damage;

        // All occupants hit during the same update see one common strength.
        if (LastPulseFrame == FrameCounter) return LastPulseDamage;
        long cap = System.Math.Max(Damage.RawValue, DamageCap.RawValue);
        return FixedSingle.FromRawValue((int)System.Math.Min(cap, 2L * LastPulseDamage.RawValue));
    }

    protected override void OnSpawn()
    {
        nextDamage.Clear();
        if (LastPulseFrame >= 0) LastPulseFrame = -1;
        base.OnSpawn();
    }

    protected override void ClearContacts()
    {
        base.ClearContacts();
        nextDamage.Clear();
    }

    protected override bool Activate(Entity entity)
    {
        if (Damage == 0 || entity is not Sprite victim || victim.Health <= 0 ||
            nextDamage.TryGetValue(entity.Index, out long next) && FrameCounter < next)
            return false;

        int frames = RefireFrames(DamageInterval);
        nextDamage[entity.Index] = FrameCounter + frames;
        var strength = PulseStrength();
        long raw = strength.RawValue;
        if (DamagePerSecond)
        {
            // Subtract cumulative totals so rounding cannot lose HP every tick.
            long start = FrameCounter % Consts.TICKRATE;
            raw = raw * (start + frames) / Consts.TICKRATE - raw * start / Consts.TICKRATE;
        }

        var before = victim.Health;
        if (raw < 0)
        {
            var limit = victim switch
            {
                Player => Engine.HealthCapacity,
                Boss boss => boss.MaxHealth,
                _ => HealingLimit
            };
            if (limit <= before) return false;
            victim.Health = FixedSingle.FromRawValue((int)System.Math.Min(limit.RawValue, before.RawValue - raw));
        }
        else if (raw > 0)
        {
            // Use the same environmental damage path as spikes.
            victim.Hurt(victim, FixedSingle.FromRawValue((int)System.Math.Min(int.MaxValue, raw)));
        }
        if (victim.Health == before) return false;

        if (DamageModel == TriggerDamageModel.DoubleForgiveness && strength > 0)
        {
            LastPulseFrame = FrameCounter;
            LastPulseDamage = strength;
        }
        return true;
    }

    protected override void OnTrigger(Entity entity)
    {
        if (entity is Player) OnHurtPlayer?.Invoke(this, entity);
        else OnHurt?.Invoke(this, entity);
        base.OnTrigger(entity);
    }

    protected override void OnStopTrigger(Entity entity)
    {
        nextDamage.Remove(entity.Index);
        base.OnStopTrigger(entity);
    }
}

using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X1 small-pool37,82:FA6A..FAE9. The emitter owns allocation and
/// horizontal RNG. This actor consumes one additional word on initialization.</summary>
[Serializable]
public sealed class X1ArmorCapsuleParticleControl
{
    public enum Phase { Initialize, Moving, Retiring, Removed }
    [Serializable]
    public readonly record struct State(byte GrowthStage, Phase Phase, int YRaw, ushort TargetY, short Velocity);
    public readonly record struct Update(bool Draw = false, byte Image = 0, bool Remove = false);
    public State Snapshot { get; private set; }
    public bool Active => Snapshot.Phase != Phase.Removed;
    public X1ArmorCapsuleParticleControl(byte growthStage, ushort y) : this(growthStage, y, 0) { }
    internal X1ArmorCapsuleParticleControl(byte growthStage, ushort y, byte fraction)
    {
        if (growthStage > 7) throw new ArgumentOutOfRangeException(nameof(growthStage));
        Snapshot = new(growthStage, Phase.Initialize, (y << 8) | fraction, unchecked((ushort)(y + 40)), 0);
    }
    public Update Advance(Func<ushort> randomWord)
    {
        if (Snapshot.Phase == Phase.Removed) return default;
        if (Snapshot.Phase == Phase.Retiring)
        {
            Snapshot = Snapshot with { Phase = Phase.Removed }; return new(Remove: true);
        }
        if (Snapshot.Phase == Phase.Initialize)
        {
            ArgumentNullException.ThrowIfNull(randomWord);
            Snapshot = Snapshot with { Phase = Phase.Moving,
                Velocity = unchecked((short)(X1CapsuleParticleData.Velocities[Snapshot.GrowthStage] - (randomWord() & 0x7FF))) };
        }
        // Initialization falls through: test the old integer Y before moving.
        // Animation3 is selected once; its image12 clock is not advanced.
        var motion = CapsuleParticleMotion.Advance(Snapshot.YRaw, Snapshot.TargetY, Snapshot.Velocity);
        Snapshot = Snapshot with { Phase = motion.Retire ? Phase.Retiring : Phase.Moving,
            Velocity = motion.Velocity, YRaw = motion.YRaw };
        return new(Draw: true, Image: X1CapsuleParticleData.Image);
    }
    public void Restore(State state)
    {
        if (state.GrowthStage > 7 || !Enum.IsDefined(state.Phase) || state.YRaw is < 0 or > 0xFFFFFF ||
            state.Phase == Phase.Initialize && (state.Velocity != 0 ||
                state.TargetY != unchecked((ushort)((state.YRaw >> 8) + 40))))
            throw new ArgumentException("Invalid X1 capsule particle snapshot.", nameof(state));
        Snapshot = state;
    }
}

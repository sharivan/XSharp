using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X2 scene-pool39,02:E827..E8A8. Initialization consumes one
/// RNG word and falls through to motion. The emitter owns allocation/X RNG;
/// this component owns wrapping16.8 Y, acceleration and delayed retirement.</summary>
[Serializable]
public sealed class X2ArmorCapsuleParticleControl
{
    public enum Phase { Initialize, Moving, Retiring, Removed }
    [Serializable]
    public readonly record struct State(byte GrowthStage, Phase Phase, int YRaw, ushort TargetY, short Velocity);
    public readonly record struct Update(bool Draw = false, byte Image = 0, bool Remove = false);
    public State Snapshot { get; private set; }
    public bool Active => Snapshot.Phase != Phase.Removed;

    public X2ArmorCapsuleParticleControl(byte growthStage, ushort y)
    {
        if (growthStage > 7) throw new ArgumentOutOfRangeException(nameof(growthStage));
        Snapshot = new(growthStage, Phase.Initialize, y << 8, unchecked((ushort)(y + 40)), 0);
    }

    public Update Advance(Func<ushort> randomWord)
    {
        if (Snapshot.Phase == Phase.Removed) return default;
        if (Snapshot.Phase == Phase.Retiring)
        {
            Snapshot = Snapshot with { Phase = Phase.Removed };
            return new(Remove: true);
        }
        if (Snapshot.Phase == Phase.Initialize)
        {
            ArgumentNullException.ThrowIfNull(randomWord);
            Snapshot = Snapshot with { Phase = Phase.Moving,
                Velocity = unchecked((short)(X2CapsuleParticleData.Velocities[Snapshot.GrowthStage] - (randomWord() & 0x7FF))) };
            // E88E falls through into E892: the initialization update ALSO tests
            // the limit and moves. The actor never advances animation3; image12
            // remains selected for its entire lifetime.
        }
        var motion = CapsuleParticleMotion.Advance(Snapshot.YRaw, Snapshot.TargetY, Snapshot.Velocity);
        Snapshot = Snapshot with { Phase = motion.Retire ? Phase.Retiring : Phase.Moving,
            Velocity = motion.Velocity, YRaw = motion.YRaw };
        // The threshold is tested BEFORE acceleration/motion. The final moved
        // image is drawn; main state04 removes the slot on the following update.
        return new(Draw: true, Image: X2CapsuleParticleData.Image);
    }

    public void Restore(State value)
    {
        if (value.GrowthStage > 7 || !Enum.IsDefined(value.Phase) || value.YRaw is < 0 or > 0xFFFFFF ||
            value.Phase == Phase.Initialize && (value.Velocity != 0 || (value.YRaw & 255) != 0 ||
                value.TargetY != unchecked((ushort)((value.YRaw >> 8) + 40))))
            throw new ArgumentException("Invalid X2 capsule particle state.", nameof(value));
        Snapshot = value;
    }
}

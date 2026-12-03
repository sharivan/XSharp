using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X3 scene-pool actor39,39:B64C..B6C3. The emitter chooses X using
/// one random word; this actor consumes a second word on its first update.
/// Y is a wrapping 16.8 position, and native positive velocity moves upwards.</summary>
[Serializable]
public sealed class X3ArmorCapsuleParticleControl
{
    public enum Phase { Initialize, Moving, Retiring, Removed }
    [Serializable]
    public readonly record struct State(byte GrowthStage, Phase Phase, int YRaw, ushort TargetY, short Velocity);
    public readonly record struct Update(bool Draw = false, byte Image = 0, bool Remove = false);
    public State Snapshot { get; private set; }
    public bool Active => Snapshot.Phase != Phase.Removed;

    public X3ArmorCapsuleParticleControl(byte growthStage, ushort y)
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
                Velocity = unchecked((short)(X3CapsuleParticleData.Velocities[Snapshot.GrowthStage] - (randomWord() & 0x7FF))) };
            // B6A9 falls through into B6AD: the initialization update ALSO tests
            // the limit and moves. The actor never advances animation3; image12
            // remains selected for its entire lifetime.
        }
        var motion = CapsuleParticleMotion.Advance(Snapshot.YRaw, Snapshot.TargetY, Snapshot.Velocity);
        Snapshot = Snapshot with { Phase = motion.Retire ? Phase.Retiring : Phase.Moving,
            Velocity = motion.Velocity, YRaw = motion.YRaw };
        // The threshold is tested BEFORE acceleration/motion. The final moved
        // image is drawn; main state04 removes the slot on the following update.
        return new(Draw: true, Image: X3CapsuleParticleData.Image);
    }

    public void Restore(State value)
    {
        if (value.GrowthStage > 7 || !Enum.IsDefined(value.Phase) || value.YRaw is < 0 or > 0xFFFFFF ||
            value.Phase == Phase.Initialize && (value.Velocity != 0 || (value.YRaw & 255) != 0 ||
                value.TargetY != unchecked((ushort)((value.YRaw >> 8) + 40))))
            throw new ArgumentException("Invalid X3 capsule particle state.", nameof(value));
        Snapshot = value;
    }
}

namespace XSharp.Gameplay;

internal enum X3ParticleAction : byte
{
    NoHealth, Disabled, Released, Spent, Hold, Second, Third, CheckSaber, ClearFlags
}

// $01:84E5..8553. This sample belongs to the effect and uses its
// previous selection even when the charge palette already changed.
internal readonly record struct X3ParticleSample(byte Value, X3ParticleAction Action)
{
    public bool Alive => Action is not (X3ParticleAction.NoHealth or X3ParticleAction.Disabled
        or X3ParticleAction.Released or X3ParticleAction.Spent);

    public static X3ParticleSample Read(int health, byte selection, byte previous, byte counter,
        byte phase, bool upgraded, bool saber)
    {
        if ((health & 127) == 0) return new(counter, X3ParticleAction.NoHealth);
        if (selection == 0x12) return new(counter, X3ParticleAction.Disabled);

        byte value = selection == previous
            ? unchecked((byte)(counter - 1))
            : (byte)System.Math.Min((int)counter, 0x8C);
        if (phase == 12) return new(value, X3ParticleAction.Spent);
        if (phase < 4) return new(value, X3ParticleAction.Released);
        if (value == 0x50) return new(value, X3ParticleAction.Second);
        if (upgraded && value == 0x8C) return new(value, X3ParticleAction.Third);
        if (upgraded && value == 0xC8)
            return new(value, saber ? X3ParticleAction.ClearFlags : X3ParticleAction.CheckSaber);
        return new(value, X3ParticleAction.Hold);
    }
}

using System;
using System.Buffers.Binary;
using XSharp.Gameplay;

namespace XSharp.Engine.Players;

/// <summary>X3 USA $01:84C1. The actor keeps its own previous selection
/// and local sample across changes of weapon and palette.</summary>
[XSharp.Serialization.Serializable]
internal readonly record struct X3ChargeParticleState(byte Stage, byte Flags, byte Sample, byte Selection)
{
    internal bool Active => Stage != 0;

    internal static ushort Cursor(int image) => (ushort)(0xDA89 + 3 * image);

    internal static X3ChargeParticleState Start(byte previousWeapon) => new(1, 0, 0, previousWeapon);

    internal static X3ChargeParticleState Import(ReadOnlySpan<byte> slot)
    {
        if (slot.Length < 32) return default;
        int image = slot[23] & 127;
        if (slot[0] != 0xFF || slot[1] != 1 || slot[10] != 1 || slot[16] is not (0 or 4) ||
            slot[18] != 2 || slot[19] != 1 || slot[22] is < 0x6F or > 0x71 ||
            image >= NativeChargeParticles.Images || BinaryPrimitives.ReadUInt16LittleEndian(slot[20..]) != Cursor(image))
            return new(0, 0, 0, slot[31]);
        return new((byte)(slot[22] - 0x6E), slot[16], slot[30], slot[31]);
    }

    internal X3ChargeParticleState Advance(int health, byte selection, byte counter, byte phase,
        bool upgraded, bool saber)
    {
        if (!Active) return this;
        var sample = X3ParticleSample.Read(health, selection, Selection, counter, phase, upgraded, saber);
        if (!sample.Alive) return this with { Stage = 0 };
        return sample.Action switch
        {
            X3ParticleAction.Second => new(2, 4, sample.Value, selection),
            X3ParticleAction.Third => new(3, 4, sample.Value, selection),
            X3ParticleAction.ClearFlags => new(Stage, 0, sample.Value, selection),
            _ => new(Stage, Flags, sample.Value, selection)
        };
    }
}

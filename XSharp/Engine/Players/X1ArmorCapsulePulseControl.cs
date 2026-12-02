using System;
using System.Collections.Generic;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X1 USA87:CE53..CF37 particle and palette clocks. Source resource160
/// differs from X3's162/D6; the shared counter arithmetic does not select a game.</summary>
[Serializable]
public sealed class X1ArmorCapsulePulseControl
{
    [Serializable]
    public readonly record struct State(byte GrowthStage, byte ParticleRemaining, byte GrowthRemaining,
        byte PalettePeriod, byte PaletteRemaining, byte PaletteCycleRemaining, byte PaletteFrame);
    public readonly record struct Particle(int OffsetX, int OffsetY, byte GrowthStage);
    private byte growthStage, particleRemaining, growthRemaining;
    private byte palettePeriod, paletteRemaining, paletteCycleRemaining, paletteFrame;
    public State Snapshot => new(growthStage, particleRemaining, growthRemaining,
        palettePeriod, paletteRemaining, paletteCycleRemaining, paletteFrame);
    public X1ArmorCapsulePulseControl() => Reset();
    public void Reset()
    {
        growthStage = 1; particleRemaining = growthRemaining = 8;
        palettePeriod = paletteRemaining = 8; paletteCycleRemaining = 3; paletteFrame = 0;
    }
    public IReadOnlyList<Particle> AdvanceParticles(bool receding, Func<bool> tryAllocate, Func<ushort> randomWord)
    {
        ArgumentNullException.ThrowIfNull(tryAllocate); ArgumentNullException.ThrowIfNull(randomWord);
        if (!ArmorCapsulePulseClock.Particles(ref growthStage, ref particleRemaining, ref growthRemaining, receding))
            return Array.Empty<Particle>();
        var particles = new List<Particle>(4);
        for (int i = 0; i < 4; i++)
        {
            if (!tryAllocate()) break;
            particles.Add(new((randomWord() & 31) - 16, -24, growthStage));
        }
        return particles;
    }
    public ushort? AdvancePalette(bool receding) => ArmorCapsulePulseClock.Palette(
        ref palettePeriod, ref paletteRemaining, ref paletteCycleRemaining, ref paletteFrame, receding, 0x160);
    public void Restore(State value)
    {
        if (value.GrowthStage is < 1 or > 7 || value.ParticleRemaining is < 1 or > 8 ||
            value.GrowthRemaining is < 1 or > 8 || value.PalettePeriod is < 1 or > 8 ||
            value.PaletteRemaining is < 1 or > 8 || value.PaletteCycleRemaining is < 1 or > 3 || value.PaletteFrame > 3)
            throw new ArgumentException("Invalid X1 capsule pulse state.", nameof(value));
        growthStage = value.GrowthStage; particleRemaining = value.ParticleRemaining; growthRemaining = value.GrowthRemaining;
        palettePeriod = value.PalettePeriod; paletteRemaining = value.PaletteRemaining;
        paletteCycleRemaining = value.PaletteCycleRemaining; paletteFrame = value.PaletteFrame;
    }
}

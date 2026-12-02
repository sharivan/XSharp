using System;
using System.Collections.Generic;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X3 USA13:C46F..C587. Device-free beam particle and palette clocks.
/// The enclosing capsule sequence chooses when to advance each clock; these
/// helpers neither admit a player nor award equipment by themselves.</summary>
[Serializable]
public sealed class X3ArmorCapsulePulseControl
{
    [Serializable]
    public readonly record struct State(byte GrowthStage, byte ParticleRemaining, byte GrowthRemaining,
        byte PalettePeriod, byte PaletteRemaining, byte PaletteCycleRemaining, byte PaletteFrame);
    public readonly record struct Particle(int OffsetX, int OffsetY, byte GrowthStage);
    private byte growthStage, particleRemaining, growthRemaining;
    private byte palettePeriod, paletteRemaining, paletteCycleRemaining, paletteFrame;
    public State Snapshot => new(growthStage, particleRemaining, growthRemaining,
        palettePeriod, paletteRemaining, paletteCycleRemaining, paletteFrame);

    public X3ArmorCapsulePulseControl() => Reset();
    /// <summary>Native13:C313..C32F initialization, after the20-update warmup.</summary>
    public void Reset()
    {
        growthStage = 1;
        particleRemaining = growthRemaining = 8;
        palettePeriod = paletteRemaining = 8;
        paletteCycleRemaining = 3;
        paletteFrame = 0;
    }

    /// <summary>Advance13:C46F once. A failed allocation terminates this burst
    /// before consuming RNG. Successful attempts consume exactly one random word.</summary>
    public IReadOnlyList<Particle> AdvanceParticles(bool receding, Func<bool> tryAllocate, Func<ushort> randomWord)
    {
        ArgumentNullException.ThrowIfNull(tryAllocate);
        ArgumentNullException.ThrowIfNull(randomWord);
        if (--particleRemaining != 0)
            return Array.Empty<Particle>();
        // Reload from the previous growth stage BEFORE changing it.
        particleRemaining = (byte) (9 - growthStage);
        if (--growthRemaining == 0)
        {
            if (receding)
            {
                if (growthStage != 1)
                    growthStage--;
                growthRemaining = 1;
            }
            else
            {
                if (growthStage != 7)
                    growthStage++;
                growthRemaining = 3;
            }
        }
        var result = new List<Particle>(4);
        // LDY #3 followed by DEY/BPL emits up to FOUR particles.
        for (int index = 0; index < 4; index++)
        {
            if (!tryAllocate())
                break;
            result.Add(new((randomWord() & 31) - 16, -24, growthStage));
        }
        return result;
    }

    /// <summary>Advance13:C520 once. The result selects a native palette resource,
    /// not an RGB tint; its source colors must be extracted by the asset pipeline.</summary>
    public ushort? AdvancePalette(bool receding, bool enhanced)
    {
        if (--paletteRemaining != 0)
            return null;
        // The next interval uses the old period even when this step changes it.
        paletteRemaining = palettePeriod;
        if (--paletteCycleRemaining == 0)
        {
            paletteCycleRemaining = 3;
            if (receding)
            {
                if (palettePeriod != 8)
                    palettePeriod++;
            }
            else if (palettePeriod != 1)
                palettePeriod--;
        }
        paletteFrame = (byte) ((paletteFrame + 1) & 3);
        return (ushort) ((enhanced ? 0xD6 : 0x162) + paletteFrame * 2);
    }

    public void Restore(State state)
    {
        if (state.GrowthStage is < 1 or > 7 || state.ParticleRemaining is < 1 or > 8 ||
            state.GrowthRemaining is < 1 or > 8 || state.PalettePeriod is < 1 or > 8 ||
            state.PaletteRemaining is < 1 or > 8 || state.PaletteCycleRemaining is < 1 or > 3 || state.PaletteFrame > 3)
            throw new ArgumentException("Invalid native X3 capsule pulse state.", nameof(state));
        growthStage = state.GrowthStage;
        particleRemaining = state.ParticleRemaining;
        growthRemaining = state.GrowthRemaining;
        palettePeriod = state.PalettePeriod;
        paletteRemaining = state.PaletteRemaining;
        paletteCycleRemaining = state.PaletteCycleRemaining;
        paletteFrame = state.PaletteFrame;
    }
}

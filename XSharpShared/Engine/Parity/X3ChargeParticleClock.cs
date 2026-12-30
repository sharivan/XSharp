using XSharp.Gameplay;

namespace XSharp.Engine.Parity;

/// <summary>X3 USA $01:84C1 through return, excluding the separate
/// script tick and visibility check. Charge only admitted records.</summary>
internal readonly record struct X3ChargeParticleClock(ushort Page, bool Initializing, byte Health,
    byte Selection, byte Counter, byte Phase, bool Zero, bool Arms, bool Saber)
{
    public X3ParticleSample Advance(byte previous, out int clocks)
    {
        var sample = X3ParticleSample.Read(Health, Selection, previous, Counter, Phase, Zero || Arms, Saber);
        int extra = (Page & 255) == 0 ? 0 : 6;
        clocks = Initializing ? 1424 + 19 * extra : 0;
        if (sample.Action is X3ParticleAction.NoHealth or X3ParticleAction.Disabled)
        {
            clocks += (sample.Action == X3ParticleAction.NoHealth ? 450 : 514) + 5 * extra;
            return sample;
        }

        // The changed-weapon path tests and caps the raw counter before
        // checking the charge phase. The equality case takes the store.
        if (previous != Selection)
        {
            clocks += 58 + extra;
            if (Counter >= 0x8C) clocks += 56 + extra;
        }

        int ordinary = (Zero ? 1092 : 1150) + 11 * extra;
        clocks += sample.Action switch
        {
            X3ParticleAction.Spent => 662 + 7 * extra,
            X3ParticleAction.Released => 688 + 7 * extra,
            X3ParticleAction.Second => 992 + 12 * extra,
            X3ParticleAction.Third => ordinary + 42 + 2 * extra,
            X3ParticleAction.CheckSaber => ordinary + 48,
            X3ParticleAction.ClearFlags => ordinary + 88 + extra,
            _ => Zero || Arms ? ordinary : 1040 + 10 * extra
        };
        return sample;
    }
}

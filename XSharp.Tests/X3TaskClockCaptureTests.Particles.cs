using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record ChargeParticleCall(X3ChargeParticleClock Entry, byte[] Before, byte[] After);

    private sealed record ChargeParticleInput(ChargeParticleCall[] Calls, int Other);

    private static int ParticleWork(SweepInput pass, int other)
    {
        if (pass.Particles is not { } input) return other;
        Assert.NotNull(pass.Wrappers);
        Assert.Equal(pass.Wrappers.Calls.Count(w => w.Pool == 1 && w.Entry == 0x0184C1), input.Calls.Length);
        int clocks = input.Other;
        foreach (var call in input.Calls)
        {
            var entry = call.Entry;
            Assert.Equal(32, call.Before.Length);
            Assert.Equal(32, call.After.Length);
            Assert.Equal(entry.Initializing, call.Before[1] == 0);
            var actor = entry.Initializing ? X3ChargeParticleState.Start(call.Before[31])
                : X3ChargeParticleState.Import(call.Before);
            Assert.True(actor.Active);
            var sample = entry.Advance(actor.Selection, out int work);
            clocks += work;
            Assert.Equal((call.After[30], call.After[0] != 0), (sample.Value, sample.Alive));
            var next = actor.Advance(entry.Health, entry.Selection, entry.Counter, entry.Phase,
                entry.Zero || entry.Arms, entry.Saber);
            Assert.Equal(call.After[31], next.Selection);
            Assert.Equal(sample.Alive, next.Active);
            if (next.Active) Assert.Equal(X3ChargeParticleState.Import(call.After), next);
        }
        Assert.Equal(other, clocks);
        return clocks;
    }
}

using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed partial class FrostActorWalk
    {
        private byte[]? particle;
        public int ParticleVisits { get; private set; }
        public int ParticleClocks { get; private set; }

        // $01:84C1 sees the prior selection in the vacant slot even
        // after the player's weapon has changed. Keep this record
        // independent from the player's own counter and palette phase.
        private SweepInput ProjectParticles(SweepInput sweep, Dictionary<ushort, Slot> after)
        {
            var (page, slot) = after.SingleOrDefault(pair => pair.Value.Owner is ChargingEffect);
            if (slot.Owner is not ChargingEffect effect)
            {
                Assert.Null(sweep.Particles);
                Assert.Null(particle);
                return sweep;
            }

            var x = game.Player;
            var charge = x.NativeBusterChargeState;
            var entry = new X3ChargeParticleClock(page, particle == null, (byte)x.Health.Floor(),
                game.X3ChargeSelection, charge.Counter, charge.Phase, x.PlayingX3Zero, x.HasX3ArmUpgrade,
                charge.SaberStored != 0);
            var start = particle?.ToArray() ?? initial[page..(page + 32)];
            start[0] = 0xFF;
            start[14] &= 127;
            var sample = entry.Advance(start[31], out int clocks);
            var state = effect.X3Particle;
            Assert.Equal((state.Sample, state.Active), (sample.Value, sample.Alive));
            var row = scripts[page];
            Assert.Equal((effect.NativeParticleImage, X3ChargeParticleState.Cursor(effect.NativeParticleImage)),
                ((byte)(row.Pose & 127), row.Pointer));

            var end = start.ToArray();
            end[1] = 1;
            BinaryPrimitives.WriteUInt16LittleEndian(end.AsSpan(5), (ushort)(slot.Motion.X >> 8));
            BinaryPrimitives.WriteUInt16LittleEndian(end.AsSpan(8), (ushort)(slot.Motion.Y >> 8));
            end[10] = slot.Family;
            end[14] = slot.Visible ? (byte)0x81 : (byte)0;
            end[15] = row.Flags;
            end[16] = state.Flags;
            end[17] = x.Direction == Direction.RIGHT ? (byte)0x60 : (byte)0x20;
            end[18] = effect.OriginalObjectPriority!.Value;
            end[19] = row.Timer;
            BinaryPrimitives.WriteUInt16LittleEndian(end.AsSpan(20), row.Pointer);
            end[22] = (byte)(0x6E + state.Stage);
            end[23] = row.Pose;
            end[30] = state.Sample;
            end[31] = state.Selection;
            particle = end;
            Assert.NotNull(sweep.Particles);
            var source = Assert.Single(sweep.Particles.Calls);
            Assert.Equal(source.Entry, entry);
            Assert.Equal(source.Before, start);
            Assert.Equal(source.After, end);
            ++ParticleVisits;
            ParticleClocks += clocks;
            return sweep with { Particles = sweep.Particles with { Calls = [new(entry, start, end)] } };
        }
    }
}

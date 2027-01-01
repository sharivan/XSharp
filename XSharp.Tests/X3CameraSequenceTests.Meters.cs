using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3CameraSequenceTests
{
    private sealed class MeterInputs(BaseEngine game, ReadOnlySpan<byte> boot)
    {
        private readonly byte[] state = boot.ToArray();
        private byte mode;
        public int Cycles { get; private set; }

        // A pickup can refresh an unselected weapon. Preserve both
        // status bits until the selected meter processes that word.
        private void Energy(int at, string id)
        {
            var word = state.AsSpan(at, 2);
            int previous = BinaryPrimitives.ReadUInt16LittleEndian(word);
            Assert.NotEqual(0, previous & 0x4000);
            int current = game.GetWeaponEnergy(id);
            if (current != (previous & 0x3FFF))
                BinaryPrimitives.WriteUInt16LittleEndian(word, (ushort)(current | 0xC000));
        }

        public void Produce(ActorInputs scene, int sample)
        {
            int hp = game.Player.Health.Floor();
            if ((state[0x9FF] & 127) != hp) state[0x9FF] = (byte)(128 | hp);
            state[0x1FD2] = (byte)game.HealthCapacity.Floor();
            byte selected = game.X3ChargeSelection;
            Assert.True(selected is 0 or 14 or 16);
            (state[0x1F23], mode) = X3MeterWork.SelectWeapon(state[0xA0B], selected, state[0x1F23]);
            state[0xA0B] = selected;
            Energy(0x1FC7, BaseEngine.FrostShieldWeaponId);
            Energy(0x1FC9, BaseEngine.TornadoFangWeaponId);

            Publish(0x9FF, 1);
            Publish(0xCEF, 1);
            Publish(0x1F1F, 2);
            Publish(0x1F22, 2);
            Publish(0x1FD2, 1);
            Publish(0xA0B, 1);
            Publish(0x1FBA, 1);
            Publish(0x1FC7, 4);
            Publish(0xE4, 3);

            void Publish(int address, int count) => CheckAndPublish(state, scene, sample, address, count);
        }

        public void AfterDraw(X3CameraVisit visit, ReadOnlySpan<byte> expected)
        {
            var result = visit.Meters;
            Cycles += result.CpuMasterCycles;
            Assert.Equal(mode, result.WeaponMode);
            Assert.Equal((16, 4), (result.ReservedSprites, result.ReservedBytes));
            // The ordinary command clears the reservation. A blocked
            // post observes it before the command's final return.
            Assert.Equal(visit.Discarded.HasValue ? result.ReservedSprites : 0,
                BinaryPrimitives.ReadUInt16LittleEndian(expected[0xE4..]));
            int high = 0x1FBA + state[0xA0B];
            Assert.Equal((expected[0x9FF], expected[0xCEF], expected[0x1F22], expected[0x1F23], expected[high]),
                (result.Health, result.VehicleHealth, result.HealthMode, result.WeaponMode, result.Energy));
            state[0x9FF] = result.Health;
            state[0xCEF] = result.VehicleHealth;
            state[0x1F22] = result.HealthMode;
            state[0x1F23] = result.WeaponMode;
            state[high] = result.Energy;
        }
    }
}

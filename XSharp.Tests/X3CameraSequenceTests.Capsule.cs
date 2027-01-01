using XSharp.Engine.Demos;
using Xunit;
using Phase = XSharp.Engine.Players.X3CapsuleDialogueWindowControl.Phase;

namespace XSharp.Tests;

public sealed partial class X3CameraSequenceTests
{
    private sealed class Capsule
    {
        private readonly byte[] initial;
        private X3CapsuleWindowTask? controller;
        private int slot, visits, prepared, active, changed, messages;

        public (int, int, int, int, int) Totals => (visits, prepared, active, changed, messages);

        public Capsule(ReadOnlySpan<byte> boot) => initial = boot.Slice(0x952, 80).ToArray();

        public void Produce(byte[] scene, bool reading)
        {
            // Observe only the first $2A request. Thereafter the controller
            // owns the geometry and the scheduler owns the text lifetime.
            if (controller == null)
            {
                for (int i = 0x1818; i < 0x1D18; i += 32)
                {
                    if (scene[i] == 0 || scene[i + 10] != 0x2A) continue;
                    Assert.Equal((128, 80, 88, 48), (scene[i + 4], scene[i + 5], scene[i + 7], scene[i + 8]));
                    controller = new(scene[i + 6], initial);
                    slot = i;
                    break;
                }
            }
            if (controller is not { Active: true })
            {
                Assert.False(reading);
                Assert.Equal((0, 0, 0), (scene[0xC4], scene[0x8D1], scene[0x60]));
                return;
            }

            var expected = scene.ToArray();
            scene[0xC4] = 0;
            scene.AsSpan(slot, 32).Clear();
            scene.AsSpan(0x60, 16).Clear();
            scene.AsSpan(0x1C0, 64).Clear();
            scene.AsSpan(0x8D1, 14).Clear();
            scene.AsSpan(0x902, 160).Clear();
            scene.AsSpan(0x1F46, 9).Clear();
            scene.AsSpan(0x1F50, 2).Clear();
            scene[0xA3] &= 0xFB;
            if (controller.State.Phase == Phase.WaitForFont)
            {
                scene[0xA4] = 0;
                scene.AsSpan(0x500, 8).Clear();
            }
            if (controller.State.Phase is Phase.Initialize or Phase.Cleanup)
                scene[0xA1] = 0;

            var result = controller.Advance(scene, reading);
            visits++;
            Assert.Equal(expected[0x60] == 2, reading);
            Assert.Equal((expected[0xC4], expected[0x8D1], expected[0x8D8]),
                (scene[0xC4], scene[0x8D1], scene[0x8D8]));
            Assert.Equal(expected[0xA1..0xA6], scene[0xA1..0xA6]);
            Assert.Equal(expected[0x60] == 1, result.BeginText);
            if (result.BeginText)
            {
                messages++;
                Assert.Equal(expected[0x1F46..0x1F4A], scene[0x1F46..0x1F4A]);
            }
            if (result.RequestFont)
                Assert.Equal(expected[0x503..0x505], scene[0x503..0x505]);
            if (scene[0x8D1] != 0)
            {
                prepared++;
                Assert.Equal(expected[0x8D1..0x8DF], scene[0x8D1..0x8DF]);
                Assert.Equal(expected[0x952..0x9A2], scene[0x952..0x9A2]);
            }
            if (scene[0xC4] != 0)
            {
                active++;
                Assert.Equal(expected[0x902..0x952], scene[0x902..0x952]);
                if (!expected.AsSpan(0x902, 80).SequenceEqual(expected.AsSpan(0x952, 80))) changed++;
            }
        }
    }
}

using XSharp.Engine.Demos;
using XSharp.Engine.Entities.HUD;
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
        public bool RequestedFont { get; private set; }

        public (int, int, int, int, int) Totals => (visits, prepared, active, changed, messages);

        public Capsule(ReadOnlySpan<byte> boot) => initial = boot.Slice(0x952, 80).ToArray();

        public void Produce(byte[] scene, bool reading, X3CapsuleDialogueHUD? hud)
        {
            RequestedFont = false;
            // The packaged actor owns the slot and selects its message.
            // No recorded request or geometry reaches the producer.
            if (controller == null && hud != null)
            {
                slot = hud.CameraEventSlotAddress;
                Assert.InRange(slot, 0x1818, 0x1D17);
                Assert.Equal(0, (slot - 0x1818) % 32);
                controller = new(hud.InitialMessageId, initial);
            }
            if (controller is not { Active: true })
            {
                Assert.Null(hud);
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
            Assert.Equal(controller.Active, hud != null);
            if (hud != null)
            {
                Assert.Equal(slot, hud.CameraEventSlotAddress);
                Assert.Equal(controller.State, hud.WindowState);
            }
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
            RequestedFont = result.RequestFont;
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

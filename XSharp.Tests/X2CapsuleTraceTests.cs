using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Acquisition = XSharp.Engine.Players.X2ArmorCapsuleAcquisitionControl;
using Body = XSharp.Engine.Players.X2ArmorCapsuleWorldControl;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // Isolated $4D dispatcher. Only the initial state is imported. The measured
    // player, scroll and dispatcher gates provide the external inputs. The body
    // and its walkout script must stay in step through Giga Crush and retirement.
    [BizHawkCaptureTheory("XSHARP_TEST_X2_CAPTURES")]
    [InlineData("Moth Stage (reaching the capsule)", 407, 967, 0)]
    [InlineData("Moth Stage (capsule)", 0, 1031, 113)]
    public void X2CapsuleBodyTraceMatchesEveryScheduledUpdate(string folder, int first, int last, int expectedFrozen)
    {
        using var file = File.OpenRead(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CAPTURES")!,
            folder, "scene-memory.bin"));
        byte[] ram = new byte[8192];
        file.Position = (long)first * ram.Length;
        var control = new Body(1);
        int frozen = 0;
        const Keys selectBody = Keys.UP | Keys.DOWN;
        for (int sample = first; sample <= last; sample++)
        {
            file.ReadExactly(ram);
            var actor = ram.AsSpan(0xD18, 64);
            // $08:9E21 sets and clears all seven dispatcher gates together.
            // These recordings contain no partial holds.
            Assert.True(ram[0x1F25] is 0 or 1);
            for (int i = 0x1F26; i <= 0x1F2B; i++)
                Assert.Equal(ram[0x1F25], ram[i]);

            // $86:D791 and $86:D797 are read by the player one pass later.
            // $0A0B selects Giga Crush before the ordinary shot spends its bar.
            if (control.Snapshot.Acquisition is { Phase: Acquisition.Phase.Walkout } previous &&
                (previous.Held == selectBody || previous.Held == Keys.SHOT))
            {
                Assert.Equal(ButtonWord(previous.Held), Word(ram, 0xA0E));
                Assert.Equal(0x12, ram[0xA0B]);
                Assert.Equal(previous.Held == selectBody ? 0x5C : 0x40, ram[0x1FCB]);
            }

            Body.Update update = default;
            if (sample == 0)
            {
                var capsule = PrepareMothCapsule(true);
                engine.RestoreOpenX2Capsule(ram);
                control.Restore(capsule.X2ControlState!.Value);
            }
            else if (ram[0x1F25] != 0)
                frozen++;
            else
            {
                // $29:938E calls $00:D813 against the pre-scroll viewport.
                engine.Camera.SetOrigin(Word(ram, 0x1E7A) + 128, Word(ram, 0x1E7C) + 128, false);
                bool visible = engine.Camera.LiveBoundingBox.Contains(new Vector(control.OriginX, control.OriginY));
                bool Touching(int index) => X3CapsuleCollisionControl.Intersect(
                    (ushort)control.OriginX, (ushort)control.OriginY, X2CapsuleWorldData.Colliders[index],
                    Word(ram, 0x9DD), Word(ram, 0x9E0), new(0, -1, 6, 14)).Touching;
                bool settled = Word(ram, 0x1E5D) == Word(ram, 0x1E7A) && Word(ram, 0x1E60) == Word(ram, 0x1E7C);
                update = control.Advance(new(OuterContact: Touching(8), InnerContact: Touching(9),
                    CameraSettled: settled, Despawn: !visible), () => false, () => throw new InvalidOperationException());
            }

            var state = control.Snapshot;
            if (state.Phase == Body.Phase.Removed)
            {
                Assert.True(update.Remove);
                Assert.Equal(last, sample);
                Assert.Equal(0, actor[0]);
                Assert.Equal(0, actor[1]);
                continue;
            }
            Assert.Equal(1, actor[0]);
            Assert.Equal(0x4D, actor[10]);
            Assert.Equal(2, actor[1]);
            Assert.Equal(control.OriginX, Word(actor, 5));
            Assert.Equal(control.OriginY, Word(actor, 8));
            var phase = state.Phase switch
            {
                Body.Phase.Idle => (2, state.Animation < 0 ? 0 : 1),
                Body.Phase.WaitForCamera => (4, 0),
                Body.Phase.OpeningStart => (4, 2),
                Body.Phase.Opening => (4, 4),
                Body.Phase.Open => (6, state.Animation == 1 ? 0 : 1),
                Body.Phase.WaitForDespawn => (8, 16),
                Body.Phase.Acquiring => (8, 2 * (int)state.Acquisition!.Value.Phase),
                _ => throw new InvalidOperationException($"Unexpected capsule phase at {sample}.")
            };
            Assert.Equal(((int)actor[2], (int)actor[3]), phase);
            if (state.Animation >= 0)
            {
                int cursor = (state.Animation switch { 0 => 0xD765, 1 => 0xD773, _ => 0xD78A }) + 3 * state.Entry;
                var cell = X2CapsuleWorldData.Animations[state.Animation][state.Entry];
                Assert.Equal((Word(actor, 20), actor[19], actor[15], actor[23]),
                    ((ushort)cursor, state.AnimationRemaining, cell.Flags, cell.Image));
            }
            if (state.Acquisition is not { } acquisition || acquisition.Phase == Acquisition.Phase.Begin)
            {
                Assert.Equal(0, ram[0x1F63]);
                Assert.False(update.Requests.HasFlag(Body.Request.CapturePlayer));
                continue;
            }
            Assert.Equal(acquisition.Phase == Acquisition.Phase.Complete ? 0 : 0x14, ram[0x1F63]);
            Assert.Equal(acquisition.Phase == Acquisition.Phase.Warmup && acquisition.Remaining == 20,
                update.Requests.HasFlag(Body.Request.CapturePlayer));
            Assert.Equal(actor[0x33], acquisition.Remaining);
            if (acquisition.Phase != Acquisition.Phase.Warmup)
                Assert.Equal(new X3ArmorCapsulePulseControl.State(actor[0x34], actor[0x35], actor[0x36],
                    actor[0x38], actor[0x37], actor[0x3A], actor[0x39]), acquisition.Pulse);
            if (acquisition.Phase is not (Acquisition.Phase.Walkout or Acquisition.Phase.Complete)) continue;
            Assert.Equal(actor[0x3B], 3 * acquisition.WalkoutEntry);
            Assert.Equal(actor[0x3C], acquisition.WalkoutRemaining);
            if (acquisition.Phase == Acquisition.Phase.Complete) continue;
            Assert.Equal(Word(ram, 0xA8), ButtonWord(acquisition.Held));
            Assert.Equal(Word(ram, 0xAC), ButtonWord(update.Acquisition?.Pressed ?? Keys.NONE));
        }

        Assert.Equal(expectedFrozen, frozen);

        static ushort Word(ReadOnlySpan<byte> bytes, int offset) =>
            BinaryPrimitives.ReadUInt16LittleEndian(bytes[offset..]);

        static ushort ButtonWord(Keys buttons) => buttons switch
        {
            Keys.NONE => 0,
            Keys.LEFT => 0x0200,
            Keys.SHOT => 0x4000,
            selectBody => 0x0C00,
            _ => throw new InvalidOperationException($"Unexpected Moth walkout command {buttons}.")
        };
    }
}

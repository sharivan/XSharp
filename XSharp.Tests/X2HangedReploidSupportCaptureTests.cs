using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // Isolate each parent and its support from initialization through unlink.
    // The recorded player and camera are inputs. Only the first sample supplies
    // the body's position and the small pool, including its vacant fractions.
    [BizHawkCaptureTheory("XSHARP_TEST_X2_CAPTURES")]
    [InlineData(0xD18, 284, 327)]
    [InlineData(0xD58, 304, 350)]
    public void X2HangedReploidSupportMatchesTheOriginalSmallSlot(int source, int first, int last)
    {
        using var capture = File.OpenRead(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CAPTURES")!,
            "Moth Stage (slope jumps)", "scene-memory.bin"));
        Assert.Equal(Convert.FromHexString("37490F70940F29C7F1EFF1839DCFE05AD5F9279A593C8CD7F88BE2916D26ED24"),
            SHA256.HashData(capture));
        byte[] ram = new byte[8192];
        capture.Position = (long)first * ram.Length;
        capture.ReadExactly(ram);
        ushort Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(offset, 2));
        // Translate by whole pixels to keep the viewport inside the device-free arena.
        const int dx = 1920, dy = 192;
        Vector Point(int address) => new(
            FixedSingle.FromPixelsAndSubPixels(Word(address + 5) - dx, ram[address + 4]),
            FixedSingle.FromPixelsAndSubPixels(Word(address + 8) - dy, ram[address + 7]));

        PrepareX2CameraPool(true);
        Prepare(typeof(HangedReploid));
        var player = Target();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        pool.ImportInitialState(ram);
        var body = engine.Entities.Create<HangedReploid>(new { Origin = Point(source) }).Target;
        body.Spawn();
        engine.CompleteGameplaySpawns();
        var motion = Assert.Single(engine.Entities.OfType<HangedReploidControl>()).Motion;
        HangedReploidSupport? child = null;
        for (int sample = first; sample <= last; sample++)
        {
            if (sample != first)
                capture.ReadExactly(ram);
            Assert.Equal(0, ram[0x1F27]);
            Assert.Equal(0, ram[0x1F29]);
            player.Origin = (Word(0x9DD) - dx, Word(0x9E0) - dy);
            engine.Camera.SetOrigin(Word(0x1E5D) + 128 - dx, Word(0x1E60) + 128 - dy, false);
            TickPlatformSprite(body);
            Assert.Equal(Point(source), body.Origin);
            Assert.Equal((ram[source + 2], ram[source + 3]), (motion.State, motion.Step));
            child?.PreThink();
            engine.AdvanceAfterCameraControllers(false);
            if (sample == first)
            {
                Assert.Empty(engine.Entities.OfType<HangedReploidSupport>());
                continue;
            }
            child ??= Assert.Single(engine.Entities.OfType<HangedReploidSupport>());
            int slot = Word(source + 0x36);
            if (sample == last)
            {
                Assert.Equal(0, slot);
                Assert.True(child.MarkedToRemove);
                Assert.False(pool.TryGetOwnedSlot(child.Index, out _));
                continue;
            }
            Assert.True(pool.TryGetOwnedSlot(child.Index, out var owned));
            Assert.Equal(slot, owned.Address);
            Assert.Equal(0x0F, ram[slot + 10]);
            Assert.Equal(Point(slot), child.Origin);
            Assert.Equal((ram[slot + 14] & 128) != 0, child.Visible);
            Assert.Equal(ram[slot + 23] & 127, child.CurrentAnimation.CurrentFrame);
            var state = JsonSerializer.SerializeToElement(((IMovieActorState)child).DescribeMovieActor())
                .GetProperty("controller");
            Assert.Equal(Word(slot + 26) - dy, state.GetProperty("anchorY").GetInt32());
            Assert.Equal(Word(slot + 28), state.GetProperty("verticalStep").GetInt32());
            Assert.Equal(ram[slot + 31], state.GetProperty("remaining").GetByte());
            Assert.Equal(ram[slot + 19], state.GetProperty("animationRemaining").GetByte());
            Assert.Equal(ram[slot + 15], state.GetProperty("animationFlags").GetByte());
            Assert.Equal(Word(slot + 20), state.GetProperty("animationScript").GetUInt16());
        }
    }
}

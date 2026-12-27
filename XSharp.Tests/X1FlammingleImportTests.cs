using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Flammingle;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static GZipStream OpenFlammingleImportTrace() => new(File.OpenRead(Path.Combine(
        NativeLevelAnimationTests.Root, "docs", "parity", "penguin-stage-ride-armor", "native", "scene.bin.gz")),
        CompressionMode.Decompress);

    [Fact]
    public void X1RideStartRestoresHiddenFlamminglesAndTheirExactSlotsAsAGroup()
    {
        PrepareEventSpawning();
        PrepareFlammingleContent((180, 128));
        engine.UseOriginalObjectSlots = true;
        using var trace = OpenFlammingleImportTrace();
        byte[] ram = new byte[8192];
        trace.ReadExactly(ram);
        int[] addresses = [0xE68, 0xEA8, 0xEE8];
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15);
        foreach (int address in addresses)
        {
            // Shift by whole screens into the device-free fixture.
            int x = BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address + 5)) - 3328;
            int y = BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address + 8));
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address + 5), (ushort)x);
            engine.AddFlammingle(0, (x, y));
        }
        int cursor = addresses[^1] + 20;
        byte saved = ram[cursor];
        ram[cursor] ^= 1;
        Assert.False(X1FlammingleImport.Restore(engine, slots, ram, SpawnImportedActor));
        Assert.Equal(15, slots.Pool.FreeCount);
        Assert.All(engine.Entities.OfType<Flammingle>(), b => Assert.False(b.Alive || b.Spawning));
        ram[cursor] = saved;

        Assert.True(X1FlammingleImport.Restore(engine, slots, ram, SpawnImportedActor));
        Assert.Equal(12, slots.Pool.FreeCount);
        foreach (int address in addresses)
        {
            var actor = Assert.Single(engine.Entities.OfType<Flammingle>()
                .Where(a => a.CameraEventSlotAddress == address));
            Assert.True(actor.Alive && !actor.Spawning && !actor.Visible);
            Assert.Equal(ram[address + 39] & 127, actor.Health.Floor());
            Assert.Equal((FixedSingle)0, actor.ContactDamage);
            FixedSingle Position(int offset) => FixedSingle.FromSubpixels(
                (BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address + offset + 1)) << 8) |
                ram[address + offset]);
            Assert.Equal(new Vector(Position(4), Position(7)), actor.Origin);
            Assert.Equal(actor.Origin, actor.LastOrigin);
            Assert.Equal(ram[address + 19], actor.OriginalControl.Animation.Remaining);
            TickFlammingle(actor);
            Assert.Equal(ram[address + 19] - 1, actor.OriginalControl.Animation.Remaining);
        }
    }

    [Fact]
    public void X1ImportedFlammingleClocksFollowTheRecordedLogicUpdates()
    {
        // The recorded $0B9C supplies dispatch cadence only. No later record
        // supplies an animation step or an enemy position.
        using var trace = OpenFlammingleImportTrace();
        byte[] ram = new byte[8192];
        trace.ReadExactly(ram);
        int[] addresses = [0xE68, 0xEA8, 0xEE8];
        var bodies = new X1FlammingleControl[addresses.Length];
        for (int i = 0; i < bodies.Length; i++)
            Assert.True(X1FlammingleControl.TryReadIdle(ram.AsSpan(addresses[i], 64), out bodies[i]));
        int frames = 0, ticks = 0;
        int previous = ram[0xB9C];
        do
        {
            if (ram[0xB9C] != previous)
            {
                previous = ram[0xB9C];
                ticks++;
                foreach (var body in bodies)
                    body.Advance(Box.EMPTY_BOX, _ => Assert.Fail("Hidden idle body emitted a projectile."));
            }
            for (int i = 0; i < bodies.Length; i++)
            {
                var body = bodies[i];
                int address = addresses[i];
                Assert.Equal(ram[address + 1], body.Routine);
                Assert.Equal(ram[address + 2], body.Phase);
                Assert.Equal(ram[address + 3], body.Subphase);
                Assert.Equal(ram[address + 0x34], body.Counter);
                Assert.Equal(ram[address + 0x35], body.PendingFeedback);
                Assert.Equal(ram[address + 15], body.Animation.Flags);
                Assert.Equal(ram[address + 19], body.Animation.Remaining);
                Assert.Equal(BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address + 20)),
                    body.Animation.ScriptAddress);
                Assert.Equal(ram[address + 23] & 127, body.Animation.Frame);
            }
            frames++;
            if (trace.Read(ram, 0, 1) == 0)
                break;
            trace.ReadExactly(ram.AsSpan(1));
        } while (true);
        Assert.Equal((605, 599), (frames, ticks));
    }
}

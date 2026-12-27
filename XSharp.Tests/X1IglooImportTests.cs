using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Timing;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static GZipStream OpenIglooImportTrace() => new(File.OpenRead(Path.Combine(
        AppContext.BaseDirectory, "Fixtures/X1/penguin-ending.bin.gz")), CompressionMode.Decompress);

    [Fact]
    public void X1IglooImportRestoresTheDormantPlacementsAsOneGroup()
    {
        PrepareEventSpawning();
        var type = typeof(Igloo);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new(type) { Called = true };
        engine.UseOriginalObjectSlots = true;
        using var trace = OpenIglooImportTrace();
        byte[] ram = new byte[8192];
        trace.ReadExactly(ram);
        int[] addresses = [0xF28, 0xF68, 0xFA8];
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15);
        slots.Pool.RestoreVacantRecords(ram);
        foreach (int address in addresses)
        {
            // Translate the three fixed placements into the fixture world.
            int x = BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address + 5)) - 4736;
            int y = BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address + 8));
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address + 5), (ushort)x);
            engine.AddIgloo(0, (x, y));
        }

        bool Restore() => X1IglooImport.Restore(engine, slots, ram, SpawnImportedActor);
        int timer = addresses[^1] + 0x33;
        byte tick = ram[timer];
        ram[timer] = 0;
        Assert.False(Restore());
        Assert.Equal(15, slots.Pool.FreeCount);
        ram[timer] = tick;
        Assert.True(slots.Pool.TryAllocateAt(9000, 5, out _));
        Assert.False(Restore());
        Assert.Equal(14, slots.Pool.FreeCount);
        Assert.All(engine.Entities.OfType<Igloo>(), actor => Assert.False(actor.Alive || actor.Spawning));
        slots.Pool.Release(9000, Vector.NULL_VECTOR);

        Assert.True(Restore());
        Assert.Equal(12, slots.Pool.FreeCount);
        Assert.False(Restore());
        foreach (int address in addresses)
        {
            var actor = Assert.Single(engine.Entities.OfType<Igloo>().Where(a => a.CameraEventSlotAddress == address));
            Assert.True(actor.Alive && !actor.Spawning && !actor.Visible);
            Assert.Equal(16, actor.Health.Floor());
            Assert.True(slots.Pool.TryGetOwnedSlot(actor.Index, out var slot));
            Assert.Equal(address, slot.Address);
            FixedSingle Position(int offset) => FixedSingle.FromSubpixels(ram[address + offset] |
                BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address + offset + 1)) << 8);
            Assert.Equal(new Vector(Position(4), Position(7)), actor.Origin);
            Assert.Equal(actor.Origin, actor.LastOrigin);
            Assert.Equal(ram[address + 1], actor.OriginalSpawner.Phase);
            int timerValue = BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address + 0x33));
            Assert.Equal(timerValue, actor.OriginalSpawner.Remaining);
            Assert.Equal(ram[address + 0x35], actor.OriginalSpawner.SpawnCounter);
            typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithWorld))!.SetValue(actor, false);
            TickTombotActor(actor);
            Assert.Equal(timerValue - 1, actor.OriginalSpawner.Remaining);
        }

        // The ending's first two decoder visits have three other stationary
        // controllers. The hidden generators still contribute to dispatch.
        bool DecoderHolds()
        {
            var work = new X1StageGraphicsWork();
            for (int i = 0; i < 3; i++) work.StationaryController();
            foreach (var actor in engine.Entities.OfType<Igloo>())
                if (actor.Alive && !actor.MarkedToRemove)
                    work.StationaryController();
            var decoder = X1HighwayGraphics.Start(8, 5);
            decoder = decoder.Advance(work.Measure(5968, 478, 5970, 476, 10, true, false, 32),
                out var first, out bool held);
            Assert.False(held);
            Assert.Equal(new X1GraphicsSample(5, 0x81, true, 32), first);
            decoder.Advance(work.Measure(5970, 476, 5971, 474, 10, true, false, 0), out _, out held);
            return held;
        }
        Assert.True(DecoderHolds());
        engine.KillAllAliveEnemies();
        Assert.Equal(15, slots.Pool.FreeCount);
        Assert.False(DecoderHolds());
    }

    [Fact]
    public void X1IglooImportAdvancesBothClocksThroughTheLastDispatchBeforeDoorEntry()
    {
        using var trace = OpenIglooImportTrace();
        byte[] ram = new byte[8192];
        trace.ReadExactly(ram);
        int[] addresses = [0xF28, 0xF68, 0xFA8];
        var controllers = new X1IglooSpawnerControl[addresses.Length];
        for (int i = 0; i < addresses.Length; i++)
            Assert.True(X1IglooSpawnerControl.TryReadHidden(ram.AsSpan(addresses[i], 64), out controllers[i]));

        // Only the dispatch counter is supplied after row zero. The seven
        // generated Tombots are outside the viewport and retire at birth.
        int ticks = 0;
        var attempts = new List<(int Frame, int Owner)>();
        for (int frame = 1; frame <= 555; frame++)
        {
            int previous = ram[0xB9C];
            trace.ReadExactly(ram);
            if (previous != ram[0xB9C])
            {
                ticks++;
                for (int i = 0; i < addresses.Length; i++)
                {
                    int source = addresses[i];
                    controllers[i].Advance(0, () =>
                    {
                        attempts.Add((frame, source));
                        // $87:E422 replaces pixel words only. The first vacant
                        // record retains the child's selector and birth point.
                        int slot = Enumerable.Range(0, 15).Select(n => 0xE68 + 64 * n).First(a => ram[a] == 0);
                        int Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(offset));
                        Assert.Equal(0x3A, ram[slot + 10]);
                        Assert.Equal(Word(source + 5), Word(slot + 5));
                        Assert.Equal(Word(source + 8) + 38, Word(slot + 8));
                    });
                }
            }
            for (int i = 0; i < controllers.Length; i++)
            {
                int address = addresses[i];
                var body = controllers[i];
                Assert.Equal(1, ram[address]);
                Assert.Equal(0x57, ram[address + 10]);
                Assert.Equal(0, ram[address + 14]);
                Assert.Equal(ram[address + 1], body.Phase);
                Assert.Equal(BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address + 0x33)), body.Remaining);
                Assert.Equal(ram[address + 0x35], body.SpawnCounter);
            }
        }
        Assert.Equal(547, ticks);
        Assert.Equal(new[] { (178, 0xF28), (274, 0xF28), (357, 0xF68), (375, 0xF28),
            (455, 0xF68), (477, 0xFA8), (552, 0xF68) }, attempts);
        trace.ReadExactly(ram);
        Assert.All(addresses, address => Assert.Equal(0, ram[address]));
    }

    [Theory]
    [InlineData(1, 8)]
    [InlineData(0x0E, 0x80)]
    [InlineData(0x20, 0)]
    [InlineData(0x27, 0)]
    [InlineData(0x34, 2)]
    [InlineData(0x35, 0)]
    [InlineData(0x35, 97)]
    [InlineData(0x3A, 1)]
    public void X1IglooImportRejectsUnrecognizedOrDamagedGenerators(int offset, byte value)
    {
        using var trace = OpenIglooImportTrace();
        byte[] ram = new byte[8192];
        trace.ReadExactly(ram);
        var record = ram.AsSpan(0xFA8, 64);
        Assert.True(X1IglooSpawnerControl.TryReadHidden(record, out _));
        record[offset] = value;
        Assert.False(X1IglooSpawnerControl.TryReadHidden(record, out _));
    }
}

using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Gameplay.X1;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X1IntroVacantBombBeenSlotCarriesBothFractionsIntoJammingerPursuit()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        // The former occupant has already retired at the clip boundary.
        // See docs/parity/x1-intro/README.md, Rev 1 scanner at $00:DD50.
        var ram = new byte[8192];
        ram[0x0E68 + 4] = 0x85;
        ram[0x0E68 + 7] = 0x58;
        var pool = engine.RestoreX1SceneSlots(ram).Pool;
        Assert.True(pool.TryAllocate(1, out var slot));
        Assert.Equal(0x0E68, slot.Address);

        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "jamminger.csv"))
            .Skip(1).Take(4).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToArray();
        Assert.Equal(4, rows.Length);
        var body = new X1JammingerControl();
        Vector spawn = slot.ApplyFractions(Position(rows[0], 6).RoundToFloor());
        Assert.Equal(Position(rows[0], 6), spawn);
        for (int i = 1; i < rows.Length; i++)
        {
            int[] row = rows[i];
            Assert.Equal(81 + i, row[0]);
            Assert.Equal(slot.Address, row[1]);
            if (i == 1)
                body.Initialize(spawn);
            else
                body.Advance(Position(row, 2));
            Assert.Equal(Position(row, 6), body.Origin);
            Assert.Equal((row[8], row[9]), ((int)body.Horizontal, (int)body.Upward));
            Assert.Equal((row[4], row[5], row[10]), ((int)body.Phase, (int)body.Subphase, (int)body.Animation.Frame));
        }

        static Vector Position(int[] row, int index) =>
            new(FixedSingle.FromSubpixels(row[index]), FixedSingle.FromSubpixels(row[index + 1]));
    }

    [Fact]
    public void X1CapsuleVacantSlotsSurviveTwoPursuitsAndTheSemiChargeBoundary()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        const int enemy = 0x0EE8, shot = 0x1228;
        var ram = new byte[8192];
        using var initial = Capture("penguin-stage-capsule");
        initial.ReadExactly(ram);
        var pool = engine.RestoreX1SceneSlots(ram).Pool;
        var shots = SnesObjectPoolController.GetOrCreate(engine, shot, 64, 8).Pool;
        Assert.True(shots.TryAllocate(1, out var muzzle));
        Assert.Equal(shot, muzzle.Address);
        for (int i = 1; i <= 85; i++)
            initial.ReadExactly(ram);
        Assert.Equal(Position(shot), muzzle.ApplyFractions(Position(shot).RoundToFloor()));
        Assert.Equal(Word(shot + 26), shots.ReadRetainedWord(1, 26));
        Assert.Equal(Word(shot + 28), shots.ReadRetainedWord(1, 28));

        // At each admission below, two earlier records are occupied. Model
        // those reservations only. Never reseed the pool from a later sample.
        Assert.True(pool.TryAllocate(1, out _));
        Assert.True(pool.TryAllocate(2, out _));
        using var post = Capture("penguin-stage-post-capsule");
        int frame = -1;
        Vector first = Place(182);
        AdvanceTo(216);
        Assert.Equal(0, ram[enemy]);
        Assert.Equal(first, Position(enemy));
        pool.Release(182, first);
        Pursuit(309, 326);
        Pursuit(368, 383);
        Place(389);

        Vector Place(int at)
        {
            AdvanceTo(at);
            Assert.Equal(1, ram[enemy]);
            Assert.Equal(0, ram[enemy + 1]);
            Assert.True(pool.TryAllocate(at, out var record));
            Assert.Equal(enemy, record.Address);
            Vector origin = record.ApplyFractions(Position(enemy).RoundToFloor());
            Assert.Equal(Position(enemy), origin);
            return origin;
        }

        void Pursuit(int spawn, int release)
        {
            Vector origin = Place(spawn);
            var body = new X1JammingerControl();
            for (int i = spawn + 1; i <= release; i++)
            {
                AdvanceTo(i);
                if (i == spawn + 1)
                    body.Initialize(origin);
                else
                    body.Advance(Position(0x0BA8));
                Assert.Equal(Position(enemy), body.Origin);
                Assert.Equal(unchecked((short)Word(enemy + 26)), body.Horizontal);
                Assert.Equal(unchecked((short)Word(enemy + 28)), body.Upward);
                Assert.Equal(ram[enemy + 0x34], body.Counter);
                Assert.Equal(Word(enemy + 20), body.Animation.ScriptAddress);
                Assert.Equal(ram[enemy + 19], body.Animation.Remaining);
                Assert.Equal(ram[enemy + 23] & 127, body.Animation.Frame);
                // $82:8398 clears phase and subphase on the lethal update.
                if (i < release)
                {
                    Assert.Equal(ram[enemy + 1], body.Phase);
                    Assert.Equal(ram[enemy + 2], body.Subphase);
                }
                if (i is 382 or 383)
                {
                    // $86:BE25 is the second semi-charge muzzle box. On the
                    // latter update the integer right and left edges coincide.
                    Assert.Equal(0xBE25, Word(shot + 32));
                    var muzzleBox = new Box(Position(shot), (-13, -13), (13, 13));
                    var receiver = Jamminger.HITBOX + body.Origin;
                    Assert.Equal(i == 383, X2BusterControl.Intersects(muzzleBox, receiver));
                    if (i == 383)
                        Assert.Equal(muzzleBox.RoundOriginToFloor().Right, receiver.RoundOriginToFloor().Left);
                }
            }
            Assert.Equal(0, ram[enemy]);
            pool.Release(spawn, body.Origin);
        }

        void AdvanceTo(int target)
        {
            while (frame < target)
            {
                post.ReadExactly(ram);
                frame++;
            }
        }

        ushort Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(offset));
        Vector Position(int address) => new(
            FixedSingle.FromPixelsAndSubPixels(Word(address + 5), ram[address + 4]),
            FixedSingle.FromPixelsAndSubPixels(Word(address + 8), ram[address + 7]));
        static GZipStream Capture(string directory) => new(File.OpenRead(Path.Combine(
            NativeLevelAnimationTests.Root, "docs", "parity", directory, "native", "scene.bin.gz")),
            CompressionMode.Decompress);
    }
}

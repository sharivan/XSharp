using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void PenguinCaveHealthDropConsumesTheCeilingOnTheFollowingUpdate()
    {
        // X1/08. Translate the map by (1744,1248). Slot $1658 has just
        // inherited its fractional Y and speed from the previous occupant.
        PrepareEventSpawning();
        PrepareBusterSheet();
        Floor();
        engine.World.ForegroundLayout.AddMap((144, 80), CollisionData.SOLID);
        Target().Origin = (20, 160);
        var type = typeof(SmallHealthRecover);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };

        using var trace = new GZipStream(File.OpenRead(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/X1/penguin-cave.bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        for (int frame = 0; frame <= 377; frame++)
            trace.ReadExactly(ram);
        const int slot = 0x1658;
        FixedSingle Coordinate(int offset, int translation) => FixedSingle.FromSubpixels(
            (BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(slot + offset + 1)) - translation) * 256 +
            ram[slot + offset]);
        FixedSingle Speed() => FixedSingle.FromSubpixels(-BinaryPrimitives.ReadInt16LittleEndian(ram.AsSpan(slot + 0x1C)));
        var drop = engine.DropSmallHealthRecover((Coordinate(4, 1744), Coordinate(7, 1248)), 240);
        drop.UseX1RecoveryMotion = true;
        engine.spawnedEntities.Remove(drop);
        FinishSpawn(drop);
        drop.Velocity = (0, Speed());

        // Follow the original through the last update before player contact.
        // 381 retains the upward speed. 382 consumes bit 3, skips the draw
        // and zeroes VY. Gravity resumes on 383 without losing the fraction.
        for (int frame = 378; frame <= 405; frame++)
        {
            trace.ReadExactly(ram);
            TickRecoveryActor(drop);
            Assert.Equal((frame, Coordinate(4, 1744), Coordinate(7, 1248), Speed()),
                (frame, drop.Origin.X, drop.Origin.Y, drop.Velocity.Y));
            Assert.Equal((ram[slot + 0xE] & 0x80) != 0, drop.Visible && !drop.InvisibleOnNextFrame);
            Assert.False(drop.Collected);
            Assert.False(drop.MarkedToRemove);
        }
    }
}

using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Timing;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private (Probe Player, RideArmor Body) StartX1ArmorEvent(byte[] ram)
    {
        var (player, body) = PrepareRideImport((byte[])ram.Clone());
        player.Origin = (96, 286);
        body.Spawn();
        engine.spawnedEntities.Remove(body);
        body.NotifySpawn();
        body.PostSpawn();
        return (player, body);
    }

    [Theory]
    [InlineData(127, 160, Direction.LEFT)]
    [InlineData(128, 97, Direction.RIGHT)]
    [InlineData(129, 97, Direction.RIGHT)]
    public void X1NeutralArmorPlacementUsesIntegerComparisonAndRetainsCarry(
        int x, int expected, Direction direction)
    {
        using var trace = OpenRideTrace();
        var ram = new byte[8192];
        trace.ReadExactly(ram);
        var (player, body) = PrepareRideImport(ram);
        player.Origin = (x, 286);
        body.Spawn();
        // An earlier owner may have left a positive fraction in each
        // enemy coordinate, even with player X equal to the marker word.
        body.Origin += new Vector(0.75, 0.25);
        engine.spawnedEntities.Remove(body);
        body.NotifySpawn();
        body.PostSpawn();
        Assert.Equal(new Vector(expected, 288), body.Origin);
        Assert.Equal(direction, body.Direction);
    }

    [Fact]
    public void X1RideArmorEventHasNoPoseOrBodyWorkUntilItsEmptyHandlerRuns()
    {
        using var trace = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs", "parity", "penguin-stage-post-capsule", "native", "scene.bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        for (int sample = 0; sample <= 590; sample++)
            trace.ReadExactly(ram);
        var (_, body) = StartX1ArmorEvent(ram);
        int Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(offset));
        int submissions = 0;
        for (int sample = 590; sample < 663; sample++)
        {
            if (sample > 590)
                trace.ReadExactly(ram);
            body.PreThink();
            body.DoFrame();
            body.PostThink();

            Assert.True(body.Alive);
            Assert.Equal(1, ram[0xE18]);
            Assert.Equal(new Vector(Word(0xE1D) - 4480, Word(0xE20) - 624), body.Origin);
            var work = new X1VehicleMainWork();
            ((IX1VehicleTiming)body).Measure(ref work,
                Word(0xE1D) - Word(0x1E4D), Word(0xE20) - Word(0x1E50));
            bool submitted = (ram[0xE26] & 0x80) != 0;
            Assert.Equal(submitted, work.HasVacantArmor);
            if (!submitted)
            {
                Assert.Equal(0, Word(0xE2C));
                Assert.Equal(0, ram[0xE2B]);
                Assert.Null(body.CurrentAnimation);
                continue;
            }
            submissions++;
            Assert.Equal(Word(0xE2C), body.Control.Animation.Pointer);
            Assert.Equal(ram[0xE2B], body.Control.Animation.Remaining);
            Assert.Equal(ram[0xE2F] & 127, body.CurrentAnimation.CurrentFrame);
        }
        Assert.Equal(71, submissions);
    }

    [Fact]
    public void X1RideArmorEventChecksOverlapOnlyAfterTheOpenPoseWasRequested()
    {
        using var trace = OpenRideTrace();
        byte[] ram = new byte[8192];
        trace.ReadExactly(ram);
        var (player, body) = StartX1ArmorEvent(ram);
        // Deliberately overlap the vacant box from the start, with support.
        body.Origin = (160, 286);
        player.Origin = (176, 286);
        var observer = (IPlayerUpdateObserver)body;
        for (int visit = 0; visit < 3; visit++)
        {
            body.PreThink();
            observer.BeforePlayerUpdate(player);
            Assert.Null(player.MountedVehicle);
            body.DoFrame();
            body.PostThink();
        }
        Assert.Equal(26, body.CurrentAnimation.CurrentFrame);
        observer.BeforePlayerUpdate(player);
        Assert.Same(body, player.MountedVehicle);
    }
}

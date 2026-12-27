using System;
using System.Buffers.Binary;
using System.Linq;
using System.Text.Json.Nodes;

using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // A translated placement preserves the original eight-pixel top offset
    // and the descending camera strip without requiring a level renderer.
    private Player PrepareX2SinkingPlatform(bool native = true, bool slots = true,
        byte stage = 4, byte selector = 0x12, byte parameter = 0, bool duplicate = false)
    {
        PrepareEventSpawning();
        PrepareMovieInventory(OriginalGame.X2);
        engine.UseOriginalObjectSlots = slots;
        var player = Target();
        player.Origin = (288, 224);

        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        fixture["level.json"]["stageId"] = stage;
        fixture["level.json"]["nativeControllers"] = native;
        var placement = new JsonObject
        {
            ["type"] = 0, ["id"] = selector, ["subtype"] = parameter, ["x"] = 144, ["y"] = 360
        };
        var records = new JsonArray(placement);
        if (duplicate)
            records.Add(placement.DeepClone());
        fixture["events/native.json"] = records;
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var apply in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            apply(engine);
        engine.CompleteGameplaySpawns();
        return player;
    }

    private X2SinkingPlatform AdmitSinkingPlatform(byte fraction)
    {
        var platform = Assert.Single(engine.Entities.OfType<X2SinkingPlatform>());
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        var records = new byte[8192];
        records[0x1518 + 7] = fraction;
        records[0x1518 + 43] = 4;
        BinaryPrimitives.WriteInt16LittleEndian(records.AsSpan(0x1518 + 28), -55);
        pool.RestoreVacantRecords(records);

        engine.Camera.SetOrigin(288, 211, false);
        scanner.OnCameraUpdated();
        Assert.False(platform.Spawning);
        engine.Camera.SetOrigin(288, 217, false);
        scanner.OnCameraUpdated();
        Assert.True(platform.Spawning);
        Assert.Equal(0x1518, platform.CameraEventSlotAddress);
        Assert.Equal(X2SinkingPlatform.PlatformPhase.Pending, platform.Phase);
        Assert.Equal(new Vector(144, FixedSingle.FromSubpixels(360 * 256 + fraction)), platform.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(55), platform.StoredVelocity.Y);
        engine.CompleteGameplaySpawns();
        return platform;
    }

    [Theory]
    [InlineData(40, 54487, 143, 452, 57, 53869, 30692, 4)]
    [InlineData(150, 26007, 153, 206, 122, 9932, 29760, 2)]
    public void X2SinkingPlatformKeepsTheFullWaitingClockAndReleasesOnTheNextPass(
        byte fraction, ushort seed, int firstCount, int rangeVisit, int lastCount,
        ushort lastSeed, ushort releasedSeed, int platformDraws)
    {
        var player = PrepareX2SinkingPlatform();
        var platform = AdmitSinkingPlatform(fraction);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        engine.RNG.UpdateSeed(seed);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;

        // In both captured lives the only other draw is the regular world
        // advance. The controller owns every reload between admission and release.
        var waiting = new Vector(144, FixedSingle.FromSubpixels(448 * 256 + fraction));
        for (int visit = 1; visit <= rangeVisit; visit++)
        {
            if (visit == rangeVisit - 1) player.Origin = (288, 65);
            if (visit == rangeVisit) player.Origin = (288, 64);
            engine.RNG.NextValue();
            TickRecoveryActor(platform);
            if (visit == 1) Assert.Equal(firstCount, platform.PeriodicTicks);
            Assert.Equal(waiting, platform.Origin);
            Assert.Equal(Vector.NULL_VECTOR, platform.StoredVelocity);
            Assert.Equal(visit == rangeVisit ? X2SinkingPlatform.PlatformPhase.Releasing :
                X2SinkingPlatform.PlatformPhase.Waiting, platform.Phase);
            Assert.Equal(15, pool.FreeCount);
        }
        Assert.Equal(rangeVisit + platformDraws, draws);
        Assert.Equal(lastCount, platform.PeriodicTicks);
        Assert.Equal(lastSeed, engine.RNG.Value);
        Assert.False(platform.DrawRequested);
        engine.RNG.NextValue();
        TickRecoveryActor(platform);
        Assert.Equal(releasedSeed, engine.RNG.Value);
        Assert.True(platform.MarkedToRemove && platform.KilledOnOffscreen);
        Assert.Equal(16, pool.FreeCount);
        Assert.Equal(fraction, pool.VacantRecord(0)[7]);
        Assert.Equal(lastCount, pool.VacantRecord(0)[47]);
        Assert.Equal(4, pool.VacantRecord(0)[43]);
        Assert.Equal(0, BinaryPrimitives.ReadInt32LittleEndian(pool.VacantRecord(0)[26..]));
    }

    [Fact]
    public void X2SinkingPlatformCameraGateUsesWholeCoordinatesAndLeavesThePlayerUntouched()
    {
        var player = PrepareX2SinkingPlatform();
        var platform = AdmitSinkingPlatform(150);
        TickRecoveryActor(platform);
        Assert.False(platform.DrawRequested);
        engine.Camera.SetOrigin(288, 272, false); // delta 304
        TickRecoveryActor(platform);
        Assert.False(platform.DrawRequested);
        engine.Camera.SetOrigin(288, 273, false);
        TickRecoveryActor(platform);
        Assert.True(platform.DrawRequested);
        engine.Camera.SetOrigin(369, 273, false); // delta -97
        TickRecoveryActor(platform);
        Assert.False(platform.DrawRequested);
        engine.Camera.SetOrigin(368, 273, false);
        TickRecoveryActor(platform);
        Assert.True(platform.DrawRequested);
        player.Origin = (144, 352);
        var before = player.Origin;
        TickRecoveryActor(platform);
        Assert.Equal(before, player.Origin);
        Assert.False(platform.CheckTouchingEntities);
        Assert.Equal(X2SinkingPlatform.PlatformPhase.ContactUnresolved, platform.Phase);
    }

    [Theory]
    [InlineData(false, true, 4, 0x12, 0)]
    [InlineData(true, false, 4, 0x12, 0)]
    [InlineData(true, true, 3, 0x12, 0)]
    [InlineData(true, true, 4, 0x13, 0)]
    [InlineData(true, true, 4, 0x12, 1)]
    public void X2SinkingPlatformRequiresReviewedNativePlacementAndSlots(
        bool native, bool slots, byte stage, byte selector, byte parameter)
    {
        PrepareX2SinkingPlatform(native, slots, stage, selector, parameter);
        Assert.Empty(engine.Entities.OfType<X2SinkingPlatform>());
    }

    [Fact]
    public void X2SinkingPlatformRestrictedPassOnlyRetestsAnExistingRequest()
    {
        PrepareX2SinkingPlatform();
        var platform = AdmitSinkingPlatform(40);
        TickRecoveryActor(platform);
        engine.Camera.SetOrigin(288, 273, false);
        TickRecoveryActor(platform);
        Assert.True(platform.DrawRequested);
        int before = platform.PeriodicTicks;
        ushort seed = engine.RNG.Value;
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        engine.FreezeSprites();
        engine.Camera.SetOrigin(288, 272, false);
        TickRecoveryActor(platform);
        Assert.False(platform.DrawRequested);
        engine.Camera.SetOrigin(288, 273, false);
        TickRecoveryActor(platform);
        Assert.False(platform.DrawRequested);
        Assert.Equal(before, platform.PeriodicTicks);
        Assert.Equal(seed, engine.RNG.Value);
        engine.UnfreezeSprites();
        TickRecoveryActor(platform);
        Assert.True(platform.DrawRequested);
        Assert.Equal(before - 1, platform.PeriodicTicks);
    }

    [Fact]
    public void X2SinkingPlatformWaitsForAnotherBandAfterAFailedReservation()
    {
        PrepareX2SinkingPlatform();
        var platform = Assert.Single(engine.Entities.OfType<X2SinkingPlatform>());
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        for (int i = 0; i < 16; i++)
            Assert.True(pool.TryAllocate(2000 + i, out _));
        ushort seed = engine.RNG.Value;
        engine.Camera.SetOrigin(288, 211, false);
        scanner.OnCameraUpdated();
        engine.Camera.SetOrigin(288, 217, false);
        scanner.OnCameraUpdated();
        Assert.False(platform.Spawning);
        pool.Release(2002, (0, 0));
        scanner.OnCameraUpdated();
        Assert.False(platform.Spawning);
        engine.Camera.SetOrigin(288, 218, false);
        scanner.OnCameraUpdated();
        Assert.True(platform.Spawning);
        Assert.Equal(0x1578, platform.CameraEventSlotAddress);
        Assert.Equal(seed, engine.RNG.Value);
    }

    [Fact]
    public void X2SinkingPlatformImportDoesNotPopulateAnEmptyViewportUntilReentry()
    {
        PrepareX2SinkingPlatform();
        var platform = Assert.Single(engine.Entities.OfType<X2SinkingPlatform>());
        engine.Camera.SetOrigin(288, 280, false);
        X2SinkingPlatformImport.Restore(engine, new byte[8192], SpawnImportedActor);
        engine.RestartImportedCameraEvents([typeof(X2SinkingPlatform)]);
        Assert.False(platform.Alive || platform.Spawning);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(288, 211, false);
        scanner.OnCameraUpdated();
        Assert.False(platform.Spawning);
        engine.Camera.SetOrigin(288, 217, false);
        scanner.OnCameraUpdated();
        Assert.True(platform.Spawning);
    }

    [Theory]
    [InlineData(0, false, true)]
    [InlineData(2, false, false)]
    [InlineData(4, false, false)]
    [InlineData(0, true, false)]
    public void X2SinkingPlatformImportMatchesOneWaitingPlacementAtItsOriginalHeight(
        byte action, bool duplicate, bool supported)
    {
        PrepareX2SinkingPlatform(duplicate: duplicate);
        var records = new byte[8192];
        var slot = records.AsSpan(0x1548, 48);
        slot[0] = 1;
        slot[1] = 2;
        slot[2] = action;
        slot[5] = 144;
        slot[7] = 40;
        BinaryPrimitives.WriteUInt16LittleEndian(slot[8..], 448);
        slot[10] = 0x12;
        slot[14] = 0x81;
        slot[22] = 0x52;
        BinaryPrimitives.WriteUInt16LittleEndian(slot[32..], 0xE6BA);
        slot[44] = 0x80;
        slot[47] = 91;
        X2SinkingPlatformImport.Restore(engine, records, SpawnImportedActor);
        var owners = engine.Entities.OfType<X2SinkingPlatform>().Where(p => p.Alive || p.Spawning);
        if (!supported)
        {
            Assert.Empty(owners);
            return;
        }
        var platform = Assert.Single(owners);
        Assert.Equal(0x1548, platform.CameraEventSlotAddress);
        Assert.Equal(new Vector(144, FixedSingle.FromSubpixels(448 * 256 + 40)), platform.Origin);
        Assert.True(platform.DrawRequested);
        TickRecoveryActor(platform);
        Assert.Equal(90, platform.PeriodicTicks);
        Assert.Equal(X2SinkingPlatform.PlatformPhase.Waiting, platform.Phase);
    }
}

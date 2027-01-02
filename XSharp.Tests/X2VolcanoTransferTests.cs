using System.Buffers.Binary;
using System.Text.Json.Nodes;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private X2VolcanoTransfer[] PrepareVolcanoTransfers(bool slots = true, int stage = 4,
        bool native = true, int parameter = 4, int markerOffset = 0)
    {
        PrepareX2CameraPool(slots);
        Target();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)stage);
        var type = typeof(X2VolcanoTransfer);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        fixture["level.json"]["stageId"] = stage;
        fixture["level.json"]["nativeControllers"] = native;
        var events = new JsonArray();
        foreach ((int x, int y) in new[] { (1392, 1664), (2672, 448) })
        {
            events.Add(new JsonObject
            {
                ["type"] = 3, ["id"] = 2, ["subtype"] = parameter, ["x"] = x + markerOffset, ["y"] = y
            });
            fixture["entities/entities.json"].AsArray().Add(new JsonObject
            {
                ["ClassName"] = "original_object",
                ["Properties"] = new JsonObject
                {
                    ["id"] = 2, ["subid"] = parameter,
                    ["origin"] = new JsonObject { ["x"] = x, ["y"] = y }
                }
            });
        }
        fixture["events/native.json"] = events;
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var apply in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            apply(engine);
        engine.CompleteGameplaySpawns();
        return engine.Entities.OfType<X2VolcanoTransfer>().OrderBy(t => t.Origin.X.RawValue).ToArray();
    }

    private static byte[] VolcanoTransferScene()
    {
        var ram = new byte[8192];
        ram[0x1FAD] = 4;
        ram[0x9D9] = 2;
        var row = ram.AsSpan(0x0D18, 64);
        row[0] = 1;
        row[1] = 2;
        row[4] = 24;
        BinaryPrimitives.WriteUInt16LittleEndian(row[5..], 1392);
        row[7] = 72;
        BinaryPrimitives.WriteUInt16LittleEndian(row[8..], 1664);
        row[10] = 2;
        row[11] = 4;
        row[15] = 0x80;
        row[16] = 0xFF;
        row[19] = 7;
        BinaryPrimitives.WriteUInt16LittleEndian(row[20..], 0xD6BE);
        row[22] = 0xB2;
        row[23] = 2;
        BinaryPrimitives.WriteUInt16LittleEndian(row[49..], 0x85A1);
        return ram;
    }

    [Fact]
    public void X2VolcanoTransferRestoresOnlyItsOwnedSlotAndRunsTheAnimationBeforeEachRequest()
    {
        var lines = PrepareVolcanoTransfers();
        Assert.Equal(2, lines.Length);
        var first = lines[0];
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        engine.Camera.SetOrigin(2534 + 128, 1385 + 128, false);
        var pages = new List<int>();
        first.TransferRequested += pages.Add;
        engine.RestoreX2EnemySlots(VolcanoTransferScene());
        Assert.True(first.Alive);
        Assert.False(first.Spawning || lines[1].Alive || lines[1].Spawning);
        Assert.Equal(new Vector(FixedSingle.FromPixelsAndSubPixels(1392, 24),
            FixedSingle.FromPixelsAndSubPixels(1664, 72)), first.Origin);
        var snapshot = X2MovieActor(first, dispatcher);
        Assert.Equal(0x0D18, snapshot.GetProperty("ownedSlots")[0].GetInt32());
        Assert.Equal("Cycling", snapshot.GetProperty("controller").GetProperty("phase").GetString());
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 70 }, out var neighbor));
        Assert.Equal(0x0D58, neighbor.Address);
        Assert.Empty(pages);
        for (int visit = 1; visit <= 23; visit++)
        {
            first.PreThink();
            first.DoFrame();
            Assert.Equal((visit + 1) / 8, pages.Count);
        }
        Assert.Equal(new[] { 0, 1, 2 }, pages);
        Assert.Equal(8, first.Remaining);
        // $01:AD1E uses only camera X and keeps the last countdown on exit.
        engine.Camera.SetOrigin(2687 + 128, 128, false);
        first.PreThink();
        first.DoFrame();
        Assert.Equal(7, first.Remaining);
        engine.Camera.SetOrigin(2688 + 128, 128, false);
        first.PreThink();
        first.DoFrame();
        Assert.False(first.MarkedToRemove);
        Assert.Equal(7, first.Remaining);
        Assert.Equal("Releasing", X2MovieActor(first, dispatcher).GetProperty("controller").GetProperty("phase").GetString());
        engine.Camera.SetOrigin(2672 + 128, 128, false);
        first.PreThink();
        first.DoFrame();
        Assert.True(first.MarkedToRemove && first.KilledOnOffscreen);
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 71 }, out var recycled));
        Assert.Equal(0x0D18, recycled.Address);
        Assert.Equal(24, recycled.FractionX);
        Assert.Equal(72, recycled.FractionY);
    }

    [Fact]
    public void X2VolcanoTransferRejectsDuplicateOnItsFirstVisitAndRearmsThePlacement()
    {
        var lines = PrepareVolcanoTransfers();
        var first = lines[0];
        var second = lines[1];
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        var pages = new List<int>();
        first.TransferRequested += pages.Add;
        engine.Camera.SetOrigin(1392, 1664, false);
        engine.NotifyCameraUpdated();
        Assert.True(first.Spawning);
        engine.CompleteGameplaySpawns();
        first.PreThink();
        first.DoFrame();
        Assert.True(first.RequestPending);
        Assert.Equal(8, first.Remaining);
        Assert.Empty(pages);
        engine.Camera.SetOrigin(1072 + 128, 128, false);
        first.PreThink();
        first.DoFrame();
        Assert.False(first.RequestPending);
        Assert.Equal(7, first.Remaining);
        Assert.Equal(0, Assert.Single(pages));

        // The other marker enters the upper strip while the original animation still runs.
        engine.Camera.SetOrigin(2512 + 128, 478 + 128, false);
        engine.NotifyCameraUpdated();
        Assert.True(second.Spawning);
        Assert.Equal(0x0D58, X2MovieActor(second, dispatcher).GetProperty("ownedSlots")[0].GetInt32());
        engine.CompleteGameplaySpawns();
        second.PreThink();
        second.DoFrame();
        Assert.True(second.MarkedToRemove && second.KilledOnOffscreen);
        FinishRemoval(second);
        engine.Camera.SetOrigin(2512 + 128, 475 + 128, false);
        engine.NotifyCameraUpdated();
        Assert.True(second.Spawning);
        Assert.Equal(0x0D58, X2MovieActor(second, dispatcher).GetProperty("ownedSlots")[0].GetInt32());
        Assert.Equal(7, first.Remaining);
    }

    [Theory]
    [InlineData(3871, false)]
    [InlineData(3872, true)]
    [InlineData(4255, true)]
    [InlineData(4256, false)]
    public void X2OstrichWindUsesThePublishedScrollAndThreeVisitClock(int scroll, bool inRange)
    {
        var actor = PrepareVolcanoTransfers(stage: 7, parameter: 6)[0];
        var pages = new List<int>();
        actor.TransferRequested += pages.Add;
        engine.Camera.SetOrigin(1392, 1664, false);
        engine.NotifyCameraUpdated();
        engine.CompleteGameplaySpawns();
        actor.PreThink();
        actor.DoFrame();
        Assert.True(actor.RequestPending);
        Assert.Equal(3, actor.Remaining);
        Assert.Empty(pages);
        engine.Camera.SetOrigin(scroll + 128, 128, false);
        for (int i = 0; i < (inRange ? 9 : 1); i++)
        {
            actor.PreThink();
            actor.DoFrame();
        }
        if (inRange)
            Assert.Equal(new[] { 0, 1, 2, 0 }, pages);
        else
        {
            Assert.Empty(pages);
            Assert.Equal(X2VolcanoAnimation.TransferPhase.Releasing, actor.Phase);
        }
    }

    [Theory]
    [InlineData(true, 7, true, 4, 0)]
    [InlineData(true, 7, true, 6, 1)]
    [InlineData(false, 4, true, 4, 0)]
    [InlineData(true, 3, true, 4, 0)]
    [InlineData(true, 4, false, 4, 0)]
    [InlineData(true, 4, true, 6, 0)]
    [InlineData(true, 4, true, 4, 1)]
    public void X2VolcanoTransferNeedsAnExactNativeStagePlacement(
        bool slots, int stage, bool native, int parameter, int markerOffset)
    {
        Assert.Empty(PrepareVolcanoTransfers(slots, stage, native, parameter, markerOffset));
    }

    [Theory]
    [InlineData(5, 0)]
    [InlineData(11, 6)]
    [InlineData(19, 9)]
    [InlineData(20, 0xB8)]
    [InlineData(22, 0xB0)]
    [InlineData(23, 3)]
    [InlineData(23, 0x82)]
    [InlineData(49, 0)]
    public void X2VolcanoTransferRejectsUnconfirmedSavedState(int field, byte value)
    {
        var lines = PrepareVolcanoTransfers();
        var ram = VolcanoTransferScene();
        ram[0x0D18 + field] = value;
        engine.RestoreX2EnemySlots(ram);
        Assert.All(lines, line => Assert.False(line.Alive || line.Spawning));
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 70 }, out var free));
        Assert.Equal(0x0D18, free.Address);
    }
}

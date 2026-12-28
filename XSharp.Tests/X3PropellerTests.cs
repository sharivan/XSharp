using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void SeahorsePropellersTransferSixImagesOnlyWithinTheirCameraWindow()
    {
        using var graphics = new StageGraphics(engine);
        engine.RegisterAssetAssembly(GetType().Assembly);
        PrepareEventSpawning();
        var root = PalettePackage("X3", 4);
        LoadStageGraphics(root, root.DefaultResources);
        engine.Camera.SetOrigin(3584 + 128, 1152, clamp: false);
        engine.UseOriginalObjectSlots = true;
        var actor = Assert.IsAssignableFrom<Sprite>(engine.AddObjectEvent(2, 0, (3968, 1152)));
        Assert.True(CameraEventSpawner.TryReserveX3Enemy(actor));
        Assert.Equal(0x0D18, actor.CameraEventSlotAddress);
        Assert.True(actor.Respawnable);
        actor.Spawn();
        actor.NotifySpawn();
        actor.PostSpawn();
        string[] hashes =
        [
            "D7BE6EDF0049960F559351C1734875FB2722AA254E990F4DF6DA4A1C9A0C51BD",
            "D2580959663C50103B7194DA28D4E2B779DBA35C3FBEB3FB05A9B17CF4859628",
            "AF4E359A6C9E8E2CBD23E58ABBD7EA85D22D014FC11A0ED0D929CF399E242ABC",
            "28B5DDFBFC6F4D8653E0E8C85F753A42528E92A04B9C5D31DC1B0289AA9DB34A",
            "6F2F7C1549D949239FB67A32572CB569A1938E970EA49594B21CF0B65DAA503B",
            "5EB58C7A7D8950DFF0A5691DD61FD95160CC15ABADE06E342D00698391F471B6"
        ];
        // The first atlas map can be reserved for the transparent cell.
        var layout = new LevelAtlas(root, ["ForegroundTilemap"]);
        int first = layout.MapOffsets["ForegroundTilemap"] + 17;
        string Hash() => Convert.ToHexString(SHA256.HashData(
            StageMapPixels(engine.ForegroundTilemap, Enumerable.Range(first, 4))));
        var adjacent = StageMapPixels(engine.ForegroundTilemap, [first - 1, first + 4]);
        var background = StageMapPixels(engine.BackgroundTilemap, [17, 18, 19, 20]);
        Assert.Equal(hashes[5], Hash());
        TickRecoveryActor(actor);
        Assert.Equal(hashes[5], Hash());
        for (int update = 1; update <= 48; update++)
        {
            if (update == 25) engine.Camera.SetOrigin(4095 + 128, 1152, clamp: false);
            TickRecoveryActor(actor);
            Assert.False(actor.MarkedToRemove);
            Assert.False(actor.Visible);
            // A transfer submitted on this visit appears on the following
            // update, including the first transfer after setup.
            int visible = update == 1 ? 5 : (update - 1) / 4 % 6;
            Assert.Equal(hashes[visible], Hash());
        }
        Assert.Equal(adjacent, StageMapPixels(engine.ForegroundTilemap, [first - 1, first + 4]));
        Assert.Equal(background, StageMapPixels(engine.BackgroundTilemap, [17, 18, 19, 20]));
        engine.Camera.SetOrigin(4096 + 128, 1152, clamp: false);
        TickRecoveryActor(actor);
        Assert.False(actor.MarkedToRemove);
        TickRecoveryActor(actor);
        Assert.True(actor.MarkedToRemove);
        Assert.Equal(hashes[0], Hash());
    }

    [Fact]
    public void SeahorsePropellersPresentQueuedPageBeforeCheckingThisVisitsTransferWork()
    {
        // X3 USA, two matching BizHawk runs. $09CC = 34..83, excluding
        // duplicate video samples. 15 is the fan's own transfer after admission.
        int[] work =
        [
            0, 15, 0, 0, 15, 0, 0, 0, 15, 0, 39, 0, 39, 0, 39, 15, 0, 0, 0, 15, 0, 0, 0, 57, 16,
            15, 0, 0, 0, 15, 0, 0, 0, 53, 43, 9, 32, 14, 14, 33, 14, 9, 33, 45, 43, 15, 14, 34, 0, 41
        ];
        const string pages = "55000111122222223333444444555500000000000000001111";
        var clock = new X3PropellerClock();
        int visible = 5;
        Assert.Equal(work.Length, pages.Length);
        for (int visit = 1; visit < work.Length; visit++)
        {
            visible = clock.Advance(work[visit] is not (0 or 15)) ?? visible;
            Assert.Equal(pages[visit] - '0', visible);
        }
    }

    [Theory]
    [InlineData("upper", 1120)]
    [InlineData("lower", 1184)]
    public void SeahorsePropellersNeverRestoreABrokenMotorWhenAnotherPageArrives(string name, int y)
    {
        using var graphics = new StageGraphics(engine);
        engine.RegisterAssetAssembly(GetType().Assembly);
        PrepareEventSpawning();
        var root = EncounterTerrain(PalettePackage("X3", 4), new Box(4000, 1072, 96, 160));
        LoadStageGraphics(root, root.DefaultResources);
        var props = root.Entries["entities/entities.json"].EnumerateArray()
            .Where(e => e.GetProperty("ClassName").GetString() == "env_map_patch")
            .Select(e => e.GetProperty("Properties"))
            .Single(p => p.GetProperty("targetname").GetString() == name + "_current_motor_patch");
        var origin = props.GetProperty("origin");
        int x = int.Parse(origin.GetProperty("x").GetString()!);
        Assert.Equal(4048, x);
        Assert.Equal(y, int.Parse(origin.GetProperty("y").GetString()!));

        void Check(int column, int row, int id) =>
            Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", id),
                engine.World.ForegroundLayout.GetMapFrom(new Vector(column, row) + Consts.WORLD_OFFSET));
        for (int i = 0; i < 8; i++)
            Check(x - 16, 1088 + 16 * i, 17 + i % 4);
        MapPatch.Write((x, y), "ForegroundTilemap", MapPatch.Parse(props.GetProperty("MapReplacements").GetString()!));
        for (int page = 0; page < 6; page++)
        {
            engine.UpdateX3Propellers(page);
            for (int i = 0; i < 4; i++)
            {
                int offset = i * 16 - 32;
                Check(x - 16, y + offset, 0);
                Check(x, y + offset, 13 + i);
                Check(x - 16, (y == 1120 ? 1184 : 1120) + offset, 17 + i);
            }
        }
    }

    [Fact]
    public void SeahorsePropellersRejectAnotherOwnerAndRetireAtLeftBoundary()
    {
        using var graphics = new StageGraphics(engine);
        engine.RegisterAssetAssembly(GetType().Assembly);
        PrepareEventSpawning();
        var root = PalettePackage("X3", 4);
        LoadStageGraphics(root, root.DefaultResources);
        engine.Camera.SetOrigin(3583 + 128, 1152, clamp: false);
        Sprite Spawn(int x)
        {
            var actor = Assert.IsAssignableFrom<Sprite>(engine.AddObjectEvent(2, 0, (x, 1152)));
            Assert.True(CameraEventSpawner.TryReserveX3Enemy(actor));
            actor.Spawn();
            actor.NotifySpawn();
            actor.PostSpawn();
            return actor;
        }

        var owner = Spawn(3968);
        TickRecoveryActor(owner);
        TickRecoveryActor(owner);
        Assert.False(owner.MarkedToRemove);
        var duplicate = Spawn(3952);
        TickRecoveryActor(duplicate);
        Assert.True(duplicate.MarkedToRemove);
        engine.Camera.SetOrigin(3584 + 128, 1152, clamp: false);
        TickRecoveryActor(owner);
        Assert.True(owner.MarkedToRemove);
    }
}

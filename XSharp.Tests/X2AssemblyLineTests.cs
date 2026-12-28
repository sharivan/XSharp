using Moq;
using Moq.Protected;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Util;
using XSharp.Graphics;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true, 0, 2, 7, 2)]
    [InlineData(false, 0, 2, 7, 0)]
    [InlineData(true, 1, 2, 7, 0)]
    [InlineData(true, 0, 2, 6, 0)]
    public void X2AssemblyReceivesOnlyStageZeroNativeActivationPoints(bool enabled, int stage, int type, int id, int count)
    {
        var original = PalettePackage("X2", 0);
        var fixture = LevelPackageTests.Fixture();
        var metadata = fixture["level.json"];
        metadata["game"] = "X2";
        metadata["id"] = $"X2/{stage:00}";
        metadata["stageId"] = stage;
        metadata["nativeControllers"] = enabled;
        var activation = new JsonArray();
        foreach (var record in original.Entries["events/native.json"].EnumerateArray())
        {
            if (record.GetProperty("type").GetInt32() != 2 || record.GetProperty("id").GetInt32() != 7) continue;
            var marker = JsonNode.Parse(record.GetRawText())!;
            marker["type"] = type;
            marker["id"] = id;
            activation.Add(marker);
        }
        fixture["events/native.json"] = activation;
        fixture["entities/entities.json"] = new JsonArray();
        using var stream = LevelPackageTests.Archive(fixture);
        var points = new List<Vector>();
        engine.Content.RegisterEntityFactory("logic_x2_assembly_marker", (session, origin) =>
        {
            points.Add(origin);
            return session.Camera;
        });
        new JsonLevelLoader(LevelPackage.Read(stream)).ApplyEntities(engine);
        Assert.Equal(count, points.Count);
        if (count > 0) Assert.Equal(new Vector[] { (5552, 912), (6352, 912) }, points);
    }


    private X2AssemblyMarker PrepareAssembly(bool limited)
    {
        PrepareFortressArt(false);
        Mock.Get(engine).Protected().Setup<SpriteSheet>("CreateSpriteSheet", ItExpr.IsAny<bool>(), ItExpr.IsAny<bool>())
            .Returns(() => new RoomObjectSheet());
        PrepareX2EncounterPlayer();
        PrepareEventSpawning();
        PrepareEnemyExplosion();
        Set("cameraConstraints", new List<Vector>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        engine.UseOriginalObjectSlots = limited;
        engine.Content.RegisterModule(new X2EnemiesModule());
        var room = new Box(5120, 768, 1536, 384);
        X2EncounterTerrain("00", room);
        engine.CameraConstraintsBox = room;
        engine.Camera.NoConstraints = true;
        engine.Camera.LeftTop = (5424, 800);
        var player = NewX2EncounterPlayer();
        player.Origin = (5552, 924);
        player.NoClip = true;
        player.InputLocked = player.Invincible = false;
        foreach (var actor in new[] { typeof(Scrambler), typeof(MechaArm) })
        {
            Prepare(actor);
            Get<HashSet<Type>>("preparedEntityAssets").Add(actor);
        }
        Get<HashSet<Type>>("preparedEntityAssets").Add(typeof(X2ActorDispatcher));
        engine.CallPrecacheAction<X2AssemblyMarker>();
        Assert.True(engine.Content.TryCreateEntity("logic_x2_assembly_marker", engine, (5552, 912), out var marker));
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).RestartScan();
        engine.CompleteGameplaySpawns();
        Assert.True(marker.Alive);
        return Assert.IsType<X2AssemblyMarker>(marker);
    }

    private void VisitAssembly(Entity actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X2AssemblyStartsAtTheMarkerAndLaunchesOrHandsTheBodyToTheClaw(bool limited, bool shoot)
    {
        using var graphics = new StageGraphics(engine);
        var marker = PrepareAssembly(limited);
        VisitAssembly(marker);
        VisitAssembly(marker);
        engine.CompleteGameplaySpawns();
        var line = Assert.Single(engine.Entities.OfType<X2AssemblyLine>());
        VisitAssembly(line);
        engine.CompleteGameplaySpawns();
        Assert.Equal(300, line.Remaining);
        var items = engine.Entities.OfType<AssemblyBelt>().OrderBy(item => item.ControllerPriority).ToArray();
        Assert.Equal(5, items.Length);
        Scrambler? body = null;
        MechaArm? arm = null;
        engine.ForegroundPalette = engine.PrecachePalette("Factory", new Color[128]);
        engine.PrecachePalette("flashingPalette", new Color[16]);
        using var carry = new MemoryStream();
        using var writer = new BinaryWriter(carry);
        for (int t = 0; t <= (shoot ? 813 : 637); t++)
        {
            if (t >= 110 && t < 410) engine.Camera.LeftTop = (5424 + 688 * (t - 109) / 300, 800);
            if (t == 465 && shoot)
            {
                arm = engine.Entities.Create<MechaArm>(new { Origin = new Vector(6344, 856) });
                arm.Spawn();
                engine.CompleteGameplaySpawns();
                arm.KillOnOffscreen = false;
            }
            if (t == 550) engine.Player.Origin = (6190, 951);
            if (t > 0)
            {
                foreach (var item in items)
                    if (!item.MarkedToRemove) VisitAssembly(item);
                if (body != null) VisitAssembly(body);
                if (arm != null && t > 465) VisitAssembly(arm);
                foreach (var lamp in engine.Entities.OfType<AssemblyLamp>().Where(l => l.Alive && !l.MarkedToRemove))
                    VisitAssembly(lamp);
                if (t > 7 && t < 476) VisitAssembly(Assert.Single(engine.Entities.OfType<AssemblyCover>()));
                engine.CompleteGameplaySpawns();
            }
            if (t == 7)
            {
                body = Assert.Single(engine.Entities.OfType<Scrambler>());
                Assert.True(body.OnConveyor);
                Assert.Equal("Assembly", body.CurrentAnimationName);
                Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
                Assert.Equal(-2, Assert.Single(engine.Entities.OfType<AssemblyCover>()).ObjectPlane);
            }
            if (t is 36 or 44 or 124)
            {
                Assert.Equal(t == 36 ? new Color(240, 144, 240, 255) :
                    t == 44 ? new Color(240, 40, 192, 255) : new Color(168, 240, 208, 255),
                    engine.ForegroundPalette.GetColor(92));
                Assert.Equal(t == 44 ? new Color(72, 24, 56, 255) : new Color(8, 24, 48, 255),
                    engine.ForegroundPalette.GetColor(79));
            }
            if (t == 123) Assert.Equal(new Vector(5600, 944), body!.Origin);
            if (t == 309) Assert.Equal(new Vector(5871, 914), body!.Origin);
            if (shoot && t >= 551)
            {
                if (t == 551) new MechaniloidProbe(0) { Alive = true }.Hurt(body!, 1);
                Assert.True(body!.OnConveyor);
                Assert.Equal(1, body.Health.Floor());
                if (t is >= 664 and <= 777)
                {
                    writer.Write(body.PixelOrigin.X.Floor());
                    writer.Write(body.PixelOrigin.Y.Floor());
                    writer.Write(arm!.CurrentAnimation.DrawOrigin.X.Floor());
                    writer.Write(arm.CurrentAnimation.DrawOrigin.Y.Floor());
                    writer.Write(arm.HoldRemaining);
                    writer.Write(arm.CurrentAnimation.CurrentFrame);
                    for (int part = 1; part <= 5; part++)
                    {
                        var link = arm.GetAnimation(part);
                        writer.Write(link.DrawOrigin.X.Floor());
                        writer.Write(link.DrawOrigin.Y.Floor());
                        writer.Write(link.CurrentFrame);
                    }
                }
                if (t == 668) Assert.True(body.Targeted);
                if (t == 677) Assert.True(body.Gripped);
                if (t == 678) Assert.Equal((6, 50), (body.AssemblyAction, arm!.HoldRemaining));
                if (t == 728) Assert.Equal(new Vector(6326, 948), body.Origin);
                if (t == 750) Assert.Equal(new Vector(6374, 937), body.Origin);
                if (t == 776) Assert.False(body.Targeted);
                if (t == 777)
                {
                    Assert.Equal(8, body.AssemblyAction);
                    Assert.Equal("2818EABBF1C74A605EB5D12C316225AEB9E2F4A0B02D05575C4BFF328F922090",
                        Convert.ToHexString(SHA256.HashData(carry.ToArray())));
                }
                if (t == 803)
                {
                    Assert.Equal(new Vector(6401, 996), body.Origin.RoundToFloor());
                    Assert.Equal(10, body.AssemblyAction);
                }
                if (t == 813) Assert.Equal(10, engine.Entities.OfType<ScramblerFragment>().Count());
                continue;
            }
            if (t == 632)
            {
                Assert.Equal(new Vector(6215, 945), body!.Origin);
                Assert.Equal(2, body.AssemblyAction);
                Assert.Equal(4, body.Health.Floor());
            }
            if (t == 634)
            {
                Assert.Same(body, Assert.Single(engine.Entities.OfType<Scrambler>()));
                Assert.False(body!.OnConveyor);
                Assert.Equal(1, body.Health.Floor());
                Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
            }
        }
        if (shoot) Assert.Empty(engine.Entities.OfType<ScramblerRotor>());
        else Assert.Single(engine.Entities.OfType<ScramblerRotor>());
        Assert.Equal(1, Assert.Single(engine.Entities.OfType<X2ActorDispatcher>()).ScramblerCount);
    }


    [Fact]
    public void X2AssemblyRetriesAFullBankAndTheSecondMarkerDoesNotStartAnotherLine()
    {
        using var graphics = new StageGraphics(engine);
        var marker = PrepareAssembly(true);
        var controllers = SnesObjectPoolController.X2StageControllers(engine).Pool;
        Assert.Equal(15, controllers.FreeCount);
        VisitAssembly(marker);
        VisitAssembly(marker);
        engine.CompleteGameplaySpawns();
        var line = Assert.Single(engine.Entities.OfType<X2AssemblyLine>());
        Assert.True(engine.Content.TryCreateEntity("logic_x2_assembly_marker", engine, (6352, 912), out var other));
        engine.Camera.LeftTop = (6112, 800);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).RestartScan();
        engine.CompleteGameplaySpawns();
        Assert.True(other.Alive);
        VisitAssembly(other);
        VisitAssembly(other);
        Assert.True(other.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<X2AssemblyLine>());
        var items = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        for (int i = 0; i < 12; i++) Assert.True(items.TryAllocate(i + 9000, out _));
        VisitAssembly(line);
        Assert.Empty(engine.Entities.OfType<AssemblyBelt>());
        Assert.Equal(4, items.FreeCount);
        items.Release(9000, Vector.NULL_VECTOR);
        VisitAssembly(line);
        Assert.Equal(5, engine.Entities.OfType<AssemblyBelt>().Count());
        Assert.Equal(0, items.FreeCount);
        for (int n = 0; n < 300; n++) VisitAssembly(line);
        Assert.Equal((1, 0), (line.Group, line.Remaining));
        engine.Player.Origin = (6400, 951);
        VisitAssembly(line);
        Assert.True(line.MarkedToRemove);
    }

    [Fact]
    public void X2AssemblyMaskKeepsEveryRevealedBodyPixel()
    {
        using var stream = typeof(AssemblyCover).Assembly.GetManifestResourceStream("Objects/X2/AssemblyCover.bin")!;
        using var reader = new BinaryReader(stream);
        var colors = NativeObjectArt.ReadColors(reader);
        var masks = NativeObjectArt.ReadGroup(reader, "Original", 17, reader.ReadBytes(28 * 32), colors);
        var full = NativeObjectArt.ReadFrame(reader, reader.ReadBytes(28 * 32), colors);
        Assert.Equal(748, full.Pixels.Count(c => c != 0));
        Assert.Equal(new[] { 6, 36, 86, 153, 204, 232, 281, 342, 430, 501, 552, 568, 578, 599, 631, 719, 747 },
            masks.Frames.Select(m => NativeObjectArt.ExcludeMask(full, m).Pixels.Count(c => c != 0)));
        Assert.Equal(748, full.Pixels.Count(c => c != 0));
    }


    [Theory]
    [InlineData(0, 7, false)]
    [InlineData(9, 4, false)]
    [InlineData(9, 4, true)]
    public void X2MechaArmUsesTheResidentRowForAllFiveLinksAndTheClaw(ushort stage, byte bank, bool mounted)
    {
        using var graphics = PrepareRoomGraphics(mounted);
        engine.Content.RegisterModule(new X2EnemiesModule());
        Set("<CurrentStage>k__BackingField", stage);
        MechaArm.Precache();
        var arm = (MechaArm)Spawn(typeof(MechaArm));
        Assert.Equal(bank, arm.OriginalObjectPalette);
        var sheet = Assert.IsType<RoomObjectSheet>(arm.SpriteSheet);
        Assert.Equal(21, sheet.OpaqueFrames.Count);
        var palette = engine.GetPaletteByName(MechaArm.Data.Key);
        Assert.Same(palette, arm.Palette);
        Assert.Same(palette, engine.WorldSpritePalette(arm));
        Assert.Equal(new Color(160, 32, 32, 255), palette.GetColor(5));
        Assert.Equal(new Color(232, 232, 232, 255), palette.GetColor(7));
        Mock.Get(engine).Invocations.Clear();
        arm.Render(engine);
        var draws = Mock.Get(engine).Invocations.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
        Assert.Equal(6, draws.Length);
        foreach (var draw in draws)
        {
            Assert.Contains(Assert.IsAssignableFrom<ITexture>(draw.Arguments[0]), sheet.OpaqueFrames);
            Assert.Same(palette, draw.Arguments[1]);
        }
    }

    [Fact]
    public void X2AssemblyMotionMatchesAllFiveItemsAndTheirCover()
    {
        var batch = new AssemblyBatch();
        var items = Enumerable.Range(0, 5).Select(i => new AssemblyMotion(i, batch)).ToArray();
        var cover = new AssemblyCoverMotion();
        using var trace = new MemoryStream();
        using var writer = new BinaryWriter(trace);
        for (int t = 0; t < 665; t++)
        {
            if (t >= 9 && t <= 476) cover.Advance(items[2].Station);
            foreach (var item in items)
            {
                if (item.Running && item.Middle && item.Action == 0) batch.Loaded = true;
                if (t > 0 && item.State != 0) item.Advance();
                writer.Write(item.State);
                writer.Write(item.Action);
                writer.Write(item.Origin.X.RawValue >> 8);
                writer.Write(item.Origin.Y.RawValue >> 8);
                writer.Write(item.Velocity.X.RawValue >> 8);
                writer.Write(-item.Velocity.Y.RawValue >> 8);
                writer.Write(item.Timer);
                writer.Write(item.Stop);
                writer.Write(item.Slope);
                writer.Write(item.Flag);
                writer.Write(item.Station);
                writer.Write(item.Pose);
            }
            if (t is >= 8 and <= 476)
            {
                writer.Write(cover.State);
                writer.Write(cover.Pose);
            }
            if (t == 633) batch.Launched = true;
        }
        Assert.Equal("263D2A482FEC669BCA926E07492F225AF0BD8619011ACDB694D23920821D26BB",
            Convert.ToHexString(SHA256.HashData(trace.ToArray())));
    }
}

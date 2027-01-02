using Moq;
using Moq.Protected;
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Sound;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1WhirlpoolStageTests
{
    [Theory]
    [InlineData(1, 536, 171)]
    [InlineData(10, 485, 141)]
    public void X1WhirlpoolAppliesTheJumpAndLiftTogether(int duration, int releaseY, int fraction)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX1(1, 1, levelTest: true);
        var game = stage.Game;
        for (int i = 0; i < 400; i++) stage.Tick();
        var player = game.Player;
        player.Origin = (4398, 548);
        game.Camera.SetOrigin(game.Camera.Origin + new Vector(4270, 452) - game.Camera.LeftTop, false);
        game.Entities.OfType<CameraEventSpawner>().Single().OnCameraUpdated();

        // Enter from the left so the camera admits the native event.
        // From first contact on, let the stage advance without corrections.
        for (int i = 0; i < 400; i++)
        {
            // The reference enters at 548 + 223/256, before water gravity.
            player.Origin = (System.Math.Min(4592, 4398 + 3 * i), FixedSingle.FromSubpixels(548 * 256 + 223));
            player.Velocity = (0, 0);
            stage.Tick();
            if (game.Entities.OfType<X1WhirlpoolController>().Any(w => w.Alive && w.Phase == 4 && w.Remaining == 254))
                break;
        }
        for (int i = 0; i < 11; i++) stage.Tick();
        Assert.True(player.Falling);
        Assert.Equal(FixedSingle.FromSubpixels(538 * 256 + 107), player.Origin.Y);
        for (int i = 0; i < duration; i++)
        {
            stage.Tick(Keys.JUMP);
            Assert.Equal(FixedSingle.FromSubpixels(-1363 + i * 33), player.Velocity.Y);
        }
        stage.Tick(Keys.NONE);
        Assert.True(player.Falling);
        Assert.Equal(0, player.Velocity.Y);
        Assert.Equal(FixedSingle.FromSubpixels(releaseY * 256 + fraction), player.Origin.Y);
    }
}

public partial class CommonEnemyIntegrationTests
{
    private X1WhirlpoolController EnterColumnArea(bool slots = false)
    {
        var level = LevelPackage.Read(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp.LevelSandbox", "Assets", "Levels", "X1", "01.xlevel"));
        engine.PlayerProfile = PlayerProfile.X1Strict;
        engine.UseOriginalObjectSlots = slots;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, level.Stage);
        PrepareEventSpawning();
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns<int>(id => new Mock<Scene>(id).Object);
        var loader = new JsonLevelLoader(level);
        Set("customLevel", loader);
        loader.ApplyGeometry(engine);
        var layout = engine.World.ForegroundLayout;
        Set("partition", new Partition<Entity>(layout.BoundingBox, layout.SceneRowCount, layout.SceneColCount));
        var native = level.Entries["events/native.json"].EnumerateArray();
        var row = Assert.Single(native, e => e.GetProperty("type").GetInt32() == 1 && e.GetProperty("id").GetInt32() == 0x16);
        Assert.Equal(35, row.GetProperty("index").GetInt32());
        var position = new Vector(row.GetProperty("x").GetInt32(), row.GetProperty("y").GetInt32());
        Assert.Equal(new Vector(4544, 656), position);
        foreach (var type in new[] { typeof(X1WhirlpoolController), typeof(X1WhirlpoolBubble) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(4444 + 128, 432 + 128, false);
        var player = Target();
        player.Origin = (4444, 512);
        player.LastOrigin = player.Origin;
        engine.RNG.UpdateSeed(0x1234);
        var controller = X1WhirlpoolController.Create(engine, position, row.GetProperty("subtype").GetUInt16());
        Assert.NotNull(controller);
        engine.CompleteGameplaySpawns();
        return controller;
    }

    private static void AdvanceColumns(X1WhirlpoolController controller, int count)
    {
        for (int i = 0; i < count; i++) TickRecoveryActor(controller);
    }

    private void ColumnMap(int x, int y, int id) =>
        Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", id),
            engine.World.ForegroundLayout.GetMapFrom((x, y)));

    [Theory]
    [InlineData(0)]
    [InlineData(5)]
    public void X1WhirlpoolPulsesOnceAcrossAllColumnsOnTheActiveClock(int offset)
    {
        var controller = EnterColumnArea();
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        clock.SetValue(engine, 0L);
        int start = (offset - engine.Player.X1LogicCounter) & 255;
        for (int i = 0; i <= 575; i++)
        {
            clock.SetValue(engine, (long)start + i);
            TickRecoveryActor(controller);
        }

        var expected = Enumerable.Range(301, 255).Where(i => ((i + offset) & 15) == 0);
        Assert.Equal(expected, cues.Select(c => (int)(c.Frame - start)));
        Assert.All(cues, c => Assert.True(c is { Game: OriginalGame.X1, Command: 0x75, Context: "Common", Loop: false }));
    }

    [Fact]
    public void X1WhirlpoolSkipsIneligibleVisitsEvenOnPulseFrames()
    {
        var controller = EnterColumnArea();
        AdvanceColumns(controller, 301);
        Assert.Equal(4, controller.Phase);
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        clock.SetValue(engine, engine.FrameCounter + (16 - (engine.Player.X1LogicCounter & 15)));
        engine.Player.Origin = (6144, 512);
        TickRecoveryActor(controller);
        Assert.Empty(cues);
        Assert.Equal(255, controller.Remaining);
        engine.Player.Origin = (6143, 512);
        TickRecoveryActor(controller);
        Assert.Single(cues);
    }

    [Fact]
    public void X1WhirlpoolHasBothWarningRowsAndAllThreeActiveRows()
    {
        using var stream = GetType().Assembly.GetManifestResourceStream("Objects/X1/LaunchWhirlpool.bin");
        Assert.NotNull(stream);
        Assert.Equal(160, stream.Length);
        Assert.Equal("CB56C61D344DC4EE15829DA5AF618F7E98A467F8BFE3DECC644B85402F7AF0DE",
            Convert.ToHexString(SHA256.HashData(stream)));
    }

    [Fact]
    public void X1WhirlpoolUsesTheFourMapOriginsAndRestoresTheBaseStrips()
    {
        var controller = EnterColumnArea();
        (int x, int y, int rows)[] columns = [(4592, 688, 16), (5072, 672, 15), (5296, 640, 13), (5712, 656, 14)];
        AdvanceColumns(controller, 240); // setup, then 239 admitted visits
        Assert.Equal((0, 1), (controller.Phase, controller.Remaining));
        TickRecoveryActor(controller);
        Assert.Equal((2, 60), (controller.Phase, controller.Remaining));
        Assert.Equal(0, controller.PaletteFrame);
        foreach (var (x, y, _) in columns)
        {
            ColumnMap(x - 16, y, 0x33);
            ColumnMap(x, y, 0x34);
        }

        AdvanceColumns(controller, 59);
        Assert.Equal((2, 1), (controller.Phase, controller.Remaining));
        TickRecoveryActor(controller);
        Assert.Equal((4, 255), (controller.Phase, controller.Remaining));
        Assert.Equal(2, controller.PaletteFrame);
        foreach (var (x, _, rows) in columns)
        {
            ColumnMap(x - 16, 448, 0x33);
            ColumnMap(x, 448, 0x34);
            for (int row = 1; row < rows; row++)
            {
                ColumnMap(x - 16, 448 + 16 * row, 0x167);
                ColumnMap(x, 448 + 16 * row, 0x168);
            }
        }

        AdvanceColumns(controller, 2);
        Assert.Equal(2, controller.PaletteFrame);
        TickRecoveryActor(controller);
        Assert.Equal(3, controller.PaletteFrame);
        AdvanceColumns(controller, 251);
        Assert.Equal((4, 1), (controller.Phase, controller.Remaining));
        Assert.Equal(2, controller.PaletteFrame);
        engine.Player.Velocity = (1, FixedSingle.FromSubpixels(480));
        TickRecoveryActor(controller);
        Assert.Equal((0, 240), (controller.Phase, controller.Remaining));
        Assert.Equal(3, controller.PaletteFrame);
        Assert.Equal(new Vector(1, 2), engine.Player.Velocity);
        foreach (var (x, _, rows) in columns)
            for (int row = 0; row < rows; row++)
                for (int dx = -16; dx <= 0; dx += 16)
                    ColumnMap(x + dx, 448 + 16 * row, x == 4592 ? 1 : 0x14A);
        Assert.False(controller.MarkedToRemove);
        TickRecoveryActor(controller);
        Assert.Equal(239, controller.Remaining);
    }

    [Fact]
    public void X1WhirlpoolRequiresAnAdmittedPlayerAndRetainsOneSlotAcrossInactivity()
    {
        var controller = EnterColumnArea(true);
        Assert.Null(X1WhirlpoolController.Create(engine, controller.Origin, 1));
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        Assert.True(pool.TryGetOwnedSlot(controller.Index, out var slot));
        Assert.Equal(0x1928, slot.Address);
        TickRecoveryActor(controller);
        var player = engine.Player;
        foreach (var (x, y) in new[] { (4443, 512), (6144, 512), (4444, 848), (4444, -1) })
        {
            player.Origin = (x, y);
            TickRecoveryActor(controller);
            Assert.Equal(240, controller.Remaining);
        }
        player.Origin = (6143, 847);
        TickRecoveryActor(controller);
        Assert.Equal(239, controller.Remaining);
        player.Health = 0;
        TickRecoveryActor(controller);
        Assert.Equal(239, controller.Remaining);
        player.Health = 1;
        player.Origin = (4444, 0);
        TickRecoveryActor(controller);
        Assert.Equal(238, controller.Remaining);
        Assert.True(pool.TryGetOwnedSlot(controller.Index, out var retained));
        Assert.Equal(slot.Address, retained.Address);
    }

    [Fact]
    public void X1WhirlpoolExhaustedPoolHonorsTheBorrowedWordAndTheFullRetryDelay()
    {
        var controller = EnterColumnArea(true);
        Assert.False(controller.TryReserveEffectSlot());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int i = 2; i < 31; i++) Assert.True(pool.TryAllocateAt(5000 + i, i, out _));
        AdvanceColumns(controller, 302);
        Assert.True(pool.IsVacant(1));
        Assert.Equal(0x1234, engine.RNG.Value);
        pool.Release(5002, (0, 0));
        AdvanceColumns(controller, 14);
        Assert.Equal(0x1234, engine.RNG.Value);
        Assert.True(pool.IsVacant(2));
        TickRecoveryActor(controller);
        Assert.NotEqual(0x1234, engine.RNG.Value);
        Assert.True(pool.IsVacant(1));
        Assert.False(pool.IsVacant(2));
    }

    [Fact]
    public void X1WhirlpoolOffersTheChildBeforeLiftingXAndDoesNotBorrowTheAdjacentRecord()
    {
        var controller = EnterColumnArea(true);
        AdvanceColumns(controller, 301);
        var player = engine.Player;
        player.Origin = (4592.25, 582.5);
        player.LastOrigin = (4589, 582);
        player.Velocity = (2, FixedSingle.FromSubpixels(480));
        TickRecoveryActor(controller);
        Assert.Equal(new Vector(4590.25, 581.5), player.Origin);
        Assert.Equal(new Vector(2, 0), player.Velocity);
        Assert.False(player.IsCaptured);
        engine.CompleteGameplaySpawns();
        var actor = Assert.Single(engine.Entities.OfType<IX1SmallPoolEffect>(), e => e != controller);
        Assert.Equal(2, actor.NativeSlot);
        var child = Assert.IsAssignableFrom<Sprite>(actor);
        Assert.Equal(new Vector(4582, 602), child.Origin.RoundToFloor());
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(0x42D), -1), child.Velocity);
    }
}

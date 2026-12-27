using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Timing;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // Use a real streamed line and the door/transfer clocks. The synthetic
    // level already selects group six so the repeated command needs no assets.
    [Fact]
    public void X1PenguinDoorGraphicsRetainsTheSideUntilTheCueReturns()
    {
        PreparePenguinEntry();
        var player = engine.Player;
        using var archive = LevelPackageTests.Archive(LevelPackageTests.Fixture());
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!
            .SetValue(engine, engine.CurrentResourceState with { ObjectTile = 6 });
        Set("lastCameraLeftTop", engine.Camera.LeftTop);
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        var type = typeof(ChangeDynamicPropertyTrigger);
        var actions = (Dictionary<string, PrecacheAction>) typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var line = engine.Entities.Create<ChangeDynamicPropertyTrigger>().Target;
        line.Origin = (64, 303);
        line.Property = DynamicProperty.OBJECT_TILE;
        line.Forward = 6;
        line.Backward = 5;
        line.SpawnOnNear = line.Enabled = line.Alive = true;
        var active = new EntitySet<Entity>();
        active.Add(line);
        Set("aliveEntities", active);
        line.RestoreObservedSide(player, SplitterTriggerDirection.BACKWARD);
        var sides = new List<SplitterTriggerDirection>();
        line.SplitterTriggerEvent += (_, _, side) => sides.Add(side);

        engine.FreezeSprites(player);
        player.StartBossDoorCrossing();
        line.PreThink();
        line.DoFrame();
        Assert.Empty(sides);
        Assert.Equal(SplitterTriggerDirection.BACKWARD, line.LastObservedSide(player));
        Assert.Null(engine.CaptureX1Transfers());

        player.StopBossDoorCrossing();
        engine.UnfreezeSprites();
        // The miniature room omits the 84 closing visits and floor sweep.
        player.SetStandState(0, false);
        player.RestoreX1BusterCharge(new(8, 4, 2, 1, 2, true));
        var advance = typeof(BaseEngine).GetMethod("AdvanceX1Transfer", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Func<bool>>(engine);
        Action ActionFor(string name) => typeof(BaseEngine).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Action>(engine);
        var effects = ActionFor("HandleScreenEffects");
        var graphics = ActionFor("FinishX1HighwayGraphics");
        using var source = new GZipStream(File.OpenRead(Path.Combine(
            AppContext.BaseDirectory, "Fixtures/X1/penguin-fight.bin.gz")), CompressionMode.Decompress);
        var ram = new byte[8192];
        for (int i = 0; i < 338; i++)
            source.ReadExactly(ram);
        engine.StartBossBattle();
        bool waiting = false;
        var predicted = new List<int>();
        for (int i = 338; i <= 364; i++)
        {
            // Predict each admission from the previous managed state. Read
            // the corresponding reference sample only after the dispatch.
            byte previous = ram[0x0B9C];
            bool inside = engine.PendingX1MusicCommand.HasValue;
            if (i != 338)
            {
                if (inside || waiting)
                    Assert.False(advance());
                else
                {
                    effects();
                    graphics();
                }
            }
            source.ReadExactly(ram);
            Assert.Equal(i != 338 && (inside || waiting), previous == ram[0x0B9C]);
            var side = ram[0x1D38 + 2] == 2 ? SplitterTriggerDirection.BACKWARD : SplitterTriggerDirection.FORWARD;
            Assert.Equal(side, line.LastObservedSide(player));
            Assert.Equal(side == SplitterTriggerDirection.FORWARD ? 1 : 0, sides.Count);
            var sample = engine.HighwayGraphicsSample;
            if (ram[0x40] != 0)
            {
                Assert.Equal(ram[0x1F08], sample.Group);
                Assert.Equal(ram[0x98], sample.Key);
                Assert.Equal(ram[0xF4] != 0, sample.Busy);
                Assert.Equal(ram[0x1F25], sample.Tiles);
            }
            else
                Assert.Equal(default, sample);

            if (waiting)
            {
                Assert.Equal(0xB2D9, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0x2BD)));
                Assert.Equal(0, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xFA)));
            }
            waiting = false;
            if (engine.CaptureX1Transfers() is { } saved)
            {
                waiting = JsonNode.Parse(saved)!["MissedDispatches"]!.GetValue<int>() == 1;
                engine.RestoreX1Transfers(null);
                engine.RestoreX1Transfers(saved);
                Assert.Equal(saved, engine.CaptureX1Transfers());
            }
            if (waiting)
            {
                predicted.Add(i + 1);
                Assert.Equal(7, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xFA)));
            }
        }
        Assert.Equal(new[] { 361 }, predicted);
        Assert.Equal(SplitterTriggerDirection.FORWARD, Assert.Single(sides));
        Assert.Null(engine.CaptureX1Transfers());
    }

    [Fact]
    public void X1PenguinDoorGraphicsTailDependsOnTheChargeAndPreviousUpload()
    {
        static bool Overrun(bool charged, int previousTiles, int parts = 8)
        {
            var state = new X1HighwayGraphics(6, 1, 0, 0, previousTiles) { Stage = 8 };
            var work = new X1StageGraphicsWork().Measure(0, 0, 0, 0, parts, charged, false, 0);
            state = state.Advance(work, out var first, out bool held);
            Assert.Equal(0x62, first.Key);
            Assert.True(first.Busy);
            Assert.False(held);
            state = state.Advance(work, out var second, out held);
            Assert.Equal(held, second.Busy);
            Assert.Equal(1, state.Upload);
            Assert.True(state.IsValid());
            return held;
        }

        Assert.True(Overrun(true, 62));
        Assert.False(Overrun(false, 62));
        Assert.True(Overrun(true, 62, 7));
        Assert.False(Overrun(true, 0, 7));
    }
}

using XSharp.Engine;
using XSharp.Enemies.X2;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.IO;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class ReadyCheckpoint : EntityReference<Checkpoint>
    {
        internal ReadyCheckpoint(Vector position) => target = new Checkpoint { CharacterPos = position };
    }

    private sealed class ActiveBanner : EntityReference<ReadyHUD>
    {
        internal ActiveBanner() => target = new ReadyHUD { Alive = true };
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ReadySceneryHoldsVolcanoCharacterTransfersUntilTheEnemyPass(bool limited)
    {
        var player = Target();
        player.Alive = false;
        Set("readyHUD", new ActiveBanner());
        engine.UseOriginalObjectSlots = limited;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(1408, 1648, false);
        var type = limited ? typeof(X2VolcanoTransfer) : typeof(X2VolcanoAnimation);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new(type) { Called = true };
        X2VolcanoAnimation timer = limited ? engine.Entities.Create<X2VolcanoTransfer>().Target :
            engine.Entities.Create<X2VolcanoAnimation>().Target;
        timer.Spawn();
        timer.NotifySpawn();
        timer.PostSpawn();
        void Step()
        {
            timer.PreThink();
            timer.DoFrame();
            timer.PostThink();
        }
        for (int i = 0; i < StageReadySequence.Allocated; i++)
        {
            Step();
            Assert.Equal(X2VolcanoAnimation.TransferPhase.Pending, timer.Phase);
            Assert.False(timer.RequestPending);
        }
        Set("readyHUD", null);
        player.Alive = true;
        Step();
        Assert.Equal(X2VolcanoAnimation.TransferPhase.Cycling, timer.Phase);
        Assert.True(timer.RequestPending);
        Assert.Equal(8, timer.Remaining);
    }

    [Theory]
    [InlineData("X1", 0x0C, 128, 768)]
    [InlineData("X2", 0x08, 80, 256)]
    [InlineData("X2", 0x09, 80, 256)]
    [InlineData("X3", 0x03, 384, 1024)]
    public void ReadySceneryUsesTheCheckpointBeforeThePlayerSpawns(string game, int selector, int x, int y)
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = game;
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        var checkpoint = new ReadyCheckpoint((x, y));
        Set("currentCheckpoint", checkpoint);
        var player = Target();
        player.Origin = (0, 0);
        player.Alive = false;
        player.Health = 0;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PaletteAnimation).AssemblyQualifiedName!] =
            new(typeof(PaletteAnimation)) { Called = true };
        var actor = engine.Entities.Create<PaletteAnimation>(new
        {
            Origin = new Vector(128, 384),
            Program = $"animations/palette-{selector:X2}.json",
            InitializeImmediately = game == "X1", HorizontalOnly = game == "X1",
            SpawnOnCameraColumn = true
        }).Target;
        actor.ActivationBounds = selector switch
        {
            12 => new Box(0, 0, 3968, 32767),
            8 => new Box(0, 0, 767, 575),
            9 => new Box(0, 800, 8191, 7391),
            _ => new Box(256, 256, 2687, 1279)
        };
        actor.DeferCameraAdmission = game == "X3";
        int[] durations = selector switch
        {
            12 => [4, 4, 4],
            8 => [63, 10, 10, 42, 10, 10],
            9 => [79, 10, 10, 42, 10, 10],
            _ => [16, 16, 16, 16]
        };
        actor.Prepare(new PaletteAnimationData
        {
            Frames = durations.Select(d => new PaletteAnimationFrame { Duration = d, Colors = [1] }).ToArray()
        });
        actor.Spawn();
        actor.NotifySpawn();
        actor.PostSpawn();
        Set("readyHUD", new ActiveBanner());
        var writes = new List<int>();
        if (game == "X1")
        {
            var initial = actor.Remaining;
            engine.AdvanceX1OpeningPalettes(StageReadySequence.Allocated);
            Assert.Equal(initial, actor.Remaining);
        }
        for (int visit = 1; visit <= StageReadySequence.Allocated; visit++)
        {
            int remaining = StageReadySequence.Allocated - visit;
            if (game == "X1") engine.AdvanceX1OpeningPalettes(remaining);
            else if (game == "X2") engine.AdvanceX2OpeningPalettes(remaining);
            else actor.AdvanceSequence();
            if (actor.Remaining == durations[actor.AnimationFrame]) writes.Add(visit);
        }
        int[] expected = selector switch
        {
            12 => Enumerable.Range(0, 41).Select(i => 1 + i * 4).ToArray(),
            8 => [2, 65, 75, 85, 127, 137, 147],
            9 => [],
            _ => Enumerable.Range(0, 11).Select(i => 2 + i * 16).ToArray()
        };
        Assert.Equal(expected, writes);
        Assert.False(player.Alive);
        Assert.Equal(Vector.NULL_VECTOR, player.Origin);
        int held = actor.Remaining;
        player.Dead = true;
        actor.AdvanceSequence();
        Assert.Equal(held, actor.Remaining);
        player.Dead = false;
        Set("readyHUD", null);
        actor.AdvanceSequence();
        Assert.Equal(held, actor.Remaining);
        player.Origin = selector == 9 ? (80, 800) : (x, y);
        player.Health = 16;
        player.Alive = true;
        actor.AdvanceSequence();
        Assert.NotEqual(held, actor.Remaining);
    }
}

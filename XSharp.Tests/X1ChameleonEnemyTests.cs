using System.Text.Json.Nodes;
using Moq;
using Moq.Protected;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.AxeMax;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Engine.World;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static readonly Lazy<LevelPackage> forest = new(() => LevelPackage.Read(Path.Combine(
        NativeLevelAnimationTests.Root, "XSharp.LevelSandbox", "Assets", "Levels", "X1", "02.xlevel")));

    // Use the shipped foreground and placements. Isolate the selected package entity
    // so that contacts with X and unrelated enemy attacks do not drive the test.
    private T AdmitForestEnemy<T>(int index, bool nativeSlots) where T : Sprite
    {
        var package = forest.Value;
        engine.PlayerProfile = PlayerProfile.X1Strict;
        engine.UseOriginalObjectSlots = nativeSlots;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
        engine.Content.RegisterModule(new X1EnemiesModule());
        PrepareEventSpawning();
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        new JsonLevelLoader(package).ApplyGeometry(engine);
        var layout = engine.World.ForegroundLayout;
        Set("partition", new Partition<Entity>(layout.BoundingBox, layout.SceneRowCount, layout.SceneColCount));
        var record = package.Entries["events/native.json"][index];
        int x = record.GetProperty("x").GetInt32(), y = record.GetProperty("y").GetInt32();
        var placement = Assert.Single(package.Entries["entities/entities.json"].EnumerateArray(), entity =>
            entity.GetProperty("Properties").TryGetProperty("origin", out var origin) &&
            JsonLevelLoader.Position(origin) == new Vector(x, y));
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X1";
        fixture["entities/entities.json"].AsArray().Add(JsonNode.Parse(placement.GetRawText()));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var apply in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            apply(engine);
        var actor = Assert.Single(engine.Entities.OfType<T>());
        Assert.True(actor.SpawnOnCameraColumn);
        Assert.Equal(new Vector(x, y), actor.ProximitySpawnOrigin);
        int left = (x & ~31) - 256;
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(left - 1 + 128, 624, false);
        scanner.OnCameraUpdated();
        Assert.False(actor.Spawning);
        engine.Camera.SetOrigin(left + 128, 624, false);
        scanner.OnCameraUpdated();
        Assert.True(actor.Spawning);
        Assert.Equal(nativeSlots ? 0xE68 : 0, actor.CameraEventSlotAddress);
        return actor;
    }

    private void PrepareForestLumberjack()
    {
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(AxeMax), typeof(AxeMaxTrunkBase), typeof(AxeMaxTrunk),
                                     typeof(AxeMaxLumberjack), typeof(AxeMaxTrunkHurtbox) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var sheet = new MemorySheet();
        foreach (string name in new[] { "Idle", "Laughing", "Throwing" })
        {
            var sequence = sheet.AddFrameSquence(name);
            foreach (var cell in X1AxeMaxArtData.Frames)
                sequence.AddFrame(new Box(cell.Left, cell.Top, cell.Width, cell.Height), AxeMaxLumberjack.HITBOX);
        }
        foreach (var part in new[] {
            (Name: "TrunkBase", Index: 11, Hitbox: AxeMaxTrunkBase.HITBOX),
            (Name: "TrunkIdle", Index: 12, Hitbox: AxeMaxTrunk.IDLE_HITBOX),
            (Name: "TrunkThrown", Index: 13, Hitbox: AxeMaxTrunk.IDLE_HITBOX) })
        {
            var cell = X1AxeMaxArtData.Frames[part.Index];
            sheet.AddFrameSquence(part.Name).AddFrame(new Box(cell.Left, cell.Top, cell.Width, cell.Height), part.Hitbox);
        }
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["AxeMax"] = sheets.Count;
        sheets.Add(sheet);
        Get<Dictionary<string, int>>("precachedPalettesByName")["axeMaxPalette"] = 0;
    }

    [Theory]
    [InlineData(5, false)]
    [InlineData(6, false)]
    [InlineData(9, false)]
    [InlineData(5, true)]
    [InlineData(6, true)]
    [InlineData(9, true)]
    public void X1ForestAxeMaxReleasesTheFirstLogFromThePlacedAnchor(int index, bool nativeSlots)
    {
        PrepareForestLumberjack();
        var actor = AdmitForestEnemy<AxeMax>(index, nativeSlots);
        var anchor = actor.Origin;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        var active = Get<EntitySet<Entity>>("aliveEntities");
        int left = engine.Camera.Left.Floor();
        var pile = actor.TrunkBase;
        var body = actor.Lumberjack;
        for (int tick = 0; tick <= 66; tick++)
        {
            clock.SetValue(engine, (long)tick + 1);
            engine.Camera.SetOrigin(left + 128 + System.Math.Min(112, tick * 2), 624, false);
            engine.CompleteGameplaySpawns();
            foreach (var entity in active)
                entity.PreThink();
            engine.AdvanceEntityControllers(false);
            foreach (var entity in active)
                engine.CompleteEntityPostThink(entity);
            Assert.False(actor.MarkedToRemove);
            Assert.Equal(body.OriginalControl.Animation.Frame, body.CurrentAnimation.CurrentFrame);
            if (tick == 0)
            {
                Assert.True(pile.Spawning);
                Assert.Equal(2, pile.TrunkPile.Count);
                Assert.Equal(anchor - (0, 16), pile.TrunkPile[0].Target.Origin);
                Assert.Equal(anchor - (0, 32), pile.TrunkPile[1].Target.Origin);
                if (nativeSlots)
                {
                    var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
                    Assert.True(pool.TryGetOwnedSlot(pile.Index, out var slot));
                    Assert.Equal(0x1428, slot.Address);
                    for (int i = 0; i < 2; i++)
                    {
                        Assert.True(pool.TryGetOwnedSlot(pile.TrunkPile[i].Target.Index, out var log));
                        Assert.Equal(0x1468 + 64 * i, log.Address);
                    }
                    Assert.True(pool.IsVacant(3));
                }
            }
            if (tick == 30)
            {
                Assert.All(pile.TrunkPile, log => Assert.True(log.Target.Hurtbox.Alive));
                Assert.True(body.Throwing, $"Anchor {anchor}, base {pile.Origin}, ready {pile.IsReady}, timer {body.OriginalControl.Timer}");
            }
            if (tick < 66)
                Assert.Equal(0, pile.ThrownTrunkCount);
        }
        Assert.Equal(1, pile.ThrownTrunkCount);
        Assert.Single(pile.TrunkPile);
        Assert.Equal(anchor, actor.Origin);
        Assert.Equal(anchor, pile.Origin);
        Assert.Equal(anchor + (32, -14), body.Origin);
    }

    [Theory]
    [InlineData(25, 704, false)]
    [InlineData(26, 736, false)]
    [InlineData(28, 704, false)]
    [InlineData(29, 704, false)]
    [InlineData(30, 688, false)]
    [InlineData(25, 704, true)]
    [InlineData(26, 736, true)]
    [InlineData(28, 704, true)]
    [InlineData(29, 704, true)]
    [InlineData(30, 688, true)]
    public void X1ForestCragManLeavesTheCeilingAtTheHorizontalTrigger(int index, int floor, bool nativeSlots)
    {
        Prepare(typeof(CragMan));
        var actor = AdmitForestEnemy<CragMan>(index, nativeSlots);
        Assert.False(actor.UsesGenericController);
        var marker = actor.Origin;
        var player = Target();
        player.Origin = (marker.X - 80, floor - 20);
        engine.Camera.SetOrigin(marker.X - 48, 624, false);
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        engine.CompleteGameplaySpawns();
        for (int i = 0; i < 5; i++)
            TickRecoveryActor(actor);
        Assert.Equal(marker, actor.Origin);
        Assert.False(actor.Landed);
        Assert.Empty(sounds);
        player.Origin += (1, 0);
        TickRecoveryActor(actor);
        Assert.Equal(marker, actor.Origin);
        TickRecoveryActor(actor);
        Assert.Equal(marker + (0, 0.25), actor.Origin);
        Assert.Equal("Original", actor.CurrentAnimationName);
        Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
        Assert.Empty(sounds);
        for (int i = 0; i < 60 && sounds.Count == 0; i++)
        {
            Assert.Equal(((ushort) 0xA94E, (byte) 2), actor.ScriptClock);
            Assert.Equal(0, actor.CurrentAnimation.CurrentFrame);
            TickRecoveryActor(actor);
        }
        Assert.Equal(1, actor.CurrentAnimation.CurrentFrame);
        Assert.Equal(((ushort) 0xA984, (byte) 34), actor.ScriptClock);
        Assert.Equal(0x20, Assert.Single(sounds).Command);
        Assert.Equal(floor - 17, actor.Origin.Y.Floor());
        Assert.Equal(floor - 1, actor.Hitbox.Bottom.Floor());
        Assert.Equal(floor - 1, actor.CollisionBox.Bottom.Floor());
        Assert.True(actor.Velocity.Y < 0);
        var impact = actor.Origin;
        TickRecoveryActor(actor);
        Assert.True(actor.Origin.Y < impact.Y);
        for (int i = 0; i < 30 && !actor.Landed; i++)
            TickRecoveryActor(actor);
        Assert.True(actor.Landed);
        Assert.Single(sounds);
    }
}

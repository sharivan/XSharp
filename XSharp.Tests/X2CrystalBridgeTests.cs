using Moq;
using XSharp.Enemies.X2;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(40)]
    public void CrystalBridgeUsesVehicleContactAndClearsBeforeAllocatingDebris(int free)
    {
        PrepareX2CameraPool(true);
        PrepareCrystalBlock();
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(CrystalBridge).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(CrystalBridge)) { Called = true };
        var package = X2EncounterTerrain("06", new Box(1360, 1120, 256, 192));
        var row = package.Entries["events/native.json"].EnumerateArray().Single(e =>
            e.GetProperty("type").GetInt32() == 3 && e.GetProperty("id").GetInt32() == 0x4F);
        Vector anchor = (row.GetProperty("x").GetInt32(), row.GetProperty("y").GetInt32());
        Assert.Equal(new Vector(1472, 1208), anchor);
        Target().Origin = anchor;
        engine.Camera.SetOrigin(anchor, false);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x4F, engine, 0, anchor, out var bridge));
        bridge.CreateResources();
        engine.CompleteGameplaySpawns();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(bridge.Alive);
        StepCrystalRoom(bridge);
        for (int x = 1408; x <= 1520; x += 16) CrystalMap((x, 1200), 1);

        var armor = ReinforcedArmor((1472, 1164));
        for (int i = 0; i < 2; i++) armor.Control.Step(Keys.NONE, Keys.NONE, true, false, false);
        Assert.True(armor.Control.Mount());
        StepCrystalRoom(bridge);
        CrystalMap((1472, 1200), 1);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = free; i < 40; i++) Assert.True(pool.TryAllocate(600 + i, out _));
        armor.Origin += (0, 1);
        StepCrystalRoom(bridge);
        for (int x = 1408; x <= 1520; x += 16) CrystalMap((x, 1200), 0);
        CrystalMap((1392, 1200), 392);
        CrystalMap((1536, 1200), 358);
        Assert.True(bridge.MarkedToRemove || !bridge.Alive);
        var pieces = engine.Entities.OfType<X2EnemyDebris>().ToArray();
        Assert.Equal(System.Math.Min(13, free), pieces.Length);
        for (int i = 0; i < pieces.Length; i++)
        {
            Assert.Equal(new Vector(1504 - 8 * i, 1208), pieces[i].Origin);
            Assert.InRange(pieces[i].FragmentSubtype, (byte)0x85, (byte)0x88);
        }
    }
}

[Collection("Engine singleton")]
public sealed class X2CrystalBridgeStageTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RabbitBreaksTheBridgeInThePackagedShaft(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots);
        var armor = EnterRabbit(stage);
        var game = stage.Game;
        var player = game.Player;
        bool seen = false;
        for (int t = 0; t < 420 && armor.Origin.Y < 1200; t++)
        {
            stage.Tick(armor.Origin.X < 1464 ? Keys.RIGHT : Keys.NONE);
            seen |= game.Entities.OfType<CrystalBridge>().Any(b => b.Alive);
        }
        Assert.True(seen && armor.Origin.Y >= 1200, $"bridge {seen} {armor.Origin} {armor.Phase} cam {game.Camera.LeftTop}");
        Assert.Same(armor, player.MountedVehicle);
        for (int x = 1408; x <= 1520; x += 16)
            Assert.Same(game.ResolveLevelMap("ForegroundTilemap", 0),
                game.World.ForegroundLayout.GetMapFrom(new Vector(x, 1200) + Consts.WORLD_OFFSET));
    }

    [Fact]
    public void RabbitCockpitPreservesEveryContestedPilotPixelInBothDirections()
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        var armor = EnterRabbit(stage);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        var mock = Mock.Get(game);
        int[] sequence = [26, 25, 24, 0, 1, 2, 3, 4, 5, 6, 7, 8];
        int next = 0;
        for (int t = 0; t < 160 && next < sequence.Length; t++)
        {
            Assert.Same(armor, game.Player.MountedVehicle);
            int image = armor.Control.Image;
            if (image == sequence[next])
            {
                // Native idle and first walk cycle, b68-rabbit-cockpit.md.
                foreach (var facing in new[] { Direction.LEFT, Direction.RIGHT })
                {
                    armor.Direction = facing;
                    var (blue, full, blueOverlap, fullOverlap) = image switch
                    {
                        2 or 4 or 6 or 8 => (230, 244, 111, 114),
                        3 or 7 => (219, 232, 107, 112),
                        _ => (241, 256, 116, 118)
                    };
                    Check(0, blue, blueOverlap);
                    Check(15, full, fullOverlap);
                    if (image == 0)
                    {
                        Check(1, 248, 116);
                        Check(4, 241, 116);
                        Check(5, 248, 116);
                    }
                }
                next++;
            }
            stage.Tick(next >= 4 ? Keys.RIGHT : Keys.NONE);
        }
        Assert.Equal(sequence.Length, next);

        void Check(int mask, int count, int overlap)
        {
            game.EquipArmor(ArmorLoadout.FromParts((ArmorParts)mask, OriginalGame.X2));
            mock.Invocations.Clear();
            armor.Render(null!);
            var calls = mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
            Assert.Same(armor.Palette, calls[0].Arguments[1]);
            var hull = X2IndexedActorPlane.Compose(game, calls[0]);
            var pilot = X2IndexedActorPlane.Compose(game, calls[1..]);
            var result = X2IndexedActorPlane.Compose(game, calls);
            Assert.Equal(count, pilot.Count(c => c != 0));
            Assert.Equal(overlap, pilot.Where((c, i) => c != 0 && hull[i] != 0).Count());
            for (int i = 0; i < pilot.Length; i++)
                if (pilot[i] != 0) Assert.Equal(pilot[i], result[i]);
        }
    }

    private static RabbitRideArmor EnterRabbit(PackagedStage stage)
    {
        stage.LoadX2(6, 0);
        var game = stage.Game;
        for (int t = 0; t < 700 && game.Player is not
            { Alive: true, State: PlayerState.STAND, InputLocked: false, Landed: true }; t++)
            stage.Tick();
        var player = game.Player;
        player.Origin = (1057, 847);
        game.NoCameraConstraints = game.Camera.NoConstraints = true;
        game.Camera.SetOrigin(player.Origin, false);
        game.Camera.FocusOn = player;
        game.RestartImportedCameraEvents([]);
        for (int t = 0; t < 100 && player.MountedVehicle == null; t++) stage.Tick(t < 40 ? Keys.NONE : Keys.RIGHT);
        return Assert.IsType<RabbitRideArmor>(player.MountedVehicle);
    }
}

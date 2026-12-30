using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(6)]
    [InlineData(7)]
    public void X2OstrichRocketReloadsDaylightOnTransferAndRetainsItDuringTheFall(int shaft)
    {
        PrepareEventSpawning();
        Set("cameraConstraints", new List<Vector>());
        using var graphics = new StageGraphics(engine);
        var root = OstrichArrival.Value;
        var initial = new LevelResourceState(9, 0, shaft);
        var destination = initial with { Palette = 2 };
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, root);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, new FadingControl());
        var loader = LoadStageGraphics(root, initial);
        Assert.True(loader.NativePaletteWrites);
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(Checkpoint).AssemblyQualifiedName!] =
            new(typeof(Checkpoint)) { Called = true };
        for (ushort i = 0; i < 4; i++)
            engine.AddCheckpoint(i, new Box(0, 0, 7936, 5632), (48, 100), (0, 0), (0, 0), (0, 0), 0);
        engine.RecordRespawnCheckpoint(engine.Checkpoints[2].Target);

        var retry = PackageColors(root, new JsonLevelLoader(root).ResourcesFor(3));
        var indoor = PackageColors(root, initial);
        var expected = PackageColors(root, destination);
        Assert.Equal(retry.AsSpan(0, 128).ToArray(), expected.AsSpan(0, 128).ToArray());
        // A normal command for selector two only copies map rows one and six.
        Assert.Equal("b47c7614f06958b55c843e9b0020eac25f6df667d5e7bbd706e76c56f09b44db", MapDigest(expected));
        var partial = WithWrittenRows(indoor, expected, 0x42);
        Assert.NotEqual(MapDigest(expected), MapDigest(partial));
        var player = Target();
        player.Origin = (7784, 2689);
        engine.Camera.SetOrigin(7808, 2688, false);
        Assert.Equal(new Vector(7680, 2560), engine.Camera.LeftTop);
        foreach (var type in new[] { typeof(OverdriveRocket), typeof(RocketClock) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new(type) { Called = true };
        var clock = engine.Entities.Create<RocketClock>().Target;
        clock.LogicCounter = 1;
        clock.Alive = true;
        var rocket = engine.Entities.Create<OverdriveRocket>(new { Origin = new Vector(7424, 5040) }).Target;
        rocket.Spawn();
        engine.CompleteGameplaySpawns();
        var control = rocket.Control;
        var input = new OverdriveRocketControl.Input(7784, 4972, 7680, 1, OnLaunchPad: true);
        for (int visit = 0; visit < 800 && control.WhiteLevel < 30; visit++)
            control.Advance(input);
        Assert.Equal(30, control.WhiteLevel);
        rocket.Origin = control.Origin;
        void Step()
        {
            rocket.PreThink();
            rocket.DoFrame();
            rocket.PostThink();
        }
        // An in-flight animation in a row untouched by the partial selector
        // cannot survive the full map list. Preserve the object colors.
        indoor[77] = indoor[208] = XSharp.Graphics.Color.White;
        expected[208] = indoor[208];
        engine.ForegroundPalette.SetColors(0, indoor);
        engine.BackgroundPalette.SetColors(0, indoor);
        Step();
        Assert.Equal(initial, engine.CurrentResourceState);
        CheckPalette("last shaft visit", engine.BackgroundPalette, indoor);
        Assert.Same(engine.Checkpoints[2].Target, engine.CurrentCheckpoint);
        Step();
        Assert.Equal(destination, engine.CurrentResourceState);
        Assert.Equal(OverdriveRocketControl.State.Falling, control.Mode);
        Assert.Same(engine.Checkpoints[1].Target, engine.CurrentCheckpoint);
        CheckPalette("arena foreground", engine.ForegroundPalette, expected);
        CheckPalette("arena background", engine.BackgroundPalette, expected);
        Assert.Equal(new Vector(6088, 96), player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Same(player, engine.Camera.FocusOn);
        Assert.False(player.InputLocked);
        Assert.False(rocket.ControlsBackground);
        Step();
        CheckPalette("fall after transfer", engine.BackgroundPalette, expected);
        // Neither the object banks nor an unrelated animation channel
        // may be refreshed by a subsequent ordinary selector-two crossing.
        expected[77] = indoor[77];
        engine.ForegroundPalette.SetColors(0, expected);
        engine.BackgroundPalette.SetColors(0, expected);
        engine.Palette = 2;
        CheckPalette("ordinary crossing", engine.BackgroundPalette, expected);
        Assert.Same(engine.Checkpoints[1].Target, engine.CurrentCheckpoint);
    }

    [Fact]
    public void X2OstrichRocketUpperBackgroundClearsTheOpaqueShaftButStaysBelowActors()
    {
        PrepareEventSpawning();
        var root = PalettePackage("X2", 7);
        var package = root.ForResources(new LevelResourceState(9, 0, 4));
        var entries = package.Entries;
        (bool High, int Tile, int Index) Sample(int layer, int x, int y)
        {
            string name = layer == 0 ? "Foreground" : "Background";
            int scene = entries["layouts/layouts.json"][layer].GetProperty("scenes")[y / 256][x / 256].GetInt32();
            int block = entries["scenes/scenes.json"][scene].GetProperty("blocks")[y / 32 % 8][x / 32 % 8].GetInt32();
            int map = entries["blocks/blocks.json"][block].GetProperty("maps")[y / 16 % 2][x / 16 % 2].GetInt32();
            var cell = entries[$"tilemaps/{name}Tilemap.json"].GetProperty("maps")[map]
                .GetProperty("cells")[y / 8 % 2][x / 8 % 2];
            int id = cell.GetProperty("tile").GetInt32();
            var pixels = entries[$"tilesets/{name}Tileset.json"].GetProperty("tiles")[id].GetProperty("data");
            int col = (x & 7) ^ (cell.GetProperty("mirrored").GetBoolean() ? 7 : 0);
            int row = (y & 7) ^ (cell.GetProperty("flipped").GetBoolean() ? 7 : 0);
            return (cell.GetProperty("upLayer").GetBoolean(), id, pixels[row][col].GetInt32());
        }
        Assert.Equal((false, 1, 7), Sample(0, 7808, 4992));
        Assert.Equal((true, 638, 11), Sample(1, 1408, 496));
        Assert.Equal((false, 1, 7), Sample(0, 7808, 4924));
        Assert.Equal((true, 617, 11), Sample(1, 1408, 428));

        foreach (var type in new[] { typeof(OverdriveRocket), typeof(BackgroundFollow) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new(type) { Called = true };
        var follow = engine.Entities.Create<BackgroundFollow>(new { Enabled = true }).Target;
        var rocket = engine.Entities.Create<OverdriveRocket>().Target;
        follow.Alive = rocket.Alive = true;
        IBackgroundScrollSource scroll = rocket;
        var input = new OverdriveRocketControl.Input(7792, 4972, 7680, 1, OnLaunchPad: true);
        rocket.Control.Initialize((7424, 5040));
        Assert.False(scroll.ControlsBackground);
        Assert.Same(follow, BackgroundLayout.FindScroll());
        rocket.Control.Advance(input);
        for (int i = 0; i < 33; i++)
        {
            Assert.True(scroll.ControlsBackground);
            Assert.Same(rocket, BackgroundLayout.FindScroll());
            Assert.False(scroll.BackgroundVisible);
            rocket.Control.Advance(input);
        }
        for (int i = 0; i <= 120 + 511 + 64; i++)
        {
            rocket.Origin = rocket.Control.Origin;
            Assert.Same(rocket, BackgroundLayout.FindScroll());
            Assert.True(scroll.BackgroundVisible);
            Assert.True(scroll.UpperBackgroundOverTerrain);
            Assert.False(scroll.UpperBackgroundOverActors);
            Assert.Equal(new Vector(1408, 496), scroll.BackgroundCameraPosition +
                rocket.PixelOrigin - engine.Camera.LeftTop.RoundToFloor());
            rocket.Control.Advance(input);
        }
        Assert.False(scroll.ControlsBackground);
        Assert.False(scroll.BackgroundVisible);
        Assert.Same(follow, BackgroundLayout.FindScroll());
    }
}

public sealed partial class LadderGapPhysicsTests
{
    // Explosion timing is covered separately by OverdriveRocketWhiteRequests.
    private sealed class BoardingClock : Entity, ILogicClockSource
    {
        public byte LogicCounter => 1;
        protected override Box GetHitbox() => Box.EMPTY_BOX;
    }

    [Theory]
    [InlineData(-32, 0, 2, true)]
    [InlineData(32, 6, 2, true)]
    [InlineData(33, 0, 2, false)]
    [InlineData(0, 7, 2, false)]
    [InlineData(0, 0, -1, false)]
    public void X2OstrichRocketBoardingUsesTheLandingTransitionAndCarriesOnlySupportedPlayers(
        int dx, int penetration, int velocity, bool board)
    {
        Set("partition", new Partition<Entity>(new Box(0, 0, 8192, 8192), 32, 32));
        Set("cameraConstraints", new List<Vector>());
        engine.Camera.Size = (256, 224);
        engine.Camera.SetOrigin((7808, 4992), false);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(OverdriveRocket), typeof(OverdriveRocketNose), typeof(BoardingClock) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, new FadingControl());
        engine.Entities.Create<BoardingClock>().Target.Alive = true;
        Set("sprites", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManX2);
        player.Origin = (7808, 4972);
        player.Fall();
        player.Velocity = (0, velocity);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var rocket = engine.Entities.Create<OverdriveRocket>(new { Origin = new Vector(7424, 5040) }).Target;
        rocket.Spawn();
        rocket.NotifySpawn();
        rocket.PostSpawn();
        void Step()
        {
            rocket.PreThink();
            rocket.DoFrame();
            rocket.PostThink();
        }
        for (int i = 0; i < 34; i++) Step();
        Assert.Equal(OverdriveRocketControl.State.WaitingForBoarding, rocket.Control.Mode);
        int edge = dx == 0 ? 0 : dx + System.Math.Sign(dx) * player.Hitbox.Width.Floor() / 2;
        player.Origin += (edge, 4987 - player.Hitbox.Bottom.Floor() + penetration + 0.5);
        Step();
        Assert.Equal(board ? 1 : 0, player.Layer);
        Assert.Equal(board, player.InputLocked);
        Assert.Equal(board, player.Static);
        if (!board)
        {
            Assert.True(player.Falling);
            return;
        }
        Assert.True(player.Landing);
        Assert.Equal("Landing", player.CurrentAnimationName);
        // $08:CC7F preserves the low byte and initially resolves at most
        // the downward speed. Subsequent support visits finish the snap.
        Assert.Equal(4987.5 + System.Math.Max(0, penetration - velocity), (double)player.Hitbox.Bottom);
        Assert.Equal(new Vector(0, velocity), player.Velocity);
        Assert.Equal(dx < 0 ? Direction.RIGHT : Direction.LEFT, player.Direction);
        var contact = Assert.IsAssignableFrom<IPlayerSolidContactSource>(rocket);
        Assert.Equal(Direction.DOWN, contact.GetPlayerSolidContact(player).BlockingSides);
        for (int i = 0; i < 120; i++)
        {
            player.Tick(Keys.NONE, true);
            Step();
        }
        Assert.True(player.Standing);
        Assert.True(player.InputLocked);
        for (int i = 0; i < 8; i++) Step();
        Assert.Equal(rocket.PixelOrigin.Y.Floor() - 5, player.Hitbox.Bottom.Floor());
        if (dx < 0)
        {
            int x = player.PixelOrigin.X.Floor() - engine.Camera.Left.Floor();
            for (int i = 8; i < 511 + 64; i++) Step();
            Assert.Equal(OverdriveRocketControl.State.Falling, rocket.Control.Mode);
            Assert.Equal(new Vector(5984 + x, 96.5), player.Origin);
            Assert.Equal(new Vector(0, velocity), player.Velocity);
            Assert.Same(player, engine.Camera.FocusOn);
        }
        else
            rocket.Kill();
        Assert.False(player.InputLocked);
        Assert.False(player.Static);
        Assert.Equal(Direction.NONE, contact.GetPlayerSolidContact(player).BlockingSides);
        if (dx < 0)
        {
            // This fixture dispatches individual actors. Complete the new
            // control source in the object pass, just as for the rocket.
            var descent = Assert.Single(engine.spawnedEntities, actor => actor is IPlayerControlSource && actor != rocket);
            descent.NotifySpawn();
            descent.PostSpawn();
            Assert.Same(descent, engine.GetPlayerControlSource(player));
            for (int i = 0; i < 2; i++)
            {
                player.Tick(Keys.NONE, true);
                Assert.True(player.Standing);
                Assert.Equal(new Vector(0, velocity), player.Velocity);
            }
            player.Tick(Keys.NONE, true);
            Assert.True(player.Falling);
            Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        }
    }
}

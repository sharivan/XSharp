using System.Reflection;
using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private WheelGatorArena PrepareGatorRoom()
    {
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (Type type in new[] { typeof(WheelGator), typeof(WheelGatorArena), typeof(BossHealthHUD) })
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var room = engine.Entities.Create<WheelGatorArena>(new { Origin = new Vector(128, 104) }).Target;
        var boss = engine.Entities.Create<WheelGator>(new { Origin = room.Origin }).Target;
        Set("boss", engine.Entities.GetReferenceTo<Boss>(boss));
        engine.PrepareDoorRoom(boss);
        Assert.Same(room, boss.Surface);
        room.NotifySpawn();
        room.PostSpawn();
        return room;
    }

    [Theory]
    [InlineData(false, "F5A320CEE3E8B84007D6E84D3E90B04B5456B7D40AD8B64DC3D142BDA8BDEAD2")]
    [InlineData(true, "4FE26F6DACE092829045FB04D24B2D29311C678D2E01D365412F5A8EF854913D")]
    public void GatorOilUsesTheForegroundPageAndTheCx4Scanlines(bool ripple, string expected)
    {
        using var graphics = new StageGraphics(engine);
        Mock.Get(engine).Protected().SetupGet<bool>("SupportsSnesColorComposition").Returns(true);
        engine.RegisterAssetAssembly(GetType().Assembly);
        var root = PalettePackage("X2", 8);
        LoadStageGraphics(root, root.DefaultResources);
        var room = PrepareGatorRoom();
        room.RenderSceneOverlay(engine);
        var page = Assert.Single(Get<Dictionary<(string, bool), BaseEngine.ScenerySource>>("scenerySources")).Value;
        Assert.Equal((224, 48), (page.Width, page.Height));
        Assert.Equal(16 * page.Width, Array.FindIndex(page.Indices, b => b != 0));
        if (ripple)
        {
            var samples = (byte[])typeof(WheelGatorControl.Arena)
                .GetField("samples", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(room.Control)!;
            for (int i = 0; i < samples.Length; i++) samples[i] = unchecked((byte)(i % 27 - 13));
        }
        Mock.Get(engine).Invocations.Clear();
        room.RenderSceneOverlay(engine);
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(page.Indices)));
        var call = Assert.Single(Mock.Get(engine).Invocations.Where(c => c.Method.Name == "RenderSprite"));
        var palette = Assert.IsAssignableFrom<Palette>(call.Arguments[1]);
        Assert.Equal(new[] { 0xFF000058u, 0xFF080848u, 0xFF080850u },
            Enumerable.Range(1, 3).Select(i => unchecked((uint)palette.GetColor(i).ToRgba())));
        var rect = Assert.IsType<Box>(call.Arguments[3]);
        Assert.Equal(new Box(16, 176, 224, 48), rect);
    }

    [Fact]
    public void GatorOilStartsWhenTheSourceCrossesTheCameraBoundary()
    {
        var player = PrepareX2Captive();
        player.StartBossDoorCrossing();
        var exceptions = new EntitySet<Sprite>();
        Set("freezingSpriteExceptions", exceptions);
        engine.FreezeSprites(player);
        engine.Camera.SetOrigin(-1, 128, false);
        var room = PrepareGatorRoom();
        Assert.True(exceptions.ContainsOnly(2, player, room));
        Assert.False(engine.Boss.Alive);
        room.PreThink();
        room.DoFrame();
        Assert.Equal(0, room.Control.Height256);
        engine.Camera.SetOrigin(1, 128, false);
        room.PreThink();
        room.DoFrame();
        Assert.Equal(65536, room.Control.Height256);
        engine.Camera.SetOrigin(3, 128, false);
        room.PreThink();
        room.DoFrame();
        Assert.Equal((65581, 45), (room.Control.Height256, room.Control.Velocity));
        engine.FreezeSprites(8, player);
        engine.PrepareDoorRoom(Assert.IsType<WheelGator>(engine.Boss));
        Assert.True(exceptions.ContainsOnly(1, player));
    }

    [Theory]
    [InlineData("approach", "95F7426E58424A1E89C61AB8B509311AC1F63883A6D4CFC7CC3CAA84B96F1B26")]
    [InlineData("crossing", "23504E97A3CBEF6B71943D584813F3B69B7A3752D0FFB48BA5C4DC4F7C56D2F7")]
    [InlineData("waiting", "23504E97A3CBEF6B71943D584813F3B69B7A3752D0FFB48BA5C4DC4F7C56D2F7")]
    [InlineData("held", "DBDC1366E1685F25073663C31CE8A0BA660EA9B1815DA00CD5FBE585AD5C86D7")]
    [InlineData("three", "DBDC1366E1685F25073663C31CE8A0BA660EA9B1815DA00CD5FBE585AD5C86D7")]
    [InlineData("four", "2C50027D71C18901CFB1A48DADE8B8394D62E0A8AC38C02845C56D0CAEEF85C6")]
    [InlineData("five", "EE3E22967D6FB15E69A5CCCAF1E9F116CED5DC9FD019BBA8165C145AA78A3954")]
    [InlineData("swap", "2C50027D71C18901CFB1A48DADE8B8394D62E0A8AC38C02845C56D0CAEEF85C6")]
    public void GatorOilMatchesEverySampleDuringApproachAndSwitches(string route, string expected)
    {
        // The independent projection uses the original checkpoint 3 sensor at (3867,1492).
        // Shift the room by a whole page to keep the host inside the test partition.
        var player = PrepareX2Captive();
        engine.Camera.SetOrigin(128, 128, false);
        var room = PrepareGatorRoom();
        var body = Assert.IsType<WheelGator>(engine.Boss);
        if (route == "crossing") player.StartBossDoorCrossing();
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(body, route != "waiting");
        var pending = typeof(WheelGatorArena).GetField("pendingWave", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int first = route is "waiting" or "crossing" or "approach" ? 204 : 680;
        int end = route switch { "waiting" or "crossing" => 350, "approach" => 680, _ => 730 };
        using var bytes = new MemoryStream();
        using var writer = new BinaryWriter(bytes);
        var samples = new byte[128];
        for (int visit = 204; visit < end; visit++)
        {
            player.Origin = (27, 212);
            player.PushKeys(visit == 680 ? Keys.LWS : route switch
            {
                "held" when visit > 680 && visit < 688 => Keys.LWS,
                "three" when visit == 683 => Keys.LWS,
                "four" when visit == 684 => Keys.LWS,
                "five" when visit == 685 => Keys.LWS,
                "swap" when visit == 684 => Keys.RWS,
                _ => Keys.NONE
            });
            if (visit == 541) pending.SetValue(room, true);
            room.PreThink();
            room.DoFrame();
            if (visit == 349)
                Assert.Equal((65071, 18, 253, 189), (room.Control.Height256, room.Control.Velocity,
                    (int)room.Sample(27), player.Origin.Y.Floor()));
            if (visit < first) continue;
            writer.Write(room.Control.Profile);
            writer.Write(room.Control.Height256);
            writer.Write(room.Control.Velocity);
            writer.Write(1280 + player.Origin.Y.Floor());
            writer.Write(room.WaveActive ? 1 : 0);
            for (int i = 0; i < samples.Length; i++) samples[i] = room.Sample(2 * i);
            writer.Write(SHA256.HashData(samples));
        }
        Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(bytes.ToArray())));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GatorOilOnlyANewWallCellPreemptsTheLure(bool repeat)
    {
        engine.PlayerProfile = PlayerProfile.X2;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var player = PrepareX2Captive();
        var sheet = Get<List<SpriteSheet>>("spriteSheets").Last();
        sheet.AddFrameSquence("WallSliding").AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 6, true);
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = engine.World.ForegroundLayout.BoundingBox;
        engine.Camera.SetOrigin(128, 128, false);
        for (int y = 0; y < 224; y += 16)
            engine.World.ForegroundLayout.AddMap((0, y), CollisionData.SOLID);
        player.Origin = (23, 130);
        player.EnableVehicleCollisions();
        player.Fall();
        player.PushKeys(Keys.LEFT);
        player.PushKeys(Keys.LEFT);
        player.Velocity = (-player.Physics.WalkingSpeed, 1);
        var room = PrepareGatorRoom();
        var boss = Assert.IsType<WheelGator>(engine.Boss);
        boss.Alive = true;
        player.Tick(Keys.LEFT);
        player.Tick(Keys.LEFT);
        Assert.True(player.WallSliding);
        var observer = (IPlayerUpdateObserver)room;
        if (repeat) player.Tick(Keys.LEFT);
        room.PreThink();
        observer.BeforePlayerUpdate(player);
        player.Tick(Keys.NONE);
        observer.AfterPlayerMotion(player);
        Assert.Equal((byte?)0x27, player.X2TransferImage);
        var type = typeof(WheelGatorShot);
        PrepareFacingSprite<WheelGatorShot>(WheelGatorAtlas.Sheet, "Body", 128);
        var actor = engine.Entities.Create<WheelGatorShot>().Target;
        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        type.GetField("owner", hidden)!.SetValue(actor, engine.Entities.GetReferenceTo(boss));
        var shot = new WheelGatorProjectile(new(WheelGatorControl.ChildKind.Lure, 184, 465, false));
        type.GetMethod("Launch", hidden)!.Invoke(actor, [shot]);
        actor.NotifySpawn();
        actor.PostSpawn();
        Assert.True(actor.ControllerPriority < room.ControllerPriority && room.ControllerPriority < boss.ControllerPriority);
        actor.PreThink();
        actor.DoFrame();
        if (repeat)
        {
            Assert.False(actor.MarkedToRemove);
            Assert.Equal((WheelGatorProjectile.Phase.Rise, 24, 192 * 256 - 832, 0x4D, true),
                (shot.State, shot.X, shot.Y256, (int)shot.Cue, shot.HoldsDrill));
            return;
        }
        Assert.True(actor.MarkedToRemove);
        Assert.Equal((WheelGatorProjectile.Phase.Removed, 184, 465, 0, false),
            (shot.State, shot.X, shot.Y, (int)shot.Cue, shot.HoldsDrill));
    }

    [Fact]
    public void GatorOilSupportsTheDoorLandingAndTheFollowingWait()
    {
        engine.PlayerProfile = PlayerProfile.X2;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var player = PrepareX2Captive();
        var room = PrepareGatorRoom();
        player.Origin = (27, 111);
        player.InputLocked = true;
        player.StartBossDoorCrossing();
        player.BeginDoorLanding();
        for (int i = 0; i < 40 && player.Origin.Y.Floor() < 192; i++)
        {
            player.Tick(Keys.NONE, true);
            Assert.True(player.Falling);
        }
        Assert.Equal(192, player.Origin.Y.Floor());
        player.Tick(Keys.NONE, true);
        Assert.True(player.Standing);
        Assert.Equal("Stand", player.CurrentAnimationName);
        Assert.True(player.HasFloorContact);
        Assert.Equal(192, player.Origin.Y.Floor());
        player.StopBossDoorCrossing();
        Assert.True(player.Standing);
        Assert.True(player.HasFloorContact);
    }
}

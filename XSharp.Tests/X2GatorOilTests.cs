using System.Reflection;
using System.Security.Cryptography;
using Moq;
using Moq.Protected;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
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
        boss.PrepareRoom();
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

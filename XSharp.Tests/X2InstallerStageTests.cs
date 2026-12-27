using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Installer StartInstaller(int pattern, int gate, Box area, bool bounded)
    {
        PrepareX2CameraPool(bounded);
        Prepare(typeof(Installer));
        PrepareEnemyExplosion();
        var package = X2EncounterTerrain("05", area);
        var row = package.Entries["events/native.json"].EnumerateArray().Single(e =>
            e.GetProperty("type").GetInt32() == 3 && e.GetProperty("id").GetInt32() == 0x39 &&
            e.GetProperty("subtype").GetInt32() == pattern);
        Vector anchor = (row.GetProperty("x").GetInt32(), row.GetProperty("y").GetInt32());
        var player = Target();
        player.Origin = (gate, anchor.Y);
        engine.Camera.SetOrigin(anchor, false);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x39, engine, (ushort)pattern, anchor, out var placed));
        var body = Assert.IsType<Installer>(placed);
        body.CreateResources();
        engine.CompleteGameplaySpawns();
        body.Spawn();
        engine.CompleteGameplaySpawns();
        return body;
    }

    private static void StepInstaller(Installer actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    private void CheckInstallerPatch(int x, int y, bool filled)
    {
        int[] expected = [5, 6, 7, 41, 22, 23, 57, 38, 39];
        for (int i = 0; i < 9; i++)
        {
            var map = engine.World.ForegroundLayout.GetMapFrom((x + i % 3 * 16 - 16, y + i / 3 * 16 - 16));
            Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", filled ? expected[i] : 0), map);
            Assert.Equal(filled ? CollisionData.SOLID : CollisionData.NONE, map.CollisionData);
        }
    }

    [Fact]
    public void InstallerClearsTheSourceCarriesThePlayerAndInstallsEveryBlockAsTerrain()
    {
        var body = StartInstaller(0, 1760, new Box(1744, 208, 384, 320), false);
        CheckInstallerPatch(1816, 424, false);
        CheckInstallerPatch(2072, 328, true);
        var player = engine.Player;
        StepInstaller(body);
        Assert.Equal(new Vector(1816, 424), body.Origin);
        typeof(Sprite).GetField("spriteCollider", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(player, new SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        player.Origin = (1816.25, 387.5);
        for (int i = 0; i < 3; i++) StepInstaller(body);
        Assert.Equal(new Vector(1818.5, 424), body.Origin);
        Assert.Equal(new Vector(1818.25, 385.5), player.Origin);
        Assert.Equal(Direction.DOWN, engine.GetPlayerSolidContact(player, new EntitySet<Sprite>()).BlockingSides);
        for (int i = 0; i < 120 && body.Origin.X < 2000; i++) StepInstaller(body);
        Assert.Equal(2072, body.Origin.X.Floor());
        Assert.Equal(1976, player.Origin.X.Floor());
        Assert.Equal(433, player.Origin.Y.Floor());
        CheckInstallerPatch(1976, 472, true);
        CheckInstallerPatch(2072, 328, false);
        Assert.Single(engine.Entities.OfType<Installer>());
        for (int i = 0; i < 500 && !body.MarkedToRemove; i++) StepInstaller(body);
        Assert.True(body.MarkedToRemove);
        foreach ((int x, int y) in new[] { (1976, 472), (2024, 472), (1976, 424), (2024, 424), (2024, 376) })
            CheckInstallerPatch(x, y, true);
        var receiver = Assert.Single(engine.Entities.OfType<Installer>(), e => e != body);
        engine.CompleteGameplaySpawns();
        Assert.True(receiver.AcceptShots);
        Assert.Equal(InstallerPattern.InstalledBreakable, receiver.Pattern);
        Assert.Equal(20, receiver.Health.Floor());
        receiver.Break();
        CheckInstallerPatch(2024, 376, false);
        CheckInstallerPatch(2024, 424, true);
    }

    [Fact]
    public void InstallerPresentsBothWallsAndRechecksTheUndersideAfterCorrection()
    {
        var body = StartInstaller(0, 1760, new Box(1744, 208, 384, 320), false);
        var player = engine.Player;
        typeof(Sprite).GetField("spriteCollider", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(player, new SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        player.Origin = (1789.25, 424);
        StepInstaller(body);
        Assert.Equal(new Vector(1784.25, 424), player.Origin);
        Assert.Equal(new PlayerSolidContact(Direction.RIGHT, Direction.RIGHT), body.GetPlayerSolidContact(player));
        player.Origin = (1846.5, 424);
        StepInstaller(body);
        Assert.Equal(new Vector(1848.5, 424), player.Origin);
        Assert.Equal(new PlayerSolidContact(Direction.LEFT, Direction.LEFT), body.GetPlayerSolidContact(player));
        player.Origin = (1816, 465.25);
        StepInstaller(body);
        Assert.Equal(new Vector(1816, 466.25), player.Origin);
        Assert.Equal(new PlayerSolidContact(Direction.UP), body.GetPlayerSolidContact(player));
        Assert.Equal(32, player.Health.Floor());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InstallerReceiverPressureDoesNotCancelTheForegroundWrite(bool full)
    {
        var actor = StartInstaller(3, 2409, new Box(2272, 192, 352, 256), true);
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        if (full)
            for (int i = 0; i < 15; i++)
                Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 600 + i }, out _));
        actor.Health = 13;
        for (int i = 0; i < 78; i++) StepInstaller(actor);
        CheckInstallerPatch(2424, 392, true);
        var receivers = engine.Entities.OfType<Installer>().Where(e => e != actor).ToArray();
        if (full) Assert.Empty(receivers);
        else
        {
            var receiver = Assert.Single(receivers);
            engine.CompleteGameplaySpawns();
            Assert.Equal(13, receiver.Health.Floor());
            engine.Player.Origin = (3616, 392);
            StepInstaller(receiver);
            Assert.True(receiver.MarkedToRemove);
            CheckInstallerPatch(2424, 392, true);
        }
    }
}

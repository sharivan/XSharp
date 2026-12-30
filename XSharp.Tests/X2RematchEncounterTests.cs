using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareX2RematchEncounter(Type body)
    {
        PrepareX2CameraPool(true);
        Set("cameraConstraints", new List<Vector>());
        Set("<CurrentStage>k__BackingField", (ushort)12);
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(Checkpoint), body, typeof(WheelGatorArena) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFacingSprite<Boss>("X2." + body.Name, body == typeof(MorphMoth) ? "Cocoon" : "Body", 128);
        var sheet = Get<List<SpriteSheet>>("spriteSheets").Last();
        foreach (string name in new[] { "Moth", "Charge", "Runner" })
        {
            var frames = sheet.AddFrameSquence(name);
            for (int i = 0; i < 64; i++)
                frames.AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        }
        engine.Content.RegisterModule(new X2BossesModule());
        for (ushort i = 0; i < 10; i++)
            engine.AddCheckpoint(i, new Box(0, 0, 256, 224), (48, 100), (0, 0), (0, 0), (0, 0), 0);
        engine.RecordRespawnCheckpoint(engine.Checkpoints[1].Target);
        engine.Camera.Size = (256, 224);
        // The fixture has no terrain. Do not clamp the selected
        // camera page to an empty world.
        engine.Camera.SetOrigin(128, 128, false);
    }

    [Theory]
    [InlineData(2, 0x3B, typeof(MorphMoth))]
    [InlineData(3, 0x23, typeof(WireSponge))]
    [InlineData(4, 0x1E, typeof(BubbleCrab))]
    [InlineData(5, 0x38, typeof(FlameStag))]
    [InlineData(6, 0x34, typeof(MagnaCentipede))]
    [InlineData(7, 0x1D, typeof(CrystalSnail))]
    [InlineData(8, 0x35, typeof(OverdriveOstrich))]
    [InlineData(9, 0x3C, typeof(WheelGator))]
    public void X2FortressRegistersTheCandidateWithoutClaimingTheHub(byte point, ushort id, Type expected)
    {
        PrepareX2RematchEncounter(expected);
        var player = PrepareX2Captive();
        player.Origin = (48, 100);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, id, engine, 1, (168, 110), out var invalid));
        Assert.Null(invalid);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, id, engine, 0, (168, 110), out var candidate));
        Assert.IsType(expected, candidate);
        var boss = Assert.IsAssignableFrom<Boss>(candidate);
        Assert.True(boss.SpawnOnCameraColumn);
        Assert.False(boss.Alive || boss.Spawning || boss.CanSpawnFromProximity());
        Assert.Null(engine.Boss);
        engine.RecordRespawnCheckpoint(engine.Checkpoints[point].Target);
        Assert.True(engine.IsX2RematchRoom(point));
        Assert.Equal(engine.CurrentCheckpoint!.CameraPos, engine.Camera.LeftTop);
        Assert.True(engine.CurrentCheckpoint.Hitbox.Contains(player.Origin));
        Assert.True(player.Alive);
        Assert.False(engine.BossBattle);
        Assert.True(boss.CanSpawnFromProximity());
        engine.X2RematchMask = (byte)(1 << (point - 2));
        Assert.False(boss.CanSpawnFromProximity());
        engine.X2RematchMask = 0;
        Assert.True(boss.CanSpawnFromProximity());

        // Abandoning a placed encounter uses the same unlocking service,
        // but must never set its completion bit or schedule another room.
        boss.Alive = true;
        Assert.True(engine.TryBeginPlacedBoss(boss, rematch: true));
        engine.FinishBossEncounter(boss);
        Assert.False(engine.BossBattle);
        Assert.Null(Get<IRoomTransferSource>("pendingTransport"));
        Assert.True(engine.TryBeginPlacedBoss(boss, rematch: true));
        typeof(Boss).GetMethod("NotifyDefeated", BindingFlags.NonPublic | BindingFlags.Instance)!
            .Invoke(boss, null);
        Assert.False(engine.BossBattle);
        Assert.Equal(0, engine.X2RematchMask);
        var request = Get<IRoomTransferSource>("pendingTransport");
        Assert.NotNull(request);
        player.Alive = false;
        request.Complete();
        Assert.Equal(0, engine.X2RematchMask);
    }

    [Theory]
    [InlineData(0, true, false, 1, 0x49)]
    [InlineData(8, true, false, 1, 0x49)]
    [InlineData(8, true, true, 8, 0)]
    [InlineData(8, false, false, 8, 0)]
    public void X2FortressRetryKeepsTheMaskUntilAStageSelectionOrGameOver(
        ushort point, bool retry, bool gameOver, ushort expected, byte bits)
    {
        PrepareX2RematchEncounter(typeof(WireSponge));
        engine.X2RematchMask = 0x49;
        Set("respawning", retry);
        Set("gameOver", gameOver);
        Assert.Equal(expected, engine.PrepareX2RematchProgress(12, point));
        Assert.Equal(bits, engine.X2RematchMask);
        Assert.Equal(point, engine.PrepareX2RematchProgress(11, point));
        Assert.Equal(0, engine.X2RematchMask);
    }
}

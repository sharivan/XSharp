using System.Reflection;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Hotareeca EnterWaterRoom()
    {
        PrepareEventSpawning();
        Floor();
        using var archive = OpenCameraPackage("04");
        var package = LevelPackage.ReadArchive(archive);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, package);
        Set("customLevel", new JsonLevelLoader(package));
        var body = SpawnHotareeca();
        body.KillOnOffscreen = false;
        return body;
    }

    private void StartWaterRoom(Hotareeca body)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!
            .SetValue(engine, new LevelResourceState(8, 0, 0));
        Assert.Equal(8, engine.ObjectTile);
        RunHotareeca(body, 1);
        var before = body.Origin;
        for (int loading = 0; loading < 11; loading++)
        {
            Assert.True(((IX3RoomDoorLock)body).BlocksRoomDoor);
            RunHotareeca(body, 1);
            Assert.Equal(before, body.Origin);
            Assert.False(body.Visible);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HotareecaRoomOwnsInputOnlyFromTheObjectSwapUntilTheTop(bool interrupt)
    {
        var player = Target();
        var body = EnterWaterRoom();
        RunHotareeca(body, 3);
        Assert.False(player.InputLocked);
        Assert.False(body.ControlsPlayer(player));
        StartWaterRoom(body);
        Assert.True(player.InputLocked);
        Assert.Same(body, engine.GetPlayerControlSource(player));
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithWorld))!.SetValue(player, false);
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithSolidSprites))!.SetValue(player, false);
        player.Velocity = (3, -4);
        var hold = body.AdvancePlayerControl(player);
        Assert.Equal(Vector.NULL_VECTOR, hold.Motion);
        Assert.Equal(Vector.NULL_VECTOR, hold.Velocity);
        RunHotareeca(body, 1);
        int rise = (body.Origin.Y.Floor() - 84) / 2;
        RunHotareeca(body, rise - 1);
        Assert.Equal(86, body.Origin.Y.Floor());
        Assert.True(body.ControlsPlayer(player));
        if (interrupt)
        {
            body.Kill();
            FinishRemoval(body);
        }
        else
        {
            RunHotareeca(body, 1);
            Assert.Equal(84, body.Origin.Y.Floor());
            Assert.Equal(new Vector(-0.75, -0.75), body.Velocity);
            Assert.False(body.CheckTouchingEntities);
            // The queued idle initialization still owns one player visit.
            Assert.Same(body, engine.GetPlayerControlSource(player));
            Assert.Equal(Vector.NULL_VECTOR, body.AdvancePlayerControl(player).Motion);
        }
        Assert.False(player.InputLocked);
        Assert.False(body.ControlsPlayer(player));
    }

    [Fact]
    public void HotareecaDoesNotLiftAnotherActorsInputLockAtTheTop()
    {
        var player = Target();
        player.InputLocked = true;
        var body = EnterWaterRoom();
        StartWaterRoom(body);
        Assert.False(body.ControlsPlayer(player));
        RunHotareeca(body, 1);
        RunHotareeca(body, (body.Origin.Y.Floor() - 84) / 2);
        Assert.True(player.InputLocked);
        Assert.False(body.ControlsPlayer(player));
    }

    [Fact]
    public void HotareecaGuardsTheRoomPanelEvenAfterTheLastBurstUntilCleanup()
    {
        var player = Target();
        var body = EnterWaterRoom();
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(BossDoor), typeof(BossDoorSprite) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var door = engine.Entities.Create<BossDoor>(new
        {
            Origin = player.Origin,
            Style = BossDoorStyle.Room,
            Orientation = BossDoorOrientation.VERTICAL,
            AwaysVisible = false
        }).Target;
        Assert.True(door.RoomPanel);
        int attempts = 0;
        door.StartTriggerEvent += (_, _) => attempts++;
        var enter = typeof(BossDoor).GetMethod("OnStartTrigger", BindingFlags.NonPublic | BindingFlags.Instance)!;
        void Check(bool allowed)
        {
            int before = attempts;
            enter.Invoke(door, [player]);
            Assert.Equal(before + (allowed ? 1 : 0), attempts);
            Assert.False(door.Locked);
        }
        Check(true);
        StartWaterRoom(body);
        Check(false);
        RunHotareeca(body, 1);
        RunHotareeca(body, (body.Origin.Y.Floor() - 84) / 2 + 31);
        Check(false);
        PrepareVictoroidEffects();
        PrepareFacingSprite<BossDefeatSmoke>("Smoke", "Smoke", 24);
        PrepareDropSheet(typeof(SmallHealthRecover));
        body.Health = 1;
        new GansekiMineAttack(OriginalGame.X3, 2) { Alive = true }.Hurt(body, 1);
        RunHotareeca(body, 582);
        Assert.False(body.Visible);
        Check(false);
        RunHotareeca(body, 92);
        Assert.False(body.MarkedToRemove);
        Check(false);
        engine.RNG.UpdateSeed(0);
        RunHotareeca(body, 1);
        Assert.True(body.MarkedToRemove);
        Check(true);
    }
}

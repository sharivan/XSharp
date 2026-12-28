using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2OstrichRetryCompletesTheBeamBeforeControlAndRecoil(bool recoil)
    {
        var package = LevelPackage.Read(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp.LevelSandbox", "Assets", "Levels", "X2", "07.xlevel"));
        var loader = new JsonLevelLoader(package.ForResources(new JsonLevelLoader(package).ResourcesFor(3)), package);
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        Set("<CurrentStage>k__BackingField", (ushort)7);
        var layout = engine.World.ForegroundLayout;
        Set("partition", new Partition<Entity>(layout.BoundingBox, layout.SceneRowCount, layout.SceneColCount));
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(Checkpoint), typeof(OverdriveOstrich), typeof(BossHealthHUD) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        loader.ApplyCheckpoints(engine);
        var point = engine.Checkpoints[3].Target;
        engine.RecordRespawnCheckpoint(point);
        engine.Camera.LeftTop = point.CameraPos;
        engine.PlayerProfile = PlayerProfile.X2;
        using var sheet = X2LadderSheet();
        Probe player = engine.Entities.Create<Probe>();
        player.Prepare(engine.PlayerPhysics);
        player.Origin = point.CharacterPos;
        Set("player", engine.Entities.GetReferenceTo((Player)player));
        player.BeginTeleport(point.TeleportCollisionDelay);
        var boss = engine.Entities.Create<OverdriveOstrich>().Target;
        boss.Alive = true;
        boss.Control.Initialize(point.CharacterPos, false);
        var visit = typeof(OverdriveOstrich).GetMethod("OnThink", BindingFlags.Instance | BindingFlags.NonPublic)!;
        for (int i = 0; i < 64 && !engine.BossBattle; i++)
        {
            player.Tick(Keys.NONE, true);
            visit.Invoke(boss, null);
        }
        Assert.True(engine.BossBattle && player.InputLocked && player.Landed);
        Assert.Equal(OverdriveOstrichControl.State.AwaitRoom, boss.Control.Mode);
        // $08:E722 locks input on ground contact. The beam still owns its
        // landing animation until $08:A623 branches to the idle request.
        Assert.Equal(PlayerState.SPAWN_END, player.State);
        for (int i = 0; i < 12; i++)
            player.Tick(Keys.NONE, true);
        Assert.Equal(PlayerState.STAND, player.State);
        Assert.True(player.InputLocked);
        typeof(OverdriveOstrich).GetMethod("OnStartBattle", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(boss, null);
        Assert.False(player.InputLocked);
        Vector start = player.Origin;
        if (!recoil)
        {
            for (int i = 0; i < 6; i++)
                player.Tick(Keys.RIGHT, true);
            Assert.True(player.Origin.X > start.X);
            Assert.True(player.Walking);
        }
        else
        {
            player.StartRecoil();
            Assert.True(player.TakingDamage && player.Velocity.Y < 0);
            for (int i = 0; i < 48; i++)
                player.Tick(Keys.NONE, true);
            Assert.True(player.Landed, $"start={start}, pos={player.Origin}, speed={player.Velocity}, gravity={player.Gravity}");
            Assert.False(player.TakingDamage);
        }
        Assert.Equal(engine.PlayerPhysics.Gravity, player.Gravity);
    }
}

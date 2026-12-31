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
    [Theory]
    [InlineData(2, 0x3B, typeof(MorphMoth))]
    [InlineData(3, 0x23, typeof(WireSponge))]
    [InlineData(4, 0x1E, typeof(BubbleCrab))]
    [InlineData(5, 0x38, typeof(FlameStag))]
    [InlineData(6, 0x34, typeof(MagnaCentipede))]
    [InlineData(7, 0x1D, typeof(CrystalSnail))]
    [InlineData(8, 0x35, typeof(OverdriveOstrich))]
    [InlineData(9, 0x3C, typeof(WheelGator))]
    public void X2FortressOnlyTheLiveCandidateStartsAPlacedEncounter(byte point, ushort id, Type expected)
    {
        PrepareX2RematchEncounter(expected);
        var player = PrepareX2Captive();
        player.EnableVehicleCollisions();
        player.Origin = (48, 100);
        player.Visible = true;
        typeof(Player).GetField("solidContactSides", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(player, Direction.DOWN);
        engine.RecordRespawnCheckpoint(engine.Checkpoints[point].Target);
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, id, engine, 0, (168, 110), out var candidate));
        var boss = Assert.IsAssignableFrom<Boss>(candidate);
        Assert.True(boss.CanSpawnFromProximity());
        boss.Spawn();
        FinishSpawn(boss);
        Assert.True(boss.Alive);
        Assert.True(player.Landed);
        Assert.False(boss.ControlsDoorIntroduction);
        Assert.Null(engine.Boss);
        if (boss is OverdriveOstrich)
        {
            // A previous floor contact while walking still has +$02 != 0.
            VisitRematchActor(boss);
            Assert.Null(engine.Boss);
            Assert.False(player.InputLocked);
            player.SetStandState();
        }
        VisitRematchActor(boss);
        Assert.Same(boss, engine.Boss);
        if (boss is MorphMoth)
            Assert.Equal(new Box(1024, 1280, 256, 224), engine.CameraConstraintsBox);
        Assert.True(engine.BossBattle);
        Assert.True(player.CanEnterNativePauseMenu);
        player.BeginEncounterHold(boss);
        Assert.True(player.EncounterHeld);
        Assert.False(player.CanEnterNativePauseMenu);
        player.EndEncounterHold(boss);
        Assert.True(player.CanEnterNativePauseMenu);
        Assert.Equal(point, engine.CurrentCheckpoint!.Point);
        Assert.Equal(0, engine.X2RematchMask);
        Assert.Null(Get<IRoomTransferSource>("pendingTransport"));
        engine.FinishBossEncounter(boss);
        Assert.False(engine.BossBattle);
        Assert.Null(engine.Boss);
        Assert.False(player.InputLocked);
    }
}

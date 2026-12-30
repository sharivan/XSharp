using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Body = XSharp.Bosses.X2.WheelGatorControl;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(8, false, 139, 139, 0x33)]
    [InlineData(8, false, 140, 143, 0x33)]
    [InlineData(8, false, 144, 148, 0x31)]
    [InlineData(8, true, 140, 143, 0x30)]
    [InlineData(12, false, 140, 143, 0x106)]
    [InlineData(12, true, 140, 143, 0x104)]
    public void WheelGatorDrillEditsOnlyTheRowThatStoppedItsCharge(
        int stage, bool right, int alignY, int drillY, int map)
    {
        const int top = 1280;
        int left = stage == 8 ? 3840 : 768;
        PrepareEventSpawning();
        X2EncounterTerrain($"{stage:00}", new Box(left, top, 256, 224));
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (Type type in new[] { typeof(WheelGatorArena), typeof(BossHealthHUD) })
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        PrepareFacingSprite<WheelGator>(WheelGatorAtlas.Sheet, "Body", 128);
        var player = Target();
        player.Origin = (left + 128, top + 80);
        engine.Camera.SetOrigin((left + 128, top + 112), false);
        var room = engine.Entities.Create<WheelGatorArena>(new { Origin = new Vector(left + 128, top + 104) }).Target;
        var boss = engine.Entities.Create<WheelGator>(new { Origin = room.Origin }).Target;
        boss.PrepareRoom();
        Assert.Same(room, boss.Surface);
        room.NotifySpawn();
        room.PostSpawn();
        var body = boss.Control;
        var input = new Body.Input(left, top, left + 128, top + 120, RoomReady: true, Rematch: stage == 12);
        for (int i = 0; i < 600 && body.Current != Body.Phase.Decide; i++)
        {
            var damage = body.Current == Body.Phase.Dive ? new Body.Hit(1, 17, false) : (Body.Hit?)null;
            body.Advance(input with { ResolvedHit = damage }, () => throw new InvalidOperationException());
        }
        Assert.Equal(Body.Phase.Decide, body.Current);
        Assert.Equal(15, body.Health);
        body.Advance(input, () => 8);
        Assert.Equal(Body.Phase.Drill, body.Current);
        boss.CreateResources();
        boss.CheckTouchingEntities = boss.KillOnOffscreen = false;
        boss.Alive = true;
        boss.Health = body.Health;
        // The test starts in combat, past the rematch placement gate.
        // The actor pass only advances the owner of that room.
        if (stage == 12) Assert.True(engine.TryBeginPlacedBoss(boss, rematch: true));
        input = input with { PlayerX = left + (right ? 232 : 24), PlayerY = top + alignY, Sensors = boss };
        for (int i = 0; i < 120 && body.Current != Body.Phase.Grind; i++)
            body.Advance(input, () => throw new InvalidOperationException());
        Assert.Equal((Body.Phase.Grind, right, drillY, 60), (body.Current, body.FacingRight, body.Y - top, body.Timer));

        var layout = engine.World.ForegroundLayout;
        int x = left + (right ? 240 : 0);
        var point = new Vector(x, (body.Y / 16) * 16) + Consts.WORLD_OFFSET;
        var before = layout.GetMapFrom(point);
        Assert.True(before.CollisionData is CollisionData.SOLID or CollisionData.DOOR);
        var above = layout.GetMapFrom(point - (0, 16));
        var below = layout.GetMapFrom(point + (0, 16));
        for (int i = 0; i < 59; ++i)
            body.Advance(input, () => throw new InvalidOperationException());
        Assert.Same(before, layout.GetMapFrom(point));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 1L);
        boss.PreThink();
        boss.DoFrame();
        Assert.Equal(Body.Phase.Drop, body.Current);
        Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", map), layout.GetMapFrom(point));
        Assert.Same(above, layout.GetMapFrom(point - (0, 16)));
        Assert.Same(below, layout.GetMapFrom(point + (0, 16)));
        Assert.Equal((byte)CollisionData.NON_LETHAL_SPIKE, ((Body.ISensors)boss).WallMaterial());
    }
}

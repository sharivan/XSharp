using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3DrillDispatchKeepsOnlyChargedShotsLateThroughTheirRelease(bool charged)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareTornadoFang();
        player.PushKeys(Keys.SHOT);
        Assert.True(engine.TryFireSelectedWeapon(player, charged));
        var shot = Assert.Single(FangShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(charged, shot.DelaysWeaponPassUntilAfterItems);
        if (!charged)
            return;

        // $01:BEEE requests routine 0A. $01:BF5B drops the pool latch
        // on the next dispatch, when the weapon gives up its slot.
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        clock.SetValue(engine, engine.FrameCounter + 1);
        player.PushKeys(Keys.NONE);
        AdvanceSparkActor(shot);
        Assert.False(shot.ChargedState.Alive);
        Assert.False(shot.MarkedToRemove);
        Assert.True(shot.DelaysWeaponPassUntilAfterItems);
        clock.SetValue(engine, engine.FrameCounter + 1);
        AdvanceSparkActor(shot);
        Assert.True(shot.MarkedToRemove);
    }

    [Theory]
    [InlineData(Direction.LEFT, -1)]
    [InlineData(Direction.RIGHT, 1)]
    public void X3DrillDispatchChecksTheIncomingTipBeforeTheChargedWeaponMoves(Direction direction, int sign)
    {
        // At 1850 the incoming tip is 30 integer pixels from the body.
        // A four-pixel advance brings it inside the 27-pixel limit. The
        // receiver first sees that overlap on the following dispatch.
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareCrablasterHost();
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
        player.Origin = (168, 176);
        player.Direction = direction;
        player.PushKeys(Keys.SHOT);
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var drill = Assert.Single(FangShots());
        drill.CreateResources();
        drill.NotifySpawn();
        drill.PostSpawn();
        var incoming = drill.Origin;
        var body = SpawnCrablaster(incoming + (30 * sign, 0));
        var active = new EntitySet<Entity>();
        active.Add(body);
        active.Add(drill);
        Set("aliveEntities", active);
        Set("spawnedEntities", new EntitySet<Entity>());
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        void Dispatch()
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            body.PreThink();
            drill.PreThink();
            engine.AdvanceEntityControllers(false);
        }

        player.Origin += (4 * sign, 0);
        Dispatch();
        Assert.Equal(incoming + (4 * sign, 0), drill.Origin);
        Assert.Equal(12, body.Health.Floor());
        Assert.Equal(0, body.DrillTicks);
        Dispatch();
        Assert.Equal(6, body.Health.Floor());
        Assert.Equal(16, body.DrillTicks);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3DrillDispatchTestsTheWeaponBeforeBodyContactAfterSixteenHurtVisits(bool lethal)
    {
        // Tornado Fang 1851..1868. Translate the 1868 player and body
        // coordinates by (-1792, -1040). The body sees the incoming
        // attached tip, before the new gun placement is published.
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var (body, drill) = PrepareCrablasterContact(true);
        var player = Assert.IsType<Probe>(engine.Player);
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
        player.Health = 19;
        player.EnableDamage();
        Set("precachedSoundsByName", new Dictionary<string, int>
        {
            ["Small Hit"] = 0, ["Enemy Helmet Hit"] = 0, ["X Hurt"] = 0
        });
        // The same visit ends with the late weapon dispatch. It
        // releases +$30 without releasing the receiver's 16-visit hold.
        player.PushKeys(Keys.SHOT);
        var first = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        first.SetValue(engine, engine.FrameCounter + 1);
        drill.Hit(body);
        AdvanceSparkActor(drill);
        Assert.True(drill.ChargedState.Attached);
        Assert.Equal(6, body.Health.Floor());
        Assert.Equal(16, body.DrillTicks);

        body.Origin = (160.41796875, 128.84765625);
        player.Origin = (161.796875, 117.21875);
        player.CheckTouchingEntities = true;
        player.UpdatePartition(true);
        drill.Origin = new Vector(lethal ? 141.34375 : 128.34375, 116);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int i = 1; i <= 16; i++)
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            AdvanceSparkActor(body);
            Assert.Equal(16 - i, body.DrillTicks);
            Assert.Equal(6, body.Health.Floor());
            Assert.Equal(19, player.Health.Floor());
        }

        clock.SetValue(engine, engine.FrameCounter + 1);
        Assert.Equal(lethal, drill.CanHit(body));
        AdvanceSparkActor(body);
        Assert.Equal(lethal ? 0 : 6, body.Health.Floor());
        Assert.Equal(lethal ? 19 : 17, player.Health.Floor());
    }
}

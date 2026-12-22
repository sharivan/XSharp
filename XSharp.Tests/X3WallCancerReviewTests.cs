using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Engine.Collision;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private WallCancer PrepareWallCancer()
    {
        Prepare(typeof(WallCancer));
        Floor();
        return (WallCancer)Spawn(typeof(WallCancer));
    }

    private static void StepWallCancer(Sprite actor, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    private WallCancerShot[] StartWallCancerShots()
    {
        var pair = engine.Entities.OfType<WallCancerShot>().OrderBy(s => s.Second).ToArray();
        Assert.Equal(2, pair.Length);
        foreach (var orb in pair)
        {
            orb.NotifySpawn();
            orb.PostSpawn();
        }
        return pair;
    }

    [Theory]
    [InlineData(true, 0, 2, 0)]
    [InlineData(false, 1, 2, 6)]
    [InlineData(false, 19, 0, 6)]
    public void WallCancerReadsTheX3ChargeCounterIncludingTheReleaseUpdate(bool pressed, byte counter, byte phase, int action)
    {
        engine.PlayerBuster = BusterProfile.X3;
        var player = Target();
        player.PushKeys(pressed ? Keys.SHOT : Keys.NONE);
        player.RestoreNativeBusterCharge(new(counter, phase, 0, 0, 0));
        var body = PrepareWallCancer();
        StepWallCancer(body, 35);
        Assert.Equal(action, body.ActionCode);
        if (action == 6)
        {
            player.PushKeys(Keys.SHOT);
            player.RestoreNativeBusterCharge(default);
            StepWallCancer(body);
            Assert.Equal(3, body.AttackStage);
            Assert.Equal(48, body.AttackTicks);
        }
    }

    [Fact]
    public void WallCancerSelectsReceiverFiveForNativeAttacks()
    {
        var body = PrepareWallCancer();
        byte[] hp = [3, 5, 30, 9, 18, 4, 5, 9, 0, 15, 9, 5, 2, 15, 2, 9, 9, 15, 15,
            30, 9, 4, 15, 6, 5, 5, 9, 5, 5, 9, 15, 18, 9, 9, 30, 9, 6, 127];
        for (byte i = 0; i < hp.Length; i++)
        {
            var shot = new Receiver02Shot(OriginalGame.X3, i, true);
            Assert.Equal((FixedSingle)hp[i], body.ResolvePersistentWeaponDamage(shot, 99));
            Assert.Equal((FixedSingle)0, body.ResolvePersistentWeaponDamage(shot, 0));
        }
        Assert.Equal((FixedSingle)7, body.ResolvePersistentWeaponDamage(new Receiver02Shot(OriginalGame.X2, 1, true), 7));
    }

    [Theory]
    [InlineData(187, 189, null)]
    [InlineData(188, 190, typeof(SmallHealthRecover))]
    [InlineData(220, 222, typeof(SmallHealthRecover))]
    [InlineData(221, 223, typeof(SmallAmmoRecover))]
    [InlineData(253, 255, typeof(SmallAmmoRecover))]
    public void WallCancerDefeatRollsBeforeDebrisAndReleasesOneUpdateLater(ushort seed, int roll, Type expected)
    {
        var body = PrepareWallCancer();
        var player = Target();
        PrepareEnemyExplosion();
        if (expected != null) PrepareDropSheet(expected);
        EnableX3ProjectileSlots();
        StepWallCancer(body, 141);
        var waiting = StartWallCancerShots();
        engine.RNG.UpdateSeed(seed);
        var draws = new List<int>();
        engine.RNG.Advanced += (_, value) => draws.Add(value & 255);
        var cues = new List<byte>();
        engine.NativeSoundRequested += request => cues.Add(request.Command);
        player.Hurt(body, body.Health);
        Assert.False(body.MarkedToRemove);
        Assert.Empty(draws);
        Assert.Equal(0, body.ContactDamage.Floor());
        StepWallCancer(body);
        Assert.False(body.MarkedToRemove);
        Assert.False(body.Visible);
        Assert.Equal(5, draws.Count);
        Assert.Equal(roll, draws[0]);
        Assert.Equal(new byte[] { 0x23, 0x23 }, cues);
        if (expected == null) Assert.Empty(engine.Entities.OfType<Item>());
        else Assert.IsType(expected, Assert.Single(engine.Entities.OfType<Item>()));
        foreach (var orb in waiting)
        {
            StepWallCancer(orb, 2);
            Assert.False(orb.Visible);
        }
        StepWallCancer(body);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(5, draws.Count);
        int[] images = [18, 22, 25, 21];
        var pieces = engine.Entities.OfType<X3ShatterPiece>().OrderBy(s => s.Index).ToArray();
        Assert.Equal(4, pieces.Length);
        for (int i = 0; i < 4; i++)
        {
            pieces[i].NotifySpawn();
            pieces[i].PostSpawn();
            Assert.Equal(images[i], pieces[i].CurrentAnimation.CurrentFrame);
        }
    }

    [Fact]
    public void WallCancerRetiresBeforeTheVolleyWithoutDefeatOrDrops()
    {
        var body = PrepareWallCancer();
        body.KillOnOffscreen = true;
        engine.Camera.SetOrigin((128, 112), false);
        StepWallCancer(body, 140);
        ushort seed = engine.RNG.Value;
        engine.Camera.SetOrigin((body.Origin.X + 161, 112), false);
        StepWallCancer(body);
        Assert.False(body.Visible);
        Assert.False(body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<WallCancerShot>());
        StepWallCancer(body);
        Assert.True(body.MarkedToRemove);
        Assert.True(body.KilledOnOffscreen);
        Assert.Equal(seed, engine.RNG.Value);
        Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void WallCancerFirstWallImpactPreservesFractionAndSplitsThePair(bool right, bool powered)
    {
        var player = Target();
        var body = PrepareWallCancer();
        body.Direction = right ? Direction.RIGHT : Direction.LEFT;
        if (powered) player.PushKeys(Keys.SHOT);
        StepWallCancer(body, powered ? 83 : 378);
        var shots = engine.Entities.OfType<WallCancerShot>().Where(s => s.Attack != WallCancerShot.Pattern.Vertical)
            .OrderBy(s => s.Second).ToArray();
        Assert.Equal(2, shots.Length);
        foreach (var shot in shots)
        {
            shot.NotifySpawn();
            shot.PostSpawn();
        }
        for (int i = 0; i < (powered ? 138 : 49); i++)
        {
            StepWallCancer(body);
            foreach (var shot in shots) StepWallCancer(shot);
        }
        engine.World.ForegroundLayout.AddMap((right ? 128 : 64, 96), CollisionData.SOLID);
        foreach (var shot in shots)
        {
            Assert.Equal((powered ? 5 : 3) * (right ? 1 : -1), shot.Velocity.X.Floor());
            shot.Origin = new Vector(right ? 119.25 : 88.25, 104.75);
            StepWallCancer(shot);
            Assert.Equal(new Vector(right ? 120.25 : 87.25, 104.75), shot.Origin);
            int vx = right ? (powered ? -1143 : -686) : (powered ? 1142 : 685);
            int vy = (shot.Second ? 1 : -1) * (powered ? 570 : 342);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy)), shot.Velocity);
            Assert.Equal(powered ? 8 : 6, shot.AnimationSelector);
        }
    }

    [Fact]
    public void WallCancerAdvancesOncePerCrawlPoseAndTurnsWhenTheWallEnds()
    {
        var body = PrepareWallCancer();
        Assert.False(body.UsesGenericController);
        Assert.Equal(Direction.LEFT, body.Direction);
        Assert.Equal(2, body.AnimationSelector);
        Assert.Equal(3, body.CurrentAnimation.CurrentFrame);
        StepWallCancer(body, 7);
        Assert.Equal(new Vector(100, 102), body.Origin);
        Assert.Equal(1, body.AnimationTicks);
        StepWallCancer(body);
        Assert.Equal(new Vector(100, 104), body.Origin);
        Assert.Equal(2, body.CurrentAnimation.CurrentFrame);
        StepWallCancer(body, 9);
        Assert.Equal(new Vector(100, 108), body.Origin);
        StepWallCancer(body, 17);
        Assert.True(body.Descending);
        StepWallCancer(body);
        Assert.False(body.Descending);
        Assert.Equal(1, body.AnimationSelector);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        StepWallCancer(body);
        Assert.Equal(new Vector(100, 106), body.Origin);
    }

    [Fact]
    public void WallCancerMirroredPlacementKeepsItsWallUntilTheSixthStep()
    {
        Prepare(typeof(WallCancer));
        Floor();
        for (int y = 128; y < 176; y += 16)
            engine.World.ForegroundLayout.AddMap((96, y), CollisionData.SOLID);
        WallCancer body = engine.Entities.Create<WallCancer>(
            WallCancer.Data.PlacementParameters(1, new Vector(118, 100)));
        body.Spawn();
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        Assert.True(body.WallOnLeft);
        Assert.Equal(Direction.RIGHT, body.Direction);
        StepWallCancer(body, 143);
        Assert.Equal(4, body.ActionCode);
        Assert.Equal(new Vector(118, 132), body.Origin);
        StepWallCancer(body, 167);
        Assert.True(body.Descending);
        StepWallCancer(body);
        Assert.False(body.Descending);
        Assert.Equal(new Vector(118, 148), body.Origin);
    }

    [Fact]
    public void WallCancerFirstPairWaitsForReleaseThenFadesAtTheMissingWall()
    {
        var body = PrepareWallCancer();
        StepWallCancer(body, 140);
        Assert.Equal(4, body.ActionCode);
        Assert.Equal(1, body.AttackTicks);
        Assert.Empty(engine.Entities.OfType<WallCancerShot>());
        StepWallCancer(body);
        var shots = StartWallCancerShots();
        Assert.All(shots, shot =>
        {
            Assert.Equal(body.Origin, shot.Origin);
            Assert.Equal(5, shot.AnimationSelector);
            Assert.Equal(WallCancerShot.Pattern.Vertical, shot.Attack);
        });
        StepWallCancer(body, 47);
        foreach (var shot in shots)
        {
            StepWallCancer(shot);
            Assert.False(shot.Released);
        }
        StepWallCancer(body);
        Assert.Equal(2, body.AttackStage);
        foreach (var shot in shots)
        {
            StepWallCancer(shot);
            Assert.Equal(6, shot.AnimationSelector);
            Assert.Equal(new Vector(0, shot.Second ? -3 : 3), shot.Velocity);
            Assert.Equal(body.Origin, shot.Origin);
        }
        body.Kill();
        foreach (var shot in shots)
        {
            StepWallCancer(shot);
            Assert.Equal(new Vector(100, shot.Second ? 97 : 103), shot.Origin);
            Assert.Equal(48, shot.FadeTicks);
            StepWallCancer(shot, 48);
            Assert.False(shot.MarkedToRemove);
            StepWallCancer(shot);
            Assert.True(shot.MarkedToRemove);
        }
    }

    [Fact]
    public void WallCancerAlternatesWithSilentSidePortsAndCancelsAttachedShotsOnDeath()
    {
        var body = PrepareWallCancer();
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        StepWallCancer(body, 237);
        Assert.Equal(0, body.ActionCode);
        Assert.Equal(0x47, Assert.Single(sounds).Command);
        StepWallCancer(body, 140);
        Assert.Equal(2, body.ActionCode);
        StepWallCancer(body);
        var sideShots = engine.Entities.OfType<WallCancerShot>()
            .Where(s => s.Attack == WallCancerShot.Pattern.Horizontal).OrderBy(s => s.Second).ToArray();
        Assert.Equal(2, sideShots.Length);
        Assert.Single(sounds);
        Assert.Equal(body.Origin + (-23, -8), sideShots[0].Origin);
        Assert.Equal(body.Origin + (-23, 9), sideShots[1].Origin);
        foreach (var shot in sideShots)
        {
            shot.NotifySpawn();
            shot.PostSpawn();
        }
        body.Kill();
        foreach (var shot in sideShots)
        {
            StepWallCancer(shot);
            Assert.True(shot.MarkedToRemove);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WallCancerChargeReleaseBeforeAndAfterTheSecondStageSelectsDifferentSpeeds(bool held)
    {
        var player = Target();
        player.PushKeys(Keys.SHOT);
        var body = PrepareWallCancer();
        StepWallCancer(body, 35);
        Assert.Equal(6, body.ActionCode);
        Assert.Equal(48, body.AttackTicks);
        StepWallCancer(body, 47);
        Assert.Empty(engine.Entities.OfType<WallCancerShot>());
        StepWallCancer(body);
        var shot = StartWallCancerShots()[0];
        Assert.Equal(WallCancerShot.Pattern.Charged, shot.Attack);
        if (held)
        {
            for (int i = 0; i < 48; i++)
            {
                StepWallCancer(body);
                StepWallCancer(shot);
            }
            Assert.Equal(90, body.AttackTicks);
            Assert.Equal(4, body.AnimationSelector);
            Assert.Equal(7, shot.AnimationSelector);
        }
        player.PushKeys(Keys.NONE);
        StepWallCancer(body, held ? 89 : 1);
        StepWallCancer(shot);
        Assert.Equal(Vector.NULL_VECTOR, shot.Velocity);
        StepWallCancer(body);
        StepWallCancer(shot);
        Assert.Equal(new Vector(held ? -5 : -3, 0), shot.Velocity);
        Assert.Equal(held ? 8 : 4, (int)shot.ContactDamage);
        Assert.Equal(held ? 8 : 6, shot.AnimationSelector);
    }
}

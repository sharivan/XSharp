using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void TombortWingsRepeatEveryEightTicksAndRetainTheirSlotFractions()
    {
        EnableX3ProjectileSlots();
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.True(effects.TryAllocate(3000, out _));
        effects.Release(3000, (0.25, 0.75));
        var body = PrepareTombortBody();
        CompleteSpawns();
        var wings = engine.Entities.OfType<TombortWing>().OrderBy(w => w.Index).ToArray();
        Assert.Equal(2, wings.Length);
        Assert.Equal(38, effects.FreeCount);
        int[] rear = [1, 2, 3, 18];
        for (int tick = 0; tick < 17; tick++)
        {
            Assert.Equal(20 + (tick / 2 % 4), wings[0].CurrentAnimation.CurrentFrame);
            Assert.Equal(rear[tick / 2 % 4], wings[1].CurrentAnimation.CurrentFrame);
            Assert.Equal(body.Origin.RoundToFloor() + (0.25, 0.75), wings[0].Origin);
            Assert.Equal(body.Direction, wings[1].Direction);
            body.Origin += (1.5, 0.25);
            body.Direction = body.Direction.Oposite();
            foreach (var wing in wings) StepVictoroid(wing, 1);
        }
        body.Kill();
        foreach (var wing in wings) StepVictoroid(wing, 1);
        Assert.All(wings, w => Assert.False(w.Visible));
        Assert.Equal(38, effects.FreeCount);
        foreach (var wing in wings) StepVictoroid(wing, 1);
        Assert.Equal(40, effects.FreeCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void TombortRetiresWhenOneOfItsTwoRequiredEffectsCannotAllocate(int free)
    {
        EnableX3ProjectileSlots();
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40 - free; i++) Assert.True(effects.TryAllocate(3000 + i, out _));
        var body = PrepareTombortBody();
        CompleteSpawns();
        TickTombort(body);
        Assert.True(body.MarkedToRemove);
        Assert.True(body.KilledOnOffscreen);
        Assert.Empty(engine.Entities.OfType<TombortShot>());
        foreach (var wing in engine.Entities.OfType<TombortWing>().ToArray())
            StepVictoroid(wing, 1);
        Assert.Equal(free, effects.FreeCount);
    }

    [Fact]
    public void TombortDebrisTransitionsFromLaunchToDriftBeforeTimingOut()
    {
        var body = PrepareTombortBody();
        engine.RNG.UpdateSeed(1);
        new Receiver02Shot(OriginalGame.X3, 10, true) { Alive = true }.Hurt(body, 1);
        CompleteSpawns();
        var part = engine.Entities.OfType<TombortDebris>().First();
        Assert.Equal(8, part.CurrentAnimation.CurrentFrame);
        StepVictoroid(part, 1);
        var launch = body.Origin + (FixedSingle.FromSubpixels(248), FixedSingle.FromSubpixels(-992));
        Assert.Equal(launch, part.Origin);
        Assert.Equal(new Vector(0, 1), part.Velocity);
        StepVictoroid(part, 1);
        Assert.Equal(launch + (FixedSingle.FromSubpixels(-32), FixedSingle.FromSubpixels(251)), part.Origin);
        StepVictoroid(part, 94);
        Assert.False(part.MarkedToRemove);
        StepVictoroid(part, 1);
        Assert.True(part.MarkedToRemove);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TombortShotProbesTheLeadingEdgeBeforePlayerContactAndDefersImpact(bool wall)
    {
        Floor();
        var body = PrepareTombortBody();
        engine.RNG.UpdateSeed(1);
        TombortPlayerShot(engine.Player);
        var pool = EnableX3ProjectileSlots(1);
        TickTombort(body, 115);
        var shot = Assert.Single(engine.Entities.OfType<TombortShot>());
        shot.CreateResources();
        CompleteSpawns();
        PrepareVictoroidEffects();
        var player = CreateX3ContactTarget();
        shot.Origin = (106, 100);
        player.Origin = (120, 100);
        if (wall) engine.World.ForegroundLayout.AddMap((112, 96), CollisionData.SOLID);
        TickTombort(shot);
        Assert.Empty(player.Contacts);
        TickTombort(shot);
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
        Assert.Equal(0, pool.FreeCount);
        if (wall)
        {
            Assert.Empty(player.Contacts);
            Assert.Equal(106, shot.Origin.X.Floor());
            TickTombort(shot);
            Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
            Assert.Equal(1, pool.FreeCount);
        }
        else
        {
            Assert.Equal(2, Assert.Single(player.Contacts));
            Assert.False(shot.MarkedToRemove);
        }
    }

    private Tombort PrepareTombortBody()
    {
        Prepare(typeof(Tombort));
        engine.Camera.SetOrigin((128, 112), false);
        Target().Origin = (30, 100);
        return (Tombort) Spawn(typeof(Tombort));
    }

    [Theory]
    [InlineData(10)]
    [InlineData(19)]
    public void TombortNonlethalSpecialHitInterruptsHoverAndDropsFourParts(byte column)
    {
        var body = PrepareTombortBody();
        TickTombort(body);
        var attack = new Receiver02Shot(OriginalGame.X3, column, true) { Alive = true };
        attack.Hurt(body, 9);
        Assert.Equal(17, body.Health.Floor());
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        Assert.Equal(4, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(4, engine.Entities.OfType<TombortDebris>().Count());
        TickTombort(body);
        Assert.Equal(new Vector(100, 100.25), body.Origin);
        Assert.Equal(new Vector(0, 0.25), body.Velocity);
        TickTombort(body);
        Assert.Equal(new Vector(100, 100.75), body.Origin);
        Assert.Equal(new Vector(0, 0.5), body.Velocity);
    }

    [Fact]
    public void TombortFallingBodyWaitsForItsBottomEdgeAndDoesNotShedTheSamePartsTwice()
    {
        Floor();
        var body = PrepareTombortBody();
        engine.World.ForegroundLayout.AddMap((96, 112), CollisionData.SOLID);
        PrepareVictoroidEffects();
        engine.RNG.UpdateSeed(1);
        new Receiver02Shot(OriginalGame.X3, 10, true) { Alive = true }.Hurt(body, 1);
        TickTombort(body, 4);
        Assert.Equal(new Vector(100, 102.5), body.Origin);
        Assert.False(body.MarkedToRemove);
        TickTombort(body);
        Assert.Equal(new Vector(100, 102.75), body.Origin);
        Assert.False(body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
        TickTombort(body);
        Assert.True(body.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
        Assert.Equal(4, engine.Entities.OfType<TombortDebris>().Count());
    }

    [Fact]
    public void TombortChecksRiderBeforeMovingAndTransfersOnlyIntegerMotion()
    {
        var body = PrepareTombortBody();
        var player = CreateX3ContactTarget();
        typeof(Sprite).GetField("spriteCollider", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .SetValue(player, new XSharp.Engine.Collision.SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites = true });
        player.Origin = (100.25, 80.75);
        IPlayerSolidContactSource platform = body;
        TickTombort(body);
        Assert.Equal(Direction.DOWN, platform.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(new Vector(100.25, 80.75), player.Origin);
        engine.RNG.UpdateSeed(2);
        TickTombort(body, 95);
        TickTombort(body);
        Assert.Equal(new Vector(102, 102), body.Origin);
        Assert.Equal(new Vector(102.25, 82.75), player.Origin);
        Assert.Empty(player.Contacts);
        player.NoClip = true;
        TickTombort(body);
        Assert.Equal(Direction.NONE, platform.GetPlayerSolidContact(player).BlockingSides);
        Assert.Equal(new Vector(102.25, 82.75), player.Origin);
    }

    [Theory]
    [InlineData(0, 321, 178, typeof(SmallAmmoRecover))]
    [InlineData(0, 687, 225, typeof(SmallAmmoRecover))]
    [InlineData(0, 688, 226, typeof(BigAmmoRecover))]
    [InlineData(13, 275, 127, typeof(SmallHealthRecover))]
    [InlineData(7, 276, 128, typeof(BigAmmoRecover))]
    public void TombortDefersDeathAndRollsAfterFourRejectedFragments(byte column, ushort seed, int roll, Type expected)
    {
        EnableX3ProjectileSlots(0);
        var body = PrepareTombortBody();
        PrepareVictoroidEffects();
        PrepareDropSheet(expected);
        body.Health = 1;
        var draws = new List<int>();
        engine.RNG.Advanced += (_, value) => draws.Add(value & 255);
        new Receiver02Shot(OriginalGame.X3, column, true) { Alive = true }.Hurt(body, 1);
        Assert.Empty(draws);
        Assert.False(body.MarkedToRemove);
        engine.RNG.UpdateSeed(seed);
        TickTombort(body);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(5, draws.Count);
        Assert.IsType(expected, Assert.Single(engine.Entities.OfType<Item>()));
        Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
        Assert.Equal(roll, draws[4]);
    }
}

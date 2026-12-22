using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void VictoroidBulletChecksTheMovedBoxEvenOnTheLastTick(int side)
    {
        var body = SpawnVictoroidCustomer(side * 50);
        StepVictoroid(body, 64);
        var shot = Assert.Single(engine.Entities.OfType<VictoroidBullet>());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        var player = CreateX3ContactTarget();
        shot.KillOnOffscreen = false;
        player.Origin = shot.Origin + (17 * side, 0);
        StepVictoroid(shot, 1);
        Assert.Equal(4, Assert.Single(player.Contacts));
        player.Origin = (500, 500);
        StepVictoroid(shot, 78);
        Assert.False(shot.MarkedToRemove);
        shot.Origin = (100, 80);
        player.Origin = shot.Origin + (17 * side, 0);
        StepVictoroid(shot, 1);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(new[] { 4, 4 }, player.Contacts);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void VictoroidGrenadeOnlyQueuesAnImpactForAcceptedContact(bool accept)
    {
        var pool = EnableX3ProjectileSlots(5); // Armor, three bullets and the first grenade.
        var body = SpawnVictoroidCustomer(50);
        StepVictoroid(body, 253);
        var grenade = Assert.Single(engine.Entities.OfType<VictoroidGrenade>());
        grenade.CreateResources();
        grenade.NotifySpawn();
        grenade.PostSpawn();
        PrepareVictoroidEffects();
        var player = CreateX3ContactTarget();
        player.AcceptContact = accept;
        player.Origin = grenade.Origin + (12, 0);
        StepVictoroid(grenade, 1);
        Assert.Empty(player.Contacts);
        StepVictoroid(grenade, 1);
        Assert.Equal(6, Assert.Single(player.Contacts));
        Assert.Equal(accept ? 26 : 32, player.Health.Floor());
        Assert.False(grenade.MarkedToRemove);
        Assert.False(pool.HasFree);
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
        player.Origin = (250, 100);
        StepVictoroid(grenade, 1);
        Assert.Equal(accept, grenade.MarkedToRemove);
        Assert.Equal(accept, pool.HasFree);
        Assert.Equal(accept ? 1 : 0, engine.Entities.OfType<X3SmallExplosionEffect>().Count());
    }

    private void PrepareVictoroidEffects()
    {
        PrepareEnemyExplosion();
        var type = typeof(X3SmallExplosionEffect);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.RNG.UpdateSeed(0);
    }

    [Fact]
    public void VictoroidGrenadeRejectsAllNativeColumnsAndReflectsOnlyNonzeroResponses()
    {
        var body = SpawnVictoroidCustomer(50);
        StepVictoroid(body, 253);
        var grenade = Assert.Single(engine.Entities.OfType<VictoroidGrenade>());
        grenade.CreateResources();
        grenade.NotifySpawn();
        grenade.PostSpawn();
        for (byte column = 0; column < 38; column++)
        {
            var shot = new DrimoleAttack(column) { Alive = true };
            Assert.Equal((FixedSingle) 0, grenade.ResolvePersistentWeaponDamage(shot, 1));
            shot.Hurt(grenade, 1);
            Assert.Equal(column is not (8 or 12 or 21 or 30), shot.Reflected);
            Assert.Equal((FixedSingle) 9, grenade.Health);
        }
    }

    [Fact]
    public void VictoroidKeepsItsPoseForTheEntireDefeatAndBurstsOnTheGlobalClock()
    {
        Prepare(typeof(Victoroid));
        var player = Target();
        engine.Camera.SetOrigin((128, 128), false);
        var body = (Victoroid) Spawn(typeof(Victoroid));
        player.Origin = body.Origin + (70, 0);
        PrepareVictoroidEffects();
        StepVictoroid(body, 54);
        int pose = body.CurrentAnimation.CurrentFrame;
        new Receiver02Shot(OriginalGame.X3, 2, true) { Alive = true }.Hurt(body, 1);
        Assert.Equal(0, body.Health.Floor());
        Assert.False(body.MarkedToRemove);
        Assert.False(body.CheckTouchingEntities);
        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        for (int tick = 0; tick < 64; tick++)
        {
            player.AlignX3LogicClock((byte) tick);
            StepVictoroid(body, 1);
            int period = tick <= 32 ? 2 : tick <= 48 ? 4 : 8;
            Assert.Equal(tick % period == 0, body.Visible);
            Assert.Equal(pose, body.CurrentAnimation.CurrentFrame);
            Assert.False(body.MarkedToRemove);
        }
        player.AlignX3LogicClock(64);
        StepVictoroid(body, 1);
        Assert.False(body.MarkedToRemove);
        Assert.False(body.Visible);
        StepVictoroid(body, 1);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(5, sounds.Count);
        Assert.All(sounds, sound => Assert.Equal(0x23, sound.Command));
        var effects = engine.Entities.OfType<X3SmallExplosionEffect>().ToArray();
        Assert.Equal(5, effects.Length);
        Assert.All(effects, e => Assert.Equal(new Vector(84, 84), e.Origin));
    }

    [Theory]
    [InlineData(0, 126, 127, null)]
    [InlineData(0, 127, 128, typeof(SmallHealthRecover))]
    [InlineData(0, 213, 215, typeof(SmallHealthRecover))]
    [InlineData(0, 214, 216, typeof(BigHealthRecover))]
    [InlineData(13, 126, 127, typeof(SmallHealthRecover))]
    [InlineData(7, 127, 128, typeof(BigAmmoRecover))]
    public void VictoroidRollsOnceAtCountdownZeroBeforeReleasingTheBody(byte column, ushort seed, byte roll, Type expected)
    {
        Prepare(typeof(Victoroid));
        var player = Target();
        var body = (Victoroid) Spawn(typeof(Victoroid));
        if (expected != null) PrepareDropSheet(expected);
        player.AlignX3LogicClock(1);
        body.Health = 1;
        new Receiver02Shot(OriginalGame.X3, column, true) { Alive = true }.Hurt(body, 1);
        StepVictoroid(body, 64);
        Assert.Empty(engine.Entities.OfType<Item>());
        engine.RNG.UpdateSeed(seed);
        StepVictoroid(body, 1);
        Assert.False(body.MarkedToRemove);
        Assert.Equal(roll, engine.RNG.Value & 255);
        if (expected == null) Assert.Empty(engine.Entities.OfType<Item>());
        else Assert.IsType(expected, Assert.Single(engine.Entities.OfType<Item>()));
        StepVictoroid(body, 1);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(roll, engine.RNG.Value & 255);
    }

    // Standing player spans -15..13 relative to its origin.
    [Theory]
    [InlineData(31, true)]
    [InlineData(32, false)]
    [InlineData(-47, true)]
    [InlineData(-48, false)]
    public void VictoroidUsesShorterContactBoxAgainstPlayer(int dy, bool touches)
    {
        Prepare(typeof(Victoroid));
        var player = CreateX3ContactTarget();
        var body = (Victoroid) Spawn(typeof(Victoroid));
        player.Origin = body.Origin + (0, dy);
        StepVictoroid(body, 1);
        if (touches) Assert.Equal(8, Assert.Single(player.Contacts));
        else Assert.Empty(player.Contacts);
    }

    [Fact]
    public void VictoroidLeavesTheDrawWindowBeforeItReleasesItsSlot()
    {
        Prepare(typeof(Victoroid));
        Target();
        engine.Camera.SetOrigin((256, 256), false);
        var body = (Victoroid) Spawn(typeof(Victoroid));
        body.KillOnOffscreen = true;
        var corner = engine.WorldCameraLeftTop;
        body.Origin = corner + (-32, 60);
        StepVictoroid(body, 1);
        Assert.True(body.Visible);
        body.Origin = corner + (-64, 60);
        StepVictoroid(body, 2);
        Assert.False(body.Visible);
        Assert.False(body.MarkedToRemove);
        body.Origin = corner + (-65, 60);
        StepVictoroid(body, 1);
        Assert.False(body.MarkedToRemove);
        StepVictoroid(body, 1);
        Assert.True(body.KilledOnOffscreen);
        Assert.True(body.MarkedToRemove);
    }

    [Fact]
    public void VictoroidUsesTheTallerWeaponReceiverAndIntegerFacing()
    {
        Prepare(typeof(Victoroid));
        var player = Target();
        var body = (Victoroid) Spawn(typeof(Victoroid));
        body.Origin = (100.75, 100);
        player.Origin = (100.25, 180);
        StepVictoroid(body, 1);
        Assert.Equal(Direction.RIGHT, body.Direction);
        Assert.Equal((FixedSingle) 60, body.Hitbox.Height);
        Assert.Equal((FixedSingle) 9, body.ResolvePersistentWeaponDamage(new DrimoleAttack(3), 1));
    }
}

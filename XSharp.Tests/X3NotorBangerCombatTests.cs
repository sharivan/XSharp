using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.IO;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, false)]
    [InlineData(0x80, true)]
    [InlineData(0x81, true)]
    public void NotorOffscreenWaitEndsWhenTheObjectSetChanges(ushort placement, bool retained)
    {
        Prepare(typeof(NotorBanger));
        Floor();
        Target();
        engine.Content.RegisterModule(new X3EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 8, engine, placement, (100, 175), out var entity));
        var body = Assert.IsType<NotorBanger>(entity);
        body.Spawn();
        body.NotifySpawn();
        body.PostSpawn();
        body.KillOnOffscreen = true;
        TickNotorBanger(body);
        Assert.False(body.Visible);
        TickNotorBanger(body);
        Assert.True(body.Visible);
        body.Origin = (288, 175);
        TickNotorBanger(body);
        Assert.False(body.Visible);
        Assert.False(body.MarkedToRemove);
        TickNotorBanger(body);
        Assert.Equal(!retained, body.MarkedToRemove);
        if (!retained) return;
        for (int i = 0; i < 44; i++) TickNotorBanger(body);
        Assert.Equal(new Vector(288, 175), body.Origin);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
        body.Origin = (287, 175);
        TickNotorBanger(body);
        Assert.True(body.Visible);
        Assert.True(body.CheckTouchingEntities);
        body.Origin = (288, 175);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!
            .SetValue(engine, new LevelResourceState(engine.ObjectTile + 1, 0, 0));
        TickNotorBanger(body);
        Assert.False(body.MarkedToRemove);
        TickNotorBanger(body);
        Assert.True(body.KilledOnOffscreen);
        Assert.True(body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
    }

    [Fact]
    public void NotorSupportProbeSnapsWithinFourPixelsAndDropsBeyondThatRange()
    {
        Prepare(typeof(NotorBanger));
        Floor();
        Target();
        var body = (NotorBanger) Spawn(typeof(NotorBanger));
        body.Origin = (100, 172.75);
        TickNotorBanger(body);
        Assert.Equal(new Vector(100, 175.75), body.Origin);
        Assert.True(body.Landed);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        body.Origin = (100, 171.75);
        TickNotorBanger(body);
        Assert.False(body.Landed);
        Assert.Equal(7, body.CurrentAnimation.CurrentFrame);
        Assert.Equal(new Vector(100, 171.75), body.Origin);
        TickNotorBanger(body);
        Assert.Equal(new Vector(100, 175), body.Origin);
        Assert.True(body.Landed);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        Assert.Equal(5, body.CurrentAnimation.CurrentFrame);
    }

    private sealed class NotorWeapon : Weapon, INativeWeaponAttack
    {
        public int Hits { get; private set; }
        public OriginalGame WeaponGame => OriginalGame.X3;
        public byte NativeWeaponIndex { get; set; }

        internal void Arm(Player owner, Vector position, byte column)
        {
            Shooter = owner;
            Origin = position;
            NativeWeaponIndex = column;
            Damage = 1;
            Alive = true;
        }

        protected override Box GetHitbox() => new(-1, -1, 2, 2);
        protected override void OnHit(Enemy enemy, FixedSingle damage) => Hits++;
    }

    private NotorWeapon ArmNotorProbe(Vector position, byte column = 0)
    {
        var type = typeof(NotorWeapon);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var shot = engine.Entities.Create<NotorWeapon>().Target;
        shot.Arm(engine.Player, position, column);
        return shot;
    }

    private ContentEnemy LaunchNotorShell()
    {
        var body = PrepareNotorBangerLaunch(100);
        EnableX3ProjectileSlots(1);
        PrepareVictoroidEffects();
        TickNotorBanger(body);
        CompleteSpawns();
        var shell = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != body);
        TickNotorBanger(shell);
        shell.Origin = (100.25, 120.75);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        return shell;
    }

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(false, true, true)]
    [InlineData(false, false, true)]
    [InlineData(false, false, false)]
    public void NotorShellChecksTerrainThenWeaponThenPlayerAfterMotion(bool terrain, bool weapon, bool accepted)
    {
        var shell = LaunchNotorShell();
        TickNotorBanger(shell);
        Assert.True(shell.Visible);
        Assert.Equal(new Vector(103.25, 118), shell.Origin);
        Assert.Equal(12, shell.CurrentAnimation.CurrentFrame);
        var player = CreateX3ContactTarget();
        player.Origin = (117, 115);
        player.AcceptContact = accepted;
        var probe = weapon ? ArmNotorProbe((111, 115)) : null;
        if (terrain)
        {
            shell.Origin += (1, 0);
            engine.World.ForegroundLayout.AddMap((112, 112), CollisionData.SOLID);
        }
        TickNotorBanger(shell);
        Assert.Equal(new Vector(106.25, 115.5), shell.Origin);
        Assert.Equal(new Vector(3, -2.5), shell.Velocity);
        Assert.Equal(weapon && !terrain ? 1 : 0, probe?.Hits ?? 0);
        if (weapon || terrain) Assert.Empty(player.Contacts);
        else Assert.Equal(2, Assert.Single(player.Contacts));
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
        Assert.False(shell.MarkedToRemove);
        if (!accepted)
        {
            Assert.True(shell.Visible);
            return;
        }
        Assert.False(shell.Visible);
        TickNotorBanger(shell);
        Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
        Assert.False(shell.MarkedToRemove);
        TickNotorBanger(shell);
        Assert.True(shell.MarkedToRemove);
    }

    [Fact]
    public void NotorShellChecksPriorSubmissionBeforePlayerAndWeaponContacts()
    {
        var shell = LaunchNotorShell();
        var player = CreateX3ContactTarget();
        player.Origin = shell.Origin;
        var probe = ArmNotorProbe((103, 118));
        TickNotorBanger(shell);
        Assert.True(shell.Visible);
        Assert.Empty(player.Contacts);
        Assert.Equal(0, probe.Hits);
        TickNotorBanger(shell);
        Assert.Equal(1, probe.Hits);
        Assert.Empty(player.Contacts);
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(1, 5)]
    [InlineData(3, 9)]
    [InlineData(8, 0)]
    [InlineData(29, 9)]
    [InlineData(31, 18)]
    [InlineData(32, 9)]
    public void NotorBodyUsesReceiver03(byte column, int damage)
    {
        var body = new NotorBanger();
        var attack = new Receiver02Shot(OriginalGame.X3, column, true);
        Assert.Equal(damage, body.ResolvePersistentWeaponDamage(attack, 8).Floor());
        Assert.Equal(8, body.ResolvePersistentWeaponDamage(new Receiver02Shot(OriginalGame.X2, column, true), 8).Floor());
    }

    [Theory]
    [InlineData(0, 187, 189, null)]
    [InlineData(0, 188, 190, typeof(SmallHealthRecover))]
    [InlineData(0, 229, 231, typeof(SmallHealthRecover))]
    [InlineData(0, 230, 232, typeof(BigHealthRecover))]
    [InlineData(13, 127, 128, typeof(BigHealthRecover))]
    [InlineData(7, 126, 127, typeof(SmallAmmoRecover))]
    [InlineData(16, 127, 128, typeof(BigAmmoRecover))]
    public void NotorDefeatRollsBeforeFragmentAllocationEvenWithNoFreeEffects(byte column, ushort seed, int roll, Type expected)
    {
        Prepare(typeof(NotorBanger));
        Floor();
        Target();
        var body = (NotorBanger) Spawn(typeof(NotorBanger));
        EnableX3ProjectileSlots();
        PrepareVictoroidEffects();
        if (expected != null) PrepareDropSheet(expected);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        body.Health = 1;
        engine.RNG.UpdateSeed(seed);
        new Receiver02Shot(OriginalGame.X3, column, true) { Alive = true }.Hurt(body, 1);
        Assert.Equal(seed, engine.RNG.Value);
        TickNotorBanger(body);
        Assert.Equal(roll, engine.RNG.Value & 255);
        Assert.Empty(engine.Entities.OfType<X3ShatterPiece>());
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
        var items = engine.Entities.OfType<Item>();
        if (expected == null) Assert.Empty(items);
        else Assert.IsType(expected, Assert.Single(items));
        TickNotorBanger(body);
        Assert.True(body.MarkedToRemove);
    }

    [Fact]
    public void NotorNonlethalWeaponStillAllowsBodyContactOnTheSameUpdate()
    {
        Prepare(typeof(NotorBanger));
        Floor();
        var player = CreateX3ContactTarget();
        var body = (NotorBanger) Spawn(typeof(NotorBanger));
        player.Origin = body.Origin = (100, 175);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var shot = ArmNotorProbe(body.Origin);
        TickNotorBanger(body);
        Assert.Equal(1, shot.Hits);
        Assert.Equal(6, body.Health.Floor());
        Assert.Equal(2, Assert.Single(player.Contacts));
        Assert.True(body.Visible);
    }

    [Fact]
    public void NotorLethalWeaponPreemptsContactAndDefersDebrisThenRelease()
    {
        var body = PrepareNotorBangerLaunch(100);
        PrepareVictoroidEffects();
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var player = CreateX3ContactTarget();
        player.Origin = body.Origin;
        var shot = ArmNotorProbe(body.Origin, 3);
        TickNotorBanger(body);
        Assert.Equal(1, shot.Hits);
        Assert.Equal(0, body.Health.Floor());
        Assert.Empty(player.Contacts);
        Assert.False(body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<X3SmallExplosionEffect>());
        engine.RNG.UpdateSeed(1);
        var draws = new List<int>();
        engine.RNG.Advanced += (_, value) => draws.Add(value);
        TickNotorBanger(body);
        Assert.False(body.MarkedToRemove);
        Assert.Single(draws);
        Assert.Empty(engine.Entities.OfType<Item>());
        Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
        CompleteSpawns();
        var pieces = engine.Entities.OfType<X3ShatterPiece>().ToArray();
        Assert.Equal(new[] { 13, 14, 15, 16 }, pieces.Select(p => p.CurrentAnimation.CurrentFrame));
        Assert.All(pieces, p => Assert.Equal(body.Direction, p.Direction));
        TickNotorBanger(body);
        Assert.True(body.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
    }
}

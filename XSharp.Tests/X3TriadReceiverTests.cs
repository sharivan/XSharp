using XSharp.Enemies.X3;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class TriadJumpBuster : BusterWeapon
    {
        protected override PlayerWeaponKind Kind => PlayerWeaponKind.Charged;
        public void Arm(Player player) { Shooter = player; Alive = true; }
    }

    [Fact]
    public void X3TriadReceiverVictoroidChangesOnLaunchAndFloorContact()
    {
        Floor();
        Prepare(typeof(Victoroid));
        Target().Origin = (200, 160);
        var actor = (Victoroid)Spawn(typeof(Victoroid));
        actor.Origin = (100, 156);
        var type = typeof(TriadJumpBuster);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.Entities.Create<TriadJumpBuster>().Target.Arm(engine.Player);
        TickVictoroidCustomer(actor);
        Assert.True(TriadAt(actor, 0x12).CanHit(actor));
        TickVictoroidCustomer(actor);
        Assert.True(actor.Velocity.Y < 0);
        Assert.False(TriadAt(actor, 0x12).CanHit(actor));
        for (int i = 0; i < 60; i++)
        {
            TickVictoroidCustomer(actor);
            if (actor.Velocity.Y >= 0 && actor.Landed) break;
            Assert.True(actor.IgnoresTriadThunderField);
        }
        Assert.True(actor.Landed);
        Assert.True(TriadAt(actor, 0x12).CanHit(actor));
    }

    [Fact]
    public void X3TriadReceiverSnowRiderPilotIgnoresFieldOnlyUntilLanding()
    {
        Prepare(typeof(SnowRiderPilot));
        Floor();
        Target();
        SnowRiderPilot pilot = engine.Entities.Create<SnowRiderPilot>();
        pilot.Origin = (100, 100);
        pilot.Ejected = true;
        pilot.Spawn();
        pilot.CreateResources();
        pilot.NotifySpawn();
        pilot.PostSpawn();
        Assert.False(TriadAt(pilot, 0x12).CanHit(pilot));
        StepSnowRiderPilot(pilot, 22);
        Assert.True(pilot.Velocity.Y > 0);
        Assert.False(TriadAt(pilot, 0x12).CanHit(pilot));
        for (int i = 0; i < 50 && !pilot.Landed; i++)
            StepSnowRiderPilot(pilot, 1);
        Assert.True(pilot.Landed);
        Assert.Equal(8, pilot.CurrentAnimation.CurrentFrame);
        Assert.True(TriadAt(pilot, 0x12).CanHit(pilot));
    }

    [Fact]
    public void X3TriadReceiverEarthCommanderBecomesVulnerableAfterRotorLossAndFall()
    {
        Prepare(typeof(EarthCommander));
        Floor();
        PrepareEnemyExplosion();
        Target();
        var actor = (EarthCommander)Spawn(typeof(EarthCommander));
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        rotor.NotifySpawn();
        rotor.PostSpawn();
        TickEarthCommander(actor, 9);
        Assert.False(TriadAt(actor, 0x12).CanHit(actor));
        Assert.False(TriadAt(rotor, 0x12).CanHit(rotor));
        rotor.Break();
        TickEarthCommander(actor);
        Assert.Equal(9, actor.CurrentAnimation.CurrentFrame);
        Assert.False(TriadAt(actor, 0x12).CanHit(actor));
        for (int i = 0; i < 60 && !actor.Landed; i++)
            TickEarthCommander(actor);
        Assert.True(actor.Landed);
        Assert.True(TriadAt(actor, 0x12).CanHit(actor));
    }

    [Fact]
    public void X3TriadReceiverHelitAndItsMissileSkipTheField()
    {
        Target().Origin = (170, 114);
        EnableX3ProjectileSlots(1);
        var body = CreateReviewHelit(0);
        PrepareEnemyExplosion();
        AdvanceReviewHelit(body);
        CompleteSpawns();
        var missile = Assert.Single(ReviewHelitShots());
        AdvanceReviewHelit(missile, 2);
        Assert.False(TriadAt(body, 0x12).CanHit(body));
        Assert.False(TriadAt(missile, 0x12).CanHit(missile));
        Assert.True(TriadAt(missile, 0x0F).CanHit(missile));
    }

    [Fact]
    public void X3TriadReceiverDistinguishesIndependentBodyAndProjectileRecords()
    {
        Enemy[] ignored =
        [
            new Hotareeca(), new HotareecaProjectile(), new HeadGunnerShot(),
            new VictoroidGrenade(), new DeVouxShell(), new CarryArmPayload(),
            new Escanail(), new Tombort(), new DrimoleWShot { Lobbed = true }
        ];
        Enemy[] affected =
        [
            new HeadGunner(), new VictoroidArmor(), new DrimoleWShot(), new DrimoleW(),
            new HangingRock(), new WildTank(), new DrillWaying()
        ];
        Assert.All(ignored, actor => Assert.True(actor.IgnoresTriadThunderField, actor.GetType().Name));
        Assert.All(affected, actor => Assert.False(actor.IgnoresTriadThunderField, actor.GetType().Name));
    }

    private X3TriadThunderWeapon TriadAt(Enemy target, byte actor)
    {
        var type = typeof(X3TriadThunderWeapon);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var shot = engine.Entities.Create<X3TriadThunderWeapon>().Target;
        shot.Actor = actor;
        shot.PlayerOwner = engine.Player;
        shot.Origin = target.Hitbox.Center;
        shot.Damage = 1;
        return shot;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3TriadReceiverWildTankShellEnablesFieldOnLanding(bool slotted)
    {
        var (_, shell) = LaunchWildTankShell(slotted);
        StepReviewWildTank(shell, 46);
        var field = TriadAt(shell, 0x12);
        Assert.True(TriadAt(shell, 0x0F).CanHit(shell));
        Assert.True(TriadAt(shell, 9).CanHit(shell));
        Assert.True(TriadAt(shell, 0x1B).CanHit(shell));
        Assert.False(field.CanHit(shell));
        StepReviewWildTank(shell, 1);
        Assert.Equal(23, shell.CurrentAnimation.CurrentFrame);
        Assert.True(field.CanHit(shell));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3TriadReceiverSkipStillLetsTheFollowingBusterConnect(bool slotted)
    {
        var (_, shell) = LaunchWildTankShell(slotted);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        var field = ArmNotorProbe(shell.Origin, 0x12);
        var buster = ArmNotorProbe(shell.Origin);
        if (slotted)
        {
            var slots = engine.X3WeaponPool().Pool;
            Assert.True(slots.TryAllocateAt(field.Index, 0, out _));
            Assert.True(slots.TryAllocateAt(buster.Index, 1, out _));
        }
        StepReviewWildTank(shell, 1);
        Assert.Equal(0, field.Hits);
        Assert.Equal(1, buster.Hits);
        Assert.Equal(1, shell.Health.Floor());
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(2, true)]
    [InlineData(3, false)]
    public void X3TriadReceiverGansekiCarrierUsesDeploymentInsteadOfHeight(int placement, bool affected)
    {
        var carrier = PrepareGansekiCarrier((ushort)placement);
        Assert.Equal(affected, TriadAt(carrier, 0x12).CanHit(carrier));
        Assert.True(TriadAt(carrier, 0x0F).CanHit(carrier));
    }

    [Fact]
    public void X3TriadReceiverDeVouxCoreRetainsTheDropFlagAfterShattering()
    {
        var body = SpawnIceDeVoux(0x80);
        Assert.False(TriadAt(body, 0x12).CanHit(body));
        body.Hurt(body, 9);
        Assert.Equal(DeVouxState.Shattering, body.State);
        Assert.False(TriadAt(body, 0x12).CanHit(body));
        Assert.True(TriadAt(body, 0x0F).CanHit(body));
    }
}

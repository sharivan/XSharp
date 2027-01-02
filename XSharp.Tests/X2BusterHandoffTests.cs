using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // test_x2_buster_handoff.py runs both $08:D79A visits without another
    // weapon update. A surviving response at either row consumes the buster.
    [Theory]
    [InlineData(4, false, 0, 43, 0, 32)]
    [InlineData(5, false, 0, 43, 0, 32)]
    [InlineData(6, false, 1, 32, 1, 28)]
    [InlineData(48, true, 32, 32, 1, 28)]
    public void X2RabbitBusterHandoffOnlyAfterDepletion(int hp, bool resistant,
        int firstRemaining, int secondRemaining, int fistInhibit, int armorHealth)
    {
        var (player, armor) = BoardRabbit();
        var enemies = PrepareRabbitImpactSlots();
        var first = RabbitReceiver(enemies, armor, 25);
        var second = RabbitReceiver(enemies, armor, 25);
        first.Health = hp;
        if (resistant)
            armor.Hurt(first, 16);
        var weapons = SnesObjectPoolController.X2PlayerWeapons(engine);
        var shot = RabbitCompetitor(player, first.Origin);
        Assert.True(weapons.TryReserveUntilDeath(shot, out _));

        BeginRabbitCompetition(player, armor, shot);
        first.ContactDamage = 4;
        armor.PostThink();

        Assert.Equal(firstRemaining, first.Health.Floor());
        Assert.Equal(secondRemaining, second.Health.Floor());
        Assert.Equal(8, shot.OriginalState.Routine);
        Assert.False(shot.OriginalState.CanDamage);
        Assert.Equal(fistInhibit, weapons.Pool.ReadRetainedByte(armor.Index, 0x30));
        Assert.Equal(armorHealth, armor.Health.Floor());
    }

    private sealed class X2HandoffTarget : Enemy
    {
        public Box Bounds { get; init; }
        protected override Box GetHitbox() => Bounds;
        public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;
        protected override bool OnBreak() => false;
    }

    [Theory]
    [InlineData(0, 3, 1, "X2", true)]
    [InlineData(1, 5, 9, "X2", true)]
    [InlineData(3, 8, 6, "X2", true)]
    [InlineData(6, 5, 1, "X2", true)]
    [InlineData(1, 5, 9, "X2", false)]
    [InlineData(1, 5, 9, "X1", true)]
    [InlineData(1, 5, 9, "X3", true)]
    public void X2BusterHandoffKeepsTheLiveBoxUntilTheNextReceiver(
        int id, int power, int visits, string game, bool bounded)
    {
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId, bounded);
        Assert.True(engine.TrySelectWeapon(null!));
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        player.SetFiringPose(PlayerState.FALL, Direction.LEFT, 0);
        if (id == 6) player.SetAirSpeed(player.Physics.DashSpeed);
        if (id == 1) player.ShootSemiCharged();
        else if (id == 3) player.ShootCharged();
        else player.ShootLemon();
        var shot = Assert.Single(engine.Entities.OfType<BusterWeapon>());
        CompleteX2LaunchMotion(player, shot);
        shot.CheckTouchingEntities = false;
        for (int i = 0; i < visits; i++)
            DispatchX2Lemon(shot);
        Assert.Equal(id, shot.NativeWeaponIndex);
        Assert.Equal(power, shot.Damage.Floor());

        // Use the same X2 projectile against a foreign stage or in the
        // unrestricted engine to verify the native pool policy is isolated.
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = game;
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        CheckX2BusterHandoff(shot, power, bounded && game == "X2");
    }

    [Fact]
    public void X2BusterHandoffAlsoUsesTheOptionalControllerDamage()
    {
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        PrepareRabbitImpactSlots();
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(NativeBuster).AssemblyQualifiedName!] = new(typeof(NativeBuster)) { Called = true };
        var shot = engine.Entities.Create<NativeBuster>(new
        {
            PlayerOwner = player, WeaponId = (byte) 0, FacingRight = true, PoseIndex = (byte) 2
        }).Target;
        Assert.True(SnesObjectPoolController.X2PlayerWeapons(engine).TryReserveUntilDeath(shot, out _));
        shot.Spawn();
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        CheckX2BusterHandoff(shot, 3, true);
    }

    internal static void CheckX2BusterHandoff(Weapon shot, int power, bool continues)
    {
        var published = shot.Hitbox;
        var first = new X2HandoffTarget { Bounds = published, Health = power, Alive = true };
        var second = new X2HandoffTarget { Bounds = published, Health = 48, Alive = true };
        Assert.True(shot.CanHit(first));
        shot.Hit(first);
        Assert.Equal(0, first.Health.Floor());
        Assert.Equal(continues, shot.CanHit(second));
        if (!continues)
            return;
        Assert.Equal(published, shot.Hitbox);
        Assert.Equal(power, shot.Damage.Floor());
        shot.Hit(second);
        Assert.Equal(48 - power, second.Health.Floor());
        Assert.False(shot.CanHit(second));
    }
}

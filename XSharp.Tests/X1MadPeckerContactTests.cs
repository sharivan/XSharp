using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private MadPecker PlacePecker(bool slots, int approach = -1)
    {
        Prepare(typeof(MadPecker));
        Prepare(typeof(Creeper));
        PrepareEnemyExplosion();
        var sounds = Get<Dictionary<string, int>>("precachedSoundsByName");
        sounds["Small Hit"] = sounds["Enemy Helmet Hit"] = 0;
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(SnesObjectPoolController), typeof(X1HomingTorpedoWeapon), typeof(Weapon) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.UseOriginalObjectSlots = slots;
        Target().Origin = (100 + approach * 30, 100);
        var actor = (MadPecker) Spawn(typeof(MadPecker));
        actor.CameraEventSlotAddress = 0x0E68;
        actor.SpawnOnCameraColumn = true;
        Assert.Equal(new Vector(100 - approach * 14, 100), actor.Origin);
        Assert.Equal(6, actor.Health.Floor());
        return actor;
    }

    [Theory]
    [InlineData(7, 2, 3)]
    [InlineData(16, 8, 3)]
    [InlineData(10, 1, 1)]
    [InlineData(19, 1, 1)]
    [InlineData(11, 1, 1)]
    [InlineData(20, 1, 4)]
    [InlineData(12, 6, 2)]
    [InlineData(21, 3, 6)]
    public void MadPeckerUsesItsOwnRowForEachX1Weapon(int column, int stock, int response)
    {
        var actor = PlacePecker(false);
        X1SpecialWeapon shot = column switch
        {
            7 or 16 => new X1HomingTorpedoWeapon(),
            10 or 19 => new X1FireWaveWeapon(),
            11 or 20 => new X1StormTornadoWeapon(),
            _ => new X1ElectricSparkWeapon()
        };
        shot.Charged = column >= 16;
        Assert.Equal(column, shot.NativeWeaponIndex);
        Assert.Equal(stock, shot.BaseDamage.Floor());
        Assert.Equal(response, actor.ResolvePersistentWeaponDamage(shot, shot.BaseDamage).Floor());
        Assert.Equal(FixedSingle.ZERO, actor.ResolvePersistentWeaponDamage(shot, 0));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void MadPeckerCountsBothTorpedoEdgesAfterRounding(int side)
    {
        var actor = PlacePecker(false, side);
        var shot = new X1HomingTorpedoWeapon { PlayerOwner = engine.Player, Alive = true, Damage = 2 };
        int x = side < 0 ? actor.Hitbox.Left.Floor() - 7 : actor.Hitbox.Right.Floor() + 7;
        shot.Origin = (x + FixedSingle.FromSubpixels(255), actor.Origin.Y);
        Assert.True(shot.CanHit(actor));
        shot.Origin += (side, 0);
        Assert.False(shot.CanHit(actor));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MadPeckerAcceptsOneTorpedoPerVisitInWeaponOrder(bool slots)
    {
        var actor = PlacePecker(slots);
        X1HomingTorpedoWeapon Torpedo()
        {
            X1HomingTorpedoWeapon shot = engine.Entities.Create<X1HomingTorpedoWeapon>();
            shot.PlayerOwner = engine.Player;
            shot.Alive = true;
            shot.Charged = true;
            shot.Origin = actor.Origin;
            shot.Damage = shot.BaseDamage;
            return shot;
        }
        var earlier = Torpedo();
        var later = Torpedo();
        if (slots)
        {
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8).Pool;
            Assert.True(pool.TryAllocateAt(earlier.Index, 3, out _));
            Assert.True(pool.TryAllocateAt(later.Index, 0, out _));
        }
        void Visit()
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.True(actor.OwnsWeaponCollisionPass);
        Visit();
        Assert.Equal(3, actor.Health.Floor());
        Assert.Equal(4, actor.NativeState.Mode);
        Assert.Equal(0, (slots ? later : earlier).Damage.Floor());
        Assert.Equal(8, (slots ? earlier : later).Damage.Floor());
        Visit();
        Assert.Equal(0, actor.Health.Floor());
        Assert.Equal(8, actor.NativeState.Mode);
        Assert.False(actor.MarkedToRemove);
        Assert.Equal(8, (slots ? earlier : later).Damage.Floor());
        engine.RNG.UpdateSeed(ushort.MaxValue);
        Visit();
        Assert.True(actor.MarkedToRemove);
    }

    [Fact]
    public void MadPeckerReleasesTheHeldCreeperInPlaceOnTheDestructionVisit()
    {
        var actor = PlacePecker(false);
        void Visit()
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        for (int i = 0; i < 19; i++) Visit();
        var child = Assert.Single(engine.Entities.OfType<Creeper>());
        child.NotifySpawn();
        child.PostSpawn();
        var held = child.Origin;
        var field = new X1ElectricSparkWeapon { Alive = true, PlayerOwner = engine.Player, Charged = true };
        field.Origin = actor.Origin;
        field.Damage = field.BaseDamage;
        field.Hit(actor);
        Assert.Equal(8, actor.NativeState.Mode);
        Assert.True(child.HeldByParent);
        engine.RNG.UpdateSeed(ushort.MaxValue);
        Visit();
        Assert.True(actor.MarkedToRemove);
        Assert.False(child.HeldByParent);
        Assert.Equal(held, child.Origin);
        Assert.Equal(4, child.NativeState.Mode);
    }

    [Theory]
    [InlineData(OriginalGame.X1, false)]
    [InlineData(OriginalGame.X2, true)]
    [InlineData(OriginalGame.X3, true)]
    public void MadPeckerPreservesCustomAndOtherGameAttacks(OriginalGame game, bool native)
    {
        var actor = PlacePecker(false);
        var shot = new PeckerAttack { WeaponGame = game, UsesOriginalWeaponDamage = native };
        Assert.Equal(5, actor.ResolvePersistentWeaponDamage(shot, 5).Floor());
        actor.SpawnOnCameraColumn = false;
        Assert.False(actor.OwnsWeaponCollisionPass);
        actor.SpawnOnCameraColumn = true;
        engine.UpdatePlayerPhysicsBeforeActors = false;
        Assert.False(actor.OwnsWeaponCollisionPass);
    }

    private sealed class PeckerAttack : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame { get; init; }
        public byte NativeWeaponIndex => 16;
        public bool UsesOriginalWeaponDamage { get; init; }
        protected override Box GetHitbox() => Box.EMPTY_BOX;
        protected override Box GetCollisionBox() => Box.EMPTY_BOX;
    }
}

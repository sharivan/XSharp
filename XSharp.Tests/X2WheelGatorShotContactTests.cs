using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Kind = XSharp.Bosses.X2.WheelGatorControl.ChildKind;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (WheelGatorShot Shot, CannonDriverContactTarget Target) GatorShotAt(
        Kind kind, Vector targetOrigin, int x = 128, bool native = true)
    {
        PrepareX2CameraPool(native);
        engine.Camera.NoConstraints = true;
        engine.Camera.LeftTop = (0, 0);
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(WheelGator), typeof(CannonDriverContactTarget), typeof(BossHealthHUD) })
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        PrepareFacingSprite<WheelGatorShot>(WheelGatorAtlas.Sheet, "Body", 128);
        var target = engine.Entities.Create<CannonDriverContactTarget>().Target;
        target.Alive = true;
        target.Health = 32;
        target.Origin = targetOrigin;
        Set("player", engine.Entities.GetReferenceTo<Player>(target));
        var boss = engine.Entities.Create<WheelGator>().Target;
        boss.Alive = true;
        return (LaunchGatorShot(boss, kind, x), target);
    }

    private static WheelGatorShot LaunchGatorShot(WheelGator boss, Kind kind, int x)
    {
        var type = typeof(WheelGatorShot);
        var actor = Assert.IsType<WheelGatorShot>(type.GetMethod("Allocate", BindingFlags.Static | BindingFlags.NonPublic)!
            .Invoke(null, [boss, false, 0]));
        var shot = new WheelGatorProjectile(new(kind, x, 128, true));
        type.GetMethod("Launch", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [shot]);
        actor.CreateResources();
        actor.NotifySpawn();
        actor.PostSpawn();
        return actor;
    }

    private static void TickGatorShot(WheelGatorShot shot)
    {
        shot.PreThink();
        shot.DoFrame();
    }

    [Theory]
    [InlineData(Kind.FirstWheel, 132, 122)]
    [InlineData(Kind.SecondWheel, 132, 122)]
    [InlineData(Kind.SpitA, 134, 126)]
    [InlineData(Kind.SpitB, 134, 126)]
    [InlineData(Kind.Lure, 128, 188)]
    [InlineData(Kind.Submerged, 128, 192)]
    public void WheelGatorShotChecksContactAgainstThePreviousDisplayFlag(Kind kind, int x, int y)
    {
        var (actor, target) = GatorShotAt(kind, (x, y));
        if (kind is Kind.FirstWheel or Kind.SecondWheel)
        {
            TickGatorShot(actor);
            Assert.False(actor.Visible);
            Assert.Empty(target.Contacts);
        }
        TickGatorShot(actor);
        Assert.True(actor.Visible);
        Assert.Equal(2, actor.Projectile.Damage);
        Assert.Empty(target.Contacts);
        TickGatorShot(actor);
        Assert.Equal(2, Assert.Single(target.Contacts));
    }

    [Theory]
    [InlineData(-33, 80, false)]
    [InlineData(-32, 80, true)]
    [InlineData(287, 80, true)]
    [InlineData(288, 80, false)]
    [InlineData(80, -17, false)]
    [InlineData(80, -16, true)]
    [InlineData(80, 239, true)]
    [InlineData(80, 240, false)]
    public void WheelGatorShotTestsTheDisplayWindowWithoutRetiringTheSlot(int x, int y, bool drawn)
    {
        var shot = new WheelGatorProjectile(new(Kind.SpitA, 1024 + x - 4, 512 + y, true));
        shot.Advance(1024, 512, 1152, _ => 0, (_, _) => CollisionData.NONE);
        Assert.True(shot.Active);
        Assert.Equal((1024 + x, 512 + y), (shot.X, shot.Y));
        Assert.Equal(drawn, shot.Visible);
    }

    [Fact]
    public void WheelGatorShotKeepsThePriorContactOnExitAndDefersItOnReentry()
    {
        var (actor, target) = GatorShotAt(Kind.SpitA, (240, 128));
        TickGatorShot(actor);
        Assert.True(actor.Visible);
        target.Origin = (136, 128);
        engine.Camera.LeftTop = (180, 0);
        TickGatorShot(actor);
        Assert.False(actor.Visible);
        Assert.Equal(2, Assert.Single(target.Contacts));
        target.Origin = (142, 128);
        engine.Camera.LeftTop = (0, 0);
        TickGatorShot(actor);
        Assert.True(actor.Visible);
        Assert.Single(target.Contacts);
        TickGatorShot(actor);
        Assert.Equal(new[] { 2, 2 }, target.Contacts);
    }

    [Theory]
    [InlineData(287, true)]
    [InlineData(288, false)]
    public void WheelGatorShotDebrisTestsTheNarrowWindowAfterSlotParity(int x, bool drawn)
    {
        var chip = WheelGatorProjectile.Chip(1024 + x - 35, 576, true, 0, () => 0x400);
        for (int i = 0; i < 2; i++)
            chip.Advance(1024, 512, 1152, _ => 0, (_, _) => CollisionData.NONE);
        Assert.Equal((true, drawn, 1, 0), (chip.Active, chip.Visible, chip.Age, chip.Damage));
        chip.Advance(1024, 512, 1152, _ => 0, (_, _) => CollisionData.NONE);
        Assert.True(chip.Active);
        Assert.False(chip.Visible);
    }

    [Theory]
    [InlineData(Kind.SpitA, true, true)]
    [InlineData(Kind.SpitB, true, true)]
    [InlineData(Kind.SpitA, true, false)]
    [InlineData(Kind.SpitB, true, false)]
    [InlineData(Kind.SpitA, false, true)]
    public void WheelGatorShotImpactCanLeaveTheDisplayFlagForTheNextOwner(Kind kind, bool native, bool inside)
    {
        var (actor, target) = GatorShotAt(kind, (132, 128), x: 140, native: native);
        var boss = actor.Owner!;
        Floor();
        engine.World.ForegroundLayout.AddMap((144, 128), CollisionData.SOLID);
        engine.Camera.LeftTop = (inside ? 0 : 180, 0);
        PrepareFacingSprite<ExplosionEffect>("Explosion", "Explosion", 8);
        TickGatorShot(actor);
        Assert.True(actor.MarkedToRemove);
        Assert.Equal(0x23, actor.Projectile.Cue);
        Assert.Empty(target.Contacts);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1318, 64, 8).Pool;
        if (native)
        {
            Assert.True(pool.IsVacant(0));
            Assert.Equal(inside ? 0x81 : 0, pool.VacantRecord(0)[0x0E]);
        }
        engine.Camera.LeftTop = (0, 0);
        var next = LaunchGatorShot(boss, kind, 128);
        TickGatorShot(next);
        Assert.Equal(native && inside ? 1 : 0, target.Contacts.Count);
        next.Kill();
        if (native) Assert.Equal(0, pool.VacantRecord(0)[0x0E]);
    }
}

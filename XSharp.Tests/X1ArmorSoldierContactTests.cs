using System.Reflection;
using Moq;
using Moq.Protected;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (ArmorSoldier, RideArmor) PrepareSoldierApproach(int side)
    {
        PrepareArmorContent();
        PrepareEnemyExplosion();
        var sounds = Get<Dictionary<string, int>>("precachedSoundsByName");
        sounds["Small Hit"] = sounds["Enemy Helmet Hit"] = 0;
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(X1ElectricSparkWeapon), typeof(Weapon) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns<int>(n => new Mock<Scene>(n).Object);
        // Stage 0A, marker 29, translated by (1920, 1152). The platform
        // starts at x=192. The wall begins two cells above it at x=320.
        for (int x = 80; x <= 400; x += 16)
        for (int y = 128; y <= 304; y += 16)
            if (y is 128 or 304 || y == 144 && x < 160 || y >= 256 && x >= 192 || y >= 224 && x >= 320)
                engine.World.ForegroundLayout.AddMap((x, y), CollisionData.SOLID);
        engine.RNG.UpdateSeed(0x0D37);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        Target().Origin = (240 + 40 * side, 240);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((240, 256), false);
        ArmorSoldier actor = engine.Entities.Create<ArmorSoldier>(new { Origin = new Vector(240, 240) });
        actor.Spawn();
        actor.CreateResources();
        actor.NotifySpawn();
        actor.PostSpawn();
        actor.CameraEventSlotAddress = 0x0E68;
        actor.SpawnOnCameraColumn = true;
        return (actor, Assert.Single(engine.Entities.OfType<RideArmor>()));
    }

    private void VisitSoldier(ArmorSoldier actor, RideArmor empty, int visit)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)visit);
        if (visit == 1)
        {
            empty.CreateResources();
            empty.NotifySpawn();
            empty.PostSpawn();
        }
        else if (empty.Alive && !empty.MarkedToRemove)
        {
            empty.PreThink();
            empty.DoFrame();
            empty.PostThink();
        }
        StepArmorSoldier(actor);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void ArmorSoldierSettlesWithThePilotAndSuitTerrainDescriptors(int side)
    {
        var (actor, empty) = PrepareSoldierApproach(side);
        Assert.Equal(3, actor.Health.Floor());
        for (int t = 1; t <= 102; t++)
        {
            VisitSoldier(actor, empty, t);
            Assert.Equal(t < 61 ? 0 : t < 101 ? 2 : 4, actor.NativeState);
            Assert.Equal(240 - side * System.Math.Clamp(t - 61, 0, 39), actor.PixelOrigin.X.Floor());
            Assert.Equal(t >= 101, actor.Armored);
            Assert.Equal(t >= 101, empty.MarkedToRemove);
            if (t is 1 or 61 or 100) Assert.Equal(237, actor.PixelOrigin.Y.Floor());
            if (t is 62 or 99) Assert.Equal(232, actor.PixelOrigin.Y.Floor());
            if (t == 101) Assert.Equal(229, actor.PixelOrigin.Y.Floor());
            if (t == 102) Assert.Equal(222, actor.PixelOrigin.Y.Floor());
        }
        Assert.Equal(16, actor.Health.Floor());
    }

    [Theory]
    [InlineData(-1, 1, false)]
    [InlineData(1, 1, false)]
    [InlineData(-1, 102, false)]
    [InlineData(1, 102, false)]
    [InlineData(-1, 102, true)]
    [InlineData(1, 102, true)]
    public void ArmorSoldierReadsEachElectricSparkBeforeRecoilAndTerrain(int side, int release, bool charged)
    {
        var (actor, empty) = PrepareSoldierApproach(side);
        for (int t = 1; t < release; t++) VisitSoldier(actor, empty, t);
        using var stream = typeof(CommonEnemyIntegrationTests).Assembly.GetManifestResourceStream("Weapons/X1/ElectricSpark.bin")!;
        var program = new X1ElectricSparkProgram(stream);
        var field = typeof(X1ElectricSparkWeapon).GetField("control", BindingFlags.Instance | BindingFlags.NonPublic)!;
        X1ElectricSparkWeapon shot = engine.Entities.Create<X1ElectricSparkWeapon>();
        shot.PlayerOwner = engine.Player;
        shot.Charged = charged;
        shot.DefaultDirection = Direction.LEFT;
        shot.Direction = side < 0 ? Direction.RIGHT : Direction.LEFT;
        var spark = new X1ElectricSparkControl();
        spark.Begin(X1ShotgunIceControl.Muzzle(engine.Player.Origin, 0, side < 0), side < 0, charged);
        int first = release == 1 ? 4 : 17;
        int stop = charged ? 26 : first + 1;
        for (int age = 0; age <= stop; age++)
        {
            if (age != 0)
                spark.Step(program, engine.X1WeaponView, point =>
                    (byte)(engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE));
            field.SetValue(shot, spark);
            shot.Origin = spark.Origin;
            shot.Velocity = spark.Velocity;
            shot.Alive = spark.Routine != 0;
            shot.Visible = spark.Visible;
            shot.Damage = spark.CanDamage ? shot.BaseDamage : 0;
            VisitSoldier(actor, empty, release + age);
            spark = (X1ElectricSparkControl)field.GetValue(shot)!;
            int hp = release == 1 ? 3 : 16;
            if (age >= first) hp -= charged ? age < 23 ? 6 : 12 : 2;
            Assert.Equal(hp, actor.Health.Floor());
            if (release == 1 && age == 5) Assert.Equal(2, actor.NativeState);
            if (!charged || age < first) continue;
            // Zero responses still close this visit's gate. The second
            // debit uses the moving field's direction after it crosses X.
            if (age <= (side < 0 ? 24 : 26)) Assert.Equal(FixedSingle.ZERO, shot.Damage);
            if (age is 17 or 23)
            {
                int impulse = (short)typeof(ArmorSoldier).GetField("recoil", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(actor)!;
                Assert.Equal(-side * 0x600, impulse);
                Assert.Equal(age == 17 ? 240 - side * 39 : side < 0 ? 304 : 174, actor.Origin.X.Floor());
            }
        }
    }

    private sealed class SoldierStrike(OriginalGame game, byte column) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => game;
        public byte NativeWeaponIndex => column;
        protected override Box GetHitbox() => new(-1, -1, 2, 2);
    }

    [Fact]
    public void ArmorSoldierRecoilKeepsTheFatalX1ColumnAndLeavesForeignDamageAlone()
    {
        var (actor, empty) = PrepareSoldierApproach(-1);
        for (int t = 1; t <= 102; t++) VisitSoldier(actor, empty, t);
        var spark = new SoldierStrike(OriginalGame.X1, 12) { Alive = true };
        var crush = new SoldierStrike(OriginalGame.X1, 27) { Alive = true };
        var other = new SoldierStrike(OriginalGame.X3, 12) { Alive = true };
        Assert.Equal((byte)3, actor.X1WeaponResponseRow);
        Assert.Equal(2, actor.ResolvePersistentWeaponDamage(spark, 6).Floor());
        Assert.Equal(9, actor.ResolvePersistentWeaponDamage(other, 9).Floor());
        spark.Hurt(actor, 6);
        Assert.Equal(14, actor.Health.Floor());
        Assert.Equal((byte)5, actor.X1WeaponResponseRow);
        Assert.Equal(0, actor.ResolvePersistentWeaponDamage(spark, 6).Floor());
        Assert.Equal(127, actor.ResolvePersistentWeaponDamage(crush, 1).Floor());
        Assert.Equal(0, actor.ResolvePersistentWeaponDamage(crush, 0).Floor());
        crush.Hurt(actor, 1);
        Assert.Equal(0, actor.Health.Floor());
        Assert.False(actor.MarkedToRemove);
    }
}

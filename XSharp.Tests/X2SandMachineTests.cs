using Moq;
using Moq.Protected;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class SandAttackProbe : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame { get; set; } = OriginalGame.X2;
        public byte NativeWeaponIndex { get; set; }
        public bool UsesOriginalWeaponDamage { get; set; } = true;
        public int Reflections { get; private set; }
        public int LastDamage { get; private set; }
        public void Bind(Player player) => Shooter = player;
        public override void Reflect() => Reflections++;
        protected override void OnHit(Enemy enemy, FixedSingle damage) => LastDamage = damage.Floor();
        protected override Box GetHitbox() => new(-1, -1, 2, 2);
    }

    private static void TickSandActor(Entity actor, int count = 1)
    {
        for (int i = 0; i < count; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    private (Enemy, SandAttackProbe) ReachSandMachine(bool terrain = false)
    {
        PrepareEventSpawning();
        PrepareFacingSprite<X2EnemyExplosion>("X2 Enemy Explosion", "Original", 9);
        PrepareDropSheet(typeof(SmallHealthRecover));
        foreach (var type in new[] { typeof(X2SandMachine), typeof(SandAttackProbe), typeof(Weapon), typeof(BigHealthRecover),
            typeof(SmallAmmoRecover), typeof(BigAmmoRecover), typeof(LifeUp) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };
        var package = PalettePackage("X2", 7);
        var loader = new JsonLevelLoader(package);
        if (terrain)
        {
            Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
                .Returns<int>(id => new Mock<Scene>(id).Object);
            loader.ApplyGeometry(engine);
        }
        Set("customLevel", loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
        engine.UseOriginalObjectSlots = true;
        engine.Content.RegisterModule(new X2EnemiesModule());
        var player = Target();
        player.Origin = (4128, 5040);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((4176, 4992), false);
        var row = Assert.Single(package.Entries["events/native.json"].EnumerateArray().Where(e =>
            e.GetProperty("type").GetInt32() == 3 && e.GetProperty("id").GetInt32() == 0x46));
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x46, engine, row.GetProperty("subtype").GetUInt16(),
            (row.GetProperty("x").GetInt32(), row.GetProperty("y").GetInt32()), out var actor));
        var target = Assert.IsAssignableFrom<Enemy>(actor);
        Assert.True(target.SpawnOnNear);
        engine.CompleteGameplaySpawns();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(target.Spawning);
        engine.CompleteGameplaySpawns();
        Assert.Equal(100, target.ControllerPriority);
        var shot = engine.Entities.Create<SandAttackProbe>().Target;
        shot.Alive = true;
        shot.Bind(player);
        shot.Origin = (4176, 5056);
        shot.Damage = 127;
        return (target, shot);
    }

    [Fact]
    public void X2SandMachineDeflectsAllOtherWeaponColumnsAndCannotBeBrokenByCustomDamage()
    {
        var (target, shot) = ReachSandMachine();
        TickSandActor(target);
        Assert.False(target.Visible);
        Assert.Equal(0, target.ContactDamage.Floor());
        Assert.Equal(new Box(target.Origin, (-48, -48), (48, 48)), target.Hitbox);
        Assert.True(target.OwnsWeaponCollisionPass);
        Assert.Equal(0, shot.Reflections);
        int expected = 0;
        for (byte code = 0; code < 38; code++)
        {
            if (code is 4 or 37) continue;
            shot.NativeWeaponIndex = code;
            TickSandActor(target);
            Assert.Equal(++expected, shot.Reflections);
            Assert.Equal(10, target.Health.Floor());
        }
        shot.NativeWeaponIndex = 4;
        shot.WeaponGame = OriginalGame.X3;
        TickSandActor(target);
        shot.WeaponGame = OriginalGame.X2;
        shot.UsesOriginalWeaponDamage = false;
        TickSandActor(target);
        Assert.Equal(10, target.Health.Floor());
        Assert.False(target.MarkedToRemove);
        Assert.Equal(0, shot.LastDamage);
    }

    [Theory]
    [InlineData(4, 16)]
    [InlineData(37, 127)]
    public void X2SandMachineStartsTheTimedSequenceOnlyAfterItsFirstAcceptedOverlap(byte column, int damage)
    {
        var (target, shot) = ReachSandMachine();
        shot.NativeWeaponIndex = column;
        TickSandActor(target);
        Assert.Equal(10, target.Health.Floor());
        shot.Origin += (50, 0);
        TickSandActor(target);
        Assert.Equal(10, target.Health.Floor());
        shot.Origin -= (50, 0);
        shot.Damage = 1;
        TickSandActor(target);
        Assert.Equal(0, target.Health.Floor());
        Assert.Equal(damage, shot.LastDamage);
        Assert.False(target.MarkedToRemove);
        var shake = Assert.IsAssignableFrom<ICameraShakeSource>(target);
        Assert.False(shake.CameraShakeActive);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        TickSandActor(target);
        Assert.True(shake.CameraShakeActive);
        Assert.Equal(Vector.NULL_VECTOR, shake.CameraShakeOffset);
        Assert.Equal(6, draws);
        var bursts = engine.Entities.OfType<X2EnemyExplosion>().ToArray();
        Assert.Equal(2, bursts.Length);
        Assert.All(bursts, e => Assert.True(new Box(4144, 5024, 64, 64).Contains(e.Origin)));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 1L);
        TickSandActor(target);
        Assert.Equal(new Vector(3, 0), shake.CameraShakeOffset);
        Assert.Equal(6, draws);
    }

    [Fact]
    public void X2SandMachineEditsOnlyTheSevenAuthoredStripsAndReleasesAfterThreePickupRolls()
    {
        var (target, shot) = ReachSandMachine(terrain: true);
        shot.NativeWeaponIndex = 4;
        TickSandActor(target, 2);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 1L);
        var layout = engine.World.ForegroundLayout;
        void Check(int x, int y, int id) => Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", id),
            layout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET));
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        TickSandActor(target, 119);
        Check(4160, 4864, 525);
        Check(4176, 4976, 532);
        TickSandActor(target);
        Assert.False(Assert.IsAssignableFrom<ICameraShakeSource>(target).CameraShakeActive);
        for (int y = 4864; y < 4992; y += 16)
        {
            Check(4160, y, 0);
            Check(4176, y, 0);
        }
        for (int i = 0; i < 6; i++)
        {
            int y = 5072 - 16 * i;
            TickSandActor(target);
            Check(4160, y, new[] { 568, 560, 552, 544, 537, 533 }[i]);
            Assert.Equal(0, draws);
            TickSandActor(target);
            for (int j = 0; j < 8; j++) Check(4112 + 16 * j, y, i == 0 ? 15 + j : 0);
        }
        Check(4096, 5072, 267);
        Check(4240, 5072, 268);
        Check(4160, 5088, 272);
        Assert.Equal(3, draws);
        Assert.Equal(3, engine.Entities.OfType<Item>().Count());
        Assert.False(target.MarkedToRemove);
        TickSandActor(target);
        Assert.True(target.MarkedToRemove);
        Assert.Equal(3, draws);
        Assert.False(target.Respawnable);
    }

    [Fact]
    public void X2SandMachineStopsTheStageOverlayOnTeardownAfterTheLastCommand()
    {
        var (machine, shot) = ReachSandMachine();
        var sand = PlaceOstrichOverlay(true);
        shot.NativeWeaponIndex = 4;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, 1L);
        TickSandActor(sand);
        TickSandActor(machine, 134);
        Assert.False(machine.MarkedToRemove);
        TickSandActor(sand);
        Assert.False(sand.MarkedToRemove);
        TickSandActor(machine);
        Assert.True(machine.MarkedToRemove);
        TickSandActor(sand);
        Assert.True(sand.MarkedToRemove);
        Assert.False(sand.KilledOnOffscreen);
    }

    [Fact]
    public void X2SandMachineRejectsForeignStagesGamesAndArguments()
    {
        engine.Content.RegisterModule(new X2EnemiesModule());
        Assert.False(engine.Content.TryCreate(OriginalGame.X1, 0x46, engine, 0, (128, 128), out _));
        Assert.False(engine.Content.TryCreate(OriginalGame.X2, 0x46, engine, 1, (128, 128), out _));
        engine.Content.TryCreate(OriginalGame.X2, 0x46, engine, 0, (128, 128), out var wrongStage);
        Assert.Null(wrongStage);
    }
}

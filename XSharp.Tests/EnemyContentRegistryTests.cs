using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public class EnemyContentRegistryTests
{
    [Fact]
    public void StageBankRegistrationIsTransactionalAndDoesNotPublishOtherResources()
    {
        var registry = new EnemyContentRegistry();
        const string path = "Objects/X2/StagPillar.bin";
        var assembly = GetType().Assembly;
        Assert.Throws<InvalidOperationException>(() => registry.RegisterModule(new Module("partial", staged =>
        {
            staged.RegisterObjectAssets(assembly);
            throw new InvalidOperationException();
        })));
        Assert.Null(registry.ObjectAssetSource(path));
        registry.RegisterModule(new Module("objects", staged => staged.RegisterObjectAssets(assembly)));
        var owner = registry.ObjectAssetSource(path);
        Assert.NotNull(owner);
        Assert.Same(owner, registry.ObjectAssetSource(@"objects\x2\stagpillar.bin"));
        Assert.Null(registry.ObjectAssetSource("Profiles/Tests/X2/buster-profile.json"));
        Assert.Throws<InvalidOperationException>(() => registry.RegisterModule(
            new Module("duplicate", staged => staged.RegisterObjectAssets(assembly))));
        Assert.Same(owner, registry.ObjectAssetSource(path));
    }

    private sealed class Module(string id, Action<EnemyContentRegistry> register) : IGameContentModule
    {
        public string Id => id;
        public void Register(EnemyContentRegistry registry)
        {
            register(registry);
        }
    }

    [Theory]
    [InlineData(PlayerEffectKind.WallKick)]
    [InlineData(PlayerEffectKind.DashSmoke)]
    [InlineData(PlayerEffectKind.DashSpark)]
    public void PlayerEffectFactoriesAreOptionalGameSpecificAndTransactional(PlayerEffectKind kind)
    {
        var registry = new EnemyContentRegistry();
        Assert.False(registry.TryCreatePlayerEffect(OriginalGame.X2, kind, null!, null!, out _));
        Assert.Throws<InvalidOperationException>(() => registry.RegisterModule(new Module("broken-effects", staged =>
        {
            staged.RegisterPlayerEffect(OriginalGame.X2, kind, (_, _) => null!);
            staged.RegisterPlayerEffect(OriginalGame.X2, kind, (_, _) => null!);
        })));
        Assert.DoesNotContain("broken-effects", registry.Modules);
        Assert.False(registry.TryCreatePlayerEffect(OriginalGame.X2, kind, null!, null!, out _));
        registry.RegisterModule(new Module("effects", staged => staged.RegisterPlayerEffect(OriginalGame.X2, kind, (_, _) => null!)));
        Assert.True(registry.TryCreatePlayerEffect(OriginalGame.X2, kind, null!, null!, out var effect));
        Assert.Null(effect); // Handled by a content controller; suppress the legacy emission.
        Assert.False(registry.TryCreatePlayerEffect(OriginalGame.X1, kind, null!, null!, out _));
        Assert.False(registry.TryCreatePlayerEffect(OriginalGame.X3, kind, null!, null!, out _));
        var other = new EnemyContentRegistry();
        var supplied = new TestPlayerEffect();
        other.RegisterPlayerEffect(OriginalGame.X1, kind, (_, _) => supplied);
        Assert.True(other.TryCreatePlayerEffect(OriginalGame.X1, kind, null!, null!, out effect));
        Assert.Same(supplied, effect);
        Assert.Throws<ArgumentNullException>(() => other.RegisterPlayerEffect(OriginalGame.X2, kind, null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => other.RegisterPlayerEffect((OriginalGame) 255, kind, (_, _) => supplied));
        Assert.Throws<ArgumentOutOfRangeException>(() => other.RegisterPlayerEffect(OriginalGame.X2, (PlayerEffectKind) 255, (_, _) => supplied));
    }

    [Fact]
    public void FailedModuleRegistrationRollsBackWeaponFactoriesAndGameControllers()
    {
        var registry = new EnemyContentRegistry();
        Assert.Throws<InvalidOperationException>(() => registry.RegisterModule(new Module("broken-weapons", staged =>
        {
            staged.RegisterPlayerWeapon(OriginalGame.X2, PlayerWeaponKind.Lemon, (_, _, _, _) => null!);
            staged.RegisterGameController(OriginalGame.X2, "native-player", _ => null!);
            staged.RegisterPlayerWeapon(OriginalGame.X2, PlayerWeaponKind.Lemon, (_, _, _, _) => null!);
        })));
        Assert.False(registry.TryCreatePlayerWeapon(OriginalGame.X2, PlayerWeaponKind.Lemon, null!, null!, default, false, out _));
        Assert.Empty(registry.CreateLevelControllers(OriginalGame.X2, 2, null!));
        registry.RegisterPlayerWeapon(OriginalGame.X2, PlayerWeaponKind.Lemon, (_, _, _, _) => null!);
        Assert.True(registry.TryCreatePlayerWeapon(OriginalGame.X2, PlayerWeaponKind.Lemon, null!, null!, default, false, out _));
        Assert.False(registry.TryCreatePlayerWeapon(OriginalGame.X1, PlayerWeaponKind.Lemon, null!, null!, default, false, out _));
    }

    [Fact]
    public void EngineAssemblyDoesNotReferenceAnyGameModule()
    {
        Assert.DoesNotContain(typeof(BaseEngine).Assembly.GetReferencedAssemblies(), assembly =>
            assembly.Name!.StartsWith("XSharp.Enemies.") || assembly.Name.StartsWith("XSharp.Bosses.") || assembly.Name.StartsWith("XSharp.Gameplay."));
        Assert.NotEqual(typeof(BaseEngine).Assembly, typeof(XSharp.Engine.Entities.Enemies.SineFaller).Assembly);
        Assert.Equal("XSharp.Enemies.X1", typeof(XSharp.Engine.Entities.Enemies.SineFaller).Assembly.GetName().Name);
    }

    [Fact]
    public void RegistryKeepsGameIdsIndependentAndReportsHandledSubtypes()
    {
        var registry = new EnemyContentRegistry();
        var calls = new List<(OriginalGame Game, ushort Subtype, Vector Origin)>();
        foreach (var game in Enum.GetValues<OriginalGame>())
            registry.Register(game, 0x10, (_, subtype, origin) => { calls.Add((game, subtype, origin)); return null!; });
        foreach (var game in Enum.GetValues<OriginalGame>())
            Assert.True(registry.TryCreate(game, 0x10, null!, 3, (4, 5), out _));
        Assert.Equal(3, calls.Count);
        Assert.Equal(new[] { OriginalGame.X1, OriginalGame.X2, OriginalGame.X3 }, calls.Select(call => call.Game));
        Assert.All(calls, call => { Assert.Equal(3, call.Subtype); Assert.Equal(new Vector(4, 5), call.Origin); });
        Assert.False(registry.TryCreate(OriginalGame.X1, 0x11, null!, 0, (0, 0), out _));
    }

    [Fact]
    public void FailedModuleRegistrationRollsBackAllItsEntries()
    {
        var registry = new EnemyContentRegistry();
        registry.Register(OriginalGame.X1, 2, (_, _, _) => null!);
        Assert.Throws<InvalidOperationException>(() => registry.RegisterModule(new Module("broken", staged =>
        {
            staged.Register(OriginalGame.X1, 1, (_, _, _) => null!);
            staged.Register(OriginalGame.X1, 2, (_, _, _) => null!);
        })));
        Assert.Empty(registry.Modules);
        Assert.False(registry.TryCreate(OriginalGame.X1, 1, null!, 0, (0, 0), out _));
        Assert.True(registry.TryCreate(OriginalGame.X1, 2, null!, 0, (0, 0), out _));
    }

    [Fact]
    public void DuplicateModuleIdsAndInvalidEventIdsAreRejected()
    {
        var registry = new EnemyContentRegistry();
        var module = new Module("x1", staged => staged.Register(OriginalGame.X1, 1, (_, _, _) => null!));
        registry.RegisterModule(module);
        Assert.Throws<InvalidOperationException>(() => registry.RegisterModule(module));
        Assert.Throws<ArgumentOutOfRangeException>(() => registry.Register(OriginalGame.X1, 0, (_, _, _) => null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => registry.Register(OriginalGame.X1, 256, (_, _, _) => null!));
        Assert.Single(registry.Modules);
    }

    [Fact]
    public void AllSixProjectsLoadIndependentlyWithoutCrossGameDependencies()
    {
        IGameContentModule[] modules = [new XSharp.Enemies.X1.X1EnemiesModule(), new XSharp.Enemies.X2.X2EnemiesModule(),
            new XSharp.Enemies.X3.X3EnemiesModule(), new XSharp.Bosses.X1.X1BossesModule(),
            new XSharp.Bosses.X2.X2BossesModule(), new XSharp.Bosses.X3.X3BossesModule()];
        var registry = new EnemyContentRegistry();
        foreach (var module in modules)
        {
            Assert.DoesNotContain(module.GetType().Assembly.GetReferencedAssemblies(), reference =>
                (reference.Name!.StartsWith("XSharp.Enemies.") && reference.Name != "XSharp.Enemies.Common") || reference.Name.StartsWith("XSharp.Bosses."));
            registry.RegisterModule(module);
        }
        Assert.Equal(6, registry.Modules.Count);
    }

    [Fact]
    public void SineFallerAssetBelongsToItsContentAssembly()
    {
        const string resource = "Assets.Sprites.Enemies.X1.Sine Faller.png";
        Assert.DoesNotContain(typeof(BaseEngine).Assembly.GetManifestResourceNames(), name => name.EndsWith(resource));
        Assert.Contains(typeof(XSharp.Engine.Entities.Enemies.SineFaller).Assembly.GetManifestResourceNames(), name => name.EndsWith(resource));
    }

    [Fact]
    public void BosspiderActorAssetAndLegacyAliasesBelongToOptionalBossModule()
    {
        var registry = new EnemyContentRegistry();
        Assert.False(registry.TryCreate(OriginalGame.X1, 0x63, null!, 0, (0, 0), out _));
        registry.RegisterModule(new XSharp.Bosses.X1.X1BossesModule());
        var actor = typeof(XSharp.Engine.Entities.Enemies.Bosses.Bosspider.Bosspider);
        Assert.Equal("XSharp.Bosses.X1", actor.Assembly.GetName().Name);
        Assert.Same(actor, registry.ResolveLegacyType("XSharp", actor.FullName!));
        const string resource = "Assets.Sprites.Enemies.Bosses.X1.Bosspider.png";
        Assert.DoesNotContain(typeof(BaseEngine).Assembly.GetManifestResourceNames(), name => name.EndsWith(resource));
        Assert.Contains(actor.Assembly.GetManifestResourceNames(), name => name.EndsWith(resource));
        Assert.False(registry.TryCreate(OriginalGame.X2, 0x63, null!, 0, (0, 0), out _));
    }

    [Fact]
    public void CompositeModuleRegistrationKeepsItsChildIdsAndRollsBackOnFailure()
    {
        var registry = new EnemyContentRegistry();
        var child = new Module("child", staged => staged.Register(OriginalGame.X2, 1, (_, _, _) => null!));
        registry.RegisterModule(new Module("parent", staged => staged.RegisterModule(child)));
        Assert.Contains("parent", registry.Modules);
        Assert.Contains("child", registry.Modules);
        Assert.Throws<InvalidOperationException>(() => registry.RegisterModule(child));
        Assert.Throws<InvalidOperationException>(() => registry.RegisterModule(new Module("broken", staged => staged.RegisterModule(child))));
        Assert.DoesNotContain("broken", registry.Modules);
    }

    [Fact]
    public void LevelControllersAreOptionalGameSpecificAndTransactional()
    {
        var registry = new EnemyContentRegistry();
        Assert.Empty(registry.CreateLevelControllers(OriginalGame.X2, 2, null!));
        registry.RegisterLevelController(OriginalGame.X2, 2, "existing", _ => new TestLevelController());
        Assert.Single(registry.CreateLevelControllers(OriginalGame.X2, 2, null!));
        Assert.Empty(registry.CreateLevelControllers(OriginalGame.X1, 2, null!));
        Assert.Empty(registry.CreateLevelControllers(OriginalGame.X2, 3, null!));
        Assert.Throws<InvalidOperationException>(() => registry.RegisterModule(new Module("broken-level", staged =>
        {
            staged.RegisterLevelController(OriginalGame.X2, 2, "new", _ => new TestLevelController());
            staged.RegisterLevelController(OriginalGame.X2, 2, "existing", _ => new TestLevelController());
        })));
        Assert.Single(registry.CreateLevelControllers(OriginalGame.X2, 2, null!));
        Assert.DoesNotContain("broken-level", registry.Modules);
    }

    private sealed class TestLevelController : Entity
    {
        protected override Box GetHitbox()
        {
            return Box.EMPTY_BOX;
        }
    }

    private sealed class TestPlayerEffect : XSharp.Engine.Entities.Effects.SpriteEffect
    {
    }

    [Fact]
    public void ScriverActorAssetAndLegacyAliasesBelongToOptionalX2Module()
    {
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new XSharp.Enemies.X2.X2EnemiesModule());
        var actor = typeof(XSharp.Engine.Entities.Enemies.Scriver);
        Assert.Equal("XSharp.Enemies.X2", actor.Assembly.GetName().Name);
        Assert.Same(actor, registry.ResolveLegacyType("XSharp", actor.FullName!));
        const string resource = "Assets.Sprites.Enemies.X2.scriver.png";
        Assert.DoesNotContain(typeof(BaseEngine).Assembly.GetManifestResourceNames(), name => name.EndsWith(resource));
        Assert.Contains(actor.Assembly.GetManifestResourceNames(), name => name.EndsWith(resource));
        Assert.False(registry.TryCreate(OriginalGame.X1, 0x09, null!, 0, (0, 0), out _));
        Assert.False(registry.TryCreate(OriginalGame.X2, 0x5B, null!, 0, (0, 0), out _));
    }

    [Fact]
    public void ExperimentalAclandaRegistrationRejectsUnsupportedEventSubtypes()
    {
        var registry = new EnemyContentRegistry();
        registry.RegisterModule(new XSharp.Enemies.X2.X2EnemiesModule { EnableAclanda = true });
        Assert.True(registry.TryCreate(OriginalGame.X2, 0x5B, null!, 1, (0, 0), out var result));
        Assert.Null(result);
    }
}

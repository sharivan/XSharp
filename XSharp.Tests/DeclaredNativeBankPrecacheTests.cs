using Moq;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void DeviceResetRecreatesAnAlreadyDeclaredDependencyBeforeTheParentUsesIt()
    {
        var type = typeof(XSharp.Engine.Entities.Enemies.BombBeen.BombBeen);
        var prepared = Get<HashSet<Type>>("preparedEntityAssets");
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        var action = actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        prepared.Add(type);

        // Simulate the first pass of RecallPrecacheActions. The level still
        // owns the declaration but the graphics backing it have been released.
        action.Reset();
        engine.PrecacheEntityAssets(type);
        Assert.True(action.Called);
        Assert.Contains(type, prepared);
    }

    [Theory]
    [InlineData(typeof(XSharp.Engine.Entities.Enemies.GunVolt.GunVolt), OriginalGame.X1)]
    [InlineData(typeof(BattonBoneG), OriginalGame.X2)]
    [InlineData(typeof(FixedGameEnemy), OriginalGame.X2)]
    public void DeclaredLegacyEnemyBanksArePreparedBeforeTheirFirstSpawnInADifferentGame(Type type, OriginalGame sourceGame)
    {
        WithHeadlessLevelPrecache(type, sourceGame);
    }

    [Fact]
    public void WeaponDependenciesRegisteredDuringPrecachePrepareTheirOwnAssetsBeforeGameplay()
    {
        var calls = new List<string>();
        engine.RegisterSpecialWeapon(new("primary", "Primary", 28, 1), _ => false, host =>
        {
            calls.Add("primary");
            host.RegisterSpecialWeapon(new("secondary", "Secondary", 28, 1), _ => false, nested =>
            {
                calls.Add("secondary");
                nested.RegisterSpecialWeapon(new("tertiary", "Tertiary", 28, 1), _ => false, last =>
                {
                    Assert.False(last.LevelAssetsPrecached);
                    calls.Add("tertiary");
                    last.PrecacheEntityAssets<FixedGameEnemy>();
                });
            });
        });
        WithHeadlessLevelPrecache(typeof(FixedGameEnemy), OriginalGame.X2, declareDirectly: false);
        Assert.Equal(new[] { "primary", "secondary", "tertiary" }, calls);
        Assert.Throws<InvalidOperationException>(() =>
            engine.RegisterSpecialWeapon(new("late", "Late", 28, 1), _ => false));
    }

    private void WithHeadlessLevelPrecache(Type type, OriginalGame sourceGame, bool declareDirectly = true)
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-declared-source-banks-" + Guid.NewGuid().ToString("N"));
        try
        {
            foreach (var game in Enum.GetValues<OriginalGame>())
            {
                string directory = Path.Combine(root, "Native", game.ToString(), "Sfx", "Common");
                Directory.CreateDirectory(directory);
                File.WriteAllText(Path.Combine(directory, "manifest.json"), "{\"schema\":3,\"entries\":[]}");
            }
            // No renderers, constructors, gameplay or decoders may run during this dependency pass.
            foreach (Type coreType in typeof(Entity).Assembly.GetTypes().Where(t => typeof(Entity).IsAssignableFrom(t) && !t.IsAbstract && !t.ContainsGenericParameters))
                Get<Dictionary<string, PrecacheAction>>("precacheActions")[coreType.AssemblyQualifiedName!] = new PrecacheAction(coreType) { Called = true };
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
            var waves = new Mock<WaveStreamFactory>(MockBehavior.Strict);
            typeof(BaseEngine).GetProperty("WaveStreamUtil")!.SetValue(engine, waves.Object);
            engine.SoundAssetsDirectory = root;
            Set("soundChannels", Enumerable.Repeat<SoundChannel>(null!, 8).ToList());
            var rom = new MMXCoreLoader();
            typeof(MMXCore).GetProperty("Type")!.SetValue(rom, (byte) 2);
            Set("mmx", rom);
            Assert.Equal(OriginalGame.X3, engine.CurrentGame);
            if (declareDirectly)
                engine.PrecacheEntityAssets(type);
            Assert.DoesNotContain(engine.Entities, entity => entity.GetType() == type);
            typeof(BaseEngine).GetMethod("CompleteLevelPrecache", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.Invoke(engine, null);
            Assert.True(engine.LevelAssetsPrecached);
            Assert.Contains(type, Get<HashSet<Type>>("preparedEntityAssets"));
            Assert.True(engine.HasNativeSoundAssets(sourceGame));
            Assert.True(engine.HasNativeSoundAssets(OriginalGame.X3));
            Directory.Delete(root, true);
            // A silent prepared bank is still declared: the first gameplay request cannot probe disk.
            Assert.False(engine.PlayNativeSound(sourceGame, 0x20, "later spawn", type.FullName!));
            waves.VerifyNoOtherCalls();
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [NativeSoundGame(OriginalGame.X2)]
    private sealed class FixedGameEnemy : Enemy
    {
        public FixedGameEnemy() => throw new InvalidOperationException("Precache must not construct a future actor.");
        protected override XSharp.Math.Fixed.Geometry.Box GetHitbox()
        {
            return XSharp.Math.Fixed.Geometry.Box.EMPTY_BOX;
        }
    }
}

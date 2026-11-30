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
    [Theory]
    [InlineData(typeof(XSharp.Engine.Entities.Enemies.GunVolt.GunVolt), OriginalGame.X1)]
    [InlineData(typeof(BattonBoneG), OriginalGame.X2)]
    [InlineData(typeof(FixedGameEnemy), OriginalGame.X2)]
    public void DeclaredLegacyEnemyBanksArePreparedBeforeTheirFirstSpawnInADifferentGame(Type type, OriginalGame sourceGame)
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
            engine.PrecacheEntityAssets(type);
            Assert.DoesNotContain(engine.Entities, entity => entity.GetType() == type);
            typeof(BaseEngine).GetMethod("CompleteLevelPrecache", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.Invoke(engine, null);
            Assert.True(engine.LevelAssetsPrecached);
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

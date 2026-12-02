using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Games;
using XSharp.Engine.Sound;

internal static class PersistentCollectiblesSmoke
{
    internal static int Run(BaseEngine engine)
    {
        void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
        }
        void Mute()
        {
            for (int i = 0; i < 8; i++)
                if (engine.GetSoundChannelByIndex(i) is NAudioSoundChannel sound)
                    sound.Muted = true;
        }
        void Frames(int count)
        {
            for (int i = 0; i < count; i++)
            {
                Mute();
                BaseEngine.RunSingleFrame();
            }
        }
        int Cached(string field) => ((System.Collections.ICollection) typeof(BaseEngine)
            .GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!).Count;
        string Identity(Item item)
        {
            var origin = (XSharp.Math.Fixed.Geometry.Vector) typeof(XSharp.Engine.Entities.Entity)
                .GetProperty("ProximitySpawnOrigin", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(item)!;
            return $"{engine.CurrentLevelDefinition.Id}/{(item is HeartTank ? PersistentItemKind.HeartTank : PersistentItemKind.SubTank)}/{origin.X.RawValue}/{origin.Y.RawValue}";
        }
        Mute();
        var items = engine.Entities.OfType<Item>().Where(i => i is HeartTank or SubTankItem).ToArray();
        Require(items.Any(i => i is HeartTank) && items.Any(i => i is SubTankItem), "Choose a level with a heart and a sub-tank.");
        var identities = items.Select(Identity).ToArray();
        int sheets = Cached("spriteSheets"), sounds = Cached("precachedSounds");
        foreach (var item in items)
        {
            engine.GameManager.TryCollect(item is HeartTank ? PersistentItemKind.HeartTank : PersistentItemKind.SubTank, Identity(item));
            if (item.Alive || item.Spawning)
                item.Kill();
        }
        Frames(2);
        foreach (var item in items)
        {
            item.Spawn(); // Forced/scripted activation must also reject collected rewards.
        }
        Frames(2);
        Require(items.All(i => !i.Alive && !i.Spawning), "A forced collected-item spawn became active.");
        Require(Cached("spriteSheets") == sheets && Cached("precachedSounds") == sounds, "Forced rejection loaded late assets.");
        engine.ReloadLevel();
        Frames(420);
        var reloaded = engine.Entities.OfType<Item>().Where(i => i is HeartTank or SubTankItem).ToArray();
        Require(reloaded.Length == items.Length, "Reload lost the authored item placements.");
        Require(reloaded.All(i => !i.Alive && !i.Spawning && !i.CanSpawnFromProximity()), "A collected item reappeared after level reload.");
        Require(identities.All(engine.GameManager.WasCollected), "Reload lost collection progress.");
        using var state = new MemoryStream();
        using (var writer = new BinaryWriter(state, System.Text.Encoding.UTF8, true))
            engine.Serialize(writer);
        state.Position = 0;
        engine.Deserialize(new BinaryReader(state));
        Frames(2);
        Require(engine.Entities.OfType<Item>().Where(i => i is HeartTank or SubTankItem).All(i => !i.Alive && !i.CanSpawnFromProximity()),
            "A collected item became available after full-state restore.");
        Require(engine.ROMPath == null, "Collectible persistence acquired a runtime ROM dependency.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            persistentCollectibles = true,
            items = items.Length,
            forcedSpawnRejected = true,
            levelReload = true,
            fullSaveRestore = true,
            noLateSpawnAssets = true,
            noRom = true,
            muted = true
        }));
        return 0;
    }
}

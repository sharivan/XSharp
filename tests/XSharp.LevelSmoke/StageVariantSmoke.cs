using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Levels;

// Exercise the real registration and startup order, including empty ammo.
// A dictionary populated by a fixture would hide an unregistered controller.
internal static class StageVariantSmoke
{
    internal static int Run(BaseEngine engine, string file)
    {
        var root = Path.GetDirectoryName(file)!;
        int[] Read(int stage, StageVariant choice, ushort checkpoint = 0)
        {
            string path = Path.Combine(root, $"{stage:00}.xlevel");
            engine.LoadLevel(LevelDefinition.FromFile(path, choice), checkpoint);
            return CaptureLayout();
        }

        int[] CaptureLayout()
        {
            var layout = engine.World.ForegroundLayout;
            var ids = new int[layout.MapRowCount * layout.MapColCount];
            for (int y = 0; y < layout.MapRowCount; y++)
                for (int x = 0; x < layout.MapColCount; x++)
                    ids[y * layout.MapColCount + x] = layout.GetMapFrom((x * 16, y * 16))?.ID ?? 0;
            return ids;
        }

        void RestoreAfter(Action changeSession)
        {
            using var snapshot = new MemoryStream();
            using (var writer = new BinaryWriter(snapshot, System.Text.Encoding.UTF8, true))
                engine.Serialize(writer);
            changeSession();
            snapshot.Position = 0;
            using var reader = new BinaryReader(snapshot);
            engine.Deserialize(reader);
        }

        foreach (var (stage, id, variant, count) in new[]
        {
            (3, BaseEngine.ParasiticBombWeaponId, StageVariant.HornetDefeated, 117),
            (2, "triad_thunder", StageVariant.CatfishDefeated, 154)
        })
        {
            var before = Read(stage, StageVariant.Automatic);
            if (!engine.TryUnlockWeapon(id) || !engine.TrySetWeaponEnergy(id, 0))
                throw new InvalidOperationException($"Could not acquire {id} and empty it.");
            var after = Read(stage, StageVariant.Automatic);
            int changed = before.Zip(after).Count(pair => pair.First != pair.Second);
            if (changed != count || !before.SequenceEqual(Read(stage, StageVariant.Original)) ||
                !after.SequenceEqual(Read(stage, variant)) || !after.SequenceEqual(Read(stage, StageVariant.Automatic, 1)) ||
                engine.GetWeaponEnergy(id) != 0 || !engine.UnlockedSpecialWeapons.Any(w => w.Id == id))
                throw new InvalidOperationException($"{id}: {changed} changed cells, variant reload or inventory mismatch.");
            Console.WriteLine($"Stage {stage}: {changed} substitutions, original, alternative and checkpoint verified.");
        }
        // One file supplies both Doppler II event streams. Change the actual
        // session outcome between loads, then override it in each direction.
        const string acid = BaseEngine.AcidBurstWeaponId;
        if (!engine.TryUnlockWeapon(acid) || !engine.TrySetWeaponEnergy(acid, 0))
            throw new InvalidOperationException("Failed to prepare the X3 inventory.");
        engine.GameManager.Context.VileDestroyed = true;
        var destroyed = Read(11, StageVariant.Automatic);
        if (engine.CurrentStage != 11) throw new InvalidOperationException("Expected Volt Kurageil.");
        var alive = Read(11, StageVariant.VileAlive);
        int replacements = destroyed.Zip(alive).Count(pair => pair.First != pair.Second);
        if (engine.CurrentStage != 14 || destroyed.Length != alive.Length || replacements != 3846)
            throw new InvalidOperationException($"Vile route loaded {engine.CurrentStage} with {replacements} changes.");
        engine.GameManager.Context.VileDestroyed = false;
        if (!alive.SequenceEqual(Read(11, StageVariant.Automatic)) || engine.CurrentStage != 14 ||
            !destroyed.SequenceEqual(Read(11, StageVariant.Original)) || engine.CurrentStage != 11 ||
            !alive.SequenceEqual(Read(11, StageVariant.Automatic)) || engine.CurrentStage != 14 ||
            engine.GameManager.Context.VileDestroyed != false || engine.GetWeaponEnergy(acid) != 0 ||
            !engine.UnlockedSpecialWeapons.Any(w => w.Id == acid))
            throw new InvalidOperationException("Doppler II override changed the automatic route or inventory.");
        // A file reference for Automatic names the shared package. Restore it
        // with the opposite route already active, including its checkpoint bank.
        foreach (bool vileDestroyed in new[] { false, true })
        {
            const ushort checkpoint = 2;
            engine.GameManager.Context.VileDestroyed = vileDestroyed;
            var savedLayout = Read(11, StageVariant.Automatic, checkpoint);
            CheckRoute(vileDestroyed, "before save");
            var savedResources = engine.CurrentResourceState;
            RestoreAfter(() =>
            {
                engine.GameManager.Context.VileDestroyed = !vileDestroyed;
                Read(11, StageVariant.Automatic, checkpoint);
                CheckRoute(!vileDestroyed, "before restore");
            });
            CheckRestored("after restore");
            engine.ReloadLevel();
            CheckRestored("after checkpoint reload");

            void CheckRoute(bool destroyedVile, string phase)
            {
                int stage = destroyedVile ? 11 : 14;
                int palette = destroyedVile ? 1 : 0;
                if (engine.GameManager.Context.VileDestroyed != destroyedVile ||
                    engine.CurrentStageVariant != StageVariant.Automatic ||
                    engine.CurrentStage != stage || engine.CurrentLevelPackage.Stage != stage ||
                    engine.CurrentCheckpoint?.Point != checkpoint || engine.CurrentResourceState.Palette != palette)
                    throw new InvalidOperationException($"Doppler II {phase} expected automatic stage {stage}, checkpoint {checkpoint}, palette {palette}. " +
                        $"Got {engine.CurrentStageVariant}, stage {engine.CurrentStage}, package {engine.CurrentLevelPackage.Stage}, " +
                        $"checkpoint {engine.CurrentCheckpoint?.Point}, resources {engine.CurrentResourceState}, Vile destroyed {engine.GameManager.Context.VileDestroyed}.");
            }

            void CheckRestored(string phase)
            {
                CheckRoute(vileDestroyed, phase);
                if (engine.CurrentResourceState != savedResources || !savedLayout.SequenceEqual(CaptureLayout()))
                    throw new InvalidOperationException($"Doppler II {phase} lost the saved resources or foreground layout.");
            }
        }
        Console.WriteLine($"Doppler II: {replacements} substitutions, both outcomes, overrides and automatic snapshot routes verified.");

        // Cell IDs alone cannot distinguish solid and lethal versions of the same lava maps.
        const string ice = BaseEngine.ShotgunIceWeaponId;
        var mammoth = LevelDefinition.FromFile(Path.Combine(root, "..", "X1", "04.xlevel"));
        SetIce(false);
        engine.LoadLevel(mammoth);
        var lavaMaps = new List<int>();
        for (int id = 0; engine.World.ForegroundLayout.GetMapByID(id) is { } map; id++)
            if (map.CollisionData == CollisionData.LAVA) lavaMaps.Add(id);
        var normal = (Layout: CaptureLayout(), Palette: engine.ForegroundPalette.Name);
        SetIce(true);
        engine.LoadLevel(mammoth);
        var frozen = (Layout: CaptureLayout(), Palette: engine.ForegroundPalette.Name);
        if (lavaMaps.Count == 0 || normal.Palette == frozen.Palette || normal.Layout.SequenceEqual(frozen.Layout))
            throw new InvalidOperationException("Expected distinct Flame Mammoth variants and at least one lava map.");

        foreach (bool pending in new[] { false, true })
        foreach (bool startFrozen in new[] { true, false })
        {
            SetIce(startFrozen);
            engine.LoadLevel(mammoth);
            // Grant or remove the weapon after loading. The existing map remains
            // in use until the next checkpoint reload follows the new inventory.
            bool savedIce = pending ? !startFrozen : startFrozen;
            if (pending) SetIce(savedIce);
            CheckMammoth(startFrozen, savedIce, "before save");
            RestoreAfter(() =>
            {
                SetIce(!startFrozen);
                engine.LoadLevel(mammoth);
                CheckMammoth(!startFrozen, !startFrozen, "before restore");
            });
            CheckMammoth(startFrozen, savedIce, "after restore");
            engine.ReloadLevel();
            CheckMammoth(savedIce, savedIce, "after checkpoint reload");
        }
        Console.WriteLine($"Flame Mammoth: {lavaMaps.Count} lava maps, both automatic routes and pending inventory changes verified.");
        return 0;

        void SetIce(bool owned)
        {
            var inventory = engine.GameManager.Context.WeaponEnergy;
            if (!owned) inventory.Remove(ice);
            else if ((!inventory.ContainsKey(ice) && !engine.TryUnlockWeapon(ice)) || !engine.TrySetWeaponEnergy(ice, 0))
                throw new InvalidOperationException("Could not acquire Shotgun Ice with empty ammo.");
        }

        void CheckMammoth(bool isFrozen, bool ownsIce, string phase)
        {
            var expected = isFrozen ? frozen : normal;
            var collision = isFrozen ? CollisionData.SOLID : CollisionData.LAVA;
            foreach (int id in lavaMaps)
            {
                var actual = engine.World.ForegroundLayout.GetMapByID(id)?.CollisionData;
                if (actual != collision)
                    throw new InvalidOperationException($"Flame Mammoth {phase} with Shotgun Ice owned={ownsIce} expected map {id} to be {collision}, got {actual}.");
            }
            if (engine.CurrentStage != 4 || engine.CurrentStageVariant != StageVariant.Automatic ||
                engine.GameManager.Context.WeaponEnergy.ContainsKey(ice) != ownsIce || engine.GetWeaponEnergy(ice) != 0 ||
                engine.Entities.OfType<XSharp.Enemies.X1.FlamePillar>().Count() != (isFrozen ? 0 : 8) ||
                engine.ForegroundPalette.Name != expected.Palette || !expected.Layout.SequenceEqual(CaptureLayout()))
                throw new InvalidOperationException($"Flame Mammoth {phase} lost its automatic variant, inventory, pillars, palette or layout (frozen={isFrozen}, owned={ownsIce}).");
        }
    }
}

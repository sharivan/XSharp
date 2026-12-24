using XSharp.Engine;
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
            var layout = engine.World.ForegroundLayout;
            var ids = new int[layout.MapRowCount * layout.MapColCount];
            for (int y = 0; y < layout.MapRowCount; y++)
                for (int x = 0; x < layout.MapColCount; x++)
                    ids[y * layout.MapColCount + x] = layout.GetMapFrom((x * 16, y * 16))?.ID ?? 0;
            return ids;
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
        Console.WriteLine($"Doppler II: {replacements} substitutions, both outcomes and overrides verified.");
        return 0;
    }
}

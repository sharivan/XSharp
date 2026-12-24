using XSharp.Engine;
using XSharp.Engine.Levels;

// Exercise the real registration and startup order, including empty ammo.
// A dictionary populated by a fixture would hide an unregistered controller.
internal static class StageVariantSmoke
{
    internal static int Run(BaseEngine engine, string file)
    {
        var root = Path.GetDirectoryName(file)!;
        foreach (var (stage, id, variant, count) in new[]
        {
            (3, BaseEngine.ParasiticBombWeaponId, StageVariant.HornetDefeated, 117),
            (2, "triad_thunder", StageVariant.CatfishDefeated, 154)
        })
        {
            string path = Path.Combine(root, $"{stage:00}.xlevel");
            int[] Read(StageVariant choice, ushort checkpoint = 0)
            {
                engine.LoadLevel(LevelDefinition.FromFile(path, choice), checkpoint);
                var layout = engine.World.ForegroundLayout;
                var ids = new int[layout.MapRowCount * layout.MapColCount];
                for (int y = 0; y < layout.MapRowCount; y++)
                    for (int x = 0; x < layout.MapColCount; x++)
                        ids[y * layout.MapColCount + x] = layout.GetMapFrom((x * 16, y * 16))?.ID ?? 0;
                return ids;
            }
            var before = Read(StageVariant.Automatic);
            if (!engine.TryUnlockWeapon(id) || !engine.TrySetWeaponEnergy(id, 0))
                throw new InvalidOperationException($"Could not acquire {id} and empty it.");
            var after = Read(StageVariant.Automatic);
            int changed = before.Zip(after).Count(pair => pair.First != pair.Second);
            if (changed != count || !before.SequenceEqual(Read(StageVariant.Original)) ||
                !after.SequenceEqual(Read(variant)) || !after.SequenceEqual(Read(StageVariant.Automatic, 1)) ||
                engine.GetWeaponEnergy(id) != 0 || !engine.UnlockedSpecialWeapons.Any(w => w.Id == id))
                throw new InvalidOperationException($"{id}: {changed} changed cells, variant reload or inventory mismatch.");
            Console.WriteLine($"Stage {stage}: {changed} substitutions, original, alternative and checkpoint verified.");
        }
        return 0;
    }
}

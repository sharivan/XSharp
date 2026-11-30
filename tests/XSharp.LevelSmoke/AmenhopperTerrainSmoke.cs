using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

internal static class AmenhopperTerrainSmoke
{
    internal static int Run(BaseEngine engine)
    {
        if (engine.CurrentGame != OriginalGame.X1 || engine.CurrentStage != 2)
            throw new InvalidOperationException("Amenhopper terrain smoke requires imported X1 stage2.");
        int probes = 0;
        var differences = new List<string>();
        foreach (string line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures/AmenhopperTerrain.csv")).Skip(1))
        {
            var values = line.Split(',').Select(int.Parse).ToArray();
            byte expected = (byte) values[5];
            // Layout coordinates include the engine's existing WORLD_OFFSET;
            // the native service itself uses untranslated integer tile space.
            byte actual = (byte) (engine.World.ForegroundLayout.GetMapFrom(new Vector(values[3], values[4]) + Consts.WORLD_OFFSET)?.CollisionData ?? 0);
            probes++;
            if (actual != expected && differences.Count < 10)
                differences.Add($"query{values[0]}/probe{values[2]} ({values[3]},{values[4]}): expected{expected:X2}, actual{actual:X2}");
        }
        if (differences.Count != 0)
            throw new InvalidOperationException("Imported collision data differs from native terrain probes: " + string.Join("; ", differences));
        if (probes != 2057)
            throw new InvalidOperationException("Incomplete Amenhopper terrain fixture.");
        Console.WriteLine("Amenhopper imported terrain: all2057 native side/head/floor samples match the ROM-free foreground collision map through the explicit layout coordinate translation.");
        return 0;
    }
}

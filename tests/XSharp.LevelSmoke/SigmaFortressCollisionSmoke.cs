using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Games;
using Keys = XSharp.Engine.Keys;

internal static class SigmaFortressCollisionSmoke
{
    internal static int Run(BaseEngine engine, Action<Keys> input, string? sourcePath, bool cycleLevels, bool forceCollections)
    {
        if (cycleLevels)
        {
            string path = sourcePath ?? throw new InvalidOperationException("Expected an imported level file.");
            string root = Path.GetDirectoryName(Path.GetDirectoryName(path))!;
            foreach (string level in new[] { "X1/08.xlevel", "X2/04.xlevel", "X3/01.xlevel", "X1/09.xlevel" })
            {
                Console.WriteLine(JsonSerializer.Serialize(new { loadingCollisionProbeLevel = level })); Console.Out.Flush();
                engine.LoadLevelPackage(Path.Combine(root, level)); input(Keys.NONE);
                for (int tick = 0; tick < 300; tick++) BaseEngine.RunSingleFrame();
            }
        }
        engine.Console.Enqueue("sv_cheats 1; sv_god 1"); engine.Console.Flush();
        engine.EquipArmor(ArmorParts.Legs, new(XSharp.Engine.Content.OriginalGame.X1));
        var player = engine.Player;
        double furthest = (double)player.Origin.X;
        for (int tick = 0; tick < 600; tick++)
        {
            // Keep source-stage proximity/resource transitions. No coordinate
            // teleport is used to reach the reported post-tortoise gap section.
            Keys keys = Keys.RIGHT | Keys.DASH;
            if (tick % 42 < 34) keys |= Keys.JUMP;
            Console.WriteLine(JsonSerializer.Serialize(new
            {
                sigmaCollisionFrame = tick, engine.FrameCounter,
                X = (double)player.Origin.X, Y = (double)player.Origin.Y,
                Vx = (double)player.Velocity.X, Vy = (double)player.Velocity.Y,
                player.GodMode, player.Invincible, player.NoClip,
                Entities = engine.Entities.Where(e => e.Alive && !e.MarkedToRemove)
                    .Select(e => new { Type = e.GetType().FullName, e.Index }).ToArray()
            }));
            Console.Out.Flush(); // Preserve the last entered frame on a fatal CLR failure.
            input(keys); BaseEngine.RunSingleFrame();
            if (forceCollections && tick % 16 == 0) GC.Collect(2, GCCollectionMode.Forced, blocking: true, compacting: true);
            furthest = System.Math.Max(furthest, (double)player.Origin.X);
            if (player.Dying)
                throw new InvalidOperationException($"Sigma collision route ended in ordinary player death at {player.Origin}; coverage X={furthest}.");
            if (furthest >= 1250)
            {
                input(Keys.NONE);
                for (int hold = 0; hold < 180; hold++) BaseEngine.RunSingleFrame();
                Console.WriteLine(JsonSerializer.Serialize(new { sigmaCollisionRoute = true, furthest,
                    cycleLevels, forceCollections, finalPlayerAlive = engine.Player.Alive,
                    finalX = (double)engine.Player.Origin.X, finalY = (double)engine.Player.Origin.Y,
                    god = player.GodMode, noClip = player.NoClip, muted = true,
                    scope = "Automated controller route past the early tortoises into the gap region; absence of a crash here does not establish the user's failure cause." }));
                return 0;
            }
        }
        throw new InvalidOperationException($"Sigma collision route did not reach the reported section; coverage X={furthest}.");
    }
}

using System.Runtime.CompilerServices;
using XSharp.Engine.Collision;
using XSharp.Engine.IO;

namespace XSharp.Tests;

internal static class X3BossTerrainFixture
{
    internal static Func<int, int, CollisionData> Arena(string stage, [CallerFilePath] string source = "")
    {
        using var stream = File.OpenRead(Path.Combine(Path.GetDirectoryName(source)!,
            "..", "XSharp.LevelSandbox", "Assets", "Levels", "X3", stage + ".xlevel"));
        return Read(stream);
    }

    internal static Func<int, int, CollisionData> Read(Stream stream)
    {
        var entries = LevelPackage.Read(stream).Entries;
        var layout = entries["layouts/layouts.json"][0].GetProperty("scenes");
        var scenes = entries["scenes/scenes.json"];
        var blocks = entries["blocks/blocks.json"];
        var maps = entries["tilemaps/ForegroundTilemap.json"].GetProperty("maps");
        return (x, y) =>
        {
            int scene = layout[y / 256][x / 256].GetInt32();
            int block = scenes[scene].GetProperty("blocks")[y / 32 % 8][x / 32 % 8].GetInt32();
            int map = blocks[block].GetProperty("maps")[y / 16 % 2][x / 16 % 2].GetInt32();
            return (CollisionData)maps[map].GetProperty("collision").GetByte();
        };
    }
}

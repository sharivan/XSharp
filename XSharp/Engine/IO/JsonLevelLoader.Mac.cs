using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;

namespace XSharp.Engine.IO;

internal sealed partial class JsonLevelLoader
{
    private Dictionary<LevelAtlas, LevelAtlas> macAtlases;

    internal bool HasMacCharacters(LevelResourceState current) =>
        graphics.ContainsKey(current with { BackgroundTile = 1 });

    // Early X3/00 exports omitted the intermediate character bank. If a
    // package supplies bank 1 itself, its prepared layers take precedence.
    private void PrepareMacCharacters(BaseEngine engine)
    {
        if (Game != Content.OriginalGame.X3 || Stage != 0 || !package.NativeControllersEnabled ||
            paletteWeapon != null || graphics.Count != 112 ||
            graphics.Keys.Any(state => state.BackgroundTile is not (0 or 2))) return;
        var level = (resourceRoot ?? package).Entries["level.json"];
        if (!level.TryGetProperty("id", out var id) || id.ValueKind != JsonValueKind.String || id.GetString() != "X3/00" ||
            !level.TryGetProperty("sourceSha1", out var sha) || sha.ValueKind != JsonValueKind.String ||
            !StagePaletteWriteMasks.IsSupported(Game, sha.GetString())) return;

        // Rebind new palettes after a reset without reopening asset packages.
        // Retain the images, including the empty result for a missing bank.
        var sources = graphics.Where(pair => pair.Key.BackgroundTile == 0).ToArray();
        if (sources.Length != 56 ||
            sources.Any(pair => !graphics.ContainsKey(pair.Key with { BackgroundTile = 2 }))) return;
        var groups = sources.Select(pair => pair.Value).Distinct().ToArray();
        macAtlases ??= ReadMacCharacters(engine, groups);
        if (macAtlases.Count == 0) return;
        var prepared = groups.ToDictionary(layers => layers, layers =>
            layers.Select(layer => layer with { Atlas = macAtlases[layer.Atlas] }).ToArray());
        foreach (var (state, layers) in sources)
            graphics.Add(state with { BackgroundTile = 1 }, prepared[layers]);
    }

    // A package tile may alias several native characters. Repaint only
    // affected map quadrants using the native words on both layers.
    // Reject edited atlases before publishing any additional state.
    private static Dictionary<LevelAtlas, LevelAtlas> ReadMacCharacters(BaseEngine engine, PreparedLayer[][] groups)
    {
        var transfer = AtlasTransfer.Read(engine, "Objects/X3/MacCharacters.bin", 344, 0x300, 6496, 1, sparse: true);
        if (transfer == null || groups.Any(layers => layers.Length != 2)) return [];
        transfer.Select(0);
        var result = new Dictionary<LevelAtlas, LevelAtlas>();
        foreach (var layer in groups.SelectMany(layers => layers))
        {
            var atlas = layer.Atlas;
            if (result.ContainsKey(atlas)) continue;
            if (atlas.MapCount != 1024 || atlas.MapOffsets.Count != 1 ||
                Convert.ToHexString(SHA256.HashData(atlas.Pixels)) !=
                    "B81C2F518D98D02EB426A2F5D47B1C25478547ED4C42FB34A0A96D7A47714339") return [];
            var replacement = new LevelAtlas(atlas);
            string name = layer.Name == "ForegroundLayout" ? "ForegroundTilemap" : "BackgroundTilemap";
            if (!transfer.Fill(atlas, name, replacement.Pixels)) return [];
            result.Add(atlas, replacement);
        }
        return result;
    }
}

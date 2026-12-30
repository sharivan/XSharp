using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace XSharp.Tools.Enemies;

public sealed record RuntimeArtRequest(string Name, string Packet, string Sheet, int[] Idle, int[] Move,
    int[] Attack, int[] Shot, int[] Hitbox, int TileBias = 0, int ContextLevel = -1, int ContextLoadSet = -1, int[]? TransparentTiles = null,
    int AssemblyId = -1, int GraphicsId = -1, int PaletteIndex = -1, int X1DynamicTileTable = -1,
    int X2DynamicTileTable = -1, int[]? X1PieceFrames = null, int X3DynamicTileTable = -1, bool X3StaticTransfers = false);

/// <summary>Exports reviewed assembly selections into host-independent embedded content.
/// This step intentionally does not infer an animation or translate recovered machine code.</summary>
public static class RuntimeArtExporter
{
    public static int Export(string packetRoot, string recipePath, string output, RomImage? rom = null)
    {
        var recipes = JsonSerializer.Deserialize<RuntimeArtRequest[]>(File.ReadAllText(recipePath))
            ?? throw new InvalidDataException("Missing runtime art recipes.");
        if (recipes.Select(r => r.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != recipes.Length)
            throw new InvalidDataException("Duplicate runtime actor name.");
        string root = Path.GetFullPath(packetRoot);
        var prepared = new List<(string Name, string Image, RgbaCanvas? Canvas, object Art)>();
        foreach (var r in recipes)
        {
            bool nativeX3 = r.X3DynamicTileTable >= 0 || r.X3StaticTransfers;
            int nativeLayouts = (r.X1DynamicTileTable >= 0 ? 1 : 0) + (r.X2DynamicTileTable >= 0 ? 1 : 0) +
                (r.X3DynamicTileTable >= 0 ? 1 : 0) + (r.X3StaticTransfers ? 1 : 0);
            if (nativeLayouts > 1)
                throw new InvalidDataException("Select one original tile layout.");
            if (nativeX3 && (r.TileBias != 0 || r.ContextLevel != -1 ||
                r.ContextLoadSet != -1 || r.TransparentTiles is { Length: > 0 }))
                throw new InvalidDataException("X3 sprite transfers resolve the original tile layout directly.");
            if (!Regex.IsMatch(r.Name, "^[A-Za-z_][A-Za-z0-9_]*$") ||
                !Regex.IsMatch(r.Sheet, "^sprites-[a-z0-9-]+$"))
                throw new InvalidDataException("Invalid runtime resource name.");
            string packet = Path.GetFullPath(Path.Combine(root, r.Packet));
            string relative = Path.GetRelativePath(root, packet);
            if (Path.IsPathRooted(relative) || relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar))
                throw new InvalidDataException("Packet escapes its root.");
            using var manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(packet, "manifest.json")));
            var m = manifest.RootElement;
            string metadata = Path.Combine(packet, r.Sheet + ".json"), image = Path.Combine(packet, r.Sheet + ".png");
            foreach (string file in new[] { metadata, image })
            {
                string expected = m.GetProperty("artifacts_sha256").GetProperty(Path.GetFileName(file)).GetString()!;
                if (!Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))).Equals(expected, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException($"Packet checksum mismatch: {r.Packet}/{Path.GetFileName(file)}");
            }
            using var doc = JsonDocument.Parse(File.ReadAllText(metadata));
            var rows = doc.RootElement.EnumerateArray().ToArray();
            RgbaCanvas? canvas = null;
            SheetFrame[]? composed = null;
            int resolvedLevel = -1, resolvedLoad = -1;
            Dictionary<int, int[]>? pieces = null;
            if (r.X1PieceFrames != null && (r.AssemblyId < 0 || rom?.Profile.Game != "x1"))
                throw new InvalidDataException("X1 piece geometry needs an X1 ROM and assembly ID.");
            if (r.TileBias != 0 || r.ContextLevel >= 0 || r.ContextLevel == -2 || r.TransparentTiles is { Length: > 0 } ||
                r.AssemblyId >= 0 || r.GraphicsId >= 0 || r.PaletteIndex >= 0 || nativeLayouts != 0)
            {
                if (rom == null || rom.Profile.Game != m.GetProperty("game").GetString() ||
                    !rom.Sha1.Equals(m.GetProperty("rom_sha1").GetString(), StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Contextual composition needs the packet's exact original ROM.");
                foreach (string file in new[] { "assembly.json", "tiles.4bpp" })
                    if (!Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(packet, file)))).Equals(
                        m.GetProperty("artifacts_sha256").GetProperty(file).GetString(), StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("Contextual source checksum mismatch.");
                var original = r.AssemblyId >= 0 ? SpriteExtractor.Frames(rom, r.AssemblyId).Frames.ToArray() :
                    JsonSerializer.Deserialize<SpriteFrame[]>(File.ReadAllText(Path.Combine(packet, "assembly.json")),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
                if (r.X1PieceFrames != null)
                {
                    // Keep the native anchors for piece submission at the viewport edges.
                    // The composed atlas continues to serve the usual single draw.
                    pieces = new();
                    foreach (int index in r.X1PieceFrames)
                    {
                        if ((uint)index >= original.Length || pieces.ContainsKey(index))
                            throw new InvalidDataException($"Invalid or repeated assembly frame {index}.");
                        pieces.Add(index, original[index].Parts.SelectMany(p => new[] { p.X, p.Y, p.Size }).ToArray());
                    }
                }
                var (tiles, level, load) = nativeLayouts != 0
                    ? (Array.Empty<byte[]>(), -1, -1) : ResolveTiles(rom, m, r, original, packet);
                resolvedLevel = level;
                resolvedLoad = load;
                bool gray = r.Sheet == "sprites-diagnostic-grayscale";
                int[][] rgba = r.PaletteIndex >= 0 ? OriginalPalette(rom, r.PaletteIndex) : gray ? Enumerable.Range(0, 16).Select(i => new[] { i * 16, i * 16, i * 16, i == 0 ? 0 : 255 }).ToArray() :
                    m.GetProperty("palettes").EnumerateArray().Single(p => p.GetProperty("index").GetInt32() == Convert.ToInt32(r.Sheet[8..], 16))
                        .GetProperty("colors_rgba").EnumerateArray().Select(c => c.EnumerateArray().Select(n => n.GetInt32()).ToArray()).ToArray();
                var colors = rgba.Select(c => new Rgba((byte) c[0], (byte) c[1], (byte) c[2], (byte) c[3])).ToArray();
                var x3Tiles = nativeX3 ? new X3DynamicSpriteTiles(rom,
                    r.GraphicsId >= 0 ? r.GraphicsId : m.GetProperty("graphics_id").GetInt32(),
                    r.X3StaticTransfers ? null : r.X3DynamicTileTable) : null;
                var result = r.X1DynamicTileTable >= 0
                    ? SpriteExtractor.ComposeSheet(original, frame => X1DynamicSpriteTiles.ForFrame(rom, r.X1DynamicTileTable, frame), colors)
                    : r.X2DynamicTileTable >= 0 ? SpriteExtractor.ComposeSheet(original, frame => X2DynamicSpriteTiles.ForFrame(rom,
                        r.GraphicsId >= 0 ? r.GraphicsId : m.GetProperty("graphics_id").GetInt32(), r.X2DynamicTileTable, frame), colors)
                    : x3Tiles != null ? SpriteExtractor.ComposeSheet(original, frame => x3Tiles.ForFrame(original[frame]), colors)
                    : SpriteExtractor.ComposeSheet(original, tiles, colors);
                canvas = result.Canvas;
                composed = result.Frames.ToArray();
            }
            foreach (var sequence in new[] { r.Idle, r.Move, r.Attack, r.Shot })
                foreach (int index in sequence)
                    if (index < 0 || index >= (composed?.Length ?? rows.Length) || composed == null && rows[index].GetProperty("missing_tiles").GetArrayLength() != 0)
                        throw new InvalidDataException($"Unresolved assembly frame: {r.Name}/{index}");
            if (r.Idle.Length == 0 || r.Move.Length == 0 || r.Attack.Length == 0 || r.Hitbox.Length != 4 ||
                r.Hitbox[0] >= r.Hitbox[2] || r.Hitbox[1] >= r.Hitbox[3])
                throw new InvalidDataException($"Invalid runtime sequences or collision box: {r.Name}");
            bool diagnostic = r.Sheet == "sprites-diagnostic-grayscale";
            var palette = r.PaletteIndex >= 0 ? OriginalPalette(rom!, r.PaletteIndex) : diagnostic
                ? Enumerable.Range(0, 16).Select(i => new[] { i * 16, i * 16, i * 16, i == 0 ? 0 : 255 }).ToArray()
                : m.GetProperty("palettes").EnumerateArray().Single(p => p.GetProperty("index").GetInt32() == Convert.ToInt32(r.Sheet[8..], 16))
                    .GetProperty("colors_rgba").EnumerateArray().Select(c => c.EnumerateArray().Select(n => n.GetInt32()).ToArray()).ToArray();
            var frames = Enumerable.Range(0, composed?.Length ?? rows.Length).Select(i => new
            {
                Left = composed?[i].Left ?? rows[i].GetProperty("left").GetInt32(),
                Top = composed?[i].Top ?? rows[i].GetProperty("top").GetInt32(),
                Width = composed?[i].Width ?? rows[i].GetProperty("width").GetInt32(),
                Height = composed?[i].Height ?? rows[i].GetProperty("height").GetInt32(),
                OriginX = composed?[i].Origin[0] ?? rows[i].GetProperty("origin")[0].GetInt32(),
                OriginY = composed?[i].Origin[1] ?? rows[i].GetProperty("origin")[1].GetInt32()
            }).ToArray();
            var art = new
            {
                Game = m.GetProperty("game").GetString(),
                EventId = m.GetProperty("event_id").GetInt32(),
                RomSha1 = m.GetProperty("rom_sha1").GetString(),
                SourcePacket = r.Packet,
                r.TileBias,
                r.ContextLevel,
                r.ContextLoadSet,
                r.TransparentTiles,
                r.AssemblyId,
                r.GraphicsId,
                r.PaletteIndex,
                r.X1DynamicTileTable,
                r.X2DynamicTileTable,
                ResolvedContextLevel = resolvedLevel,
                ResolvedContextLoadSet = resolvedLoad,
                Fidelity = diagnostic ? "Original geometry; diagnostic palette; approximate animation" : "Original geometry and palette; approximate animation" + (r.TransparentTiles is { Length: > 0 } ? "; explicitly transparent unloaded tile padding" : ""),
                Diagnostics = m.GetProperty("diagnostics").EnumerateArray().Select(d => d.GetString()).ToArray(),
                Palette = palette,
                Frames = frames,
                r.Idle,
                r.Move,
                r.Attack,
                r.Shot,
                r.Hitbox
            };
            if (pieces == null && !nativeX3)
                prepared.Add((r.Name, image, canvas, art));
            else
            {
                var document = JsonSerializer.SerializeToNode(art)!.AsObject();
                if (pieces != null)
                    document["X1Pieces"] = JsonSerializer.SerializeToNode(pieces);
                if (r.X3DynamicTileTable >= 0)
                    document["X3DynamicTileTable"] = r.X3DynamicTileTable;
                if (r.X3StaticTransfers)
                    document["X3StaticTransfers"] = true;
                prepared.Add((r.Name, image, canvas, document));
            }
        }
        Directory.CreateDirectory(output);
        foreach (var item in prepared)
        {
            if (item.Canvas is { } rendered)
                PngWriter.Write(Path.Combine(output, item.Name + ".png"), rendered.Width, rendered.Height, rendered.Pixels);
            else
                File.Copy(item.Image, Path.Combine(output, item.Name + ".png"), true);
            File.WriteAllText(Path.Combine(output, item.Name + ".json"), JsonSerializer.Serialize(item.Art, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        }
        return prepared.Count;
    }
    private static (byte[][] Tiles, int Level, int Load) ResolveTiles(RomImage rom, JsonElement manifest,
        RuntimeArtRequest request, SpriteFrame[] frames, string packet)
    {
        int main = request.GraphicsId >= 0 ? request.GraphicsId : manifest.GetProperty("graphics_id").GetInt32();
        var contexts = request.ContextLevel != -1 ? SpriteExtractor.ResourceContexts(rom) : new Dictionary<int, List<ResourceContext>>();
        var all = contexts.Values.SelectMany(c => c).ToArray();
        var candidates = request.ContextLevel == -2 ? all.Where(c => c.GraphicsId == main)
            .Select(c => (c.Level, c.LoadSet)).Distinct().ToArray() : new[] { (request.ContextLevel, request.ContextLoadSet) };
        int[] selected = request.Idle.Concat(request.Move).Concat(request.Attack).Concat(request.Shot).ToArray();
        if (selected.Any(i => i < 0 || i >= frames.Length))
            throw new InvalidDataException("Missing original assembly frame.");
        var decoded = new Dictionary<int, byte[][]>();
        foreach (var (level, load) in candidates)
        {
            var tiles = Enumerable.Range(0, 512).Select(_ => new byte[64]).ToArray();
            var available = new bool[512];
            void Add(byte[][] chunk, int offset)
            {
                for (int i = 0; i < chunk.Length; i++)
                    if (offset + i is >= 0 and < 512)
                    {
                        tiles[offset + i] = chunk[i];
                        available[offset + i] = true;
                    }
            }
            if (level >= 0)
            {
                var records = all.Where(c => c.Level == level && c.LoadSet == load).OrderBy(c => c.RecordAddress).ToArray();
                var target = records.FirstOrDefault(c => c.GraphicsId == main);
                if (target == null)
                    continue;
                foreach (var c in records)
                {
                    if (!decoded.TryGetValue(c.GraphicsId, out var rawTiles))
                    {
                        int address = rom.Profile.Graphics + c.GraphicsId * 5;
                        int size = rom.Number(address + (rom.Profile.Game == "x1" ? 0 : 5), 2);
                        var raw = GraphicsDecoder.Decompress(rom.RawBytes, rom.Offset(rom.Number(address + 2, 3)), size, rom.Profile.Game).Bytes;
                        decoded[c.GraphicsId] = rawTiles = GraphicsDecoder.Tiles4Bpp(raw[..(raw.Length / 32 * 32)]);
                    }
                    Add(rawTiles, (c.VramWord - target.VramWord) / 16 + request.TileBias);
                }
            }
            else
            {
                int descriptor = rom.Profile.Graphics + main * 5;
                byte[] raw = request.GraphicsId >= 0 ? GraphicsDecoder.Decompress(rom.RawBytes,
                    rom.Offset(rom.Number(descriptor + 2, 3)), rom.Number(descriptor + (rom.Profile.Game == "x1" ? 0 : 5), 2), rom.Profile.Game).Bytes :
                    File.ReadAllBytes(Path.Combine(packet, "tiles.4bpp"));
                Add(GraphicsDecoder.Tiles4Bpp(raw[..(raw.Length / 32 * 32)]), request.TileBias);
            }
            foreach (int tile in request.TransparentTiles ?? [])
            {
                if (tile is < 0 or >= 512)
                    throw new InvalidDataException("Invalid explicitly transparent tile.");
                if (!available[tile])
                {
                    tiles[tile] = new byte[64];
                    available[tile] = true;
                }
            }
            bool complete = selected.All(i => frames[i].Parts.All(p => Enumerable.Range(0, p.Size / 8).All(y =>
                Enumerable.Range(0, p.Size / 8).All(x => p.Tile + x + y * 16 is >= 0 and < 512 && available[p.Tile + x + y * 16]))));
            if (complete)
                return (tiles, level, load);
        }
        throw new InvalidDataException($"No complete original tile context for {request.Name}.");
    }

    private static int[][] OriginalPalette(RomImage rom, int index)
    {
        byte[] bytes = SpriteExtractor.ReadPalette(rom, index).Raw;
        return Enumerable.Range(0, 16).Select(i =>
        {
            int color = bytes[i * 2] | bytes[i * 2 + 1] << 8;
            return new[] { (color & 31) * 8, ((color >> 5) & 31) * 8, ((color >> 10) & 31) * 8, i == 0 ? 0 : 255 };
        }).ToArray();
    }

}

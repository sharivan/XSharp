using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace XSharp.Tools.Enemies;

public sealed record RuntimeArtRequest(string Name, string Packet, string Sheet, int[] Idle, int[] Move,
    int[] Attack, int[] Shot, int[] Hitbox);

/// <summary>Exports reviewed assembly selections into host-independent embedded content.
/// This step intentionally does not infer an animation or translate recovered machine code.</summary>
public static class RuntimeArtExporter
{
    public static int Export(string packetRoot, string recipePath, string output)
    {
        var recipes = JsonSerializer.Deserialize<RuntimeArtRequest[]>(File.ReadAllText(recipePath))
            ?? throw new InvalidDataException("Missing runtime art recipes.");
        if (recipes.Select(r => r.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != recipes.Length)
            throw new InvalidDataException("Duplicate runtime actor name.");
        string root = Path.GetFullPath(packetRoot);
        var prepared = new List<(string Name, string Image, object Art)>();
        foreach (var r in recipes)
        {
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
            foreach (var sequence in new[] { r.Idle, r.Move, r.Attack, r.Shot })
                foreach (int index in sequence)
                    if (index < 0 || index >= rows.Length || rows[index].GetProperty("missing_tiles").GetArrayLength() != 0)
                        throw new InvalidDataException($"Unresolved assembly frame: {r.Name}/{index}");
            if (r.Idle.Length == 0 || r.Move.Length == 0 || r.Attack.Length == 0 || r.Hitbox.Length != 4 ||
                r.Hitbox[0] >= r.Hitbox[2] || r.Hitbox[1] >= r.Hitbox[3])
                throw new InvalidDataException($"Invalid runtime sequences or collision box: {r.Name}");
            bool diagnostic = r.Sheet == "sprites-diagnostic-grayscale";
            var palette = diagnostic
                ? Enumerable.Range(0, 16).Select(i => new[] { i * 16, i * 16, i * 16, i == 0 ? 0 : 255 }).ToArray()
                : m.GetProperty("palettes").EnumerateArray().Single(p => p.GetProperty("index").GetInt32() == Convert.ToInt32(r.Sheet[8..], 16))
                    .GetProperty("colors_rgba").EnumerateArray().Select(c => c.EnumerateArray().Select(n => n.GetInt32()).ToArray()).ToArray();
            var frames = rows.Select(f => new
            {
                Left = f.GetProperty("left").GetInt32(), Top = f.GetProperty("top").GetInt32(),
                Width = f.GetProperty("width").GetInt32(), Height = f.GetProperty("height").GetInt32(),
                OriginX = f.GetProperty("origin")[0].GetInt32(), OriginY = f.GetProperty("origin")[1].GetInt32()
            }).ToArray();
            prepared.Add((r.Name, image, new
            {
                Game = m.GetProperty("game").GetString(), EventId = m.GetProperty("event_id").GetInt32(),
                RomSha1 = m.GetProperty("rom_sha1").GetString(), SourcePacket = r.Packet,
                Fidelity = diagnostic ? "Original geometry; diagnostic palette; approximate animation" : "Original geometry and palette; approximate animation",
                Diagnostics = m.GetProperty("diagnostics").EnumerateArray().Select(d => d.GetString()).ToArray(),
                Palette = palette, Frames = frames, r.Idle, r.Move, r.Attack, r.Shot, r.Hitbox
            }));
        }
        Directory.CreateDirectory(output);
        foreach (var item in prepared)
        {
            File.Copy(item.Image, Path.Combine(output, item.Name + ".png"), true);
            File.WriteAllText(Path.Combine(output, item.Name + ".json"), JsonSerializer.Serialize(item.Art, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        }
        return prepared.Count;
    }
}

using System.Security.Cryptography;
using System.Text.Json;
using XSharp.MegaEDX;

if (args.Length != 2)
{
    Console.Error.WriteLine("Usage: EnemyPort.Validation <local-ROM> <game-packet-directory>");
    return 2;
}

try
{
    byte[] input = File.ReadAllBytes(args[0]);
    byte[] rom = input[(input.Length % 0x8000 == 512 ? 512 : 0)..];
    int graphics = 0, instructions = 0, palettes = 0;
    foreach (string file in Directory.EnumerateFiles(args[1], "manifest.json", SearchOption.AllDirectories))
    {
        using var document = JsonDocument.Parse(File.ReadAllText(file));
        var record = document.RootElement;
        Require(record.GetProperty("rom_sha1").GetString() == Convert.ToHexString(SHA1.HashData(rom)), "ROM hash mismatch.");
        string directory = Path.GetDirectoryName(file)!;
        if (record.TryGetProperty("graphics_file_offset", out var offset))
        {
            int size = record.GetProperty("graphics_uncompressed_bytes").GetInt32();
            byte[] expected = new byte[size];
            int consumed = CompressionCore.GFXRLE(rom, 0, expected, 0, offset.GetInt32(), size, record.GetProperty("game").GetString() == "x1" ? 0 : 1);
            Require(expected.SequenceEqual(File.ReadAllBytes(Path.Combine(directory, "tiles.4bpp"))), $"MegaED X decompression differs in {file}.");
            // The original LZ helper may read an unused trailing control byte at an exact 8-token boundary.
            int extracted = record.GetProperty("graphics_compressed_bytes").GetInt32();
            Require(consumed == extracted || consumed == extracted + 1, "Compressed stream accounting differs.");
            graphics++;
        }
        if (record.TryGetProperty("palettes", out var variants))
            foreach (var palette in variants.EnumerateArray())
            {
                if (palette.GetProperty("diagnostic").GetBoolean())
                    continue;
                int address = palette.GetProperty("address").GetInt32();
                int position = ((address & 0x7F0000) >> 1) | (address & 0x7FFF);
                int index = palette.GetProperty("index").GetInt32();
                Require(rom.AsSpan(position, 32).SequenceEqual(File.ReadAllBytes(Path.Combine(directory, $"palette-{index:x4}.bgr555"))), "Palette bytes differ from ROM.");
                palettes++;
            }
        string logic = Path.Combine(directory, "logic.json");
        if (File.Exists(logic))
        {
            using var graph = JsonDocument.Parse(File.ReadAllText(logic));
            foreach (var instruction in graph.RootElement.GetProperty("instructions").EnumerateArray())
            {
                byte[] bytes = Convert.FromHexString(instruction.GetProperty("bytes").GetString()!.Replace(" ", ""));
                int position = instruction.GetProperty("file_offset").GetInt32();
                Require(rom.AsSpan(position, bytes.Length).SequenceEqual(bytes), "Assembly bytes differ from ROM.");
                instructions++;
            }
        }
        foreach (var artifact in record.GetProperty("artifacts_sha256").EnumerateObject())
            Require(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(directory, artifact.Name)))) == artifact.Value.GetString(), "Artifact checksum mismatch.");
    }
    Require(graphics > 0 && instructions > 0, "No extracted graphics or code were validated.");
    Console.WriteLine($"PASS {graphics} graphics streams against MegaED X, {palettes} palettes, {instructions} decoded byte spans and all artifact hashes.");
    return 0;
}
catch (Exception error) { Console.Error.WriteLine(error); return 1; }

static void Require(bool valid, string message)
{
    if (!valid)
        throw new InvalidDataException(message);
}

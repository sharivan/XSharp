using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Graphics.Snes;
using XSharp.Tools.Enemies;

if (args.Length is < 3 or > 8) throw new ArgumentException("Use PauseMenuExtractor <base capture directory> <matching ROM> <output.xmenu> [armor capture directory] [weapon preview capture directory] [X2 Zero-part capture directory or -] [restore workload capture directory] [Escape workload capture directory].");
string root = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[2]);
if (!output.EndsWith(".xmenu", StringComparison.OrdinalIgnoreCase) ||
    output.Equals(Path.GetFullPath(args[1]), StringComparison.OrdinalIgnoreCase))
    throw new ArgumentException("Choose a distinct .xmenu output; source ROMs are read-only.");
var rom = RomImage.Load(args[1]);
using var capture = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "manifest.json")));
string game = capture.RootElement.GetProperty("game").GetString()!;
if (capture.RootElement.GetProperty("romSha1").GetString() != rom.Sha1) throw new InvalidDataException("Capture/ROM mismatch.");
byte[] Read(string label, string domain)
{
    string file = $"{label}-{domain}.bin";
    byte[] bytes = File.ReadAllBytes(Path.Combine(root, file));
    if (capture.RootElement.GetProperty("files").GetProperty(file).GetString() != Convert.ToHexString(SHA256.HashData(bytes)))
        throw new InvalidDataException($"Capture checksum mismatch: {file}.");
    return bytes;
}
byte[] wram = Read("opened", "WRAM"), dma = Read("opened", "DMA");
if (game == "X2" && (wram[0x1FD1] != 16 || wram[0x1EE2] != 0 ||
    Enumerable.Range(0, 10).Any(i => (wram[0x1FBB + i * 2] & 64) != 0) ||
    Enumerable.Range(0, 4).Any(i => (wram[0x1FB6 + i] & 128) != 0)))
    throw new InvalidDataException("The X2 base must have initial HP capacity, buster cursor and empty weapon/reserve inventory.");
if (game == "X1" && (wram[0x1F9A] != 16 || wram[0x1ED2] != 0 ||
    Enumerable.Range(0, 8).Any(i => (wram[0x1F88 + i * 2] & 64) != 0) ||
    Enumerable.Range(0, 4).Any(i => (wram[0x1F83 + i] & 128) != 0)))
    throw new InvalidDataException("The X1 base must have initial HP capacity, buster cursor and empty weapon/reserve inventory.");
if (game == "X3" && (wram[0x1FD2] != 16 || wram[0x1EE2] != 0 || wram[0x1F11] != 4 ||
    wram[0x1FD7] != 0 || Enumerable.Range(0, 10).Any(i => (wram[0x1FBC + i * 2] & 64) != 0) ||
    Enumerable.Range(0, 4).Any(i => (wram[0x1FB7 + i] & 128) != 0)))
    throw new InvalidDataException("The X3 base requires initial HP, empty inventory and the native unavailable-Zero presentation.");
if ((dma[112] & 0x47) != 1 || dma[113] != 0x26) throw new InvalidDataException("Expected native direct window HDMA.");
int address = dma[114] | dma[115] << 8 | dma[116] << 16;
byte[] hdma = (address >> 16) switch
{
    0x7E or 0x7F => wram.AsSpan(address - 0x7E0000, 1024).ToArray(),
    0 when (address & 65535) < 8192 => wram.AsSpan(address & 8191, 1024).ToArray(),
    _ => rom.Read(address, 1024)
};
var files = new SortedDictionary<string, byte[]>(StringComparer.Ordinal)
{
    ["vram.bin"] = Read("opened", "VRAM"),
    ["cgram.bin"] = Read("opened", "CGRAM"),
    ["oam.bin"] = Read("opened", "OAM"),
    ["window.bin"] = SnesHdmaTable.Decode(hdma, 2)
};
for (int mask = 0; mask < 16; mask++)
    if (File.Exists(Path.Combine(root, $"armor-{mask}-OAM.bin")))
        files[$"armor-{mask}.oam"] = Read($"armor-{mask}", "OAM");
if (args.Length >= 4)
{
    string armorRoot = Path.GetFullPath(args[3]);
    using var armorCapture = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(armorRoot, "manifest.json")));
    if (armorCapture.RootElement.GetProperty("romSha1").GetString() != rom.Sha1)
        throw new InvalidDataException("Armor capture/ROM mismatch.");
    if (!File.ReadAllBytes(Path.Combine(armorRoot, "opened-CGRAM.bin")).SequenceEqual(files["cgram.bin"]))
        throw new InvalidDataException("Armor palette differs from the base menu.");
    for (int mask = 0; mask < 16; mask++)
    {
        string file = $"armor-{mask}-OAM.bin";
        byte[] bytes = File.ReadAllBytes(Path.Combine(armorRoot, file));
        if (armorCapture.RootElement.GetProperty("files").GetProperty(file).GetString() != Convert.ToHexString(SHA256.HashData(bytes)))
            throw new InvalidDataException($"Armor capture checksum mismatch: {file}.");
        files[$"armor-{mask}.oam"] = bytes;
    }
}
if (args.Length >= 5)
{
    string previewRoot = Path.GetFullPath(args[4]);
    using var previewCapture = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(previewRoot, "manifest.json")));
    if (previewCapture.RootElement.GetProperty("romSha1").GetString() != rom.Sha1)
        throw new InvalidDataException("Weapon preview capture/ROM mismatch.");
    int lastPreview = game switch
    {
        "X1" => 8,
        "X3" => 9,
        _ => 10
    };
    for (int cursor = 0; cursor <= lastPreview; cursor++)
    {
        string file = $"preview-{cursor}-CGRAM.bin";
        byte[] bytes = File.ReadAllBytes(Path.Combine(previewRoot, file));
        byte[] memory = File.ReadAllBytes(Path.Combine(previewRoot, $"preview-{cursor}-WRAM.bin"));
        if (previewCapture.RootElement.GetProperty("files").GetProperty(file).GetString() != Convert.ToHexString(SHA256.HashData(bytes)) ||
            previewCapture.RootElement.GetProperty("files").GetProperty($"preview-{cursor}-WRAM.bin").GetString() != Convert.ToHexString(SHA256.HashData(memory)) ||
            memory[game == "X1" ? 0x1ED2 : 0x1EE2] != cursor * (game == "X1" ? 1 : 2))
            throw new InvalidDataException($"Weapon preview checksum or cursor mismatch: {file}.");
        files[$"preview-{cursor}.cgram"] = bytes;
    }
}
if (game == "X2")
{
    string partsRoot = args.Length >= 6 ? Path.GetFullPath(args[5]) : root;
    if (!File.Exists(Path.Combine(partsRoot, "zero-parts-0-0-0-OAM.bin")))
        throw new InvalidDataException("X2 extraction requires the native Zero-part captures (sixth argument).");
    using var partsCapture = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(partsRoot, "manifest.json")));
    if (partsCapture.RootElement.GetProperty("romSha1").GetString() != rom.Sha1)
        throw new InvalidDataException("Zero-part capture/ROM mismatch.");
    byte[] ReadPart(int mask, string domain)
    {
        string file = $"zero-parts-0-0-{mask}-{domain}.bin";
        byte[] data = File.ReadAllBytes(Path.Combine(partsRoot, file));
        if (partsCapture.RootElement.GetProperty("files").GetProperty(file).GetString() != Convert.ToHexString(SHA256.HashData(data)))
            throw new InvalidDataException($"Zero-part capture checksum mismatch: {file}.");
        return data;
    }
    for (int mask = 0; mask < 8; mask++)
    {
        byte[] memory = ReadPart(mask, "WRAM");
        int capturedMask = Enumerable.Range(0, 3).Sum(part => (memory[0x1FD6 + part] & 128) != 0 ? 1 << part : 0);
        if (capturedMask != mask || (memory[0x1FD0] & 15) != 0 || memory[0x1EE2] != 0 ||
            Enumerable.Range(0, 8).All(slot => (memory[0x1FBB + slot * 2] & 64) != 0))
            throw new InvalidDataException("Zero-part capture has an incompatible avatar, cursor or story gate.");
        // Parts and X use the second OBJ name region. No stage VRAM or palette
        // replacement is needed: native menu initialization already loads these graphics.
        if (!ReadPart(mask, "CGRAM").SequenceEqual(files["cgram.bin"]) ||
            !ReadPart(mask, "VRAM").AsSpan(0xE000, 0x2000).SequenceEqual(files["vram.bin"].AsSpan(0xE000, 0x2000)))
            throw new InvalidDataException("Zero-part graphics differ from the native menu's precached palette/OBJ tiles.");
        files[$"zero-parts-{mask}.oam"] = ReadPart(mask, "OAM");
    }
}
else if (args.Length == 6)
    throw new ArgumentException("Zero-part projections apply only to X2.");
var scene = new SnesMenuScene
{
    ScrollY = game == "X2" ? 7 : 1,
    ObjectBase = game switch { "X1" => 0x4000, "X2" => 0x8000, "X3" => 0xC000, _ => throw new InvalidDataException("Unknown game.") },
    ObjectNameOffset = game switch { "X1" => 0x8000, "X2" => 0x6000, _ => 0x2000 },
    SubtractBackground = (wram[0xCA] & 2) != 0,
    SubtractForeground = (wram[0xCA] & 1) != 0,
    SubtractOutsideWindow = (wram[0xC9] & 0x30) == 0x20,
    FixedRed = wram[0xCB] & 31,
    FixedGreen = wram[0xCC] & 31,
    FixedBlue = wram[0xCD] & 31
};
var tables = new Dictionary<string, byte[]>(StringComparer.Ordinal);
if (game == "X1")
{
    tables["bar-positions"] = rom.Read(0x86A0F3, 18);
    tables["icon-tiles"] = rom.Read(0x86A10D, 9);
    tables["tank-positions"] = rom.Read(0x86A105, 8);
    byte[] positions = new byte[18];
    for (int index = 0; index < 9; index++)
    {
        int pointer = rom.Number(0x86A116 + index * 2) | rom.Number(0x86A117 + index * 2) << 8;
        byte[] command = rom.Read(0x860000 | pointer, 5);
        positions[index * 2] = command[0];
        positions[index * 2 + 1] = command[1];
        tables[$"label-patch-{index}"] = rom.Read(0x860000 | command[2] | command[3] << 8, command[4]);
    }
    tables["label-positions"] = positions;
    for (int cursor = 0; cursor < 14; cursor++)
    {
        int pointer = rom.Number(0x86A03F + cursor * 2) | rom.Number(0x86A040 + cursor * 2) << 8;
        tables[$"window-{cursor}"] = rom.Read(0x860000 | pointer, 32);
    }
}
if (game == "X2")
{
    // Indexed operands in $00:C838..CA78 use DB=$06. The code bank is $00.
    tables["bar-positions"] = rom.Read(0x069C86, 22);
    tables["label-positions"] = rom.Read(0x069CB4, 24);
    tables["icon-positions"] = rom.Read(0x069C9C, 24);
    tables["icon-tiles"] = rom.Read(0x069CCC, 24);
    tables["tank-positions"] = rom.Read(0x069C7E, 8);
    tables["reserve-label-positions"] = rom.Read(0x069D5E, 6);
    byte[] reserveLabel = rom.Read(0x069D64, 16);
    int reserveEnd = Array.IndexOf(reserveLabel, (byte) 0);
    if (reserveEnd < 0)
        throw new InvalidDataException("Unterminated reserve label.");
    tables["reserve-label"] = reserveLabel[..reserveEnd];
    for (int index = 0; index < 12; index++)
    {
        int pointer = rom.Number(0x069CE2 + index * 2) | rom.Number(0x069CE3 + index * 2) << 8;
        byte[] label = rom.Read(0x060000 | pointer, 32);
        int end = Array.IndexOf(label, (byte) 0);
        if (end < 0)
            throw new InvalidDataException("Unterminated original menu label.");
        tables[$"label-{index}"] = label[..end];
    }
    for (int cursor = 0; cursor < 16; cursor++)
    {
        int pointer = rom.Number(0x069BAB + cursor * 2) | rom.Number(0x069BAC + cursor * 2) << 8;
        tables[$"window-{cursor}"] = rom.Read(0x060000 | pointer, 14);
    }
}
if (game == "X3")
{
    // $00:D113..D5B8 reads DB=$06, not its code bank.
    tables["bar-positions"] = rom.Read(0x069FAA, 22);
    tables["label-positions"] = rom.Read(0x069FD8, 24);
    tables["icon-positions"] = rom.Read(0x069FC0, 24);
    tables["icon-tiles"] = rom.Read(0x069FF0, 24);
    tables["tank-positions"] = rom.Read(0x069FA2, 8);
    tables["ride-armor-positions"] = rom.Read(0x069F9A, 8);
    tables["ride-armor-tiles"] = rom.Read(0x06A008, 8);
    tables["cursor-row-indices"] = rom.Read(0x069F65, 11);
    for (int index = 0; index < 12; index++)
    {
        int pointer = rom.Number(0x06A010 + index * 2, 2);
        byte[] label = rom.Read(0x060000 | pointer, 32);
        int end = Array.IndexOf(label, (byte) 0);
        if (end < 0)
            throw new InvalidDataException("Unterminated X3 menu label.");
        tables[$"label-{index}"] = label[..end];
    }
    tables["reserve-label-position"] = rom.Read(0x06A07D, 2);
    tables["reserve-label"] = rom.Read(0x06A07F, 5);
}
SnesMenuRestoreTiming[] restoreTimings = [];
if (args.Length >= 7)
{
    string workloadRoot = Path.GetFullPath(args[6]);
    using var workloadCapture = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(workloadRoot, "manifest.json")));
    if (workloadCapture.RootElement.GetProperty("romSha1").GetString() != rom.Sha1 ||
        workloadCapture.RootElement.GetProperty("game").GetString() != game)
        throw new InvalidDataException("Restore workload ROM/game mismatch.");
    string[] lines = File.ReadAllLines(Path.Combine(workloadRoot, "restore-contexts.csv"));
    if (workloadCapture.RootElement.GetProperty("traces").GetProperty("restore-contexts.csv").GetString() !=
        Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(workloadRoot, "restore-contexts.csv")))))
        throw new InvalidDataException("Restore workload checksum mismatch.");
    if (lines.Length is < 3 or > 8193 || lines[0] != "stage,objectTile,backgroundTile,repeat,restoredAt,fadeInFirst")
        throw new InvalidDataException("Invalid restore workload capture.");
    var groups = lines.Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();
    if (groups.Any(row => row.Length != 6 || row[3] is not (1 or 2) || row[5] != row[4] + 1))
        throw new InvalidDataException("Invalid restore workload row.");
    restoreTimings = groups.GroupBy(row => (row[0], row[1], row[2])).Select(group =>
    {
        var rows = group.ToArray();
        if (rows.Length != 2 || rows.Select(row => row[3]).Distinct().Count() != 2 || rows[0][4] != rows[1][4])
            throw new InvalidDataException("Restore workload repetitions disagree.");
        return new SnesMenuRestoreTiming(group.Key.Item1, group.Key.Item2, group.Key.Item3, rows[0][4]);
    }).OrderBy(row => row.Stage).ThenBy(row => row.ObjectTile).ThenBy(row => row.BackgroundTile).ToArray();
}
if (args.Length >= 8)
{
    string exitRoot = Path.GetFullPath(args[7]);
    using var exitCapture = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(exitRoot, "manifest.json")));
    string csv = Path.Combine(exitRoot, "exit-restore-contexts.csv");
    if (exitCapture.RootElement.GetProperty("romSha1").GetString() != rom.Sha1 || exitCapture.RootElement.GetProperty("game").GetString() != game ||
        exitCapture.RootElement.GetProperty("traces").GetProperty("exit-restore-contexts.csv").GetString() != Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(csv))))
        throw new InvalidDataException("Escape workload ROM/game or checksum mismatch.");
    string[] lines = File.ReadAllLines(csv);
    if (lines.Length is < 3 or > 8193 || lines[0] != "stage,objectTile,backgroundTile,repeat,loadInputAt,readyAt")
        throw new InvalidDataException("Invalid Escape workload capture.");
    var rows = lines.Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();
    if (rows.Any(row => row.Length != 6 || row[3] is not (1 or 2)))
        throw new InvalidDataException("Invalid Escape workload row.");
    foreach (var group in rows.GroupBy(row => (row[0], row[1], row[2])))
    {
        var pair = group.ToArray();
        if (pair.Length != 2 || pair.Select(row => row[3]).Distinct().Count() != 2 || pair[0][4] != pair[1][4] || pair[0][5] != pair[1][5])
            throw new InvalidDataException("Escape workload repetitions disagree.");
        int index = Array.FindIndex(restoreTimings, timing => (timing.Stage, timing.ObjectTile, timing.BackgroundTile) == group.Key);
        if (index < 0)
            throw new InvalidDataException("Escape workload has no matching normal restore context.");
        restoreTimings[index] = restoreTimings[index] with
        {
            ExitLoadInputAt = pair[0][4],
            ExitReadyAt = pair[0][5]
        };
    }
}
var manifest = new SnesMenuManifest
{
    Game = game,
    RomSha1 = rom.Sha1,
    Scene = scene,
    Tables = tables,
    RestoreTimings = restoreTimings,
    Files = files.ToDictionary(pair => pair.Key, pair => Convert.ToHexString(SHA256.HashData(pair.Value)))
};
Directory.CreateDirectory(Path.GetDirectoryName(output)!);
// Build in memory before replacing an existing regenerable asset.
using var packed = new MemoryStream();
using (var archive = new ZipArchive(packed, ZipArchiveMode.Create, true))
{
    void Write(string name, byte[] data)
    {
        var entry = archive.CreateEntry(name, CompressionLevel.Optimal);
        entry.LastWriteTime = new(1980, 1, 1, 0, 0, 0, TimeSpan.Zero);
        using var stream = entry.Open();
        stream.Write(data);
    }
    Write("manifest.json", JsonSerializer.SerializeToUtf8Bytes(manifest, new JsonSerializerOptions { WriteIndented = true }));
    foreach (var (name, data) in files)
        Write(name, data);
}
packed.Position = 0;
_ = SnesMenuPackage.Load(packed);
File.WriteAllBytes(output, packed.ToArray());
Console.WriteLine($"{game}: {files.Count} graphics entries, {tables.Count} source tables, {packed.Length} bytes: {output}");

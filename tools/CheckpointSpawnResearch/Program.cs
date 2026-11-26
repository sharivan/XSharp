using System.Security.Cryptography;
using System.Text.Json;
using XSharp.MegaEDX;

if (args.Length != 2)
{
    Console.Error.WriteLine("CheckpointSpawnResearch <X1-USA.sfc> <fixture.json>");
    return 2;
}
const string expectedSha1 = "449A00631208FBCC8D58209E66D0D488674B7FB1";
byte[] payload = File.ReadAllBytes(args[0]);
if (payload.Length % 0x8000 == 512) payload = payload[512..];
string sha1 = Convert.ToHexString(SHA1.HashData(payload));
if (sha1 != expectedSha1) throw new InvalidDataException("The reviewed X1 USA ROM revision is required.");
using var core = new CollisionProbe();
core.LoadNewRom(new MemoryStream(payload)); core.CheckROM();
var records = new List<object>();
foreach (ushort level in new ushort[] { 0, 6, 7 })
{
    core.SetLevel(level, 0); core.LoadLevel();
    records.Add(core.Record(level));
}
File.WriteAllText(args[1], JsonSerializer.Serialize(new {
    rom_sha1 = sha1,
    source = "MMXCore.LoadLevel: original checkpoint bytes, sceneLayout -> mapping -> pCollisions; USA ROM; no render/audio/emulator dependency",
    stages = records
}, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine("Extracted the reviewed Intro/Mandrill/Kuwanger checkpoint and collision fixtures.");
return 0;

sealed class CollisionProbe : MMXCore
{
    public object Record(int level)
    {
        var spawn = CharacterPos;
        var cells = new List<int[]>();
        int baseY = spawn.Y / 256 * 256;
        for (int y = baseY; y < baseY + 256; y += 16)
        for (int x = 0; x < 256; x += 16)
        {
            int scene = sceneLayout[(y / 256) * levelWidth + x / 256];
            int map = mapping[scene * 256 + (y % 256 / 16) * 16 + x % 256 / 16];
            int collision = rom[pCollisions + map];
            if (collision != 0) cells.Add([x, y - baseY, collision]);
        }
        uint pointer = GetCheckPointPointer(0);
        byte[] bytes = rom.AsSpan((int)pointer, 29).ToArray();
        return new { level, checkpoint = 0, spawn = new[] { spawn.X, spawn.Y - baseY }, y_offset = baseY,
            delay = TeleportCollisionDelay, checkpoint_address = Pc2snes(pointer).ToString("X6"),
            checkpoint_bytes = Convert.ToHexString(bytes), checkpoint_sha256 = Convert.ToHexString(SHA256.HashData(bytes)), cells };
    }
}

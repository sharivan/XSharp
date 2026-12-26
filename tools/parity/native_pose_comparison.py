"""Compare the X2 request model and the extractor's handling of wrapped pose offsets."""
from native_stream_comparison import run_managed


SOURCES = (
    "XSharpShared/Serialization/SerializableAttribute.cs",
    "XSharp.Gameplay.X2/X2PlayerGraphicsData.cs",
    "XSharp.Gameplay.X2/X2SpriteGraphicsControl.cs",
    "EnemyExtractor/X1DynamicSpriteTiles.cs",
    "EnemyExtractor/X3DynamicSpriteTiles.cs",
)

PROGRAM = r"""
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Tools.Enemies;

using var doc = JsonDocument.Parse(Console.OpenStandardInput());
foreach (var job in doc.RootElement.EnumerateArray()) {
    string game = job.GetProperty("game").GetString()!;
    if (game == "X2") {
        byte[] bank = new byte[0x8000];
        foreach (var part in job.GetProperty("control").EnumerateArray()) {
            int offset = part.GetProperty("offset").GetInt32();
            Convert.FromHexString(part.GetProperty("hex").GetString()!).CopyTo(bank, offset);
        }
        foreach (var request in job.GetProperty("requests").EnumerateArray()) {
            var values = request.EnumerateArray().Select(v => v.GetInt32()).ToArray();
            var (table, pose, page, source) = ((ushort)values[0], (byte)values[1],
                                              (byte)values[2], (ushort)values[3]);
            var worker = new X2SpriteGraphicsControl();
            worker.Reset(pose);
            byte flags = (byte)(pose | 128);
            var skipped = worker.Step(flags, false, page, table, source, bank);
            if (skipped.FrameFlags != flags || skipped.Transfers.Count != 0)
                throw new InvalidDataException("Repeat changed queued data");
            var eventData = worker.Step(flags, true, page, table, source, bank);
            if (eventData.FrameFlags != pose || worker.CachedFrame != pose)
                throw new InvalidDataException("Pose flag mismatch");
            if (table == 0x9609) {
                var compiled = worker.Step(flags, true, page, table, source, X2PlayerGraphicsData.Bank05);
                if (!compiled.Transfers.SequenceEqual(eventData.Transfers))
                    throw new InvalidDataException("Compiled player descriptors changed");
            }
            var queue = eventData.Transfers.Select(v => new[] {
                v.VramIncrement, v.DestinationWord, v.ByteCount, v.SourceAddress & 65535,
                v.SourceAddress >> 16 }).ToArray();
            Console.WriteLine(JsonSerializer.Serialize(new {game, table, pose, page, source, queue}));
        }
        continue;
    }
    // Inject a single relative word. Stop immediately after the pointer addition.
    foreach (var request in job.GetProperty("wrapped").EnumerateArray()) {
        var values = request.EnumerateArray().Select(v => v.GetInt32()).ToArray();
        var (table, pose, delta) = (values[0], values[1], values[2]);
        var rom = new RomImage(game.ToLowerInvariant(), table+pose*2, delta);
        int attempted;
        try {
            if (game == "X1")
                X1DynamicSpriteTiles.ForFrame(rom, table, pose, pose);
            else
                new X3DynamicSpriteTiles(rom, 0, table).ForFrame(new SpriteFrame(pose));
            throw new InvalidOperationException("Reader did not reach the pointer");
        }
        catch (FirstListRead read) { attempted = read.Location; }
        catch (InvalidDataException ex) when (ex.Message == "X3 pose table left its bank.") {
            attempted = -1;
        }
        Console.WriteLine(JsonSerializer.Serialize(new {game, table, pose, attempted}));
    }
}

// Dependency doubles. The X1 and X3 checks exercise only the original list-address expressions.
namespace XSharp.Tools.Enemies {
    public sealed class FirstListRead(int address) : Exception {
        public int Location => address;
    }
    public sealed record Profile(string Game, int Graphics);
    public sealed class RomImage(string game, int slot, int delta) {
        public Profile Profile {get;} = new(game, 0);
        public byte[] RawBytes => [];
        public int Offset(int addr) => 0;
        public int Number(int addr, int size = 1) {
            if (addr == slot && size == 2) return delta;
            if (addr == 2 || addr == 5) return 0;
            if (size == 1) throw new FirstListRead(addr);
            throw new InvalidOperationException("Unexpected address");
        }
        public byte[] Read(int addr, int size) => throw new NotSupportedException();
    }
    public sealed record Part(int Flags, int Size, int Tile);
    public sealed record SpriteFrame(int Index) {
        public int Address => 0;
        public Part[] Parts => [];
    }
    public sealed record Upload(int Address, int SourceOffset, int ByteCount, int DestinationWord);
    public static class X3StageSpriteUploads {
        public static Upload[] Read(RomImage rom, int id, int bias) => [];
    }
    public static class GraphicsDecoder {
        public static (byte[] Bytes, int Consumed) Decompress(byte[] data, int start, int size, string g)
            => ([], 0);
        public static byte[][] Tiles4Bpp(byte[] data) => throw new NotSupportedException();
    }
}
"""


def compare(images, reports):
    from native_pose_programs import PROFILES, asm, expected, snes, word
    result, jobs = [], {}
    for game, data in reports.items():
        image = images[game]
        job = jobs[game] = dict(game=game)
        if game == "X2":
            job["control"] = [dict(offset=start & 0x7FFF, hex=asm.read(image, start, end-start).hex())
                              for start, end in PROFILES[game].regions]
            requests = job["requests"] = []
            for t in data["tables"]:
                table = snes(t["address"]) & 65535
                for i, key in enumerate(t["targets"]):
                    for page, source in [(0, 0), (255, 0xFE34)]:
                        requests.append([table, i, page, source])
                        queue = [list(row) for row in expected(data["lists"][key], page, source)]
                        result.append(dict(game=game, table=table, pose=i, page=page,
                                           source=source, queue=queue))
            continue
        jobs[game]["wrapped"] = requests = []
        for row in data["wrapped"]:
            table = snes(row["table"])
            i = int(row["pose"], 16)
            delta = word(image, table+i*2)
            requests.append([table, i, delta])
            result.append(dict(game=game, table=table, pose=i, attempted=table+delta if game == "X1" else -1))
    if run_managed(jobs, SOURCES, PROGRAM) != result:
        raise ValueError("Managed pose comparison changed. Recheck bank wrapping and request tuple order.")

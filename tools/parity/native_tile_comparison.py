"""Compare CPU queue projections with the checkout's dynamic tile snapshot reader."""
from hashlib import sha256
import re
from struct import unpack

import annotated_routines as asm
from native_resource_streams import probe as load_resource
from native_stream_comparison import run_managed
import native_tile_programs as tiles


PROGRAM = r"""
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.MegaEDX;

using var input = JsonDocument.Parse(Console.OpenStandardInput());
foreach (var entry in input.RootElement.EnumerateArray()) {
    string game = entry.GetProperty("game").GetString()!;
    byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_"+game)!);
    if (Convert.ToHexString(SHA1.HashData(image)).ToLowerInvariant() != entry.GetProperty("romSha1").GetString())
        throw new InvalidDataException("Wrong ROM revision");
    using var stream = new MemoryStream(image, false);
    using var reader = new BinaryReader(stream);
    var core = new Reader(image, stream, reader, (byte)(game[1]-'1'));
    foreach (var stage in entry.GetProperty("stages").EnumerateArray()) {
        int n = stage.GetProperty("selectors").GetArrayLength();
        core.Level = Convert.ToUInt16(stage.GetProperty("stage").GetString(), 16);
        for (int i = 0; i < n; i++) {
            string digest = core.Compare((byte)i, n);
            Console.WriteLine(JsonSerializer.Serialize(new {game, stage = core.Level, selector = i, digest}));
        }
    }
}

class Reader(byte[] rom, MemoryStream ms, BinaryReader reader, byte Type) {
    private static bool hirom = false;
    public ushort Level;
    private int TileLoad;
    private uint numDecs, tileDecPos, tileDecStart, tileDecEnd;
    private ushort tileDecDest, tileDecSize;
    private byte[] vram = new byte[0x10000];

    public string Compare(byte selector, int count) {
        var snapshot = ReadTileSnapshot(selector);
        Array.Clear(vram);
        TileLoad = selector;
        LoadTiles();
        if (!snapshot.SequenceEqual(vram) || count != numDecs)
            throw new InvalidDataException("Dynamic tile selector count or snapshot mismatch");
        return Convert.ToHexString(SHA256.HashData(snapshot)).ToLowerInvariant();
    }
    /* methods */
}
"""


def section(source, start, finish):
    if source.count(start) != 1 or source.count(finish) != 1:
        raise ValueError(f"Review method boundaries near {start}")
    a, b = source.index(start), source.index(finish)
    if b <= a:
        raise ValueError("Reversed method boundaries")
    return source[a:b]


def program():
    root = asm.ROOT/"MegaEDXCore/MegaEDX"
    core = (root/"MMXCore.cs").read_text(encoding="utf-8-sig")
    reader = (root/"MegaEDCore.cs").read_text(encoding="utf-8-sig")
    snes = (root/"SNESCore.cs").read_text(encoding="utf-8-sig")
    pieces = [
        section(reader, "protected ushort ReadWord(uint address)", "protected static ushort ReadWord(byte[]"),
        section(reader, "protected uint ReadDWord(uint address)", "protected string ReadASCIIString(int"),
        section(snes, "public static uint Snes2pc(uint snesAddress)", "public static uint Pc2snes(int"),
        section(core, "private void LoadX3StagedTiles(", "internal enum ESort"),
    ]
    for field in ("p_gfxpos", "p_gfxobj"):
        declaration, = re.findall(r"internal static readonly uint\[\] "+field+r" = [^;]+;", core)
        pieces.append(declaration)
    return PROGRAM.replace("/* methods */", "\n".join(pieces))


def apply(image, snapshot, groups, raw, staging):
    """Use the same 64 KiB rotation as MMXCore, with no display or DMA device."""
    mode, target, n, low, bank = unpack("<BHHHB", raw)
    pos = (2*target-0x2000) & 65535
    if mode != 128 or n == 0 or pos+n > len(snapshot):
        raise ValueError("Unexpected queue row")
    if bank == 127:
        payload = staging[low:low+n]
    else:
        payload = asm.read(image, bank << 16 | low, n)
    if len(payload) != n:
        raise ValueError("Missing staged data")
    snapshot[pos:pos+n] = payload
    groups.update(range(pos, pos+n))


def projections(game, image, d):
    """Apply earlier selectors to the same blank buffer only for the editor checkpoint comparison."""
    aliases = {(int(b["stage"], 16), int(b["selector"], 16)): b for b in d["staged"]}
    for stage, tab in enumerate(d["stages"]):
        snapshot = bytearray(65536)
        previous = set()
        for i in range(len(tab["selectors"])):
            _, rows = tiles.probe(image, d, stage, i)
            staging = b""
            if binding := aliases.get((stage, i)):
                match, = binding["candidates"]
                cpu, _ = load_resource(game, image, int(match["resource"], 16))
                length = d["commands"][binding["record"]]["bytes"]
                staging = bytes(cpu.byte(0x7F0000+j) for j in range(length))
            written = set()
            for raw in rows:
                apply(image, snapshot, written, raw, staging)
            yield dict(game=game, stage=stage, selector=i, digest=sha256(snapshot).hexdigest()), len(previous-written)
            previous |= written


def compare(images, data):
    observed = run_managed(data, ["MegaEDXCore/MegaEDX/CompressionCore.cs"], program())
    expected = []
    for game, report in data.items():
        for row, inherited in projections(game, images[game], report):
            expected.append(row)
            stage, index = row["stage"], row["selector"]
            listing = report["stages"][stage]
            if inherited != listing["inheritedBytes"][index]:
                raise ValueError("Earlier selection footprint disagrees with the native rows")
    if expected != observed:
        raise ValueError("Tile transfers disagree with the checkpoint reader")
    print(f"Matched {len(expected)} dynamic tile snapshots and cache loads.")

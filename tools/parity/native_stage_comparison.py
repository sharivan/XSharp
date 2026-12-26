"""Compare configured worker extents and LoadGFXs, without exporting data or executing a scene."""
from hashlib import sha256
import re

import annotated_routines as asm
import native_resource_streams as streams
from native_tile_comparison import section
from native_stream_comparison import run_managed


PROGRAM = r"""
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.MegaEDX;

using var doc = JsonDocument.Parse(Console.OpenStandardInput());
foreach (var d in doc.RootElement.EnumerateArray()) {
    string game = d.GetProperty("game").GetString()!;
    var rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_"+game)!);
    if (Convert.ToHexString(SHA1.HashData(rom)).ToLowerInvariant() != d.GetProperty("romSha1").GetString())
        throw new InvalidDataException("Unknown revision");
    using var ms = new MemoryStream(rom, false);
    using var binary = new BinaryReader(ms);
    var c = new Loader(rom, ms, binary, (byte)(game[1]-'1'));
    foreach (var job in d.GetProperty("stages").EnumerateArray()) {
        int stage = Convert.ToInt32(job.GetProperty("stage").GetString(), 16);
        int output = job.GetProperty("outputBytes").GetInt32();
        c.Measure(game, stage, output);
    }
}

class Loader(byte[] rom, MemoryStream ms, BinaryReader reader, byte Type) {
    private static bool hirom = false;
    private ushort Level, tileCmpSize, tileCmpDest, tileCmpRealSize;
    private uint tileCmpPos, pGfx, pGfxObj, pGfxPal, pSpriteAssembly;
    private readonly uint[] pSpriteOffset = new uint[4];
    private readonly byte[] vram = new byte[65536];

    public void Measure(string game, int stage, int produced) {
        Level = (ushort)stage;
        Array.Clear(vram);
        LoadGFXs();
        byte[] first = (byte[])vram.Clone();
        Array.Fill(vram, (byte)255);
        LoadGFXs();
        int start = tileCmpDest;
        int written = 0;
        for (int n=0; n<65536; n++) {
            if (vram[n] == first[n]) {
                if (start + written != n) throw new InvalidDataException("Non-contiguous editor writes");
                written++;
            }
        }
        string digest = Convert.ToHexString(SHA256.HashData(vram.AsSpan(start, Math.Min(written,produced))))
            .ToLowerInvariant();
        Console.WriteLine(JsonSerializer.Serialize(new {game, stage, compressed=(int)tileCmpPos,
            request=(int)tileCmpSize, start, written, consumed=(int)tileCmpRealSize, digest}));
    }
    /* methods */
}
"""


def program():
    root = asm.ROOT/"MegaEDXCore/MegaEDX"
    core = (root/"MMXCore.cs").read_text(encoding="utf-8-sig")
    io = (root/"MegaEDCore.cs").read_text(encoding="utf-8-sig")
    snes = (root/"SNESCore.cs").read_text(encoding="utf-8-sig")
    pieces = [
        section(io, "protected ushort ReadWord(uint address)", "protected static ushort ReadWord(byte[]"),
        section(io, "protected uint ReadDWord(uint address)", "protected string ReadASCIIString(int"),
        section(snes, "public static uint Snes2pc(int snesAddress)", "public static uint Pc2snes(int"),
        section(snes, "protected ushort SReadByte(int address)", "protected uint SReadDWord(uint address)") +
        snes[snes.index("protected uint SReadDWord(uint address)"):].split("}", 1)[0]+"}",
        section(core, "public void LoadGFXs()", "private class TileSortComparator"),
    ]
    for field in ("p_gfxpos", "p_gfxobj", "p_gfxpal", "p_gfxcfg", "p_spriteAssembly", "p_spriteOffset", "p_objOffset"):
        declaration, = re.findall(r"internal static readonly uint\[\] "+field+r" = [^;]+;", core)
        pieces.append(declaration)
    return PROGRAM.replace("/* methods */", "\n".join(pieces))


def compare(images, reports):
    rows = run_managed(reports, ["MegaEDXCore/MegaEDX/CompressionCore.cs"], program())
    result = []
    for response in rows:
        game, stage = response["game"], response["stage"]
        rec = reports[game]["stages"][stage]
        worker, _ = streams.probe(game, images[game], int(rec["resource"], 16))
        size = min(rec["outputBytes"], response["written"])
        raw = bytes(worker.byte(0x7F0000+i) for i in range(size))
        if sha256(raw).hexdigest() != response.pop("digest"):
            raise ValueError(f"Shared output prefix differs for {game} {stage:02X}")
        result.append(response)
    expected = [dict(game=g, stage=int(s["stage"], 16), compressed=int(s["fileOffset"], 16),
                     request=s["request"], start=int(s["editorDestination"], 16),
                     written=s["editorWrites"], consumed=s["editorInput"])
                for g, report in reports.items() for s in report["stages"]]
    if result != expected:
        raise ValueError("Recheck dynamic reader lengths and stage mapping")
    print(f"Verified {len(expected)} managed reads, worker boundaries and common output prefixes.")

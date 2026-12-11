"""Retain the reviewed X2 stage07 overlay's palette source without an emulator.

This is a source receipt, not a native execution capture or an automatic AI
translation. The overlay's raster/window work and periodic sound are not ported
by the palette placement. The extractor and its output have no engine dependency.
"""
import argparse
import hashlib
import json
from pathlib import Path

SHA1 = "637079014421563283CDED6AEAA0604597B2E33C"


def extract(data):
    if len(data) % 32768 == 512:
        data = data[512:]
    if hashlib.sha1(data).hexdigest().upper() != SHA1:
        raise ValueError("The supported X2 USA ROM is required.")

    def read(address, size):
        at = (address >> 16 & 127) * 32768 + (address & 32767)
        if address & 32768 == 0 or at + size > len(data):
            raise ValueError("Invalid source address.")
        return data[at:at + size]

    def word(address):
        return int.from_bytes(read(address, 2), "little")

    if word(0x80F653 + 0x32 * 2) != 0xF7D1 or read(0x80F7D1, 4) != bytes.fromhex("225DF503"):
        raise ValueError("Unreviewed controller binding.")
    expected = {0x03F584: "A9212256C908", 0x03F594: "C9E01C", 0x03F5A2: "C9C005",
                0x03F5B0: "C9000A", 0x03F5B5: "C9C014", 0x03F5E3: "5C2BC908",
                0x03F59E: "5C5CDB00", 0x03F5A7: "5C4BDB00"}
    for at, raw in expected.items():
        if read(at, len(bytes.fromhex(raw))).hex().upper() != raw:
            raise ValueError("Unreviewed palette gate.")
    directory = 0x058000 + 0x21 * 2
    program = 0x050000 | word(directory)
    first, count = read(program, 2)
    cursor = program + 2
    frames, seen, colors = [], {}, []
    while read(cursor, 1)[0]:
        if len(frames) >= 128 or cursor in seen:
            raise ValueError("Unbounded program.")
        seen[cursor] = len(frames)
        pointer = 0x050000 | word(cursor + 1)
        colors.append((pointer, count * 2))
        frames.append(dict(Duration=read(cursor, 1)[0], Colors=[word(pointer + i * 2) for i in range(count)]))
        cursor += 3
    loop = cursor + 1 + int.from_bytes(read(cursor + 1, 2), "little", signed=True)
    if loop not in seen or first & 1:
        raise ValueError("Unreviewed program loop/destination.")
    palette = dict(FirstColor=first // 2, LoopFrame=seen[loop], Frames=frames)
    spans = [(0x80F6B7, 2), (0x80F7D1, 5), (0x03F55D, 0x8B), (directory, 2),
             (program, cursor + 3 - program), *colors]
    return dict(schema=1, game="X2", romSha1=SHA1,
                source="Type1/id32 at03:F55D; its own palette program21, not small33",
                scope="Static reviewed palette sub-behavior; not full overlay, native execution or PPU parity",
                policy=dict(initialization="Initialize then execute the active branch in the same update",
                            activationX=[0xA00, 0x14C0], presenceX=[0x5C0, 0x1CE0],
                            upperBoundsExclusive=True, requiresLivingPlayer=False,
                            leftExit="Retire and rearm via00:DB4B", rightExit="Permanent completion via00:DB5C"),
                palette=palette,
                spans=[dict(address=f"{at:06X}", length=size, bytes=read(at, size).hex().upper(),
                            sha256=hashlib.sha256(read(at, size)).hexdigest().upper()) for at, size in spans],
                remaining=["Source1F53 lifecycle gate is not mapped to a game policy.",
                           "BG3 raster/window offsets, mask selection and periodic sound74 remain separate work.",
                           "Native global palette freeze1F2C/graphics scheduling is not emulated by this source receipt."])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    args = parser.parse_args()
    if args.output.resolve() == args.rom.resolve():
        parser.error("The source ROM cannot be the output.")
    result = extract(args.rom.read_bytes())
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")


if __name__ == "__main__":
    main()

"""Reproduce the reviewed X2 breakable source receipt and check import presets.

No ROM bytes are shipped with the engine. Source variants are decoded only here
and at import; runtime entities use weapon names, bounds and map replacements.
"""
import argparse
import hashlib
import json
import struct
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
RANGES = [
    (0x06B754, 10, "Spin Wheel damage half-size9; distinct terrain half-size8 and side inset8"),
    (0x08CE4C, 0x5C, "Horizontal terrain probes: side X and center/top+inset/bottom-inset Y"),
    (0x80FE45, 5, "Small receiver trampoline"),
    (0x02D218, 0x92, "Single-cell receiver and four debris requests"),
    (0x02D2AA, 0x57, "Four-cell receiver and material-selected map program"),
    (0x06DC0B, 8, "Small and large receiver half-size boxes"),
    (0x06F3D6, 2, "Receiver row19 relative pointer"),
    (0x06F727, 38, "Receiver row19 weapon resistance entries"),
    (0x08CBE5, 27, "Placed foreground metatile increment service"),
    (0x08CC3C, 68, "Foreground cell addressing"),
    (0x2AA811, 0xF5, "Stage-relative map recipe service"),
    (0x04E55F, 22, "Ostrich recipe09: four cells with map32"),
    (0x04E59E, 22, "Ostrich recipe0B: four cells with map14"),
    (0x03CB2C, 0x242, "Snail falling ice:8 HP,row15,two damage stages,terrain and fall states"),
    (0x06F6B5, 38, "Ice receiver row15: Spin Wheel rejected; Speed Burner accepted"),
    (0x0591CC, 0x252, "Crystal Block motion controller; not a row19 digging receiver"),
    (0x2997F4, 0x181, "Ostrich wall:15 HP,default damage row and timed persistent map recipe"),
    (0x06F643, 38, "Default wall row0F: accepts many weapons"),
]


def extract(rom, catalog):
    if len(rom) % 32768 == 512:
        rom = rom[512:]
    digest = hashlib.sha1(rom).hexdigest().upper()
    if digest != catalog["sourceSha1"]:
        raise ValueError("Unsupported X2 ROM revision")
    def offset(address):
        return ((address >> 16) & 127) * 32768 + (address & 32767)
    def word(address):
        return struct.unpack_from("<H", rom, offset(address))[0]
    def byte(address):
        return rom[offset(address)]
    def recipe(selector):
        directory = 0x04DE24 + word(0x04DE24 + 7 * 2)
        start = 0x040000 | word(directory + selector * 2)
        if byte(start) != 1:
            raise ValueError("Expected a foreground recipe")
        writes = []
        cursor = start + 1
        while byte(cursor) & 127:
            control = byte(cursor) & 127
            x, y = word(cursor + 1), word(cursor + 3)
            x, y = (x if x < 32768 else x - 65536), (y if y < 32768 else y - 65536)
            maps = 0x040000 | ((start + word(cursor + 5)) & 65535)
            for cell in range(control >> 1):
                writes.append((x + (0 if control & 1 else cell * 16), y + (cell * 16 if control & 1 else 0), word(maps + cell * 2)))
            cursor += 7
        return ";".join(",".join(map(str, write)) for write in writes)

    # These associations come from the reviewed actor dispatch and positive
    # damage-column callers, rather than interpreting every nonzero byte as HP.
    row = rom[offset(0x06F727):offset(0x06F727) + 38]
    expected = {4: 16, 10: 1, 15: 1, 19: 5}
    if {i: damage for i, damage in enumerate(row) if damage != 128} != expected:
        raise ValueError("Native block resistance changed")
    large = next(p for p in catalog["profiles"] if p["actor"] == 102)
    for variant, selector in [(30, 11), (33, 9)]:
        if large["variants"][str(variant)]["MapReplacements"] != recipe(selector):
            raise ValueError("Large breakable preset does not match its native map recipe")
    return {"schema": 1, "game": "X2", "sourceSha1": digest,
            "method": "Static ROM code, resistance and stage-relative recipe review; not a frame parity claim.",
            "ranges": [{"address": f"{address:06X}", "length": length, "meaning": meaning,
                        "hex": rom[offset(address):offset(address) + length].hex().upper()}
                       for address, length, meaning in RANGES]}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--game", choices=["X1", "X2"], default="X2")
    parser.add_argument("--rom", type=Path)
    parser.add_argument("--output", type=Path)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    catalog = json.loads((ROOT / "tools/levels/x2-breakables.json").read_text())
    rom_path = args.rom or ROOT / "XSharp/Assets/ROMs" / ("ShittyDash.mmx" if args.game == "X1" else "BestGame.mmx")
    output = args.output or ROOT / ("docs/parity/x1-breakables-source.json" if args.game == "X1" else "docs/parity/x2-spin-wheel/drillable-block-source.json")
    source = rom_path.read_bytes()
    if args.game == "X1":
        if len(source) % 32768 == 512:
            source = source[512:]
        digest = hashlib.sha1(source).hexdigest().upper()
        if digest != "449A00631208FBCC8D58209E66D0D488674B7FB1":
            raise ValueError("Unsupported X1 ROM revision")
        spans = [(0x8198F2, 0x38, "Boot wall-kick probe, map successor and debris"),
                 (0x819E97, 0x72, "Helmet probes, map successor and debris"),
                 (0x849129, 27, "Placed foreground map increment"),
                 (0x87E354, 0x114, "Igloo: receiver class11/HP16, deferred death and Tombot state machine"),
                 (0x87E472, 0x45, "Igloo foreground recipe placement"),
                 (0x849E10, 0xD5, "Weapon damage lookup and nonlethal/lethal responses; DB06 table"),
                 (0x86EF59, 2, "Igloo row11 relative offset0226"),
                 (0x86F15D, 30, "Igloo row: Hadouken04=32,FireWave0A=3/14=4,fists19=5/1A=10; others reflect")]
        def read(address, length):
            start = ((address >> 16) & 127) * 32768 + (address & 32767)
            return source[start:start+length].hex().upper()
        if read(0x86F15D,30) != "80808080208080808080038080808080808080048080808080050A808080":
            raise ValueError("Igloo resistance changed")
        data = {"schema":1,"game":"X1","sourceSha1":digest,
                "method":"Static review; armor probes retain their existing terrain controller, Igloo retains its own entity/controller.",
                "ranges":[{"address":f"{a:06X}","length":n,"meaning":m,"hex":read(a,n)} for a,n,m in spans]}
    else:
        data = extract(source, catalog)
    result = (json.dumps(data, indent=2) + "\n").encode()
    if args.check:
        if not output.is_file() or output.read_bytes() != result:
            raise ValueError("Breakable source receipt is stale")
    else:
        output.parent.mkdir(parents=True, exist_ok=True)
        output.write_bytes(result)
    print(f"Verified {args.game} breakable source receipt")


if __name__ == "__main__":
    main()

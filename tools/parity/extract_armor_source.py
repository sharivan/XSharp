"""Extract revision-pinned armor code receipts; no emulator or copyrighted assets are distributed.

Run from the repository root:
  python tools/parity/extract_armor_source.py --rom-dir XSharp/Assets/ROMs
These are statically reviewed byte ranges, not an automatic 65816 transpilation.
"""
import argparse
import hashlib
import json
from pathlib import Path

SOURCES = {
    "X1": ("ShittyDash.mmx", "449A00631208FBCC8D58209E66D0D488674B7FB1", [
        (0x819789, 0x8197C8, "Dash request checks armor bit 08 before accepting input; boots required."),
        (0x849D3C, 0x849D4B, "Body armor bit 04: LSR damage; increment if carry (odd damage rounds upward)."),
    ]),
    "X2": ("BestGame.mmx", "637079014421563283CDED6AEAA0604597B2E33C", [
        (0x08BB65, 0x08BB8C, "Boots bit 08 gates airborne dash states 06/08; reject when velocity equals 0375."),
        (0x08D979, 0x08D9CF, "Body bit 04 gates Giga Crush energy accumulation and calls DA15 for mitigation."),
        (0x08DA15, 0x08DA28, "DEC damage; minimum one; decrement once more when result >= 05."),
    ]),
    "X3": ("ZeroIsJegue.mmx", "B226F7EC59283B05C1E276E2F433893F45027CAC", [
        (0x04CE3C, 0x04CE8F, "Body bit 04: halve damage, then barrier flags at 1FFF subtract one/two; minimum one. Body chip tested at 1FD7 bit 40."),
    ]),
}


def extract(rom_dir):
    games = {}
    for game, (name, sha1, spans) in SOURCES.items():
        rom = (rom_dir / name).read_bytes()
        actual = hashlib.sha1(rom).hexdigest().upper()
        if actual != sha1:
            raise ValueError(f"{game}: unsupported ROM revision ({actual})")
        ranges = []
        for start, end, interpretation in spans:
            offset = ((start >> 16) & 0x7f) * 0x8000 + (start & 0x7fff)
            data = rom[offset:offset + end - start]
            if len(data) != end - start:
                raise ValueError(f"{game}: truncated code range")
            ranges.append({"address": f"{start:06X}", "length": len(data),
                           "bytes": data.hex().upper(), "sha256": hashlib.sha256(data).hexdigest().upper(),
                           "interpretation": interpretation})
        games[game] = {"romSha1": sha1, "ranges": ranges}
    return {"schema": 1, "method": "Static original-ROM code review; no live armor parity claim.",
            "limitations": ["X3 receipt includes barrier branches; only initial-hit mitigation is implemented in the first milestone.",
                            "Air dash input/state prerequisites are recorded; their full controller and Neon Jump need further review.",
                            "Visual armor overlays, upgraded busters, Giga Crush, chip effects and capsules remain separate work."],
            "games": games}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom-dir", type=Path, required=True)
    parser.add_argument("--output", type=Path, default=Path("docs/parity/player-armor-source.json"))
    parser.add_argument("--check", action="store_true", help="Verify existing receipt without modifying it")
    args = parser.parse_args()
    receipt = extract(args.rom_dir)
    text = json.dumps(receipt, indent=2) + "\n"
    if args.check:
        if json.loads(args.output.read_text(encoding="utf-8")) != receipt:
            raise SystemExit("Armor source receipt differs from original ROM bytes/review.")
    else:
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_text(text, encoding="utf-8")
    print("Verified X1/X2/X3 armor source receipts." if args.check else str(args.output))


if __name__ == "__main__":
    main()

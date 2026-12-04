"""Regenerate the pinned X1 Batton HP/resistance source receipt."""
import argparse
import hashlib
import json
from pathlib import Path

SHA1 = "449A00631208FBCC8D58209E66D0D488674B7FB1"
SPANS = [
    (0x87A13C, 4, "Both Battons initialize HP=2"),
    (0x87A132, 4, "Bone selects resistance row1 on spawn"),
    (0x87A1D4, 4, "Flight selects resistance row1"),
    (0x86EF39, 2, "Row1 offset0046 relative to86EF37"),
    (0x86EF7D, 30, "Native row1 indexed by weapon attack column"),
]


def extract(rom):
    if hashlib.sha1(rom).hexdigest().upper() != SHA1:
        raise ValueError("Unsupported X1 ROM revision")
    def read(address, size):
        offset = ((address >> 16) & 127) * 32768 + (address & 32767)
        return rom[offset:offset + size]
    return dict(romSha1=SHA1, spans=[dict(address=f"{a:06X}",
        bytes=read(a, n).hex(" ").upper(), meaning=m) for a, n, m in SPANS],
        diagnosis="Batton HP was correct, but the receiver inherited the fallback X1 lemon damage1 instead of row1 damage2. Preserve other enemies and custom weapon fallback.",
        validation="Five focused receiver cases plus the existing X1 combat suite; no new original-game live trace.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    result = json.dumps(extract(args.rom.read_bytes()), indent=2) + "\n"
    target = Path(__file__).resolve().parents[2] / "docs/enemies/native/batton-damage-source.json"
    if args.check:
        if target.read_text(encoding="utf-8") != result:
            raise ValueError("Batton source receipt differs; regenerate it")
    else:
        target.write_text(result, encoding="utf-8")
    print("Verified X1 Batton source receipt.")

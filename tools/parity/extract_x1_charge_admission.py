"""Retain X1 charge admission and normal/semi/full projectile ownership evidence."""
import argparse
import hashlib
import json
from pathlib import Path

SHA1 = "449A00631208FBCC8D58209E66D0D488674B7FB1"
SPANS = [
    (0x8197C8, 0x8198D5, "Charge dispatcher: +7D/health gates precede palette and phase updates."),
    (0x8194A5, 0x8194CE, "Request00/01 bypass the +7D projectile admission gate; charged requests do not."),
    (0x80F6A5, 0x80F6FA, "Weapon directory and wrappers:00=81A21E,01=81A2C8,02=83898E,03=838C3E."),
    (0x86BA71, 0x86BA7B, "Palette-level request mapping, then request>>1 projectile mapping."),
    (0x81A21E, 0x81A2C8, "Normal00: no increment/decrement of0C25; exit decrements only0BDD."),
    (0x81A2DC, 0x81A2E2, "Semi01 initialization calls common gun helper and increments0C25."),
    (0x81A3F8, 0x81A408, "Semi01 retirement decrements charged ownership0C25."),
    (0x838C4E, 0x838C57, "Ordinary full03 initialization increments0C25."),
    (0x838D29, 0x838D34, "Ordinary full03 retirement decrements total0BDD and charged0C25."),
    (0x8389D9, 0x8389E1, "Upgraded wave02 initialization increments charged ownership0C25."),
    (0x838B62, 0x838B69, "Upgraded wave component retirement decrements charged ownership0C25."),
    (0x838BA1, 0x838BAC, "Each successfully allocated wave child increments charged ownership0C25."),
    (0x81A54C, 0x81A5AC, "Shared projectile initialization/position helper, not charged ownership allocation."),
]

def extract(rom):
    if hashlib.sha1(rom).hexdigest().upper() != SHA1:
        raise ValueError("Unsupported X1 revision")
    def read(address, size):
        offset = ((address >> 16) & 127) * 32768 + (address & 32767)
        raw = rom[offset:offset + size]
        if len(raw) != size:
            raise ValueError("Truncated source")
        return raw
    return dict(schema=1, romSha1=SHA1, playerBase="000BA8", chargedOwnership="000C25",
        normalOwnership="000BDD", blockedBy=["semi01", "ordinary-full03", "upgraded-wave02 and children"],
        notBlockedBy=["normal00"], source=[dict(address=f"{a:06X}", length=b-a,
        bytes=read(a,b-a).hex().upper(), interpretation=note) for a,b,note in SPANS],
        scope="Static original-byte ownership/charge analysis. Does not certify original scheduler, collision or PPU parity.")

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    path = Path("docs/parity/x1-charge-admission-source.json")
    content = json.dumps(extract(args.rom.read_bytes()), indent=2) + "\n"
    if args.check:
        if path.read_text(encoding="utf-8") != content:
            raise ValueError("X1 charge admission receipt differs")
    else:
        path.write_text(content, encoding="utf-8")
    print("Verified X1 charge ownership evidence" if args.check else "Extracted X1 charge ownership evidence")

if __name__ == "__main__":
    main()

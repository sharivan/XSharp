"""Retain revision-pinned ordinary X1 buster code, gun data and animation scripts."""
import argparse
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SHA1 = "449A00631208FBCC8D58209E66D0D488674B7FB1"
OUTPUT = ROOT / "MegaEDXCore/Research/mmx1-basic-buster.json"
NAMES = ["Buster.NormalAndSemi", "Buster.GunInitialization", "Buster.FullCharge",
         "Buster.FullGun", "Buster.Integrate", "Buster.SmallHitboxes", "Buster.GunOffsets", "Buster.FullHitboxes"]
SPANS = [
    (0x81A21E, 0x81A408, "Ordinary normal00 and semi01 dispatch, preparation, movement, reflection and retirement; inline dispatch words are data."),
    (0x81A54C, 0x81A5AC, "Common normal/semi initialization and integer gun positioning; semi01 retains slot Y."),
    (0x838C3E, 0x838DAF, "Ordinary full03; inline dispatch words are data. Preparation follows only integer X and retains initialized Y/fractions."),
    (0x839518, 0x839550, "Full03 initial integer gun XY, retaining coordinate fractions."),
    (0x828174, 0x82823E, "Signed acceleration followed by 24-bit displacement. The caller caps stored normal velocity after this returns."),
    (0x86BE1D, 0x86BE39, "Normal and semi collision descriptors."),
    (0x86BE39, 0x86BE7D, "Byte-pair gun offsets indexed by weapon+3C."),
    (0x86BE9C, 0x86BEAC, "Full03 collision descriptors indexed by low animation-flag nibble times four."),
]


def extract(rom):
    if hashlib.sha1(rom).hexdigest().upper() != SHA1:
        raise ValueError("Unsupported X1 revision")

    def read(address, length):
        offset = ((address >> 16) & 127) * 32768 + (address & 32767)
        raw = rom[offset:offset + length]
        if len(raw) != length:
            raise ValueError("Truncated source range")
        return raw

    def number(address, length):
        return int.from_bytes(read(address, length), "little")

    animations = []
    for assembly, selectors in [(8, [4]), (14, range(4)), (158, range(4))]:
        table = number(0xAFA000 + assembly * 3, 3)
        for selector in selectors:
            address = (table & 0xFF0000) | ((table + number(table + selector * 2, 2)) & 65535)
            first = address
            seen, entries = {}, []
            while address not in seen:
                if len(entries) >= 128:
                    raise ValueError("Animation budget exceeded")
                seen[address] = len(entries)
                entry = list(read(address, 3))
                entries.append(entry)
                address += 3
                if entry[1] & 128:
                    address = (address & 0xFF0000) | ((address + int.from_bytes(read(address, 2), "little", signed=True)) & 65535)
            animations.append(dict(assembly=assembly, selector=selector, table=f"{table:06X}",
                                   address=f"{first:06X}", entries=entries, loop=seen[address]))
    return dict(schema="mmx1-basic-buster-source-v1", romSha1=SHA1,
                entryMode="M8/X8; track REP/SEP and callee contracts; never decode inline pointer tables as instructions",
                normalMotion=dict(initialVelocity=1024, acceleration=64, storedMaximum=1536,
                                  maximumDisplacement=1600, units="8.8", clamp="after displacement"),
                fullCharge=dict(entry="838C3E", initialize="838C4E", prepare="838CA1", flight="838CC0",
                                initialGun="839518", preparationGun="838D82", collision="838D71",
                                flightSpeed=2048, preparationFollowsY=False),
                animations=animations,
                source=[dict(name=name, kind="Code" if a < 0x860000 else "Data", address=f"{a:06X}", length=b-a, bytes=read(a,b-a).hex().upper(),
                             sha256=hashlib.sha256(read(a,b-a)).hexdigest().upper(), interpretation=note)
                        for name, (a, b, note) in zip(NAMES, SPANS)],
                scope="Static USA1.0 source evidence; normal motion also matches retained Rev1 capture. Full03 source is retained for the next controller port, not claimed implemented or visually calibrated.")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    destination = OUTPUT
    content = json.dumps(extract(args.rom.read_bytes()), indent=2) + "\n"
    if args.check:
        if destination.read_text(encoding="utf-8") != content:
            raise ValueError("Ordinary X1 buster source differs")
    else:
        destination.write_text(content, encoding="utf-8", newline="\n")
    print("Verified ordinary X1 buster source" if args.check else "Extracted ordinary X1 buster source")


if __name__ == "__main__":
    main()

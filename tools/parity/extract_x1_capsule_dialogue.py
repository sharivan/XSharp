"""Retain X1's small-pool capsule text-window source, separately from text bytecode."""
import argparse
import hashlib
import json
from pathlib import Path

SHA1 = "449A00631208FBCC8D58209E66D0D488674B7FB1"


def extract(path):
    rom = path.read_bytes()
    if hashlib.sha1(rom).hexdigest().upper() != SHA1:
        raise ValueError("Unsupported X1 ROM revision")

    def read(address, length):
        offset = (address >> 16 & 127) * 32768 + (address & 32767)
        data = rom[offset:offset + length]
        if len(data) != length:
            raise ValueError("Truncated X1 window source")
        return data

    # Pool identity is essential: normal enemy2A is87:9B70; small-pool2A
    # dispatches through80:F423 ->80:F51D ->83:F51A, not83:F781's curtain.
    wrapper = int.from_bytes(read(0x80F3CF + 0x2A * 2, 2), "little") | 0x800000
    if wrapper != 0x80F51D or read(wrapper, 5) != bytes.fromhex("221AF58360"):
        raise ValueError("Unreviewed small-pool window dispatcher")
    source = []
    for start, end in [(0x80D35B, 0x80D380), (0x80F423, 0x80F425), (0x80F51D, 0x80F522),
                       (0x83F51A, 0x83F74A), (0x83F74A, 0x83F781),
                       (0x88A84A, 0x88A86B), (0x80E833, 0x80E84A), (0x80E9EE, 0x80EA1D)]:
        raw = read(start, end - start)
        source.append(dict(address=f"{start:06X}", bytes=raw.hex().upper(), sha256=hashlib.sha256(raw).hexdigest().upper()))
    return dict(schema=1, romSha1=SHA1, pool="small", actor=0x2A, entry="83F51A",
                center=[128, 80], targetHalfExtents=[88, 48], paletteTransfer=0x12,
                paletteAlreadyPresentStage=5, source=source,
                scope="Capsule window scheduler, opening/closing extents, resource requests and cleanup only. Font rendering and text-bytecode interpretation remain separate.")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    text = json.dumps(extract(args.rom), indent=2) + "\n"
    path = Path("docs/parity/x1-capsule-dialogue-source.json")
    if args.check:
        if path.read_text(encoding="utf-8") != text:
            raise ValueError("Stale X1 capsule window source")
    else:
        path.write_text(text, encoding="utf-8")
    print("Verified" if args.check else "Extracted", "X1 small-pool capsule window source")


if __name__ == "__main__":
    main()

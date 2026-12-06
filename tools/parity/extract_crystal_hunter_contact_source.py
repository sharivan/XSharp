"""Retain X2 USA Crystal Hunter receiver/pose/audio evidence without launching an emulator."""
import argparse
import hashlib
import json
import struct
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SHA1 = "637079014421563283CDED6AEAA0604597B2E33C"


def extract(rom):
    if len(rom) % 32768 == 512:
        rom = rom[512:]
    if hashlib.sha1(rom).hexdigest().upper() != SHA1:
        raise ValueError("Unsupported X2 ROM revision")

    def read(address, size):
        offset = ((address >> 16) & 127) * 32768 + (address & 32767)
        return rom[offset:offset + size]

    rows = {}
    for row in (1, 2, 3):
        offset, = struct.unpack("<H", read(0x06F3A4 + row * 2, 2))
        address = 0x06F3A4 + offset + 7
        rows[str(row)] = {"address": f"{address:06X}", "response": read(address, 1)[0]}
    if [rows[str(row)]["response"] for row in (1, 2, 3)] != [1, 128, 128]:
        raise ValueError("Unreviewed receiver responses")
    if read(0x018E49, 6) != bytes.fromhex("A906009D0100"):
        raise ValueError("Unreviewed retained-body dispatcher")
    if read(0x018E75, 6) != bytes.fromhex("A943221E8500"):
        raise ValueError("Unreviewed formation cue")
    common = read(0x08DA9B, 0x111)
    if bytes.fromhex("A527297F38F9A4F33021F01F8527A920221E8500") not in common:
        raise ValueError("Unreviewed health debit/death branch/accepted-hit sound")
    launch = read(0x018D2D, 0x61)
    if any(call in launch for call in (bytes.fromhex("221E8500"), bytes.fromhex("22498500"))):
        raise ValueError("Unreviewed launch cue")
    spans = []
    for address, length, meaning in (
        (0x08DA9B, 0x111, "Receiver07 pointer, response80, HP debit and zero/dead branch before accepted-hit cue20"),
        (0x018D2D, 0x61, "Ordinary projectile initialization does not enqueue a launch cue"),
        (0x018E1E, 0x80, "Actor35 exception; retain target pointer, switch target to dispatcher06, then formation cue43"),
        (0x018FC7, 0x14, "Attached target position follows the crystal"),
        (0x08B720, 0x15, "Player shot path clears charge bit40 before enqueuing03 through008549"),
        (0x008549, 0x1F, "Player audio queue writes A/parameter0 to09A2/09A3"),
    ):
        raw = read(address, length)
        spans.append({"address": f"{address:06X}", "length": length, "meaning": meaning,
                      "hex": raw.hex().upper(), "sha256": hashlib.sha256(raw).hexdigest().upper()})
    return {"schema": "xsharp.x2-crystal-contact-source.v1", "romSha1": SHA1,
            "receiverColumn": 7, "receiverRows": rows, "acceptedHitCue": 0x20,
            "formationCue": 0x43, "ordinaryLaunchCue": None, "retainedTargetDispatcher": 6,
            "nativeCaptureHpDebitPreserved": True,
            "userClarification": "2026-12-06: preserve the ROM's internal HP reduction before a compatible capture",
            "sources": spans}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, default=ROOT / "XSharp/Assets/ROMs/BestGame.mmx")
    parser.add_argument("--output", type=Path, default=ROOT / "docs/parity/x2-crystal-hunter/contact-source.json")
    args = parser.parse_args()
    result = extract(args.rom.read_bytes())
    args.output.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print(json.dumps({k: v for k, v in result.items() if k != "sources"}))


if __name__ == "__main__":
    main()

"""Retain revision-pinned Snowball combat evidence and remaining controller differences."""
import argparse
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SHA1 = "449A00631208FBCC8D58209E66D0D488674B7FB1"
SPANS = [(0x87E037, 515, "Snowball dispatcher, initialization, growth, motion and breakup"),
         (0x82827D, 47, "Common initialization selects resistance row3 before the actor writes HP/contact"),
         (0x86EF3D, 2, "Resistance row3 offset relative to86EF37"),
         (0x86EFD7, 30, "Complete resistance row3")]


def extract(data):
    if len(data) % 32768 == 512:
        data = data[512:]
    if hashlib.sha1(data).hexdigest().upper() != SHA1:
        raise ValueError("Unsupported X1 revision")
    def read(address, size):
        offset = ((address >> 16) & 127) * 32768 + (address & 32767)
        return data[offset:offset + size]
    expected = {0x87E060: "A9 01 85 26 A9 04 85 27", 0x828281: "A9 03 85 28",
                0x87E0BB: "A9 02 85 26", 0x87E0D7: "A9 03 85 26", 0x86EF3D: "A0 00"}
    for address, value in expected.items():
        raw = bytes.fromhex(value)
        if read(address, len(raw)) != raw:
            raise ValueError(f"Reviewed source changed at{address:06X}")
    return dict(schema=1, game="X1", actor="Snowball", romSha1=SHA1,
                spans=[dict(address=f"{a:06X}", bytes=read(a,n).hex(" ").upper(),
                            sha256=hashlib.sha256(read(a,n)).hexdigest().upper(), meaning=meaning)
                       for a,n,meaning in SPANS],
                combat=dict(health=4, contactBySize=[1,2,3], resistanceSelector=3,
                            resistance=list(read(0x86EFD7,30))),
                remainingControllerReview=[
                    "87E097: growth tests grounded counter34 against1C (28), not the adapter's36 state updates.",
                    "87E0AB/E0C7: growth subtracts4 then8 integer Y units (REP21 clears carry before SBC03/07).",
                    "87E072: initial signed8.8 VX isFF80; gravity40 and horizontal acceleration0C.",
                    "87E11F/E167: native fall/ground dispatch, speed clamp and bounce differ from the existing collider adapter.",
                    "87E1C5: debris attempts equal6+2*(growth step33&3); native RNG trajectories differ from the fixed ten-debris adapter.",
                    "Native culling, one-sided initialization and complete actor/animation timing remain separate review work."],
                scope="Static pinned-ROM evidence; combat correction only. No live-original trajectory or full controller parity claim.")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    text = json.dumps(extract(args.rom.read_bytes()), indent=2) + "\n"
    path = ROOT / "docs/enemies/native/snowball-combat-source.json"
    if args.check:
        if path.read_text(encoding="utf-8") != text:
            raise ValueError("Stale Snowball source receipt")
    else:
        path.write_text(text, encoding="utf-8")
    print("Verified X1 Snowball combat source and retained controller review boundaries.")

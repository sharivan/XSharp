"""Retain the reviewed X2 mapped-input and boss-release code plus X3 pause F1 calls."""
import argparse
import hashlib
import json
from pathlib import Path


GAMES = {
    "X2": ("BestGame.mmx", "637079014421563283CDED6AEAA0604597B2E33C", [
        (0x00E52E, 0x00E56B, "M16 entry: copy mapped current 0A0E to previous 0A10; map raw A8/A9; pressed 0A12 = current AND NOT previous. No general command queue in this routine."),
        (0x02CD42, 0x02CD81, "M8/X8 boss fill: timer33 decrements to zero every two actor updates. Increment HP27 and return; only a later timer expiry observing HP already20 selects main state02 and calls08DD02. This span alone does not determine the full player-release delay or buffering window."),
        (0x08DD02, 0x08DD15, "M8 helper: write80 to player0A7B, clear80 and20 in0A7D, clear0A46. Does not clear mapped input0A0E/10/12; the subsequent player command/state dispatcher still requires review."),
    ]),
    "X3": ("ZeroIsJegue.mmx", "B226F7EC59283B05C1E276E2F433893F45027CAC", [
        (0x00A2EA, 0x00A370, "Pause admission/preparation includes two F1 effect-stop requests via008579. Continuing stage music has its own pause volume envelope; this is not a suspend/resume list of effect voices."),
    ]),
}


def extract(root):
    games = []
    for game, (name, sha1, ranges) in GAMES.items():
        rom = (root / name).read_bytes()
        if hashlib.sha1(rom).hexdigest().upper() != sha1:
            raise ValueError(f"Unsupported {game} ROM revision")
        spans = []
        for start, end, interpretation in ranges:
            offset = ((start >> 16) & 127) * 32768 + (start & 32767)
            data = rom[offset:offset + end - start]
            if len(data) != end - start:
                raise ValueError("Truncated source range")
            spans.append(dict(address=f"{start:06X}", length=len(data), bytes=data.hex().upper(),
                              sha256=hashlib.sha256(data).hexdigest().upper(), interpretation=interpretation))
        games.append(dict(game=game, romSha1=sha1, ranges=spans))
    return dict(schema=1, method="Static original-ROM review; no new emulator run or complete boss-intro parity claim.", games=games)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom-root", type=Path, default=Path("XSharp/Assets/ROMs"))
    parser.add_argument("--output", type=Path, default=Path("docs/parity/pause-menus/effect-input-source.json"))
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    data = extract(args.rom_root)
    if args.check:
        if json.loads(args.output.read_text(encoding="utf-8")) != data:
            raise ValueError("Stale pause effect/input source receipt")
    else:
        args.output.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")
    print("Verified" if args.check else "Extracted", "pause effect/input source")


if __name__ == "__main__":
    main()

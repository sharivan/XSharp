"""Count revision-checked LoROM evidence, without equating bytes with game logic."""
import argparse
from hashlib import sha1, sha256
import json
import os
from pathlib import Path
import subprocess

ROOT = Path(__file__).resolve().parents[2]
REVISIONS = {
    "X1": "449a00631208fbcc8d58209e66d0d488674b7fb1",
    "X2": "637079014421563283cded6aeaa0604597b2e33c",
    "X3": "b226f7ec59283b05c1e276e2f433893f45027cac",
}


def read_json(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def verify(rom, address, length, digest, origin):
    if isinstance(address, str):
        address = int(address.replace(":", "").lstrip("$"), 16)
    offset = ((address & 0x7F0000) >> 1) | (address & 0x7FFF)
    if not 0 <= address <= 0xFFFFFF or not address & 0x8000 or length <= 0 or offset + length > len(rom):
        raise ValueError(f"{origin}: invalid LoROM range {address:06X} + {length}")
    if sha256(rom[offset:offset + length]).hexdigest() != digest.lower():
        raise ValueError(f"{origin}: different bytes at {address:06X} + {length}")
    return range(offset, offset + length)


def span_game(root, span):
    # A movie receipt may compare routines from all three games.
    if "romsha1" in span:
        revision = span["romsha1"]
    elif "game" in span:
        return span["game"] if span["game"] in REVISIONS else None
    else:
        revision = root.get("romsha1") or root.get("sourceromsha1") or ""
    return next((g for g, value in REVISIONS.items() if value == revision.lower()), None)


def audit(studio, roms):
    result = {}
    intervals = {}
    for game, rom in roms.items():
        if sha1(rom).hexdigest() != REVISIONS[game]:
            raise ValueError(f"{game}: expected the headerless USA revision {REVISIONS[game]}")
        revision = sha256(rom).hexdigest()
        marked = set()
        total = checked = 0
        for path in sorted((studio / "src").glob(f"*/Research/mmx{game[-1]}-*.json")):
            catalog = read_json(path)
            for symbol in catalog.get("symbols", []):
                total += 1
                if "sha256" not in symbol:
                    continue
                if catalog["rom_sha256"].lower() != revision:
                    raise ValueError(f"{path}: wrong ROM revision")
                marked.update(verify(rom, symbol["address"], symbol["bytes"], symbol["sha256"], path))
                checked += 1
        if not checked:
            raise ValueError(f"{game}: no verifiable Studio symbols in {studio}")
        result[game] = dict(rom_bytes=len(rom), symbols=total, hashed_symbols=checked,
                            studio_bytes=len(marked), xsharp_spans=0)
        intervals[game] = marked, set()

    files = subprocess.check_output(["git", "ls-files", "-z", "docs/*.json"], cwd=ROOT)
    for relative in files.decode().split("\0"):
        if not relative:
            continue
        data = read_json(ROOT / relative)
        if not isinstance(data, dict):
            continue
        root = {key.lower(): value for key, value in data.items()}
        for record in root.get("spans", []) + root.get("sourcespans", []):
            span = {key.lower(): value for key, value in record.items()}
            game = span_game(root, span)
            if not game:
                continue
            digest = span.get("sha256")
            length = span.get("length")
            if not digest or not length:
                raw = bytes.fromhex(span["bytes"])
                length = len(raw)
                digest = digest or sha256(raw).hexdigest()
            address = span.get("address", span.get("start"))
            intervals[game][1].update(verify(roms[game], address, length, digest, relative))
            result[game]["xsharp_spans"] += 1
    for game, (symbols, spans) in intervals.items():
        size = len(symbols | spans)
        result[game].update(xsharp_bytes=len(spans), combined_bytes=size,
                            combined_percent=round(100 * size / len(roms[game]), 3))
    return result


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--studio", type=Path, default=ROOT.parent / "HunterBaseStudio")
    args = parser.parse_args()
    images = {g: Path(os.environ["XSHARP_TEST_ROM_" + g]).read_bytes() for g in REVISIONS}
    print(json.dumps(audit(args.studio, images), indent=2))

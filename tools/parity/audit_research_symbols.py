"""Count revision-checked LoROM evidence, without equating bytes with game logic."""
import argparse
from base64 import b64decode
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


def evidence_ranges(document, origin):
    """Read known source receipts. A child record never inherits a different game's revision."""
    def normalized(obj):
        return {key.lower(): value for key, value in obj.items()}

    root = normalized(document)
    yield from block_ranges(root, origin)
    for key in ("games", "entries"):
        children = root.get(key)
        if not isinstance(children, list):
            continue
        for index, child in enumerate(children):
            if isinstance(child, dict):
                yield from block_ranges(normalized(child), f"{origin}.{key}[{index}]")


def upload_address(block, address, length, location):
    # Uploads overwrite SPC RAM in order. Require an unambiguous mapping
    # for the entire selected range, never count a whole sample bank.
    start = int(address, 16)
    for upload in reversed(block.get("uploads", [])):
        delta = start - upload["target"]
        if delta >= upload["count"] or delta + length <= 0:
            continue
        if delta < 0 or delta + length > upload["count"]:
            break
        offset = upload["fileOffset"] + delta
        return (offset // 0x8000 << 16) | 0x8000 | (offset & 0x7FFF)
    raise ValueError(f"{location}: ambiguous or missing SPC upload")


def block_ranges(block, origin):
    if block.get("controlentry") and block.get("sourcesha256"):
        game = span_game(block, {})
        if game:
            yield game, block["controlentry"], block["sourcelength"], block["sourcesha256"]
    for field in ("spans", "sourcespans", "source", "tables"):
        rows = block.get(field)
        if not isinstance(rows, list):
            continue
        for index, record in enumerate(rows):
            if not isinstance(record, dict):
                continue
            span = {key.lower(): value for key, value in record.items()}
            game = span_game(block, span)
            if not game:
                continue
            location = f"{origin}.{field}[{index}]"
            address = span.get("address", span.get("start"))
            digest = span.get("sha256")
            length = span.get("length")
            # Validate redundant representations too. A correct digest should
            # not mask a stale copy of the bytes used by a controller test.
            for key in ("bytes", "hex", "bytesbase64"):
                if key not in span:
                    continue
                # Ride Armor uses serialized byte[] in Bytes alongside the reference disassembly.
                encoded = key == "bytesbase64" or (key == "bytes" and "referencedisassembly" in block)
                try:
                    raw = b64decode(span[key], validate=True) if encoded else bytes.fromhex(span[key])
                except ValueError as error:
                    raise ValueError(f"{location}: invalid {key}") from error
                if length is not None and len(raw) != length:
                    raise ValueError(f"{location}: inconsistent length")
                length = len(raw)
                actual = sha256(raw).hexdigest()
                if digest is not None and digest.lower() != actual:
                    raise ValueError(f"{location}: inconsistent source bytes")
                digest = actual
            if address is None or length is None or not digest:
                raise ValueError(f"{location}: incomplete range")
            space = span.get("space", "CPU")
            if space == "APU":
                address = upload_address(block, address, length, location)
            elif space != "CPU":
                raise ValueError(f"{location}: unexpected address space {space}")
            yield game, address, length, digest


def audit(studio, roms):
    result = {}
    intervals = {}
    sources = {game: set() for game in roms}
    for game, rom in roms.items():
        if sha1(rom).hexdigest() != REVISIONS[game]:
            raise ValueError(f"{game}: expected the headerless USA revision {REVISIONS[game]}")
        if studio is None:
            result[game] = dict(rom_bytes=len(rom), xsharp_spans=0)
            intervals[game] = set(), set()
            continue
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
        for game, address, length, digest in evidence_ranges(data, relative):
            intervals[game][1].update(verify(roms[game], address, length, digest, relative))
            result[game]["xsharp_spans"] += 1
            sources[game].add(relative)
    for game, (symbols, spans) in intervals.items():
        result[game].update(xsharp_bytes=len(spans), xsharp_files=len(sources[game]),
                            xsharp_percent=round(100 * len(spans) / len(roms[game]), 3))
        if studio is not None:
            size = len(symbols | spans)
            result[game].update(combined_bytes=size, combined_percent=round(100 * size / len(roms[game]), 3))
    if studio is None:
        # One receipt can cover multiple games. Offsets only alias within a single image.
        total = {key: sum(row[key] for row in result.values())
                 for key in ("rom_bytes", "xsharp_spans", "xsharp_bytes")}
        total.update(xsharp_files=len(set().union(*sources.values())),
                     xsharp_percent=round(100 * total["xsharp_bytes"] / total["rom_bytes"], 3))
        result["Total"] = total
    return result


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    scope = parser.add_mutually_exclusive_group()
    scope.add_argument("--studio", type=Path, default=ROOT.parent / "HunterBaseStudio")
    scope.add_argument("--xsharp-only", action="store_true",
                       help="Check only XSharp receipts, without reading another repository.")
    args = parser.parse_args()
    images = {g: Path(os.environ["XSHARP_TEST_ROM_" + g]).read_bytes() for g in REVISIONS}
    print(json.dumps(audit(None if args.xsharp_only else args.studio, images), indent=2))

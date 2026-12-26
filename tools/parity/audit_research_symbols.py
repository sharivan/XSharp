"""Count revision-checked LoROM evidence, without equating bytes with game logic."""
import argparse
from base64 import b64decode
from hashlib import sha1, sha256
import json
import os
from pathlib import Path
import subprocess

from managed_research_ranges import managed_ranges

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
        revision = root.get("romsha1") or root.get("sourceromsha1") or root.get("sourcesha1") or ""
    if not isinstance(revision, str):
        return None
    return next((g for g, value in REVISIONS.items() if value == revision.lower()), None)


def normalized(obj):
    return {key.lower(): value for key, value in obj.items()}


def records(block, field):
    rows = block.get(field)
    if isinstance(rows, list):
        for row in rows:
            if isinstance(row, dict):
                yield normalized(row)


def versioned_rows(root, origin):
    """Normalize named variants of the ROM receipts, not arbitrary hashes in telemetry."""
    revision = root.get("romsha1") or root.get("sourceromsha1") or root.get("sourcesha1")

    def scoped(item):
        key = item.get("game")
        inherited = revision.get(key) if isinstance(revision, dict) else revision
        rev = item.get("romsha1", inherited)
        if not rev:
            return {}
        game = span_game({"romsha1": rev}, {})
        if game and key in REVISIONS and key != game:
            raise ValueError(f"{origin}: game conflicts with revision")
        if game:
            return {"romsha1": rev}
        return {}

    def emit(parent, row):
        if not parent:
            return
        if "address" in row and any(k in row for k in ("sha256", "bytes", "hex")):
            yield from block_ranges(dict(parent, spans=[row]), origin)

    def driver(parent, row):
        # APU address is a runtime destination. Only the uploader's physical ROM
        # offset can identify the program bytes covered by this receipt.
        if not parent or "fileoffset" not in row:
            return
        offset = row["fileoffset"]
        if not isinstance(offset, int) or not 0 <= offset < 0x400000:
            raise ValueError(f"{origin}: invalid ROM file offset")
        address = 0x808000 | ((offset >> 15) << 16) | (offset & 0x7FFF)
        yield from emit(parent, dict(row, address=address))

    for field in ("actors", "sources", "helpers"):
        for item in records(root, field):
            parent = scoped(item)
            if parent:
                yield from emit(parent, item)
                if "spans" in item:
                    yield from block_ranges(dict(parent, spans=item["spans"]), origin)
    for key in ("stageroute", "terrainservice", "receiverreviewpending", "componentinvestigation",
                "contactlimbs", "combatanddestructionreview"):
        if isinstance(root.get(key), dict):
            item = normalized(root[key])
            parent = scoped(item)
            if parent and "spans" in item:
                yield from block_ranges(dict(parent, spans=item["spans"]), origin)
    for key in ("controller", "source"):
        if isinstance(root.get(key), dict):
            item = normalized(root[key])
            yield from emit(scoped(item), item)
    for message in records(root, "messages"):
        yield from emit(scoped(message), message)
    if "x2reviewedsource" in root:
        for profile in records(root, "profiles"):
            if profile.get("game") == "X2":
                parent = scoped(profile)
                if parent:
                    yield from block_ranges(dict(parent, spans=root["x2reviewedsource"]), origin)
                break
    for sheet in records(root, "sheets"):
        for row in records(sheet, "frames"):
            yield from emit(scoped(sheet), row)
    for hit in records(root, "hits"):
        if "spanaddress" in hit:
            row = {k[4:]: v for k, v in hit.items() if k.startswith("span")}
            yield from emit(scoped(hit), row)
    for record in records(root, "records"):
        if "spanstart" in record:
            yield from emit(scoped(record), dict(address=record["spanstart"], length=record["spanlength"],
                                                 sha256=record["spansha256"]))
    for mapping in records(root, "mappings"):
        for call in records(mapping, "calls"):
            # The instruction sits inside a longer verified context window.
            yield from emit(scoped(mapping), dict(call, address=call["spanstart"]))
        for row in records(mapping, "dataevidence"):
            yield from emit(scoped(mapping), row)
    for result in records(root, "results"):
        for field in ("table", "dispatchcandidate"):
            if isinstance(result.get(field), dict):
                yield from emit(scoped(result), normalized(result[field]))
    for capture in records(root, "captures"):
        for row in records(capture, "driverspans"):
            yield from driver(scoped(capture), row)
    for row in records(root, "drivers"):
        yield from driver(scoped(row), row)


def evidence_ranges(document, origin):
    """A movie can use one revision for input and another for a comparison."""
    root = normalized(document)
    yield from block_ranges(root, origin)
    for key in ("games", "entries"):
        for index, child in enumerate(records(root, key)):
            yield from block_ranges(child, f"{origin}.{key}[{index}]")
    if isinstance(root.get("games"), dict):
        for game, child in root["games"].items():
            if game in REVISIONS and isinstance(child, dict):
                group = normalized(child)
                if "romsha1" in group and span_game(group, {}) not in (None, game):
                    raise ValueError(f"{origin}: {game} conflicts with revision")
                yield from block_ranges(group, f"{origin}.games.{game}")
    yield from versioned_rows(root, origin)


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
    for field in ("spans", "sourcespans", "source", "tables", "ranges"):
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


def include_managed_assertions(result, intervals, roms):
    """Count managed test slices separately so changes to either inventory remain visible."""
    files = {game: set() for game in roms}
    touched = {game: set() for game in roms}
    for row in result.values():
        row["test_assertions"] = 0
    for game, address, length, digest, path in managed_ranges(ROOT):
        touched[game].update(verify(roms[game], address, length, digest, path))
        result[game]["test_assertions"] += 1
        files[game].add(path)
    for game, data in result.items():
        docs = intervals[game][1]
        size = len(docs | touched[game])
        data.update(test_bytes=len(touched[game]), test_files=len(files[game]),
                    additional_test_bytes=size - len(docs), reviewed_bytes=size,
                    reviewed_percent=round(100 * size / data["rom_bytes"], 3))
    return touched


LOCAL_GROUPS = ("extra_receipt", "catalog_code")


def include_local_evidence(result, intervals, tested, roms, offset_sets=None):
    from local_research_ranges import local_ranges
    offsets = {(key, g): set() for key in LOCAL_GROUPS for g in roms}
    files = {pair: set() for pair in offsets}
    for row in result.values():
        for key in LOCAL_GROUPS:
            row[key + "_ranges"] = 0
    for key, game, address, length, digest, path in local_ranges(ROOT, roms):
        offsets[key, game].update(verify(roms[game], address, length, digest, path))
        files[key, game].add(path)
        result[game][key + "_ranges"] += 1
    for game, row in result.items():
        covered = intervals[game][1] | tested[game]
        for key in LOCAL_GROUPS:
            more = offsets[key, game]
            row[key + "_files"] = len(files[key, game])
            row[key + "_bytes"] = len(more)
            row[key + "_gain"] = len(more - covered)
            covered.update(more)
        row["local_bytes"] = len(covered)
        row["local_percent"] = round(100 * len(covered) / row["rom_bytes"], 3)
        if offset_sets is not None:
            offset_sets[game] = intervals[game][1], covered


def audit(studio, roms, *, include_tests=False, include_local=False, offset_sets=None):
    """Optionally retain the exact documentation and local unions for a per-bank audit."""
    if offset_sets is not None and (not include_local or offset_sets):
        raise ValueError("The per-bank inventory requires an empty map and the full local audit")
    if include_local:
        if studio is not None:
            raise ValueError("The local inventory excludes external sources")
        include_tests = True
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
    if include_tests:
        tested = include_managed_assertions(result, intervals, roms)
        if include_local:
            include_local_evidence(result, intervals, tested, roms, offset_sets)
    if studio is None:
        # One receipt can cover multiple games. Offsets only alias within a single image.
        total = {key: sum(row[key] for row in result.values())
                 for key in ("rom_bytes", "xsharp_spans", "xsharp_bytes")}
        total.update(xsharp_files=len(set().union(*sources.values())),
                     xsharp_percent=round(100 * total["xsharp_bytes"] / total["rom_bytes"], 3))
        if include_tests:
            for key in ("test_bytes", "test_files", "test_assertions", "additional_test_bytes", "reviewed_bytes"):
                total[key] = sum(row[key] for row in result.values())
            total["reviewed_percent"] = round(100 * total["reviewed_bytes"] / total["rom_bytes"], 3)
        if include_local:
            for key in LOCAL_GROUPS:
                for suffix in ("_ranges", "_files", "_bytes", "_gain"):
                    total[key + suffix] = sum(row[key + suffix] for row in result.values())
            total["local_bytes"] = sum(row["local_bytes"] for row in result.values())
            total["local_percent"] = round(100 * total["local_bytes"] / total["rom_bytes"], 3)
        result["Total"] = total
    return result


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    scope = parser.add_mutually_exclusive_group()
    scope.add_argument("--studio", type=Path, default=ROOT.parent / "HunterBaseStudio")
    scope.add_argument("--xsharp-only", action="store_true",
                       help="Check only XSharp receipts, without reading another repository.")
    scope.add_argument("--all-local", action="store_true",
                       help="Use XSharp documentation, tests, object records and local code catalogs only.")
    parser.add_argument("--include-tests", action="store_true",
                        help="Additionally verify reviewed gameplay intervals from managed tests.")
    args = parser.parse_args()
    images = {g: Path(os.environ["XSHARP_TEST_ROM_" + g]).read_bytes() for g in REVISIONS}
    source = None if args.xsharp_only or args.all_local else args.studio
    print(json.dumps(audit(source, images, include_tests=args.include_tests, include_local=args.all_local), indent=2))

"""Follow an extracted event or a CPU address to reviewed execution and data references."""

import argparse
import json
import re
import subprocess
from collections import defaultdict

import annotated_routines as asm
import audit_research_symbols as audit
import native_dispatch as dispatch
import native_placements as events


def location(game, image, bus):
    """Preserve unrelated WRAM and I/O addresses, fold only actual LoROM mirrors."""
    source = asm.storage(game, bus)
    if source >> 16 not in (0x7E, 0x7F) and source & 0x8000:
        physical = asm.offset(source)
        if physical < len(image):
            return ("rom", physical)
    return ("bus", bus)


def file_bus(image, text):
    """Use the high mirror to pose a physical lookup, preserving each listing's bank."""
    if not re.fullmatch(r"(?:0[xX])?[0-9a-fA-F]{1,6}", text):
        raise ValueError("Expected a hexadecimal headerless file offset")
    pos = int(text, 16)
    if not 0 <= pos < min(len(image), 0x400000):
        raise ValueError("Offset outside the headerless image")
    return ((0x80 | pos // 0x8000) << 16) | 0x8000 | (pos % 0x8000)


def matching_spans(game, image, pos, paths=None):
    """Reuse the coverage audit's range definitions, verifying every returned hit."""
    if paths is None:
        files = subprocess.check_output(["git", "ls-files", "-z", "docs/*.json"], cwd=asm.ROOT)
        paths = [asm.ROOT / path for path in files.decode().split("\0") if path]
    found = []
    for path in paths:
        data = audit.read_json(path)
        if not isinstance(data, dict):
            continue
        name = path.relative_to(asm.ROOT).as_posix() if path.is_relative_to(asm.ROOT) else path.name
        matches = set()
        for g, bus, length, digest in audit.evidence_ranges(data, name):
            if game != g:
                continue
            source = int(bus.replace(":", "").lstrip("$"), 16) if isinstance(bus, str) else bus
            start = asm.offset(source)
            if start <= pos < start + length:
                audit.verify(image, source, length, digest, name)
                matches.add((source, start, length, digest.lower()))
        if matches:
            item = dict(path=name, ranges=[
                dict(address=asm.label(a), fileOffset=f"{start:06X}", length=n, index=pos-start, sha256=h)
                for a, start, n, h in sorted(matches)])
            if name in (f"docs/parity/native-resource-streams/{game.lower()}.json",
                        f"docs/parity/native-port-transfers/{game.lower()}.json",
                        f"docs/parity/native-animation-graph/{game.lower()}.json",
                        f"docs/parity/native-tile-programs/{game.lower()}.json",
                        f"docs/parity/native-stage-jobs/{game.lower()}.json",
                        f"docs/parity/native-attract-inputs/{game.lower()}.json",
                        f"docs/parity/native-dialogue-programs/{game.lower()}.json",
                        f"docs/parity/native-linked-roles/{game.lower()}.json",
                        f"docs/parity/native-cx4-inputs/{game.lower()}.json",
                        f"docs/parity/native-cx4-programs/{game.lower()}.json",
                        f"docs/parity/native-pose-programs/{game.lower()}.json",
                        f"docs/parity/native-screen-transfers/{game.lower()}.json",
                        f"docs/parity/native-sprite-assemblies/{game.lower()}.json"):
                if "/native-resource-streams/" in name:
                    import native_resource_streams as directory
                elif "/native-port-transfers/" in name:
                    import native_port_transfers as directory
                elif "/native-animation-graph/" in name:
                    import native_animation_graph as directory
                elif "/native-tile-programs/" in name:
                    import native_tile_programs as directory
                elif "/native-stage-jobs/" in name:
                    import native_stage_jobs as directory
                elif "/native-attract-inputs/" in name:
                    import native_attract_inputs as directory
                elif "/native-dialogue-programs/" in name:
                    import native_dialogue_programs as directory
                elif "/native-cx4-inputs/" in name:
                    import native_cx4_inputs as directory
                elif "/native-cx4-programs/" in name:
                    import native_cx4_programs as directory
                elif "/native-linked-roles/" in name:
                    import native_linked_roles as directory
                elif "/native-pose-programs/" in name:
                    import native_pose_programs as directory
                elif "/native-screen-transfers/" in name:
                    import native_screen_transfers as directory
                else:
                    import native_sprite_assemblies as directory
                if directory.catalogue(game, image) != data:
                    raise ValueError(f"{name}: stale selector metadata")
                item["context"] = directory.locate(data, image, pos)
            found.append(item)
    return found


def route(game, image, stage, index, levels=events.LEVELS):
    """Compare the complete stream before attributing any row to a controller."""
    if not 0 <= stage < events.SLOTS:
        raise ValueError("Stage outside the directory")
    base = events.DIRECTORIES[game]
    stream, _, rows = events.decode_directory(image, base)[stage]
    if not 0 <= index < len(rows):
        raise ValueError(f"Event index {index} outside stage {stage:02X} ({len(rows)} records)")
    events.verify_events(game, stage, rows, events.read_events(levels, game, stage))
    row = rows[index]
    spec, = [d for d in dispatch.DISPATCH[game] if d.family == row.kind]
    words = dispatch.decode(image, spec)
    if row.selector >= len(words):
        raise ValueError(f"Invalid selector at {asm.label(row.address)}")
    slot = words[row.selector]
    package, section = events.stream_location(game, stage)
    return {
        "stage": stage, "stagePointer": asm.label(base + 2 * stage), "stream": asm.label(stream),
        "package": f"{game}/{package}", "section": section, "record": asm.label(row.address),
        "column": row.column, "values": row.exported(), "dispatch": [asm.label(pc) for pc in spec.callers],
        "directory": asm.label(spec.table), "word": asm.label(slot.address), "bridge": asm.label(slot.bridge),
        "longOperand": asm.label(slot.bridge + 1) if slot.target is not None else None,
        "target": asm.label(slot.target) if slot.target is not None else None,
    }


def listing(game, image, note, bus=None, dp=None):
    """Search one review, retaining its own data model and register widths."""
    if (bus is None) == (dp is None):
        raise ValueError("Specify exactly one address or direct-page operand")
    if dp is not None and not 0 <= dp <= 255:
        raise ValueError("Direct-page operand outside 00-FF")
    if bus is not None and not 0 <= bus < (1 << 24):
        raise ValueError("Bus address outside 00:0000-FF:FFFF")
    if note["game"] != game:
        return None
    instructions = {}
    reasons = defaultdict(list)
    pointers = []
    wanted = location(game, image, bus) if bus is not None else None
    for block in note["blocks"]:
        for op in asm.walk(image, asm.address(block["at"]), block["count"],
                           block["m"], block["x"], block["notes"]):
            site = op.bus
            instructions[site] = op
            if dp is not None:
                # Indexed and indirect operands depend on runtime state.
                if asm.OPCODES[op.raw[0]][1] == "d" and op.raw[1] == dp:
                    reasons[site].append("direct-page operand")
                continue
            start = asm.offset(site)
            if wanted[0] == "rom" and start <= wanted[1] < start + len(op.raw):
                reasons[site].append("instruction" if start == wanted[1] else "operand")
            dest = asm.destination(game, op)
            if dest is not None and location(game, image, dest) == wanted:
                reasons[site].append("control transfer")
    # A code query includes every list read by the selected instruction.
    # A data query must not spread to later lists that share that reader.
    code_hits = set(reasons)
    reads = []
    for row in note.get("dataReads", []):
        matched = False
        start, readers, span = asm.table_footprint(image, row, instructions)
        if (bus is not None and wanted[0] == "rom" and
                asm.offset(start) <= wanted[1] < asm.offset(start) + span["length"]):
            field = (wanted[1] - asm.offset(start)) % row["stride"]
            for use, width in readers:
                if field < width:
                    matched = True
                    reasons[use].append("table read")
                    break
                field -= width
        if matched or any(use in code_hits for use, _ in readers):
            size = ({"width": readers[0][1]} if len(readers) == 1 else
                    {"widths": [width for _, width in readers]})
            reads.append({**row, **size, "length": span["length"]})
    selected_ops = set(reasons)
    for field in note["pointers"]:
        use = asm.address(field["use"])
        at, raw, dest = asm.pointer(image, field)
        include = use in selected_ops
        if bus is not None:
            if location(game, image, dest) == wanted:
                include = True
                reasons[use].append("pointer target")
            if wanted[0] == "rom" and asm.offset(at) <= wanted[1] < asm.offset(at) + len(raw):
                include = True
                reasons[use].append("pointer storage")
        if include:
            pointers.append({**field, "encoded": raw.hex(" ").upper(), "fileOffset": f"{asm.offset(at):06X}"})
    if not reasons:
        return None
    rows = []
    for site in sorted(reasons):
        op = instructions[site]
        rows.append({
            "source": asm.label(site), "runtime": asm.label(asm.runtime(game, site)),
            "fileOffset": f"{asm.offset(site):06X}", "length": len(op.raw),
            "match": list(dict.fromkeys(reasons[site])), "m": op.m, "x": op.x,
            "assembly": f"{op.mnemonic} {op.operand}".rstrip(), "comment": op.comment,
        })
    fields = [field for field in note["fields"] if any(asm.address(ref) in reasons for ref in field["refs"])]
    return {
        "id": note["id"], "title": note["title"],
        "review": f"docs/parity/native-code/{game.lower()}/{note['id']}.md",
        "instructions": rows, "fields": fields,
        "pointers": pointers,
        **({"dataReads": reads} if reads else {}),
    }


def lookup(game, image, notes, bus=None, dp=None):
    matches = []
    for entry in notes:
        result = listing(game, image, entry, bus, dp)
        if result is not None:
            matches.append(result)
    return matches


def integer(text):
    return int(text, 16 if text.lower().startswith("0x") else 10)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("game", choices=asm.REVISIONS)
    selectors = parser.add_mutually_exclusive_group(required=True)
    selectors.add_argument("--bus", help="Hexadecimal CPU address such as 81:F6B8")
    selectors.add_argument("--file", help="Hexadecimal offset in the headerless image, e.g. 003AD7")
    selectors.add_argument("--dp", type=integer, help="Literal unindexed direct-page operand, decimal or 0xNN")
    selectors.add_argument("--event", nargs=2, type=integer, metavar=("STAGE", "ROW"),
                           help="Zero-based stage and row in source order, decimal or 0xNN")
    parser.add_argument("--review", help="Restrict to one review ID")
    parser.add_argument("--evidence", action="store_true",
                        help="Also find verified spans in tracked documentation at the requested ROM byte")
    args = parser.parse_args()
    game = args.game
    image = asm.load_game(game)
    answer = {"game": game, "romSha1": asm.REVISIONS[game]}
    try:
        if args.event:
            event = route(game, image, *args.event)
            answer["event"] = event
            # An RTS-only slot has a real bridge but no long operand.
            args.bus = event["target"] or event["bridge"]
        if args.file is not None:
            args.bus = asm.label(file_bus(image, args.file))
        if args.bus is not None and ":" in args.bus and (len(args.bus) != 7 or args.bus[2] != ":"):
            parser.error("Expected BB:AAAA or BBAAAA")
        bus = asm.address(args.bus.replace(":", "")) if args.bus is not None else None
        if bus is not None:
            answer["address"] = asm.label(bus)
            kind, pos = location(game, image, bus)
            if kind == "rom":
                answer["fileOffset"] = f"{pos:06X}"
                if args.evidence:
                    answer["evidence"] = matching_spans(game, image, pos)
            elif args.evidence:
                parser.error("No ROM byte at this bus address")
        else:
            if args.evidence:
                parser.error("--evidence requires a ROM address, file offset or event")
            answer["directPageOperand"] = args.dp
        sources = sorted(asm.SOURCE.glob("*.json"))
        if args.review:
            sources = [p for p in sources if p.stem == args.review]
            if not sources:
                parser.error(f"Unknown review {args.review}")
        notes = (asm.read_note(path) for path in sources)
        answer["reviews"] = lookup(game, image, notes, bus, args.dp)
    except ValueError as error:
        parser.error(str(error))
    print(json.dumps(answer, indent=2))


if __name__ == "__main__":
    main()

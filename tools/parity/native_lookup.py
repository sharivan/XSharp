"""Follow an extracted event or a CPU address to reviewed execution and data references."""

import argparse
import json
from collections import defaultdict

import annotated_routines as asm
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
    reads = []
    for row in note.get("dataReads", []):
        start, use, width, span = asm.data_read(image, row, instructions)
        if (bus is not None and wanted[0] == "rom" and
                asm.offset(start) <= wanted[1] < asm.offset(start) + span["length"]):
            reasons[use].append("table read")
        if use in reasons:
            reads.append({**row, "width": width, "length": span["length"]})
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
            pointers.append({**field, "encoded": raw.hex(" ").upper()})
    if not reasons:
        return None
    rows = []
    for site in sorted(reasons):
        op = instructions[site]
        rows.append({
            "source": asm.label(site), "runtime": asm.label(asm.runtime(game, site)),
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
    selectors.add_argument("--dp", type=integer, help="Literal unindexed direct-page operand, decimal or 0xNN")
    selectors.add_argument("--event", nargs=2, type=integer, metavar=("STAGE", "ROW"),
                           help="Zero-based stage and row in source order, decimal or 0xNN")
    parser.add_argument("--review", help="Restrict to one review ID")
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
        if args.bus is not None and ":" in args.bus and (len(args.bus) != 7 or args.bus[2] != ":"):
            parser.error("Expected BB:AAAA or BBAAAA")
        bus = asm.address(args.bus.replace(":", "")) if args.bus is not None else None
        if bus is not None:
            answer["address"] = asm.label(bus)
        else:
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

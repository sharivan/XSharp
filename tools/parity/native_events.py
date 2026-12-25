"""Match each type 2 dispatch slot to its reviewed landing instruction and placements."""
import argparse
from collections import Counter, defaultdict
import json

from annotated_routines import (ROOT, REVISIONS, SOURCE, address, label, load_game,
                                read_note, receipt, verify, walk)
from extract_native_event_handlers import COUNT, extract

INDEX = ROOT / "docs/levels/native-event-handlers-source.json"
DEST = ROOT / "docs/parity/native-events"


def resolve_directory(game, image, catalog, root):
    """Rebuild the inventory including the nested Doppler II event stream."""
    extracted = extract(image, root.glob("*.xlevel"))
    if extracted["game"] != game or extracted != catalog:
        raise ValueError(f"Changed {game} type 2 inventory, placement or revision")
    rows = extracted["levels"]
    if [row["stage"] for row in rows] != list(range(15 if game == "X3" else 13)):
        raise ValueError(f"Incomplete stage set for {game}")
    base = address(extracted["directory"])
    table = []
    for selector, row in enumerate(extracted["handlers"]):
        target = None if row["entry"] is None else address(row["entry"])
        table.append((base + 2 * selector, address(row["trampoline"]), target))
    counts = defaultdict(Counter)
    for row in rows:
        for event in row["placements"]:
            selector = int(event["eventId"], 16)
            if not 0 <= selector < COUNT:
                raise ValueError(f"Invalid {game} type 2 event ID {selector}")
            counts[selector][row["stage"]] += 1
    return table, counts


def verify_handler(game, image, first_id, destinations, source=SOURCE):
    """Require a decoded entry, bridge and call operand for every shared destination."""
    name = f"{game.lower()}-event-{first_id:02x}"
    note = read_note(source / (name + ".json"))
    if note["id"] != name or note["game"] != game:
        raise ValueError(f"Wrong event review {name}")
    code = {}
    for block in note["blocks"]:
        for i in walk(image, address(block["at"]), block["count"], block["m"], block["x"], block["notes"]):
            code[i.bus] = i.mnemonic
    operands = {(address(row["at"]), address(row["target"]), address(row["use"]))
                for row in note["pointers"] if row["width"] == 3}
    for site, target in destinations:
        if target not in code or code.get(site) != "JSL" or code.get(site + 4) != "RTS":
            raise ValueError(f"Incomplete entry or bridge listing in {name} at {label(site)}")
        if (site + 1, target, site) not in operands:
            raise ValueError(f"Missing long pointer in {name} at {label(site + 1)}")
    return f"../native-code/{game.lower()}/{name}.md"


def render(game, image, catalog, root):
    table, counts = resolve_directory(game, image, catalog, root)
    groups = defaultdict(list)
    sites = {}
    for selector, (_, site, target) in enumerate(table):
        if target is not None:
            groups[target].append(selector)
        sites[site] = 1 if target is None else 5
    links = {target: verify_handler(game, image, ids[0], {table[i][1:] for i in ids})
             for target, ids in groups.items()}
    lines = [
        f"## {game}", "",
        f"The directory starts at `{label(table[0][0])}`. "
        f"{len(groups)} distinct long-call destinations, "
        f"{sum(row[2] is None for row in table)} immediate returns, "
        f"{sum(sum(r.values()) for r in counts.values()):,} placed events "
        f"using {len(counts)} different selectors.", "",
        "| ID | Word | Bridge | Handler | Shared with | Count | Stage × count |",
        "| --- | --- | --- | --- | --- | ---: | --- |"
    ]
    for selector, (slot, site, target) in enumerate(table):
        handler = "RTS" if target is None else f"[`{label(target)}`]({links[target]})"
        aliases = ", ".join(f"`{i:02X}`" for i in groups.get(target, ()) if i != selector) or "—"
        stages = ", ".join(f"`{stage:02X}` × {count}" for stage, count in sorted(counts[selector].items()))
        lines.append(f"| `{selector:02X}` | `{label(slot)}` | `{label(site)}` | {handler} | "
                     f"{aliases} | {sum(counts[selector].values())} | {stages or '—'} |")
    spans = [receipt(image, table[0][0], len(table) * 2)]
    spans += [receipt(image, site, length) for site, length in sorted(sites.items())]
    return lines + [""], spans


def reports(images):
    lines = [
        "# Type 2 event directory and stage placements", "",
        "Each of the three USA revisions has 35 entries. Double the selector to address a little-endian "
        "word in the table. The program bank and this word give the bridge address. A bridge either "
        "returns immediately or performs a `JSL` with a 24-bit destination followed by `RTS`. "
        "The handler links open the commented assembly and the field and pointer tables. "
        "A shared destination can still dispatch on the selector or the placement parameter.", "",
        "The 1,619 records cover the type 2 entries in the 40 default level packages and the secondary X3 "
        "stream for stage `0E` in `11.xlevel`. The latter uses `events/vile-alive.json`. "
        "Stage numbers and IDs are hexadecimal. File names use decimal stage numbers. "
        "Counts refer to static placements. Zero leaves open the possibility of runtime creation. "
        "A handler entry does not establish that all paths are reachable or simulated in XSharp.", "",
        "The verifier compares each package stream with the [placement inventory]"
        "(../../levels/native-event-handlers-source.json), including order, source parameters and coordinates. "
        "It checks every directory word, bridge and destination against the local image and requires "
        "a matching instruction listing and long pointer for every call. "
        "See [camera regions and entry coordinates](../native-camera-locks/README.md) for selector zero. "
        "The [implementation matrix](../../levels/type2-runtime-coverage.md) tracks gameplay separately.", "",
        "Set the [ROM paths](../native-code/README.md). Run `python -B tools/parity/native_events.py --write` "
        "to regenerate the report and [range hashes](ranges.json). Omit `--write` to verify them.", "",
    ]
    catalogs = read_note(INDEX)["games"]
    if [cat["game"] for cat in catalogs] != ["X1", "X2", "X3"]:
        raise ValueError("Missing or reordered type 2 event catalogs")
    evidence = []
    for cat in catalogs:
        game = cat["game"]
        section, spans = render(game, images[game], cat, ROOT / "XSharp.LevelSandbox/Assets/Levels" / game)
        lines.extend(section)
        evidence.append({"game": game, "romSha1": REVISIONS[game], "ranges": spans})
    return {"README.md": "\n".join(lines), "ranges.json": json.dumps({"entries": evidence}, indent=2) + "\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    files = reports({game: load_game(game) for game in REVISIONS})
    verify(files, DEST, args.write)
    print("Verified 105 type 2 selector slots in the three USA images.")


if __name__ == "__main__":
    main()

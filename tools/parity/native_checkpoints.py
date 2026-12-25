"""Read the two relative checkpoint directories and the selector-driven writes.

The fixed addresses identify the original, unexpanded USA images. This reports
physical records, independently of the subset reached by each event stream.
"""
import argparse
from collections import Counter
from dataclasses import dataclass
import json
from struct import unpack_from
from zipfile import ZipFile

from annotated_routines import label, load_game, read, receipt, REVISIONS, ROOT, verify

DEST = ROOT / "docs/parity/native-checkpoints"


@dataclass(frozen=True)
class Layout:
    base: int
    stages: int
    records: int
    stride: int
    programs: int
    parameter_count: int
    scroll_control: int


LAYOUTS = {
    "X1": Layout(0x86A780, 13, 44, 29, 0x86A6DE, 3, 0x1E89),
    "X2": Layout(0x06A4C5, 13, 63, 31, 0x06A423, 4, 0x1E99),
    "X3": Layout(0x06A8E4, 15, 53, 32, 0x06A842, 4, 0x1E99),
}


def word(image, bus):
    return int.from_bytes(read(image, bus, 2), "little")


def directory(image, spec):
    """Resolve a stage offset and then its checkpoint offset against the same base."""
    base = spec.base
    first = spec.stages * 2
    end = first + spec.records * 2
    read(image, base, end + spec.records * spec.stride)
    lists = [word(image, base + i) for i in range(0, first, 2)]
    if min(lists) != first or max(lists) >= end or any(x % 2 for x in lists) or len(set(lists)) != len(lists):
        raise ValueError(f"Invalid stage offsets at {label(base)}")
    # X2 does not store all lists in stage order. A row ends at the next
    # higher displacement in physical storage, including the final list.
    bounds = sorted(lists) + [end]
    stops = dict(zip(bounds, bounds[1:]))
    records = []
    for stage, start in enumerate(lists):
        for index, entry in enumerate(range(start, stops[start], 2)):
            record = word(image, base + entry)
            records.append((stage, index, base + start, base + entry, base + record))
    expected = [base + end + i * spec.stride for i in range(spec.records)]
    if sorted(row[-1] for row in records) != expected:
        raise ValueError(f"Missing, duplicate or unaligned record at {label(base)}")
    return records


def write_program(image, spec, selector):
    """Read only the programs referenced by checkpoint records."""
    if selector & 1 or not 0 <= selector <= 0x10:
        raise ValueError(f"Invalid write selector {selector}")
    entry = spec.programs + selector
    pointer = word(image, entry) | (entry & 0xFF0000)
    if not spec.programs + 18 <= pointer < spec.base:
        raise ValueError(f"Invalid write program at {label(pointer)}")
    pos = pointer

    def get(count):
        nonlocal pos
        if pos + count > spec.base:
            raise ValueError(f"Write program at {label(pointer)} overlaps checkpoint data")
        data = read(image, pos, count)
        pos += count
        return data

    writes = []
    while count := get(1)[0]:
        width = get(1)[0]
        if not width:
            raise ValueError(f"Unexpected zero-width write at {label(pos - 1)}")
        for _ in range(count):
            dest = int.from_bytes(get(2), "little")
            writes.extend((dest + i, b) for i, b in enumerate(get(width)))
    return entry, pointer, pos - pointer, writes


def unpack_record(raw, spec):
    n = spec.parameter_count
    if len(raw) != spec.stride or not n + 26 <= spec.stride <= n + 28:
        raise ValueError("Invalid checkpoint record size")
    return {
        "selectors": list(raw[:n]),
        "player": list(unpack_from("<HH", raw, n)),
        "camera": list(unpack_from("<HH", raw, n + 4)),
        "background": list(unpack_from("<hh", raw, n + 8)),
        "limits": list(unpack_from("<HHHH", raw, n + 12)),
        "parameters": list(unpack_from("<hh", raw, n + 20)),
        "program": raw[n + 24],
        "guard": raw[n + 25],
        "player69": raw[n + 26] if n + 26 < spec.stride else None,
        "initialControl": raw[n + 27] if n + 27 < spec.stride else 2,
    }


def resolve(image, spec):
    result = []
    programs = {}
    for stage, index, start, entry, record in directory(image, spec):
        values = unpack_record(read(image, record, spec.stride), spec)
        selector = values["program"]
        if selector not in programs:
            programs[selector] = write_program(image, spec, selector)
        writes = programs[selector][3]
        control = values["initialControl"]
        for reg, value in writes:
            if reg == spec.scroll_control:
                control = value
        result.append(dict(stage=stage, index=index, list=start, entry=entry, address=record,
                           initialTop=values["limits"][2] if spec.parameter_count == 3 else values["camera"][1],
                           installedControl=control, **values))
    return result, programs


def packaged(game, image, rows, root):
    """Compare default level entries, independently of alternative routes."""
    by_key = {(r["stage"], r["index"]): r for r in rows}
    seen = set()

    def xy(point):
        return [int(point["x"]), int(point["y"])]

    spec = LAYOUTS[game]
    for level in sorted(root.glob("[0-9][0-9].xlevel")):
        with ZipFile(level) as archive:
            entries = json.loads(archive.read("checkpoints/checkpoints.json"))
        for entry in entries:
            key = int(level.stem), entry["id"]
            if key not in by_key or key in seen:
                raise ValueError(f"{game} duplicate or unknown packaged checkpoint {key}")
            seen.add(key)
            row = by_key[key]
            left, right, top, bottom = row["limits"]
            box = entry["boundingBox"]
            checks = {
                "native record": (read(image, row["address"], spec.stride), bytes.fromhex(entry["nativeRecord"])),
                "spawn": (row["player"], xy(entry["spawn"])),
                "camera": (row["camera"], xy(entry["camera"])),
                "background": (row["background"], xy(entry["background"])),
                "background parameters": (row["parameters"], xy(entry["forceBackground"])),
                "bounds origin": ([left, top], xy(box["origin"])),
                "bounds minimum": ([0, 0], xy(box["mins"])),
                "bounds maximum": ([right - left + 256, bottom - top + 224], xy(box["maxs"])),
                "resources": (row["selectors"][:3], [entry[k] for k in ("objectTile", "backgroundTile", "palette")]),
                "scroll": (row["program"], entry["scroll"]),
                "guard": (row["guard"], entry["teleportCollisionDelay"]),
            }
            for name, (expected, actual) in checks.items():
                if expected != actual:
                    raise ValueError(f"{game} checkpoint {key} differs in {name} at {label(row['address'])}")
    if not seen:
        raise ValueError(f"No packaged checkpoints for {game}")
    return seen


def render(game, spec, image):
    rows, programs = resolve(image, spec)
    available = packaged(game, image, rows, ROOT / "XSharp.LevelSandbox/Assets/Levels" / game)
    missing = [f"{r['stage']:02X}/{r['index']}" for r in rows if (r["stage"], r["index"]) not in available]
    counts = Counter(row["program"] for row in rows)
    changes = [f"{row['stage']:02X}/{row['index']}" for row in rows if row["initialTop"] != row["limits"][2]]
    spans = [receipt(image, spec.base, (spec.stages + spec.records) * 2 + spec.records * spec.stride)]
    title = game.lower()
    lines = [
        f"## {game}", "",
        f"[Loader instructions and field uses](../native-code/{title}/{title}-checkpoint-loader.md) "
        f"for {spec.stages} stages and {spec.records} records of {spec.stride} bytes at base `{label(spec.base)}`.",
        "",
        f"All {len(available)} entries in the default Sandbox checkpoint lists match the source records "
        "and their decoded fields. "
        f"The following {len(missing)} records are outside those lists. {', '.join(missing)}.", "",
        f"List-of-writes table at `{label(spec.programs)}`. The camera control byte is "
        f"`${spec.scroll_control:04X}`. Selectors below are byte offsets into the table.", "",
        "| Selector | Records | Word location | Program | Bytes | Writes in execution order |",
        "| --- | ---: | --- | --- | ---: | --- |",
    ]
    for selector, (entry, pointer, size, writes) in sorted(programs.items()):
        spans.extend([receipt(image, entry, 2), receipt(image, pointer, size)])
        detail = ", ".join(f"`{dest:04X} ← {b:02X}`" for dest, b in writes) or "None"
        lines.append(f"| `{selector:02X}` | {counts[selector]} | `{label(entry)}` | `{label(pointer)}` "
                     f"| {size} | {detail} |")
    lines += ["", "### Minimum Y", ""]
    if game == "X1":
        lines += ["The initial limit comes from the record's stored top. "
                  "The separate preload motion can temporarily move the camera."]
    else:
        lines += [f"The initial top differs from the stored top in {len(changes)} records. "
                  f"The later write depends on the teleport controller. The affected entries are "
                  f"{', '.join(changes)}."]
    lines += [
        "", "### Physical directory", "",
        "| Stage | Offset slot | List | Count | First record | Last record |",
        "| --- | --- | --- | ---: | --- | --- |",
    ]
    for stage in range(spec.stages):
        points = [r for r in rows if r["stage"] == stage]
        lines.append(f"| {stage:02X} | `{label(spec.base + stage * 2)}` | `{label(points[0]['list'])}` "
                     f"| {len(points)} | `{label(points[0]['address'])}` | `{label(points[-1]['address'])}` |")
    lines += [
        "", "### Resolved records", "",
        "| Stage/point | Word location | Record | Player X,Y | Camera X,Y | Background X,Y | Parameters | "
        "Left,right,top,bottom | Initial top | List | Control before → after | Guard | Player +$69 |",
        "| --- | --- | --- | --- | --- | --- | --- | --- | ---: | --- | --- | ---: | --- |",
    ]
    for row in rows:
        coords = " | ".join(",".join(map(str, row[k])) for k in ("player", "camera", "background", "parameters", "limits"))
        extra = "—" if row["player69"] is None else f"`{row['player69']:02X}`"
        lines.append(f"| {row['stage']:02X}/{row['index']} | `{label(row['entry'])}` | "
                     f"`{label(row['address'])}` | {coords} | {row['initialTop']} | `{row['program']:02X}` | "
                     f"`{row['initialControl']:02X} → {row['installedControl']:02X}` | {row['guard']} | {extra} |")
    return lines + [""], spans


def reports(images):
    lines = [
        "# Checkpoint pointers and camera initialization", "",
        "All three USA images use two levels of little-endian offsets. Double the stage index and read "
        "a word at that displacement from the base. Add twice the checkpoint index to the result. "
        "Read a second word using that displacement from the same base. Add this final offset to the base "
        "to obtain the record address. Both stages of the lookup depend on the original data bank.", "",
        "The next higher list address determines the physical end of each row. X2 stores stage 04 before 03. "
        "Every record pointer resolves to an aligned record and every record occurs exactly once in the directory. "
        "Some records are selected by code outside the ordinary checkpoint markers. In X1, the Intro "
        "event $0E selects 00/2, a stage setup path selects 00/3 and actor $48 can select 05/2. "
        "The loader listing documents these paths. A table entry alone cannot establish reachability.", "",
        "Verification reads `checkpoints/checkpoints.json` from each default Sandbox package. It compares "
        "the raw record, spawn, camera, signed background position and parameters, exported bounds, "
        "resource selectors, scroll offset and teleport guard. Bounds in a package include the "
        "256 by 224 viewport. In X2, checkpoint 00/1 has signed background X = -352 ($FEA0). "
        "This check does not cover runtime alternative layouts.", "",
        "Programs use short pointers in the table bank. Each nonempty group has a destination count and "
        "a byte width, followed by that many pairs of a destination word and a payload of the given width. "
        "Zero destinations end the list. Only programs selected by these records are included.", "",
        "Addresses, stage codes, selectors, control values and player +$69 are hexadecimal. Checkpoint numbers, "
        "counts, coordinates, limits and guards are decimal. A limit is a camera origin in pixels. "
        "The table shows the initial record copy before stage-specific adjustments.", "",
        "Regenerate with `python -B tools/parity/native_checkpoints.py --write` after setting the "
        "[three ROM paths](../native-code/README.md). Omit `--write` to compare the tracked reports "
        "with a fresh decode. [Range receipts](ranges.json) identify the input revisions.", "",
    ]
    evidence = []
    for game, spec in LAYOUTS.items():
        section, spans = render(game, spec, images[game])
        lines.extend(section)
        evidence.append({"game": game, "romSha1": REVISIONS[game], "ranges": spans})
    return {"README.md": "\n".join(lines), "ranges.json": json.dumps({"entries": evidence}, indent=2) + "\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    files = reports({g: load_game(g) for g in LAYOUTS})
    verify(files, DEST, args.write)
    print(f"Verified {sum(spec.records for spec in LAYOUTS.values())} physical checkpoints in three images.")


if __name__ == "__main__":
    main()

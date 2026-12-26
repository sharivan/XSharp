"""Decode the two-level camera directory, variable rectangles and write selectors."""
import argparse
from collections import Counter, defaultdict
import json
from typing import NamedTuple
from zipfile import ZipFile

from annotated_routines import ROOT, REVISIONS, label, load_game, read, read_note, receipt, verify
from native_events import INDEX, resolve_directory

DEST = ROOT / "docs/parity/native-camera-locks"


class Layout(NamedTuple):
    directory: int
    commands: int
    stages: int
    shift: int


LAYOUTS = {
    "X1": Layout(0x86E4E2, 0x86ECD0, 13, 0),
    "X2": Layout(0x82EBE9, 0x82FAE4, 13, 16),
    "X3": Layout(0x83DE43, 0x83F2CC, 15, 16),
}
EDGES = {0x1E5E: "left", 0x1E60: "right", 0x1E68: "top", 0x1E6E: "bottom"}


class Rectangle(NamedTuple):
    right: int
    left: int
    bottom: int
    top: int
    commands: tuple

    @property
    def placeholder(self):
        return self[:4] == (0x2000,) * 4 and not self.commands


def decode(image, spec):
    """Read all physical rows. Stage order can differ from rectangle order."""
    def word(at):
        return int.from_bytes(read(image, at, 2), "little")

    def target(at):
        return (spec.directory & 0xFF0000) | word(at)

    tables = [target(spec.directory + 2 * stage) for stage in range(spec.stages)]
    if min(tables) != spec.directory + 2 * spec.stages or max(tables) >= spec.commands:
        raise ValueError("Unexpected camera directory boundary")
    # X2's last row is empty. Its address is exactly the first rectangle.
    # X3 stages $0B and $0E share the same row, while $01 owns the first rectangle.
    first = min((target(t) for t in tables if max(tables) <= target(t) < spec.commands), default=None)
    if first is None:
        raise ValueError("No camera rectangle start")
    limits = sorted(set(tables) | {first})
    rows = {first: []}
    for start, end in zip(limits, limits[1:]):
        if (end - start) % 2:
            raise ValueError(f"Odd camera table size at {label(start)}")
        rows[start] = [target(at) for at in range(start, end, 2)]

    records = {}
    cursor = first
    while cursor < spec.commands:
        start = cursor
        if start + 9 > spec.commands:
            raise ValueError(f"Short camera record at {label(start)}")
        edges = [word(start + 2 * index) for index in range(4)]
        cursor += 8
        data = []
        while cursor < spec.commands:
            selector = read(image, cursor, 1)[0]
            cursor += 1
            if selector == 0:
                break
            data.append(selector)
        else:
            raise ValueError(f"Unterminated camera record at {label(start)}")
        rect = Rectangle(*edges, tuple(data))
        if not rect.placeholder and (rect.right <= rect.left or rect.bottom <= rect.top):
            raise ValueError(f"Invalid rectangle at {label(start)}")
        records[start] = rect

    for start, pointers in rows.items():
        for index, point in enumerate(pointers):
            if point not in records:
                raise ValueError(f"Not a record boundary at {label(start + 2 * index)} → {label(point)}")
    used = Counter(n for r in records.values() for n in r.commands)
    writes = {}
    for n in range(1, max(used, default=0) + 1):
        at = spec.commands + 4 * (n - 1)
        register = word(at)
        value = word(at + 2)
        writes[n] = (at, register, value, EDGES.get(register - spec.shift))
    return tables, rows, records, writes


def map_markers(catalog, tables, rows, records):
    markers = defaultdict(list)
    for level in catalog["levels"]:
        stage = level["stage"]
        for event in level["placements"]:
            if event["eventId"] != "00":
                continue
            index = int(event["sourceParameter"], 16)
            row = rows[tables[stage]]
            if not 0 <= index < len(row):
                raise ValueError(f"Unknown camera entry {stage:02X}/{index:02X}")
            address = row[index]
            rect = records[address]
            if rect.placeholder:
                raise ValueError(f"Placed empty camera record at {label(address)}")
            markers[stage, index].append((event["x"], event["y"]))
    return markers


def check_entities(game, level, tables, rows, records, entities):
    """Compare in stream order, including duplicates and uncentered entry points."""
    stage = level["stage"]
    locks = [e for e in entities if e["ClassName"] == "trigger_camera_lock"]
    placed = [e for e in level["placements"] if e["eventId"] == "00"]
    if len(locks) != len(placed):
        raise ValueError(f"Wrong lock count in {game}/{stage:02X}")
    outside = 0
    for item, marker in zip(locks, placed):
        index = int(marker["sourceParameter"], 16)
        record = records[rows[tables[stage]][index]]
        props = item["Properties"]
        box = props.get("boundingBox", props.get("boudingBox"))
        origin = tuple(int(box["origin"][k]) for k in "xy")
        left, top = (origin[i] + int(box["mins"][k]) for i, k in enumerate("xy"))
        right, bottom = (origin[i] + int(box["maxs"][k]) for i, k in enumerate("xy"))
        if (right, left, bottom, top) != record[:4]:
            raise ValueError(f"Different lock region at {game}/{stage:02X}/{index:02X}")
        x, y = marker["x"], marker["y"]
        outside += int(not (left <= x < right and top <= y < bottom))
        offset = props.get("CameraEntryOffset")
        if not offset or tuple(origin[i] + int(offset[k]) for i, k in enumerate("xy")) != (x, y):
            raise ValueError(f"Different camera marker at {game}/{stage:02X}/{index:02X}")
    return outside


def verify_entities(game, catalog, tables, rows, records, root):
    outside = 0
    for level in catalog["levels"]:
        stage = level["stage"]
        alternative = game == "X3" and stage == 14
        with ZipFile(root / ("11.xlevel" if alternative else f"{stage:02d}.xlevel")) as archive:
            if alternative:
                entities = json.loads(archive.read("events/vile-alive.json"))["entities"]
            else:
                entities = json.loads(archive.read("entities/entities.json"))
        outside += check_entities(game, level, tables, rows, records, entities)
    return outside


def render(game, catalog, image):
    layout = LAYOUTS[game]
    root = ROOT / "XSharp.LevelSandbox/Assets/Levels" / game
    _, counts = resolve_directory(game, image, catalog, root)
    tables, rows, records, writes = decode(image, layout)
    markers = map_markers(catalog, tables, rows, records)
    if sum(map(len, markers.values())) != sum(counts[0].values()):
        raise ValueError("Missing lock placement")
    outside = verify_entities(game, catalog, tables, rows, records, root)
    references = defaultdict(list)
    placements = Counter()
    for stage, start in enumerate(tables):
        for index, address in enumerate(rows[start]):
            references[address].append(f"{stage:02X}/{index:02X}")
            placements[address] += len(markers.get((stage, index), []))
    spans = [receipt(image, layout.directory, layout.commands - layout.directory)]
    if writes:
        spans.append(receipt(image, layout.commands, 4 * len(writes)))
    summary = (sum(map(len, rows.values())), len(records), sum(r.placeholder for r in records.values()),
               sum(placements.values()), sum(bool(n) for n in placements.values()), outside, len(writes))
    lines = [
        f"# {game} camera lock pointers and records", "",
        "[Directory format](README.md) · "
        f"[Assembly](../native-code/{game.lower()}/{game.lower()}-event-00.md)", "",
        "## Stage directory", "",
        "| Stage | Pointer | Table | Words | Placed markers |",
        "| --- | --- | --- | ---: | ---: |"
    ]
    for stage, table in enumerate(tables):
        lines.append(f"| `{stage:02X}` | `{label(layout.directory + 2 * stage)}` | "
                     f"`{label(table)}` | {len(rows[table])} | {counts[0][stage]} |")
    lines += ["", "## Selectors", "", "Markers give event coordinates before admission checks. "
              "The absence of a marker means that the stream has no placement at this selector.", "",
              "| Stage/ID | Stored at | Rectangle | Markers (X, Y) |", "| --- | --- | --- | --- |"]
    for stage, table in enumerate(tables):
        for index, address in enumerate(rows[table]):
            coords = ", ".join(f"({x}, {y})" for x, y in markers.get((stage, index), ())) or "—"
            lines.append(f"| `{stage:02X}/{index:02X}` | `{label(table + index * 2)}` | "
                         f"`{label(address)}` | {coords} |")
    lines += ["", "## Physical records", "",
              "| Address | Stage/ID | Markers | Right | Left | Bottom | Top | Commands |",
              "| --- | --- | ---: | ---: | ---: | ---: | ---: | --- |"]
    used = Counter()
    for address, rect in records.items():
        used.update(rect.commands)
        refs = ", ".join(f"`{k}`" for k in references[address]) or "—"
        commands = " ".join(f"`{n:02X}`" for n in rect.commands)
        if rect.placeholder:
            commands = "Empty rectangle"
        lines.append(f"| `{label(address)}` | {refs} | {placements[address]} | {rect.right} | "
                     f"{rect.left} | {rect.bottom} | {rect.top} | {commands or '—'} |")
    lines += ["", "## Write commands", "",
              "| ID | Address | WRAM | Word | Edge | Record uses |",
              "| --- | --- | --- | --- | --- | ---: |"]
    for n, (address, register, value, edge) in writes.items():
        lines.append(f"| `{n:02X}` | `{label(address)}` | `{register:04X}` | `{value:04X}` "
                     f"| {edge or 'Other'} | {used[n]} |")
    return "\n".join(lines + [""]), summary, spans


def reports(images):
    lines = [
        "# Camera lock tables and placements", "",
        "The table contains a short pointer per stage. At the selected row a second array of words "
        "uses the source parameter as its index. Both words use the data bank selected by the handler. "
        "The two levels use absolute low words in that bank. Stages and selectors are hexadecimal. "
        "Coordinates, sizes and counts are decimal.", "",
        "At offsets +0, +2, +4 and +6 each record holds the right, left, bottom and top edges as "
        "little-endian words. From +8, one-byte command IDs select writes in the order they occur. "
        "Zero ends the list. A nonzero ID selects `base + 4 × (ID − 1)`. The first word is a WRAM "
        "destination and the next word is the value. The reported table spans through the largest "
        "referenced ID, including any holes. A zero use count says only that no decoded rectangle selects it.", "",
        "The coordinate tests admit left and top, excluding right and bottom. The event marker can "
        "lie outside that area. Preserve its coordinates even when editing the rectangle. Camera limit "
        "writes set origin coordinates. For a 256 by 224 viewport the exported maximum edges add 256 "
        "and 224 respectively. X2 and X3 store the four limit words 16 bytes above their X1 addresses.", "",
        "A stage table ends at the next distinct table address or the first rectangle. Rectangle storage "
        "is contiguous up to the write table. The validator checks variable lengths, alignment and "
        "pointer boundaries independently of placement counts. A physical word can be shared between "
        "stages. Several words can name one record and a marker can recur. Each count below is taken "
        "at its own level of indirection.", "",
        "| Game | Selector words | Rectangles | Empty | Markers | Distinct placed rectangles | Markers outside | Write pairs |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |"
    ]
    evidence = []
    files = {}
    for cat in read_note(INDEX)["games"]:
        game = cat["game"]
        filename = f"{game.lower()}.md"
        content, stats, spans = render(game, cat, images[game])
        files[filename] = content
        lines.append(f"| [{game}]({filename}) | " + " | ".join(str(value) for value in stats) + " |")
        evidence.append({"game": game, "romSha1": REVISIONS[game], "ranges": spans})
    lines += [
        "", "## Distinct cases", "",
        "- X1 stage `0B` selectors `0F` and `10` refer to the same rectangle as `0C/00`. "
        "Stage `0B` selector `09` also writes outside the camera structure.",
        "- X2 stage `0C` has an empty pointer row. Stage `08` selector `2D` references the unplaced "
        "rectangle at `82:F846`. It spans X from 96 to 160 and Y from 672 to 704.",
        "- X3 stage `0E` shares the `0B` selector row. The earliest rectangle belongs to stage `01`. "
        "Four bounds of `2000` and a zero terminator mark a row with no area or writes. "
        "There are 14 such rows and ten additional nonempty rectangles with no corresponding placement. "
        "Use of these rows outside the stage streams remains unverified.", "",
        "The check compares all trigger rectangles in stream order and verifies the "
        "entry coordinates by adding `CameraEntryOffset` to the entity origin in all three games. "
        "The X1 stage `0A` placements at (4704, 144) illustrate why matching by position alone "
        "would lose a lock. The [source streams](../native-placements/README.md) keep both records. "
        "This verification does not simulate slot admission or retirement.", "",
        "See the [event inventory](../native-events/README.md) for the package comparison. "
        "Set the [local ROM paths](../native-code/README.md). Run `python -B tools/parity/native_camera_locks.py "
        "--write` to update the reports and [range hashes](ranges.json), or omit `--write` to check them.", ""
    ]
    files["README.md"] = "\n".join(lines)
    files["ranges.json"] = json.dumps({"entries": evidence}, indent=2) + "\n"
    return files


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    files = reports({game: load_game(game) for game in LAYOUTS})
    verify(files, DEST, args.write)
    print("Verified camera lock records in all three images and all 41 event streams.")


if __name__ == "__main__":
    main()

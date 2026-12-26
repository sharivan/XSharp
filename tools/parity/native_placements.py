"""Decode each stage's event directory and compare every source row with the exported metadata."""
import argparse
from collections import Counter
from dataclasses import dataclass
import json
from struct import Struct
from zipfile import ZipFile

from annotated_routines import ROOT, REVISIONS, label, load_game, read, receipt, verify


DIRECTORIES = {"X1": 0x8582C2, "X2": 0x29D3D1, "X3": 0x3CCE4B}
LEVELS = ROOT / "XSharp.LevelSandbox/Assets/Levels"
DEST = ROOT / "docs/parity/native-placements"
SLOTS = 16
RECORD = Struct("<BHBBH")


@dataclass(frozen=True)
class Placement:
    address: int
    column: int
    index: int
    kind: int
    selector: int
    parameter: int
    x: int
    y: int
    match: int
    flags: int

    def exported(self):
        return {"index": self.index, "type": self.kind, "id": self.selector, "subtype": self.parameter,
                "x": self.x, "y": self.y, "match": self.match, "flags": self.flags}


def decode_stream(data, start):
    """Consume one list. The byte after the final group repeats its header."""
    placements = []
    previous = 0xFF
    pos = 0
    while pos < len(data):
        column = data[pos]
        pos += 1
        if column == previous:
            return placements, pos
        if previous != 0xFF and column < previous:
            raise ValueError(f"Unordered column at {label(start + pos - 1)}")
        previous = column
        while True:
            if pos + RECORD.size > len(data):
                raise ValueError(f"Truncated placement at {label(start + pos)}")
            header, y, selector, parameter, position = RECORD.unpack_from(data, pos)
            if (position & 0x1FFF) >> 5 != column:
                raise ValueError(f"Placement outside its source column at {label(start + pos)}")
            placements.append(Placement(start + pos, column, len(placements), header & 3, selector,
                                        parameter, position & 0x1FFF, y, header >> 2, position >> 13))
            pos += RECORD.size
            if position & 0x8000:
                break
    raise ValueError(f"Missing repeated header at end of {label(start)}")


def decode_directory(image, base):
    raw = read(image, base, SLOTS * 2)
    starts = [(base & 0xFF0000) | int.from_bytes(raw[i:i + 2], "little") for i in range(0, len(raw), 2)]
    if starts[0] != base + len(raw) or any(a >= b for a, b in zip(starts, starts[1:])):
        raise ValueError(f"Unexpected directory bounds at {label(base)}")
    sections = []
    for stage, start in enumerate(starts):
        end = starts[stage + 1] if stage + 1 < SLOTS else (start | 0xFFFF) + 1
        rows, length = decode_stream(read(image, start, end - start), start)
        if stage + 1 < SLOTS and start + length != end:
            raise ValueError(f"Stream boundary differs at {label(start)}")
        sections.append((start, length, rows))
    return sections


def selector_anchor(family, selector):
    # The same selector number can belong to several independent dispatch tables.
    return f"family-{family}-selector-{selector:02x}"


def stream_location(game, stage):
    if game == "X3" and stage == 14:
        return "11.xlevel", "events/vile-alive.json"
    return f"{stage:02d}.xlevel", "events/native.json"


def read_events(root, game, stage):
    package, key = stream_location(game, stage)
    with ZipFile(root / game / package) as archive:
        if archive.namelist().count(key) != 1:
            raise ValueError(f"Expected a single {key} in {game}/{package}")
        data = json.loads(archive.read(key))
    if key != "events/native.json":
        if data["stageId"] != stage:
            raise ValueError(f"Wrong secondary stage in {package}")
        data = data["events"]
    return data


def verify_events(game, stage, rows, exported):
    if not isinstance(exported, list) or len(exported) != len(rows):
        raise ValueError(f"Changed event count at {game}/{stage:02X}")
    for row, event in zip(rows, exported):
        expected = row.exported()
        if event != expected or not all(type(value) is int for value in event.values()):
            raise ValueError(f"Different event at {game}/{stage:02X} row {row.index} "
                             f"({label(row.address)}). Expected {expected}, got {event}")


def reports(images, root=LEVELS):
    overview = [
        "# Stage event streams", "",
        "Read the 16 words from the directory in each USA image. Each word points into the "
        "same bank. The first stream follows the 32-byte directory. The next word bounds "
        "the preceding stream. The last slot ends at its terminator. Empty slots start "
        "with `FF`. No padding or bytes beyond the terminator are included in the hashes.", "",
        "A list starts with an 8-bit column number. Consume seven-byte records until bit 15 "
        "of the position word is set. The next byte introduces another column or repeats "
        "the current column to end the list. In the three images every record satisfies "
        "`column = floor(x / 32)`. Preserve source order inside a column, even when multiple "
        "events share the same coordinates.", "",
        "| Relative byte | Width | Interpretation |",
        "| --- | --- | --- |",
        "| +0 | 1 | Low two bits select the dispatch family. Bits 2–7 give the match field. |",
        "| +1 | 2 | Y coordinate, unsigned little-endian. |",
        "| +3 | 1 | Selector within the family. |",
        "| +4 | 1 | Parameter consumed according to the selector. |",
        "| +5 | 2 | X in bits 0–12. The three upper bits form the flags field. Bit 15 ends the column. |",
        "",
        "The parameter is source metadata. For example, family `00` selector `0B` stores a "
        "single bit per Heart Tank. See the stage masks below. The former import path "
        "replaced all of them with `04` to pick an editor sprite. Twenty-one of the 24 masks "
        "differed. Sprite selection now leaves the original byte intact.", "",
        "| Game | Stage 01 | 02 | 03 | 04 | 05 | 06 | 07 | 08 |",
        "| --- | --- | --- | --- | --- | --- | --- | --- | --- |"
    ]
    summary = [
        "## Directory and placement totals", "",
        "| Game | Pointer array | Groups | Type 0 | Type 1 | Type 2 | Type 3 | Records |",
        "| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |"
    ]
    files = {}
    entries = []
    for game, base in DIRECTORIES.items():
        image = images[game]
        sections = decode_directory(image, base)
        page = [
            f"# {game} stage event directory", "",
            f"[Record format](README.md). The 16 pointers start at `{label(base)}`. "
            "Stages, columns, selectors, parameters, flags and bus addresses use hexadecimal. "
            "Package file names, row indices, counts and coordinates use decimal. "
            "Select an ID to follow its dispatch word to the bridge, handler and annotated code. "
            "A dash marks an unused directory slot. Counts for empty package streams remain zero.", "",
            "| Stage | Pointer | Target | Bytes | Rows | Stream |",
            "| --- | --- | --- | ---: | ---: | --- |"
        ]
        lists = []
        spans = [receipt(image, base, SLOTS * 2)]
        counts = Counter()
        groups = 0
        masks = {}
        for stage, (start, length, rows) in enumerate(sections):
            spans.append(receipt(image, start, length))
            used = stage < (15 if game == "X3" else 13)
            stream = "/".join(stream_location(game, stage)) if used else "—"
            page.append(f"| [`{stage:02X}`](#stage-{stage:02x}) | `{label(base + stage * 2)}` | "
                        f"`{label(start)}` | {length} | {len(rows)} | {stream} |")
            if used:
                verify_events(game, stage, rows, read_events(root, game, stage))
            elif rows:
                raise ValueError(f"Unmapped stage at {game}/{stage:02X}")
            lists.extend(["", f"## Stage {stage:02X}", ""])
            if not rows:
                lists.append("Empty stream.")
                continue
            lists += ["| Index | Record | Column | Type | ID | Parameter | X | Y | Match | Flags |",
                      "| ---: | --- | --- | --- | --- | --- | ---: | ---: | --- | --- |"]
            for row in rows:
                counts[row.kind] += 1
                groups += int(bool(row.flags & 4))
                if row.kind == 0 and row.selector == 0x0B:
                    if stage in masks:
                        raise ValueError(f"Multiple Heart Tanks at {game}/{stage:02X}")
                    masks[stage] = row.parameter
                anchor = selector_anchor(row.kind, row.selector)
                target = f"../native-dispatch/{game.lower()}.md#{anchor}"
                lists.append(f"| {row.index} | `{label(row.address)}` | `{row.column:02X}` | {row.kind} | "
                             f"[`{row.selector:02X}`]({target}) | `{row.parameter:02X}` | {row.x} | {row.y} | "
                             f"`{row.match:02X}` | `{row.flags:X}` |")
        if set(masks) != set(range(1, 9)) or set(masks.values()) != {1 << n for n in range(8)}:
            raise ValueError(f"Unexpected Heart Tank masks for {game}")
        files[game.lower() + ".md"] = "\n".join(page + lists) + "\n"
        overview.append(f"| {game} | " + " | ".join(f"`{v:02X}`" for v in masks.values()) + " |")
        summary.append(f"| [{game}]({game.lower()}.md) | `{label(base)}` | {groups} | {counts[0]} | "
                       f"{counts[1]} | {counts[2]} | {counts[3]} | {sum(counts.values()):,} |")
        entries.append({"game": game, "romSha1": REVISIONS[game], "ranges": spans})
    files["README.md"] = "\n".join(overview + [""] + summary + [
        "",
        "The import reads the same tables as `MegaEDXCore/MegaEDX/MMXCore.cs`. The independent "
        "decoder compares each field, including the index, with the 41 streams in the 40 Sandbox "
        "packages. Stage `0E` in X3 resides in `11.xlevel` under `events/vile-alive.json`. "
        "See the [type 2 slot index](../native-events/README.md) and [camera record tables]"
        "(../native-camera-locks/README.md) for subsequent interpretation. Static placement "
        "does not imply that the associated actor is active.", "",
        "## Look up a record, instruction or field", "",
        "Run from XSharp with the [local image paths](../native-code/README.md) configured. "
        "The commands return JSON. Event numbers and stage arguments are zero-based. "
        "Use a `0x` prefix for hexadecimal indices. A CPU address is always hexadecimal.", "",
        "```shell",
        "python -B tools/parity/native_lookup.py X1 --event 0x0A 61",
        "python -B tools/parity/native_lookup.py X1 --bus 81:F69B",
        "python -B tools/parity/native_lookup.py X1 --dp 0x0B --review x1-camera-lock",
        "```", "",
        "For Sigma II the stage word at `85:82D6` selects `85:A067`. Record 61 at "
        "`85:A242` uses the word at `80:F5B0`. Its bridge at `80:F5F6` calls `81:F69B`. "
        "Record 62 uses the same coordinates and handler with a different region number. "
        "The event lookup checks every row in the package stream before following the pointer. "
        "An immediate return yields a bridge with a null long operand and target.", "",
        "The bus lookup follows direct control transfers, verified pointers and instruction "
        "operands, including the reviewed code copied to WRAM. A direct-page lookup matches "
        "the literal operand of an unindexed, non-indirect access. The active direct page "
        "depends on the caller. Use the attached field descriptions in their own review "
        "context. Indexed and indirect accesses need further runtime information.", "",
        "Configure the [local image paths](../native-code/README.md). Use "
        "`python -B tools/parity/native_placements.py --write` to regenerate these pages and "
        "[range hashes](ranges.json). Omit `--write` for a read-only check.", ""
    ])
    files["ranges.json"] = json.dumps({"entries": entries}, indent=2) + "\n"
    return files


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    files = reports({game: load_game(game) for game in REVISIONS})
    verify(files, DEST, args.write)
    print("Verified the event directories and 41 exported streams.")


if __name__ == "__main__":
    main()

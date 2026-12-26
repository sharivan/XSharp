"""Verify indexed 65C816 object dispatch against the three supported USA images."""
import argparse
from collections import Counter, defaultdict
from dataclasses import dataclass
import json

from annotated_routines import (ROOT, SOURCE, REVISIONS, address, label, load_game, offset,
                                read, read_note, receipt, verify, walk)
from native_placements import DIRECTORIES, decode_directory, selector_anchor

DEST = ROOT / "docs/parity/native-dispatch"


@dataclass(frozen=True)
class Dispatch:
    table: int
    callers: tuple
    family: int | None = None


# The first four directories per game correspond to selectors in the seven-byte
# event record. Other object pools have their own callers and selector spaces.
DISPATCH = {
    "X1": [
        Dispatch(0x80F336, (0x80D358,), 0),
        Dispatch(0x80F3CF, (0x80D36F, 0x80D396), 1),
        Dispatch(0x80F5B0, (0x80D3C1, 0x80D3E2), 2),
        Dispatch(0x80F8F3, (0x80D55A,), 3),
        Dispatch(0x80F6A5, (0x80D44D,)),
        Dispatch(0x80F793, (0x80D4FD,)),
    ],
    "X2": [
        Dispatch(0x80F59A, (0x80D005,), 0),
        Dispatch(0x80F653, (0x80D01C, 0x80D043), 1),
        Dispatch(0x80F838, (0x80D06E, 0x80D08F), 2),
        Dispatch(0x80FB8E, (0x80D225,), 3),
        Dispatch(0x80F90D, (0x80D104,)),
        Dispatch(0x80F9EA, (0x80D157,)),
        Dispatch(0x80FA37, (0x80D1BE,)),
    ],
    "X3": [
        Dispatch(0x80F49B, (0x80DB04,), 0),
        Dispatch(0x80F527, (0x80DB1B, 0x80DB42), 1),
        Dispatch(0x80F6CF, (0x80DB6D, 0x80DB8E), 2),
        Dispatch(0x80FA2F, (0x80DD24,), 3),
        Dispatch(0x80F7A8, (0x80DC03,)),
        Dispatch(0x80F8A4, (0x80DC56,)),
        Dispatch(0x80F8D8, (0x80DCBD,)),
    ],
}


@dataclass(frozen=True)
class Slot:
    address: int
    bridge: int
    target: int | None


def decode(image, spec):
    """Verify the caller first. A valid suffix of a directory is not another table."""
    bank = spec.table & 0xFF0000
    if not spec.callers:
        raise ValueError("Missing dispatch caller")
    for pc in spec.callers:
        opcode = 0xFC if spec.family in (1, 2) else 0x7C
        raw = read(image, pc - 4, 7)
        if (pc & 0xFF0000 != bank or raw[:4] != b"\xA5\x0A\x0A\xAA" or raw[4] != opcode
                or int.from_bytes(raw[5:], "little") != spec.table & 0xFFFF):
            raise ValueError(f"Wrong dispatch sequence at {label(pc)}")
    first = bank | int.from_bytes(read(image, spec.table, 2), "little")
    size = first - spec.table
    if not 0 < size <= 0x100 or size % 2:
        raise ValueError(f"Bad word table at {label(spec.table)}")
    raw = read(image, spec.table, size)
    slots = []
    for i in range(0, size, 2):
        bridge = bank | int.from_bytes(raw[i:i + 2], "little")
        if bridge < first:
            raise ValueError(f"Bridge inside directory at {label(spec.table + i)}")
        if read(image, bridge, 1) == b"\x60":
            target = None
        else:
            call = read(image, bridge, 5)
            if call[0] != 0x22 or call[-1] != 0x60:
                raise ValueError(f"Expected JSL followed by RTS at {label(bridge)}")
            target = int.from_bytes(call[1:4], "little")
            read(image, target, 1)
        slots.append(Slot(spec.table + i, bridge, target))
    return slots


def owners(images, targets, source=SOURCE):
    """Link to a review only when the handler is a decoded instruction start."""
    result = {game: defaultdict(set) for game in images}
    for path in sorted(source.glob("*.json")):
        note = read_note(path)
        game = note["game"]
        if game not in images:
            continue
        for block in note["blocks"]:
            for op in walk(images[game], address(block["at"]), block["count"],
                           block["m"], block["x"], block["notes"]):
                site = offset(op.bus)
                if site in targets[game]:
                    result[game][site].add(note["id"])
    return result


def render_callers(spec):
    opcode = "JSR" if spec.family in (1, 2) else "JMP"
    rows = ["```asm"]
    for pc in spec.callers:
        rows.extend([
            f"{label(pc - 4)}  LDA $0A          ; Read this slot's selector from direct page.",
            f"{label(pc - 2)}  ASL A            ; Two bytes per table word.",
            f"{label(pc - 1)}  TAX              ; X now holds the byte offset.",
            f"{label(pc)}  {opcode} (${spec.table & 0xFFFF:04X},X)    ; The word selects a same-bank bridge."
        ])
    return rows + ["```", ""]


def links(game, target, notes):
    if target is None:
        return "`RTS`"
    sites = sorted(notes.get(offset(target), ()))
    name = f"`{label(target)}`"
    if not sites:
        return name
    return " ".join(f"[{name if i == 0 else str(i + 1)}](../native-code/{game.lower()}/{owner}.md)"
                    for i, owner in enumerate(sites))


def index_events(image, game, decoded):
    counts = defaultdict(Counter)
    for stage, (_, _, rows) in enumerate(decode_directory(image, DIRECTORIES[game])):
        for event in rows:
            if event.kind not in decoded or event.selector >= len(decoded[event.kind]):
                raise ValueError(f"Out-of-range selector at {label(event.address)}")
            counts[event.kind, event.selector][stage] += 1
    return counts


def summarize(slots, notes):
    ids = {offset(row.target) for row in slots if row.target is not None}
    return (len(slots), sum(row.target is None for row in slots), len(ids),
            sum(bool(notes.get(site)) for site in ids))


def reports(images):
    decoded = {g: [(spec, decode(image, spec)) for spec in DISPATCH[g]] for g, image in images.items()}
    targets = {g: {offset(s.target) for _, slots in tables for s in slots if s.target is not None}
               for g, tables in decoded.items()}
    reviewed = owners(images, targets)
    overview = [
        "# Object dispatch tables", "",
        "Each jump reads the selector at direct page offset `+$0A`, doubles it and indexes "
        "a word in the program bank. Each first word also identifies the end of the table. "
        "The code at the selected address either returns immediately or calls a 24-bit "
        "target and returns. Distinct words may point to the same bridge. Distinct bridges "
        "may call the same target. The per-game totals count each physical target once.", "",
        "Follow a target link to its annotated assembly, fields and pointer references. "
        "Links mean that the target is a verified instruction start. They establish neither "
        "coverage of every branch nor frame parity. A bare address needs a review. "
        "A return-only slot has no long-call target.", "",
        "| Game | Tables | Dispatch sites | Words | Immediate returns | Targets | Linked |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: |"
    ]
    files = {}
    evidence = []
    for game, tables in decoded.items():
        image = images[game]
        notes = reviewed[game]
        assigned = {spec.family: rows for spec, rows in tables if spec.family is not None}
        if set(assigned) != {0, 1, 2, 3}:
            raise ValueError(f"Missing event directory in {game}")
        placements = index_events(image, game, assigned)
        flat = [s for _, rows in tables for s in rows]
        total = summarize(flat, notes)
        overview.append(f"| [{game}]({game.lower()}.md) | {len(tables)} | "
                        f"{sum(len(spec.callers) for spec, _ in tables)} | " +
                        " | ".join(str(v) for v in total) + " |")
        lines = [
            f"# {game} dispatch words and handlers", "",
            "[Index](README.md). Stage and selector numbers are hexadecimal. "
            "Counts reflect static placements in the [stage event streams]"
            f"(../native-placements/{game.lower()}.md). Other pools do not index these records directly.", ""
        ]
        spans = {}
        for spec, rows in tables:
            spans[spec.table] = len(rows) * 2
            for pc in spec.callers:
                spans[pc - 4] = 7
            caption = f"Event family {spec.family}" if spec.family is not None else "Object pool"
            count, immediate, unique, linked = summarize(rows, notes)
            lines.extend([
                f"## {caption} at {label(spec.table)}", "",
                f"{count} words, {immediate} immediate returns, {linked} of {unique} distinct targets linked.", "",
                *render_callers(spec),
                "| ID | Word | Bridge | Long operand | Target | Same target IDs | Stage × count |",
                "| --- | --- | --- | --- | --- | --- | --- |"
            ])
            aliases = defaultdict(list)
            for i, row in enumerate(rows):
                if row.target is not None:
                    aliases[offset(row.target)].append(i)
            for i, row in enumerate(rows):
                spans[row.bridge] = 5 if row.target is not None else 1
                where = f"`{label(row.bridge + 1)}`" if row.target is not None else "—"
                shared = aliases[offset(row.target)] if row.target is not None else []
                others = ", ".join(f"`{j:02X}`" for j in shared if j != i)
                stages = placements[spec.family, i]
                uses = ", ".join(
                    f"[`{s:02X}`](../native-placements/{game.lower()}.md#stage-{s:02x}) × {c}"
                    for s, c in sorted(stages.items()))
                anchor = (f'<a id="{selector_anchor(spec.family, i)}"></a>'
                          if spec.family is not None else "")
                lines.append(f"| {anchor}`{i:02X}` | `{label(row.address)}` | `{label(row.bridge)}` | {where} | "
                             f"{links(game, row.target, notes)} | {others or '—'} | {uses or '—'} |")
            lines.append("")
        files[game.lower() + ".md"] = "\n".join(lines)
        evidence.append({"game": game, "romSha1": REVISIONS[game],
                         "ranges": [receipt(image, at, size) for at, size in sorted(spans.items())]})
    overview.extend([
        "",
        "The family 3 addresses agree with the extractor profiles in `EnemyExtractor/RomImage.cs`. "
        "The [family 2 review](../native-events/README.md) also checks the bridge and long operand "
        "inside each detailed handler note. A zero placement count is compatible with runtime creation.", "",
        "Configure the [image paths](../native-code/README.md). Run "
        "`python -B tools/parity/native_dispatch.py --write` to update these pages and the "
        "[range hashes](ranges.json). Omit `--write` to verify them.", ""
    ])
    files["README.md"] = "\n".join(overview)
    files["ranges.json"] = json.dumps({"entries": evidence}, indent=2) + "\n"
    return files


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    files = reports({game: load_game(game) for game in REVISIONS})
    verify(files, DEST, args.write)
    print("Verified the indexed dispatch sites and object tables in all three USA images.")


if __name__ == "__main__":
    main()

"""Verify auxiliary X1 map descriptors through the original column builder, without exporting assets."""
import argparse
from collections import Counter
from hashlib import sha1
import json
from typing import NamedTuple

import annotated_routines as asm
import native_layouts as layouts
from native_probe import M, Probe


DEST = asm.ROOT / "docs/parity/native-aux-maps"
GAMES = tuple(layouts.GAMES)
DESCRIPTOR_LOADS = (0x80B72B, 0x80B735, 0x80B741, 0x80B74B)
ROW_LOADS = (0x80B849, 0x80B853, 0x80B85D, 0x80B867)
LOADS = (0x80B6E5, 0x80B715, *DESCRIPTOR_LOADS, *ROW_LOADS)
PRELOAD_END = {0x0E: 0x80964F, 0x1B: 0x80AC83, 0x23: 0x80A6C8, 0x24: 0x80A8AD}
PATCH = (0x7E2556, 0x7E255A, 0x7E2576, 0x7E257A)


class Setup(NamedTuple):
    start: int
    end: int
    initial: int
    restored: int


# Canonical index, first executed instruction, exclusive end, initial and final $1F7A.
# The $0D input is synthetic. Both temporary selectors use ordinary stage 1.
SETUPS = {
    0x0D: Setup(0x809E00, 0x809E03, 0x0D, 0x0D),
    0x0E: Setup(0x80961E, 0x809633, 1, 1),
    0x1B: Setup(0x80AC1E, 0x80AC33, 1, 1),
    0x23: Setup(0x80A6A4, 0x80A6AC, 0, 0x23),
    0x24: Setup(0x80A895, 0x80A89D, 0, 0x24),
}


class ColumnProbe(Probe):
    """Observe the effective byte addresses, omitting the low direct-page pointer fetches."""

    def __init__(self, image):
        super().__init__(image, db=0x86)
        self.reads = []

    def byte(self, addr):
        if addr >= 0x10000 and self.trace and self.trace[-1] in LOADS:
            self.reads.append((self.trace[-1], addr))
        return super().byte(addr)


def _long(cpu, at):
    return cpu.word(at) | cpu.byte(at + 2) << 16


def _loaded(image, index, pair):
    """Execute the selected caller, both expansions, and the intervening substitution gate."""
    setup = SETUPS[index]
    cpu = ColumnProbe(image)
    cpu.put(0x1F7A, setup.initial)
    cpu.run(setup.start, stop=(setup.end,), limit=300000)
    if (cpu.db, cpu.d, cpu.s, cpu.ix, cpu.m, cpu.byte(0x1F7A)) != (0x86, 0, 0x1FF, 8, 8, setup.restored):
        raise ValueError("Unexpected selector restoration")
    if [pc for pc in cpu.trace if pc in (0x80BAD7, 0x80BB6A, 0x80BC72)] != [
            0x80BAD7, 0x80BB6A, 0x80BC72, 0x80BB6A]:
        raise ValueError("Missing two-layer load")
    for back, layer in enumerate(pair):
        if _long(cpu, 0x0B95 + back * 3) != layer.pointers[3]:
            raise ValueError("Incorrect map pointer")
        layout = layer.layout
        start = 0x7EE800 + back * 0x400
        grid = bytes(cpu.byte(start + 32 * y + x) for y in range(layout.height) for x in range(layout.width))
        base = 0x7EA600 if back else 0x7E2000
        if grid != layout.grid or bytes(cpu.byte(base + i) for i in range(layout.count * 512)) != layer.expanded():
            raise ValueError("Auxiliary scene expansion mismatch")
    return cpu


def _descriptor(base, number):
    if not 0 <= number < layouts.MAP_COUNT:
        raise ValueError("Unsupported auxiliary map number")
    offset = number * 8
    if (base & 0xFFFF) + offset + 8 > 0x10000:
        raise ValueError("Descriptor read would wrap in the current data bank")
    return base + offset


def column(cpu, back, coords, scene, words, base):
    """Check one aligned column from the first placement of a scene. Return only bus addresses."""
    x, y = coords
    if x % 16 or y % 256 or not 0 <= x < 8192 or not 0 <= y < 8192:
        raise ValueError("Expected one aligned column within the 32 by 32 grid")
    camera, entry, stop = (0x1E88, 0x80DF0A, 0x80DF11) if back else (0x1E48, 0x80DE15, 0x80DE1C)
    # Fresh queue. Old X is one band to the right, so the left edge equals X.
    cpu.d = camera
    cpu.p &= ~M
    cpu.put(camera, 1)
    cpu.put(0xA5, 0, 2)
    for off, value in ((5, x), (8, y), (0x22, x + 8), (0x24, y)):
        cpu.put(camera + off, value, 2)
    cpu.reads.clear()
    cpu.run(entry, stop=(stop,), limit=1600)
    if (cpu.db, cpu.d, cpu.s, cpu.m, cpu.ix, cpu.word(0xA5)) != (0x86, camera, 0x1FF, 16, 8, 0x88):
        raise ValueError("Camera contract or transfer length changed")
    grid = (0x7EEC00 if back else 0x7EE800) + (y // 256) * 32 + x // 256
    source = (0x7EA600 if back else 0x7E2000) + 512 * scene + (x // 16 % 16) * 2
    expected = [(0x80B6E5, grid)]
    descriptors = []
    target = (0x5800 if back else 0x5000) + ((x & 256) << 2) + ((x & 240) >> 3)
    for lane, packet in enumerate((0x7EF000, 0x7EF044)):
        if (cpu.byte(packet), cpu.word(packet + 1), cpu.byte(packet + 3)) != (0x81, target + lane, 64):
            raise ValueError("Unexpected column transfer header")
    if len(words) != 16:
        raise ValueError("Expected 16 map words")
    for row, number in enumerate(words):
        start = _descriptor(base, number)
        descriptors.append(start)
        expected.extend((0x80B715, source + 32 * row + j) for j in range(2))
        expected.extend((DESCRIPTOR_LOADS[j // 2], start + j) for j in range(8))
        data = asm.read(cpu.image, start, 8)
        for lane, packet in enumerate((0x7EF004, 0x7EF048)):
            # Each lane holds its two vertically ordered words, separated by two input words.
            payload = bytes(cpu.byte(packet + 4 * row + j) for j in range(4))
            if payload != data[2 * lane:2 * lane + 2] + data[4 + 2 * lane:6 + 2 * lane]:
                raise ValueError("Incorrect descriptor interleaving")
    if expected != cpu.reads:
        raise ValueError("Column read provenance differs from the three-level address calculation")
    return descriptors


def _first_positions(layout):
    for scene in sorted(set(layout.grid)):
        position = layout.grid.index(scene)
        yield scene, (position % layout.width) * 256, (position // layout.width) * 256


def _probe_layer(cpu, back, layer, *, first_only=False):
    records = set()
    for scene, x, y in _first_positions(layer.layout):
        words = layer.map_words(scene)
        for i in range(16):
            records.update(column(cpu, back, (x + 16 * i, y), scene, words[i::16], layer.pointers[3]))
            if first_only:
                return records
    return records


def _preload(cpu, index, pair):
    """Follow each setup through the actual initial row reads. Model drains only at $80:8100."""
    if index not in PRELOAD_END:
        return None
    waits = []

    def drain(p):
        waits.append(p.word(0xA5))
        p.put(0xA5, 0, 2)

    cpu.reads.clear()
    cpu.run(SETUPS[index].end, stop=(PRELOAD_END[index],), hooks={0x808100: drain}, limit=80000)
    calls = [pc for pc in cpu.trace if pc in (0x80B584, 0x80B58D)]
    if calls != ([0x80B584] if index == 0x24 else [0x80B584, 0x80B58D]):
        raise ValueError("Initial preload layers changed")
    if waits != [320] * 7 + ([640] + [320] * 6 if len(calls) == 2 else []) or cpu.word(0xA5) != 320:
        raise ValueError("Unexpected initial queue sizes")
    sources, counts = [], []
    for back in range(len(calls)):
        layer = pair[back]
        x, y = cpu.word(0x1E4D + back * 64), cpu.word(0x1E50 + back * 64)
        if x & 255 or y & 255:
            raise ValueError("Expected a scene-aligned initial camera")
        selected = set()
        for row in reversed(range(16)):
            for col in range(18):
                sx, sy = x // 256 + col // 16, y // 256
                # The original grid is zero-filled outside the stored rectangle.
                layout = layer.layout
                scene = layout.grid[layout.width * sy + sx] if sx < layout.width and sy < layout.height else 0
                start = _descriptor(layer.pointers[3], layer.map_words(scene)[16 * row + col % 16])
                sources.extend((ROW_LOADS[j // 2], start + j) for j in range(8))
                selected.add(start)
        counts.append(dict(layer="BG" if back else "FG", x=x, y=y, reads=16 * 18, unique=len(selected)))
    if cpu.reads != sources:
        raise ValueError("Unexpected descriptor reads in the actual preload")
    return dict(stop=asm.label(cpu.pc), waits=len(waits), layers=counts)


def _weapon_run(image, pair, armor):
    """Replay the scripted camera interval. Isolate unrelated actor sweeps, but keep both cameras."""
    cpu = _loaded(image, 0x1B, pair)
    cpu.put(0x1F99, armor)
    _preload(cpu, 0x1B, pair)
    cpu.d = 0x0E68
    cpu.put(cpu.d + 1, 2)
    hooks = dict.fromkeys((0x80D3F3, 0x80D35B, 0x80D2D3, 0x80D450, 0x80D585), lambda p: None)
    records = {}
    for visit in range(1, 101):
        cpu.put(0xA5, 0, 2)
        cpu.reads.clear()
        cpu.run(0x80ACBA, hooks=hooks, limit=8000)
        # For each low byte in the source map, verify the next four descriptor loads.
        for i, (pc, addr) in enumerate(cpu.reads):
            if pc != 0x80B715 or addr & 1 or addr not in PATCH:
                continue
            if addr in records or 0x80AD88 not in cpu.trace or not cpu.byte(0x1F27):
                raise ValueError("Unexpected camera pass for a patched cell")
            value = cpu.word(addr)
            start = _descriptor(pair[0].pointers[3], value)
            if (cpu.reads[i + 1] != (pc, addr + 1)
                    or cpu.reads[i + 2:i + 10] != [(DESCRIPTOR_LOADS[k // 2], start + k) for k in range(8)]):
                raise ValueError("Patched descriptor does not follow its map word")
            records[addr] = (visit, cpu.word(0x1E4D), cpu.word(0x1E50), value, start)
        if cpu.byte(cpu.d + 2) == 10:
            if set(records) != set(PATCH) or cpu.byte(0x1F27):
                raise ValueError("Missing camera reads before the weapon message")
            return visit, records
    raise ValueError("Camera transition did not finish")


def _weapon_comparison(image, pair):
    end, plain = _weapon_run(image, pair, 0)
    other_end, patched = _weapon_run(image, pair, 2)
    if end != other_end:
        raise ValueError("Armor changed the measured transition length")
    changes = []
    for addr in PATCH:
        visit, x, y, original, before = plain[addr]
        if patched[addr][:3] != (visit, x, y) or patched[addr][3] == original:
            raise ValueError("Camera paths must agree and each replaced ID must differ")
        number, after = patched[addr][3:]
        changes.append(dict(address=asm.label(addr), visit=visit, cameraX=x, cameraY=y,
                            original=f"{original:02X}", patched=f"{number:02X}",
                            before=asm.label(before), after=asm.label(after)))
    return dict(firstStep0A=end, changes=changes), {row[-1] for row in patched.values()}


def _shared_ids(image, pair):
    """Restrict the foreground-pointer comparison to IDs actually used by both layers."""
    fg, bg = pair
    first = {m for scene in set(fg.layout.grid) for m in fg.map_words(scene)}
    second = Counter(m for scene in bg.layout.grid for m in bg.map_words(scene))
    shared = first.intersection(second)
    a, b = fg.pointers[3], bg.pointers[3]
    changed = {k for k in shared if asm.read(image, _descriptor(a, k), 8) != asm.read(image, _descriptor(b, k), 8)}
    witness = None
    if changed:
        width = bg.layout.width
        y, x, number = min((256 * (i // width) + 16 * (j // 16), 256 * (i % width) + 16 * (j % 16), k)
                           for i, scene in enumerate(bg.layout.grid) for j, k in enumerate(bg.map_words(scene))
                           if k in changed)
        witness = dict(x=x, y=y, number=f"{number:03X}", native=asm.label(_descriptor(b, number)),
                       retained=asm.label(_descriptor(a, number)))
    return dict(compared=len(shared), different=len(changed), omitted=len(second) - len(shared),
                cells=sum(second[k] for k in shared), differentCells=sum(second[k] for k in changed),
                first=witness)


def _placed(layer):
    return {_descriptor(layer.pointers[3], m) for scene in set(layer.layout.grid) for m in layer.map_words(scene)}


def _partition(game, image):
    """Count only placed IDs for auxiliary rows. Keep all ordinary descriptor evidence from native_layouts."""
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError(f"Unexpected {game} revision")
    spec = layouts.GAMES[game]
    rows = layouts.pointer_rows(image, spec)
    known, rejected, alias, raw = set(), [], [], {}
    proof = layouts.Footprint(image)
    for i, row in enumerate(rows):
        primary = i < spec.stages or (game == "X3" and i in layouts.VARIANTS.values())
        if game == "X2" and i >= 0x1B:
            for addr in (row[0], row[5]):
                w, h, n = asm.read(image, addr, 3)
                if 1 <= w <= 32 and 1 <= h <= 32 and n:
                    raise ValueError("Review formerly unsupported X2 auxiliary header")
            rejected.append(f"{i:02X}")
            continue
        canonical = rows.index(row)
        if canonical != i:
            if primary:
                raise ValueError("Unexpected duplicate primary row")
            alias.append(dict(selector=f"{i:02X}", canonical=f"{canonical:02X}"))
            continue
        pair = tuple(layouts.read_layer(proof, spec, row, back, descriptors=primary) for back in (False, True))
        if primary:
            known.update(asm.offset(layer.pointers[3] + k * 8) for layer in pair for k in layer.maps)
        else:
            raw[i] = pair
    static = {asm.offset(bus) for pair in raw.values() for layer in pair for bus in _placed(layer)}
    summary = dict(game=game, romSha1=asm.REVISIONS[game], auxiliary=[f"{i:02X}" for i in raw],
                   aliases=alias, rejected=rejected, referenced=len(static), shared=len(static & known),
                   additional=len(static - known))
    return summary, raw, known


def _ranges(image, records, known):
    """Deduplicate mirror addresses and reject partial overlaps before coalescing adjacent records."""
    known = set(known)
    occupied = {pos + k for pos in known for k in range(8)}
    proof = layouts.Footprint(image)
    for bus in sorted(records):
        start = asm.offset(bus)
        if start in known:
            continue
        span = range(start, start + 8)
        if not occupied.isdisjoint(span):
            raise ValueError("Partial overlap between auxiliary and other map descriptors")
        proof.read("map", bus, 8)
        known.add(start)
        occupied.update(span)
    return [dict(row, fileOffset=f"{asm.offset(asm.address(row['address'].replace(':', ''))):06X}")
            for row in proof.ranges()]


def describe(images, *, execute_all=False):
    comparison, records, measured = [], [], set()
    for game in GAMES:
        summary, raw, known = _partition(game, images[game])
        comparison.append(summary)
        if game == "X1":
            pairs, published = raw, known
        elif summary["additional"]:
            raise ValueError(f"New descriptors in {game} require a separate CPU reader")
    if set(pairs) != set(SETUPS):
        raise ValueError("Unexpected X1 auxiliary directory")
    image = images["X1"]
    for index, pair in pairs.items():
        cpu = _loaded(image, index, pair)
        preload = _preload(cpu, index, pair)
        layers = []
        for back, layer in enumerate(pair):
            placed = _placed(layer)
            # $0D only recombines existing map records. Exercise one column of each
            # layer for the pointer split, optionally all without changing receipts.
            sample = index == 0x0D
            if sample and any(asm.offset(bus) not in published for bus in placed):
                raise ValueError("Selector 0D gained a previously unreviewed descriptor")
            first_only = sample and not execute_all
            addresses = _probe_layer(cpu, back, layer, first_only=first_only)
            if (not addresses <= placed) or (not first_only and addresses != placed):
                raise ValueError("Column probe addresses differ from placed descriptors")
            measured.update(addresses)
            scenes = len(set(layer.layout.grid))
            layers.append(dict(layer="BG" if back else "FG", base=asm.label(layer.pointers[3]),
                               scenes=scenes, requiredColumns=1 if sample else 16 * scenes, unique=len(placed)))
        records.append(dict(selector=f"{index:02X}", setup=asm.label(SETUPS[index].start), preload=preload,
                            layers=layers, retainedPointer=_shared_ids(image, pair)))
    transition, extra = _weapon_comparison(image, pairs[0x1B])
    ranges = _ranges(image, measured | extra, published)
    return dict(schemaVersion=1, game="X1", romSha1=asm.REVISIONS["X1"], comparison=comparison,
                selectors=records, weaponTransition=transition, ranges=ranges,
                bytes=sum(span["length"] for span in ranges))


def render(report):
    records = report["selectors"]
    transition = report["weaponTransition"]
    comparison = report["comparison"]
    total = report["bytes"]
    columns = sum(layer["requiredColumns"] for row in records for layer in row["layers"])
    all_columns = 16 * sum(layer["scenes"] for row in records for layer in row["layers"])
    lines = [
        "# Auxiliary map descriptors", "",
        f"The X1 camera reader accounts for **{total:,} additional ROM bytes** beyond the "
        "[stage layout inventory](../native-layouts/README.md). Four descriptors depend on the armor "
        "test in the weapon demonstration. The other descriptors occur in the unmodified grids. "
        "Selector numbers, map IDs and addresses are hexadecimal. Coordinates, counts and lengths are decimal.", "",
        "[Machine-readable checks and SHA-256 receipts](x1.json) · "
        "[Source](../../../tools/parity/native_aux_maps.py) · [Tests](../../../tools/parity/test_native_aux_maps.py)", "",
        "## Additional source ranges", "",
        "| SNES | Headerless file | Bytes | Records |",
        "| --- | --- | ---: | ---: |",
    ]
    for span in report["ranges"]:
        length = span["length"]
        lines.append(f"| {span['address']} | {span['fileOffset']} | {length} | {length // 8} |")
    lines += [
        "", "ID $64 at $99:E738 has no reader in these runs. Its eight bytes stay outside the receipts. "
        "A repeated ID or mirror address earns no second credit. The collision pointer and unselected "
        "cells beyond the measured descriptors are outside this inventory.", "",
        "## Weapon demonstration", "",
        "In [the new-weapon scene](../native-code/x1/x1-shared-80abb0.md), $80:AC1E temporarily adds "
        "$1A to stage one. After the two layers load and $1F7A returns to one, $80:AC35 checks bit "
        "one of $1F99. The set path replaces two pairs of foreground map words. Both trials run the "
        "real $80:ACBA action and both camera passes with zero held input.", "",
        "| Scene word | Visit | Foreground camera | ID clear → set | Descriptor clear → set |",
        "| --- | ---: | --- | --- | --- |",
    ]
    for item in transition["changes"]:
        lines.append(f"| {item['address']} | {item['visit']} | {item['cameraX']}, {item['cameraY']} | "
                     f"{item['original']} → {item['patched']} | {item['before']} → {item['after']} |")
    lines += [
        "", f"Visit one starts in substate zero with D=$0E68. Both paths reach substate $0A on visit "
        f"{transition['firstStep0A']}. Foreground columns start at camera X plus 256 while the "
        "background operation holds $1F27 nonzero. Ending that operation early would skip the "
        "observed reads. Each visit starts with an empty transfer queue. Calls to $80:D3F3, $80:D35B, "
        "$80:D2D3, $80:D450 and $80:D585 are isolated. The measured visits exclude scheduling waits.", "",
        "## Selector callers and initial reads", "",
        "At [the loader](../native-code/x1/x1-shared-80bad7.md), D is zero, DBR is $86 and both "
        "widths are eight bits. The trial uses stage one for the temporary selectors. "
        "The $0D input is synthetic. The sites for $23 and $24 are in "
        "[the opening scene](../native-code/x1/x1-shared-80a676.md). The first column names one "
        "representative per distinct nine-pointer row.", "",
        "| Selector | Start | Layer | Map base | Placed IDs | Required columns | Initial camera | Initial distinct IDs |",
        "| --- | --- | --- | --- | ---: | ---: | --- | ---: |",
    ]
    for row in records:
        initial = {item["layer"]: item for item in row["preload"]["layers"]} if row["preload"] else {}
        for layer in row["layers"]:
            first = initial.get(layer["layer"])
            xy = f"{first['x']}, {first['y']}" if first else "—"
            ids = first["unique"] if first else "—"
            lines.append(f"| {row['selector']} | {row['setup']} | {layer['layer']} | {layer['base']} | "
                         f"{layer['unique']} | {layer['requiredColumns']} | {xy} | {ids} |")
    lines += [
        "", "For the initial preload, each [real layer builder](../native-code/x1/x1-service-80b58d.md) "
        "reads 16 descending rows of 18 cells. The grid outside the stored rectangle is initially zero. "
        "The fixture drains the transfer queue at $80:8100. $80:A8AA calls only the foreground builder "
        "for selector $24. The background pointer is installed, but that initial pass does not use it.", "",
        "## Column checks", "",
        f"The required {columns:,} column tests include one per layer for $0D because all its descriptors "
        f"already belong to ordinary layouts. The extended mode checks all {all_columns:,} columns across "
        "the ten layers, using the first placement of each distinct scene. These synthetic camera "
        "positions test the reader independently of normal scrolling limits.", "",
        "The [camera gate](../native-code/x1/x1-service-80b5e6.md) at $80:DE15 or $80:DF0A enters "
        "with D=$1E48 or $1E88, M16/X8, DBR=$86 and previous X eight pixels greater than current X. "
        "Matching Y prevents a row update. The shared body resolves the scene via $7E:E800 or $7E:EC00, "
        "then a map word at $7E:2000 or $7E:A600 plus 512 × scene and the cell displacement. "
        "Multiplying by eight addresses the descriptor through $0B95 or $0B98. "
        "Loads at $80:B72B, $80:B735, $80:B741 and $80:B74B must read all eight bytes in order. "
        "The test also checks the two interleaved 64-byte payloads, destination words, cursor $0088 "
        "and restored widths and banks. No transfer to a display device is assumed.", "",
        "## Managed pointer comparison", "",
        "[MMXCore.LoadBackground](../../../MegaEDXCore/MegaEDX/MMXCore.cs) updates layout, scene "
        "and block pointers but retains the foreground pMaps. Both the "
        "[compatibility loader](../../../XSharp.RomCompatibility/MMXCoreLoader.cs) and "
        "[exporter](../../../ROMExporter/MegaEDX/MMXCoreLoader.cs) use that field. Compare the "
        "eight-byte records for IDs placed by both layers. Count every occurrence in the background "
        "grid, including repeated scenes. The first witness uses top-to-bottom, left-to-right order.", "",
        "| Selector | Differing IDs / compared | BG-only IDs omitted | Differing positions / compared | "
        "First pixel origin | ID | Native → retained |",
        "| --- | ---: | ---: | ---: | --- | --- | --- |",
    ]
    for row in records:
        stat = row["retainedPointer"]
        if not stat["first"]:
            continue
        first = stat["first"]
        lines.append(f"| {row['selector']} | {stat['different']} / {stat['compared']} | {stat['omitted']} | "
                     f"{stat['differentCells']} / {stat['cells']} | {first['x']}, {first['y']} | "
                     f"{first['number']} | {first['native']} → {first['retained']} |")
    lines += [
        "", "This is a source-level comparison with native descriptor reads. A managed call to one "
        "of these raw rows and a visible background difference remain unverified.", "",
        "## Scope across revisions", "",
        "The comparison starts after ordinary stage and variant rows in the layout inventory. "
        "Exact nine-pointer aliases are grouped before expansion. The X2 header failures stay unresolved. "
        "X3 stages and variants already cover every distinct supported row. Only X1 gains byte receipts.", "",
        "| Game | USA SHA-1 | Distinct auxiliary rows | Aliases | Rejected | Placed descriptors | Already credited |",
        "| --- | --- | ---: | ---: | ---: | ---: | ---: |",
    ]
    for game in comparison:
        lines.append(f"| {game['game']} | `{game['romSha1']}` | {len(game['auxiliary'])} | {len(game['aliases'])} | "
                     f"{len(game['rejected'])} | {game['referenced']} | {game['shared']} |")
    lines += [
        "", "The table counts descriptors before the separate four-cell substitution. These are ROM "
        "read receipts. They leave full scene timing and behavior parity open.", "",
        "Run `python -B tools/parity/native_aux_maps.py` with the three approved images configured. "
        "Add `--execute-all` for every $0D column or `--write` to regenerate the reports.", "",
    ]
    return "\n".join(lines)


def documents(images, *, execute_all=False):
    report = describe(images, execute_all=execute_all)
    return {"README.md": render(report), "x1.json": json.dumps(report, indent=2) + "\n"}


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true", help="Regenerate the report and source receipts")
    parser.add_argument("--execute-all", action="store_true", help="Also exercise all already credited X1 row 0D columns")
    args = parser.parse_args()
    files = documents({game: asm.load_game(game) for game in GAMES}, execute_all=args.execute_all)
    asm.verify(files, DEST, args.write)
    print("Verified auxiliary map data, both camera paths and the X1 weapon-scene substitution.")

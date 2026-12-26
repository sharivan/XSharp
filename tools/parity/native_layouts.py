"""Validate the two SNES scene loaders against XSharp level metadata without exporting assets."""
import argparse
from collections import Counter, defaultdict
from dataclasses import dataclass
from hashlib import sha1, sha256
import json
from struct import pack, unpack
from zipfile import ZipFile

import annotated_routines as asm
from native_placements import LEVELS
from native_probe import Probe

DEST = asm.ROOT / "docs/parity/native-layouts"
SLOTS = 37
STRIDE = SLOTS * 3
KINDS = ("directory", "layout", "scene", "block", "map", "material")
FIELDS = ("layout", "scene", "block", "map", "material",
          "backLayout", "backScene", "backBlock", "backMap")
MAP_COUNT = 0x400  # Managed cache capacity. No mask is applied to a native map word.
VARIANTS = {2: 14, 3: 15, 11: 16}


@dataclass(frozen=True)
class Spec:
    directory: int
    stages: int
    expand: int
    unpack: int
    layer_dp: int
    map_base: int
    review: str


GAMES = {
    "X1": Spec(0x868D24, 13, 0x80BB6A, 0x80BC15, 0xD7, 0x7E2000, "x1-stage-variant"),
    "X2": Spec(0x068888, 13, 0x00B8CD, 0x00B978, 0xD6, 0x7E2800, "x2-service-08cb60"),
    "X3": Spec(0x0689B3, 14, 0x00BD90, 0x00BE3B, 0xD6, 0x7E2800, "x3-stage-variant"),
}


def pointer_rows(image, spec):
    displacements = unpack("<4H", asm.read(image, spec.directory - 8, 8))
    if displacements != (0, 0x400, 0, 0x7EA600 - spec.map_base):
        raise ValueError("Unexpected layer displacement")
    tables = [asm.read(image, spec.directory + STRIDE * i, STRIDE) for i in range(len(FIELDS))]
    return [tuple(int.from_bytes(t[p:p+3], "little") for t in tables) for p in range(0, STRIDE, 3)]


@dataclass(frozen=True)
class Layout:
    width: int
    height: int
    count: int
    size: int
    grid: bytes


def decode(image, bus):
    """Return the exact stream length through the single-byte FF terminator."""
    w, h, n = asm.read(image, bus, 3)
    if not (1 <= w <= 32 and 1 <= h <= 32 and n):
        raise ValueError("Header outside the supported scene grid")
    cursor = 3
    grid = bytearray()
    while True:
        ctrl = asm.read(image, bus + cursor, 1)[0]
        cursor += 1
        if ctrl == 0xFF:
            break
        count = ctrl & 0x7F
        # A byte DEC starting at zero would underflow and run 256 times
        # on the CPU. Such a stream needs review before using this format.
        if not count or len(grid) + count > w * h:
            raise ValueError("Invalid run in layout")
        value = asm.read(image, bus + cursor, 1)[0]
        cursor += 1
        grid.extend((value + (0 if ctrl & 128 else i)) & 255 for i in range(count))
    if len(grid) != w * h or max(grid) >= n:
        raise ValueError("Incorrect scene count or dimensions")
    asm.read(image, bus, cursor)
    return Layout(w, h, n, cursor, bytes(grid))


class Footprint:
    """Retain only exact records selected by table arithmetic. Split across all gaps."""

    def __init__(self, image):
        self.image = image
        self.records = {kind: {} for kind in KINDS}

    def read(self, kind, addr, size):
        raw = asm.read(self.image, addr, size)
        if self.records[kind].setdefault(addr, size) != size:
            raise ValueError("Conflicting lengths for the same record")
        return raw

    def ranges(self):
        for kind, rows in self.records.items():
            start = end = None
            for bus, size in sorted(rows.items()):
                if end is not None and bus < end:
                    raise ValueError(f"Overlapping {kind} at {asm.label(bus)}")
                if end != bus:
                    if start is not None:
                        yield dict(kind=kind, **asm.receipt(self.image, start, end - start))
                    start = bus
                end = bus + size
            if start is not None:
                yield dict(kind=kind, **asm.receipt(self.image, start, end - start))


@dataclass
class Layer:
    pointers: tuple
    layout: Layout
    scenes: tuple
    blocks: dict
    maps: dict
    materials: dict

    def map_words(self, scene):
        """Expand a scene in row-major order without changing the stored 16-bit values."""
        result = [0] * 256
        for i, block in enumerate(self.scenes[scene]):
            j = (i // 8) * 32 + (i % 8) * 2
            words = self.blocks[block]
            result[j:j+2] = words[:2]
            result[j+16:j+18] = words[2:]
        return result

    def expanded(self):
        return b"".join(pack("<256H", *self.map_words(i)) for i in range(self.layout.count))


def read_layer(proof, spec, row, back, *, descriptors=True):
    off = 5 if back else 0
    pointers = row[off:off + 4]
    layout, scene, block, maps = pointers
    parsed = decode(proof.image, layout)
    cap = 0x7EE800 - 0x7EA600 if back else 0x7EA600 - spec.map_base
    if parsed.count * 512 > cap:
        raise ValueError("Scene definitions overflow their layer")
    proof.read("layout", layout, parsed.size)
    grids = tuple(unpack("<64H", proof.read("scene", scene + i * 128, 128)) for i in range(parsed.count))
    indices = {k for cells in grids for k in cells}
    if max(indices) >= 0x2000:
        raise ValueError("Block offset would wrap after three word shifts")
    blocks = {i: unpack("<4H", proof.read("block", block + 8 * i, 8)) for i in sorted(indices)}
    # The loader stops at a 16-bit map ID. Only consider map/material
    # records with a separate, supported structural interpretation.
    used = sorted({m for words in blocks.values() for m in words if m < MAP_COUNT})
    if not descriptors:
        return Layer(pointers, parsed, grids, blocks, {}, {})
    cells = {m: unpack("<4H", proof.read("map", maps + 8 * m, 8)) for m in used}
    materials = {} if back else {m: proof.read("material", row[4] + m, 1)[0] for m in used}
    return Layer(pointers, parsed, grids, blocks, cells, materials)


def exception_rows(spec, layer, back):
    """Include a scene's origin and all grid positions, even for reused blocks."""
    data = layer.layout
    result = []
    positions = defaultdict(list)
    for k, scene in enumerate(data.grid):
        positions[scene].append((k % data.width, k // data.width))
    for scene, blocks in enumerate(layer.scenes):
        for index, block in enumerate(blocks):
            for j, word in enumerate(layer.blocks[block]):
                if word < MAP_COUNT:
                    continue
                x, y = (index % 8) * 2 + j % 2, (index // 8) * 2 + j // 2
                source = layer.pointers[2] + block * 8 + j * 2
                ram = (0x7EA600 if back else spec.map_base) + scene * 512 + y * 32 + x * 2
                pixels = [[sx * 256 + x * 16, sy * 256 + y * 16] for sx, sy in positions[scene]]
                result.append(dict(scene=scene, x=x, y=y, block=block, source=asm.label(source),
                                   fileOffset=f"{asm.offset(source):06X}", wram=asm.label(ram),
                                   word=f"{word:04X}", pixels=pixels))
    return result


def checked_object(items, index, label):
    if type(index) is not int or not 0 <= index < len(items) or items[index]["id"] != index:
        raise ValueError(f"Invalid {label} index {index}")
    return items[index]


def matrix(rows, w, h):
    if len(rows) != h or any(len(row) != w for row in rows):
        raise ValueError("Invalid exported matrix")
    return [x for row in rows for x in row]


def compare_grid(layout, scenes, blocks, name, layer):
    """Traverse package IDs. Reject accidentally treating a package scene ID as a ROM index."""
    info = layer.layout
    if (layout["width"], layout["height"]) != (info.width, info.height):
        raise ValueError(f"Different {name} dimensions")
    grid = matrix(layout["scenes"], info.width, info.height)
    holes = 0
    for index, scene_id in enumerate(grid):
        scene = checked_object(scenes, scene_id, "scene")
        for pos, block_id in enumerate(matrix(scene["blocks"], 8, 8)):
            block = checked_object(blocks, block_id, "block")
            if block["tilemap"] != name:
                raise ValueError("Block belongs to another layer")
            native_id = layer.scenes[info.grid[index]][pos]
            for word, target in zip(layer.blocks[native_id], matrix(block["maps"], 2, 2)):
                if type(target) is not int or target != (word if word < MAP_COUNT else -1):
                    raise ValueError(f"Different exported {name} word at scene {index}, block {pos}")
                holes += word >= MAP_COUNT
    return holes


def compare_descriptors(records, layer):
    if len(records) != MAP_COUNT:
        raise ValueError("Unexpected managed map cache size")
    # The exporter deduplicates by content. Several VRAM IDs may use
    # a single package ID, while each source ID has just one translation.
    translated = {}
    for i, words in layer.maps.items():
        item = checked_object(records, i, "map")
        if i in layer.materials and item["collision"] != layer.materials[i]:
            raise ValueError(f"Material mismatch at map {i}")
        for word, cell in zip(words, matrix(item["cells"], 2, 2)):
            attrs = (word >> 10 & 7, bool(word & 0x2000), bool(word & 0x4000), bool(word & 0x8000))
            if (cell["palette"], cell["upLayer"], cell["mirrored"], cell["flipped"]) != attrs:
                raise ValueError(f"Tile attributes differ at map {i}")
            target = cell["tile"]
            if type(target) is not int or target < 0 or translated.setdefault(word & 1023, target) != target:
                raise ValueError(f"Inconsistent tile reference at map {i}")
    return len(translated)


def check_variant(data, layer):
    info = layer.layout
    if (data["width"], data["height"], bytes(data["grid"])) != (info.width, info.height, info.grid):
        raise ValueError("Variant grid mismatch")
    expected = {str(i): layer.map_words(i) for i in set(info.grid)}
    if data["scenes"] != expected:
        raise ValueError("Variant definitions differ")


def package(root, game, stage, layers):
    path = root / game / f"{stage:02d}.xlevel"
    with ZipFile(path) as archive:
        names = Counter(archive.namelist())

        def get(key):
            if names[key] != 1:
                raise ValueError(f"Expected a single {key} in {path.name}")
            return json.loads(archive.read(key))

        meta = get("level.json")
        if (meta["game"], meta["stageId"], meta["sourceSha1"].lower()) != (game, stage, asm.REVISIONS[game]):
            raise ValueError(f"Package for another stage or revision at {path.name}")
        layouts = get("layouts/layouts.json")
        scenes = get("scenes/scenes.json")
        blocks = get("blocks/blocks.json")
        result = []
        for back, prefix in enumerate(("Foreground", "Background")):
            grid, = [row for row in layouts if row["name"] == prefix + "Layout"]
            name = prefix + "Tilemap"
            records = get("tilemaps/" + name + ".json")
            if records["name"] != name:
                raise ValueError(f"Incorrect tilemap {name}")
            layer = layers[stage][back]
            holes = compare_grid(grid, scenes, blocks, name, layer)
            tiles = compare_descriptors(records["maps"], layer)
            count = len(layer.layout.grid) * 256
            result.append(dict(layer=prefix, positions=count, equalIds=count - holes, omitted=holes,
                               mapRecords=len(layer.maps), materialBytes=len(layer.materials), tileReferences=tiles))
        key = "layouts/variants.json"
        variants = [v for v in get(key) if "original" in v] if names[key] else []
        original = game == "X1" and stage in (2, 4, 6)
        alt = VARIANTS.get(stage) if game == "X3" else None
        if len(variants) != int(original or alt is not None):
            raise ValueError(f"Unexpected native directory variants in {path.name}")
        checked = []
        for v in variants:
            if v["tilemap"] != "ForegroundTilemap" or v.get("directory") != alt:
                raise ValueError("Unexpected layout selector")
            check_variant(v["original"], layers[stage][0])
            checked.append(stage)
            if alt is not None:
                if layers[alt][0].pointers[3] != layers[stage][0].pointers[3]:
                    raise ValueError("Alternate directory has a separate map cache")
                check_variant(v["alternate"], layers[alt][0])
                for back, prefix in enumerate(("Foreground", "Background")):
                    maps = get(f"tilemaps/{prefix}Tilemap.json")["maps"]
                    compare_descriptors(maps, layers[alt][back])
                checked.append(alt)
        return dict(package=f"{game}/{path.name}", layers=result, checkedVariantRows=checked)


def run_layer(image, spec, layer, back, *, probe_factory=Probe):
    """Probe the reviewed subroutine directly, with the three arguments installed by its caller."""
    cpu = probe_factory(image, db=spec.directory >> 16)
    for bus, value in zip((0x10, 0x18, 0x20), layer.pointers[:3]):
        cpu.put(bus, value, 3)
    cpu.put(spec.layer_dp, 2 * int(back), 2)
    info = layer.layout
    base = 0x7EA600 if back else spec.map_base
    grid = 0x7EEC00 if back else 0x7EE800
    cpu.run(spec.expand, limit=200000)

    def memory(addr, size):
        return bytes(cpu.byte(addr + i) for i in range(size))

    if (cpu.m, cpu.ix, cpu.db, cpu.d, cpu.s) != (16, 16, spec.directory >> 16, 0, 0x1FF):
        raise ValueError("Incorrect scene loader exit contract")
    if cpu.trace.count(spec.unpack) != 1 or memory(0x10, 3) != bytes.fromhex("00 F0 7E"):
        raise ValueError("Incorrect layout redirection")
    expected = bytes([info.width, info.height, info.count]) + info.grid
    if memory(0x7EF000, len(expected)) != expected:
        raise ValueError("Incorrect register-driven stream expansion")
    actual_grid = b"".join(memory(grid + 32 * i, info.width) for i in range(info.height))
    if actual_grid != info.grid or memory(base, info.count * 512) != layer.expanded():
        raise ValueError("Expanded WRAM grid or scene differs from the verified blocks")
    # Verify exactly one write to each packed destination, excluding stack and DP scratch.
    extent = {grid + 32 * (i // info.width) + i % info.width for i in range(len(info.grid))}
    extent.update(range(base, base + info.count * 512))
    extent.update(range(0x7EF000, 0x7EF000 + len(expected)))
    writes = [a for a, _ in cpu.writes if a >= 0x2000]
    if len(writes) != len(extent) or set(writes) != extent:
        raise ValueError("Expansion wrote outside the expected buffers or repeated a destination")
    return cpu


def layer_record(spec, layer, back):
    info = layer.layout
    return dict(width=info.width, height=info.height, sceneCount=info.count,
                streamBytes=info.size, runs=(info.size - 4) // 2, placedScenes=len(set(info.grid)),
                blocks=len(layer.blocks), mapRecords=len(layer.maps), materialBytes=len(layer.materials),
                gridSha256=sha256(info.grid).hexdigest(), definitionsSha256=sha256(layer.expanded()).hexdigest(),
                exceptionalCells=exception_rows(spec, layer, back))


def describe(game, image, root=LEVELS, *, execute=False):
    if asm.REVISIONS[game] != sha1(image).hexdigest():
        raise ValueError(f"Unexpected {game} revision")
    spec = GAMES[game]
    proof = Footprint(image)
    proof.read("directory", spec.directory - 8, 8)
    for i in range(len(FIELDS)):
        proof.read("directory", spec.directory + STRIDE * i, STRIDE)
    tables = pointer_rows(image, spec)
    rows, layers, executed = [], {}, set()
    for i, ptrs in enumerate(tables):
        canonical = tables.index(ptrs)
        active = i < spec.stages
        alternate = game == "X3" and i in VARIANTS.values()
        kind = "package" if active else "variant" if alternate else "raw"
        record = dict(index=f"{i:02X}", kind=kind, canonical=f"{canonical:02X}",
                      pointers=dict(zip(FIELDS, map(asm.label, ptrs))))
        rows.append(record)
        if i != canonical:
            if record["kind"] == "package":
                raise ValueError("Review the aliased stage before comparing it")
            continue
        if game == "X2" and i >= 0x1B:
            # These targets fail the header preconditions. Do not follow
            # them using the byte countdown or assume a second format.
            rejected = []
            for bus in (ptrs[0], ptrs[5]):
                width, height, count = asm.read(image, bus, 3)
                if 1 <= width <= 32 and 1 <= height <= 32 and count:
                    raise ValueError("Review formerly invalid X2 layout before expanding")
                rejected.append(dict(width=width, height=height, count=count))
            record["rejectedHeaders"] = rejected
            continue
        pair = tuple(read_layer(proof, spec, ptrs, back, descriptors=active or alternate)
                     for back in (False, True))
        layers[i] = pair
        record["layers"] = [layer_record(spec, layer, bool(back)) for back, layer in enumerate(pair)]
        if game == "X2" and i == 0x0E:
            if ptrs[:4] + ptrs[5:] != tables[5][:4] + tables[5][5:]:
                raise ValueError("Unexpected X2 selector 0E")
            fg = layers[4][0]
            block_bytes = {fg.pointers[2] + k * 8 + j for k in fg.blocks for j in range(8)}
            addresses = {ptrs[4] + k for k in layers[5][0].materials}
            record["hypotheticalMaterialBytesInsideStage04Blocks"] = len(addresses & block_bytes)
        for back, layer in enumerate(pair):
            key = (back, layer.pointers[:3])
            if execute and key not in executed:
                run_layer(image, spec, layer, bool(back))
            executed.add(key)
    packages = [package(root, game, i, layers) for i in range(spec.stages)]
    totals = Counter()
    for stage, entry in enumerate(packages):
        for k, arm in enumerate(entry["layers"]):
            row = rows[stage]["layers"][k]
            if sum(len(cell["pixels"]) for cell in row["exceptionalCells"]) != arm["omitted"]:
                raise ValueError("Exceptional map count differs from the exported grid")
            totals.update({key: value for key, value in arm.items() if key != "layer"})
    ranges = list(proof.ranges())
    positions = set()
    sizes = Counter()
    for span in ranges:
        bus = asm.address(span["address"].replace(":", ""))
        start = asm.offset(bus)
        covered = range(start, start + span["length"])
        if not positions.isdisjoint(covered):
            raise ValueError(f"Overlapping layout evidence in {game} at {asm.label(bus)}")
        positions.update(covered)
        sizes[span["kind"]] += span["length"]
    directories = [dict(field=field, address=asm.label(spec.directory + i * STRIDE),
                        fileOffset=f"{asm.offset(spec.directory + i * STRIDE):06X}")
                   for i, field in enumerate(FIELDS)]
    return dict(game=game, romSha1=asm.REVISIONS[game], directories=directories,
                distinctExpansions=len(executed), ranges=ranges, structuralBytes=dict(sizes),
                packageTotals=dict(totals), rows=rows, packages=packages)



def render_game(data):
    game = data["game"]
    spec = GAMES[game]
    slug = game.lower()
    lines = [
        f"# {game} scene and map references", "",
        f"USA SHA-1 `{data['romSha1']}`. The [annotated expansion](../native-code/{slug}/{spec.review}.md) "
        f"begins at `{asm.label(spec.expand)}` and calls `{asm.label(spec.unpack)}`. DB "
        f"is `{spec.directory >> 16:02X}`. Input D is zero, M and X are eight bits, and "
        f"`{spec.layer_dp:02X}` holds the 16-bit output selector. See the [method and limits](README.md) "
        f"and [spans and pointers]({slug}.json).", "",
        "## Physical directories", "",
        "For raw selector `s` use the base below plus `3 × s`. Each directory has 37 little-endian "
        "long entries. The eight preceding bytes contain two pairs of layer displacements.", "",
        "| Field | SNES address | File offset |", "| --- | --- | --- |",
    ]
    for d in data["directories"]:
        lines.append(f"| {d['field']} | `{d['address']}` | `{d['fileOffset']}` |")
    lines += ["", "## Distinct rows", "",
              "An alias has the same nine pointers as another row. Layers can also share the three "
              "input pointers for expansion. The scene count includes unplaced definitions. Block and "
              "map counts use distinct records. Raw rows have no map or material credit.", "",
              "| Selector(s) | Evidence | Layer | Layout | Grid | Runs | Scenes | Blocks | Maps |",
              "| --- | --- | --- | --- | ---: | ---: | ---: | ---: | ---: |"]
    for row in data["rows"]:
        if row["canonical"] != row["index"]:
            continue
        aliases = ", ".join(r["index"] for r in data["rows"] if r["canonical"] == row["index"])
        for index, prefix in enumerate(("FG", "BG")):
            layout = row["pointers"]["backLayout" if index else "layout"]
            if "rejectedHeaders" in row:
                head = row["rejectedHeaders"][index]
                details = f"{head['width']}×{head['height']} | — | {head['count']} | — | —"
                kind = "rejected header"
            else:
                d = row["layers"][index]
                kind = row["kind"]
                details = (f"{d['width']}×{d['height']} | {d['runs']} | {d['sceneCount']} | "
                           f"{d['blocks']} | {d['mapRecords'] or '—'}")
            lines.append(f"| `{aliases}` | {kind} | {prefix} | `{layout}` | {details} |")
    lines += ["", "## Package comparison", "",
              "File names use decimal stage numbers. Each position holds a map covering 16×16 pixels. "
              "Position counts include repeated scenes. The last column lists foreground directories "
              "also checked against `layouts/variants.json`, in hexadecimal.", "",
              "| Package | FG positions | BG positions | Equal IDs | Empty in export | Variant rows |",
              "| --- | ---: | ---: | ---: | ---: | --- |"]
    for case in data["packages"]:
        fg, bg = case["layers"]
        variants = ", ".join(f"{v:02X}" for v in case["checkedVariantRows"]) or "—"
        lines.append(f"| `{case['package']}` | {fg['positions']:,} | {bg['positions']:,} | "
                     f"{fg['equalIds'] + bg['equalIds']:,} | {fg['omitted'] + bg['omitted']} | {variants} |")
    exceptions = [(row["index"], name, c) for row in data["rows"]
                  for name, layer in zip(("FG", "BG"), row.get("layers", [])) for c in layer["exceptionalCells"]]
    lines += ["", "## Map words outside the managed cache", ""]
    if not exceptions:
        lines += ["Every expanded word in these rows is below `0400`. This does not cover later WRAM edits."]
    else:
        lines += ["The block source is the exact word. WRAM gives the destination after expansion. "
                  "Coordinates are the upper left of a map in the raw grid, in pixels. A source word "
                  "can be used in multiple definitions. No material or tile descriptor is "
                  "assigned by masking the high bits.", "",
                  "| Row | Layer | Scene | Source | File | WRAM | Word | Pixel (x, y) |",
                  "| --- | --- | ---: | --- | --- | --- | --- | --- |"]
        for row, name, c in exceptions:
            coords = ", ".join(f"({x}, {y})" for x, y in c["pixels"]) or "unplaced"
            lines.append(f"| `{row}` | {name} | {c['scene']} | `{c['source']}` | `{c['fileOffset']}` | "
                         f"`{c['wram']}` | `{c['word']}` | {coords} |")
    return "\n".join(lines) + "\n"


def overview(data):
    lines = [
        "# Stage layouts, scene definitions and map references", "",
        "The two native layers use a scene directory with a fixed 32-byte pitch and separate "
        "definition buffers. This audit traces source records and compares the original IDs to the "
        "exported metadata. It does not render a frame or establish scene parity. "
        "Read the [placement tables](../native-placements/README.md) separately for event streams. "
        "A layout selector is not necessarily the event-stage ID.", "",
        "## Structural byte coverage", "",
        "Only the records reached by the documented arithmetic receive spans. Adjacent records of "
        "one kind are combined, never across gaps. The audit rejects overlaps between these types. "
        "The [global coverage table](../../reverse-engineering-coverage.md) deduplicates them against "
        "earlier evidence. Raw selectors outside the stage packages may share a complete row, just "
        "one layer, or layout data without a material table.", "",
        "| Game | Directory | Layout | Scenes | Blocks | Maps | Material | Bytes | Expansions |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for g, report in data.items():
        c = report["structuralBytes"]
        counts = " | ".join(f"{c[k]:,}" for k in KINDS)
        lines.append(f"| [{g}]({g.lower()}.md) | {counts} | {sum(c.values()):,} | {report['distinctExpansions']} |")
    lines += ["", "## CPU and data contract", "",
              "1. The loader uses a three-byte directory index and nine consecutive pointer arrays. "
              "The first four point to the foreground layout, scenes, blocks and maps. The fifth "
              "locates foreground material bytes. Four more supply the background. The layer expansion "
              "uses direct-page pointers `10`, `18` and `20` with a 16-bit selector of zero or two.",
              "2. Width, height and scene count precede a sequence of control and value pairs. "
              "Bit 7 repeats the value. Otherwise each emitted ID increments the byte. The lower "
              "seven bits count the writes. Control `FF` ends the stream without a value. Reject "
              "a zero-length run because a native decrement can underflow where the managed loop "
              "would skip its body. The accepted inputs all fit their stated dimensions.",
              "3. The routine decodes at `7E:F000`, redirects `10` there and places each packed row at "
              "`7E:E800` or `7E:EC00` with a 32-byte stride. A 128-byte scene has 8×8 words indexing "
              "eight-byte blocks. Four words per block in TL, TR, BL, BR order become a 16×16 grid of "
              "map IDs. The foreground starts at `7E:2000` in X1 and `7E:2800` in X2/X3. Background "
              "starts at `7E:A600`. Exit M and X are 16 bits. D, DB and S are preserved.",
              "4. A map in the managed cache indexes four little-endian tile descriptors by `ID × 8`. "
              "Bits 0–9 select the tile, 10–12 the palette, 13 priority, 14 horizontal reflection "
              "and 15 vertical reflection. Foreground ID is also a byte offset from the material "
              "base. The expansion routine itself stops at the map words. A structurally valid "
              "descriptor or material lookup does not establish gameplay access.", "",
              "## What the export preserves", "",
              "The comparison opens `XSharp.LevelSandbox/Assets/Levels` packages in memory, checks "
              "the revision and walks the package-specific scene and block IDs. It checks map "
              "attributes, stable tile ID translations and foreground collision bytes. "
              "`ROMExporter/LevelWriter.cs` deduplicates tiles by contents, so several native "
              "tile IDs can share one package ID. No image or pixel comparison is involved.", "",
              "| Game | Packages | Positions | Equal map IDs | Out-of-cache words exported as −1 | Variant directories |",
              "| --- | ---: | ---: | ---: | ---: | ---: |"]
    for g, report in data.items():
        totals = report["packageTotals"]
        cases = report["packages"]
        variants = sum(len(c["checkedVariantRows"]) for c in cases)
        lines.append(f"| {g} | {len(cases)} | {totals['positions']:,} | {totals['equalIds']:,} | "
                     f"{totals['omitted']} | {variants} |")
    overlap = data["X2"]["rows"][14]["hypotheticalMaterialBytesInsideStage04Blocks"]
    lines += ["", "### Differences for the engine team", "",
              "- `ROMExporter/MegaEDX/MMXCoreLoader.cs` and `XSharp.RomCompatibility/MMXCoreLoader.cs` "
              "both guard `LoadMap` with a 1,024-entry cache. The [forest in X1](x1.md) retains "
              "104 larger words in the native WRAM definitions and in the original directory inside "
              "`layouts/variants.json`. The normal package block references are −1 there. For example "
              "`96:8018` supplies `9FB6` at `7E:2400` for grid coordinates (4608, 0) in pixels.",
              "- In [X2 stage 09](x2.md) the two omitted words are `04FE` and `0BFE`. The "
              "[terrain probe](../native-code/x2/x2-service-08cb60.md) adds the word to the base "
              "without narrowing it. The resulting addresses `17:000D` and `17:070D` fall outside "
              "the LoROM window. Trace subsequent changes and actual consumers before deciding "
              "what either exception means for collisions or rendering.",
              "- X1 and X2 choose different map bases for the two layers at raw rows `0D` and `24`. "
              "X3 has matching bases throughout. `MegaEDXCore/MegaEDX/MMXCore.cs` in "
              "`LoadBackground` retains the foreground map base. The ordinary packages are unaffected "
              "by this selector difference. X3 alternate foregrounds at `0E`, `0F` and `10` match "
              "the extra variant records for decimal stages 2, 3 and 11.",
              f"- X2 row `0E` reuses row `05` except for the material pointer. Applying its value "
              f"`17:87FC` would address {overlap} bytes already used by stage `04` blocks. The raw "
              "row therefore receives no material credit. X2 rows `1B..24` have unsupported headers "
              "in both layers. Preserve their pointers as evidence without treating them as valid "
              "stages. A valid raw decode also leaves actual reachability open.", "",
              "## Reproduce", "",
              "Use the three local `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3` "
              "paths. `python -B tools/parity/native_layouts.py` validates every report and package. "
              "Use `--execute-all` to execute each distinct expansion in private memory and verify "
              "every output byte, scratch pointer and destination extent. The probe starts at the "
              "expansion subroutine with pointers supplied by the fixture. No calls inside it are hooked. "
              "The caller’s variants, later edits, draw order and live movement remain separate checks.", "",
              "To regenerate, run `python -B tools/parity/native_layouts.py --write --execute-all`. "
              "Stage the new receipts before running `python -B tools/parity/native_review_queue.py --write`. "
              "See [stage variants](../../levels/native-stage-variants.md) for the route-specific conditions.", ""]
    return "\n".join(lines)


def build(images, *, execute=False):
    data = {g: describe(g, images[g], execute=execute) for g in GAMES}
    files = {"README.md": overview(data)}
    for g, detail in data.items():
        files[g.lower() + ".md"] = render_game(detail)
        files[g.lower() + ".json"] = json.dumps(dict(schemaVersion=1, **detail), indent=2) + "\n"
    return files


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true", help="Regenerate the per-game reports and receipts")
    parser.add_argument("--execute-all", action="store_true", help="Run every distinct expansion on the bounded CPU")
    args = parser.parse_args()
    files = build({g: asm.load_game(g) for g in GAMES}, execute=args.execute_all)
    asm.verify(files, DEST, args.write)
    print("Verified all stage directory records and level packages" +
          (" with all distinct CPU expansions." if args.execute_all else "."))

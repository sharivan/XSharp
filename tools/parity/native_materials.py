"""Trace native map materials, preserving full IDs until the individual consumer masks them."""
import argparse
from collections import Counter, defaultdict
from dataclasses import dataclass
from hashlib import sha1
import json
import re
from struct import unpack

import annotated_routines as asm
import native_layouts as layouts
from native_probe import C, M, V, X, Probe

DEST = asm.ROOT / "docs/parity/native-materials"
COLLISION = asm.ROOT / "XSharpShared/Engine/Collision/CollisionData.cs"
ACTOR = 0x0A80


@dataclass(frozen=True)
class Sampler:
    entry: int
    fetch: int
    material: int
    store: int
    call: int
    table: int
    lookup_review: str
    floor_review: str


SAMPLERS = {
    "X1": Sampler(0x8490B3, 0x849108, 0x0B92, 0x8495D3, 0x849600, 0x84961C,
                  "x1-terrain-slopes", "x1-terrain-slopes"),
    "X2": Sampler(0x08CB60, 0x08CBC4, 0x09C2, 0x08D15D, 0x08D18E, 0x08D1AA,
                  "x2-service-08cb60", "x2-terrain-slopes"),
    "X3": Sampler(0x04BE53, 0x04BEB7, 0x09C2, 0x04C506, 0x04C537, 0x04C553,
                  "x3-shared-3cb069", "x3-terrain-motion"),
}


def slots(image, spec):
    call = asm.decode(image, spec.call, 8, 16)
    if call.raw[0] != 0xFC or ((spec.call & 0xFF0000) | int.from_bytes(call.raw[1:], "little")) != spec.table:
        raise ValueError("Expected the indexed floor call in its reviewed bank")
    base = spec.table & 0xFF0000
    addresses = [base | word for word in unpack("<64H", asm.read(image, spec.table, 128))]
    for address in addresses:
        asm.read(image, address, 1)
    return addresses


def dispatch(cpu, spec, byte, target, *, return_to_caller=False):
    """Enter just after the material sample with the original signed probe offset on S+1."""
    cpu.a, cpu.x, cpu.d, cpu.s, cpu.p = 0xA500 | byte, ACTOR, 0, 0x1FE, M | C | V
    cpu.put(0x1FF, 0xFB)
    cpu.put(ACTOR + 0x2A, 1)
    cpu.put(ACTOR + 0x2B, 0xFF)
    stop = spec.call + 3 if return_to_caller else target
    cpu.run(spec.store, stop={stop}, limit=100)
    if cpu.pc != stop or spec.call not in cpu.trace or cpu.byte(ACTOR + 0x2E) != byte or cpu.byte(0x18) != byte:
        raise ValueError("Floor dispatch lost the full material byte")
    if return_to_caller and target not in cpu.trace:
        raise ValueError("Floor dispatch missed the expected handler")
    offset = (byte & 63) * 2
    if (cpu.word(0x28), cpu.word(0x2C), cpu.byte(ACTOR + 0x2A), cpu.byte(ACTOR + 0x2B)) != (
            offset, ACTOR, 0xFB, 0xFB):
        raise ValueError("Incorrect floor selector or scratch restoration")
    if not return_to_caller and (cpu.x, cpu.m, cpu.ix, cpu.s, cpu.word(0x1FE)) != (
            offset, 8, 16, 0x1FD, (spec.call + 2) & 0xFFFF):
        raise ValueError("Unexpected entry state at the floor handler")
    return cpu


def cell_samples(layer):
    """Count each placed cell. Retain a representative point for every ID."""
    first, counts = {}, Counter()
    w = layer.layout.width
    definitions = [layer.map_words(i) for i in range(layer.layout.count)]
    for k, scene in enumerate(layer.layout.grid):
        sx, sy = k % w, k // w
        for pos, word in enumerate(definitions[scene]):
            if word not in first:
                first[word] = (sx * 256 + pos % 16 * 16, sy * 256 + pos // 16 * 16)
            counts[word] += 1
    if set(layer.materials) != {m for m in first if m < layouts.MAP_COUNT}:
        raise ValueError("Expected a placed occurrence for each supported material reference")
    return first, counts


def area(target):
    """Only classify the address. The probe never infers open bus or an external device response."""
    if target >> 16 in (0x7E, 0x7F):
        return "WRAM"
    if target & 0x8000:
        return "ROM"
    if (target >> 16 & 0x7F) < 0x40 and (target & 0xFFFF) < 0x2000:
        return "WRAM mirror"
    return "outside ROM"


class ReadProbe(Probe):
    """Capture only pointer and word reads issued by the long-indirect LDA."""

    def __init__(self, image, *, db):
        super().__init__(image, db=db)
        self.after_fetch = None
        self.observed = []

    def byte(self, addr):
        value = super().byte(addr)
        if self.after_fetch is not None and self.pc == self.after_fetch:
            self.observed.append((addr, value))
        return value


def sample(cpu, game, point, word, material, *, seed=0xA5, dx=0, dy=0):
    spec = SAMPLERS[game]
    x, y = point
    actor_dp = 0 if game == "X1" else ACTOR
    index = ACTOR if game == "X1" else 0x11
    cpu.d, cpu.x = actor_dp, index
    cpu.p = M | C | V | (X if game == "X3" else 0)
    cpu.put(ACTOR + 5, (x - dx) & 65535, 2)
    cpu.put(ACTOR + 8, (y - dy) & 65535, 2)
    cpu.put(ACTOR + 0x29, dx & 255)
    cpu.put(ACTOR + 0x2A, dy & 255)
    address = material + word
    if area(address) == "ROM":
        expected = asm.read(cpu.image, address, 1)[0]
    else:
        expected = seed
        cpu.put(address, seed | 0xA100, 2)
    cpu.after_fetch = spec.fetch + 2
    cpu.observed.clear()
    cpu.run(spec.entry, limit=170)
    cpu.after_fetch = None
    if [a for a, _ in cpu.observed] != [0x10, 0x11, 0x12, address, address + 1]:
        raise ValueError(f"Incorrect material address at {asm.label(address)}")
    if (cpu.word(0), cpu.word(2), cpu.d, cpu.x, cpu.y, cpu.a, cpu.s) != (
            x, y, actor_dp, index, word & (255 if game == "X3" else 65535), expected, 0x1FF):
        raise ValueError(f"Unexpected {game} sampler exit at {x},{y}")
    if (cpu.p & (M | X | C | V)) != (M | C | V | (X if game == "X3" else 0)):
        raise ValueError("Sampler changed caller widths or the saved C/V bits")
    return expected


def load_cpu(game, image, layer, pointer):
    cpu = layouts.run_layer(image, layouts.GAMES[game], layer, False, probe_factory=ReadProbe)
    cpu.put(SAMPLERS[game].material, pointer, 3)
    return cpu


def enum_names():
    """Keep the XSharp labels as labels, even if a native consumer has a more specific role."""
    source = COLLISION.read_text(encoding="utf-8-sig")
    enum = source.split("public enum CollisionData", 1)[1].split("}", 1)[0]
    return {int(value, 16): name for name, value in re.findall(r"(\w+)\s*=\s*0x([0-9a-fA-F]+)", enum)}


def measurements(game, image, number, row, layer, *, execute):
    ptr = row[4]
    first, counts = cell_samples(layer)
    totals = Counter()
    ids = Counter()
    points = {}
    exceptional = []
    if execute:
        cpu = load_cpu(game, image, layer, ptr)
    for word, coord in sorted(first.items()):
        if word >= layouts.MAP_COUNT:
            continue
        material = layer.materials[word]
        totals[material] += counts[word]
        ids[material] += 1
        points.setdefault(material, (word, coord))
        if execute:
            # Verify the first placed location of each distinct supported map
            # in this directory, including negative offsets and low-byte carry.
            if sample(cpu, game, coord, word, ptr, dx=-1, dy=127) != material:
                raise ValueError(f"Different material for {game} row {number:02X}, map {word:04X}")
    for item in layouts.exception_rows(layouts.GAMES[game], layer, False):
        word = int(item["word"], 16)
        addr = ptr + word
        region = area(addr)
        case = dict(wram=item["wram"], word=item["word"], pixels=item["pixels"],
                    address=asm.label(addr), region=region)
        if region == "ROM":
            case.update(fileOffset=f"{asm.offset(addr):06X}", lowByte=f"{asm.read(image, addr, 1)[0]:02X}")
        if execute:
            for x, y in item["pixels"]:
                for delta, sentinel in ((0, 0xA5), (15, 0x5A)):
                    sample(cpu, game, (x + delta, y + delta), word, ptr, seed=sentinel)
        exceptional.append(case)
    if sum(totals.values()) + sum(len(x["pixels"]) for x in exceptional) != len(layer.layout.grid) * 256:
        raise ValueError("Missing foreground cells")
    entries = []
    for m, (word, coord) in sorted(points.items()):
        entries.append(dict(code=f"{m:02X}", mapCount=ids[m], positions=totals[m], exampleMap=f"{word:04X}",
                            examplePixel=list(coord), address=asm.label(ptr + word),
                            fileOffset=f"{asm.offset(ptr + word):06X}"))
    return dict(selector=f"{number:02X}", materialBase=asm.label(ptr), fileOffset=f"{asm.offset(ptr):06X}",
                distinctIds=len(layer.materials), positions=sum(totals.values()),
                materials=entries, exceptional=exceptional)


def describe(game, image, names, *, execute=False):
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError(f"Unexpected {game} image")
    spec = SAMPLERS[game]
    table = slots(image, spec)
    if execute:
        cpu = Probe(image, db=layouts.GAMES[game].directory >> 16)
        for raw in range(256):
            dispatch(cpu, spec, raw, table[raw & 63])
    source = layouts.GAMES[game]
    proof = layouts.Footprint(image)
    rows = layouts.pointer_rows(image, source)
    stages = list(range(source.stages))
    if game == "X3":
        stages += list(layouts.VARIANTS.values())
    records = []
    codes = defaultdict(list)
    categories = Counter()
    extra = set()
    for i in stages:
        layer = layouts.read_layer(proof, source, rows[i], False)
        rec = measurements(game, image, i, rows[i], layer, execute=execute)
        records.append(rec)
        for entry in rec["materials"]:
            codes[int(entry["code"], 16)].append((i, entry))
        for item in rec["exceptional"]:
            categories[item["region"]] += len(item["pixels"])
            if item["region"] == "ROM":
                extra.add(asm.address(item["address"].replace(":", "")))
    entries = []
    for slot, dest in enumerate(table):
        values = []
        for byte in range(slot, 256, 64):
            if byte not in codes:
                continue
            refs = codes[byte]
            values.append(dict(code=f"{byte:02X}", managedName=names.get(byte),
                               selectors=[f"{i:02X}" for i, _ in refs],
                               positions=sum(q["positions"] for _, q in refs)))
        site = spec.table + slot * 2
        entries.append(dict(slot=f"{slot:02X}", source=asm.label(site), fileOffset=f"{asm.offset(site):06X}",
                            handler=asm.label(dest), handlerOffset=f"{asm.offset(dest):06X}", values=values))
    # The exceptional reads are tested coordinates, not new material tables.
    # Only the floor directory gets coverage credit from this report.
    return dict(schemaVersion=1, game=game, romSha1=asm.REVISIONS[game],
                stages=records, floor=entries, exceptionalPositions=dict(categories),
                exceptionalRomTargets=len(extra), distinctValues=len(codes),
                mapLookups=sum(r["distinctIds"] for r in records),
                ranges=[asm.receipt(image, spec.table, 128)])



def render_game(data):
    g = data["game"]
    low = g.lower()
    spec = SAMPLERS[g]
    lines = [
        f"# {g} native material probes", "",
        f"USA SHA-1 `{data['romSha1']}`. The [sampler](../native-code/{low}/{spec.lookup_review}.md) "
        f"starts at `{asm.label(spec.entry)}`. The long indexed read at `{asm.label(spec.fetch)}` "
        f"uses the material base from `{spec.material:04X}` and the entire map word as Y. "
        f"The [floor path](../native-code/{low}/{spec.floor_review}.md) stores the result at "
        f"`{asm.label(spec.store)}` before selecting a handler at `{asm.label(spec.call)}`. "
        f"See the [test boundaries](README.md), [per-selector examples]({low}.json) and "
        f"[layout definitions](../native-layouts/{low}.md).", "",
        "## Foreground directories", "",
        "Selectors, base and file offsets are hexadecimal. The supported count excludes map words "
        "outside the managed cache. An index that occurs more than once in a directory receives "
        "one representative lookup. The JSON includes an example coordinate and table offset for "
        "each material value in every row.", "",
        "| Selector | Material base | File | Supported IDs | Placed cells | Values | Exceptional positions |",
        "| --- | --- | --- | ---: | ---: | ---: | ---: |",
    ]
    for rec in data["stages"]:
        exc = sum(len(e["pixels"]) for e in rec["exceptional"])
        lines.append(f"| `{rec['selector']}` | `{rec['materialBase']}` | `{rec['fileOffset']}` | "
                     f"{rec['distinctIds']} | {rec['positions']:,} | {len(rec['materials'])} | {exc} |")
    lines += ["", "## Floor dispatch", "",
              "Each slot has a two-byte little-endian target in the call’s program bank. All 64 "
              "slots are addressable with controlled inputs. The last columns only count the raw "
              "values and occurrences found in the foreground directories above. Several codes can "
              "reach the same handler. Labels follow `CollisionData.cs` verbatim.", "",
              "| Slot | Word at | File | Handler | Handler file | Values and XSharp names | Positions |",
              "| --- | --- | --- | --- | --- | --- | ---: |"]
    for slot in data["floor"]:
        values = ", ".join(f"`{v['code']}` `{v['managedName'] or 'unlabelled'}`" for v in slot["values"])
        count = sum(v["positions"] for v in slot["values"])
        lines.append(f"| `{slot['slot']}` | `{slot['source']}` | `{slot['fileOffset']}` | "
                     f"`{slot['handler']}` | `{slot['handlerOffset']}` | {values or '—'} | {count:,} |")
    if data["exceptionalPositions"]:
        lines += ["", "## Address classes for exceptional words", "",
                  "These are reads at controlled coordinates, before later edits to the expanded "
                  "grid. The X1 low-bus tests supply fixture bytes. The X2 tests seed low WRAM. "
                  "The JSON stores the low byte only for targets known to be in ROM. No address "
                  "in this section receives new structural credit as a material table.", "",
                  "| Region | Positions |", "| --- | ---: |"]
        for k, n in sorted(data["exceptionalPositions"].items()):
            lines.append(f"| {k} | {n} |")
    return "\n".join(lines) + "\n"


def overview(data):
    lines = [
        "# Material byte and floor handler selection", "",
        "This audit begins with the [native layout definitions](../native-layouts/README.md). "
        "It uses the original foreground layer of each package plus the three alternate X3 "
        "directories. It counts each directory separately. A position is one placed 16×16-pixel "
        "map. Reusing a map many times increases positions, while reusing its file offset never "
        "increases [global coverage](../../reverse-engineering-coverage.md).", "",
        "| Game | Directories | Distinct map IDs per directory, summed | Material bytes observed | Floor slots | Distinct destinations |",
        "| --- | ---: | ---: | ---: | ---: | ---: |"]
    for g, d in data.items():
        lines.append(f"| [{g}]({g.lower()}.md) | {len(d['stages'])} | {d['mapLookups']:,} | "
                     f"{d['distinctValues']} | {len(d['floor'])} | {len({s['handler'] for s in d['floor']})} |")
    lines += ["", "## Entry conditions and observations", "",
              "The CPU probe loads the foreground through the real layer expansion, then supplies "
              "the directory’s material base and a private actor at `0A80`. In X1 the caller "
              "provides D=0 and X=actor, M8/X16. X2 uses D=actor, M8/X16 in this test. X3 uses "
              "D=actor, M8/X8. DB is `86` in X1 and `06` in X2/X3. Signed byte offsets at actor "
              "`+29/+2A` are added to the integer words at `+05/+08`. A fixture with offsets −1 "
              "and +127 tests sign extension and carry across the low byte.", "",
              "The sampler selects a cell from the 32-column grid. It reads the complete 16-bit map "
              "ID into Y and uses that as a byte displacement at the 24-bit material base. Tests "
              "record the three direct-page pointer reads and both bytes of the indirect data read. "
              "A word mask retains only the low data byte. The saved D, X, widths, C and V survive. "
              "The final PLX and PLD can update N/Z. In X3 this fixture restores X8, so Y is "
              "truncated after the read.", "",
              "A second probe enters just after the floor sample, M8/X16, D=0, X=actor, with one "
              "saved offset on the stack. It seeds hidden B with A5 to verify that the index formation "
              "discards it. It tries every byte 00–FF including controlled values "
              "absent from the stages. The routine retains the byte in actor `+2E` and scratch "
              "`18`, sets `28` to `2 × (code & 3Fh)`, saves the actor index in `2C`, restores "
              "the signed offset and clears bit 2 of `+2B`. The indexed JSR pushes a near return "
              "address. The probe verifies the destination before executing a handler. Dedicated "
              "cases below additionally follow selected handlers through RTS.", "",
              "## Cases for the engine team", "",
              "- In X1 stage `02`, 62 of the 104 out-of-cache positions address 46 distinct ROM "
              "locations. Another 42 point into the low half of bank `96` outside the LoROM "
              "window. The two controlled response values are not predictions of the hardware. "
              "There is no evidence here that an actor reaches these cells or that their words "
              "survive later writes.",
              "- In X2 stage `09` the large IDs address `17:000D` and `17:070D`, mirrors of "
              "low WRAM. Seeding the bytes with `A5` and `5A` changes the result. At the first "
              "location the high byte at `000E` contains the sampler’s own Y subcell value. "
              "It is discarded. These are not ROM offsets.",
              "- X2 stage `05` has 15 IDs and 118 positions with `0F`. The "
              "[manual spotlight](../native-code/x2/x2-actor-blecker-spotlight.md) uses the "
              "player’s integer position after an overlap. An exact `0F` decrements its countdown "
              "without raising the alarm. The guard in `XSharp.Enemies.X2/Enemies/Functional/"
              "BleckerSpotlight.cs` names the same code `UNKNOW0F`. Separately, the floor "
              "entry `08:D22A` returns zero and can apply additional writes when `1F2E` is nonzero.",
              "- In the X3 dam (stage `04`), `30` occurs in 56 positions and `31` in 279. "
              "The floor path for both reaches `04:C716`, loads zero and returns without "
              "setting the floor-contact bit. This only establishes the sampled floor response. "
              "The names `UNKNOW30` and `UNKNOW31` in `XSharpShared/Engine/Collision/CollisionData.cs` "
              "leave other consumer-specific meanings open.", "",
              "## Reproduction", "",
              "Run `python -B tools/parity/native_materials.py --execute-all` to compare the report, "
              "execute all supported lookups, probe each exceptional placement at opposite corners, "
              "and check the three indexed floor calls. Add `--write` to regenerate. Stage new "
              "receipts before `python -B tools/parity/native_review_queue.py --write`. "
              "`test_native_material_cpu.py` covers consumer-specific fixtures and "
              "`test_native_materials.py` runs the complete inventory. The 128-byte floor "
              "directory per game is the only new receipt. Neither a table entry nor an isolated "
              "response proves movement parity or scene timing.", ""]
    return "\n".join(lines)


def build(images, *, execute=False):
    names = enum_names()
    data = {g: describe(g, images[g], names, execute=execute) for g in SAMPLERS}
    result = {"README.md": overview(data)}
    for g, d in data.items():
        result[g.lower() + ".md"] = render_game(d)
        result[g.lower() + ".json"] = json.dumps(d, indent=2) + "\n"
    return result


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--execute-all", action="store_true", help="Probe every supported map and floor slot")
    parser.add_argument("--write", action="store_true", help="Regenerate the reports")
    args = parser.parse_args()
    files = build({g: asm.load_game(g) for g in SAMPLERS}, execute=args.execute_all)
    asm.verify(files, DEST, args.write)
    print("Checked material references and indexed floor tables" +
          (" including all controlled samples." if args.execute_all else "."))

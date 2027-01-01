"""B309. Join the stage 04 object load to the two pipe actors and their OAM output."""
import argparse
from collections import Counter
from copy import copy
from hashlib import sha256
from io import BytesIO
import json
from types import SimpleNamespace
from zipfile import ZipFile

from managed_field_symbols import source_bytes
import native_object_programs as objects
import native_palette_cycles as cycles
import native_stage_palettes as palettes
from native_x1_factory_chute import (
    Factory, LEVEL, P, PRESS as FIRST, EVENT, SHOT, REVISION, STOPS,
    address, asm, check, fork, position, select, sites,
)
import native_x1_oam_order as oam
from native_x1_stage_composition import _camera, _insert
from test_x1_boss_victory import _queue_reset
from test_x1_stage_admission import _right


DEST = asm.ROOT / "docs/parity/cloud-reviews/b309-factory-colors.md"
ART = "XSharp.Enemies.X1/Assets/Enemies/RollingGabyoall"
RECIPE = "docs/enemies/x1-art-recipes.json"
PALETTE = 0x85C720
DIGEST = "8e6822af25f4ff35063bd429cfa03fc5790cb7abd86ad7ad03bd7ba5211bb56d"
CRAWLERS = (70, 71, 76, 77, 81, 83, 84)
EMITTERS = (69, 72, 73, 78, 80, 82)
CAMERA = (5744, 512)


def cross(scene, i):
    """Isolate each splitter, crossing both ways and holding the exact boundary once."""
    p, row = fork(scene.raw), scene.rows[i]
    _insert(p, row, EVENT)
    _camera(p, row.x - 128, row.y - 112, row.x + 15)
    for key in (0x1F08, 0x1F0A):
        p.put(key, 2)
    result = []
    for y in (row.y - 1, row.y, row.y, row.y - 1):
        p.put(P + 8, y, 2)
        select(p, 0)
        p.run(0x80D3B1, limit=15000)
        result.append((p.byte(0x1F08), p.byte(0x1F0A),
                       p.trace.count(0x80B087), p.trace.count(0x80B4FD)))
    return result


def stage(scene):
    image = scene.image
    for i, header in ((64, (2, 0x18, 0x23)), (67, (2, 0x1A, 0x23)), (68, (1, 0x33, 7))):
        e = scene.rows[i]
        check((e.kind, e.selector, e.parameter) == header, f"Stage 04 event {i}")
    crossings = cross(scene, 64), cross(scene, 67)
    check(crossings[0] == [(2, 2, 0, 0), (3, 2, 1, 0), (3, 2, 0, 0), (2, 2, 1, 0)], "Object gate")
    check(crossings[1] == [(2, 2, 0, 0), (2, 3, 0, 1), (2, 3, 0, 0), (2, 2, 0, 1)], "BG gate")
    for extra in (0, 5):
        writes = palettes.resolve(image, palettes.GAMES["X1"], 4, 3, extra).transfers
        check(writes and all(0x300 <= a <= 0x3E0 for _, a in writes), "BG palette writes")
    program = cycles._program(image, cycles.PROFILES["X1"], 7)
    check((program["firstColor"], program["count"], sum(r["duration"] for r in program["frames"]))
          == (80, 16, 120), "BG cycle")
    data = objects.catalogue("X1", image)
    load = data["stages"][4]
    check((load["entry"], load["table"], load["selectors"][3]) ==
          ("86:ACF6", "86:AD88", "86:B5FC"), "Stage 04 object set")
    group, = [g for g in data["loadSets"] if g["address"] == load["selectors"][3]]
    check([(r["address"], r["resource"], r["paletteOffset"], r["adjustment"]) for r in group["records"]] ==
          [("86:B5FC", "06", "0026", 80), ("86:B602", "15", "0026", 80),
           ("86:B608", "19", "0034", 64), ("86:B60E", "00", "0004", 96)], "Missing palette binding")
    check(all(g["address"] == group["address"] or all(r["resource"] != "15" for r in g["records"])
              for g in data["loadSets"] if g["address"] in load["selectors"]), "Ambiguous X1 stage 04 set")
    pal = data["palettePrograms"][0x26 // 2]
    check((pal["entry"], pal["program"], pal["rows"]) ==
          ("86:8159", "86:8393", [{"address": "86:8393", "source": "85:C720", "count": 16,
                                    "firstColor": 128}]), "Wrong object palette program")
    script = data["scatter"][0x15]
    check((script["entry"], script["script"], script["requestedBytes"]) ==
          ("86:F1E1", "86:F358", 576), "Wrong scatter")
    check((asm.read(image, 0x86A67A, 2), asm.read(image, 0x86A680, 2)) ==
          (bytes((13, 6)), bytes((21, 21))), "Script/resource pair")
    check(int.from_bytes(asm.read(image, 0x8D803F, 3), "little") == 0x8D8735, "Assembly pointer")
    jobs = {key: oam.ObjResource(image, 4, 3, key) for key in (6, 0x15)}
    body = jobs[0x15]
    transfers = [r for r in body.queue if body.first <= r[3] < body.last]
    check(transfers == [(128, 0x7200, 320, 768, 127), (128, 0x7300, 256, 1088, 127)], "Scatter queue")
    raw = fork(scene.raw)
    body.seed(raw)
    check([(raw.byte(0x7F8200 + i), raw.byte(0x7F8300 + i)) for i in (6, 0x15)] ==
          [(0, 0x2B), (0x20, 0x2B)], "Runtime base and attribute")
    native = asm.read(image, PALETTE, 32)
    check(bytes(raw.byte(0x4A0 + i) for i in range(32)) == native and sha256(native).hexdigest() == DIGEST,
          "Staged OBJ 5 differs")
    rgb = [tuple(((raw.word(0x4A0 + 2 * i) >> k) & 31) * 8 for k in (0, 5, 10)) for i in range(16)]
    return crossings, jobs, raw, rgb


def terrain(scene):
    p = fork(scene.raw)

    def material(x, y):
        select(p, FIRST)
        p.put(FIRST + 5, x, 2)
        p.put(FIRST + 8, y, 2)
        p.put(FIRST + 0x29, 0)
        p.run(0x8490A0)
        return p.a & 255

    check([material(5792, y) for y in range(560, 624, 16)] == [0x13, 0x12, 0x12, 0x12], "Ladder")
    samples = {}
    for selector, indices in ((0x4F, CRAWLERS), (0x4C, EMITTERS)):
        check(tuple(r.index for r in scene.rows if (r.kind, r.selector) == (3, selector)) == indices,
              "Placement list")
        for i in indices:
            r = scene.rows[i]
            samples[i] = tuple(material(r.x, r.y + d) for d in (-16, 0, 16))
    return samples


def admit(scene, raw, indices, left):
    p, claims = fork(raw), []
    for i in indices:
        e = scene.rows[i]
        claims.extend(_right(p, scene.rows, e.column * 32 - 256, CAMERA[1], e.x - 96))
    check(claims == [(i, FIRST + n * 64) for n, i in enumerate(indices)], "Unexpected admissions")
    _camera(p, left, CAMERA[1], left + 56)
    p.put(P + 8, 624, 2)
    p.put(P + 0x20, 0xA552, 2)
    p.put(P + 0x27, 16)
    p.put(0x1F19, 1)
    p.put(0xBA6, 2, 2)
    p.trace = Watch(p)
    return p, dict(claims)


class Watch(list):
    """Capture the creator DP while X still identifies the new projectile."""
    def __init__(self, p):
        super().__init__()
        self.p = p
        self.new = []

    def append(self, pc):
        super().append(pc)
        if pc == 0x87CA4C:
            p = self.p
            check((p.m, p.ix, p.a & 255) == (8, 16, 0x1F), "Drop selector")
            self.new.append((p.d, p.x))


def cycle(p, t, *, rejected=0):
    _queue_reset(p, t)
    p.trace.new.clear()
    select(p, 0)
    p.run(0x80D24D, stop=(0x80D2AD, *STOPS), limit=30000)
    check((p.pc, p.db, p.m, p.ix, p.s) == (0x80D2AD, 0x86, 8, 8, 0x1FF), f"Pass {t} at {p.pc:06X}")
    check(p.trace.index(0x80D4A3) < p.trace.index(0x80D500), "Projectile order")
    check(len(p.trace.new) + rejected == p.trace.count(0x828358) == p.trace.count(0x87CA41), "Unattributed projectile")
    return oam.pack(fork(p))


def pixels(job, parts, center):
    """Only the first opaque piece per point of one owner. Restore assembly-local coordinates."""
    out = {}
    for part in parts:
        for (x, y), color in job.sample(part):
            check(0xD1 <= color <= 0xDF, "Outside OBJ 5")
            out.setdefault((x - center[0], y - center[1]), color - 0xD0)
    return out


def compare(body, flat, parts, center, flip):
    def view(job):
        points = pixels(job, parts, center)
        return {(-1 - x if flip else x, y): c for (x, y), c in points.items()}

    source, model = view(body), view(flat)
    alpha = len(source.keys() ^ model.keys())
    indices = sum(source[key] != model[key] for key in source.keys() & model.keys())
    return (len(parts), len(source), len(model), alpha, indices, tuple(sorted(set(source.values())))), (source, model)


def trial(scene, jobs, raw):
    p, owners = admit(scene, raw, (69, 70, 71, 72), CAMERA[0])
    body = jobs[0x15]
    # Contrast the same worker and OAM attribute with a direct, contiguous tile array.
    flat = copy(body)
    flat.queue = [(128, 0x7200, 24 * 32, body.first, 127)]
    seen, by_frame, models, phases, births, drops, counts = {}, {}, {}, [], [], [], Counter()
    last = previous = None
    for t in range(260):
        packed = cycle(p, t)
        check(not packed.clipped and not packed.capacity, "Unexpected OAM loss")
        check(all(p.word(0x4A0 + 2 * i) == raw.word(0x4A0 + 2 * i) for i in range(16)),
              "Staged colors changed")
        for emitter, slot in p.trace.new:
            check(emitter in (owners[69], owners[72]) and position(p, emitter) == position(p, slot),
                  "Wrong shot parent")
            check(p.word(slot) == 1 and not packed.parts(slot), "Birth is after shot sweep")
            births.append((t, emitter, slot))
        for i, slot in owners.items():
            parts = packed.parts(slot)
            check(parts and p.byte(slot + 17) & 0x3F == 0x2B and all(r.palette == 5 for r in parts),
                  f"Actor {i} at {t}")
            check(p.byte(slot + 22) == (21 if i in CRAWLERS else 13), "Wrong assembly")
            check(p.byte(slot + 24) == (0x20 if i in CRAWLERS else 0), "Tile base")
            counts[p.byte(slot + 10)] += len(parts)
            if i in EMITTERS:
                check(pixels(jobs[6], parts, (0, 0)), "Empty emitter")
                continue
            frame, flip = p.byte(slot + 23) & 127, bool(p.byte(slot + 17) & 64)
            state = p.byte(slot + 1), p.byte(slot + 2)
            if i == 70 and state != last:
                phases.append((t, *state))
                last = state
            center = tuple(x - camera for x, camera in zip(position(p, slot), CAMERA))
            signature, model = compare(body, flat, parts, center, flip)
            check(signature == by_frame.setdefault(frame, signature) and model == models.setdefault(frame, model),
                  f"Inconsistent pose {frame} at {t}")
            seen.setdefault((i, frame, flip), t)
        state = []
        for slot in (SHOT, SHOT + 64):
            active = bool(p.byte(slot))
            state.append(p.byte(slot + 1) if active else -1)
            if not active:
                continue
            check((p.byte(slot + 10), p.byte(slot + 17), p.byte(slot + 22)) == (31, 43, 13), "Drop attributes")
            parts = packed.parts(slot)
            if p.byte(slot + 1):
                check(parts and pixels(jobs[6], parts, (0, 0)), "Empty drop")
                counts[0x1F] += len(parts)
        if state != previous:
            drops.append((t, *state))
            previous = state
    for i in CRAWLERS[2:]:
        row = scene.rows[i]
        q, _ = admit(scene, raw, (i,), row.x - 128)
        parts = cycle(q, 0).parts(FIRST)
        check((q.byte(FIRST + 22), q.byte(FIRST + 23), q.byte(FIRST + 17)) == (21, 128, 43),
              f"Isolated entry {i}")
        check(compare(body, flat, parts, (128, row.y - CAMERA[1]), False) == (by_frame[0], models[0]),
              f"Different first pose at {i}")
    return seen, by_frame, models, phases, births, drops, counts


def describe(scene):
    samples = terrain(scene)
    check(all(samples[i] == (0, 59, 0) for i in CRAWLERS), "Crawler pipe")
    check(all(samples[i] == (59, 0, 0) for i in EMITTERS), "Emitter below pipe")
    crossings, jobs, raw, rgb = stage(scene)
    seen, frames, models, phases, births, drops, counts = trial(scene, jobs, raw)
    check(len(seen) == 32 and len(frames) == 8 and len(models) == 8, "Incomplete pose set")
    check(phases == [(0, 2, 0), (40, 4, 0), (41, 4, 2), (70, 2, 0), (110, 4, 0), (111, 4, 6),
                     (239, 4, 8), (259, 2, 0)], "Unexpected transformations")
    check(all(rgb[index] != (index * 16,) * 3 for values in frames.values() for index in values[-1]),
          "Same-index diagnostic color unexpectedly matches")
    return dict(samples=samples, crossings=crossings, colors=rgb, seen=seen, frames=frames, models=models,
                phases=phases, births=births, drops=drops, counts=counts)


def check_host(scene, result):
    """Read the committed package and compare index maps privately. No atlas is emitted."""
    from test_x1_road_chassis import READ_PNG

    def read(path):
        return source_bytes(path, revision=REVISION)

    with ZipFile(BytesIO(read(LEVEL))) as archive:
        exported = json.loads(archive.read("entities/entities.json"))
    placed = []
    for e in exported:
        r = e.get("Properties", {})
        if e["ClassName"] == "original_object" and r.get("id") in (0x4C, 0x4F):
            placed.append((r["id"], r["subid"], int(r["origin"]["x"]), int(r["origin"]["y"])))
    expected = [(r.selector, r.parameter, r.x, r.y) for r in scene.rows if r.index in (*CRAWLERS, *EMITTERS)]
    check(sorted(placed) == sorted(expected), "Managed event coordinates")
    entry, = [r for r in json.loads(read(RECIPE)) if r["Name"] == "RollingGabyoall"]
    check(entry["Sheet"] == "sprites-diagnostic-grayscale" and
          all(entry.get(k, -1) == -1 for k in ("PaletteIndex", "ContextLevel", "X1DynamicTileTable")),
          "Changed crawler recipe")
    art = json.loads(read(ART + ".json"))
    check((art["EventId"], art["TileBias"], art["ResolvedContextLevel"], art["ResolvedContextLoadSet"]) ==
          (79, 0, -1, -1) and art["RomSha1"].lower() == asm.REVISIONS["X1"].lower(), "Different host art")
    check(art["Palette"] == [[i * 16] * 3 + [255 if i else 0] for i in range(16)], "Different grays")
    width, height, atlas = READ_PNG(SimpleNamespace(read_bytes=lambda: read(ART + ".png")))
    by_color = {tuple(color): i for i, color in enumerate(art["Palette"])}
    check(len(art["Frames"]) == len(result["models"]), "Packaged frame count")
    for i, row in enumerate(art["Frames"]):
        check(0 <= row["Left"] <= width - row["Width"] and 0 <= row["Top"] <= height - row["Height"],
              "Frame outside the sheet")
        points = {}
        for y in range(row["Height"]):
            for x in range(row["Width"]):
                color = atlas[(row["Top"] + y) * width + row["Left"] + x]
                if color[3]:
                    points[x - row["OriginX"], y - row["OriginY"]] = by_color[color]
        check(points == result["models"][i][1], f"Flat placement differs from packaged frame {i}")


def instructions(image):
    return sites(image, (
        (0x80B087, 8, 8, "Request the new object set after crossing row 64."),
        (0x80B4FD, 8, 8, "Save status on entry to the separate stage palette service."),
        (0x80D257, 8, 8, "Visit the hostile slots before their sources."),
        (0x80D271, 8, 8, "Walk the regular enemy slots."),
        (0x87D119, 8, 8, "Read the primary phase from the actor direct page."),
        (0x87D179, 8, 8, "Initialize the crawler from its enemy ID."),
        (0x82828A, 8, 8, "DB=$86, X=$9C on $4F and $96 on $4C. Read the script group."),
        (0x828293, 8, 8, "X is now the resource ID. Read the tile base for +$18."),
        (0x828299, 8, 8, "Fetch the base attribute for +$11. Both IDs get $2B."),
        (0x87D2EA, 8, 8, "Classify the patrol draw."),
        (0x87D2ED, 8, 8, "Z clear skips the choice. Both tested choices fall through."),
        (0x87CA41, 8, 16, "DP remains the $4C emitter. Look for an empty hostile slot."),
        (0x87CA45, 8, 16, "Z clear exits on failure. In these visits Z is set and X selects a free slot."),
        (0x87CA4C, 8, 16, "Write A=$1F to the projectile selector."),
        (0x87CA56, 8, 16, "Inherit the emitter attribute."),
        (0x87CA5B, 8, 16, "Inherit script group $0D."),
    ))


def render(scene, result):
    source = f"https://github.com/sharivan/XSharp/blob/{REVISION}"
    rows, poses = [], []
    for i in sorted(result["samples"]):
        e = scene.rows[i]
        actor = "$4F crawler" if i in CRAWLERS else "$4C emitter"
        rows.append(f"| {i} | {address(e.address)} | {actor} | {e.x}, {e.y} |")
    for frame, (parts, native, flat, alpha, wrong, indices) in sorted(result["frames"].items()):
        visits = [result["seen"][(70, frame, flip)] for flip in (False, True)]
        poses.append(f"| {frame} | {visits[0]} / {visits[1]} | {parts} | {len(indices)} | "
                     f"{native} | {flat} | {alpha} | {wrong} |")
    counts = result["counts"]
    return f"""# B309 · The pipe crawlers use OBJ 5 and two tile rows

The [factory report]({source}/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r162-factory-pipe-crawler-palette-b309)
has **two independent fixes** for the X1 module. Resolve Rolling Gabyoall's palette
from byte offset `$0026` (decimal 38) and apply resource `$15`'s two transfers before
composing its frames. Recoloring alone leaves **12 of 302** opaque points on frame 2.
The neighboring drops have separate owners. The same palette reaches them through
resource `$06`.

X1 USA 1.0, SHA-1 `{asm.REVISIONS["X1"].lower()}`. Coordinates, counts and absolute visit
numbers are decimal. Addresses below give SNES bus / headerless file offset. This
extends the existing [crawler timing](../native-code/x1/x1-actor-rolling-gabyoall.md)
and [emitter](../native-code/x1/x1-actor-4c.md) checks.

## Bind the two heights

Rows 70 and 71 start on the lower and upper pipes next to the ladder at X=5792.
A terrain query at Y=560 finds material `$13`, then `$12` at 576, 592 and 608.
The original {address(0x8490A0)} query at each crawler X, sampling Y−16, Y and Y+16, returns
`00 / 3B / 00`. For all six emitters it returns `3B / 00 / 00`. The other pairs
below give alternate locations to check if the camera is farther right. The field
report alone does not pin an absolute camera coordinate.

| Row | Event address | Type 3, parameter 0 | Origin X, Y |
| ---: | --- | --- | --- |
{chr(10).join(rows)}

Drive one right-edge admission per column, preserving the occupied slots. Hold
the camera at (5744,512) and X at (5800,624), with `$1F19=1` to skip camera and
player terrain updates. Set the draw seed at `$0BA6` to 2. Start t0 at the first
enemy visit after admitting 69–72. This places the two crawlers in `$0EA8` and
`$0EE8`. The other five crawlers are independent admission and initial pose checks.

## Which switch sets the colors

* Row 64 at {address(scene.rows[64].address)} uses type 2 ID `$18`, parameter `$23`.
  With both selectors initially 2, move player Y through 482, 483, 483, 482.
  Object set `$1F08` reads 2, 3, 3, 2. The service runs only on the two crossings.
* Row 67 at {address(scene.rows[67].address)} uses type 2 ID `$1A` with the same parameter.
  Crossing 415, 416, 416, 415 changes only `$1F0A`. The stage palette writes for
  selector 3, with extra selectors 0 and 5, stay below `$0400` in WRAM.
  Row 68 at {address(scene.rows[68].address)} selects cycle 7 over background colors
  `$50–5F` for a 120-tick period. Neither control targets OBJ 5.
* Stage 04 at {address(0x86ACF6)} points to {address(0x86AD88)}. Selector 3 at
  {address(0x86AD8E)} chooses the only set in this stage containing resource `$15`.
  Its records at {address(0x86B5FC)} and {address(0x86B602)} select `$06` and `$15`.
  Both use palette offset `$0026` and adjustment `$50`. The later `$19` and `$00`
  records target OBJ 4 and 6.
* The offset addresses {address(0x868159)}. Its program at {address(0x868393)}
  supplies 16 little-endian BGR555 words from {address(PALETTE)}.
  First color `$80` plus `$50` selects CGRAM `$D0–DF`. The object loader's
  WRAM writes at `$04A0–04BF` match the source byte for byte.
  Their SHA-256 is `{DIGEST}`. All 16 words differ. Index zero is transparent
  when sampled as OBJ. Of the remaining 15 only index 1 has equal RGB channels.

## Follow the actor and the drops separately

The table pairs at {address(0x86A680)} and {address(0x86A67A)} bind `$4F` to script
group/resource `15/15` and `$4C` to `0D/06`. The object service publishes
tile base `$20` or `$00` at `$7F:8200+resource` and base attribute `$2B` at
`$7F:8300+resource`. The initializer copies them to actor offsets `+$18` and
`+$11`. Bit 6 changes orientation. Bits 1–3 select palette 5 throughout.

* `+$01/+$02` on row 70 changes from patrol `02/00` to `04/00` at t40 and
  `04/02` at t41, returning to patrol at t70. The next selection at t110
  enters `04/06` at t111. After 128 updates it becomes `04/08` at t239,
  then resumes patrol at t259. Both bodies keep script group `$15` at
  `+$16`. The extension is assembled on the same actor. Neither requests a
  hostile slot in these visits.
* At t58, t155 and t252, the observed creator direct pages `$0E68` and `$0F28`
  (69 and 72) write `$1F` into `$1428` and `$1468` respectively. The drops
  copy group `$0D` and attribute `$2B`. The hostile pass has already run, so
  both first draw at t59. The right and left drops enter phase 4 at t84
  and t89. Both slots are free by t124.
* Across the 260 visits, the ordinary writer packs {counts[79]} crawler pieces,
  {counts[76]} emitter pieces and {counts[31]} drop pieces. Every piece from
  these owners selects OBJ 5. Sampling the emitter and drop tiles uses the
  `$06` worker throughout.

## Separate palette mismatch from tile placement

The assembly pointer at {address(0x8D803F)} selects the eight frame pointers
at {address(0x8D8735)}. The scatter entry at {address(0x86F1E1)} points to
{address(0x86F358)}. These are the two actual transfer records for resource `$15`.

| Staging WRAM | VRAM word | Bytes | Relative tile IDs | Source tile indices |
| --- | --- | ---: | --- | --- |
| `7F:0300` | `7200` | 320 | 0–9 | 0–9 |
| `7F:0440` | `7300` | 256 | 16–23 | 10–17 |

A contiguous array indexes the second row six tiles too far into the decoded
resource. To isolate that change, keep the OAM pieces, clipping, flips, source
worker and palette fixed. Compare the first opaque color index per owner and
coordinate against a single contiguous placement starting at VRAM word `$7200`.
The optional host check reads the packaged atlas, subtracts each frame origin,
and verifies every opaque coordinate and color index against this flat control.
It normalizes horizontal reflection with `x → −1−x`. Frame 6 submits one fully
transparent piece under both layouts.

| Assembly frame | First t, normal / flipped | Pieces | Native opaque colors | Native pixels | Flat pixels | Different opacity | Different index where both opaque |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(poses)}

Use the [exporter's RGB conversion]({source}/EnemyExtractor/RuntimeArtExporter.cs#L246-L253)
of eight times each five-bit component. Every native index used on these
crawler frames differs in RGB from the corresponding diagnostic gray. This
comparison precedes scene lighting, blending and background occlusion.

## Host handoff

In [the stage package]({source}/{LEVEL}), all 13 checked object origins and IDs
match. The [X1 roster]({source}/XSharp.Enemies.X1/Roster.cs#L34) supplies the
[crawler]({source}/XSharp.Enemies.X1/Enemies/Functional/RollingGabyoall.cs#L14-L22)
through [module lookup]({source}/XSharp/Engine/BaseEngine.cs#L5140-L5146).
The [recipe]({source}/{RECIPE}#L555-L578) chooses diagnostic grayscale.
Its [packaged definition]({source}/{ART}.json#L1-L16) has context −1/−1 and
tile bias 0. [Precache]({source}/XSharp.Enemies.Common/EnemyDefinition.cs#L163-L169)
uses this palette and sheet. [OnCreate]({source}/XSharp.Enemies.Common/ContentEnemy.cs#L56-L63)
selects the definition key.

For this actor, check `PaletteIndex = 38` with the
[byte offset reader]({source}/EnemyExtractor/SpriteExtractor.cs#L87-L92).
Use the two scatter destinations when preparing the frames. The existing
[context and flat paths]({source}/EnemyExtractor/RuntimeArtExporter.cs#L202-L227)
copy contiguous decoded chunks. Merely supplying context 4/3 still requires
the split inside this resource. Preserve the independent drop owner, leave
the other palette slots alone and compare both headings including frame 6.

## Selected executed instructions

| Bus / file | M/X bits | 65C816 | Observation |
| --- | --- | --- | --- |
{instructions(scene.image)}

## Reproduce and limits

From the repository root set `XSHARP_TEST_ROM_X1` to the approved private
image. The host check reads Git revision `{REVISION}` with `git show`.
The native and flat probes run without that checkout. Only numerical
comparisons leave memory.

```sh
python -B tools/parity/native_x1_factory_colors.py --write --check-host
python -B tools/parity/test_x1_factory_colors.py -v
```

These are linked event, object task, enemy and OAM probes with a fixed
camera. They do not replay the user's screenshot or execute the managed
renderer. Retest the final scene with the corrected exporter, including
the other crawler origins and a normal room transition. The stage, event
IDs and palette selection here apply only to X1. No X2 or X3 binding follows
from this result.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--check-host", action="store_true")
    args = parser.parse_args()
    scene = Factory(asm.load_game("X1"))
    result = describe(scene)
    if args.check_host:
        check_host(scene, result)
    report = render(scene, result)
    if args.write:
        DEST.write_text(report, encoding="utf-8", newline="\n")
    check(DEST.read_text(encoding="utf-8") == report, "Regenerate B309 with --write")


if __name__ == "__main__":
    main()

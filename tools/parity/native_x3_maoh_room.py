"""B362. X3 USA stage 00 CP2, doorway, presentation, arm attacks and damage."""

import argparse
from copy import deepcopy
from dataclasses import dataclass
from functools import lru_cache
import json
from zipfile import ZipFile

import annotated_routines as asm
from linux_movie_audit import require
from native_obj_order import Submission, address, mode1_winner
from native_object_programs import catalogue
from native_probe import Probe, X as INDEX_8
from native_resource_streams import descriptor, probe
from native_x3_bg_coverage import initial_tiles, occupied
from native_x3_object_order import Command, SELECTORS, execute
from native_object_pixels import object_page, opaque_points
from test_x3_intro_identity import run_job
from test_x3_stage01_checkpoint import load_stage, ready, scene

DEST = asm.ROOT/"docs/parity/cloud-reviews/b362-maoh-room.md"
BODY, DOOR, EVENT = 0x0D18, 0x1548, 0x1D78
ACTORS = tuple(range(BODY, BODY+9*64, 64))
STARTS = (0x01E067, 0x01E137, 0x01E18F, 0x01E1DA, 0x01E265, 0x02E7DE, 0x02E81B, 0x39BC7B, 0x39BCEB, 0x39BD94, 0x39BDC2,
          0x02E936, 0x02E963, 0x02E969, 0x02E989, 0x02E992)
SEEDS = {"aim": 0x8A95, "vertical": 0x1001, "oscillate": 0x07C2, "shoot": 0x07C2}


def begin(image):
    """Enter checkpoint 2 and complete READY with the original stage helpers."""
    p = load_stage(image, 2, stage=0)
    p.s = p.word(0x068067)
    for slot in (16, 32, 48, 96):
        p.put(0x36+slot, p.word(0x068067+slot//8), 2)
    p.put(0x7EFFC0, 0x8040, 2)
    p.put(0x7EFFC2, 0x20)
    p.put(0x09D6, 0x8A95, 2)
    p.run(0x008016, stop=(0x008047,), limit=7500)
    ready(p)
    p.run(0x008590)
    p.run(0x0085C5)
    return p


def buttons(t, shot=False):
    if t < 0:
        return 0
    run = 0x0100 if t < 480 else 0
    if (60 <= t < 225 and (t-60) % 25 < 23) or (shot and 1065 <= t < 1100):
        run |= 0x8000
    return run | (0x4000 if shot and t == 1086 else 0)


def visit(p, t, shot=False):
    """Grant the two relocated list readers between gameplay visits."""
    p.d = 0
    if p.word(0xA4):
        p.run(0x7E2239, stop=(0x7E22CC,), limit=12000)
    if p.word(0xA6):
        p.run(0x7E244E, limit=12000)
    require(not p.word(0xA4) and not p.word(0xA6), f"Undrained lists at {t}")
    keys = buttons(t, shot)
    p.put(0xA8, keys, 2)
    p.put(0xAA, keys & ~buttons(t-1, shot), 2)
    p.put(0x09CC, t)
    if t == 1034:
        p.put(0x1FB2, 1)  # Native command suppression before the end of the fill.
    scene(p, t)
    p.put(0x1F38, 0)


@dataclass(frozen=True)
class View:
    t: int
    door: int
    pilot: tuple
    camera: tuple
    bg2: tuple
    offset: int
    fade: tuple
    layers: int
    event: int
    ready: int
    parent: tuple
    slot: tuple
    hp: int
    guard: int
    receiver: int
    attr: int


def snapshot(p, t):
    def xy(a):
        return p.word(a), p.word(a+3)

    return View(t, p.byte(DOOR+1), (*xy(0x09DD), p.byte(0x09FF)), xy(0x1E5D), xy(0x1E9D), p.word(0x1EA4),
                tuple(p.byte(a) for a in (0xCB, 0xCC, 0xCD)), p.byte(0xC1), p.byte(EVENT+2),
                p.byte(0x7FCDA0), (*xy(BODY+5), p.word(BODY+60)), (p.byte(BODY+1), p.byte(BODY+2)),
                p.byte(BODY+39), p.byte(BODY+55), p.byte(BODY+40), p.byte(BODY+17))


def group(p):
    """Preserve only the nine $50 records in their actual pointer list order."""
    for j, selector in enumerate(SELECTORS):
        for k in range(p.byte(0xE8+j)):
            s = p.word(0x0700+64*j+2*k)
            if s in ACTORS and p.byte(s+10) == 0x50:
                require(p.byte(s+18) == selector, f"Unexpected selector {s:04X}")
                yield Submission(s, selector, p.word(s+5), p.word(s+8), p.byte(s+17),
                                 p.byte(s+22), p.byte(s+23), p.byte(s+24))


def palette(p):
    return tuple(bytes(p.byte(a+i) for i in range(32)) for a in (0x0320, 0x0480))


def approach(image, resources):
    p = begin(image)
    t = -1
    jobs, views, changes, admissions = [], [], [], {}
    hits = {pc: [] for pc in STARTS}
    prior = palette(p)
    samples = {}

    def grant():
        nonlocal t, prior
        t += 1
        visit(p, t)
        here = set(p.trace)
        for pc in STARTS:
            if pc in here:
                hits[pc].append(t)
        for a in (DOOR, BODY, EVENT):
            if p.byte(a) and p.word(a+10) in (0x8807, 0x50, 0x10):
                admissions.setdefault((a, p.word(a+10)), t)
        current = palette(p)
        if t >= 380 and current != prior:
            for n, (before, after) in enumerate(zip(prior, current, strict=True)):
                if before != after:
                    changes.append((t, n, next((addr for addr in (0x0CBB20, 0x0CBD20, 0x0CE908)
                                                if asm.read(image, addr, 32) == after), None)))
        prior = current
        views.append(snapshot(p, t))
        if t in (653, 809, 810, 811, 849, 900, 967, 968, 1034):
            samples[t] = project(p, views[-1], tuple(group(p)), resources)
        if t == 487:
            writes = [(a, b) for a, b in p.writes if a in (DOOR, DOOR+1)]
            require(writes == [(DOOR+1, 10), (DOOR, 0), (DOOR+1, 0)], "Door release order")
        if t == 489:
            require(all(p.word(s+62) == BODY for s in ACTORS[1:]) and
                    tuple(p.byte(s+11) for s in ACTORS[1:]) == (1, 0, 2, 3, 4, 5, 6, 7),
                    "Part links at admission")
        if 810 <= t <= 1034:
            require(p.word(0x1F1F) == BODY, "Boss pointer changed")

    while t < 1034:
        grant()
        for slot in (16, 32, 48):
            if p.byte(0x30+slot):
                first, entry, selectors = t, p.word(0x32+slot), p.word(0x1F18)
                task = run_job(p, slot, grant, ())
                jobs.append((first, t, entry, selectors, task.admissions))
    return p, views, jobs, hits, changes, admissions, samples


def combat(p, name):
    """Vary the incoming RNG word, and only for the shot trial supply Jump and Fire."""
    q = deepcopy(p)
    q.put(0x09D6, SEEDS[name], 2)
    rows, arms, probes = {}, {}, {}
    previous = None
    for t in range(1035, 1170):
        visit(q, t, name == "shoot")
        rows[t] = snapshot(q, t)
        state = (q.byte(BODY+2), q.byte(BODY+11), q.byte(ACTORS[1]+3), q.byte(ACTORS[2]+3),
                 q.byte(0x09FF), q.byte(BODY+39), q.byte(BODY+40))
        if previous != state:
            arms[t] = (state, tuple((q.word(a+5), q.word(a+8)) for a in ACTORS[1:3]),
                       tuple(group(q)), (q.word(BODY+26), q.word(BODY+28)))
            previous = state
        if t in (1035, 1086, 1090, 1091, 1092, 1150, 1151, 1152):
            probes[t] = (q.byte(0x10D8), q.word(0x10DD), q.word(0x10E0), q.trace.count(0x04BE35),
                         q.byte(0x1F56), tuple(q.byte(s+17) for s in ACTORS))
    return rows, arms, probes


def resources_for(image):
    data = catalogue("X3", image)
    palette_row = data["palettePrograms"][0x60]
    require(palette_row["program"] == "06:8532" and palette_row["rows"] == [
            dict(address="06:8532", source="0C:E908", count=16, firstColor=128)],
            "Different selector 6 palette")
    info = [(6, 0x48, 0x21C87B, 6432, 0x1000), (16, 0x82, 0x2799F4, 8192, 0x8000),
            (17, 0xA2, 0x28B8C2, 6304, 0x8000), (18, 0xA3, 0x28BFF4, 4096, 0x8000)]
    for selector, key, source, size, dest in info:
        addr = data["stages"][0]["selectors"][selector]
        listing, = [r for r in data["loadSets"] if r["address"] == addr]
        row = listing["records"][0]
        require(descriptor("X3", image, key)[1:] == (source, size) and
                (int(row["resource"], 16), row["outputBytes"], int(row["destinationWord"], 16)) ==
                (key, size, dest), "Unexpected Maoh load set")
        if selector == 6:
            require(row["paletteOffset"] == "00C0" and row["adjustment"] == 64, "Different OBJ row")
    table = 0x06A085
    p = Probe(image, db=6)
    for i, (size, destination) in enumerate(((8192, 0x4000), (6304, 0), (4096, 0x07FC)), 2):
        entry = table+p.word(table+p.word(table)+2*i)
        require((p.word(entry), p.word(entry+2), p.word(entry+4), p.byte(entry+6)) ==
                (size, destination, 0, 0x7F), "Different stage upload")
    vram, valid, _ = object_page("X3", image, data, 0, 6, {0x48})
    require(sum(valid) == 6432 and not any(initial_tiles(image)[:32]), "Unexpected initial or OBJ tile")
    worker, _ = probe("X3", image, 0x82)
    bg = bytes(v for a, v in worker.writes if 0x7F0000 <= a < 0x7F8000)
    require(len(bg) == 8192, "Wrong BG2 tile count")
    return vram, valid, bg


def background(p, tiles, x, y):
    """Resolve the same 16x16 maps loaded at checkpoint entry. Keep only point coordinates."""
    base = p.word(0x09C8)+(p.byte(0x09CA) << 16)
    require(base == 0x188000, "Different map descriptor table")

    @lru_cache(None)
    def descriptor_at(u, v):
        scene_id = p.byte(0x7EEC00+32*(v >> 8)+(u >> 8))
        map_id = p.word(0x7EA600+512*scene_id+32*((v & 255) >> 4)+2*((u & 255) >> 4))
        return p.word(base+8*map_id+4*((v >> 3) & 1)+2*((u >> 3) & 1))

    points = set()
    for v in range(y+1, y+225):
        for u in range(x & ~7, x+256, 8):
            word = descriptor_at(u, v & ~7)
            if not word & 1023:
                continue
            require(word & 1023 >= 768 and word >> 10 & 15 == 1, "Unexpected BG2 tile or priority")
            mask = occupied(tiles, word-768, v & 7)
            for bit in range(8):
                if mask & (128 >> bit) and x <= u+bit < x+256:
                    points.add((u+bit-x, v-y-1))
    return points


def geometry(image, view, actors, resources):
    vram, valid, _ = resources
    command = Command(0, 0, view.camera, 16, actors, (), 0, 0)
    pieces = execute(image, command)
    points = opaque_points(pieces, vram, valid)
    return len(pieces), points


def project(p, view, actors, resources):
    """Project one CPU snapshot on its own, without advancing or altering the route."""
    require((p.word(0xB9), p.word(0xBB)) == view.bg2 and p.byte(0xCF) == 9, "Different BG2 shadows")
    q = deepcopy(p)
    q.p &= ~INDEX_8
    q.run(0x7E20D2, stop=(0x7E20E6,))
    require(q.writes == [(0x06210F+i, b) for i, word in enumerate(view.bg2)
                         for b in (word & 255, word >> 8)], "Different BG2 port writes")
    require(palette(p) == (asm.read(p.image, 0x0CBD20, 32), asm.read(p.image, 0x0CE908, 32)),
            "Different color shadows")
    bg = background(p, resources[2], *view.bg2)
    pieces, points = geometry(p.image, view, actors, resources)
    common = bg.intersection(points)
    for xy in common:
        entry = points[xy][0][0].entry
        require(mode1_winner(9, entry, {2: False}) == "OBJ2", "Different BG2 priority")
    return (len(bg), min(y for x, y in bg), max(y for x, y in bg), pieces, len(points), len(common),
            tuple((a.owner, a.queue, a.pose & 127, address("X3", p.image, a)) for a in actors))


def measure(image):
    resources = resources_for(image)
    p, views, jobs, hits, changes, admissions, samples = approach(image, resources)
    controls = {name: combat(p, name) for name in SEEDS}
    arm_points = {}
    for name in ("aim", "vertical"):
        rows, arms, _ = controls[name]
        for t in (1035, 1052, 1112, 1129, 1130):
            actors = arms[t][2]
            pieces, points = geometry(image, rows[t], actors, resources)
            arm_points[name, t] = (tuple(a.owner for a in actors), pieces, len(points))
    return views, jobs, hits, changes, admissions, samples, controls, arm_points


def partial_allocation(image, vacancies):
    """Control only the free slots after the body, leaving the initializer intact."""
    p = Probe(image, db=6, d=BODY)
    p.put(BODY, 1)
    p.put(BODY+10, 0x50)
    p.put(0x1E5D, 6656, 2)
    p.put(0x1E60, 256, 2)
    for slot in range(BODY+64*(vacancies+1), 0x10D8, 64):
        p.put(slot, 1)
    p.run(0x02E81B, limit=9000)
    return (p.byte(BODY+57), tuple((s, p.byte(s+11), p.byte(s+2), p.word(s+62))
                                    for s in ACTORS[1:] if p.byte(s+10) == 0x50))


def package():
    with ZipFile(asm.ROOT/"XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel") as z:
        markers = json.loads(z.read("events/native.json"))
        objects = json.loads(z.read("entities/entities.json"))
    fields = ("index", "type", "id", "subtype", "x", "y")
    require([tuple(row[k] for k in fields) for row in markers if row["index"] in (90, 93, 94)] ==
            [(90, 0, 7, 136, 6648, 375), (93, 3, 80, 0, 6688, 368), (94, 2, 16, 0, 6784, 384)],
            "Different stage 00 markers")
    plane, = [r["Properties"] for r in objects if r["ClassName"] == "env_parallax_plane"]
    body, = [r["Properties"] for r in objects if r["ClassName"] == "original_object"
             and r["Properties"]["id"] == 80]
    require(body["origin"] == {"x": "6688", "y": "368"} and body["subid"] == 0, "Different deployment")
    return tuple(plane[k] for k in ("ActivationX", "BackgroundSwitchFrame", "StartDelay", "FadeFrames",
                                   "BackgroundRiseDelay", "BackgroundRiseX", "BackgroundRisePixels"))


def render(views, jobs, hits, changes, admissions, samples, controls, arm_points):
    activation, switch, delay, fade, wait, trigger, rise = package()
    first = next(v.t for v in views if v.pilot[0] >= activation)
    gate, down = hits[0x39BCEB][0], hits[0x39BD94][0]
    jobs_table = "\n".join(f"| {a}–{b} | 00:{pc:04X} | {key & 255:02X} | {key >> 8:02X} | {count} |"
                           for a, b, pc, key, count in jobs)
    color_table = "\n".join(f"| {t} | {['BG 1', 'OBJ 4'][i]} | {asm.label(a)} / {asm.offset(a):06X} |"
                            for t, i, a in changes)
    projection = []
    for t, (bg, top, bottom, pieces, points, common, records) in samples.items():
        v = views[t]
        projection.append(f"| {t} | {v.parent[1]} | {v.camera[1]} | {v.offset} | {v.bg2[1]} | "
                          f"{records[-1][2]} | {top}–{bottom} | {bg} | {pieces} | {points} | {common} |")
    arms = []
    for (name, t), (owners, pieces, points) in arm_points.items():
        _, events, _ = controls[name]
        state, positions, _, _ = events[t]
        which = int(name == "aim")
        x, y = positions[which]
        arms.append(f"| {name} | {t} | {state[0]:02X} | {state[2+which]:02X} | {x}, {y} | "
                    f"{len(owners)} | {pieces} | {points} |")
    shot, _, probes = controls["shoot"]
    damage = []
    for t in (1086, 1090, 1091, 1092, 1150, 1151):
        v = shot[t]
        active, x, y, _, _, attr = probes[t]
        damage.append(f"| {t} | {f'{x}, {y}' if active else '–'} | {v.parent[1]} | {v.hp:02X} | "
                      f"{v.hp & 127} | {v.receiver:02X} | {v.guard} | {attr[0]:02X} / {attr[1]:02X} |")
    return f"""# B362. Maoh the Giant from the last checkpoint

The X3 USA CPU probe takes the stage 00 checkpoint 2 entrance,
climbs to the door, runs the camera transition and both loading
services, and reaches the first attack without repositioning the
player, editing the terrain or inserting the boss. The three
important boundaries are the first X threshold at visit {first}, the
active transition at {gate} and the first descending fade at {down}.
The last two are {down-gate} visits apart in this schedule.

## Inputs and boundaries

Use the USA SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`.
Times below are zero-based CPU gameplay visits after READY.
Addresses, selectors and state bytes are hexadecimal. File offsets
are headerless. Coordinates, counters and pose numbers are decimal.

* Run the [checkpoint setup](../../../tools/parity/test_x3_stage01_checkpoint.py)
  with the original terrain buffers, eight entry sweeps, held Right
  from t0 through t479 and Jump in 23-visit pulses beginning at
  60, 85, 110, 135, 160, 185 and 210. Release Jump after 224.
  The last pulse is truncated. Use native input mappings, supplied
  logic counters $09CB and $09CC and initial seed $8A95.
  Supply $8040 at $7E:FFC0 and $20 at $7E:FFC2 during setup.
* Grant the copied CPU list readers between visits. Run the
  [job scheduler](../../../tools/parity/test_x3_intro_identity.py)
  with immediate grants and no additional resource-reader stalls.
  Clear work counter $1F38 after each gameplay pass.
  Set $1FB2 at 1034 to bypass an external command handshake.
  Stop each stage pass at $00:9C57 before the display packer.
  A CPU visit does not establish elapsed hardware time.
* Start four independent controls from the same post-fill state,
  changing only the supplied incoming RNG word and the stated inputs.
  These are controlled branches of the encounter. No capture or
  recorded input timing is claimed.

## Door, marker admission and activation

| Stage marker | Slot | First live record | Original position | Type and ID |
| --- | --- | ---: | --- | --- |
| 90 | $1548 | {admissions[DOOR, 0x8807]} | 6648,375 | 0 / $07, subtype $88 |
| 93 | $0D18 | {admissions[BODY, 0x50]} | 6688,368 | 3 / $50 |
| 94 | $1D78 | {admissions[EVENT, 0x10]} | 6784,384 | 2 / $10 |

The [door](../native-code/x3/x3-boss-door.md) writes modes $04,
$06, $08 and $0A on visits {hits[0x01E137][0]}, {hits[0x01E18F][0]},
{hits[0x01E1DA][0]} and {hits[0x01E265][0]}. On the last visit the same pass
writes $0A to $1549, then clears $1548 and $1549. A snapshot
at the end of that pass sees zero. The camera moves from
(6400,256) through (6656,256) to (6784,256). Both the
[body](../native-code/x3/x3-actor-50.md) and
[fade event](../native-code/x3/x3-event-0f.md) have records during
the crossing. Their first observed dispatches occur only at
{hits[0x02E7DE][0]}. X has already passed the threshold then.

At 488 the body advances its setup step and the transition passes
the threshold. At 489 the native initializer requests two leaders
and six followers, in subtype order 1, 0, 2, 3, 4, 5, 6, 7. Each
stores $0D18 at +$3E. The allocated slots are $0D58 through $0F18
in $40-byte steps. Leaders receive +$02=$12 and followers $14.
Separate tests exhaust the 15-slot pool with 0 through 8 vacancies
after the parent. They preserve only the admitted prefix. A single
vacancy gives subtype 1. This does not establish that a shortage
occurs on the original approach.

### Loading and fade

The blocker at $39:BD2D (file $1CBD2D) reads $0040. The second
wait at $39:BD64 (file $1CBD64) checks $1F5D bit 2. Keep the
selectors and busy flags separate. The table uses the values at
job entry, including the increment before each tile service.

| Visits | Job | $1F18 | $1F19 | Grants |
| --- | --- | --- | --- | ---: |
{jobs_table}

The fade climbs through t612, drops BG3 from the main-screen mask
($17 to $13) and holds black for eight visits. At 620 the event
zeros both BG2 coordinates and sets offsets (256,1008). The three
loader pairs place resources $82, $A2 and $A3 using stage records
$06:A13B, $06:A146 and $06:A151. The source of each upload is
$7F:0000. The sizes are 8192, 6304 and 4096 bytes at VRAM words
$4000, $0000 and $07FC. The event restores selector 6, clears
$1F19 and restores $17 at 653. The 127 descending updates finish
at 779. The next 30 tracked updates publish $7F:CDA0 at 809.
Only the next actor pass stores D at $1F1F and enters the rise.

```asm
39:BDC0  LDA #$01         ; M8/X8, event D=$1D78
39:BDC2  STA $7FCDA0      ; readiness after tracking
02:E923  REP #$20         ; file $016923, body D=$0D18, DBR=$06
02:E925  LDA $09DD        ; M16/X8
02:E928  CMP #$1AFE       ; X >= 6910 in this room
02:E92B  BMI $E94A        ; negative result waits
02:E92D  LDA $7FCDA0
02:E931  AND #$00FF
02:E934  BEQ $E94A        ; the X threshold alone cannot start the rise
02:E936  TDC
02:E937  STA $1F1F        ; retain the parent pointer
02:E93A  SEP #$30
02:E93C  LDA #$02
02:E93E  STA $02
02:E963  DEC $08          ; later visits, M16/X8, world Y 472 to 315
02:E965  INC $1EA4        ; add one to the BG2 vertical offset
```

## Body on BG2 and component sprites

The probe tracks two 16-color shadows from t380 through t1034.

| Visit | Row | Source bus / file |
| ---: | --- | --- |
{color_table}

Selector 6 at $08:88EE supplies OBJ resource $48, 6432 bytes from
$21:C87B. The palette program is $06:8532 with adjustment $40.
The $82 worker reads $27:99F4. Its 256 tiles supply BG2 characters
768 through 1023. Decode the current scene and map buffers
($7E:EC00 and $7E:A600), then resolve the 16×16 descriptors at
$18:8000. Each nonzero tile touched below is low priority, palette 1.
The native tile-zero initialization is transparent.

Keep world X at +$3C separate from the projected X at +$05.
At $02:E876 the controller restores the raw coordinate. At $02:E89A
it adds the low nine camera bits and subtracts the low eight BG2
bits. At the settled camera this gives 6912 + 128 − 64 = 6976.
The two leaders start 80 pixels to either side. Reapplying the
correction to the last projected X would cause drift.

Read the real pointer lists, filter to actor $50 and preserve
their order. During the rise queue 4 contains $0D58 and $0D98,
then queue 6 contains $0D18. Six allocated followers stay out of
the list. The group is $45, attribute $29. The leaders use
$0F:B72B and the body uses $0F:B78D on pose 2. The fill-exit
body assembly is {asm.label(samples[1034][-1][-1][3])}.

Run the CPU packer and CX4 command zero with 16 reserved entries.
Check the $210F/$2110 writes from $7E:20D2 on a copy. HOFS is
3648 in every row. Use VOFS + screen Y + 1 for the source row.
The last four columns count accepted pieces, opaque OBJ points
and their overlap with the background after counting BG2 points.
OBJ2 wins over low BG2 on every overlap.

| t | Body Y | Camera Y | $1EA4 | VOFS | Pose | BG2 rows | BG2 | Pieces | OBJ | Shared |
| ---: | ---: | ---: | ---: | ---: | ---: | --- | ---: | ---: | ---: | ---: |
{chr(10).join(projection)}

The Y test runs before the decrement. The 157 moves finish at 967.
The next visit selects the fill and sets timer 2. From 970 through
1032 every second visit adds one HP. At 1034 the full-bar test
restores receiver $10 from $1F57 and selects action $06.

## First attacks and damage

The [attack dispatch](../native-code/x3/x3-actor-50.md) at
$02:E9B2 (file $0169B2) consumes an RNG result and checks
$1F56. Two consecutive oscillations force an attack choice. The
following controls supply the RNG at $09D6 just before t1035.

* **Aim, $8A95.** Action $0A sets marker $81. The active leader
  is $0D98. The body speed template is (248,992) in 8.8 units.
  The unsteered player loses one HP at 1045 ($10 to $8F, low seven
  bits 15). The camera then follows the displacement.
* **Vertical, $1001.** Action $08 sets marker $80. Leader $0D58
  moves at the opposite side with template (0,1024). Its projected
  X is 7056, beyond the right edge of this view. More OAM entries
  alone do not prove more visible pixels.
* **Oscillate, $07C2.** Action $0C returns to $06 at 1162 and
  starts another oscillation at 1163. The $60 countdown expires
  before the Y equality. No player or boss HP is lost in this
  no-input window.

| Trial | t | Body step | Leader +$03 | Leader X,Y | Queued | Pieces | OBJ |
| --- | ---: | --- | --- | --- | ---: | ---: | ---: |
{chr(10).join(arms)}

Aim adds $0DD8, $0E58 and $0ED8 to queue 4. Vertical adds $0E18,
$0E98 and $0F18 instead. The leader holds for 60 visits, then
returns. It clears the parent marker at 1129. The parent observes
that change at 1130, when the three extra records leave the queue.

**Shot, $07C2.** Supply Jump at 1065–1099 and Fire at 1086. Use
the live $10D8 projectile and original collision path without
injecting a hit. A missing pellet is shown as a dash.

| t | Pellet X,Y | Body Y | +$27 | HP | +$28 | +$37 | Body / leader attributes |
| ---: | --- | ---: | --- | ---: | --- | ---: | --- |
{chr(10).join(damage)}

The [receiver](../native-code/x3/x3-boss-damage.md) loses two HP.
The hit bit clears on the next visit. The 60-visit protection ends
at 1151. The two leaders copy the parent's flash. On 1092 the six
unqueued followers still have $29.

## Engine handoff and limits

The stage 00 package and `ParallaxPlane.cs` at XSharp `79557df3`
use activation X {activation}, switch {switch}, start delay {delay},
fade {fade}, wait {wait}, rise threshold {trigger} and travel {rise}.

The source sets delay on the first eligible call to `Advance` and
decrements it on later calls. Assuming a call on every visit,
starting at the first X crossing ({first}) would give a BG2 switch at
{first+switch} and a descending fade at {first+delay}. Starting at the active event
({gate}) would give a switch at {gate+switch}, matching the native reset, but
a descending fade at {gate+delay}, still {down-gate-delay} visits early in this schedule.
The actual host call cadence during the door lock is unverified.
Check that lock and loading grants independently before tuning any
fixed duration. Preserve the BG2 body, the per-side follower queues
and the body-relative receiver position.

These are CPU and isolated projection controls. They omit full
PPU timing, BG1, BG3 composition, HUD, player occlusion and
other objects. No claim is made about an exact final screenshot
or a measured XSharp run. The packaged fight still needs both
mixed and X3 profiles. The nonlethal controls end at 1169.
For the separately seeded defeat and exit see
[the background boss controls](../../../tools/parity/test_x3_background_defeat.py)
and [the fixed-slot handoff](../../../tools/parity/test_x3_maoh_exit.py).
X1 and X2 do not run this X3 encounter.

With the pinned private image available, run in `tools/parity`.

```sh
python -B native_x3_maoh_room.py --write
python -B -m unittest test_x3_maoh_room
```

Omitting `--write` compares the report in place.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    report = render(*measure(asm.load_game("X3")))
    if args.write:
        DEST.write_text(report, encoding="utf-8", newline="\n")
    elif DEST.read_text(encoding="utf-8") != report:
        raise SystemExit("Maoh report differs. Review before using --write.")


if __name__ == "__main__":
    main()

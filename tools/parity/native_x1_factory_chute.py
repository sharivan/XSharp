"""B307. Admit stage 04 chute/press pairs and follow both child variants on the original map."""
import argparse
import hashlib
from copy import copy
from io import BytesIO
import json
from zipfile import ZipFile

import annotated_routines as asm
import native_camera_preload as preload
import native_layouts as layouts
import native_placements as placements
from managed_field_symbols import source_bytes
from native_x1_stage_composition import _camera
from test_x1_bank81_effects import foreground
from test_x1_bank81_successors import player_probe
from test_x1_bank82_successors import motion, select
from test_x1_boss_victory import _queue_reset
from test_x1_player_stagger import _one
from test_x1_stage_admission import _right


DEST = asm.ROOT / "docs/parity/cloud-reviews/b307-factory-chute.md"
REVISION = "8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b"
LEVEL = "XSharp.LevelSandbox/Assets/Levels/X1/04.xlevel"
P, PRESS, CHILD, EVENT, SHOT = 0xBA8, 0xE68, 0xEA8, 0x1D08, 0x1428
# Emitter row, adjacent compressor, held camera left and player X.
PAIRS = {55: (56, 4384, 4400), 57: (58, 4640, 4656), 60: (59, 4928, 5136)}
STOPS = (0x849D07, 0x84A46D, 0x849FBF)


def check(condition, reason):
    if not condition:
        raise ValueError(reason)


def fork(p):
    """Independent WRAM and observation buffers. The decoded ROM cache can be shared."""
    q = copy(p)
    q._ram = p._ram.copy()
    q._ports = p._ports.copy()
    q.trace, q.writes, q.executed, q.branch_results, q.ram_code = [], [], {}, {}, {}
    return q


def position(p, slot):
    return p.word(slot + 5), p.word(slot + 8)


class Factory:
    def __init__(self, image):
        self.image = image
        self.rows = placements.decode_directory(image, placements.DIRECTORIES["X1"])[4][2]
        self.raw = preload.build(image, 4, self.rows)
        self.raw._ram.update(foreground(image, 4)._ram)
        self.raw.put(0xB95, layouts.pointer_rows(image, layouts.GAMES["X1"])[4][3], 3)
        check([r.index for r in self.rows if (r.kind, r.selector) == (2, 28)] ==
              [1, 2, 4, 5, 6, 8, 55, 57, 60], "Unexpected $1C rows")
        check([r.index for r in self.rows if (r.kind, r.selector) == (3, 57)] ==
              [56, 58, 59, 61], "Unexpected $39 rows")

    def check_host(self):
        with ZipFile(BytesIO(source_bytes(LEVEL, revision=REVISION))) as archive:
            placements.verify_events("X1", 4, self.rows, json.loads(archive.read("events/native.json")))
            entities = json.loads(archive.read("entities/entities.json"))
        origins = {}
        for e in entities:
            properties = e.get("Properties", {})
            if point := properties.get("origin"):
                origins.setdefault((int(point["x"]), int(point["y"])), []).append(
                    (e["ClassName"], properties.get("id"), properties.get("subid")))
        for i in (*PAIRS, 56, 58, 59, 61):
            r = self.rows[i]
            expected = [] if i in PAIRS else [("original_object", 57, 0)]
            check(origins.get((r.x, r.y), []) == expected, f"Package at stage 04 row {i}")

    def admit(self, p, index):
        row = self.rows[index]
        # Single right-edge column crossings, no implied player route between them.
        claims = _right(p, self.rows, row.column * 32 - 256, 256, row.x - 128)
        slot = EVENT if index in PAIRS else PRESS
        check(claims == [(index, slot)], f"Unexpected claims at {index}: {claims}")
        check(0x80DD75 in p.trace and 0x80DCF1 in p.trace, "Missing admission")
        return slot

    def prepare(self, index, variant):
        press, left, player_x = PAIRS[index]
        p = fork(self.raw)
        for row in sorted((index, press)):
            self.admit(p, row)
        _camera(p, left, 256, player_x)
        p.put(P + 8, 400, 2)
        p.put(P + 0x20, 0xA552, 2)
        p.put(P + 0x27, 16)
        p.put(0xBA6, (0x102, 0x100)[variant], 2)
        p.put(0x1F19, 1)  # Skip the player terrain and camera in this window.
        cycle(p, -1)
        check((p.word(EVENT + 2), p.byte(CHILD), p.byte(PRESS + 1)) == (1, 0, 2), "Init")
        cycle(p, 0)
        check(p.trace.index(0x80D500) < p.trace.index(0x80D3B1) < p.trace.index(0x83FF08)
              < p.trace.index(0x83FF25) and p.trace.count(0x849086) == 1, "Wrong spawn order")
        check((p.word(EVENT + 2), p.word(0xBA6), p.word(CHILD), p.word(CHILD + 10), p.word(CHILD + 12)) ==
              (240, (0x305, 0x303)[variant], 1, 42 + 256 * variant, 0), "Wrong draw or child")
        check(position(p, CHILD) == position(p, EVENT), "Wrong child origin")
        return p


def cycle(p, t):
    _queue_reset(p, t)
    select(p, 0)
    p.run(0x80D267, stop=(0x80D2AD, *STOPS), limit=40000)
    check((p.pc, p.db, p.m, p.ix, p.s) == (0x80D2AD, 0x86, 8, 8, 0x1FF), f"Pass {t} at {p.pc:06X}")


def rearm(scene, p, index):
    for shift, expected in ((64, 1), (65, 0)):
        p.put(0x1E4D, scene.rows[index].x + shift, 2)
        select(p, 0)
        p.run(0x80D3B1, limit=4000)
        check((p.byte(EVENT), p.byte(preload.OCCUPANCY + 5 * index), 0x828387 in p.trace) ==
              (expected, expected, not expected), "Wrong source retention")
    scene.admit(p, index)
    check(p.word(EVENT) == 1 and p.word(EVENT + 2) == 0, "Event did not rearm cleanly")


def trace_child(trajectory, p, slot):
    # Preserve fractions, speed, pose, palette, material and collision descriptor.
    trajectory.update(bytes(p.byte(slot + i) & (127 if i == 23 else 255)
                            for i in (1, 4, 5, 6, 7, 8, 9, 26, 27, 28, 29, 17, 22, 23, 46, 32, 33)))


def entrance(scene, index, variant):
    """The earlier $03 markers run without a press and retry after 143 visits."""
    row = scene.rows[index]
    p = fork(scene.raw)
    check(_right(p, scene.rows, row.column * 32 - 256, 512, row.x - 128) == [(index, EVENT)], "Entrance claim")
    _camera(p, row.x - 128, 512, row.x - 104)
    p.put(P + 8, 680, 2)
    p.put(P + 0x20, 0xA552, 2)
    p.put(P + 0x27, 16)
    p.put(0xBA6, (0x102, 0x100)[variant], 2)
    p.put(0x1F19, 1)
    cycle(p, -1)
    cycle(p, 0)
    # Without a press the first regular slot holds the child itself.
    slot = PRESS
    check(p.word(slot + 10) == 42 + 256 * variant and position(p, slot) == (row.x, 523), "Entrance spawn")
    trajectory = hashlib.sha256()
    for t in range(1, 144):
        check(p.word(EVENT + 2) == 144 - t, "Entrance clock")
        cycle(p, t)
        check(p.byte(slot) and p.trace.count(0x879B70) == 1, "Early release")
        trace_child(trajectory, p, slot)
    check(p.word(EVENT + 2) == 143 and 0x83FF25 in p.trace, "Entrance retry")
    return trajectory.hexdigest().upper()


def course(scene, index, variant, keep=()):
    p = scene.prepare(index, variant)
    start = scene.rows[index]
    phases, presses, shots, saved = [], [], [], {}
    trajectory = hashlib.sha256()
    conversion = impact = None
    for t in range(1, 501):
        if t in keep:
            saved[t] = fork(p)
        if t == 240:
            # Block a second birth. Do not change the timer or the child.
            p.put(P + 5, start.x + (39 if index == 60 else -39), 2)
        previous = p.byte(CHILD + 1), p.byte(PRESS + 1)
        cycle(p, t)
        if t == 1:
            check((p.byte(CHILD + 39), p.word(CHILD + 32)) ==
                  ((8, 0xCE16), (12, 0xCE2A))[variant], "Child identity")
        check(p.word(EVENT + 2) == max(1, 240 - t) and p.byte(EVENT) == 1, f"Timer {t}")
        check(0x83FF08 not in p.trace and p.trace.count(0x879B70) == 1, "Unexpected additional child")
        if p.byte(CHILD):
            trace_child(trajectory, p, CHILD)
        if previous[0] != p.byte(CHILD + 1):
            phases.append((t, p.byte(CHILD + 1), *position(p, CHILD), p.byte(CHILD + 46)))
        if previous[1] != p.byte(PRESS + 1):
            presses.append((t, p.byte(PRESS + 1), *position(p, PRESS)))
        if 0x828358 in p.trace:
            slot = SHOT + 64 * len(shots)
            check((p.word(slot), p.word(slot + 10), p.word(slot + 32)) == (1, 0x913, 0xCE3E), "Shot")
            shots.append((t, *position(p, slot), motion(p, slot)[2]))
        if 0x87A00D in p.trace:
            check(conversion is None and p.byte(PRESS + 1) == 6 and p.word(CHILD + 32) ==
                  (0xCE20, 0xCE34)[variant], "Conversion gate")
            conversion = t
        if 0x83E38D in p.trace:
            check(impact is None and p.byte(PRESS + 1) == 8 and p.byte(PRESS + 53) == 44, "Impact gate")
            impact = t
        if not p.byte(CHILD):
            check(p.word(CHILD) == 0 and 0x828398 in p.trace and 0x879BD8 in p.trace
                  and 0x879B89 not in p.trace, "Expected camera release")
            break
    else:
        raise ValueError("Child failed to retire")
    check([r[1] for r in phases] == [2, 8, *([] if variant else [4]), 6, 2, 10, 0], "Child phases")
    check([r[1] for r in presses] == [4, 6, 8, 2] and presses[1][0] < conversion < impact, "Press phases")
    check(bool(shots) != bool(variant) and all(row[0] < conversion for row in shots), "Late shot")
    rearm(scene, p, index)
    return dict(index=index, variant=variant, phases=phases, press=presses, conversion=conversion,
                impact=impact, shots=shots, trajectory=trajectory.hexdigest()), saved


def contact(src, dx, dy, *, floor=0):
    """One intact child dispatch, omitting the press to isolate the child's footprint."""
    p = fork(src)
    x, y = position(p, CHILD)
    for offset, value in ((5, x + dx), (8, y + dy)):
        p.put(P + offset, value, 2)
        p.put(P + offset + 29, value, 2)
    p.put(P + 43, floor)
    p.put(P + 44, 0)
    select(p, CHILD)
    p.run(0x80D546, stop=STOPS, limit=15000)
    check(p.pc not in STOPS[1:], "Unexpected contact boundary")
    return (p.word(P + 5) - x - dx, p.word(P + 8) - y - dy, p.byte(P + 44),
            0x82C70E in p.trace, 0x849B03 in p.trace, p.pc == 0x849D07)


def player(src, dx, dy, pads):
    """Branch immediately before visit 42. Use the existing player/action + terrain windows."""
    p = fork(src)
    p.put(0x1F19, 0)
    setup = player_probe(p.image, 8, 2, a=0x26)
    setup.run(0x848F07)
    for address in range(P, P + 0x90):
        p.put(address, setup.byte(address))
    p.put(P, 1)
    for i, mask in enumerate(asm.read(p.image, 0x86EE20, 6)):
        p.put(0x7EFFC0 + i, mask)
    for offset, delta in ((5, dx), (8, dy)):
        coordinate = p.word(CHILD + offset) + delta
        p.put(P + offset, coordinate, 2)
        p.put(P + offset + 29, coordinate, 2)
    p.put(P + 28, 0xFF00, 2)
    facing = 64 if dx <= 0 else 0
    p.put(P + 0x69, facing)
    p.put(P + 0x11, facing | 0x22)
    steps = []
    for t, pad in enumerate(pads, 42):
        actions = _one(p, t, pad)
        check(0x849B03 not in p.trace, "Unexpected body test during the rider window")
        steps.append(dict(t=t, action=p.word(P + 2), flags=p.byte(P + 44), carried=0x82C70E in p.trace,
                          prior=p.byte(P + 0x5E), kick=0x819687 in actions, pos=position(p, P),
                          rate=motion(p, P)[2:], child=position(p, CHILD)))
    return steps


def next_birth(src, separation, *, cap=False, full=False):
    """Revisit just the event sweep on the visit due to allocate the second child."""
    p = fork(src)
    p.put(P + 5, p.word(EVENT + 5) - separation, 2)
    for i in range(13 if full else 3 if cap else 0):
        slot = CHILD + 64 * (i + 1)
        p.put(slot, 1)
        p.put(slot + 10, 0x2A if cap else 0x39)
    select(p, 0)
    p.run(0x80D3B1, limit=5000)
    return (p.word(EVENT + 2), p.trace.count(0x84A1D0), p.trace.count(0x828321),
            p.trace.count(0x849086), p.word(CHILD + 64 + 10))


def describe(scene):
    runs = []
    branches = {}
    for index in PAIRS:
        for variant in (0, 1):
            keep = ((96, 240, 360) if variant == 0 else (23, 34, 41, 42, 360)) if index == 55 else ()
            run, saved = course(scene, index, variant, keep=keep)
            runs.append(run)
            if keep:
                branches[variant] = saved
    gun, block = branches[0], branches[1]
    support = []
    for p, start, half_width in ((block[42], -29, 22), (gun[360], -7, 27), (block[360], 0, 26)):
        for y in range(start - 1, start + 8):
            row = contact(p, 0, y)
            on = start <= y <= start + 6
            check(row[3:] == (on, False, False), "Wrong upper contact")
        for side in (-1, 1):
            for gap in (half_width - 1, half_width, half_width + 1):
                row = contact(p, side * gap, start + 12)
                check(row[0] == side * int(gap < half_width)
                      and row[2:] == ((1 if side < 0 else 2) if gap <= half_width else 0,
                                      False, False, False), "Wrong lateral contact")
        support.append((p.word(CHILD + 32), start, start + 6, half_width, position(p, CHILD)[1] + start))
    for t in (34, 41):
        check(contact(block[t], 0, -29) == (0, 0, 0, False, False, False), "Rebound support")
    check(contact(block[23], 0, -29) == (0, 6, 4, True, False, False), "Falling carry")
    for y in range(30, 40):
        for floor in (0, 4):
            requested = floor == 4 and 31 <= y <= 38
            check(contact(block[23], 0, y, floor=floor)[-2:] == (requested, requested and y < 38), "Underside")
    for dx in (-18, -17, 19, 20):
        check(contact(gun[96], dx, 0)[-2:] == (True, -17 <= dx <= 19), "Shooter body contact")
    check(next_birth(gun[240], 39) == (1, 0, 0, 0, 0), "Close player")
    check(next_birth(gun[240], 40) == (240, 1, 1, 1, 0x12A), "Second birth")
    check(next_birth(gun[240], 40, cap=True) == (1, 1, 0, 0, 42), "Actor cap")
    check(next_birth(gun[240], 40, full=True) == (240, 1, 1, 0, 57), "Occupied pool")
    rider = player(block[42], 0, -31, [0] * 15)
    check(not rider[0]["carried"] and all(r["carried"] and r["flags"] == 4 for r in rider[1:]), "Ride")
    kicks = []
    for side, direction in ((-1, 0x100), (1, 0x200)):
        pads = [direction] * 3 + [direction | 0x8000] * 9
        rows = player(block[42], side * 22, -11, pads)
        outside = player(block[42], side * 31, -11, pads[:4])
        check(rows[1]["action"] == 0x12 and rows[3]["kick"] and rows[3]["action"] == 0x10
              and rows[8]["rate"] == (side * 376, 1363) and outside[-1]["action"] == 0x208, "Wall kick")
        kicks.append(rows)
    return runs, support, rider, kicks


def address(pc):
    return f"`{asm.label(pc)}` / `{asm.offset(pc):06X}`"


def sites(image, entries):
    """Disassemble selected executed sites under the widths of their respective callers."""
    lines = []
    for pc, m, ix, note in entries:
        ins = asm.decode(image, pc, m, ix)
        lines.append(f"| {address(pc)} | {m}/{ix} | `{ins.mnemonic} {ins.operand}` | {note} |")
    return "\n".join(lines)


def render(scene, result):
    runs, support, rider, kicks = result
    root = f"https://github.com/sharivan/XSharp/blob/{REVISION}"
    sources, outcomes, launches = [], [], []
    for index, (press, left, px) in PAIRS.items():
        a, b = scene.rows[index], scene.rows[press]
        sources.append(f"| {index} | {address(a.address)} | {a.x},{a.y} | {press} | "
                       f"{address(b.address)} | {b.x},{b.y} | {left} | {px} |")
    for run in runs:
        i, variant = run["index"], run["variant"]
        phase = run["phases"]
        land, belt, edge, hot, end = phase[1], phase[-4], phase[-3], phase[-2], phase[-1]
        pressure = run["press"][0][0]
        times = ", ".join(str(r[0]) for r in run["shots"]) or "—"
        outcomes.append(f"| {i}/{variant} | {land[0]} at {land[2]},{land[3]} | `{land[4]:02X}` | "
                        f"{belt[0]} | {times} | {pressure} | {run['conversion']} | {run['impact']} | "
                        f"{edge[0]} at {edge[2]} | {hot[0]} | {end[0]} at {end[3]} |")
        for t, x, y, vx in run["shots"]:
            launches.append(f"| {i} | {t} | {x},{y} | {vx // 256:+} |")
    upper = [f"| `{d:04X}` | {lo} through {hi} | {side} | {world} |" for d, lo, hi, side, world in support]
    moves = []
    for name, rows in zip(("Neutral", "Right + Jump", "Left + Jump"), (rider, *kicks)):
        for r in rows:
            if r["t"] in (42, 43, 45, 50, rows[-1]["t"]):
                x, y = r["pos"]
                moves.append(f"| {name} | {r['t']} | {x},{y} | {r['child'][0]} | "
                             f"`{r['action']:04X}` | {r['prior']} | {r['flags']} | "
                             f"{r['rate'][0]},{r['rate'][1]} |")
    trace = sites(scene.image, (
        (0x80D271, 8, 8, "Visit the 15 regular records in address order."),
        (0x80D2AA, 8, 8, "The type 2 event sweep follows the regular sweep."),
        (0x83FED1, 16, 8, "Spend one eligible visit. Z set permits reload and an attempt."),
        (0x83FF08, 8, 8, "Z set on return means the regular allocator found a slot."),
        (0x83FF29, 8, 16, "The zero result selects the shooter. X still addresses the child."),
        (0x879C77, 8, 8, "Falling platform. The caller also reads the overlap scratch words on a miss."),
        (0x879CB0, 8, 8, "The floor bit can enable a second underside check."),
        (0x879D85, 8, 8, "Test the upper face or the sides before the belt moves the actor."),
        (0x879D98, 8, 8, "The first overlapping regular record must be a descending $39."),
        (0x879DD4, 8, 8, "Allocate in the hostile pool. Success leaves M8/X16 and Z set."),
        (0x87A00D, 8, 8, "Latch conversion. The old ordinary body check is now suppressed."),
        (0x82C71A, 16, 8, "Transfer integer X motion to the rider and preserve both fractions."),
        (0x879BD8, 8, 8, "Carry clear retains the child. Carry set falls through to release."),
    ))
    return f"""# B307 · Both factory chute outputs can become platforms

The shooter becomes a platform **before the press reaches the belt**.
Its first shot can still escape. The other output supports X even on the
way down, loses that support during its rebound and allows a wall kick
from either side on the belt. Both compressed variants put the player's
standing origin at the same height despite their different actor origins.

This extends [R160]({root}/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r160-factory-ceiling-chute-actors-b307)
and the [timer](../native-code/x1/x1-event-1c.md),
[surface](../native-code/x1/x1-shared-879d6a.md),
[shot](../native-code/x1/x1-shared-879e3f.md) and
[press](../native-code/x1/x1-actor-compressor.md) analyses with six
CPU runs on the original stage 04 foreground. X1 USA 1.0, SHA-1
`{asm.REVISIONS['X1']}`. Coordinates, visits and event indices are decimal.
Address pairs give SNES bus and headerless ROM offset in hex.

## Bind the emitter to type 2

The [packaged stage]({root}/{LEVEL}) at `{REVISION[:9]}` has the original
rows in `events/native.json`. In `entities/entities.json`, the four presses
use `original_object` ID 57 and parameter zero. There is no entity origin
at any of the three chute coordinates below. Verify admission separately
from the data export in the host. A fixed type 3 placement would bypass
the random draw, the occupancy rules and the independent source lifetime.

| Chute | Bus / offset | Origin | Press | Bus / offset | Origin | Camera X | Player X |
| ---: | --- | --- | ---: | --- | --- | ---: | ---: |
{chr(10).join(sources)}

The other six type 2 `$1C` rows have Y 523 and parameter 3. The three above
have parameter zero. The belt below row 60 carries left toward row 59.
Press 61 at X 5232 lies on the other side of the chute.

For each pair the original directory builder and two controlled right-edge
crossings claim the source records in ascending column order. The press
occupies `$0E68` and the emitter `$1D08`. Their `+$0C` links point to their
own five-byte records under `$7E:FA02`. Hold the listed camera X, camera Y
256 and player Y 400. On t−1 the press and event initialize. On t0 the
event allocates `$0EA8` with ID `$2A`, no source link and phase zero.
The regular sweep has already passed. On t1 the child initializes.
The two supplied `$0BA6` words `0102` and `0100` become `0305` and `0303`
through `$84:9086`. Their bit 1 selects parameter 0 (8 HP) and 1 (12 HP).

## First child through release

Each t counts one `$80:D267` through `$80:D2AC` window. The landing column
marks entry into rebound `08`. The next eight visits execute the rebound.
Only variant 0 next spends 53 visits in phase `04`. The belt column gives
the visit entering `06`. Pressure starts the press tremor, conversion changes
the child's descriptor and impact is the later press-to-floor contact.

| Row/variant | Landing t at X,Y | Material | Belt t | Shot t | Pressure t | Conversion t | Impact t | Leave belt t at X | Enter `0A` t | Free t at Y |
| --- | --- | --- | ---: | --- | ---: | ---: | ---: | --- | ---: | --- |
{chr(10).join(outcomes)}

All six leave the belt through phase `02`, encounter material `33` and
enter `0A` with `$1F96` bit 6 clear. The final Y leaves the padded camera
range ending at 543. `$82:8398` clears child activity and phase. The
[terminal particle path](../native-code/x1/x1-pool-f3cf-28.md) does not
run here. The source remains claimed. An independent event pass at
camera X = source X + 64 retains it. One more pixel releases the source
row via `$82:8387`. A fresh column crossing then reclaims that same row
with the timer and phase clear.

Variant 0 alone allocates hostile `$13` with parameter 9 and descriptor
`$86:CE3E`. The rows below are creation values. Hostile movement and
impacts fall outside this scheduler window.

| Chute | Visit | Shot origin | X pixels/visit |
| ---: | ---: | --- | ---: |
{chr(10).join(launches)}

The 240-visit interval reaches one on t239. At t240 the main runs move
the player to horizontal separation 39 and hold it there to isolate the
first child. The following forks run only the event pass from the same
row 55 shooter state. Four matching slots include the original child.
The full-pool control fills the 13 remaining slots with other IDs.

| Separation | Occupancy | Count calls | Allocation calls | Draws | Timer after | Result |
| ---: | --- | ---: | ---: | ---: | ---: | --- |
| 39 | Original pair | 0 | 0 | 0 | 1 | Blocked before count |
| 40 | Original pair | 1 | 1 | 1 | 240 | Variant 1 at `$0EE8` |
| 40 | Four `$2A` | 1 | 0 | 0 | 1 | Cap holds the interval |
| 40 | No vacancy | 1 | 1 | 0 | 240 | Lose the interval |

## Collision controls and moving rider

For isolated child dispatches use the standing player descriptor
`$86:A552` and 16 HP. Relative coordinates subtract the child's integer
origin **before** the visit. At X offset zero, each inclusive range below
sets bit 0 of child `+$2C` and bit 2 of `$0BD4`. One pixel above or below
fails the carry test. The sides set `01` on the left and `02` on the right.
Testing the stated horizontal limit, one pixel in and one pixel out
distinguishes contact, a one-pixel push and a miss.

| DBR $86 descriptor | Top ΔY | Side limit, absolute ΔX | First standing Y |
| --- | --- | ---: | ---: |
{chr(10).join(upper)}

The first control uses t42 and the last two use t360. At t23 the
falling variant carries X down six pixels at ΔY −29. The first and
last rebound visits (34 and 41) give no support there. The falling
variant also has an underside exception. With `$0BD3 & 4` set, ΔY 31
through 37 at ΔX zero reaches `$84:9D07` through `$87:9CB0`. At 38
the caller still requests the check but the second rectangle test
misses. At 30 and 39 the call is absent. Clearing the floor bit
suppresses every request in this range. The shooter on t96 reaches
the same boundary at ΔX −17 and +19, and misses at −18 and +20,
at ΔY zero facing left. The probe stops before the device access.
These results establish contact eligibility only.

For the movement trials fork immediately before t42, install the
ordinary falling action `0208` with vertical rate −256 and enable
the player terrain pass. Run the input mapper, action, regular actors
and terrain as in the [Mammoth player controls](../../../tools/parity/test_x1_player_stagger.py).
No contact, subsequent position or velocity is injected. Neutral starts
at (0,−31) relative to the block. The wall trials start at (−22,−11)
and (+22,−11) and press toward the block. Add Jump on t45. Starting
at horizontal separation 31 instead leaves `0208` on t45 for both sides.

| Trial | t | Player X,Y | Block X | Action word | Prior flags | Current actor flags | Right,up in 1/256 px |
| --- | ---: | --- | ---: | --- | ---: | ---: | --- |
{chr(10).join(moves)}

A side flag reaches the player action one visit later. The wall action
`12` permits a kick `10` on t45 via `$81:9687`. Its launch velocity appears
on t50. The neutral player stays at Y 380 from t43 through t56 and
moves seven integer pixels right. No ordinary body test runs in those
player windows.

## CPU checkpoints

DBR is `$86`. D follows the event or regular slot. Byte accumulator and
index widths are restored at the outer window exit. These are selected
instructions decoded from the private image. The linked routine pages
give the surrounding branches.

| Bus / offset | M/X bits | Instruction | Interpretation |
| --- | --- | --- | --- |
{trace}

## Reproduce and remaining checks

Run `python -B tools/parity/native_x1_factory_chute.py --write --check-host`
with `XSHARP_TEST_ROM_X1` and the pinned Git revision available. Omit
`--write` to compare the document, and omit `--check-host` to run without
the historical package. Run `python -B -m unittest discover -s tools/parity -p test_x1_factory_chute.py`
for the [regressions](../../../tools/parity/test_x1_factory_chute.py).

The [generator](../../../tools/parity/native_x1_factory_chute.py) fixes
the camera and skips player integration in the long runs via `$1F19`.
It uses the original terrain, allocator, regular, small-effect and event
passes. Queue consumption, interrupts, surrounding actors, the hostile
pass, the full route, rendering and host execution remain unmeasured.
The short player forks use separate bounded windows. Confirm the
world geometry, repeat spawns and visual alignment in the packaged
stage. These X1 findings establish no X2 or X3 equivalence.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--check-host", action="store_true")
    args = parser.parse_args()
    scene = Factory(asm.load_game("X1"))
    if args.check_host:
        scene.check_host()
    report = render(scene, describe(scene))
    if args.write:
        DEST.write_text(report, encoding="utf-8", newline="\n")
    check(DEST.read_text(encoding="utf-8") == report, "Regenerate B307 with --write")


if __name__ == "__main__":
    main()

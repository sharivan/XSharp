"""Spark Mandrill's two rooms. Sample color math, travelling arcs and lethal poses.

All comparisons run in memory. Persist only identifiers, measurements and prose.
"""
import argparse
from copy import copy, deepcopy
from functools import lru_cache
from hashlib import sha256
import re
import runpy

import annotated_routines as asm
import native_layouts as layouts
import native_placements as placements
import native_x1_oam_order as oam
import native_x1_stage_composition as video
from test_x1_bank81_effects import foreground
from test_x1_bank82_successors import select
from test_x1_bank83_weapons import visit as weapon_visit
from test_x1_boss_victory import B, W, _queue_reset, _scan
from test_x1_stage_admission import _publish

DEST = asm.ROOT / "docs/parity/cloud-reviews/b321-mandrill-planes.md"
ENGINE = "79557df3ad0057453b814c19d0a5fc44f185ef4f"
ROOT = asm.ROOT / "XSharp.Bosses.X1"
ATLAS = ROOT / "Assets/Sprites/Enemies/Bosses/X1/Mandrill.png"
SOURCE = ROOT / "Controllers/MandrillArt.g.cs"
ATLAS_HASH = "8e2435b74efb1ec3faadbb02b780ce16613aa868f4101c3e92da477d7d203587"
LEFT, RIGHT = 0x1428, 0x1468
STAGES = {6: (94, 7, 0, 7424, 768), 11: (36, 5, 4, 1280, 512)}
SAMPLES = (1, 16, 31, 60, 61, 68, 100, 108, 140, 148, 179, 180, 181, 195, 210, 211, 212, 239)
ATTACKS = (("Discharge", 441), ("Climb", 489), ("Wall impact", 477), ("Leap", 467))
FADE = (0x2130, 0x2131, 0x2132)


def require(ok, message):
    if not ok:
        raise ValueError(message)


def _palette(p):
    return bytes(p.byte(0x480 + i) for i in range(128))


def _room(image, stage):
    index, selector, subtype, cx, cy = STAGES[stage]
    events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[stage][2]
    job, event = events[index - 1:index + 1]
    require((job.kind, job.selector, job.parameter, job.x) ==
            (2, 0x15, 0x77 if stage == 6 else 0x45, cx), "Changed object request")
    require((event.kind, event.selector, event.parameter, event.x, event.y) ==
            (3, 0x31, subtype, cx + 208, cy + 72), "Changed Mandrill placement")
    p = foreground(image, stage)
    p.put(0xB95, layouts.pointer_rows(image, layouts.GAMES["X1"])[stage][3], 3)
    p.put(0x1F7A, stage)
    p.put(0x1F92, 0x40 if stage == 11 else 0)
    p.put(0xBCF, 16)
    p.put(0xC32, 1)
    p.put(0xBA6, 0x1234, 2)
    p.put(0xBAD, event.x - 56, 2)
    p.put(0xBB0, event.y, 2)
    p.put(0x1E4D, cx, 2)
    p.put(0x1E50, cy, 2)
    p.put(0xC0, 0x17)
    p.put(0xB3, 15)
    p.put(B, 1)
    p.put(B + 5, event.x, 2)
    p.put(B + 8, event.y, 2)
    p.put(B + 10, event.selector)
    p.put(B + 11, event.parameter)
    table = 0x86B386 if stage == 6 else 0x86B06D
    require(asm.read(image, table, 6) == bytes.fromhex("8A 00 10 D2 01 40") and
            asm.read(image, 0x8687F7, 3) == bytes.fromhex("40 40 C8"), "Unexpected object descriptor")
    graphics = oam.ObjResource(image, stage, selector, 0x8A)
    graphics.seed(p)
    require(graphics.palette == 4 and _palette(p) == asm.read(image, 0x85C840, 128),
            "The four resident OBJ rows must come from the selected set")
    return p, graphics, (job.address, event.address)


def _pack(p):
    q = deepcopy(p)
    select(q, 0)
    packed = oam.pack(q)
    oam.cross_check(q, packed)
    return q, packed


def _sample(q, packed, graphics, slot):
    """First opaque pixel per owner. Exclude the other objects and all BG planes."""
    parts = packed.parts(slot)
    view = copy(graphics)
    view.palette = q.byte(slot + 17) >> 1 & 7
    require(view.palette >= 4 and all(part.priority == 2 for part in parts), "Unexpected object flags")
    x, y = q.word(slot + 5) - q.word(0x1E4D), q.word(slot + 8) - q.word(0x1E50)
    visible = {}
    for part in parts:
        for (u, v), color in view.sample(part):
            visible.setdefault((u - x, v - y), color)
    return len(parts), visible


def _reference(q, visible):
    """Project the same indices with the first body row, before any subtraction."""
    return {xy: q.word(0x480 + 2 * (color & 15)) & 0x7FFF for xy, color in visible.items()}


def _record(reference, q, visible, slot):
    frame = q.byte(slot + 23) & 127
    points = _reference(q, visible)
    origin = q.word(slot + 5) - q.word(0x1E4D), q.word(slot + 8) - q.word(0x1E50)
    require(reference.setdefault(frame, (origin, points))[1] == points, f"Unstable local image {frame}")


def _entrance(p, graphics, reference):
    rows = []
    for t in range(1, 429):
        _scan(p, t)
        require(p.pc == 0x80D50F, "Unexpected introduction exit")
        mask, level = p.byte(0xCA), p.byte(0xCB)
        require((p.byte(0xC9), p.byte(0xCC), p.byte(0xCD)) == (0, level, level), "Unequal fixed channels")
        require(p.byte(0xEA) == int(t > 60), "Body queue changed")
        if 60 <= t < 180:
            require((p.byte(B + 23) & 127) == (14 if (t-60) % 40 < 8 else 15), "Unexpected reveal cycle")
        if t not in SAMPLES:
            continue
        q, packed = _pack(p)
        count, pixels = _sample(q, packed, graphics, B) if t >= 60 else (0, {})
        require(t >= 60 or not packed.parts(B), "Premature OBJ")
        frame = p.byte(B + 23) & 127 if t >= 60 else None
        if 60 < t <= 212:
            _record(reference, q, pixels, B)
        colors = [q.word(0x300 + 2 * i) & 0x7FFF for i in pixels.values()]
        lit = sum(video.subtract(color, level if mask & 16 else 0) != 0 for color in colors)
        _publish(q)
        require(video._port(q, 0x2100) == [15] and video._port(q, 0x212C) == [0x17], "Display brightness")
        require([video._port(q, port) for port in FADE] ==
                [[0], [mask], [0x20 | level, 0x40 | level, 0x80 | level]], "Unexpected display registers")
        rows.append((t, mask, level, frame, count, len(colors), lit))
    return rows


def _start(p, seed):
    q = deepcopy(p)
    q.put(0xBA6, seed, 2)
    _scan(q, 429)
    require(q.pc == 0x80D50F and q.word(B + 2) == seed * 2 and 0x889D62 in q.trace, "Wrong first action")
    return q


def _sparks(base, graphics, reference, retained=None):
    """Run the boss through allocation, then isolate the two projectiles with their owner alive."""
    p = _start(base, 0)
    owners = LEFT, RIGHT
    if retained is not None:
        for slot, queue in zip(owners, retained, strict=True):
            require(not p.byte(slot), "Expected free projectile slot")
            p.put(slot + 0x12, queue)
    queues = retained or (0, 0)
    for t in range(430, 441):
        _scan(p, t)
        require(all(p.byte(slot) == int(t == 440) for slot in owners), "Unexpected allocation timing")
    require(p.byte(B + 17) == 0x2F and all(p.byte(s + 10) == 0x28 for s in owners), "Discharge")
    q, packed = _pack(p)
    require(packed.parts(B) and {part.palette for part in packed.parts(B)} == {7}, "Discharge palette")
    require(not any(packed.parts(slot) for slot in owners), "Premature spark")
    turns, previous, colors, visits = [], {}, {}, []
    for t in range(441, 562):
        select(p, 0)
        _queue_reset(p, t)
        p.put(0xE7, 0)
        p.put(0xBD4, 0)
        p.run(0x80D24D, stop=(0x80D25A,), limit=30000)
        require(p.pc == 0x80D25A and p.byte(B + 0x12) == 4, "Projectile scan")
        for index in range(4):
            expected = queues.count(index * 2) if t < 561 else 0
            require(p.byte(0xE8 + index) == expected, "Spark queue count")
        if t < 561:
            require(tuple(p.byte(slot + 0x12) for slot in owners) == queues, "Spark queue changed")
        require(_palette(p) == asm.read(p.image, 0x85C840, 128) and p.byte(0xCA) == 0, "Palette drift")
        if t == 561:
            require(not any(p.byte(slot) for slot in owners), "Unexpired projectile")
            break
        changed = False
        for slot in owners:
            require((p.byte(slot + 17), p.byte(slot + 22)) == (0x2D, 0x91), "Spark attributes")
            phase = p.byte(slot + 1)
            frame = p.byte(slot + 23) & 127
            x, y = p.word(slot + 5) - p.word(0x1E4D), p.word(slot + 8) - p.word(0x1E50)
            visits.append((t, slot, phase, x, y, frame))
            if previous.get(slot) != phase:
                previous[slot] = phase
                turns.append((t, slot, phase, x, y))
                changed = True
        if changed or t in (442, 443, 560):
            q, packed = _pack(p)
            for slot in owners:
                count, pixels = _sample(q, packed, graphics, slot)
                _record(reference, q, pixels, slot)
                frame = q.byte(slot + 23) & 127
                wrong = _reference(q, pixels)
                differences = sum((q.word(0x300 + 2*i) & 0x7FFF) != wrong[xy] for xy, i in pixels.items())
                row = count, len(pixels), differences, tuple(sorted({i & 15 for i in pixels.values()}))
                require(colors.setdefault(frame, row) == row, "Spark samples differ around a turn")
    return dict(turns=turns, visits=visits, colors=colors)

def _impact(base, seed, hp):
    """Aim from a cloned pre-receiver observation. Keep the selected action running on the hit."""
    name, age = ATTACKS[seed]
    p = _start(base, seed)
    for t in range(430, age):
        _scan(p, t)
    q = deepcopy(p)
    _scan(q, age, stop=(0x849B43,))
    require(q.pc == 0x849B43 and q.trace[-1] == 0x889DA5, "Wrong receiver")
    shape = q.word(B + 32)
    dx, dy = (v - 256 if v >= 128 else v for v in asm.read(q.image, 0x860000 | shape, 2))
    require(not (q.byte(B + 17) & 64), "Expected a left-facing action")
    x, y = q.word(B + 5) + dx, q.word(B + 8) + dy
    p.put(W, 1)
    p.put(0xBAD, x - 16, 2)
    p.put(0xBB0, y + 3, 2)
    p.put(0xBB9, 64)
    p.put(0xBCF, 16)
    p.put(0xBDD, 1)
    weapon_visit(p)
    require((p.word(W + 5), p.word(W + 8), p.word(W + 32)) == (x, y, 0xBE1D), "Uncentered pellet")
    p.put(B + 39, hp)
    _scan(p, age)
    require(p.pc == 0x80D50F and 0x849E10 in p.trace and p.word(B + 32) == shape, "Missed center")
    if hp == 1:
        require(0x889DB5 in p.trace and 0x889DC9 in p.trace and p.byte(B + 1) == 6, "No lethal tail")
    else:
        require(0x889DB5 not in p.trace and p.byte(B + 1) == 4, "Unexpected lethal tail")
    state = (name, age, q.byte(B + 23) & 127, shape, p.word(B + 5), p.word(B + 8),
             p.byte(B + 23) & 127, p.byte(B + 39))
    return p, state


def _defeat(p, age, graphics, reference, *, extend=False):
    """Stop the survivor at the first cartridge read. A separate zero-HP control covers the late gate."""
    p.put(0xBAA, 6)
    position = p.word(B + 5), p.word(B + 8)
    rows, pictures = [], []
    for u in range(505 if extend else 62):
        if u == 61:
            q = deepcopy(p)
            _scan(q, age + u)
            require(q.pc == 0x849FBF and 0x849FAD in q.trace, "Unexpected release boundary")
            if not extend:
                break
            p.put(0xBCF, 0x80)
            for slot in range(0x1928, 0x1D08, 32):
                p.put(slot, 1)
        if u:
            _scan(p, age + u)
            require(p.pc == (0x80D538 if 2 <= u <= 61 else 0x80D50F), "Boss clock")
            require(0x88A334 in p.trace and (0x88A353 in p.trace) == (u < 504), "Unexpected defeat return")
            if u == 504:
                require(not p.byte(B) and 0x8280B4 not in p.trace, "Retirement")
                break
        require(position == (p.word(B + 5), p.word(B + 8)), "Movement during defeat")
        require((p.byte(B + 22), p.byte(B + 17)) == (0x91, 0x29), "Unexpected defeat flags")
        rows.append((u, p.byte(B + 3), p.byte(B + 23) & 127, p.word(B + 20), p.byte(B + 19),
                     p.byte(B + 15), p.byte(0xEA), p.trace.count(0x84AA63)))
        if extend and u in (0, 2, 4, 6, 16, 60, 61, 193, 253, 373, 374):
            q, packed = _pack(p)
            count, pixels = _sample(q, packed, graphics, B)
            if u <= 60:
                _record(reference, q, pixels, B)
            pictures.append((u, rows[-1][2], count, len(pixels)))
    return rows, pictures


@lru_cache(maxsize=1)
def describe(image):
    cases, reference = {}, {}
    for stage in STAGES:
        base, graphics, addresses = _room(image, stage)
        entry = _entrance(base, graphics, reference)
        sparks = _sparks(base, graphics, reference)
        hits, clocks, pictures = [], [], []
        for seed in (range(4) if stage == 6 else (2,)):
            p, shot = _impact(base, seed, 1)
            rows, samples = _defeat(p, shot[1], graphics, reference, extend=stage == 6 and seed == 2)
            hits.append(shot)
            pictures.extend(samples)
            clocks.append(rows)
        _, survivor = _impact(base, 2, 2)
        cases[stage] = dict(entry=entry, sparks=sparks, hits=hits, clocks=clocks,
                            pictures=pictures, survivor=survivor, addresses=addresses)
    require(cases[6]["entry"] == cases[11]["entry"] and cases[6]["sparks"] == cases[11]["sparks"],
            "The two rooms differ")
    return cases, reference


def check_host(image, reference):
    """Compare a matching local sheet and metadata to the CPU observations, without loading the engine."""
    require(sha256(ATLAS.read_bytes()).hexdigest() == ATLAS_HASH, "Expected the pinned Mandrill sheet")
    source = SOURCE.read_text(encoding="utf8")
    for name, start, length in (("Palettes", 0x85C840, 96), ("Scripts", 0xAFDE6B, 424)):
        body = source.split(name + " =>")[1].split("];")[0]
        exported = bytes(int(v, 16) for v in re.findall(r"0x([0-9a-fA-F]{2})", body))
        require(exported == asm.read(image, start, length), "Changed " + name)
    cuts = [tuple(map(int, row.split(","))) for row in re.findall(r"new\(([\d, ]+)\)", source)]
    read_png = runpy.run_path(str(asm.ROOT / "tools/Compare-NativeSpritePixels.py"))["read_png"]
    width, height, texture = read_png(ATLAS)
    for frame, ((cx, cy), expected) in reference.items():
        x, y, w, h, ox, oy = cuts[frame]
        require(0 <= x <= width-w and 0 <= y <= height-h, "Unexpected host crop")
        observed = {}
        for j in range(h):
            for i in range(w):
                if not (0 <= cy + j - oy < 224 and 0 <= cx + i - ox < 256):
                    continue
                r, g, b, a = texture[(y+j)*width + x+i]
                if a:
                    require(a == 255, "Unexpected partial opacity")
                    observed[i-ox, j-oy] = (r >> 3) | (g >> 3) << 5 | (b >> 3) << 10
        require(observed == expected, f"First-row geometry/color mismatch for image {frame}")

def _sites(image):
    sites = (
        (0x889C0C, "Use subtraction on BG and backdrop."),
        (0x889C7B, "Replace backdrop with eligible OBJ in the mask."),
        (0x889C90, "Disable color math on the negative marker."),
        (0x88805D, "Spark attribute for OBJ 6, priority 2."),
        (0x888065, "Select animation 12 in group $91."),
        (0x889DB5, "Override the previous attack pose."),
        (0x889DB7, "Initialize selector 17 immediately."),
        (0x88A353, "Advance on every nonterminal defeat visit."),
        (0x88A359, "Read the shared phase after the controller."),
        (0x88A35B, "C set skips the display queue."),
    )
    for bus, note in sites:
        op = asm.decode(image, bus, 8, 8)
        line = f"{op.mnemonic} {op.operand}"
        yield f"| `{asm.label(bus)}` | `{asm.offset(bus):06X}` | `{line}` | {note} |"


def render(image, cases):
    main = cases[6]
    engine = f"https://github.com/sharivan/XSharp/blob/{ENGINE}"
    boss = engine + "/XSharp.Bosses.X1"
    entry = []
    for t, mask, level, frame, count, total, lit in main["entry"]:
        entry.append(f"| {t} | `${mask:02X}` | {level} | {frame if frame is not None else '—'} | "
                     f"{count} | {total} | {lit} |")
    turns = [f"| {t} | `${slot:04X}` | {('X' if phase == 2 else 'Y')} | {x}, {y} |"
             for t, slot, phase, x, y in main["sparks"]["turns"]]
    colors = [f"| {frame} | {count} | {', '.join(map(str, indices))} | {total} | {changed} |"
              for frame, (count, total, changed, indices) in sorted(main["sparks"]["colors"].items())]
    strikes = [f"| {stage} | {name} | {age} | `$86:{shape:04X}` | {x}, {y} | {before} | {after} |"
               for stage, data in cases.items()
               for name, age, before, shape, x, y, after, hp in data["hits"]]
    poses = [f"| {u} | {frame} | {count} | {opaque} |"
             for u, frame, count, opaque in main["pictures"]]
    data = [(address, f"Stage {stage} {label}") for stage, case in cases.items()
            for address, label in zip(case["addresses"], ("load request", "actor"), strict=True)]
    data.extend([(0x86B386, "Set 7"), (0x86B06D, "Set 5"), (0x8687F7, "Palette transfer"),
                 (0x85C840, "OBJ 4"), (0x85C880, "OBJ 6"), (0x8DA51D, "Assembly $91"),
                 (0xAFDE6B, "Selector offsets"), (0xAFDFDF, "Defeat script"),
                 (0xAFDFF7, "Hold and loop")])
    addresses = [f"| `{asm.label(bus)}` | `{asm.offset(bus):06X}` | {label} |" for bus, label in data]
    return f"""# B321–323 · Spark Mandrill across the power plant and refight

X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. The two
[room placements](../../bosses/encounters/X1-SparkMandrill.md) produce
the same entrance masks and relative spark trajectories. The native
projectiles use **OBJ 6**. The defeat script settles on **image 5**.
The body and arcs share assembly `$91` but use different colors.

This extends [the entrance check](../../../tools/parity/test_x1_mandrill_admission.py)
and [the first-hit survey](../../../tools/parity/test_x1_boss_victory.py)
with both physical rooms, native OAM packing, indexed color comparisons and
lethal hits from four motions. It uses no demo or recorded frame.

## B321 · Which layers go dark

Here t1 is the first visit to a placed record at `$0E68`. Stage 6 #94,
subtype 00, uses set 7 and camera (7424,768). Stage 11 #36, subtype 04,
uses set 5 and camera (1280,512). The refight retains the plant clear bit.
Both use the stage's terrain, the rightward load choice and an initially
stationary target 56 pixels left of the body. The probe starts after the
door, with no stage power or lightning task. It checks `$2100 = $0F`,
`$212C = $17`, `$2130 = $00` and all three `$2132` writes at each sample
using the native publisher. The event loop and a full PPU are outside scope.

| t | $2131 | Fixed level | Image | OBJ pieces | Opaque pixels | Nonblack pixels |
| ---: | --- | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(entry)}

[The entrance script](../native-code/x1/x1-shared-889bee.md) ramps to 31
at t31. `$AF` subtracts from BG1–4 and the backdrop, leaving OBJ untouched.
t60 selects image 14 without a queue entry. The next seven visits show
180 pixels on the dark field. Further pulses occur at t100–107 and
t140–147. Image 15 is queued but contributes no visible piece here.
At t180 marker 1 selects `$9F`. The backdrop leaves the mask and OBJ
palettes 4–7 join it. Image 13 is initially black. Each channel returns
as `max(0, component − level)`. The fixed level reaches zero at t211.
The negative marker clears the mask at t212. The nonblack column measures
each object's own opaque samples before other layers or objects overlap it.

[Mandrill.cs at {ENGINE[:9]}]({boss}/Mandrill.cs#L168-L177) sets a white
fade with level `Brightness / 31`. A uniform black overlay would also
cover the early pulses. Check the OBJ exemption, mask switch and channel
clipping separately. The host [selects Reveal]({boss}/Controllers/SparkMandrillControl.cs#L123-L143)
on the timer expiry and [sets visibility]({boss}/Mandrill.cs#L200-L203)
in the same update. Compare its first presented image against t61.

## B322 · Floor, wall and ceiling arcs

Both load records point to resource `$8A` and palette selector `$01D2`.
The loader stages 64 words from `$85:C840` at `$0480–04FF`. The discharge
body uses OBJ 7 when it allocates the pair at t440. The new slots first
submit on t441 at the same center. From there the test runs only the
[projectile sweep](../native-code/x1/x1-pool-f793-28.md), holding the owner
alive. Left and right slots retain `+$11 = $2D` and group `$91` on all 120
active visits apiece. The first pass initializes without moving. Both
retire at t561. Color math stays disabled.

| t | Slot | New movement axis | Room-relative X, Y |
| ---: | --- | --- | --- |
{chr(10).join(turns)}

Each direction uses priority 2 and OBJ 6, source `$85:C880`, color
shadow `$04C0`, CGRAM indices `$E0–EF`. The samples at initialization,
first movement, image change, every turn and the last active visit
agree. The test keeps the first opaque piece per point within a slot
and substitutes only OBJ 4. It counts the two sparks separately even
when they coincide. Image numbers and local color indices are decimal.

| Image | Pieces | Local indices | Opaque pixels | Different on OBJ 4 |
| ---: | ---: | --- | ---: | ---: |
{chr(10).join(colors)}

[MandrillShot]({boss}/MandrillShot.cs#L81-L104) starts with the body sheet
and changes palette for ice. [MandrillAtlas]({boss}/MandrillAtlas.cs#L22-L44)
registers rows 0 and 1. In the pinned source these are the first 64
bytes of the transfer. The indexed spark needs row 2. Keep the original
indices and inspect palette binding before changing geometry or timing.

## B323 · Which pose survives the hold

The seed before the t429 draw is 0, 1, 2 or 3 in the order below. A
copy stops at `$84:9B43` to measure the current box. The original branch
executes a normal pellet aimed from the left at that center with one HP
remaining. The values before and after refer to the same actor visit.
The two-HP wall controls keep image 22 and leave one HP in both rooms.

| Stage | Motion | t | Descriptor | Body X, Y | Before | After |
| ---: | --- | ---: | --- | --- | ---: | ---: |
{chr(10).join(strikes)}

The [lethal tail](../native-code/x1/x1-spark-mandrill.md) clears attack
and substate, selects `$11` (17), stores `$29`, faces the target and
queues image 3. The contact itself is u0. The first shared call at u1
arms the restricted walker. u2–60 use that walker. The image lasts two
visits at each step in 3, 4, 5, 6, 5, 6, 5, 6. At u16 the marker becomes
`$80` and image 5 loops on `$AF:DFF7` with a 127-visit countdown.
Image 6 has exactly the same opaque pixels shifted one pixel right.
The anchor stays at impact even for the airborne cases.

The living-player trace stops before the cartridge read `$84:9FBF`
on u61. A separate copy of the plant wall case takes player HP `$80`
at that boundary and keeps all 31 small slots occupied. This exercises
the common burst clock without creating visible explosions or simulating
the cartridge response. Rows from u61 onward apply only to that control.

| u | Image | Body pieces | Opaque pixels |
| ---: | ---: | ---: | ---: |
{chr(10).join(poses)}

[The shared return](../native-code/x1/x1-shared-88a334.md) advances
the animation through u503. The phase reaches `$14` at u374 and the
body leaves the queue. u504 retires without advancing. The live-player
release and composited burst scene still need a playback comparison.

[ResolveHit]({boss}/Controllers/SparkMandrillControl.cs#L370-L380) selects
17 and [OnX1DefeatBody]({boss}/Mandrill.cs#L98-L106) advances only while
the control remains in Defeat. The pinned [base path]({engine}/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L514-L526)
gates submission and [depends on the physics profile]({engine}/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L644-L647).
The atlas comparison found no mismatched visible pixel or hotspot after
applying OBJ 4 to the nine sampled images, including 3–6 and 25–26.
All 424 exported script bytes match the ROM. Check the active profile,
lethal dispatch, current body frame and draw submission at u0, u2, u16
and u60 in the reported build. A host pose defect remains unconfirmed.

## Source checks and reproduction

The following decoded instructions have 8-bit A, X and Y, DBR `$86`
and D at the current record. The final branch tests unsigned carry.

| Bus | Headerless offset | Instruction | Effect |
| --- | --- | --- | --- |
{chr(10).join(_sites(image))}

| Bus | Headerless offset | Data |
| --- | --- | --- |
{chr(10).join(addresses)}

Use the [private X1 image](../native-code/README.md). Run
`python -B tools/parity/native_x1_mandrill_planes.py --write` to regenerate,
omit `--write` to verify and add `--check-host` for the pinned local
[sheet and metadata](../../../XSharp.Bosses.X1/Controllers/MandrillArt.g.cs)
comparison. Run `python -B tools/parity/test_x1_mandrill_planes.py`
for regression cases. The probe saves no pixels. This is a source and
CPU comparison for X1 only. No X2 or X3 behavior is inferred.
"""


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--check-host", action="store_true")
    options = parser.parse_args()
    rom = asm.load_game("X1")
    report, atlas = describe(rom)
    if options.check_host:
        check_host(rom, atlas)
    text = render(rom, report)
    if options.write:
        DEST.write_text(text, encoding="utf8", newline="\n")
    elif DEST.read_text(encoding="utf8") != text:
        raise SystemExit(f"Out of date: {DEST}")
    print("Checked Spark Mandrill entry, sparks and defeat poses in X1.")

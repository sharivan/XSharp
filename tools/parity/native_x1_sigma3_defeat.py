"""X1 B344/B345. Run paired boss and small-effect passes, then pack actual OBJ lists.

The fixture starts from admitted room objects. It exports counts and scalar
witnesses only. No controller movie, frames, tile data or audio are saved.
"""
import argparse
import subprocess
from collections import Counter
from copy import copy
from functools import lru_cache
from struct import unpack

import annotated_routines as asm
import native_layouts as layouts
import native_placements as placements
import native_stage_jobs as jobs
import native_x1_flooded_pools as pools
import native_x1_oam_order as oam
from native_probe import Probe
from native_x1_oam_order import require
from test_x1_bank81_effects import foreground
from test_x1_bank82_successors import select
from test_x1_bank83_weapons import visit as weapon_visit
from test_x1_boss_victory import B, W, CASES, _queue_reset
from test_x1_cave_path import Passage

DEST = asm.ROOT / "docs/parity/cloud-reviews/b344-sigma3-defeat.md"
ENGINE = "79557df3ad0057453b814c19d0a5fc44f185ef4f"
T = B + 64
# Ordinary stage, observed stage -> object load event, set, camera X and Y.
ROOMS = {(1, 1): (65, 8, 7424, 512), (1, 11): (51, 7, 2304, 768),
         (4, 4): (91, 4, 7680, 512), (4, 11): (81, 9, 3584, 512)}
SAMPLES = (0, 1, 2, 60, 61, 62, 64, 102, 193, 284, 373, 374, 394, 395)
SLOTS = range(0x1928, 0x1D08, 32)


def _common(image, body):
    """Build an independent sampling view for the two halves of resource $0A."""
    page = copy(body)
    _, rows = jobs.probe(image, jobs.catalogue("X1", image), 0, deferred=False)
    page.queue = [unpack("<BHHHB", raw) for raw in rows]
    require(page.queue == [(128, 0x6800, 2048, 0, 127), (128, 0x6C00, 2048, 2048, 127)],
            "Unexpected split of the shared OBJ patterns")
    page.first, page.last, page.palette = 0, 4096, 2
    page.worker = oam.stages.resources.probe("X1", image, 10)[0]
    return page


def _water(image):
    """Independent checkpoint 3 control. Let the background catch up to a fixed camera."""
    p = pools._ready(image, 11, 3, 0)
    ports = ["17", "15", "02", "7F", "00"]
    require(pools._ports(p) == ["17", "00", "00", "00", "00"], "Water active before edge")
    for xy in ((1664, 656), (2496, 933)):
        require(pools._event_visit(p, *xy)["ports"] == ports, "Lost underwater settings")
    pools.display._camera(p, 2300, 768, 2428)
    pools._scroll(p, 4, 0)
    for _ in range(16):
        scroll = pools._scroll(p, 0, 0)
    require(scroll == [2304, 768] * 2 and pools._ports(p) == ports, "Unsettled refight")
    data, name = pools._characters(image, 11, jobs.catalogue("X1", image),
                                   pools.tiles.catalogue("X1", image), pools._patterns(image))
    require(name == "94", "Unexpected stage graphics")
    return data, pools.Layer(image, 11, True), tuple(p.byte(a) for a in (0xC0, 0xC1, 0xC9, 0xCA))


def _room(image, kind, stage, water=None):
    load, selector, cx, cy = ROOMS[kind, stage]
    normal, actor, _, _, _, _, other = CASES[kind]
    events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[stage][2]
    event = events[normal if kind == stage else other]
    job = events[load]
    require((event.kind, event.selector, event.parameter) == (3, actor, 0), "Room actor")
    require((job.kind, job.selector, job.parameter & 15) == (2, 21, selector), "Rightward load event")
    p = Passage(foreground(image, stage))
    p.put(0xB95, layouts.pointer_rows(image, layouts.GAMES["X1"])[stage][3], 3)
    p.put(0xBCF, 16)
    p.put(0xC32, 1)
    p.put(0xBA6, 0x1234, 2)
    p.put(0xBAD, event.x - 56, 2)
    p.put(0xBB0, event.y, 2)
    p.put(0x1E4D, cx, 2)
    p.put(0x1E50, cy, 2)
    p.put(0x1F7A, stage)
    p.put(0x1F86 + 2 * kind, 0 if kind == stage else 0x40)
    p.put(B, 1)
    p.put(B + 5, event.x, 2)
    p.put(B + 8, event.y, 2)
    p.put(B + 10, event.selector)
    p.put(B + 11, event.parameter)
    p.put(0xC0, 0x17)
    if water:
        for addr, value in zip((0xC0, 0xC1, 0xC9, 0xCA), water[2]):
            p.put(addr, value)
    # Use only the priority selector of the player initialization.
    q = Probe(image, db=0x86, d=0xBA8)
    q.put(0x1F7A, stage)
    q.run(0x8181D4, stop=(0x8181DE,))
    p.put(0xBB9, q.byte(0xBB9) | 64)
    graphics = oam.ObjResource(image, stage, selector, 0x6A if kind == 1 else 1)
    graphics.seed(p)
    # Earlier pages can overlap the tail of $6A. Only the final write
    # counts. Refuse to select a row overwritten by another DMA later.
    selected = []
    for i, row in enumerate(graphics.queue):
        if graphics.first <= row[3] < graphics.last:
            require(all(at >= row[1] + row[2] // 2 or at + count // 2 <= row[1]
                        for _, at, count, _, _ in graphics.queue[i+1:]), "Overwritten OBJ source")
            selected.append(row)
    graphics.queue = selected
    return p, graphics, event.address, job.address


def _actors(p, age, stop=()):
    select(p, 0)
    _queue_reset(p, age)
    p.put(0xE7, 0)
    p.put(0xBD4, 0)
    p.effect = None
    p.run(0x80D267, stop=(0x80D274, 0x849FBF, 0x84A46D, 0x849D07, *stop),
          limit=90000, hooks={0x8087A2: lambda q: None})
    require(p.pc in (0x80D274, *stop), f"Actor stop {p.pc:06X} at {age}")


def _effects(p):
    select(p, 0)
    p.run(0x80D293, stop=(0x80D2A0, 0x84A46D), limit=60000, hooks={0x8087A2: lambda q: None})
    require(p.pc == 0x80D2A0 and not p.frames and p.s == 0x1FF, "Unbalanced effect sweep")


def _opening(p, kind):
    age = 416 if kind == 1 else 300
    for t in range(1, age):
        if kind == 4 and t == 210:
            # Let Mammoth finish his first jump well inside the locked room.
            p.put(0xBAD, p.word(0x1E4D) + 32, 2)
        _actors(p, t)
    require(bool(p.byte(T)) == (kind == 4), "Unexpected child")
    if kind == 4:
        require((p.byte(T + 10), p.word(T + 12), p.byte(B + 54)) == (14, B, 3), "Wrong trunk link")
    return age


def _strike(p, kind, age, column, lethal):
    """Ordinary shots use real initialization. Column $1B starts at the receiver."""
    q = Passage(p)
    _actors(q, age, (0x849B43,))
    require(q.pc == 0x849B43 and q.d == B and q.trace[-1] == CASES[kind][3], "Weapon check")
    shape = q.word(B + 32)
    dx, dy = (v - 256 if v >= 128 else v for v in asm.read(q.image, 0x860000 | shape, 2))
    x = q.word(B + 5) + (-dx if q.byte(B + 17) & 64 else dx)
    y = q.word(B + 8) + dy
    for i in range(64):
        p.put(W + i, 0)
    p.put(W, 1)
    p.put(W + 10, column)
    p.put(0xBAD, x - 16, 2)
    p.put(0xBB0, y + 3, 2)
    p.put(0xBDD, 1)
    p.put(0xBCF, 16)
    if column == 27:
        p.put(W + 5, x, 2)
        p.put(W + 8, y - 3, 2)
        p.put(W + 32, 0xC036, 2)
    else:
        weapon_visit(p)
        require(p.word(W + 32) == (0xBF68 if column == 13 else 0xBE1D), "Projectile descriptor")
        if lethal:
            p.put(B + 39, 1)
    _actors(p, age)
    require(0x849E10 in p.trace and (p.byte(0x1F1D), p.word(0x1F1E)) == (column, W),
            f"Missed impact {age}")
    require((p.byte(B + 1) == 6) == lethal, "Wrong combat branch")
    p.put(W, 0)
    if lethal:
        p.put(0xBAA, 6)


def _queued(p, group):
    return tuple(p.word(0x920 + 64 * group + 2 * i) for i in range(p.byte(0xE7 + group)))


def _pack(p):
    q = Passage(p)
    select(q, 0)
    packed = oam.pack(q)
    oam.cross_check(q, packed)
    require(packed.prefix == 24 and not packed.capacity, "OAM capacity")
    return q, packed


def _overlap(q, packed, body, page, water):
    """Keep one winner per owner, then arbitrate the effects against the body."""
    groups, actor, particle = {}, {}, {}
    for part in packed.accepted:
        slot = part.owner
        key = q.byte(slot + 10)
        require(slot == B or slot in SLOTS and key in (2, 9), "Unrelated OBJ")
        require(part.priority == (2 if slot == B else q.byte(0xBB9) >> 4 & 3), "OBJ plane")
        require(q.byte(slot + 18) == {7: 4, 2: 0, 9: 255}[key], "Unexpected effect selector")
        if slot != B:
            require(q.byte(slot + 11) == (5 if key == 2 else 128), "Unexpected subtype")
        groups.setdefault(key, []).append(part.index)
        view, pixels = (body, actor) if slot == B else (page, particle)
        for xy, _ in view.sample(part):
            pixels.setdefault(xy, part)
    overlap = actor.keys() & particle.keys()
    lines = {y: oam.line_load(q, y) for y in {y for x, y in overlap}}
    valid = {xy for xy in overlap if lines[xy[1]][0] <= 32 and lines[xy[1]][1] <= 34}
    counts = Counter()
    witness = None
    for xy in sorted(valid):
        part = particle[xy]
        require(part.index < actor[xy].index, "Body won an opaque overlap")
        kind = q.byte(part.owner + 10)
        counts[kind] += 1
        if kind == 2 and witness is None:
            witness = (*xy, part.owner, part.index, actor[xy].index, *lines[xy[1]])
        if water:
            data, back, _ = water
            # Both OBJ Y and BG Y use the raw scanline, before the common
            # one-line adjustment for presentation.
            x, y = 2304 + xy[0], 768 + xy[1]
            word, _ = back.descriptor(x, y)
            if word & 0x2000 and pools._ink(data, word, x, y):
                require(oam.mode1_high_bg3(part.priority, {"BG2H"}) == "BG2H" and
                        oam.mode1_high_bg3(part.priority, {"BG1L"}) == "OBJ2", "Refight screens")
                counts["water"] += 1
    spans = tuple((min(groups[k]), max(groups[k])) if k in groups else () for k in (9, 2, 7))
    return dict(spans=spans, smoke=counts[9], burst=counts[2], water=counts["water"],
                excluded=len(overlap) - len(valid), witness=witness)


def _advance(p, age, u):
    if u == 61:
        q = Passage(p)
        _actors(q, age + u, (0x849FBF,))
        require(q.pc == 0x849FBF and 0x849FAD in q.trace, "Unexpected release boundary")
        p.put(0xBCF, 0x80)
    if u:
        _actors(p, age + u)
        require((0x80D51D in p.trace) == (2 <= u <= 61), "Restricted regular pass")
    before = p.trace.copy()
    _effects(p)
    return before


def _full(p, age, kind, body, page=None, water=None):
    pictures, births, cutoffs = {}, [], {}
    for u in range(505):
        pcs = _advance(p, age, u)
        if u:
            require(CASES[kind][4] in pcs, "Wrong defeat caller")
        if u == 504:
            require(not p.byte(B) and 0x828398 in pcs, "Body survived")
            break
        if p.effect:
            src, dst = p.effect
            births.append((u, dst))
            require(src == B and dst in SLOTS and p.byte(dst + 10) == 2 and
                    dst in _queued(p, 1) and 0x81EE8D in p.trace, "Burst failed same-pass admission")
        submitted = B in _queued(p, 3 if kind == 1 else 4)
        require(submitted == (int(kind == 4) <= u < 374), f"Body queue at {u}")
        require((p.byte(B + 3) >= 20) == (u >= 374), "Body phase")
        if kind == 4:
            require((T in _queued(p, 3)) == bool(p.byte(T)) == (u < 374), "Unexpected trunk cutoff")
            require((0x829607 in pcs) == (u == 374), "Child release site")
            require((0x8295F0 in pcs) == (u == 1 or 62 <= u <= 374), "Child timing")
        if u not in SAMPLES:
            continue
        q, packed = _pack(p)
        require(bool(packed.parts(B)) == submitted, "No in-bounds body pieces")
        if kind == 1:
            if water:
                require(tuple(q.byte(a) for a in (0xC0, 0xC1, 0xC9, 0xCA)) == water[2], "Water changed")
            if u == 64:
                require(packed.queues[0] == (0x1928,) and packed.queues[1] == (0x1948,), "First scatter")
            if u == 394:
                final, = packed.queues[1]
                require(not p.byte(final), "Last image must outlive the active flag")
            pictures[u] = _overlap(q, packed, body, page, water)
        else:
            child, boss = packed.parts(T), packed.parts(B)
            require(bool(child) == (u < 374), "Missing trunk OBJ")
            if child and boss:
                require(child[-1].index < boss[0].index, "Trunk behind body")
            visible = {xy for part in child for xy, _ in body.sample(part)}
            cutoffs[u] = (len(child), len(boss), len(visible), p.byte(T + 23) & 127, p.byte(B + 3))
    return dict(pictures=pictures, attached=cutoffs, births=births)


def _cut(p, age):
    results = []
    for t in range(age, 421):
        if t in (300, 360, 420):
            if t == 420:
                # Same third hit from 1 HP. The negative branch bypasses $87:936D.
                lethal = Passage(p)
                _strike(lethal, 4, t, 13, True)
                require(0x87936D not in lethal.trace and
                        (lethal.byte(B + 54), lethal.byte(T + 1)) == (1, 6), "Fatal cut")
            _strike(p, 4, t, 13, False)
            require(0x87936D in p.trace, "Missing nonlethal cut")
            results.append((t, p.byte(B + 39) & 127, p.byte(B + 54), p.byte(B + 57), p.byte(T + 1)))
        else:
            _actors(p, t)
    return results


def _edges(p):
    """Same last falling step, with the camera independently moved by one pixel."""
    kept = []
    for x, y in ((0, 239), (0, 240), (0, -16), (0, -17), (-32, 0), (-33, 0), (287, 0), (288, 0)):
        q = Passage(p)
        q.put(0x1E4D, q.word(T + 5) - x, 2)
        q.put(0x1E50, 758 - y, 2)
        _actors(q, 519)
        require(q.word(T + 8) == 758 and bool(q.byte(T)) == (T in _queued(q, 3)), "Detached boundary")
        if q.byte(T):
            kept.append((x, y))
    return kept


def _fall(base, age):
    p = Passage(base)
    if age == 422:
        _actors(p, 421)
    _strike(p, 4, age, 27, True)
    rows, last, frozen, release, edges = {}, None, None, None, []
    for u in range(505):
        if age == 421 and age + u == 519:
            edges = _edges(p)
        pcs = _advance(p, age, u)
        admitted = T in _queued(p, 3)
        pos = p.word(T + 8) * 256 + p.byte(T + 7)
        if release is not None:
            require(not admitted and not p.byte(T), "Detached trunk reappeared")
            continue
        if not p.byte(T):
            require(0x829638 in pcs and not admitted and (age + u) & 1, "Detached exit")
            release = (u, pos)
            if age == 422:
                break
            continue
        require((0x82960B in pcs) == (u < 2 or u >= 62), "Unexpected detached movement")
        if u == 1:
            frozen = (pos, admitted)
        if 2 <= u <= 61:
            require((pos, admitted) == frozen, "Restricted sweep advanced the detached trunk")
        else:
            require(admitted == bool((age + u) & 1), "Detached strobe")
        if admitted:
            last = u
        if u in (0, 1, 2, 60, 61, 62):
            _, packed = _pack(p)
            rows[u] = (pos, admitted, len(packed.parts(T)))
    require(release and (age == 422 or not p.byte(B)), "Unfinished defeat")
    return dict(rows=rows, last=last, release=release, edges=edges)


@lru_cache(maxsize=1)
def describe(image):
    water = _water(image)
    page = None
    results = {}
    for kind, stage in ROOMS:
        submerged = water if (kind, stage) == (1, 11) else None
        p, graphics, event, job = _room(image, kind, stage, submerged)
        age = _opening(p, kind)
        clean = Passage(p)
        _strike(clean, kind, age, 0, True)
        if kind == 1:
            page = page or _common(image, graphics)
            layer = pools.Layer(image, stage, False)
            x, y = p.word(0x1E4D), p.word(0x1E50)
            require(not any(x <= a < x + 256 and y <= b < y + 224 for a, b in layer.high()),
                    "High BG1 tile in the Octopus arena")
        case = _full(clean, age, kind, graphics, page, submerged)
        case.update(priority=p.byte(0xBB9) >> 4 & 3, event=event, job=job)
        if kind == 4:
            case["cuts"] = _cut(p, age)
            case["fall"] = {t: _fall(p, t) for t in (421, 422)}
        results[kind, stage] = case
    return results



def check_host():
    """Optional source comparison against the exact engine revision in the review."""
    def source(path):
        return subprocess.check_output(["git", "show", f"{ENGINE}:{path}"], cwd=asm.ROOT, text=True)

    entities = "XSharp/Engine/Entities/"
    bosses = "XSharp.Bosses.X1/"
    queue = source(entities + "Sprite.X1ObjectOrder.cs")
    sprite = source(entities + "Sprite.cs")
    boss = source(entities + "Enemies/Bosses/Boss.cs")
    mammoth = source(bosses + "Mammoth.cs")
    child = source(bosses + "MammothShot.cs")
    require("X1BossSmoke or X1LemonImpact => 0xFF" in queue and
            "X1DashDust or X1SmallExplosionEffect" in queue and "Octopus" not in queue and
            "OriginalObjectQueue" not in source(bosses + "Octopus.cs") and
            "other.DrawGroup is not int previous" in sprite, "Revisit host order")
    require("ExplodingFrameCounter < 313" in boss and "ExplodingFrameCounter >= 314" in mammoth and
            "parent.RetireAttachedTrunk" in child and "Engine.Camera.LeftTop.Y + 256" in child and
            "Engine.FrameCounter & 1" in child, "Revisit host trunk controls")
    require("boss.ExplodingFrameCounter == 314" in source("tests/XSharp.LevelSmoke/MammothSmoke.cs"),
            "Missing host cutoff control")


def _sites(image):
    for bus, m, x, comment in (
        (0x8181D9, 8, 8, "Stage index X selects the player's OBJ bits."),
        (0x80D26C, 8, 8, "Take the restricted regular sweep if $1F15 was set on entry."),
        (0x80D534, 8, 8, "Recheck the old child only when +$0E was negative."),
        (0x80D29D, 8, 8, "Ordinary small pass after the regular sweep."),
        (0x81C9C4, 8, 8, "Octopus calls the shared sequencer. N means completion."),
        (0x81C9F0, 8, 8, "C set from the $14 comparison hides the body."),
        (0x84A484, 8, 16, "Activate the free effect at X after the omitted interface."),
        (0x81EE90, 8, 8, "Take only the player's priority for the new burst."),
        (0x81EE96, 8, 8, "Choose list $00, independently of those bits."),
        (0x8280E7, 8, 8, "Dispatch by even offset. Negative selectors use $0A."),
        (0x87931C, 8, 8, "Nonzero, N clear enters the nonlethal path."),
        (0x87936D, 8, 8, "Remove one strength unit after the column and timer gates."),
        (0x87965A, 8, 8, "Compare the Mammoth body step to $14."),
        (0x8295F9, 8, 8, "Advance the attached child before checking its copied step."),
        (0x829601, 8, 8, "Unsigned step at least $14 retires the child."),
        (0x82962E, 8, 8, "C clear after shifting $0B9C skips the detached camera test."),
        (0x8280CF, 16, 8, "Reject unsigned relative Y plus 16 at or above 256."),
        (0x829638, 8, 8, "Detached failure releases the same slot through another exit."),
    ):
        item = asm.decode(image, bus, m, x)
        op = f"{item.mnemonic} {item.operand}".strip()
        yield f"| `{asm.label(bus)}` | `{asm.offset(bus):06X}` | {m}/{x} | `{op}` | {comment} |"



def _span(pair):
    return "—" if not pair else str(pair[0]) if pair[0] == pair[1] else f"{pair[0]}–{pair[1]}"


def render(image, results):
    root = f"https://github.com/sharivan/XSharp/blob/{ENGINE}"
    host = root + "/XSharp/Engine/Entities"
    bosses = root + "/XSharp.Bosses.X1"
    smoke = root + "/tests/XSharp.LevelSmoke"
    octopus, mammoth = results[1, 11], results[4, 11]
    rooms, overlaps, trunk, detached = [], [], [], []
    for (kind, stage), (load, group, x, y) in ROOMS.items():
        row = results[kind, stage]
        index = CASES[kind][0 if kind == stage else 6]
        job, event = row["job"], row["event"]
        rooms.append(f"| {stage} | {load} at `{asm.label(job)}` / `{asm.offset(job):06X}` | {group} | "
                     f"{index} at `{asm.label(event)}` / `{asm.offset(event):06X}` | {x},{y} | {row['priority']} |")
    for u in (0, 61, 64, 102, 193, 284, 373, 374, 394, 395):
        r = octopus["pictures"][u]
        spans = " | ".join(_span(v) for v in r["spans"])
        overlaps.append(f"| {u} | {spans} | {r['smoke']} | {r['burst']} | {r['excluded']} | {r['water']} |")
    for u in (0, 1, 60, 61, 62, 64, 193, 373, 374):
        child, body, area, pose, phase = mammoth["attached"][u]
        trunk.append(f"| {u} | `${phase:02X}` | {body} | {child} | {pose if child else '—'} | {area} |")
    for t, sample in mammoth["fall"].items():
        pos, admitted, pieces = sample["rows"][2]
        finish, y = sample["release"]
        detached.append(f"| {t} | {pos // 256} + {pos % 256}/256 | {pieces} | u{sample['last']} | "
                        f"u{finish} | {y // 256} + {y % 256}/256 |")
    return f"""# B344–345 · Launch Octopus and Flame Mammoth in Sigma III

**Explosions win an overlap with Octopus in both rooms.** The rematch
has an additional water layer. **The intact trunk and Mammoth stop
submitting together at u374.** A severed trunk can remain visible or
hidden during the hold. The last ordinary visit decides which.

These are CPU and indexed-pixel measurements for X1 USA 1.0, SHA-1
`{asm.REVISIONS['X1']}`. Compare the [field observations R197 and R198]({root}/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r197-launch-octopus-rematch-explosion-priority-b344).
The [earlier body survey](../../../tools/parity/test_x1_boss_victory.py)
stops at the first boss record. This check runs the regular and small
pools in order and packs both lists together in each sampled update.

## B344 · Effect order in the same update

u0 is the fatal pellet. In the controlled runs the first smoke and
burst arrive together at u64. The smoke takes `$1928` and the burst
takes `$1948`. All {len(octopus["births"])} bursts from u64 through u372 enter their
display list in the update that creates them. On u394 the final burst
submits before its slot becomes free. A scan of live records alone can
therefore miscount the final picture. The two stages give the same
overlap counts and OAM ranges. No player or unrelated enemies are drawn.

| u | Smoke OAM | Burst OAM | Body OAM | Smoke wins | Burst wins | Excluded | High BG2 overlaps in 11 |
| ---: | --- | --- | --- | ---: | ---: | ---: | ---: |
{chr(10).join(overlaps)}

The small slots are `$1928..$1CE8` at stride 32. Their IDs and parameters
are `$09/$80` and `$02/$05`. At `+$12`, smoke selects `$FF`, burst `$00`
and Octopus `$04`. After 24 reserved entries, the writer visits those
lists in that order. The probe runs `$80:D585`, independently
[projects the assembly](../../../tools/parity/native_obj_order.py)
and checks the packed low and high tables. It resolves four-plane
indices using the private workers for resources `$0A` and `$6A`.
Index zero is transparent. An overlap counts once for the earliest
opaque effect piece, provided a body pixel is also opaque. Lines above
32 objects or 34 eight-pixel slivers are excluded conservatively.

At u373, raw OBJ location (164,139) has burst `$1928` at OAM 25 and
body at 58. Its line contains 11 objects and 16 slivers. With the
usual unrotated start the lower index wins. Both are **OBJ2 in stage
11**. In stage 1 the effects take **OBJ3** from the player's
`$0BB9` while the body stays on OBJ2. This distinction affects the
background comparison after OBJ arbitration.

### What the water can cover

Neither arena contains a high BG1 tile in the 256×224 test region.
In a separate [checkpoint 3 control](../native-x1-flooded-pools/README.md),
move the player input position to (1664,656), then (2496,933).
Allow the background to settle at scroll (2304,768). The publisher
writes `$17/$15` to `$212C/$212D`, `$02/$7F` to `$2130/$2131` and
zero to `$420C`. These screen and color controls are retained by the
sampled defeat calls. The table's last column counts overlaps covered
by an opaque high BG2 index from the fortress map and resource `$94`.

In mode `$09`, high BG2 beats OBJ2 on the main screen. BG2 is absent
from the sub screen, where OBJ2 beats low BG1. The main BG2 color
can therefore be averaged with the **burst** underneath. The body
has already lost the OBJ contest. This prediction assumes the sampled
controls, no intervening high BG3, no other covering objects and normal
publication. The experiment does not reproduce final screen colors.

### Check in XSharp

At [`{ENGINE[:9]}`]({root}/XSharp/Engine/Entities/Sprite.X1ObjectOrder.cs#L77-L96)
the host assigns queues to both effects. [Octopus]({bosses}/Octopus.cs#L97-L105)
updates the defeat pose without classifying the body. The
[insertion rule]({host}/Sprite.cs#L146-L185) skips unclassified objects.
The [burst]({host}/Effects/X1SmallExplosionEffect.cs) takes the player
layer. Stage 1 and 11 have different [player defaults]({root}/XSharp/Engine/IO/SpriteLayers.cs#L44-L50).
The [order test]({root}/XSharp.Tests/X1ObjectOrderTests.cs#L70-L87) uses
Chill Penguin. [Octopus smoke coverage]({smoke}/OctopusSmoke.cs#L197-L203)
checks the body timeline. Add a same-layer test with Octopus at queue
`$04`, smoke, a new burst and a reused low effect slot. Compare object
ownership before applying the water blend. The missing classification
is a specific risk. A reversed rendered frame still needs capture.

## B345 · Attached and detached trunk

The body at `$0E68` creates `$0EA8` with ID `$0E` and a parent word at
`+$0C`. The attached child selects queue `$04` and the body `$06`.
Both stages give the following counts. The opaque area measures the
child alone, before the effects. An absent body at u0 is expected.

| u | Body step | Body pieces | Trunk pieces | Trunk image | Trunk opaque pixels |
| ---: | --- | ---: | ---: | ---: | ---: |
{chr(10).join(trunk)}

The ordinary u1 pass advances the trunk after the boss requests the
hold. On u2–61 the restricted sweep tests the previous `+$0E` sign
without running the positive child. Even on u61 the regular walker
has already been selected before the boss clears the filter. At u62
the child runs again. At u374 it copies the new step, advances the
script and jumps through `$82:9607` without queuing. The body remains
allocated until u504. Keeping the trunk until u504 would add 130
updates without a visible parent.

Three nonlethal, separately initialized Boomerang Cutters at t300,
t360 and t420 reach `$87:936D` with column `$0D`. HP becomes 31, 30,
29 and `+$36` drops from three to zero. Each contact leaves the hit
timer at 59. On t420 the trunk enters phase `$0A`. With **one HP**
before that same third strike the lethal branch wins, strength stays
one and the child enters phase six attached.

The next controls start an overlapping column `$1B` receiver record
with descriptor `$C036` during hit immunity, as in the host's damage
control. This tests the receiver independently of acquiring that attack
in play. Changing its arrival by one visit flips the last pre-hold
draw. The cut child moves down by 272, 288, 304… subpixels, with
gravity applied before movement. Only odd `$0B9C` checks the camera.

| Fatal t | Frozen world Y | Pieces u2–61 | Last queue | Release | Release Y |
| ---: | --- | ---: | --- | --- | --- |
{chr(10).join(detached)}

Both releases fall on t519 through `$82:9638`. In one-pixel controls
the integer anchor survives at relative X −32 and 287, Y −16 and 239.
The next pixel out on each side retires it on that odd update. Last
queue membership does not imply onscreen ink.

### Check in XSharp

The [combat branch]({bosses}/Controllers/FlameMammothControl.cs#L420-L447)
checks lethal damage before consuming strength. The
[body]({host}/Enemies/Bosses/Boss.cs#L417-L427) checks
[submission]({host}/Enemies/Bosses/Boss.cs#L515-L525) before incrementing
the explosion counter. On u374 it enters with 313. The [trunk gate]({bosses}/Mammoth.cs#L39-L42)
then sees 314. [MammothSmoke]({smoke}/MammothSmoke.cs#L178-L213) already
covers this attached cutoff and checks detachment. Preserve that timing.

The [detached host path]({bosses}/MammothShot.cs#L219-L240) compares Y
against camera top plus 256 on each active visit and uses the engine
frame parity for visibility. The native odd-visit test rejects integer Y
from 240 and includes X. At t519 the observed relative Y is 246.75.
Check actual slot release, both freeze phases and restoration around the
odd visit. Host rendering and host parity after a pause remain unmeasured.

## Reproduction and boundaries

t1 is the first admitted regular pass. The table records the room
inputs in decimal and the bus and headerless file addresses in hex.

| Stage | Load event at bus / file | Set | Boss event at bus / file | Camera | Player OBJ |
| ---: | --- | ---: | --- | --- | ---: |
{chr(10).join(rooms)}

Use the actual terrain, stage and rightward set. Seed `$0BA6=$1234`
without a full scheduler tick. Start the target 56 pixels left of the
event. At t210 place it 32 pixels into the Mammoth room for the jump.
Run the first ordinary pellet with one boss HP on t416 for Octopus and
t300 for Mammoth. Separate cutter controls start before that pellet.
Shots are isolated by clearing their slot between contacts. Input,
player movement, unrelated pools, scrolling and interrupts do not run
between the two measured sweeps.

The live player stops at `$84:9FBF` on u61. All later visits use a
separate zero-HP control with `$0BCF=$80`. Each successful burst
allocation stops at `$84:A46D` and uses [the independent activation
suffix](../../../tools/parity/test_x1_cave_path.py) at `$84:A484`.
Reads of the omitted counter are forbidden. The blocking command
interface at `$80:87A2` is omitted. No cartridge reply or audio
playback is assumed. The scatter coordinates and u64 first birth are
specific to these clocks. These results establish CPU action order in
X1. They give no X2 or X3 coverage or complete gameplay parity.

| Bus | File | M/X bits | Instruction | Meaning |
| --- | --- | --- | --- | --- |
{chr(10).join(_sites(image))}

See the [Octopus exit](../native-code/x1/x1-shared-81c9c4.md),
[common sequence](../native-code/x1/x1-shared-84a76d.md),
[Mammoth](../native-code/x1/x1-flame-mammoth.md) and
[child](../native-code/x1/x1-actor-0e.md) for adjacent instructions.
With the private X1 image configured, run
`python -B tools/parity/native_x1_sigma3_defeat.py --write` to regenerate.
Omit `--write` to compare and add `--check-host` when the quoted commit
is available locally. Run `python -B tools/parity/test_x1_sigma3_defeat.py`
to exercise the controls. No images or gameplay recordings are stored.
"""


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--check-host", action="store_true")
    args = parser.parse_args()
    if args.check_host:
        check_host()
    rom = asm.load_game("X1")
    document = render(rom, describe(rom))
    if args.write:
        DEST.write_text(document, encoding="utf8", newline="\n")
    elif DEST.read_text(encoding="utf8") != document:
        raise SystemExit(f"Out of date: {DEST}")
    print("Checked X1 Octopus and Mammoth defeat in both rooms.")

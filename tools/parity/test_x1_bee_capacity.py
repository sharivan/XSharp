"""X1 USA 1.0 Bee Blader impact, pool capacity and the landing edits.

Use two pre-hit observations from the USA Rev 1 CSV as independent controls.
The cartridge supplies the actor code, terrain and effects. Player height,
the terminal shot, clock phase and camera after admission are controlled.
"""
from copy import deepcopy
import csv
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_object_programs as programs
import native_placements as placements
from test_x1_bank82_successors import ITEM, motion, select
from test_x1_bank83_riders import ACTOR, SMALL, WEAPON, level
from test_x1_bank83_weapons import visit as weapon_visit
import test_x1_stage_admission as entry


CSV = "docs/parity/x1-intro/bee-blader.csv"
EVENT = 0x1D08
STOP = (*entry.STOP, 0x849D07, 0x81816B)
TRIALS = [(clip, objects, events) for clip in (0, 1)
          for objects, events in ((0, 0), (15, 0), (16, 0), (0, 15), (0, 16))]
COLUMNS = "age phase step x y upward recoil birth slot removed landed settled".split()
PRODUCERS = (0x82BAF3, 0x82E5DA, 0x82E623, 0x82E686, 0x82BB2B, 0x82BB51)
SOURCES = ((0x82F697, 0x86DF16, 9, 1), (0x82F6B5, 0x86DF1F, 9, 2), (0x82F6C8, 0x86DF28, 9, 2),
           (0x82F6A5, 0x86DF31, 9, 1), (0x82F6AC, 0x86DF3A, 9, 1), (0x82F6A0, 0x86DF43, 9, 1),
           (0x82F6FD, 0x86DF4C, 13, 1), (0x82F71B, 0x86DF59, 13, 2), (0x82F72E, 0x86DF66, 13, 2),
           (0x82F70B, 0x86DF73, 13, 1), (0x82F712, 0x86DF80, 13, 1), (0x82F706, 0x86DF8D, 13, 1))


def _require(condition, message):
    if not condition:
        raise ValueError(message)


def _observations(clip):
    rows = []
    with (asm.ROOT / CSV).open(encoding="utf-8", newline="") as f:
        for record in csv.DictReader(f):
            row = {k: int(v) for k, v in record.items()}
            if row["clip"] == clip and (not rows or rows[-1]["clock"] != row["clock"]):
                rows.append(row)
    first = next(i for i, r in enumerate(rows) if r["phase"] == 14)
    return rows[first - 1:]


def _segment(p, start, end, extra=()):
    p.run(start, stop=(end, *STOP, *extra), limit=75000, hooks={0x8087A2: lambda q: None})
    _require(p.pc == end or p.pc in extra, f"Unexpected device or dispatch boundary at ${p.pc:06X}")


def _prepare(p, clock):
    entry._clear_lists(p)
    p.put(0xB9C, clock)
    p.put(0x1F19, 1)  # Fixed camera, omit player physics.
    select(p, 0)


def _scan(p, clock, *, stop=()):
    _prepare(p, clock)
    _segment(p, 0x80D25A, 0x80D2AD, stop)


@lru_cache(maxsize=2)
def _opening(image, clip):
    """Use real admission, object-set metadata and both foreground floors."""
    p = level(image, 0)
    data = programs.catalogue("X1", image)
    resources, _ = programs.probe_set("X1", image, data, 0, 4)
    for a, v in resources.writes:
        if 0x7F8200 <= a < 0x7F8400:
            p.put(a, v)
    events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[0][2]
    _require((events[35].kind, events[35].selector, events[35].parameter) == (2, 0x15, 0x34),
             "Wrong stage resource crossing")
    p.run(0x80DB70, limit=4000)
    p.run(0x80DB87, limit=30000)
    p.run(0x80E60D, limit=2000)
    left = 2528 + 640 * clip
    _require(entry._right(p, events, left, 256, left + 128) == [(40 + 8 * clip, ACTOR)], "Wrong Bee Blader")
    for t in range(1, 21 + 8 * clip):
        _scan(p, t, stop=(0x849B43,))
        _require(p.pc == 0x80D2AD, "Early weapon check")
        if t == 1:
            _require((p.word(0x1E5E), p.word(0x1E60), p.byte(ACTOR + 17)) ==
                     (left + 36, left + 36, 0x29), "Unexpected lock or attributes")
            entry.layers._camera(p, left + 36, 256, left + 164)
            p.put(0xBB0, 360, 2)
    _require(p.byte(ACTOR + 1) == 6 and p.byte(ACTOR + 39) == 32, "Wrong descent")
    return p


def _hit(image, clip, *, recorded=True, hp=1, dx=0):
    p = deepcopy(_opening(image, clip))
    before, hit, *_ = _observations(clip)
    clock = hit["clock"] if recorded else 21 + 8 * clip
    if recorded:
        for k, name in ((1, "phase"), (2, "step"), (0x3E, "recoil"), (0x34, "timer")):
            p.put(ACTOR + k, before[name])
        p.put(ACTOR + 4, before["x"], 3)
        p.put(ACTOR + 7, before["y"], 3)
        p.put(ACTOR + 28, before["upward"], 2)
        p.put(0xBAD, before["playerX"], 2)
    probe = deepcopy(p)
    _scan(probe, clock, stop=(0x849B43,))
    _require(probe.pc == 0x849B43 and probe.trace[-1] == 0x82BC55 and probe.word(ACTOR + 32) == 0xCC18,
             "Missing weapon receiver")
    x, y = probe.word(ACTOR + 5) + 1 + dx, probe.word(ACTOR + 8) + 4
    p.put(WEAPON, 1)
    p.put(WEAPON + 10, 0)
    p.put(WEAPON + 60, 0)
    p.put(0xBAD, x - 16, 2)
    p.put(0xBB0, y + 3, 2)
    p.put(0xBB9, 64)
    p.put(0xBCF, 16)
    p.put(0xBDD, 1)
    weapon_visit(p)
    _require((p.word(WEAPON + 5), p.word(WEAPON + 8), p.word(WEAPON + 32)) == (x, y, 0xBE1D),
             "Wrong pellet center")
    p.put(ACTOR + 39, hp)
    p.put(0xBAD, probe.word(0xBAD), 2)
    p.put(0xBB0, probe.word(0xBB0), 2)
    _scan(p, clock)
    return p


class Reads:
    """Observe cartridge reads at the currently executing CPU instruction."""
    def __init__(self, p, start, end):
        self.p, self.start, self.end = p, start, end
        self.log = []
        self.original = p.byte

    def __enter__(self):
        def observe(a):
            if self.start <= a < self.end and self.p.trace:
                self.log.append((self.p.trace[-1], a))
            return self.original(a)
        self.p.byte = observe
        return self.log

    def __exit__(self, *_):
        del self.p.byte


def _occupy(p, base, stride, count):
    # Reserve active bytes only during the allocator call. Never dispatch
    # the synthetic occupants or overwrite a real pending child.
    slots = []
    for k in range(count):
        slot = base + stride * k
        _require(not p.byte(slot), "Cannot replace a live slot")
        p.put(slot, 1)
        slots.append(slot)
    return slots


def _step(p, phase, objects, events, small_free=None):
    # Type 0 -> actors -> small effects -> type 2. Place the extra occupants
    # between scans so that only the admission decision is affected.
    _prepare(p, phase)
    reserved = _occupy(p, EVENT, 16, events)
    trace, writes = [], []

    def segment(start, end):
        _segment(p, start, end)
        trace.extend(p.trace)
        writes.extend(p.writes)

    busy = []
    if small_free is not None:
        free = [s for s in range(SMALL, EVENT, 32) if not p.byte(s)]
        _require(0 <= small_free <= len(free), "Too few vacant effects")
        busy = free[small_free:]
        for s in busy:
            p.put(s, 1)
    segment(0x80D25A, 0x80D267)
    held = _occupy(p, ITEM, 48, objects)
    segment(0x80D267, 0x80D293)
    for s in held + busy:
        p.put(s, 0)
    segment(0x80D293, 0x80D2A0)
    for s in reserved:
        p.put(s, 0)
    segment(0x80D2A0, 0x80D2AD)
    _require(p.s == 0x1FF and p.db == 0x86, "Unbalanced native sweep")
    return trace, writes


def _state(p):
    x, y, vx, upward = motion(p, ACTOR)
    _require(vx == 0, "Unexpected horizontal speed")
    return [p.byte(ACTOR + 1), p.byte(ACTOR + 2), x, y, upward, p.byte(ACTOR + 0x3E)]


def _burst(p, writes):
    # Preserve birth order even when the same sweep retires all the debris.
    births = []
    for a, v in writes:
        if not SMALL <= (a & 65535) < EVENT or (a - SMALL) % 32 != 10:
            continue
        s = (a & 65535) - 10
        if v in (0x22, 0x24, 0x25):
            births.append((v, p.byte(s + 11), p.byte(s + 17), s, p.byte(s)))
    return births


def bee_capacity(image, clip, objects, events, *, camera=False, capture=()):
    """Return post-hit CPU observations and the exact active-variable checks.

    Slots are occupied during each producer sweep. Entries with both pools
    pressured are deliberately excluded. With no free event slots the
    lower-floor contact is later than the recording. Hold the last player X
    after the source ends and continue the alternating parity stimulus.
    """
    _require((clip, objects, events) in TRIALS, "Unknown Bee Blader trial")
    p = _hit(image, clip)
    source = _observations(clip)[1:]
    rows, edits, spawns, snapshots = [], [], {}, {}
    counts = {}
    birth = slot = removed = landed = settled = -1
    frame = 0
    body = []
    with Reads(p, 0x86DA31, 0x86DF9B) as reads:
        for age in range(190):
            current = source[min(age, len(source) - 1)]
            phase = 1 if (source[0]["clock"] + age) & 1 else 2
            if age:
                p.put(0xBAD, current["playerX"], 2)
                if camera:
                    # Controlled vertical shift for the retention control.
                    p.put(0x1E50, 256 + max(0, min(age - 49, 18)) * 8, 2)
                if age in capture:
                    saved = p.byte
                    del p.byte
                    snapshots[age] = (deepcopy(p), phase)
                    p.byte = saved
                trace, writes = _step(p, phase, objects, events)
                for pc in PRODUCERS:
                    if pc in trace:
                        _require(pc not in counts, "Repeated impact transition")
                        counts[pc] = age
                if 0x82BAF3 in trace:
                    slot = next((s for s in range(ITEM, SMALL, 48) if p.byte(s) and p.byte(s + 10) == 8), 0)
                    if slot:
                        birth = age
                if 0x82E623 in trace:
                    removed = age
                if 0x83FE7B in trace:
                    _require(0x83FE44 in trace and 0x848011 in trace, "Missing first command execution")
                    if 0x82E686 in trace:
                        landed = age
                    elif 0x82BB51 in trace:
                        settled = age
                    else:
                        raise ValueError("Unidentified foreground user")
                if 0x848011 in trace:
                    size = sum(0x7E2000 <= a < 0x7EA600 for a, value in writes)
                    edits.append((age, size))
                created = _burst(p, writes)
                if created:
                    spawns[age] = created
                rows.append([age, *_state(p), birth, slot, removed, landed, settled])
            if objects < 16 and events < 16 and age < len(source):
                wanted = [current[k] for k in ("phase", "step", "x", "y", "upward", "recoil")]
                _require(_state(p) == wanted and p.byte(ACTOR + 39) == current["hp"]
                         and (p.word(0x1E5E), p.word(0x1E60)) == (current["left"], current["right"]),
                         f"CSV control differs in clip {clip}, age {age}")
                body.append(age)
            if not p.byte(ACTOR):
                if frame:
                    break
                frame = age
        else:
            raise ValueError("Wreck failed to retire")
    return rows[:-1], dict(edits=edits, births=spawns, counts=counts, reads=reads, checks=len(body),
                           snapshots=snapshots)


def _signed(value):
    return value - 256 if value >= 128 else value


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "X1 USA required")
class BeeCapacity(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    @classmethod
    def tearDownClass(cls):
        _opening.cache_clear()

    def test_first_ordinary_buster_and_nonlethal_or_displaced_controls(self):
        for clip in (0, 1):
            for hp, dx, result in ((1, 0, (14, 0, 3)), (32, 0, (8, 31, 3)), (1, -64, (8, 1, 0))):
                p = _hit(self.image, clip, hp=hp, dx=dx, recorded=False)
                self.assertEqual((p.word(ACTOR + 1), p.byte(ACTOR + 39), p.byte(ACTOR + 0x3E)), result)
                self.assertEqual((p.word(WEAPON + 5), p.word(WEAPON + 8)),
                                 (2805 + 640 * clip + dx, 333 + 31 * clip))
                if hp == 1 and dx == 0:
                    # Stop at the device access with the ascending clock.
                    for t in (22, 23, 24):
                        _scan(p, t + 8 * clip, stop=STOP)
                        self.assertEqual(p.pc, 0x84A46D if t == 24 else 0x80D2AD)

    def test_wreck_foreground_commands_and_all_fragment_reads(self):
        for clip, contact, deck, bounce, end in ((0, 24, 82, 86, 107), (1, 22, 73, 78, 98)):
            rows, m = bee_capacity(self.image, clip, 0, 0)
            self.assertEqual((len(rows), m["checks"]), (end, end + 1))
            self.assertEqual([m["counts"][k] for k in PRODUCERS],
                             [contact, contact + 1, contact + 2, deck, bounce, end])
            self.assertEqual(m["edits"], [(contact + 2, 98), (deck, 84), (deck + 1, 84),
                                          (end, 42), (end + 1, 42)])
            self.assertEqual(rows[-1][7:], [contact, ITEM, contact + 2, deck, end])
            self.assertEqual(rows[bounce - 1][2:5:2], [6, 147480 if clip == 0 else 147576])
            self.assertEqual([e[:3] for e in m["births"][deck][2:]],
                             [(0x24, i, 0x2C) for i in range(8, -1, -1)])
            self.assertFalse(any(b[-1] for b in m["births"][deck][2:]))
            self.assertEqual([e[:3] for e in m["births"][bounce]],
                             [(0x25, i, 0x28) for i in range(5, -1, -1)])
            self.assertEqual([e[:3] for e in m["births"][end][1:]],
                             [(0x25, i, 0x28) for i in range(12, 5, -1)])
            for pc, base in ((0x82E5FE, 0x86DA31), (0x82E603, 0x86DA35)):
                self.assertEqual([a for site, a in m["reads"] if site == pc],
                                 [base + 2 * clip, base + 2 * clip + 1])
            for pc, base, count, width in SOURCES:
                order = list(range(8, -1, -1)) if count == 9 else [*range(5, -1, -1), *range(12, 5, -1)]
                self.assertEqual([a for site, a in m["reads"] if site == pc],
                                 [base + i + j for i in order for j in range(width)])
            self.assertEqual({a for site, a in m["reads"] if site in {v[0] for v in SOURCES}},
                             set(range(0x86DF16, 0x86DF9A)))

    def test_impact_capacity_preserves_prefix_and_old_slot_fractions(self):
        # Controlled vertical camera shift. All 22 fragment variants now
        # survive their first motion instead of retiring below the display.
        _, m = bee_capacity(self.image, 0, 0, 0, camera=True, capture=(82, 86, 107))
        for age, (p, phase) in m["snapshots"].items():
            kind = 0x24 if age == 82 else 0x25
            base = 0x86DF16 if kind == 0x24 else 0x86DF4C
            count = 9 if kind == 0x24 else 13
            prefix = [(0x22, 3), (0x22, 3)] if age == 82 else ([(0x22, 4)] if age == 107 else [])
            variants = {82: range(8, -1, -1), 86: range(5, -1, -1), 107: range(12, 5, -1)}[age]
            expected = prefix + [(kind, i) for i in variants]
            self.assertTrue(all(e[-1] for e in m["births"][age]))
            for free in sorted({0, 1, 2, 3, len(expected) - 1, len(expected)}):
                q = deepcopy(p)
                for s in range(SMALL, EVENT, 32):
                    if not q.byte(s):
                        q.put(s + 4, 0x87)
                        q.put(s + 7, 0xA1)
                        q.put(s + 18, 4)
                trace, writes = _step(q, phase, 0, 0, free)
                births = _burst(q, writes)
                self.assertEqual([e[:2] for e in births], expected[:free])
                if age == 107 and not free:
                    self.assertNotIn(0x82BBA1, trace)
                if age == 82:
                    self.assertEqual(trace.count(0x82E6CD), 2)
                owner = ITEM if age == 82 else ACTOR
                source_x, source_y = q.word(owner + 5), q.word(owner + 8)
                for k, variant, attributes, slot, alive in births:
                    if k != kind:
                        continue
                    _, dx, dy, vx, up, gravity = [q.byte(base + j * count + variant) for j in range(6)]
                    upward = 256 * _signed(up) - gravity
                    self.assertEqual(motion(q, slot),
                                     ((source_x + _signed(dx) + _signed(vx)) * 256 + 0x87,
                                      (source_y + _signed(dy)) * 256 + 0xA1 - upward,
                                      256 * _signed(vx), upward))
                    self.assertEqual((attributes, q.byte(slot + 18), alive),
                                     (0x2C if age == 82 else 0x28, 4, 1))

    def test_reserved_slots_change_the_floor_hit_before_retirement(self):
        for objects, events, bounce, y, finish in ((16, 0, 30, 352, 50), (0, 16, 148, 896, 168)):
            rows, m = bee_capacity(self.image, 0, objects, events)
            self.assertEqual((len(rows), m["counts"][0x82BB2B]), (finish, bounce))
            self.assertEqual((rows[bounce - 1][2], rows[bounce - 1][4] >> 8), (6, y))
            if objects:
                self.assertEqual(rows[-1][7:], [-1, 0, -1, -1, 50])
                self.assertEqual(m["edits"], [(50, 42), (51, 42)])
            else:
                self.assertEqual(rows[-1][7:], [24, ITEM, 26, -1, -1])
                self.assertEqual(m["edits"], [(26, 98)])


if __name__ == "__main__":
    unittest.main()

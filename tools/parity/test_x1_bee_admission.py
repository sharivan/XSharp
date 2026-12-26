"""X1 USA 1.0 Bee Blader admission through the first rotor and descent.

The two USA Rev 1 recordings supply opening positions and player X inputs.
Other cases are explicit boundaries, including a synthetic upward scan.
"""
from copy import deepcopy
import csv
from functools import lru_cache
from itertools import islice
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_camera_preload as preload
import native_object_programs as programs
import native_placements as placements
import test_x1_stage_admission as entry
from native_probe import C, N, Z
from test_x1_bank82_successors import select
from test_x1_bank83_riders import ACTOR, SMALL, level


CSV = "docs/parity/x1-intro/bee-blader.csv"
COLUMNS = "visit slot phase x y rotor owner freeActors freeEffects".split()
STOP = (*entry.STOP, 0x849D07, 0x81816B)
# Each row describes one actor strip. The first player position applies at
# scan and spawn completion. The rest apply before the respective calls.
# name, occupied actors, occupied effects, camera top, release before visit,
# integer player X relative to the marker
CONTROLS = (
    ("front", 0, 0, 256, 0, (-148, -148, -148, -148)),
    ("threshold", 0, 0, 256, 0, (-148, -128, -128, -127, -127)),
    ("early", 0, 0, 256, 0, (-148, -127, -127, -127)),
    ("last", 14, 30, 256, 0, (-148, -148, -148, -148)),
    ("actorsFull", 15, 0, 256, 0, (-148, -148, -148, -148)),
    ("effectsFull", 0, 31, 256, 0, (-148, -148, -148, -148)),
    ("retry", 14, 31, 256, 2, (-148, -148, -148, -148)),
    ("retryLate", 0, 31, 256, 3, (-148, -148, -148, -148, -148)),
    ("equal", 0, 0, 352, 0, (0, 0, 0, 0)),
    ("past", 0, 0, 352, 0, (1, 1, 1, 1)),
    ("enter", 0, 0, 352, 0, (1, 0, 0, 0)),
    ("leave", 0, 0, 352, 0, (0, 1, 1, 1)),
    ("leaveOnRetry", 0, 31, 352, 2, (0, 0, 1, 1)),
    ("lastTop", 0, 0, 304, 0, (-148, -128, -127, -127)),
    ("pastTop", 0, 0, 305, 0, (-148, -128, -127, -127)),
)


def _require(ok, reason):
    if not ok:
        raise ValueError(reason)


def prefix(clip):
    with (asm.ROOT / CSV).open(encoding="utf-8", newline="") as f:
        return [{k: int(v) for k, v in row.items()} for row in islice(
            (r for r in csv.DictReader(f) if int(r["clip"]) == clip), 19)]


def trials():
    for clip in (0, 1):
        rows = prefix(clip)
        fx, fy = rows[0]["x"] & 255, rows[0]["y"] & 255
        x = 2804 + 640 * clip
        yield (clip, "recorded", 0, 0, 256, 0, fx, fy, tuple(r["playerX"] for r in rows))
        for name, used, busy, top, release, offsets in CONTROLS:
            yield (clip, name, used, busy, top, release, fx, fy, tuple(x + n for n in offsets))


@lru_cache(maxsize=1)
def _base(image):
    p = level(image, 0)
    data = programs.catalogue("X1", image)
    resources, _ = programs.probe_set("X1", image, data, 0, 4)
    for a, v in resources.writes:
        if 0x7F8200 <= a < 0x7F8400:
            p.put(a, v)
    events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[0][2]
    p.run(0x80DB70, limit=4000)
    p.run(0x80DB87, limit=30000)
    p.run(0x80E60D, limit=2000)
    return p, events


def _scan(image, clip, used, busy, top, fx, fy, player):
    source, events = _base(image)
    p = deepcopy(source)
    index = 40 + 8 * clip
    event = events[index]
    _require((event.address, event.kind, event.selector, event.parameter, event.x, event.y) ==
             ((0x85841A, 0x858459)[clip], 3, 0x22, clip, 2804 + 640 * clip, 320),
             "Unexpected Bee Blader record")
    for i in range(15):
        a = ACTOR + 64*i
        p.put(a, int(i < used))
        p.put(a + 4, fx)
        p.put(a + 7, fy)
    for i in range(31):
        a = SMALL + 32*i
        p.put(a, int(i < busy))
        # Sentinels in unused or previously occupied fields.
        p.put(a + 4, 0x80)
        p.put(a + 5, 0x1234, 2)
        p.put(a + 7, 0xC0)
        p.put(a + 8, 0x5678, 2)
        p.put(a + 26, 0x7DBE, 2)
        p.put(a + 28, 0x8123, 2)
    up = top == 352
    left = event.x - (128 if up else 276)
    entry.layers._camera(p, left, top, player)
    p.put(0x1E6A, left if up else left - 1, 2)
    p.put(0x1E6C, top + int(up), 2)
    p.put(0xBB0, top + 96, 2)
    p.d = 0
    p.run(0x80DC4C, limit=5000)
    claims = [r for r in preload.claims(p, events) if events[r[0]].kind == 3]
    slot = ACTOR + 64*used if used < 15 else 0
    _require(claims == ([(index, slot)] if slot else []), "Wrong actor reservation")
    return p, slot, preload.OCCUPANCY + 5*index


def _sample(p, t, slot, marker):
    s = slot if slot and p.byte(slot) else 0
    _require(p.byte(marker) == bool(s), "Occupancy and actor disagree")
    _require(not s or p.word(s + 12) == marker & 65535, "Wrong placement pointer")
    children = [a for a in range(SMALL, 0x1D08, 32) if p.byte(a) and p.byte(a + 10) == 0x1F]
    _require(len(children) <= 1, "Duplicate rotor")
    child = children[0] if children else 0
    owner = p.word(child + 12) if child else 0
    _require(not child or (s != 0 and owner == s and p.word(s + 57) == child), "Broken child link")
    pose = [0, 0, 0]
    if s:
        pose = [p.byte(s + 1), p.word(s + 5)*256 + p.byte(s + 4), p.word(s + 8)*256 + p.byte(s + 7)]
    return [t, s, *pose, child, owner,
            sum(not p.byte(ACTOR + 64*i) for i in range(15)),
            sum(not p.word(SMALL + 32*i) for i in range(31))]


def _call(p, s, start, end):
    select(p, s)
    stops = STOP if start == 0x80D546 else (*STOP, end)
    p.run(start, limit=9000, stop=stops)
    _require((p.pc, p.s) == (end, 0x1FF), f"Unexpected return from ${start:06X}")


def bee_admission(image, clip, name, used, busy, top, release, fx, fy, players):
    p, slot, marker = _scan(image, clip, used, busy, top, fx, fy, players[0])
    rows = [_sample(p, 0, slot, marker)]
    history = []
    for t, player in enumerate(players[1:], 1):
        entry._clear_lists(p)
        p.put(0xBAD, player, 2)
        if t == release:
            p.put(SMALL + 30*32, 0)
        pcs, child_pcs = (), ()
        if slot and p.byte(slot):
            _call(p, slot, 0x80D546, 0x80FA75)
            pcs = tuple(p.trace)
        row = _sample(p, t, slot, marker)
        rows.append(row)
        child = row[5]
        if child:
            _call(p, child, 0x80D367, 0x80D372)
            child_pcs = tuple(p.trace)
        history.append((pcs, child_pcs, p.word(0x1E5E), p.word(0x1E60)))
    return rows, history, p


class Admission(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.addClassCleanup(_base.cache_clear)
        cls.cases = {case[:2]: case for case in trials()}

    def trace(self, clip, name):
        return bee_admission(self.image, *self.cases[clip, name])

    def test_recorded_approaches_reach_the_exact_first_descent_on_both_decks(self):
        for clip in (0, 1):
            recorded = prefix(clip)
            self.assertEqual(len(recorded), 19)
            self.assertEqual([r["clock"] for r in recorded], list(range(19 + clip*194, 38 + clip*194)))
            rows, history, _ = self.trace(clip, "recorded")
            self.assertEqual([r[2:5] for r in rows], [[r[k] for k in ("phase", "x", "y")] for r in recorded])
            self.assertEqual([h[2:] for h in history], [(r["left"], r["right"]) for r in recorded[1:]])
            self.assertEqual(next(t for t, s, phase, *_ in rows if phase == 4), 14 + clip)
            self.assertEqual(rows[15 + clip][4], (240 << 8) + 1512)
            self.assertEqual(rows[1][5:], [SMALL, ACTOR, 14, 30])
            self.assertIn(0x82B8DF, history[0][0])
            self.assertIn(0x82F47F, history[0][1])
            self.assertIn(0x82F499, history[1][1])
            self.assertEqual(next(i for i, h in enumerate(history, 1) if 0x82B972 in h[0]), 15 + clip)

    def test_whole_pass_visits_the_new_rotor_after_the_ship_with_no_other_actors(self):
        for clip in (0, 1):
            r = prefix(clip)
            left = 2528 + 640*clip
            p, s, _ = _scan(self.image, clip, 0, 0, 256, 192, r[0]["y"] & 255, r[0]["playerX"])
            entry._dispatch(p, left, 256, r[1]["playerX"])
            order = (0x80D546, 0x82B8DF, 0x82B8FA, 0x80D35B, 0x80D367, 0x80F4E6, 0x82F47F)
            self.assertEqual([a for a in p.trace if a in order], list(order))
            self.assertEqual((p.word(s + 0x39), p.word(SMALL + 12)), (SMALL, s))
            self.assertEqual((p.word(s + 0x3B), p.word(s + 0x31)), (0, 6912))
            self.assertEqual((p.byte(s + 17), p.byte(s + 0x27), p.word(s + 32), p.word(s + 28)),
                             (0x29, 32, 0xCC18, 0xFA00))
            self.assertEqual((p.byte(SMALL + 1), p.byte(SMALL + 17), p.word(SMALL + 20)),
                             (2, 0x28, 0xBE76))
            self.assertEqual((p.word(SMALL + 5), p.word(SMALL + 8)), (0, 0))
            self.assertEqual((p.byte(SMALL + 4), p.byte(SMALL + 7), p.word(SMALL + 26), p.word(SMALL + 28)),
                             (0x80, 0xC0, 0x7DBE, 0x8123))
            entry._dispatch(p, left, 256, r[2]["playerX"])
            self.assertEqual((p.word(SMALL + 5), p.word(SMALL + 8)), (2804 + 640*clip, 240))

    def test_empty_final_and_full_lanes_are_distinct(self):
        for clip in (0, 1):
            for name, pair in (("front", (0x0E68, 0x1928)), ("last", (0x11E8, 0x1CE8))):
                rows, history, _ = self.trace(clip, name)
                self.assertEqual([(r[1], r[5], r[6]) for r in rows[1:]], [(*pair, pair[0])] * 3)
                self.assertEqual(history[0][0].count(0x8282D8), 1 if name == "front" else 31)
            full, history, _ = self.trace(clip, "actorsFull")
            self.assertEqual([r[1:] for r in full], [[0]*7 + [31]]*4)
            self.assertFalse(any(h[0] or h[1] for h in history))
            rows, history, p = self.trace(clip, "effectsFull")
            self.assertEqual([r[1:] for r in rows], [rows[0][1:]]*4)
            self.assertEqual((p.m, p.ix, p.x, p.d, p.db, p.p & (C | Z | N)), (8, 16, 0x1D08, ACTOR, 0x86, C))
            for body, child, left, right in history:
                self.assertEqual(body.count(0x8282D8), 31)
                self.assertIn(0x82B8DC, body)
                self.assertEqual((child, left, right), ((), 0, 6912))

    def test_retries_require_the_whole_slot_word_to_clear(self):
        p, s, marker = _scan(self.image, 0, 0, 30, 256, 192, 128, 2656)
        p.put(0x1CE9, 2)  # Inactive low byte, nonzero phase in the last candidate.
        _call(p, s, 0x80D546, 0x80FA75)
        self.assertEqual((p.word(s), p.byte(marker), p.word(s + 8), p.word(0x1CE8)), (1, 1, 320, 0x0200))
        self.assertEqual((p.m, p.ix, p.p & Z), (8, 16, 0))
        p.put(0x1CE8, 0, 2)
        _call(p, s, 0x80D546, 0x80FA75)
        self.assertEqual((p.word(s), p.byte(marker), p.word(s + 8), p.word(0x1CE8)), (0x201, 1, 240, 1))
        self.assertEqual((p.m, p.ix, p.p & Z), (8, 8, Z))
        for clip in (0, 1):
            for name, when in (("retry", 2), ("retryLate", 3)):
                rows, history, _ = self.trace(clip, name)
                self.assertEqual([r[2] for r in rows], [0]*when + [2, 2])
                self.assertEqual([r[5] for r in rows], [0]*when + [0x1CE8]*2)
                self.assertEqual(sum(0x82B8E9 in h[0] for h in history), when)
                self.assertEqual(sum(0x82F47F in h[1] for h in history), 1)

    def test_x_is_checked_at_dispatch_and_again_on_retry_after_occupancy(self):
        for clip in (0, 1):
            for name, rejected in (("equal", 0), ("enter", 0), ("past", 1), ("leave", 1),
                                   ("leaveOnRetry", 2)):
                rows, history, p = self.trace(clip, name)
                self.assertEqual(rows[0][1], ACTOR)
                self.assertIn(0x82B8E9, history[0][0])
                if rejected:
                    body = history[rejected - 1][0]
                    self.assertIn(0x828387, body)
                    self.assertNotIn(0x8282D3, body)
                    self.assertEqual((p.m, p.ix, p.d, p.db, p.p & C), (8, 16, ACTOR, 0x86, 0))
                    self.assertEqual(p.x, (preload.OCCUPANCY + 5*(40 + 8*clip)) & 65535)
                    self.assertEqual([r[1] for r in rows], [ACTOR]*rejected + [0]*(4 - rejected))
                    self.assertEqual(rows[-1][7:], [15, 1 if rejected == 2 else 31])
                else:
                    self.assertEqual(rows[1][1:3], [ACTOR, 2])
                    self.assertEqual(rows[1][5:7], [SMALL, ACTOR])
                    self.assertNotIn(0x82B95D, history[1][0])

    def test_native_wait_is_strict_and_frozen_beyond_the_visible_area(self):
        for clip in (0, 1):
            for name, expected in (("threshold", [0, 2, 2, 4, 4]), ("early", [0, 2, 4, 4]),
                                   ("lastTop", [0, 2, 4, 4]), ("pastTop", [0, 2, 2, 2])):
                rows, history, _ = self.trace(clip, name)
                self.assertEqual([r[2] for r in rows], expected)
                self.assertNotIn(0x82B95D, history[0][0])
                self.assertEqual(0x82B95D in history[1][0], name != "pastTop")
                if name == "pastTop":
                    self.assertIn(0x82B8CB, history[1][0])
                    self.assertEqual(rows[1][1:], rows[-1][1:])


if __name__ == "__main__":
    unittest.main()

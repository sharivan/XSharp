"""Follow X1's stage 09 actor $64 from two real placements to map edits.

Two controlled horizontal crossings, a fixed camera, and object set 4 stand
in for the approach. The short test enters actor $67 with two ticks left on
its notification timer. --complete reaches that same step from a supplied
stun request. This is CPU work only. No frames, palettes or device results.
"""
from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_object_programs as programs
import native_placements as placements
import test_x1_armor_handoff as handoff
import test_x1_stage_admission as entry
from test_x1_anglerge import ACTOR, SMALL, STOP, _require, level, select
from test_x1_bee_capacity import Reads
from test_x1_boss_victory import P, _queue_reset


CAP, PARTNER = ACTOR + 64, ACTOR + 128
SLOTS = tuple(range(SMALL, 0x1D08, 32))
TABLES = ((0x87EE3D, 0x86D759, 1), (0x87EE4B, 0x86D6B9, 2), (0x87EE54, 0x86D6E1, 2),
          (0x87EE5A, 0x86D709, 2), (0x87EE60, 0x86D731, 2))
EDITS = (0x7E46CA, 0x7E46CC, 0x7E46EA, 0x7E46EC, 0x7E472A, 0x7E472C, 0x7E474A, 0x7E474C)
MARKERS = {48: (0x859E5B, 0x67, 2864, 1422), 49: (0x859E63, 0x64, 2911, 1419),
           54: (0x859E89, 0x64, 3215, 1419)}
COMPLETE = False


@lru_cache(maxsize=1)
def _map(image):
    p = level(image, 9)
    p.run(0x80DB70, limit=5000)
    p.run(0x80DB87, limit=30000)
    p.run(0x80E60D)
    events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[9][2]
    sets = programs.catalogue("X1", image)
    # Use native WRAM metadata for $96. The earlier object-load marker and
    # other rooms are not replayed during these two camera crossings.
    q, _ = programs.probe_set("X1", image, sets, 9, 4)
    for address, value in q.writes:
        if 0x7F8200 <= address < 0x7F8400:
            p.put(address, value)
    return p, events


def admit(image, markers=(48, 49), checkpoint=1):
    seed, events = _map(image)
    p = deepcopy(seed)
    p.put(0x1F7D, checkpoint)
    for i, marker in enumerate(markers):
        e = events[marker]
        _require((e.kind, e.parameter) == (3, 0) and
                 (e.address, e.selector, e.x, e.y) == MARKERS[marker], "Unexpected stage 09 marker")
        claims = entry._right(p, events, 32 * (e.column - 8), 1280, e.x - 88)
        _require(claims == [(marker, ACTOR + 64 * i)], "Unexpected slot assignment")
    left, x = (3072, 3104) if markers == (54,) else (2688, 2768)
    entry.layers._camera(p, left, 1280, x)
    p.put(0x1E56, left, 2)
    p.put(0x1E58, left, 2)
    handoff._player(p, [0] * 13 + [x * 256, 1423 * 256])
    p.put(P + 39, 6)
    return p


def _actors(p, t):
    _queue_reset(p, t)
    select(p, 0)
    p.run(0x80D267, stop=(0x80D27E, *STOP), hooks={0x8087A2: lambda _: None}, limit=32000)
    _require((p.pc, p.s, p.db) == (0x80D27E, 0x1FF, 0x86), f"Unexpected actor boundary on {t}")


def _small(p):
    select(p, 0)
    p.run(0x80D293, stop=(0x80D2A0, *STOP), limit=48000)
    _require((p.pc, p.s) == (0x80D2A0, 0x1FF), "Small effects did not return")


def _end(p):
    select(p, 0)
    p.run(0x819D5D, stop=STOP, limit=4200)
    _require(p.pc == 0x819D6F, "Player terrain did not return")
    p.put(0x1F1C, 0)
    _small(p)


def _player(p):
    select(p, P)
    p.run(0x81813C, stop=(0x818167, *STOP), limit=4000)
    _require((p.pc, p.s) == (0x818167, 0x1FF), "Player dispatch did not return")


def _release(image, *, complete=False):
    """Return immediately before expiration. Preserve the writer and later readers in one sweep."""
    p = admit(image)
    _actors(p, 0)
    _require((p.word(ACTOR + 2), p.word(CAP), p.word(CAP + 53), p.word(PARTNER + 10)) ==
             (26, 0x201, SMALL, 0x0866), "Unexpected actor order")
    _require((p.word(SMALL + 10), p.byte(SMALL + 2), p.word(SMALL + 5), p.word(SMALL + 8)) ==
             (0x2E10, 4, 2911, 1419), "Missing linked effect")
    _end(p)
    if not complete:
        p.put(ACTOR + 2, 0x0E16, 2)
        p.put(ACTOR + 52, 2)
    armed = 392 if complete else 2
    for t in range(1, armed + 32):
        _queue_reset(p, t)
        if complete and t > 2:
            _player(p)
            _require((0x818ED9 in p.trace) == (t == 33), f"Readiness edge at {t}")
        _actors(p, t)
        if complete:
            _require((0x83EECA in p.trace) == (t == 77), f"Grip edge at {t}")
            if t in (1, 2, 33, 77, 332, 392):
                expected = {1: 0x21A, 2: 0, 33: 0x214, 77: 0x16, 332: 0xE16, 392: 0x1016}
                _require(p.word(ACTOR + 2) == expected[t], f"Changed actor action at {t}")
        _require((0x83EE3F in p.trace) == (t == armed), f"Signal at {t}")
        if t == armed:
            _require(p.trace.index(0x83EE3F) < p.trace.index(0x87EDEB) < p.trace.index(0x88D418),
                     "The capsule and $66 must both sample the store on the same sweep")
        phase, timer, signal = (2, 0, 0) if t < armed else (4, armed + 32 - t, 16)
        _require((p.byte(CAP + 1), p.byte(CAP + 52), p.byte(0x1F40)) == (phase, timer, signal),
                 f"Early or late countdown at {t}")
        _require(p.word(SMALL) == 0x101, "Linked effect released early")
        if complete and t == 2:
            # Accepted stun at this boundary is supplied, without an attack
            # contact or cartridge result. Further actions come from the ROM.
            select(p, 0)
            p.run(0x84A04D)
        _end(p)
    return p, armed + 32


def _expire(p, t, *, complete=False):
    if complete:
        _player(p)
    _actors(p, t)
    _require(0x87EE09 in p.trace and 0x87EE1C not in p.trace and
             (p.byte(CAP + 1), p.byte(CAP + 52), p.byte(0x1F40)) == (6, 0, 16), "Bad release")
    _require([p.word(SMALL + i) for i in (0, 2, 14, 10)] == [0, 0, 0, 0x2E10], "Child cleanup")
    _end(p)
    if complete:
        _player(p)


def _grid(seed):
    p = deepcopy(seed)
    select(p, 0x1200)
    p.put(0x1229, 0, 2)
    out = []
    for y in range(1368, 1479, 16):
        for x in range(2888, 2952, 16):
            p.put(0x1205, x, 2)
            p.put(0x1208, y, 2)
            p.run(0x8490A0)
            out.append(p.a & 255)
    return out


def _fraction(p, at):
    return p.word(at + 1) * 256 + p.byte(at)


def _signed(word):
    return word - 65536 if word & 32768 else word


def _read_order(count):
    return [(pc, start + width * i + k)
            for i in range(count) for pc, start, width in TABLES for k in range(width)]


def _commands(p):
    with Reads(p, 0x86E1C1, 0x86E1D5) as reads:
        _end(p)
    return reads


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class CapsuleRelease(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")
        cls.released, cls.t = _release(cls.image)
        _expire(cls.released, cls.t)

    def assert_patch(self, p):
        self.assertEqual(p.trace.count(0x848000), 1)
        self.assertEqual([a for a, _ in p.writes if 0x7E2000 <= a < 0x7EF000],
                         [a + b for a in EDITS for b in (0, 1)])
        self.assertEqual([p.word(a) for a in EDITS], [16, 171, 173, 271, 161, 162, 212, 213])

    def test_shared_notification_and_all_twenty_descriptor_reads(self):
        p, t = _release(self.image, complete=COMPLETE)
        _expire(p, t, complete=COMPLETE)
        self.assertEqual([p.word(a) for a in EDITS], list(range(0x1DF, 0x1E7)))
        with Reads(p, 0x86D6B9, 0x86D76D) as reads:
            _actors(p, t + 1)
        self.assertEqual(reads, _read_order(20))
        self.assertEqual((p.word(CAP), p.byte(0x1F40), p.byte(0x1F42)), (0, 16, 0))
        self.assertEqual((p.trace.count(0x87EE1C), p.trace.count(0x8282EC)), (20, 0))
        self.assert_patch(p)
        self.assertEqual([s for s in SLOTS if p.word(s)], list(SLOTS[:20]))
        self.assertEqual([p.byte(s + 11) for s in SLOTS[:20]], [103, 103, 104, 104, 107, 105, 105, 107]
                         + [105] * 4 + [106] * 8)
        start, descriptors = [], []
        for i, s in enumerate(SLOTS[:20]):
            dx, dy, vx, up = (_signed(p.word(address + 2*i)) for _, address, _ in TABLES[1:])
            xy = 2911 + dx, 1419 + dy
            start.append((*xy, vx, up))
            self.assertEqual((p.word(s), p.byte(s + 10), p.byte(s + 17)), (1, 0x2B, 0x2B | (i & 1) << 6))
            self.assertEqual((p.word(s + 5), p.word(s + 8), p.word(s + 12), p.word(s + 30)),
                             (*xy, 0, 64))
            self.assertEqual((_signed(p.word(s + 26)), p.word(s + 28)), (vx, up))
            base = 0x86E025 + p.byte(s + 11) * 4
            descriptors.extend(((0x83F95A, base), (0x83F972, base+3), (0x83F977, base+1), (0x83F9AE, base+2)))
        self.assertEqual(start[0], (2898, 1390, -448, 1280))
        self.assertEqual(start[-1], (2911, 1444, -512, 576))
        self.assertEqual(_commands(p), descriptors)
        self.assertEqual((p.trace.count(0x83F945), p.trace.count(0x83F9DA)), (20, 0))
        for age in range(3):
            if age:
                _queue_reset(p, t + 1 + age)
                _small(p)
                self.assertEqual([p.trace.count(k) for k in (0x83F9DA, 0x83F9EF, 0x83F9F3)], [20, 10, 10])
            for i, (x, y, vx, up) in enumerate(start):
                s = SLOTS[i]
                self.assertEqual((p.byte(s + 1), p.byte(s + 11), p.byte(s + 16), p.byte(s + 22), p.byte(s + 24)),
                                 (1, (s - SMALL) & 32, age, 0x9D, 0xD0))
                self.assertEqual((_fraction(p, s + 4), _fraction(p, s + 7), p.word(s + 28)),
                                 (256*x + age*vx, 256*y - age*up + 32*age*(age+1), up - 64*age))
        self.assertEqual((t, t + 1), (424, 425) if COMPLETE else (34, 35))

    def test_prefix_stops_at_capacity_reuses_fraction_and_keeps_patch(self):
        # Occupants are artificial, phase-only entries count as busy.
        # No small actor pass runs while these synthetic entries exist.
        for free in (0, 1, 2, 18, 19, 20, 21, 31):
            with self.subTest(free=free):
                p = deepcopy(self.released)
                for s in SLOTS[:31-free]:
                    p.put(s, 0x100, 2)
                for s in SLOTS[31-free:]:
                    p.put(s + 4, 0x99)
                    p.put(s + 7, 0xF1)
                with Reads(p, 0x86D6B9, 0x86D76D) as reads:
                    _actors(p, self.t + 1)
                count = min(20, free)
                self.assertEqual(reads, _read_order(count))
                self.assertEqual(p.trace.count(0x87EE1C), count + int(free < 20))
                self.assertEqual(p.trace.count(0x8282EC), int(free < 20))
                self.assert_patch(p)
                self.assertEqual((p.word(CAP), p.word(0x1D08)), (0, 0))
                for i, s in enumerate(SLOTS[31-free:]):
                    if i >= count:
                        self.assertEqual(p.word(s), 0)
                        continue
                    self.assertEqual((p.word(s), p.word(s + 10)), (1, 43 + 256 * p.byte(0x86D759 + i)))
                    self.assertEqual((p.byte(s + 4), p.byte(s + 7)), (0x99, 0xF1))
                    self.assertEqual(p.byte(s + 17), 0x2B | (i & 1) << 6)

    def test_failed_first_search_still_uses_a_supplied_stale_slot(self):
        p = admit(self.image, (49,), 0)
        old = SMALL + 64
        p.put(ACTOR + 53, old, 2)
        for s in SLOTS:
            p.put(s, 0x101, 2)
        for at, word in ((2, 0x8806), (10, 0xEEEE), (14, 0xBEEF)):
            p.put(old + at, word, 2)
        _actors(p, 0)
        self.assertEqual((p.trace.count(0x8282D8), p.word(ACTOR + 53)), (31, old))
        self.assertNotIn(0x87EDC3, p.trace)
        p.put(0x1F40, 1)
        for t in range(1, 34):
            _actors(p, t)
            self.assertNotIn(0x8282D3, p.trace)
            self.assertEqual(p.word(old), 0x101 if t < 33 else 0)
        self.assertEqual([p.word(old + k) for k in (0, 2, 10, 14)], [0, 0, 0xEEEE, 0])
        _actors(p, 34)
        self.assertEqual((p.word(old), p.word(old + 10), p.trace.count(0x87EE1C)), (1, 0x672B, 2))
        self.assert_patch(p)

    def test_both_placements_use_the_same_map_and_keep_sampled_collision(self):
        for marker in (49, 54):
            for cp in (0, 1, 2, 255):
                with self.subTest(marker=marker, cp=cp):
                    p = admit(self.image, (marker,), cp)
                    _actors(p, 0)
                    if cp < 2:
                        self.assertEqual((p.word(ACTOR), p.word(SMALL + 10)), (0x201, 0x2E10))
                        self.assertEqual(p.word(SMALL + 5), MARKERS[marker][2])
                        self.assertNotIn(0x848000, p.trace)
                    else:
                        self.assertNotIn(0x8282D3, p.trace)
                        self.assertEqual((p.word(ACTOR), p.word(SMALL)), (0, 0))
                        self.assert_patch(p)
                        if cp == 2:
                            self.assertEqual(_grid(p), [0] * 24 + [59] * 4)
        self.assertEqual(_grid(self.released), [0] * 24 + [59] * 4)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2") and os.environ.get("XSHARP_TEST_ROM_X3"),
                         "Requires both other approved revisions")
    def test_later_revisions_do_not_reuse_the_stage09_group_or_identical_tables(self):
        ids = (0x64, 0x66, 0x67)
        for game, count in (("X1", (2, 1, 1)), ("X2", (17, 14, 1)), ("X3", (0, 0, 0))):
            image = asm.load_game(game)
            directory = placements.decode_directory(image, placements.DIRECTORIES[game])
            actors = [[r.selector for r in rows if r.kind == 3] for _, _, rows in directory]
            self.assertEqual(tuple(sum(s.count(kind) for s in actors) for kind in ids), count)
            self.assertEqual(tuple(actors[9].count(kind) for kind in ids), count if game == "X1" else (0, 0, 0))
            for address, size in ((0x87EE17, 38), (0x87EE48, 30), (0x86D6B9, 180), (0x83F9A3, 18)):
                self.assertEqual(image.count(asm.read(self.image, address, size)), int(game == "X1"))


if __name__ == "__main__":
    if "--complete" in sys.argv:
        COMPLETE = True
        sys.argv.remove("--complete")
    unittest.main()

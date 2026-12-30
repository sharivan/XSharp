"""P04. Separate all six X3 Catfish producers of small effect $10."""
from collections import Counter
import os
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import BEGIN, CLIMB, FROST, HEART, NEONS, TORNADO, load_scene, word
from native_x3_catfish_scheduler import TaskProbe, replay_tasks
from native_x3_frost_post import catfish


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
SLOTS = range(0x1818, 0x1D18, 32)
KICK, SLIDE, TRAIL, DRILL, CHARGED, SHIELD = 0x04B606, 0x04B3F3, 0x04F776, 0x01ABEE, 0x01C058, 0x01BD75
# Producer ID, subtype store, subtype, group, initial cursor and image index.
ORIGINS = {
    KICK: (0, 0x04B60B, 0x0E, 0x17, 0xAA1B, 0x80),
    SLIDE: (0, 0x04B3F8, 0x0D, 0x17, 0xA98E, 0x83),
    TRAIL: (0x0B, None, None, 0x17, 0xA98E, 0x83),
    DRILL: (0x0E, 0x01ABF3, 0x0B, 0x13, 0x8DB0, 0x94),
    CHARGED: (0x17, 0x01C05D, 0x0B, 0x13, 0x8DB0, 0x94),
    SHIELD: (0x21, 0x01BD7B, 0, 0x10, 0x8D14, 0xBA),
}
TOTALS = {
    BEGIN: {DRILL: 13, KICK: 11, TRAIL: 20},
    CLIMB: {KICK: 14},
    HEART: {KICK: 2, SLIDE: 1},
    NEONS: {KICK: 7},
    FROST: {SHIELD: 1},
    TORNADO: {KICK: 1, SLIDE: 54, DRILL: 12, CHARGED: 12},
}


class Cause(TaskProbe):
    def __init__(self, image, prior):
        self.stores = []
        super().__init__(image, prior)

    def _write(self, addr, value, bits):
        super()._write(addr, value, bits)
        a = addr & 0xFFFF
        if self._address(addr) == 0x7E0000 + a and 0x1818 <= a < 0x1D18 and (a - 0x1818) % 32 in (10, 11):
            self.stores.append((a, self.trace[-1], self.d, self.byte(self.d + 10), value & 255))


def observed(row):
    return {k for k in SLOTS if row[k] and row[k + 10] == 0x10}


def births(scene):
    active = observed(scene.sample(0))
    if active:
        raise AssertionError("Expected no initial $10")
    for t in range(1, len(scene)):
        now = observed(scene.sample(t))
        if now - active:
            yield t, now - active
        active = now


def windows(name, times, points):
    # Keep the live task and worker stacks for the late Climb vectors.
    intervals = set()
    for t in times:
        if name == CLIMB and 440 <= t <= 539:
            intervals.add((440, 539))
            continue
        start = t
        while start in points or start - 1 in points:
            start -= 1
        intervals.add((start, t))
    merged = []
    for first, last in sorted(intervals):
        if merged and first <= merged[-1][1] + 1:
            start, end = merged.pop()
            first, last = start, max(last, end)
        merged.append((first, last))
    return merged


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and private Catfish scenes")
class Producers(unittest.TestCase):
    def origin(self, p, slot, prior):
        stores = [(pc, d, parent, value)
                  for a, pc, d, parent, value in p.stores if 10 <= a - slot <= 11]
        pc, sender, parent, marker = stores[0]
        source, writer, sub, family, cursor, image = ORIGINS[pc]
        self.assertEqual((parent, marker), (source, 0x10))
        self.assertEqual((p.byte(slot + 22), p.word(slot + 20), p.byte(slot + 23)), (family, cursor, image))
        if writer:
            self.assertEqual(stores[1:], [(writer, sender, source, sub), (0x02F26B, slot, 0x10, 0)])
            self.assertEqual(p.byte(slot + 11), 0)
        else:
            self.assertEqual(len(stores), 1)
            self.assertEqual(p.byte(slot + 11), prior[slot + 11])
        if pc in (KICK, SLIDE):
            self.assertEqual(sender, 0x09D8)
        if pc == KICK:
            self.assertEqual((prior[0x09DA], prior[0x09DB]), (0x10, 0))
        if pc == SLIDE:
            self.assertEqual(p.byte(0x09CC) & 3, 0)
        if pc == TRAIL:
            self.assertIn(sender, (0x1318, 0x1358))
            self.assertIn(0x04F732, p.trace)
        return pc

    def test_all_lifetimes(self):
        image = asm.load_game("X3")
        occupied, residue, held, restricted = Counter(), Counter(), Counter(), Counter()
        transitions = total = 0
        clipped = Counter()
        for name, expected in TOTALS.items():
            scene = load_scene(ROOT, name)
            where = dict(births(scene))
            points = vectors(name)
            admissions = {}
            counts = Counter()
            for first, last in windows(name, where, points):
                for t, p in replay_tasks(image, scene, first, last, points, prepare=Cause):
                    if t in where:
                        for slot in where[t]:
                            pc = self.origin(p, slot, scene.sample(t - 1))
                            counts[pc] += 1
                            if pc == TRAIL:
                                residue[p.byte(slot + 11)] += 1
                            admissions[t, slot] = pc, bytes(p.byte(slot + k) for k in range(32))
                    p.stores.clear()
            self.assertEqual(counts, expected)
            transitions += len(where)
            total += len(admissions)
            # Carry each computed slot across every following dispatch
            # through release with external camera, schedule and parent words.
            q = Probe(image, db=6)
            q._ram.update(catfish(image))
            active = {}
            previous = scene.sample(0)
            for t in range(1, len(scene)):
                row = scene.sample(t)
                advanced = row[0x09CC] != previous[0x09CC]
                for a in (0x1E5D, 0x1E60):
                    q.put(a, word(row, a), 2)
                for slot, pc in list(active.items()):
                    if advanced:
                        q.d = slot
                        if pc == SHIELD:
                            self.assertEqual(q.word(slot + 12), 0x1118)
                            for a in (0x111D, 0x1120):
                                q.put(a, word(row, a), 2)
                        for a in range(0xE8, 0xEE):
                            q.put(a, 0)
                        if row[0x1F29]:
                            q.run(0x80DB34, stop=(0x80DB4F,))
                        else:
                            q.run(0x80DB13, stop=(0x80DB1E,))
                    actual = bytes(q.byte(slot + k) for k in range(32))
                    self.assertEqual(actual, row[slot:slot + 32], (name, t, hex(slot), hex(pc)))
                    if not q.byte(slot):
                        del active[slot]
                for slot in where.get(t, ()):
                    pc, initial = admissions[t, slot]
                    for offset, value in enumerate(initial):
                        q.put(slot + offset, value)
                    active[slot] = pc
                self.assertEqual(set(active), observed(row))
                for slot, pc in active.items():
                    if slot not in where.get(t, ()) and not q.byte(slot + 14):
                        clipped[pc] += 1
                    occupied[pc] += 1
                    held[pc] += not advanced
                    restricted[pc] += bool(row[0x1F29])
                previous = row
            self.assertFalse(active)
        self.assertEqual(+held, {TRAIL: 22})
        self.assertEqual(restricted.total(), 0)
        self.assertEqual(clipped, {TRAIL: 38, DRILL: 11})
        self.assertEqual((transitions, total), (143, 148))
        self.assertEqual(occupied, {KICK: 105, SLIDE: 1375, TRAIL: 502, DRILL: 375, CHARGED: 180, SHIELD: 7})
        self.assertEqual(residue, {0: 14, 0x20: 3, 5: 2, 1: 1})


if __name__ == "__main__":
    unittest.main()

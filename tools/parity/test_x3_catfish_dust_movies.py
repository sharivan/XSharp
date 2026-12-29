"""P02/P04. X3 ground dash dust through the private Catfish runs."""
from collections import Counter
import os
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_scenes import BEGIN, CLIMB, FROST, HEART, NEONS, TORNADO, load_scene, word
from native_x3_catfish_scheduler import replay_tasks
from native_x3_frost_post import catfish
from native_x3_frost_schedule import FROST_VECTORS
from test_x3_catfish_dash_dust import PLAYER, SLOTS


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
# Player-state candidates, births, occupied samples, unchanged clocks,
# restricted visits, births with at least one nonzero retained fraction.
COUNTS = {
    BEGIN: (238, 54, 1355, 5, 0, 36),
    CLIMB: (92, 22, 550, 0, 0, 22),
    HEART: (48, 11, 275, 0, 0, 11),
    NEONS: (41, 10, 250, 0, 0, 9),
    FROST: (799, 181, 4714, 80, 109, 181),
    TORNADO: (166, 38, 950, 0, 0, 38),
}


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and private Catfish scenes")
class Movies(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def issue(self, p, previous, row, active, action):
        p.d = PLAYER
        for address in range(0x09C2, 0x09CB):
            p.put(address, previous[address])
        for address in (0x09DD, 0x09E0, 0x1F40):
            p.put(address, word(previous, address), 2)
        for address in (0x09E9, 0x0A48, 0x0A86):
            p.put(address, previous[address])
        p.put(0x09CC, row[0x09CC])
        # $04:8A33 resets +$75 on entry. An item request can restore a
        # running dash, including its phase, before the observed action changes.
        p.put(0x0A4D, previous[0x0A4D] if action == 0x14 else 0)
        for slot in SLOTS:
            if slot not in active:
                p.put(slot, word(previous, slot), 2)
        free = next((s for s in SLOTS if not p.word(s)), None)
        if free is not None:
            for j in range(2, 32):
                p.put(free + j, previous[free + j])
        p.run(0x04B42F)
        if 0x04B45A in p.trace:
            self.assertEqual((p.word(free), p.word(free + 10)), (1, 0x31))
            self.assertEqual(p.byte(0x0A4D), row[0x0A4D])
            self.assertEqual(row[0x09CC] & 3, 0)
            self.assertEqual(p.trace.count(0x04BEB7), 2)
            active[free] = 0
            return free

    def check(self, scene):
        p = Probe(self.image, db=6)
        p._ram.update(catfish(self.image))
        active = {}
        candidates = births = occupied = held = restricted = retained = 0
        previous = scene.sample(0)
        self.assertFalse(any(previous[s] and previous[s + 10] == 0x31 for s in SLOTS))
        for t in range(1, len(scene)):
            row = scene.sample(t)
            advanced = row[0x09CC] != previous[0x09CC]
            request = previous[0x0A7B]
            action = request & 127 if request & 128 else previous[0x09DA]
            if advanced and 0x14 in (action, row[0x09DA]):
                candidates += 1
                new = self.issue(p, previous, row, active, action)
                if new is not None:
                    births += 1
                    retained += bool(p.byte(new + 4) or p.byte(new + 7))
            for slot in list(active):
                p.d = slot
                if advanced:
                    p.put(0x1E5D, word(row, 0x1E5D), 2)
                    p.put(0x1E60, word(row, 0x1E60), 2)
                    for address in range(0xE8, 0xEE):
                        p.put(address, 0)
                    if row[0x1F29]:
                        p.run(0x80DB34, stop=(0x80DB4F,))
                        self.assertNotIn(0x01FE20, p.trace)
                        restricted += 1
                    else:
                        p.run(0x80DB13, stop=(0x80DB1E,))
                        self.assertIn(0x01FE20, p.trace)
                        active[slot] += 1
                else:
                    held += 1
                actual = bytes(p.byte(slot + j) for j in range(32))
                if actual != row[slot:slot + 32]:
                    self.fail(f"{scene.name} t{t} dust differs at slot ${slot:04X}")
                if not p.byte(slot):
                    self.assertEqual(active.pop(slot), 26)
            self.assertEqual(set(active), {s for s in SLOTS if row[s] and row[s + 10] == 0x31})
            occupied += len(active)
            previous = row
        self.assertFalse(active)
        return candidates, births, occupied, held, restricted, retained

    def test_all_six_movies_with_no_reload_of_allocated_slots(self):
        for name, expected in COUNTS.items():
            with self.subTest(scene=name):
                self.assertEqual(self.check(load_scene(ROOT, name)), expected)

    def test_frost_items_change_the_scan_before_the_player_request(self):
        scene = load_scene(ROOT, FROST)
        intervals = ((347, 360), (760, 770), (3960, 3974), (4033, 4046))
        visits = Counter()
        for first, last in intervals:
            for t, p in replay_tasks(self.image, scene, first, last, FROST_VECTORS):
                if t == 762:
                    self.assertNotIn(0x00DB07, p.trace)
                    self.assertNotIn(0x00DB2C, p.trace)
                    continue
                if p.byte(0x1F29):
                    self.assertIn(0x00DB2C, p.trace)
                    self.assertNotIn(0x01FE20, p.trace)
                    visits["restricted"] += 1
                else:
                    self.assertIn(0x00DB07, p.trace)
                    self.assertIn(0x01FE20, p.trace)
                if 0x04B45A in p.trace:
                    visits[t] += 1
        self.assertEqual(visits, {"restricted": 32, 347: 1, 359: 1, 761: 1, 770: 1, 3960: 1, 3972: 1})

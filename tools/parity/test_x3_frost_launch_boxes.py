"""X3 shield comparisons after the projectile pass and before the first dispatch."""
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_scheduler import TaskProbe
from native_x3_catfish_scenes import FROST, load_scene, word
from x3_task_work import CameraTrace, cost


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires Frost Shield and US X3")
class LaunchBoxes(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, FROST)

    def scan(self, n, slot=None, descriptor=None):
        p = TaskProbe(self.image, self.scene.sample(n-1))
        start = p.admit(self.scene.pad(n), word(self.scene.sample(n), 0x02FD))
        if slot is not None:
            p.put(slot + 32, descriptor, 2)
        p.run(start, stop=(0x9987,), limit=20000)
        p.trace = trace = CameraTrace(p)
        p.run(0x9987, stop=(0x9C54,), limit=45000)
        clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc])]
        pairs = trace.sweep(clocks)["Collisions"]["Pairs"]
        shots = [row["Before"]["Second"] for row in pairs if row["Before"]["Page"] == 0x10D8]
        return p, shots

    def test_late_reservations_use_new_axes_even_with_an_old_rotating_box(self):
        seen = set()
        for n in (2825, 2834, 3027, 3086, 3135, 3921, 3978, 3981, 4647, 4654, 4726, 4740, 4912):
            with self.subTest(sample=n):
                before = self.scene.sample(n-1)
                p, shots = self.scan(n)
                pairs = [(s["Descriptor"], s["Flags"], s["X"], s["Y"]) for s in shots]
                slots = [a for a in range(0x1318, 0x1518, 64) if p.byte(a) and not p.byte(a+1)]
                self.assertEqual(1 if n == 2825 else 2, len(slots))
                for slot in slots:
                    descriptor = word(before, slot+32)
                    seen.add(descriptor)
                    self.assertEqual(0, before[slot])
                    self.assertEqual(descriptor, p.word(slot+32))
                    key = descriptor, p.byte(slot+17), p.word(slot+5), p.word(slot+8)
                    self.assertIn(key, pairs)
                    pairs.remove(key)
        self.assertEqual({0xD14D, 0xD15F, 0xD173, 0xD17D, 0xD1F9}, seen)

    def test_a_rotor_contact_stops_the_scan_before_the_new_arcs(self):
        p, shots = self.scan(2972)
        self.assertEqual([0xD14D], [s["Descriptor"] for s in shots])
        for slot in (0x1418, 0x1458):
            self.assertEqual((4, 0, 0xD17D), (p.byte(slot+10), p.byte(slot+1), p.word(slot+32)))

    def test_only_the_descriptor_survives_the_new_position_and_facing(self):
        for n, slot, family, facing in ((4102, 0x1318, 3, 0x6B), (4111, 0x1398, 4, 0x2B),
                                        (4111, 0x13D8, 4, 0x6B), (4112, 0x1418, 4, 0x6B),
                                        (4112, 0x1458, 4, 0x2B)):
            before = self.scene.sample(n-1)
            self.assertEqual((0, 0xD17D), (before[slot], word(before, slot + 32)))
            for descriptor in (0xD17D, 0xD14D):
                with self.subTest(sample=n, slot=slot, descriptor=descriptor):
                    p, shots = self.scan(n, slot, descriptor)
                    self.assertEqual((1, 0, family), (p.byte(slot), p.byte(slot+1), p.byte(slot+10)))
                    second = shots[(slot - 0x1318) // 64]
                    self.assertEqual((descriptor, facing, p.word(slot+5), p.word(slot+8)),
                                     tuple(second[key] for key in ("Descriptor", "Flags", "X", "Y")))
                    self.assertNotEqual((word(before, slot+5), word(before, slot+8)),
                                        (second["X"], second["Y"]))

"""X2 USA stage 06, released ring origins and order through the final wall."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_bank07_snail_contact import BODY, drain, ready
from test_x2_bank07_snail_dive import multiply
from test_x2_bank07_snail_effects import SMALL
from test_x2_slidame_contact import Watch, fork


def center(cpu, slot):
    return cpu.word(slot + 5), cpu.word(slot + 8)


def advance(cpu, turn):
    cpu.d = 0
    cpu.p |= M | X
    cpu.put(0x09CC, turn)
    cpu.put(0x1F55, 8 if turn < 2 else 0)
    drain(cpu)
    for a in range(0xE8, 0xEE):
        cpu.put(a, 0)
    release = []

    def observe(pc):
        if pc == 0x07C038:
            release.append((cpu.x, center(cpu, BODY)))

    cpu.trace = Watch(observe)
    with multiply(cpu):
        # Observe the ordinary slot passes. The device's rendered
        # output is independent of these actor positions and queues.
        cpu.run(0x00CEAB, stop={0x00CF3C}, hooks={0x08E39B: lambda c: None}, limit=24000)
    cpu.trace = list(cpu.trace)
    return release


def order(cpu):
    copy = fork(cpu)
    copy.d = 0
    copy.p &= ~X
    slots = []
    copy.run(0x00D291, stop=(0x00D29D,), hooks={0x00D42A: lambda c: slots.append(c.x)})
    return tuple(slots)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SnailExhaust(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_rings_start_before_the_ceiling_and_wall_corrections(self):
        for right in (False, True):
            start = 5424 if right else 5584
            cpu = ready(self.image)
            cpu.put(BODY + 5, start, 2)
            cpu.put(BODY + 17, 0x69 if right else 0x29)
            cpu.put(BODY + 57, 64 if right else 0)
            cpu.put(0x09DD, 5608 if right else 5400, 2)
            cpu.put(0x09E0, 687, 2)
            cpu.put(0x09D6, 31, 2)
            clipped = []
            births = []
            for t in range(240):
                release = advance(cpu, t)
                if release:
                    [(slot, point)] = release
                    births.append(t)
                    self.assertEqual(center(cpu, slot), point)
                    self.assertEqual((cpu.byte(slot + 14), cpu.byte(slot + 18), cpu.byte(slot + 23) & 127),
                                     (0, 6, 42))
                    self.assertLess(cpu.trace.index(0x07C038), cpu.trace.index(0x07B696))
                    if point != center(cpu, BODY):
                        clipped.append((t, point, center(cpu, BODY)))
                if t in (32, 33, 34, 41, 64, 65, 78, 178, 179, 230, 231, 238, 239):
                    slots = order(cpu)
                    self.assertEqual(slots[0], BODY)
                    self.assertEqual(cpu.byte(BODY + 18), 2)
                    self.assertTrue(all(s >= SMALL and cpu.byte(s + 18) == 6 for s in slots[1:]))
                    if release:
                        self.assertNotIn(release[0][0], slots)
                    if t == 33:
                        self.assertEqual(slots, (BODY, SMALL))
                        self.assertEqual(center(cpu, SMALL), (5424 if right else 5583, 678))
                    if t == 231:
                        self.assertEqual(center(cpu, SMALL + 32), (5599 if right else 5408, 669))
                    if t == 239:
                        self.assertEqual(slots, (BODY,))
            self.assertEqual(births, list(range(32, 80, 2)) + list(range(178, 232, 2)))
            self.assertEqual(clipped, [
                (64, (start, 549), (start, 550)),
                *((t, (start, 546), (start, 550)) for t in range(66, 80, 2)),
                (230, (5601 if right else 5406, 670), (5597 if right else 5410, 670)),
            ])


if __name__ == "__main__":
    unittest.main()

"""X2 USA Mecha Arm weapon and submission probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import Probe
from test_x2_bank02_actors import enemy_visit, foreground, place, placements, point, SHOT


ANCHOR, CLAW, PUBLISHED = 0x0D18, 0x0D58, 0x7FCD67
PLACEMENTS = ((0, 44), (9, 41), (9, 51))


def admit(image, stage, index):
    """Isolate a placement, then run three enemy and small-object passes."""
    e = placements.decode_directory(image, placements.DIRECTORIES["X2"])[stage][2][index]
    p = foreground(image, stage)
    place(p, ANCHOR, e)
    for addr, value in ((0x1E5D, e.x - 128), (0x1E60, e.y - 60),
                        (0x09DD, e.x + 96), (0x09E0, e.y + 90), (0x09F8, 0xA153)):
        p.put(addr, value, 2)
    p.put(0x09FF, 16)
    for t in range(3):
        enemy_visit(p, t)
        p.run(0xD008, limit=5000)
    return p, e


def launch(base, event, dx, dy, *, control=None):
    """Tick three starts with a ready normal shot. Offset its center from the claw descriptor."""
    p = deepcopy(base)
    for addr in (0xE9, 0xEA, 0xA4, 0x09D3, 0x1F38):
        p.put(addr, 0)
    p.put(0x09CC, 3)
    # Pose two shoots 25 px right and 6 px up. The claw will be at (x, y+90).
    p.put(0x09DD, event.x + dx - 25, 2)
    p.put(0x09E0, event.y + dy + 92, 2)
    p.put(0x09E9, 64)
    p.put(0x0A0D, 1)
    for off, value in ((0, 1), (4, 128), (7, 64), (10, 0), (60, 2)):
        p.put(SHOT + off, value)
    p.put(PUBLISHED, 0xBEEF, 2)
    if control is not None:
        hp, subtype = control
        for off, value in ((0x28, 1), (0x27, hp), (0x0B, subtype), (0x11, 0x5F)):
            p.put(CLAW + off, value)
    p.run(0xCEAB, stop={0xCF10}, limit=16000)
    return p


def claw_buster_samples(image, points=((0, 0), (6, 9), (7, 9), (6, 10), (-6, -9), (-7, -9), (-6, -10))):
    """Return world geometry, reaction and publication for isolated stage 00 and 09 claws."""
    rows = {}
    for stage, index in PLACEMENTS:
        base, e = admit(image, stage, index)
        for dx, dy in points:
            p = launch(base, e, dx, dy)
            rows[stage, index, dx, dy] = dict(anchor=point(p, ANCHOR), claw=point(p, CLAW),
                                               player=point(p, 0x09D8), shot=point(p, SHOT),
                                               reflected=0x08DB7D in p.trace, mode=p.byte(SHOT + 1),
                                               gate=p.byte(SHOT + 0x30), hp=p.byte(CLAW + 39),
                                               output=p.word(PUBLISHED), commands=tuple(
                                                   p.byte(0x09A2 + i) for i in range(0, p.byte(0x09D3), 2)))
    return rows


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank07Mecha(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")


    def test_all_anchor_variants_force_the_same_row_and_inclusive_reflection_box(self):
        self.assertEqual((0, 252, 2, 5), tuple(read(self.image, 0x06C0E9, 4)))
        self.assertEqual((0, 0, 4, 4), tuple(read(self.image, 0x06B5DA, 4)))
        self.assertEqual(0xB2, int.from_bytes(read(self.image, 0x06F3A4, 2), "little"))
        self.assertEqual(bytes([0x80]) * 38, read(self.image, 0x06F456, 38))
        for stage, index in PLACEMENTS:
            p, e = admit(self.image, stage, index)
            self.assertEqual((3, 5, int(stage == 9)), (e.kind, e.selector, e.parameter))
            self.assertEqual((7, 0x1898, 0xC0E9, 0x7F, e.x),
                             (p.word(CLAW + 10), p.word(CLAW + 0x33), p.word(CLAW + 32),
                              p.word(CLAW + 39), p.word(PUBLISHED)))
            self.assertEqual((e.x, e.y + 20), point(p, CLAW))
        for key, sample in claw_buster_samples(self.image).items():
            with self.subTest(case=key):
                _, _, dx, dy = key
                x, y = sample["anchor"]
                self.assertEqual((x, y + 90), sample["claw"])
                self.assertEqual((x + dx - 25, y + dy + 92), sample["player"])
                self.assertEqual((x + dx, y + dy + 86), sample["shot"])
                hit = abs(dx) <= 6 and abs(dy) <= 9
                self.assertEqual((hit, 4 if hit else 2, int(hit), 127, x, (42,) if hit else ()),
                                 tuple(sample[k] for k in ("reflected", "mode", "gate", "hp", "output", "commands")))

    def test_substituted_numeric_row_distinguishes_survival_and_delayed_retirement(self):
        base, e = admit(self.image, 0, 44)
        for hp, subtype in ((10, 0), (10, 1), (4, 0), (3, 0), (2, 0)):
            with self.subTest(hp=hp, subtype=subtype):
                p = launch(base, e, 0, 0, control=(hp, subtype))
                self.assertIn(0x08DB02, p.trace)
                self.assertNotIn(0x08DB7D, p.trace)
                self.assertEqual(1, p.byte(CLAW))
                if hp > 3:
                    self.assertEqual((2, 0x51, 0x80 + hp - 3, 8, e.x),
                                     (p.word(CLAW + 1), p.byte(CLAW + 17), p.byte(CLAW + 39),
                                      p.word(SHOT + 1), p.word(PUBLISHED)))
                    self.assertEqual(span(p, 0x09A2, p.byte(0x09D3)),
                                     bytes([32, 12] if subtype else [32, 12, 42, 12]))
                    self.assertEqual((0x078D03 in p.trace), not subtype)
                    self.assertLess(p.trace.index(0x078CF9), p.trace.index(0x078D07))
                    self.assertIn(0x00D859, p.trace[p.trace.index(0x078D0B):])
                else:
                    self.assertEqual((4, 1, 0x5F, 0x80, 6, 0xBEEF, 0),
                                     (p.word(CLAW + 1), p.byte(CLAW + 59), p.byte(CLAW + 17),
                                      p.byte(CLAW + 39), p.word(SHOT + 1), p.word(PUBLISHED), p.byte(0x09D3)))
                    self.assertIn(0x078D15, p.trace)
                    self.assertNotIn(0x078D07, p.trace)

    def test_full_actor_pool_reuses_the_exhausted_scan_index_only_without_a_claw(self):
        # Deliberately saturated. Stop before any dispatch of the overwritten weapon.
        for free, existing in ((None, False), (None, True), (0x1098, False), (CLAW, False)):
            with self.subTest(free=free, existing=existing):
                p = Probe(self.image, db=6, d=ANCHOR)
                for slot in range(ANCHOR, SHOT, 64):
                    p.put(slot, int(slot != free))
                    p.put(slot + 10, 5 if slot == ANCHOR else 7 if slot == CLAW and existing else 1)
                for off in range(64):
                    p.put(SHOT + off, 0xA5)
                for off, value in ((5, 6344), (8, 856), (0x37, 0x1898)):
                    p.put(ANCHOR + off, value, 2)
                p.run(0x078B98)
                self.assertEqual(2, p.byte(0x7FCD63))
                self.assertEqual(not existing, 0xDAE5 in p.trace)
                if not existing:
                    dest = free or SHOT
                    self.assertEqual((1, 0, 7, (6344, 856), 0x1898),
                                     (p.word(dest), p.word(dest + 2), p.word(dest + 10),
                                      point(p, dest), p.word(dest + 0x33)))
                writes = [addr - 0x0610D8 for addr, _ in p.writes if 0x0610D8 <= addr < 0x061118]
                if free or existing:
                    self.assertFalse(writes)
                    self.assertEqual(bytes([0xA5]) * 64, span(p, SHOT, 64))
                else:
                    self.assertIn(0xDAFC, p.trace)
                    self.assertEqual([51, 52, 5, 6, 8, 9, 10, 11, 0, 17, 24, 29, 1, 2, 3], writes)
                    self.assertEqual(0xA5, p.byte(SHOT + 0x30))


if __name__ == "__main__":
    unittest.main()

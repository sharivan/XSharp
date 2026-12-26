"""X2 USA live compact window selection probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_placements as placements
from native_probe import M, X, Probe


OBJECT = 0x1D18
ACTOR = 0x0D18
PLAYER = 0x09D8


def context(image, stage, index, x=None, y=None):
    event = placements.decode_directory(image, placements.DIRECTORIES["X2"])[stage][2][index]
    p = Probe(image, db=6)
    p.run(0x00801A, stop={0x008047}, limit=4000)
    p.db = 6
    p.p |= X | M
    p.put(0x1FAD, stage)
    p.put(0x1E99, 2)
    p.put(0xC1, 0x13)
    x = event.x if x is None else x
    y = event.y if y is None else y
    for addr, value in ((0x09DD, x), (0x09E0, y), (0x1E5D, x - 128), (0x1E60, y - 112)):
        p.put(addr, value, 2)
    p.d = {3: ACTOR, 2: OBJECT, 0: 0x1518}[event.kind]
    p.put(p.d, 1)
    p.put(p.d + 10, event.selector | event.parameter << 8, 2)
    p.put(p.d + 5, event.x, 2)
    p.put(p.d + 8, event.y, 2)
    return p


def layer_visit(p):
    p.p |= X | M
    p.run(0x00CF3C, stop={0x00CF49})
    hold = 0x00E011 in p.trace
    p.run(0x00DEDC, limit=4000)
    return hold


def enemy_visit(p, d=ACTOR):
    p.p |= X | M
    p.d = d
    p.put(0x0040, 0)
    p.run(0x00D211, hooks={0x00849D: lambda cpu: None, 0x008457: lambda cpu: None}, limit=10000)


def giga_samples(p):
    """Admit a full meter, follow the action and read three actual NMI port writes.

    Input is a room probe. Count action visits from one. The player remains at the
    same screen position and effect slots, pose updates and fall entry are omitted.
    """
    p.d = PLAYER
    p.p |= M | X
    p.put(PLAYER + 51, 0x12)
    p.put(PLAYER + 89, 1)
    p.put(0x1FCA, 0xDC00, 2)
    p.put(0x1FD0, 4)
    p.run(0x08B711)
    if p.word(0x1FCA) != 0xC000 or p.byte(PLAYER + 135) & 32 == 0:
        raise AssertionError("Giga request was not accepted")
    p.run(0x08C520)
    if p.word(PLAYER + 2) != 0x58:
        raise AssertionError("Expected action $58 at phase zero")
    stops = (0x08A1C7, 0x08C61F, 0x08C65F, 0x08A0AE, 0x08A180)
    samples = []
    for visit in range(1, 138):
        phase = p.byte(PLAYER + 3)
        p.run(0x08962F, stop=stops, hooks={0x08C65A: lambda cpu: None}, limit=30000)
        if any((a & 65535) == 0xC5 and a >> 16 < 0x40 for a, _ in p.writes):
            p.p &= ~X
            p.d = 0
            p.run(0x7E2109, stop={0x7E2118})
            ports = [(addr & 65535, val) for addr, val in p.writes]
            if [a for a, v in ports] != [0x2123, 0x2124, 0x2125]:
                raise AssertionError(ports)
            samples.append((visit, phase, *(v for a, v in ports), p.byte(0x1F2A)))
            p.d = PLAYER
            p.p |= X
    return samples


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2CompactWindows(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_wire_sponge_hold_and_overdrive_exception_through_register_publication(self):
        for stage, index, x, y in ((2, 32, 2128, 640), (2, 33, 2703, 896),
                                   (7, 32, 1600, 4784), (7, 97, 6112, 384)):
            p = context(self.image, stage, index, x, y)
            for visit in range(1, 36):
                self.assertEqual(layer_visit(p), visit == 35)
                self.assertEqual(p.byte(0x1EAA), 12 if visit == 35 else 0)
                if visit in (17, 34):
                    self.assertEqual(p.byte(0x1F3A), 0)
            self.assertEqual((p.byte(0x1E99), p.byte(OBJECT + 2)), (12, 6))
            p.put(0xC5, 0x2211, 2)
            p.put(0xC8, 0x44)
            first, second = (3, 11) if stage == 2 else (51, 187)
            self.assertEqual(giga_samples(p), [
                (32, 26, first, first, 32, 1), (109, 8, second, second, 160, 1),
                (123, 14, first, first, 32, 1), (137, 16, 17, 34, 68, 0),
            ])
            self.assertEqual(p.byte(0x1EAA), 12)

    def test_wire_sponge_admission_edges_and_clearing_in_the_outer_band(self):
        for x, y, admitted in ((2127, 640, False), (2128, 1023, True),
                               (2703, 1023, True), (2704, 640, False), (2128, 1024, False)):
            p = context(self.image, 2, 32, x, y)
            for _ in range(35):
                layer_visit(p)
            self.assertEqual(p.byte(0x1EAA), 12 if admitted else 0)
            if x == 2127:
                self.assertEqual([s[2] for s in giga_samples(p)], [51, 187, 51, 0])
            if admitted:
                p.put(0x09DD, 2127, 2)
                p.run(0x00CF3C, stop={0x00CF49})
                self.assertIn(0x04DCD7, p.trace)
                self.assertEqual((p.byte(0x1EAA), p.byte(0x1E99)), (0, 2))

    def test_flame_stag_parent_gate_and_next_visit_release(self):
        for x in (655, 656):
            p = context(self.image, 4, 21, x, 2416)
            enemy_visit(p)
            if x == 655:
                self.assertEqual(p.byte(0x1EAA), 0)
                continue
            self.assertIn(0x07E0E6, p.trace)
            for _ in range(33):
                enemy_visit(p)
            p.put(0x09DD, 800, 2)
            enemy_visit(p)
            self.assertEqual((p.byte(ACTOR + 1), p.byte(0x1EAA)), (2, 10))
            p.put(0x1E5D, 672, 2)
            self.assertEqual([s[2] for s in giga_samples(p)], [3, 11, 3, 0])
            p.put(0x09DD, 1168, 2)
            enemy_visit(p)
            self.assertEqual((p.byte(ACTOR + 1), p.byte(0x1EAA)), (4, 10))
            enemy_visit(p)
            self.assertIn(0x07E1D5, p.trace)
            self.assertEqual((p.byte(0x1EAA), p.byte(0x1E99)), (0, 2))

    def test_bubble_crab_linked_shield_and_body_clear_in_both_rooms(self):
        for stage, index in ((3, 155), (12, 7)):
            p = context(self.image, stage, index)
            enemy_visit(p)
            enemy_visit(p)
            self.assertIn(0x07C183, p.trace)
            shield = p.word(ACTOR + 49)
            self.assertEqual((shield, p.word(shield + 10), p.word(shield + 51)), (0x0D58, 0x021E, ACTOR))
            enemy_visit(p, shield)
            self.assertIn(0x07CB25, p.trace)
            self.assertEqual(p.byte(0x1EAA), 10)
            for hp in (0x8F, 0x80):
                p.d = ACTOR
                p.p |= X | M
                p.put(ACTOR + 39, hp)
                p.run(0x07C310, stop={0x07C338, 0x07C360})
                self.assertEqual(0x07C34D in p.trace, hp == 0x80)
                self.assertEqual(p.byte(0x1EAA), 0 if hp == 0x80 else 10)

    def test_gator_scenery_sets_the_hold_but_still_uses_extended_windows(self):
        for index in (2, 55, 105, 137):
            p = context(self.image, 8, index)
            p.run(0x00CFF1)
            self.assertIn(0x03EA65, p.trace)
            self.assertEqual((p.byte(0x1E99), p.byte(0x1EAA)), (12, 12))
        self.assertEqual([s[2] for s in giga_samples(p)], [51, 187, 51, 0])

    def test_boss_writers_after_loading(self):
        for stage, index, writer in ((0, 72, 0x07938D), (10, 69, 0x03D138), (11, 104, 0x15F089)):
            p = context(self.image, stage, index)
            enemy_visit(p)
            enemy_visit(p)
            self.assertIn(writer, p.trace)
            self.assertEqual((p.byte(0x1EAA), p.byte(0x1E99)), (10, 10))


if __name__ == "__main__":
    unittest.main()

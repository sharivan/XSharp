"""R42–46 / B190–193. Stage 12 dispenser owns the shared door bit.

Run actual checkpoint scans. Supply a standing player at the exit and isolate
the dispenser and panel visits. Music and display queues are omitted.
"""
from copy import deepcopy
import os
import unittest

import annotated_routines as asm
from native_probe import Probe
from test_x3_camera_follow import PREVIOUS, SCROLL, put, words
from test_x3_player_actions import player
from test_x3_stage01_checkpoint import clear_outputs, load_stage


BODY = 0x0D18
ITEMS = range(0x1518, 0x1818, 0x30)
MACHINE = 0x39A2A8
PANEL = 0x01E037


def prepare(p):
    p.s = p.word(0x068067)
    for slot in (0x10, 0x20, 0x30, 0x60):
        p.put(0x36 + slot, p.word(0x068067 + slot // 8), 2)
    p.run(0x008016, stop=(0x008047,), limit=7500)
    p.put(0x1FB2, 1)
    p.put(0x1F18, 6)
    p.put(0xD2, 4)
    p.put(0xC1, 0x1313, 2)
    p.put(0x0A03, 4)


def scan(p, x):
    put(p, SCROLL, (x, 1024))
    put(p, PREVIOUS, (x - 1, 1024))
    p.d = 0
    p.run(0x00DE3A, limit=23000)


def visit(p, slot, entry):
    p.d = slot
    clear_outputs(p)
    p.run(entry, limit=22000)


def checkpoint(image, cp):
    base = load_stage(image, cp, stage=12)
    camera = words(base, SCROLL)
    p = player(image, stage=12, x=1262, y=1114, base=base)
    prepare(p)
    put(p, SCROLL, camera)
    return p


def exhaust(p):
    """A controlled weapon rectangle in column two consumes the life reserve."""
    for address, value in ((0x10D8, 0x0201), (0x10DD, 880), (0x10E0, 1151),
                           (0x10F2, 0x0600), (0x10F8, 0xB7FB)):
        p.put(address, value, 2)
    p.put(0x10E2, 2)
    p.put(0x10E9, 0x44)
    for t in range(42):
        p.put(0x09CB, t)
        p.put(0x09CC, t)
        p.put(0x1F38, 0)
        visit(p, BODY, MACHINE)
        yield t


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class DopplerGate(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.hub = checkpoint(cls.image, 1)

    def contact(self, p, accepted):
        door, = [a for a in ITEMS if p.byte(a) and p.word(a + 10) == 0x0707 and p.word(a + 5) == 1272]
        self.assertEqual((p.word(door + 8), p.word(door + 12)), (1111, 0xFA93))
        visit(p, door, PANEL)
        self.assertEqual((p.word(door), p.word(door + 32)), (0x0201, 0xD597))
        visit(p, door, PANEL)
        self.assertIn(0x01E0B3, p.trace)
        self.assertEqual(0x01E0E8 in p.trace, accepted)
        self.assertEqual((p.word(door), p.byte(0x0A7B)), (0x04FF, 0x98) if accepted else (0x0201, 0))

    def test_all_masks_preserve_other_bits_and_only_the_latch_is_tested(self):
        p = Probe(self.image, db=6, d=BODY)
        for old in (0, 1, 0xFE, 0xFF):
            for mask in range(256):
                p.put(0x1F5F, old)
                p.put(0x1FDA, mask)
                p.run(0x39A2D0, stop=(0x39A2E3,))
                self.assertEqual(p.byte(0x1F5F), (old & 254) | int(mask != 255))
                self.assertIn(0x39A2D9 if mask == 255 else 0x39A2E0, p.trace)
                p.put(0x1FDA, mask ^ 255)
                p.run(0x01E0AE, stop=(0x01E0B5, 0x01E0F0))
                self.assertEqual(p.pc, 0x01E0B5 if mask == 255 else 0x01E0F0)

    def test_checkpoint_one_samples_once_and_checkpoint_two_does_not_have_the_machine(self):
        self.assertEqual(words(self.hub, SCROLL), (752, 1024))
        self.assertEqual(words(self.hub, (BODY, BODY + 10, BODY + 5, BODY + 8, BODY + 12)),
                         (1, 0x65, 800, 1240, 0xFA61))
        for first, last in ((127, 127), (255, 255), (127, 255), (255, 127)):
            p = deepcopy(self.hub)
            p.put(0x1F5F, 0x80)
            p.put(0x1FDA, first)
            visit(p, BODY, MACHINE)
            self.assertEqual(words(p, (BODY, BODY + 5, BODY + 8)), (0x0201, 880, 1151))
            self.assertEqual(p.byte(0x1F5F), 0x80 | int(first != 255))
            p.put(0x1FDA, last)
            visit(p, BODY, MACHINE)
            self.assertNotIn(0x39A2D0, p.trace)
            scan(p, 992)
            self.contact(p, first == 255)
            self.assertEqual(p.byte(0x1FDA), last)
        p = checkpoint(self.image, 2)
        self.assertEqual((words(p, SCROLL), p.byte(BODY)), ((1280, 1024), 0))
        p.put(0x1F5F, 0x80)
        p.put(0x1FDA, 127)
        put(p, SCROLL, (1200, 1024))
        self.contact(p, True)

    def test_removing_the_dispenser_does_not_reopen_the_exit(self):
        p = deepcopy(self.hub)
        p.put(0x1F5F, 0x80)
        p.put(0x1FDA, 127)
        visit(p, BODY, MACHINE)
        for t in exhaust(p):
            self.assertEqual((p.byte(0x1F5F), p.byte(0x1FDA)), (0x81, 127))
            if t == 0:
                self.assertTrue({0x04CB74, 0x39A3D4, 0x39A539} <= set(p.trace))
                self.assertEqual((p.byte(0x1F2F), p.byte(BODY + 0x37)), (2, 0))
            if t < 41:
                self.assertEqual((p.word(BODY), p.byte(BODY + 0x34)), (0x0201 if t < 40 else 0x0401, 40 - t))
            else:
                self.assertIn(0x02D928, p.trace)
                self.assertEqual(p.word(BODY), 0)
        self.assertEqual(p.word(0x1548 + 10), 4)
        scan(p, 992)
        self.contact(p, False)


if __name__ == "__main__":
    unittest.main()

"""X3 USA pad handoff and unplaced small-effect actions.

The X3 pad is run through the existing transfer harness. Nothing injects
an overlay into that route. Direct $01:ECCC, the action and marker edits,
and the X2 offset controls below are artificial service entries.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe, Z
from test_x3_gauntlet import ITEM, pad_step, pads, prepare_pad
from test_x3_boss_defeat import player_visit


FX, SOURCE = 0x1818, 0x0D18


def request(image):
    """Invoke the preserved issuer directly, outside pad execution."""
    p = Probe(image, db=6, d=ITEM)
    for addr, value in ((0x09DD, 664), (0x09E0, 1298), (0x1E5D, 536), (0x1E60, 1170),
                        (FX + 5, 681), (FX + 8, 1283)):
        p.put(addr, value, 2)
    p.put(FX + 4, 0x56)
    p.put(FX + 7, 0x78)
    p.run(0x01ECCC)
    return p


def scan(p, defer=False):
    p.d = 0
    p.put(0x1F29, int(defer))
    p.put(0xE9, 0)
    p.run(0x00DA16, stop={0x00DA30}, limit=4000)


def position(p):
    return tuple((p.word(FX + i + 1) << 8) | p.byte(FX + i) for i in (4, 7))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class SmallEffectSteps(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def active(self, motion, marker=0):
        """Replace the post-init action, marker and duration in a fresh slot."""
        p = request(self.image)
        scan(p)
        p.d = FX
        p.put(FX + 2, motion)
        p.put(FX + 15, marker)
        p.put(FX + 19, 9)
        p.put(FX + 12, SOURCE, 2)
        return p

    def test_stage_12_pads_return_at_the_hide_and_never_call_the_issuer(self):
        for event in pads(self.image).values():
            p = prepare_pad(Probe(self.image, db=6), event)
            for t in range(51):
                pad_step(p, t)
                self.assertTrue({0x01ECCC, 0x02D859}.isdisjoint(p.trace))
                if t == 26:
                    order = [0x01EC7A, 0x01EC80, 0x01EC82, 0x01EC86, 0x01EC89, 0x01EC8C]
                    self.assertEqual([pc for pc in p.trace if pc in order], order)
                    self.assertEqual((p.byte(0x09E6), p.byte(0x0A7B), p.byte(ITEM + 16)), (0, 0x9C, 24))
                if p.byte(0x0A7B):
                    player_visit(p)
                    self.assertNotIn(0x01ECCC, p.trace)
                    if 0x02D859 in p.trace:
                        # In this supplied floor fixture a player material
                        # check can reserve $10/$14. It is a different issuer.
                        self.assertIn(0x04B295, p.trace)
                        self.assertEqual((p.word(FX + 10), p.byte(FX + 2)), (0x1410, 0))
            self.assertEqual(p.byte(0x1F36), 128)
            self.assertTrue(all(p.byte(d + 2) != 26 for d in range(FX, 0x1D18, 32)))
        # No literal $ECCC anywhere in bank 01, including JSR, JMP and
        # plain word entries. Relative and computed transfers remain open.
        self.assertNotIn(b"\xcc\xec", asm.read(self.image, 0x018000, 0x8000))

    def test_direct_issuer_empty_final_and_full_word_slots(self):
        for free in (0, 39, 40):
            p = Probe(self.image, db=6, d=ITEM)
            for slot in range(FX, FX + free * 32, 32):
                p.put(slot + 1, 1)
            addr = FX + free * 32
            for offset in (3, 11, 15, 17, 18):
                p.put(addr + offset, 0x55)
            p.run(0x01ECCC)
            self.assertEqual((p.d, p.db, p.m, p.ix, p.x, p.s), (ITEM, 6, 8, 8, addr & 255, 0x1FF))
            self.assertEqual(p.trace.count(0x02D85E), min(40, free + 1))
            self.assertEqual((0x01ECD2 in p.trace, bool(p.p & Z)), (free < 40, False))
            self.assertEqual((p.word(addr), p.word(addr + 2), p.word(addr + 10), p.byte(addr + 17)),
                             (1, 0x551A, 0x2C10, 0x30) if free < 40 else (0, 0x5500, 0x5500, 0x55))
            self.assertEqual((p.byte(addr + 15), p.byte(addr + 18)), (0x55, 0x55))
            self.assertTrue(all(p.word(slot) == 0x100 for slot in range(FX, addr, 32)))

    def test_preserved_request_is_terminal_before_the_first_player_copy(self):
        for defer in (False, True):
            p = request(self.image)
            before = position(p)
            p.put(0x7F828F, 0x51)
            p.put(0x7F838F, 0xD2)
            if defer:
                scan(p, defer=True)
                self.assertNotIn(0x02F263, p.trace)
                self.assertEqual((p.word(FX), p.word(FX + 10)), (1, 0x2C10))
            scan(p)
            self.assertEqual((p.word(FX), p.word(FX + 2), p.word(FX + 10)), (0x101, 26, 16))
            self.assertEqual((p.byte(FX + 17), p.byte(FX + 24)), (0x32, 0x51))
            self.assertEqual((p.byte(FX + 22), p.word(FX + 20), p.byte(FX + 19), p.byte(FX + 15)),
                             (0x82, 0xA11F, 255, 0x80))
            self.assertIn(0x04B967, p.trace)
            self.assertNotIn(0x02F3F6, p.trace)
            scan(p)
            path = [0x02F263, 0x02F2A9, 0x02F3F6, 0x02F3FA, 0x02D928]
            self.assertEqual([pc for pc in p.trace if pc in path], path)
            self.assertTrue({0x02F400, 0x04B94A, 0x02D636}.isdisjoint(p.trace))
            self.assertEqual((p.word(FX), p.word(FX + 2), p.word(FX + 14), p.byte(0xE9)), (0, 0, 0, 0))
            self.assertEqual((p.byte(FX + 19), position(p)), (255, before))

    def test_nonterminal_player_copy_requires_intervention(self):
        for marker in (0, 127, 128, 255):
            p = self.active(26, marker)
            p.put(0x09DC, 0xAA)
            p.put(0x09DF, 0xBB)
            p.run(0x02F263)
            self.assertEqual((p.d, p.db, p.m, p.ix), (FX, 6, 8, 8))
            x, y = (681, 1283) if marker & 128 else (664, 1298)
            self.assertEqual(position(p), (x * 256 + 0x56, y * 256 + 0x78))
            if marker & 128:
                self.assertEqual((p.byte(0xE9), p.byte(FX + 19)), (0, 9))
                self.assertIn(0x02D928, p.trace)
            else:
                self.assertEqual((p.byte(0xE9), p.word(0x0740), p.byte(FX + 19)), (1, FX, 8))
                path = [0x02F400, 0x02F405, 0x04B94A, 0x02D636]
                self.assertEqual([pc for pc in p.trace if pc in path], path)

    def test_hold_and_unconditional_advance_have_distinct_submission_margins(self):
        for motion, entry, bounds in ((2, 0x02F2DE, (-32, 288, -32, 256)), (4, 0x02F2EA, (-32, 288, -32, 256)),
                                      (6, 0x02F2F2, (-96, 352, -80, 304))):
            for marker in (127, 128):
                base = self.active(motion, marker)
                lo, hi, top, bottom = bounds
                for x, y in ((lo-1, 0), (lo, 0), (hi-1, 0), (hi, 0),
                             (0, top-1), (0, top), (0, bottom-1), (0, bottom)):
                    p = deepcopy(base)
                    p.put(FX + 5, 536 + x, 2)
                    p.put(FX + 8, 1170 + y, 2)
                    p.run(0x02F263)
                    move = motion == 4 or marker < 128
                    inside = lo <= x < hi and top <= y < bottom
                    self.assertIn(entry, p.trace)
                    self.assertEqual((0x04B94A in p.trace, 0x02D611 in p.trace), (move, motion == 6))
                    self.assertEqual((p.word(FX), p.byte(FX + 19)), (0x101, 9 - int(move)))
                    self.assertEqual((p.byte(FX + 14), p.byte(0xE9)), (129, 1) if inside else (0, 0))

    def test_acceleration_checks_old_coordinates_but_submits_the_integrated_position(self):
        base = self.active(10, 128)
        for x, y, vx, up in ((-65, 0, 0, 0), (-64, 0, 0x2180, 0), (319, 0, 0xE000, 0),
                              (320, 0, 0, 0), (0, -65, 0, 0), (0, -64, 0, 0xE000),
                              (0, 287, 0, 0x2020), (0, 288, 0, 0), (0, 0, 0x8000, 0x8000),
                              (288, 256, 0xFF00, 0x0100), (0, 0, 0, 0)):
            p = deepcopy(base)
            p.put(0x1E5D, 0, 2)
            p.put(0x1E60, 0, 2)
            sx, sy = x * 256 + 0x56, y * 256 + 0x78
            p.put(FX + 4, sx & 0xFFFFFF, 3)
            p.put(FX + 7, sy & 0xFFFFFF, 3)
            p.put(FX + 26, vx, 2)
            p.put(FX + 28, up, 2)
            p.put(FX + 30, 0x4C20, 2)
            p.run(0x02F263)
            keep = -64 <= x < 320 and -64 <= y < 288
            path = [0x02F31A, 0x02D58A] + ([0x04B94A, 0x02D6F8, 0x02D636] if keep else [0x02D928])
            self.assertEqual([pc for pc in p.trace if pc in path], path)
            if keep:
                vx, up = (vx - 0x4C) & 65535, (up - 0x20) & 65535
                sx += (vx ^ 32768) - 32768
                sy -= (up ^ 32768) - 32768
            self.assertEqual((p.word(FX + 26), p.word(FX + 28), p.byte(FX + 19)), (vx, up, 9 - int(keep)))
            self.assertEqual(position(p), (sx & 0xFFFFFF, sy & 0xFFFFFF))
            visible = keep and -32 <= sx // 256 < 288 and -32 <= sy // 256 < 256
            self.assertEqual((p.word(FX), p.byte(FX + 14)), (257 * int(keep), 129 * int(visible)))

    def test_replacement_selector_zero_after_mask_and_optional_submission(self):
        for request_byte in (0, 0x80):
            for enabled in (0, 1, 128):
                p = self.active(12, 127)
                p.put(FX + 3, enabled)
                p.put(FX + 11, request_byte)
                p.run(0x02F263)
                self.assertEqual((p.byte(FX + 11), p.byte(FX + 3)), (0, enabled))
                self.assertEqual((p.byte(FX + 19), p.byte(FX + 15)),
                                 (255, 128) if request_byte else (8, 127))
                self.assertEqual((0x04B967 in p.trace, 0x04B94A in p.trace),
                                 (bool(request_byte), not request_byte))
                self.assertEqual((0x02D636 in p.trace, p.byte(0xE9)), (bool(enabled), int(bool(enabled))))

    def test_countdown_releases_on_the_transition_to_zero(self):
        for delay in (0, 1, 2, 255):
            p = self.active(14, 128)
            p.put(FX + 31, delay)
            p.run(0x02F263)
            self.assertEqual(p.byte(FX + 31), (delay - 1) & 255)
            self.assertEqual((p.word(FX), p.byte(FX + 19), p.byte(0xE9)),
                             (0, 9, 0) if delay == 1 else (257, 8, 1))

    def test_linked_delta_wraps_before_the_marker_test_and_absolute_copy_uses_another_gate(self):
        for motion in (20, 22):
            for marker in (127, 128):
                for kill in (0, 1):
                    p = self.active(motion, marker)
                    p.put(FX + 3, kill)
                    # Deliberately inactive source with a delta crossing $FFFF.
                    for off, value in ((5, 1), (8, 65532), (34, 65534), (36, 2)):
                        p.put(SOURCE + off, value, 2)
                    p.run(0x02F263)
                    if motion == 20:
                        x, y = 684, 1277
                        release = marker >= 128
                        route = [0x02D636, 0x04B94A]
                    else:
                        x, y = (681, 1283) if kill else (1, 65532)
                        release = bool(kill)
                        route = [0x04B94A, 0x02D636]
                    self.assertEqual(position(p), (x * 256 + 0x56, y * 256 + 0x78))
                    self.assertEqual([pc for pc in p.trace if pc in (*route, 0x02D928)],
                                     [0x02D928] if release else route)
                    self.assertEqual((p.word(FX), p.byte(FX + 19)), (0, 9) if release else (257, 8))
                    self.assertEqual(p.word(SOURCE), 0)

    def test_terminal_linked_decrement_uses_one_byte_even_on_underflow(self):
        for marker in (0, 128, 255):
            for count in (0, 1, 255):
                p = self.active(24, marker)
                p.put(SOURCE + 53, 0x41)
                p.put(SOURCE + 54, count)
                p.put(SOURCE + 55, 0x42)
                p.run(0x02F263)
                self.assertEqual((p.byte(SOURCE + 53), p.byte(SOURCE + 54), p.byte(SOURCE + 55)),
                                 (0x41, (count - int(marker >= 128)) & 255, 0x42))
                self.assertEqual((p.word(FX), p.byte(FX + 19)), (0, 9) if marker else (257, 8))
                self.assertEqual((p.d, p.db, p.m, p.ix), (FX, 6, 8, 8))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_x2_issuer_has_a_pad_call_and_two_action_offsets_have_distinct_contracts(self):
        # The placed X2 route is covered independently by test_x2_late_effects.
        other = asm.load_game("X2")
        self.assertEqual(asm.read(other, 0x2AF0AB, 3), b"\x20\xe4\xf0")
        self.assertEqual(asm.read(other, 0x2AF0E8, 28), asm.read(self.image, 0x01ECD0, 28))
        for image, start in ((self.image, 0x02F263), (other, 0x03EAC3)):
            x3 = start == 0x02F263
            for motion in (10, 24):
                p = Probe(image, d=FX, db=6)
                p.put(FX, 257, 2)
                p.put(FX + 2, motion)
                p.put(FX + 12, SOURCE, 2)
                p.put(FX + 15, 0x80)
                p.put(FX + 19, 9)
                p.put(SOURCE + 53, 0x0403, 2)
                p.run(start)
                if motion == 24:
                    self.assertEqual((p.word(SOURCE + 53), p.word(FX)), (0x0303 if x3 else 0x0402, 0))
                else:
                    self.assertEqual((p.word(FX), p.byte(FX + 19)), (257, 8) if x3 else (0, 9))


if __name__ == "__main__":
    unittest.main()

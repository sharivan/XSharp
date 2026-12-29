"""Stage $0C dispenser. Run the original enemy and item entries with controlled weapon records."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_placements import decode_directory, DIRECTORIES
from native_probe import Probe
from test_x3_bank01_pickups import foreground, place
from test_x3_doppler_terrain import SLOT, step, maps


DISPENSER = 0x39A2A8
SHOT = 0x10D8
ITEM = 0x1518
EFFECT = 0x1818
BROKEN = [0x1E6, 0x1F6, 0x1E8, 0x1F8, 0x1E7, 0x1F7, 0x1E9, 0x1F9]


def shoot(p, column):
    # A new weapon cannot inherit the previous hit response in +30..34.
    for i in range(64):
        p.put(SHOT+i, 0)
    for a, value in ((0, 0x0201), (5, p.word(SLOT+5)), (8, p.word(SLOT+8)), (26, 0x600), (32, 0xB7FB)):
        p.put(SHOT+a, value, 2)
    p.put(SHOT+10, column)
    p.put(0x1F2F, 0xFE)
    step(p, DISPENSER)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class WeaponDispenserTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X3")
        stage = foreground(image, 12, 12)
        entries = decode_directory(image, DIRECTORIES["X3"])[12][2]
        cls.marker, = [e for e in entries if e.kind == 3 and e.selector == 0x65]
        cls.doors = [e for e in entries if e.kind == 0 and e.selector == 7]
        stage.put(SLOT, 1)
        stage.put(SLOT+10, 0x65, 2)
        for a, value in ((SLOT+5, cls.marker.x), (SLOT+8, cls.marker.y), (0x1E5D, 752), (0x1E60, 1039),
                         (0x09DD, 920), (0x09E0, 1170)):
            stage.put(a, value, 2)
        stage.put(0x1FAE, 12)
        stage.put(0x09CB, 1)
        stage.put(0x09CC, 1)
        cls.stage = stage

    def prepare(self):
        p = deepcopy(self.stage)
        step(p, DISPENSER)
        return p

    def test_placement_coordinates_and_all_eight_completion_bits(self):
        e = self.marker
        self.assertEqual((19, 800, 1240, 0), (e.index, e.x, e.y, e.parameter))
        for mask in [0, 255] + [255 ^ (1 << bit) for bit in range(8)]:
            p = deepcopy(self.stage)
            p.put(0x1FDA, mask)
            p.put(0x1F5F, 0xF2 | int(mask == 255))
            p.put(SLOT+4, 0x47)
            p.put(SLOT+7, 0x85)
            step(p, DISPENSER)
            self.assertEqual(0xF2 | int(mask != 255), p.byte(0x1F5F))
            self.assertEqual((0x47, 880, 0x85, 1151), (p.byte(SLOT+4), p.word(SLOT+5),
                                                      p.byte(SLOT+7), p.word(SLOT+8)))
            self.assertEqual((2, 6, 64, 2, 1, 8, 2, 0), tuple(p.byte(SLOT+i) for i in (1, 18, 39, 40, 53, 54, 55, 56)))

    def test_hub_bit_gates_the_standard_panels_before_any_player_request(self):
        self.assertEqual([(12, 7), (29, 7), (54, 0x87)], [(d.index, d.parameter) for d in self.doors])
        for door in self.doors:
            # Every mask at the hub exit. Check the same latch at the entrance
            # and the final door separately, without claiming the hub owns it there.
            for mask in range(256) if door.index == 29 else (0, 255):
                with self.subTest(door=door.index, mask=mask):
                    p = Probe(self.stage.image, db=6, d=SLOT)
                    p.put(0x1FAE, 12)
                    p.put(0x1FDA, mask)
                    p.put(0x1F5F, 0xF2 | int(mask == 255))
                    for offset, value in ((0, 1), (5, self.marker.x), (8, self.marker.y), (10, self.marker.selector)):
                        p.put(SLOT + offset, value, 2)
                    # Stop just after the bit write. No map or weapon scan is needed.
                    p.run(DISPENSER, stop=(0x39A2E3,))
                    self.assertEqual(0xF2 | int(mask != 255), p.byte(0x1F5F))
                    # Contact uses the stored bit, even if the mask has since changed.
                    p.put(0x1FDA, mask ^ 0xFF)
                    place(p, door)
                    p.d = ITEM
                    p.run(0x01E037, limit=5000)
                    for addr, value in ((0x09F8, 0xB404), (0x09DA, 0x0208), (0x09DD, door.x - 8),
                                        (0x09E0, door.y - 3), (0x09F2, 376)):
                        p.put(addr, value, 2)
                    p.run(0x01E037, limit=5000)
                    self.assertIn(0x01E0AE, p.trace)
                    self.assertEqual(mask == 255, 0x04CC5C in p.trace)
                    self.assertEqual((0x04FF, 0x98, 1) if mask == 255 else (0x0201, 0, 0),
                                     (p.word(ITEM), p.byte(0x0A7B), p.byte(0x1F2A)))

    def test_release_leaves_the_hub_latch_untouched(self):
        for mask in (0xFE, 0xFF):
            p = deepcopy(self.stage)
            p.put(0x1FDA, mask)
            p.put(0x1F5F, 0xF2 | int(mask == 0xFF))
            step(p, DISPENSER)
            shoot(p, 2)
            p.put(SHOT, 0, 2)
            for _ in range(41):
                step(p, DISPENSER)
            self.assertEqual(0, p.byte(SLOT))
            self.assertEqual(0xF2 | int(mask != 0xFF), p.byte(0x1F5F))

    def test_damage_columns_reserves_and_rng_boundaries(self):
        base = self.prepare()
        for column in range(38):
            for nibble in (0, 2, 3, 7, 8, 11, 12, 15) if column in (0, 1, 6, 10, 3) else (0,):
                with self.subTest(column=column, nibble=nibble):
                    p = deepcopy(base)
                    p.put(0x09D6, nibble, 2)
                    shoot(p, column)
                    if column in (12, 21):
                        self.assertEqual((0xFE, 1, 0), (p.byte(0x1F2F), p.byte(SLOT+53), p.byte(ITEM)))
                        self.assertNotIn(0x04BE35, p.trace)
                        continue
                    self.assertEqual((column, 120, 1), (p.byte(0x1F2F), p.byte(SLOT+53), p.byte(SLOT+56)))
                    if column in (0, 1, 6, 10):
                        expected = ((1, 1, 7, 2) if nibble < 3 else (2, 2, 7, 2) if nibble < 8 else
                                    (1, 0, 8, 1) if nibble < 12 else (2, 0, 8, 1))
                    elif column in (2, 4, 5):
                        expected = (4, 0, 8, 0)
                    else:
                        expected = (2 if nibble < 12 else 1, 0, 8, 1)
                    self.assertEqual(expected, (p.byte(ITEM+10), p.byte(ITEM+11), p.byte(SLOT+54), p.byte(SLOT+55)))
                    self.assertEqual(int(expected[0] != 4), p.trace.count(0x04BE35))
                    self.assertEqual(BROKEN if not expected[-1] else [], maps(p))

    def test_full_pool_has_no_refund_and_does_not_write_an_item(self):
        for column, hits in ((2, 1), (3, 2), (0, 8)):
            p = self.prepare()
            for i in range(16):
                p.put(ITEM+i*48, 0x0201, 2)
            p.put(0x09D6, 0, 2)
            for hit in range(hits):
                if hit:
                    for t in range(1, 120):
                        shoot(p, 0)
                        self.assertEqual((120-t, 2), (p.byte(SLOT+53), p.byte(SLOT+40)))
                        self.assertNotIn(0x02D83F, p.trace)
                shoot(p, column)
                self.assertIn(0x02D83F, p.trace)
                self.assertFalse(any(ITEM <= (a & 65535) < EFFECT for a, _ in p.writes))
                self.assertEqual(BROKEN if hit+1 == hits else [], maps(p))
            self.assertEqual((2, 40), (p.byte(SLOT+2), p.byte(SLOT+52)))
            for t in range(1, 41):
                step(p, DISPENSER)
                self.assertNotIn(0x04CB74, p.trace)
                self.assertEqual(40-t, p.byte(SLOT+52))
            self.assertEqual(4, p.byte(SLOT+1))
            step(p, DISPENSER)
            self.assertEqual(0, p.byte(SLOT))

    def test_motion_setup_replaces_launch_and_preserves_the_sign_for_life(self):
        for column, retained in ((2, 0), (2, 0x80), (0, 0x80), (3, 0x80)):
            p = self.prepare()
            p.put(ITEM+11, retained)
            p.put(ITEM+7, 0xC4)
            shoot(p, column)
            self.assertEqual((880, 1119, 0xC4, 0x80, 0xFF00, 0x40),
                             (p.word(ITEM+5), p.word(ITEM+8), p.byte(ITEM+7), p.word(ITEM+26),
                              p.word(ITEM+28), p.byte(ITEM+30)))
            step(p, 0x00DAF0, ITEM)
            self.assertEqual((0x80, 0xFF00), (p.word(ITEM+26), p.word(ITEM+28)))
            step(p, 0x00DAF0, ITEM)
            self.assertEqual((0, 0 if column == 2 and retained else 0x2F5, 0x37),
                             (p.word(ITEM+26), p.word(ITEM+28), p.word(ITEM+30)))

    def test_direction_includes_the_high_half_of_the_slope_accumulator(self):
        base = self.prepare()
        for dx, dy, right in ((0, 0, True), (0, -1, True), (0, 1, False), (1, 0, True), (-1, 0, False),
                              (1, 7, True), (1, 8, False), (-1, -7, False), (-1, -8, True),
                              (255, 1, True), (256, 1, False), (120, 220, False)):
            p = deepcopy(base)
            p.put(0x09DD, 880+dx, 2)
            p.put(0x09E0, 1151+dy, 2)
            shoot(p, 0)
            self.assertEqual(0x80 if right else 0xFF80, p.word(ITEM+26), (dx, dy))

    def test_moving_smoke_and_bursts_use_separate_clocks_and_allocation_rules(self):
        base = self.prepare()
        shoot(base, 2)
        for full in (False, True):
            for logic in (7, 8):
                for task in (3, 4, 8):
                    p = deepcopy(base)
                    for i in range(40):
                        p.put(EFFECT+32*i, int(full), 2)
                    p.put(0x09CB, task)
                    p.put(0x09CC, logic)
                    step(p, DISPENSER)
                    smoke = int(logic == 8)
                    bursts = int(task >= 4) + int(task == 8)
                    self.assertEqual(smoke+bursts, p.trace.count(0x02D859))
                    self.assertEqual(2*smoke*int(not full)+bursts, p.trace.count(0x04BE35))
                    if not full:
                        kinds = [p.word(EFFECT+32*i+10) for i in range(smoke+bursts)]
                        self.assertEqual([0x8009]*smoke + [0x0502]*bursts, kinds)

    def test_stun_owns_the_whole_visit_and_pauses_both_countdowns(self):
        for column, count in ((4, 69), (14, 17), (23, 17)):
            p = self.prepare()
            shoot(p, column)
            p.put(SHOT, 0, 2)
            self.assertEqual((10, count-1), (p.byte(SLOT+1), p.byte(SLOT+48)))
            for visit in range(1, count+1):
                step(p, DISPENSER)
                self.assertEqual(2 if visit == count else 10, p.byte(SLOT+1))
                self.assertEqual((40 if column == 4 else 0, 120), (p.byte(SLOT+52), p.byte(SLOT+53)))
            step(p, DISPENSER)
            self.assertEqual((39, 120) if column == 4 else (0, 119), (p.byte(SLOT+52), p.byte(SLOT+53)))

    def test_restricted_receiver_reacts_but_cannot_debit_or_dispense(self):
        base = self.prepare()
        shoot(base, 0)
        for column, response, mode in ((0, 8, 2), (4, 4, 2), (12, 2, 2), (14, 8, 10)):
            p = deepcopy(base)
            shoot(p, column)
            self.assertNotIn(0x02D83F, p.trace)
            # Bit 7 is a contact latch, independent of remaining HP.
            self.assertEqual(response == 8, bool(p.byte(SLOT+39) & 128))
            self.assertEqual(61, p.byte(SLOT+39) & 127)
            self.assertEqual((mode, 119, 7, 2), tuple(p.byte(SLOT+i) for i in (1, 53, 54, 55)))
            self.assertEqual(response, p.byte(SHOT+1))

    def test_depleting_health_is_not_the_reserve_or_destruction_transition(self):
        p = self.prepare()
        shoot(p, 37)
        self.assertEqual((1, 2, 0, 0x80, 8, 1), tuple(p.byte(SLOT+i) for i in (0, 1, 2, 39, 54, 55)))
        self.assertEqual(1, p.byte(ITEM))
        for _ in range(120):
            shoot(p, 0)
            self.assertNotIn(0x02D83F, p.trace)
        self.assertEqual((1, 2, 0, 0, 8, 1), tuple(p.byte(SLOT+i) for i in (0, 1, 2, 39, 54, 55)))

    def test_offscreen_receiver_cannot_dispense(self):
        p = self.prepare()
        p.put(0x1E5D, 0, 2)
        shoot(p, 0)
        self.assertNotIn(0x02D83F, p.trace)
        self.assertEqual((64, 8, 2), (p.byte(SLOT+39), p.byte(SLOT+54), p.byte(SLOT+55)))

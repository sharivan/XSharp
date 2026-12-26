"""X3 USA Heart Tank movement, full-HP reserve stores and the bypassed door transfer."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
import native_layouts as layouts
import native_placements as placements
from native_probe import C, N, V, Z, Probe
from test_x3_bank01_pickups import ITEM, admit_column, foreground, item_pass, place, visit


HEART_CASES = {"heart-partial": (8, 16), "heart-full": (16, 16), "heart-last": (30, 30),
               "heart-odd": (8, 31), "heart-capped": (8, 32)}
ATTRS = tuple(range(0x06601B, 0x066002, -4))


def resting_item(image, stage, index):
    events = placements.decode_directory(image, placements.DIRECTORIES["X3"])[stage][2]
    p = foreground(image, stage, stage)
    p.run(0x00DD75, limit=50000)
    admit_column(p, events[index])
    for _ in range(14):
        item_pass(p)
    marker = 0xFA02 + 5 * index
    if ((p.word(ITEM), p.word(ITEM + 2), p.word(ITEM + 12), p.byte(0x7E0000 | marker)) !=
            (0x0201, 0x0104, marker, 1)):
        raise ValueError("Expected an admitted, resting first item and its placement flag")
    return p


def stand(p, hp, capacity):
    p.put(0x09DD, p.word(ITEM + 5), 2)
    p.put(0x09E0, p.word(ITEM + 8), 2)
    p.put(0x09F8, 0xB404, 2)
    p.put(0x09FF, hp)
    p.put(0x1FD2, capacity)
    p.put(0x09D3, 0)


def heart_visit(p):
    item_pass(p)
    # The probe does not emulate CX4. Carry only the seven observed attribute
    # stores forward as readback values, leaving the chip idle between visits.
    stores = [(a, v) for a, v in p.writes if a in ATTRS]
    for a, v in stores:
        p.put(a, v)
    return stores


def heart_runs(image):
    """Return (visit, HP, capacity, area hold $1F28) after each item pass.

    Stage 01 #86 admitted by a camera crossing, 14 passes without a player.
    Supply a standing player at its resting center on visit zero. The odd
    capacity and already capped cases are descriptor controls. HP is low 7 bits.
    No frame clock, player update, device consumer or interrupt is inserted.
    """
    base = resting_item(image, 1, 86)
    for a in ATTRS:
        base.put(a, 0x34)
    result = {}
    for name, (hp, capacity) in HEART_CASES.items():
        p = deepcopy(base)
        stand(p, hp, capacity)
        rows = []
        for t in range(92):
            heart_visit(p)
            rows.append((t, p.byte(0x09FF) & 127, p.byte(0x1FD2), p.byte(0x1F28)))
        result[name] = rows
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class LifeSuccessorTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")
        cls.events = placements.decode_directory(cls.image, placements.DIRECTORIES["X3"])

    def test_all_eight_hearts_follow_the_cached_contact_after_the_first_fall(self):
        rows = [(s, e.index, e.x, e.y, e.parameter) for s, (_, _, events) in enumerate(self.events[:15])
                for e in events if e.kind == 0 and e.selector == 11]
        self.assertEqual(rows, [(1, 86, 5856, 1096, 1), (2, 16, 1872, 920, 2), (3, 8, 1328, 3188, 4),
                                (4, 25, 1744, 416, 8), (5, 60, 1752, 1464, 16), (6, 34, 1744, 1448, 32),
                                (7, 38, 2016, 1880, 64), (8, 97, 7136, 1140, 128)])
        for stage, index, x, y, mask in rows:
            for layout in ((stage, layouts.VARIANTS[stage]) if stage in (2, 3) else (stage,)):
                with self.subTest(stage=stage, index=index, mask=mask, layout=layout):
                    p = place(foreground(self.image, stage, layout), self.events[stage][2][index])
                    self.assertEqual(visit(p)["phase"], 0)
                    self.assertEqual(visit(p)["step"], 1)
                    self.assertEqual((p.word(ITEM + 26), p.word(ITEM + 28), p.word(ITEM + 30)), (0, 0, 55))
                    v = visit(p)
                    self.assertEqual((v["phase"], v["vy"], v["y"]), (2, 0, y * 256 + 55))
                    arrival = 10 if stage in (3, 8) else 5
                    for t in range(4, arrival + 1):
                        was_supported = bool(p.byte(ITEM + 43) & 4)
                        v = visit(p)
                        self.assertEqual((was_supported, v["phase"]), (t == arrival, 4 if t == arrival else 2))
                        self.assertIn(0x01E928, p.trace)
                    dy = 3 if arrival == 10 else -9 if stage == 4 else -1
                    self.assertEqual((v["x"], v["y"] // 256, v["vy"]), (x * 256, y + dy, 55 * (arrival - 3)))
                    self.assertEqual(visit(p)["phase"], 4)
                    self.assertIn(0x01E956, p.trace)

    def test_supplied_ascent_ceiling_and_post_integration_clamp(self):
        base = place(foreground(self.image, 1, 1), self.events[1][2][86])
        visit(base)
        visit(base)
        for flags in (0, 8):
            p = deepcopy(base)
            p.put(ITEM + 43, flags)
            p.put(ITEM + 28, 256, 2)
            v = visit(p)
            self.assertEqual((v["phase"], v["vy"], v["y"] - 1096 * 256, 0x01E8ED in p.trace),
                             (2, 0, 0, False) if flags else (0, -201, -201, True))
        visit(base)
        for prior in (-1224, -1225, -1270):
            p = deepcopy(base)
            p.d = ITEM
            p.put(ITEM + 28, prior & 65535, 2)
            p.run(0x01E8EE, stop=(0x01E90E,))
            self.assertEqual((p.pc, p.word(ITEM + 7) - base.word(ITEM + 7), p.word(ITEM + 28)),
                             (0x01E90E, 55 - prior, max(-1280, prior - 55) & 65535))
            self.assertEqual(0x01E90A in p.trace, prior < -1225)

    def test_contact_is_zero_and_limit_is_tested_before_the_sequence_and_after_each_addition(self):
        for name, rows in heart_runs(self.image).items():
            hp, cap = HEART_CASES[name]
            with self.subTest(name=name):
                self.assertEqual(len(rows), 92)
                for t, health, capacity, lock in rows:
                    gain = min(32 - cap, int(t >= 84) + int(t >= 88))
                    self.assertEqual((t, health, capacity, lock),
                                     (t, hp + gain, cap + gain, int(cap < 32 and t <= (84 if cap == 31 else 88))))


    def test_hold_release_one_pass_before_retirement_and_zero_hp_abort(self):
        base = resting_item(self.image, 1, 86)
        self.assertEqual((base.word(ITEM + 5), base.word(ITEM + 8)), (5856, 1095))
        stand(base, 8, 16)
        for a in ATTRS:
            base.put(a, 0x34)
        for t in range(91):
            if t == 81:
                abort = deepcopy(base)
                abort.put(0x09FF, 0x80)
                self.assertEqual(heart_visit(abort), [(a, 0x30) for a in ATTRS])
                self.assertEqual((abort.byte(ITEM + 3), abort.word(ITEM + 38),
                                  abort.byte(0x1FD2), abort.byte(0x09D3)), (6, 0x0204, 16, 2))
                self.assertEqual(heart_visit(abort), [(a, 0x34) for a in ATTRS])
                self.assertEqual((abort.byte(0x1F28), abort.byte(0x1FD4)), (0, 1))
            stores = heart_visit(base)
            self.assertEqual(stores, [(a, 0x30 if t % 2 and t < 89 else 0x34) for a in ATTRS]
                             if 81 <= t <= 89 else [])
            self.assertEqual((base.byte(0x1FD4), base.byte(0x7EFBB0)), (1, 1))
            self.assertEqual((base.word(ITEM), base.byte(0x1F4F)),
                             (0x0281, 6) if t < 89 else (0x0401, 0) if t == 89 else (0, 0))
            self.assertEqual([base.byte(a) for a in range(0x1F25, 0x1F2C)], [int(t < 89)] * 7)
            self.assertEqual((base.byte(0x09FF), base.byte(0x09D3)),
                             (8, 2) if t < 84 else (0x89, 4) if t < 88 else (0x8A, 6))
            if t in (84, 88):
                self.assertLess(base.trace.index(0x01E9DF), base.trace.index(0x01E9E2))
                self.assertLess(base.trace.index(0x01E9E7), base.trace.index(0x01E9EC))
        self.assertEqual([base.word(0x09A2 + k) for k in (0, 2, 4)], [0x19, 0x15, 0x15])

    def test_capacity_rejection_already_owns_mask_but_zero_hp_misses_contact(self):
        base = resting_item(self.image, 1, 86)
        for hp, expected in ((8, (1, 6, 0x0401)), (0x80, (0, 0, 0x0201))):
            p = deepcopy(base)
            stand(p, hp, 32)
            item_pass(p)
            self.assertEqual((p.byte(0x1FD4), p.byte(0x1F4F), p.word(ITEM)), expected)
            self.assertEqual((p.byte(0x1F28), p.byte(0x09D3)), (0, 0))
            item_pass(p)
            self.assertEqual((p.byte(0x1F4F), p.word(ITEM)), (0, 0 if hp == 8 else 0x0201))
        p = foreground(self.image, 1, 1)
        p.run(0x00DD75, limit=50000)
        p.put(0x1FD4, 1)
        admit_column(p, self.events[1][2][86])
        self.assertEqual(p.byte(ITEM + 10), 11)
        for _ in range(3):
            item_pass(p)
        self.assertEqual((p.word(ITEM), p.byte(0x7EFBB0)), (0, 1))

    def test_stage_three_large_drop_stores_both_units_on_contact_and_requests_again_on_four(self):
        p = resting_item(self.image, 3, 15)
        self.assertEqual((p.word(ITEM + 10), p.word(ITEM + 5), p.word(ITEM + 8)), (0x8002, 1840, 3353))
        stand(p, 0x90, 16)
        p.put(0x1FB7, 0x80)
        for t in range(5):
            item_pass(p)
            self.assertEqual((p.byte(0x1FB7), p.byte(0x09FF), p.byte(0x1F28)), (0x82, 0x90, 0))
            self.assertEqual((p.byte(0x09D3), p.word(ITEM + 2)), (2, 0x0606) if t < 4 else (4, 0))
            self.assertEqual([v for a, v in p.writes if a == 0x061FB7], [0x81, 0x82] if t == 0 else [])
            self.assertEqual((0x01D854 in p.trace, 0x01D925 in p.trace, 0x02D928 in p.trace),
                             (t == 0, t == 4, t == 4))
        self.assertEqual((p.word(0x09A2), p.word(0x09A4)), (0x16, 0x16))

    def test_reserve_scan_no_slot_character_gate_and_low_seven_bit_size(self):
        for character, slot, parameter, final, cursor in (
                (1, 0x80, 0x80, 0x80, 30), (0, 0x8E, 0x80, 0x8E, 30),
                (0, 0x80, 0x81, 0x81, 0), (0, 0x8D, 1, 0x8E, 2), (0, 0x8D, 0x80, 0x8E, 2)):
            with self.subTest(character=character, slot=slot, parameter=parameter):
                p = Probe(self.image, d=ITEM, db=6)
                for a, value in ((0x09FF, 16), (0x1FD2, 16), (0x0A8E, character), (ITEM + 11, parameter),
                                 (0x1FB7, 0x7F), (0x1FB8, 0x8E), (0x1FB9, slot), (0x1FBA, 0xFF), (0x09D3, 30)):
                    p.put(a, value)
                p.run(0x01D820)
                self.assertEqual([p.byte(k) for k in range(0x1FB7, 0x1FBB)], [0x7F, 0x8E, final, 0xFF])
                self.assertEqual((p.byte(ITEM + 1), p.byte(0x09D3), p.byte(0x1F28)), (4, cursor, 0))
                self.assertEqual((0x01D854 in p.trace, 0x01D883 in p.trace), (cursor != 30, cursor == 2))
                if cursor == 2:
                    self.assertEqual((p.word(0x09C0), p.word(0x09A2)), (0x16, 0x17))

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + game) for game in ("X1", "X2")),
                         "Requires the X1 and X2 images for comparison")
    def test_three_titles_wrap_queue_before_storing_both_units_then_publish_completion(self):
        for game, entry, d, db, hp, capacity, slots, cursor, queue, first, full in (
                ("X1", 0x82E4DB, 0x1628, 0x86, 0x0BCF, 0x1F9A, 0x1F83, 0x0BA3, 0x0B72, 0x0D, 0x2B),
                ("X2", 0x01D59A, ITEM, 6, 0x09FF, 0x1FD1, 0x1FB6, 0x09D3, 0x09A2, 0x16, 0x17),
                ("X3", 0x01D820, ITEM, 6, 0x09FF, 0x1FD2, 0x1FB7, 0x09D3, 0x09A2, 0x16, 0x17)):
            with self.subTest(game=game):
                p = Probe(load_game(game), db=db, d=d)
                for a, v in ((hp, 0x90), (capacity, 16), (slots + 2, 0x8C), (slots + 3, 0x80), (cursor, 30),
                             (d, 1), (d + 1, 2), (d + 2, 6), (d + 11, 0x80)):
                    p.put(a, v)
                p.run(entry)
                bank = db << 16
                self.assertEqual([(a, v) for a, v in p.writes if a >= 0x0200], [
                    (bank, 0), (bank | (queue + 30), first), (bank | (queue + 31), 0), (bank | cursor, 0),
                    (bank | (slots + 2), 0x8D), (bank | (slots + 2), 0x8E), (bank | queue, full),
                    (bank | (queue + 1), 0), (bank | cursor, 2), (d + 1, 4)])
                self.assertEqual((p.x, p.y, p.d, p.db, p.m, p.ix), (2, 0, d, db, 8, 8))

    def test_door_predicate_skips_the_only_literal_setup_call(self):
        p = Probe(self.image, d=ITEM, db=6, p=C | V)
        p.put(0x1F6A, 3)
        p.put(0x1F6D, 0xBEEF, 2)
        p.run(0x01E1A7)
        self.assertEqual(p.trace, [0x01E1A7, 0x01E3DD, 0x01E3DF, 0x01E1AA, 0x01E1BB])
        self.assertEqual((p.a, p.p & (N | V | C | Z)), (1, C | V))
        self.assertEqual((p.byte(0x1F6A), p.word(0x1F6D)), (3, 0xBEEF))
        call = read(self.image, 0x01E1B7, 4)
        self.assertEqual((call[0], int.from_bytes(call[1:], "little"), self.image.count(call)), (0x22, 0x01E3E0, 1))

    def test_synthetic_bypass_writes_both_ranges_but_followup_depends_on_wrapping_count(self):
        for old in (0, 127, 255):
            with self.subTest(old=old):
                p = Probe(self.image, db=6)
                p.run(0x00D8BF, limit=1400)
                p.put(0x7F5E, 0)
                p.d = ITEM
                p.p |= C | V
                p.put(0x1F6C, old)
                p.put(0x1F6D, 0xBEEF, 2)
                p.put(0x1F6A, 3)
                # Enter the skipped fallthrough directly. No branch or image patch.
                p.run(0x01E1AC)
                count = (old + 1) & 255
                self.assertEqual((p.pc, p.m, p.ix, p.db, p.d, p.x), (0x01E1BB, 8, 8, 6, ITEM, 255))
                self.assertEqual(p.p & (C | V | Z | N), C | V | (N if count & 128 else Z if not count else 0))
                self.assertEqual((p.word(0x80), p.word(0x82)), (0x0101, 0x96BF))
                self.assertEqual((p.byte(0x1F6A), p.byte(0x1F6C), p.word(0x1F6D)), (1, count, 0))
                expected = [(0x066B00 + x, 0) for x in range(127, -1, -1)]
                expected.extend(zip(range(0x066A1F, 0x0669FF, -1), read(self.image, 0x2F9FE0, 32)[::-1]))
                self.assertEqual([(a, v) for a, v in p.writes if 0x066000 <= a <= 0x067FFF], expected)
                # Supply the opening mode and a separate synthetic readback buffer.
                p.d = 0
                p.put(0x1F22, 0x0408, 2)
                for x in range(544):
                    p.put(0x6000 + x, x & 255)
                p.run(0x00DD55, limit=2600)
                self.assertEqual([(a, v) for a, v in p.writes if 0x7FC040 <= a < 0x7FC260],
                                 [(0x7FC040 + x, x & 255) for x in range(544)])
                self.assertEqual([v for a, v in p.writes if a == 0x007F4D], [0, 12] if count else [0])
                self.assertEqual((p.trace.count(0x7E26A0), p.byte(0x1F6C)), (1 + int(bool(count)), 0))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 image for comparison")
    def test_wheel_gator_setup_shares_code_and_uses_a_different_source_block(self):
        x2 = load_game("X2")
        self.assertEqual(read(self.image, 0x01E3E0, 40), read(x2, 0x01E31D, 40))
        self.assertEqual(sum(a != b for a, b in zip(read(self.image, 0x2F9FE0, 32),
                                                     read(x2, 0x2F9FE0, 32))), 31)


if __name__ == "__main__":
    unittest.main()

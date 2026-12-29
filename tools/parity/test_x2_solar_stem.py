"""B91. X2 USA Sole Solar attachment, resource keys, submission and selector reuse."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from test_x2_bank07_snail_entry import _RoomLoader
from test_x2_solar_descent import (
    BODY, CHARGE, PLAYER, SCENE, STEM, WEAPON, Watch, clear, counterfire, early, enter, fire, fork, late, point, solar, table,
)


def publication(image, selector):
    """Run a stage-02 callback in isolation. No actor steps during the loader's polls."""
    owner = Probe(image, db=6)
    owner.put(0x1F18, selector)
    owner.put(0x1FAD, 2)
    owner.run(0x00AD18)
    if (owner.word(0x40), owner.word(0x42)) != (0x0101, 0xAD38):
        raise AssertionError("Expected a deferred stage request")
    task = _RoomLoader(owner, lambda t: None)
    return (len(task.polls), owner.word(0x40), owner.byte(0x7F8215),
            owner.byte(0x7F8315), owner.byte(0x7F833C))


def setup(prefix, event, low=0x60, flags=0x2D):
    """Pass only the two bytes for key $15 to an independent camera crossing."""
    p = enter(prefix, event)
    p.put(0x7F8215, low)
    p.put(0x7F8315, flags)
    return p


def reset_lists(p):
    for a in range(0xE8, 0xEE):
        p.put(a, 0)


def actor(p, tick):
    reset_lists(p)
    clear(p, tick)
    p.run(0x00D1C1, limit=5000)


def through(p, last):
    for tick in range(last+1):
        actor(p, tick)
        late(p)
    return p


def line(p, s):
    return (p.word(s), p.word(s+2), *point(p, s), p.byte(s+17), p.byte(s+18),
            p.byte(s+22), p.byte(s+24), p.word(s+20))


def submitted(p, slot, lane):
    return slot in [p.word(0x700+64*lane+2*i) for i in range(p.byte(0xE8+lane))]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SolarStemTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.prefix = table(cls.image)
        cls.rows = solar(cls.image)

    def test_set_publication_and_all_seven_first_submissions(self):
        sets = {s: publication(self.image, s) for s in (0, 1, 5)}
        self.assertEqual(sets, {0: (12, 0, 96, 45, 43), 1: (12, 0, 96, 45, 43), 5: (11, 0, 0, 41, 43)})
        for event, selector in zip(self.rows, (0, 0, 0, 1, 5, 5, 5), strict=True):
            with self.subTest(marker=event.index):
                _, _, low, flags, _ = sets[selector]
                p = setup(self.prefix, event, low, flags)
                # The $21 row in column $94 takes an actor and a small slot first.
                body, stem = (BODY+64, CHARGE) if event.index == 86 else (BODY, STEM)
                actor(p, 0)
                late(p)
                self.assertEqual((p.word(body+51), p.byte(body+17) & 127, p.byte(body+24)),
                                 (0, flags, low))
                actor(p, 1)
                self.assertEqual((p.word(body+51), p.word(stem), p.word(stem+10),
                                  p.word(stem+2), p.byte(stem+17) & 127),
                                 (stem, 1, 0x0910, 0x0C0C, flags & 0x71))
                calls = []

                def capture(pc):
                    if p.d == stem and pc in (0x03EAD0, 0x03EADA, 0x03EAEA, 0x08C690):
                        calls.append((pc, p.db, p.m, p.ix, p.y, p.a & 255, p.x))

                p.trace = Watch(capture)
                late(p)
                p.trace = list(p.trace)
                self.assertEqual([c[:4] for c in calls], [(pc, 6, 8, 8) for pc in (
                     0x03EAD0, 0x03EADA, 0x03EAEA, 0x08C690)])
                self.assertEqual((calls[0][4], calls[1][6], calls[2][6], calls[3][5]), (36, 21, 21, 27))
                expected = 0x101, 0x0C0C, event.x, event.y+32, flags, 4, 21, low, 0xB168
                self.assertEqual(line(p, stem), expected)
                self.assertEqual(p.word(stem+10), 16)
                self.assertTrue(submitted(p, body, 2))
                self.assertFalse(submitted(p, stem, 3))
                actor(p, 2)
                late(p)
                self.assertEqual(line(p, stem), expected)
                self.assertTrue(submitted(p, stem, 3))
                self.assertEqual(p.byte(body+17) & 127, flags+64)

    def test_rise_charge_retract_and_reopen_keep_the_first_slot(self):
        event = self.rows[1]
        p = setup(self.prefix, event)
        for t in range(305):
            if t == 151:
                p.put(SCENE, 2)
            if t == 250:
                p.put(SCENE, 0)
            actor(p, t)
            link = (18 <= t <= 81 or 143 <= t <= 150 or 223 <= t <= 286 or t == 304)
            self.assertEqual(p.trace.count(0x07B357), int(link), t)
            if t == 142:
                self.assertEqual(p.word(CHARGE+10), 0x0A10)
            late(p)
            if t == 0:
                continue
            y = 904-min(64, max(0, t-17))+min(64, max(0, t-222))-int(t == 304)
            self.assertEqual((point(p, BODY), p.word(BODY+51)), ((1032, y), STEM), t)
            self.assertEqual(line(p, STEM), (0x101, 0x0C0C, 1032, y+32, 45, 4, 21, 96, 0xB168), t)
            self.assertTrue(submitted(p, BODY, 2))
            self.assertEqual(submitted(p, STEM, 3), t >= 2, t)
            self.assertEqual(submitted(p, CHARGE, 1), 143 <= t <= 151, t)
            self.assertEqual(p.word(BODY+53), CHARGE if 142 <= t <= 151 else 0, t)
            if 142 <= t <= 151:
                self.assertEqual(line(p, CHARGE)[:-1], (0x101, 0x0C0C, 1032, y, 109, 0, 21, 96))
                self.assertEqual(p.byte(BODY+17) & 127, 97 if 143 <= t <= 149 and t & 1 else 109)
            if t == 142:
                self.assertEqual(p.word(CHARGE+20), 0xB16D)
            if t in (151, 152, 222, 286, 287, 288, 304):
                self.assertEqual(p.word(BODY+2), {
                    151: 10, 152: 0x20A, 222: 0x40A, 286: 0x40A, 287: 2, 288: 0x202, 304: 0x402,
                }[t])
            if t == 152:
                self.assertEqual((p.word(CHARGE), p.word(CHARGE+2)), (0, 0))

    def test_body_and_stem_clip_independently(self):
        q = through(setup(self.prefix, self.rows[1]), 1)
        for x, y in ([(128, n) for n in (-49, -48, -17, -16, 207, 208, 239, 240)]
                     + [(n, 112) for n in (-33, -32, 287, 288)]):
            p = fork(q)
            p.put(0x1E5D, 1032-x, 2)
            p.put(0x1E60, 904-y, 2)
            actor(p, 2)
            late(p)
            self.assertEqual(p.word(BODY+51), STEM)
            self.assertEqual(p.word(STEM), 0x101)
            for slot, lane, sy in ((BODY, 2, y), (STEM, 3, y+32)):
                visible = -32 <= x <= 287 and -16 <= sy <= 239
                self.assertEqual(submitted(p, slot, lane), visible, (x, y, slot))
                self.assertEqual(p.byte(slot+14), 129 if visible else 0)

    def test_last_draw_cell_or_a_full_list_does_not_change_reservation(self):
        q = through(setup(self.prefix, self.rows[1]), 1)
        for n in (31, 32):
            p = fork(q)
            actor(p, 2)
            p.put(0xEB, n)
            p.put(0x07FE, 0xCAFE, 2)
            late(p)
            self.assertEqual((p.byte(0xEB), p.word(0x07FE), p.byte(STEM+14)),
                             (32, STEM if n == 31 else 0xCAFE, 129))
            self.assertEqual(0x00D8E6 in p.trace, n == 31)
            actor(p, 3)
            late(p)
            self.assertEqual((p.byte(0xEB), p.word(0x07C0), p.word(BODY+51)), (1, STEM, STEM))

    def test_negative_lane_does_not_alias_the_normal_stem_list(self):
        p = through(setup(self.prefix, self.rows[1]), 1)
        actor(p, 2)
        p.put(STEM+18, 128)
        late(p)
        self.assertIn(0x00D88A, p.trace)
        self.assertFalse(submitted(p, STEM, 3))
        self.assertEqual((p.word(BODY+51), p.byte(STEM+14)), (STEM, 129))

    def test_late_key_sample_and_independent_reuse_of_flags(self):
        q = through(setup(self.prefix, self.rows[1]), 0)
        actor(q, 1)
        for mask in (0, 4):
            p = fork(q)
            p.put(STEM+17, p.byte(STEM+17) | mask)
            p.put(0x7F8215, 0x9D)
            p.put(0x7F8315, 0xF2)
            before = p.byte(STEM+17)
            late(p)
            self.assertEqual(0x03EAEA in p.trace, not mask)
            self.assertEqual((p.byte(STEM+17), p.byte(STEM+24)), (before if mask else 0x22, 0x9D))
            self.assertEqual((p.byte(BODY+17) & 127, p.byte(BODY+24)), (45, 96))

    def test_only_the_second_nested_byte_gates_submission(self):
        q = through(setup(self.prefix, self.rows[1]), 1)
        for gate in (0, 1, 12):
            p = fork(q)
            actor(p, 2)
            p.put(STEM+3, gate)
            late(p)
            self.assertIn(0x03EBA6, p.trace)
            self.assertEqual(0x03EBAF in p.trace, bool(gate))
            self.assertEqual(submitted(p, STEM, 3), bool(gate))
            self.assertEqual((p.word(STEM), p.byte(STEM+2), p.word(BODY+51)), (0x101, 12, STEM))

    def test_integer_follow_leaves_both_fraction_fields_alone(self):
        p = through(setup(self.prefix, self.rows[1]), 17)
        p.put(STEM+4, 13)
        p.put(STEM+7, 207)
        p.put(BODY+4, 251)
        p.put(BODY+7, 1)
        actor(p, 18)
        late(p)
        self.assertEqual((point(p, BODY), point(p, STEM)), ((1032, 903), (1032, 935)))
        self.assertEqual((p.byte(STEM+4), p.byte(STEM+7), p.byte(BODY+4), p.byte(BODY+7)), (13, 207, 251, 1))

    def test_ordinary_hit_takes_the_weak_response_with_both_link_flags_intact(self):
        q = through(setup(self.prefix, self.rows[1]), 143)
        for hit in (False, True):
            p = fork(q)
            if hit:
                counterfire(p, self.image, 0, 0)
                p.d = PLAYER
                p.run(0x08B711, limit=5000)
                self.assertEqual((p.word(WEAPON), p.byte(WEAPON+10)), (1, 0))
            for t in range(144, 152):
                reset_lists(p)
                early(p, t)
                if t == 151:
                    self.assertEqual(0x07AE8A in p.trace, hit)
                late(p)
            self.assertEqual((p.byte(BODY+17), p.byte(BODY+39)), (97, 133 if hit else 8))
            self.assertEqual((p.byte(STEM+17), p.byte(CHARGE+17)), (45, 109))

    def test_death_is_a_new_selector_on_the_existing_sheet(self):
        p = through(setup(self.prefix, self.rows[1]), 142)
        fire(p, self.image)
        for t in range(143, 158):
            reset_lists(p)
            early(p, t)
            if t == 155:
                self.assertEqual((p.word(STEM+10), p.word(STEM+20), p.word(CHARGE)), (0x1D10, 0xB168, 0))
            late(p)
            if t == 155:
                self.assertIn(0x03EB9E, p.trace)
                self.assertNotIn(0x03EAC9, p.trace)
                self.assertEqual(p.word(STEM+10), 16)
                self.assertTrue(submitted(p, STEM, 3))
            if t >= 155:
                self.assertEqual(line(p, STEM), (0x101, 0x0C0C, 1032, 872+int(t == 157),
                                                 45, 4, 21, 96, 0xB187))


if __name__ == "__main__":
    unittest.main()

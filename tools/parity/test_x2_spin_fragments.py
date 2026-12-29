"""B167. Moving charged Spin Wheel fragment 7 and simultaneous projectile order."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_x2_spin_contact import (
    BODY, LEFT, NEXT, SLOTS, W, fork, launch, point, receiver_pair, solar_charging, step,
)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply X2 USA")
class SpinFragment(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        p = launch(solar_charging(load_game("X2")), True)
        cls.start = fork(p)
        for age in range(24):
            if step(p, 143+age).hits:
                raise AssertionError("Unexpected earlier contact")
        cls.before = p

    def test_moving_kill_out_of_bounds_and_retirement(self):
        p = fork(self.start)
        contacts = []
        for age in range(100):
            visit = step(p, 143+age)
            contacts.extend((age, h.receiver, h.weapon, h.hp, h.address, h.response,
                             h.routine, h.phase, h.inhibit, h.result) for h in visit.hits)
            self.assertEqual(p.byte(0x0A0D), sum(p.byte(s) != 0 for s in SLOTS))
            if age == 14:
                self.assertEqual((p.word(LEFT+59), p.byte(LEFT+11), p.byte(LEFT+57), p.byte(LEFT+48)),
                                 (W, 7, 2, 1))
                self.assertEqual((point(p, LEFT), p.word(LEFT+32)), ((960, 894), 0xB9E7))
            if 15 <= age <= 77:
                self.assertEqual(point(p, LEFT), (960-4*(age-14), 894))
                self.assertEqual((p.byte(LEFT+1), p.byte(LEFT+2), p.byte(LEFT+48)),
                                 (2 if age < 24 else 6, 2, 0))
            if age in (23, 24):
                self.assertEqual(point(p, BODY), (904, 888))
                self.assertEqual(p.byte(BODY+39), 8 if age == 23 else 128)
            if age == 78:
                self.assertIn(0x0789E9, visit.trace)
                self.assertEqual((p.word(0x1E5D), point(p, LEFT), p.byte(LEFT+1)), (776, (708, 894), 8))
            if age == 79:
                self.assertIn(0x078AA0, visit.trace)
                self.assertEqual(p.word(LEFT), 0)
            if age >= 97:
                self.assertEqual((p.byte(0x0A0D), p.byte(W+1)), {97: (1, 2), 98: (1, 8), 99: (0, 0)}[age])
        self.assertEqual(contacts, [(24, BODY, LEFT, 8, 0x06F4DB, 50, 6, 2, 0, 255)])

    def test_response_changes_redispatch_before_another_step(self):
        for hp, row, amount, result, flags, remain, routine in (
                (50, 3, 50, 255, 128, 128, 6),
                (51, 3, 50, 1, 0, 129, 8),
                (8, 5, 0, 0, 2, 136, 8),
                (8, 0, 128, 0, 66, 8, 4)):
            p = fork(self.before)
            p.put(BODY+39, hp)
            p.put(BODY+40, row)
            hit, = step(p, 167).hits
            self.assertEqual((hit.response, hit.result, hit.flags, hit.remaining, hit.routine),
                             (amount, result, flags, remain, routine))
            self.assertEqual((hit.part, hit.previous, hit.inhibit), (7, 2, int(routine != 6)))
            after = step(p, 168)
            self.assertFalse(after.hits)
            self.assertEqual((p.byte(LEFT), p.byte(LEFT+1), point(p, LEFT)),
                             (1, 6, (916, 894)) if routine == 6 else (0, 0, (920, 894)))

    def test_pair_with_one_eligible_fragment(self):
        for first, second in ((50, 100), (100, 50), (50, 50)):
            p = receiver_pair(self.before, (first, second))
            event = step(p, 167)
            expected = [(BODY, 2, 6 if first == 50 else 8)]
            if first == 50:
                expected.append((NEXT, 6, 6 if second == 50 else 8))
            self.assertEqual([(h.receiver, h.previous, h.routine) for h in event.hits], expected)
            self.assertTrue(all((h.weapon, h.part, h.response) == (LEFT, 7, 50) for h in event.hits))
            self.assertEqual(p.byte(NEXT+39) & 127, second if first > 50 else second-50)

    def test_drawing_is_not_required_for_contact(self):
        # The first sample is exactly on the display boundary after movement.
        for camera, draw in ((952, 129), (953, 0)):
            p = fork(self.before)
            p.put(0x1E5D, camera, 2)
            visit = step(p, 167)
            h, = visit.hits
            self.assertEqual((point(p, LEFT), h.weapon, h.visible, h.response, h.routine),
                             ((920, 894), LEFT, draw, 50, 6))
            self.assertEqual(p.byte(BODY+39), 128)

    def test_first_slot_reuse_or_next_eligible_fragment(self):
        # Restrict weapon movement while testing the late root and two children at the same point.
        for suppress_root in (False, True):
            for hp in (50, 100):
                p = receiver_pair(self.before, (hp, 100))
                p.put(0x1F25, 1)
                for slot in (W, W+64, LEFT):
                    p.put(slot+5, 904, 2)
                    p.put(slot+8, 888, 2)
                p.put(W+48, int(suppress_root))
                first, second = step(p, 167).hits
                start = W+64 if suppress_root else W
                self.assertEqual((first.receiver, first.weapon, first.visible, first.result),
                                 (BODY, start, 129 if suppress_root else 1, 255 if hp == 50 else 1))
                self.assertEqual((second.receiver, second.weapon, second.previous, second.result),
                                 (NEXT, start if hp == 50 else start+64, 6 if hp == 50 else 2, 1))


if __name__ == "__main__":
    unittest.main()

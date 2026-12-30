"""B167. Real moving Tiranos, lethal charged parent, projectile gate, clocks and slot order."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_x2_spin_contact import (
    BODY, NEXT, W, TICK, SLOTS, Contact, LOOKUP, SCAN, launch, receiver_pair, step, tiranos, fork, point,
)


def ordinary(p):
    return (p.byte(W+1), p.byte(W+2), p.byte(W+48), p.byte(W+60), p.word(W+55))


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply X2 USA")
class SpinWheel(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.prefix = tiranos(load_game("X2"))

    def before_contact(self, full):
        p = launch(self.prefix, full)
        init = step(p, TICK)
        self.assertFalse(init.hits)
        self.assertEqual((p.word(BODY), p.word(BODY+39), point(p, BODY)), (0x201, 0x010A, (491, 1892)))
        self.assertEqual((point(p, W), p.byte(W+1), p.byte(W+48), p.byte(W+14)),
                         ((488, 1901), 2, 1, 0 if full else 129))
        self.assertEqual(p.word(W+32), 0xB9DD if full else 0xB754)
        return p

    def test_real_hp_stationary_recontact_and_preserved_phase_after_a_kill(self):
        p = self.before_contact(False)
        for age in range(1, 14):
            visit = step(p, TICK+age)
            self.assertEqual(point(p, W), (488, 1901))
            if age == 1:
                self.assertEqual(visit.hits, (Contact(BODY, W, 10, 1, 0x06F414, 5, 0, 2, 129,
                                                      133, 8, 0, 1, 1, 0),))
                order = (0x078549, 0x00D1C1, 0x03C87D, SCAN, LOOKUP, 0x08DB02, 0x08DB23, 0x00CEF1)
                times = [visit.trace.index(pc) for pc in order]
                self.assertEqual(times, sorted(times))
            elif age == 12:
                self.assertEqual(visit.hits, (Contact(BODY, W, 5, 1, 0x06F414, 5, 0, 2, 129,
                                                      128, 6, 2, 0, 255, 128),))
                self.assertLess(visit.trace.index(0x078818), visit.trace.index(LOOKUP))
                self.assertNotIn(0x08DB23, visit.trace)
                self.assertEqual(ordinary(p), (6, 2, 0, 10, 944))
            else:
                self.assertFalse(visit.hits)
                if age < 12:
                    self.assertEqual(ordinary(p), (8, 2, 1, 12-age, 1024-8*(age-2)))
                    self.assertEqual(p.byte(BODY+39), 5)
                    self.assertIn(0x08D7B9, visit.trace)
                else:
                    self.assertEqual((p.word(BODY), ordinary(p)), (0, (6, 2, 1, 9, 936)))
                    self.assertIn(0x0787FB, visit.trace)
                    self.assertNotIn(0x0787EA, visit.trace)

    def test_first_eligible_charged_hit_while_hidden_still_produces_the_burst(self):
        p = self.before_contact(True)
        for age in range(1, 21):
            visit = step(p, TICK+age)
            self.assertEqual(p.byte(W+1), 6)
            self.assertEqual(p.byte(W+48), 0)
            if age == 1:
                self.assertEqual(visit.hits, (Contact(BODY, W, 10, 1, 0x06F41D, 10, 0, 2, 0,
                                                      128, 6, 0, 0, 255, 128),))
                self.assertLess(visit.trace.index(0x078A0C), visit.trace.index(LOOKUP))
            else:
                self.assertFalse(visit.hits)
                self.assertIn(0x0789CD, visit.trace)
            self.assertEqual(p.byte(W+14), 0 if age == 1 else 129 if age < 19 else 1)
            self.assertEqual(p.byte(W+3), 2 if age < 14 else 4 if age < 19 else 6)
            self.assertEqual(p.byte(0x0A0D), 1 if age < 14 else 9)
            if age in (14, 15):
                self.assertEqual([p.byte(s+11) for s in SLOTS], [0, 8, 7, 6, 5, 4, 3, 2, 1])
                self.assertEqual([p.byte(s+48) for s in SLOTS[1:]], [int(age == 14)]*8)
                self.assertEqual(visit.trace.count(0x078A95), 0 if age == 14 else 8)

    def test_two_receivers_in_both_orders_share_one_latch(self):
        for full, amount in ((False, 5), (True, 10)):
            initial = self.before_contact(full)
            for first, second in ((amount, 2*amount), (2*amount, amount), (amount, amount)):
                p = receiver_pair(initial, (first, second))
                event = step(p, TICK+1)
                self.assertEqual(tuple(s[0] for s in event.scans), (BODY, NEXT))
                both = first == amount
                self.assertEqual(tuple(h.receiver for h in event.hits), (BODY, NEXT) if both else (BODY,))
                for h in event.hits:
                    lethal = h.hp == amount
                    self.assertEqual((h.weapon, h.response, h.previous), (W, amount, 2 if h.receiver == BODY else 6))
                    self.assertEqual((h.remaining, h.routine, h.inhibit, h.result),
                                     (128, 6, 0, 255) if lethal else (128+amount, 8, 1, 1))
                self.assertEqual(p.byte(NEXT+39), (128 | (second-amount)) if both else second)
                step(p, TICK+2)
                self.assertEqual(bool(p.byte(W)), not full or first == second)

    def test_zero_reflection_and_a_blocked_receiver_are_separate_results(self):
        for full, column in ((False, 10), (True, 19)):
            initial = self.before_contact(full)
            for row, address, value, remaining, routine, flags in (
                    (0, 0x06F456, 128, 10, 4, 0x42), (5, 0x06F430, 0, 138, 8, 2)):
                p = fork(initial)
                p.put(BODY+40, row)
                event = step(p, TICK+1)
                hit, = event.hits
                self.assertEqual((hit.address, hit.response, hit.remaining, hit.routine, hit.inhibit,
                                  hit.result, hit.flags), (address+column, value, remaining, routine, 1, 0, flags))
                self.assertEqual(0x08DB7D in event.trace, row == 0)
                self.assertEqual(0x08DB02 in event.trace, row == 5)
                step(p, TICK+2)
                self.assertEqual(bool(p.byte(W)), not full)
            for offset, branch in ((48, 0x08D7A6), (14, 0x08D7AA)):
                p = fork(initial)
                p.put(BODY+offset, int(offset == 48))
                first = step(p, TICK+1)
                self.assertIn(branch, first.trace)
                self.assertNotIn(LOOKUP, first.trace)
                self.assertEqual((p.byte(BODY+39), p.byte(W+1), p.byte(W+48)), (10, 2, 0))
                p.put(BODY+48, 0)
                self.assertEqual(len(step(p, TICK+2).hits), 1)

    def test_late_and_restricted_passes_change_the_eligible_update(self):
        initial = self.before_contact(False)
        for selector, site in ((0x1F25, 0x00D0C2), (0x1F27, 0x00D1E3), (0x1F35, 0x00CF00)):
            p = fork(initial)
            p.put(selector, 1)
            visit = step(p, TICK+1)
            self.assertFalse(visit.hits)
            self.assertIn(site, visit.trace)
            self.assertEqual(p.byte(W+48), int(selector == 0x1F25))
            self.assertEqual(bool(visit.scans), selector != 0x1F27)
            if selector == 0x1F35:
                self.assertLess(visit.trace.index(SCAN), visit.trace.index(0x078549))
            else:
                p.put(selector, 0)
            self.assertEqual(len(step(p, TICK+2).hits), 1)

    def test_separation_reentry_and_inhibited_magnitude_exhaustion(self):
        p = self.before_contact(False)
        step(p, TICK+1)
        step(p, TICK+2)
        for separated, speed in ((True, 1024), (False, 79), (False, 80)):
            q = fork(p)
            q.put(W+55, speed, 2)
            if separated:
                q.put(W+5, 552, 2)
            for age in range(3, 13):
                result = step(q, TICK+age)
                self.assertEqual(bool(result.hits), age == 12 and speed == 80)
            if separated:
                self.assertEqual(ordinary(q), (2, 2, 0, 10, 944))
                q.put(W+5, 488, 2)
                self.assertEqual(len(step(q, TICK+13).hits), 1)
            elif speed == 79:
                self.assertEqual(ordinary(q), (8, 0, 1, 1, 65535))
                self.assertIn(0x078809, result.trace)
                self.assertNotIn(0x078818, result.trace)
            else:
                self.assertEqual(ordinary(q), (6, 2, 0, 10, 0))


if __name__ == "__main__":
    unittest.main()

"""X3 USA mode six after the second scroll starts, from phase four to handoff.

Regular CPU tests isolate state and branch boundaries. The optional
--complete test includes the workers, staging and all 17 iterations under
the scheduler assumptions in test_x3_final_return. Keep only control state.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, Probe
from test_x3_final_return import LastStage


COMPLETE = __name__ == "__main__" and "--complete" in sys.argv
if COMPLETE:
    sys.argv.remove("--complete")

# Post-increment DF runs from $6A to $7A. The last two fail before the index read.
POINTERS = (0, 0xF0DD, 0, 0xF34E, 0xF5B0, 0xF128, 0, 0xF23C, 0,
            0xF505, 0xFFFF, 0xF1D7, 0xF3EB, 0, 0)
# Isolated second scan with an empty queue. The $F1D7 case still consumes the latch.
SIZES = {1: (32, 16), 3: (32, 16), 4: (64, 32), 5: (53, 32),
         7: (48, 32), 9: (36, 24), 11: (0, 0), 12: (43, 40)}
SLOTS = range(0x0D18, 0x10D8, 64)


def visit(p):
    """Run the enclosing scroll logic with its real PHP, indexed call and PLP."""
    p.run(0x00AE9E, stop=(0x00AED8,), limit=3200)
    if p.pc not in (0x00AED8, 0x00AED7) or (p.d, p.db, p.m, p.ix) != (0, 6, 8, 8):
        raise ValueError("Unexpected phase exit")


def scan(p):
    """Isolated enemy pass with no intervening drain, caller restores DP."""
    p.d = 0
    p.run(0x00DCC0, limit=3600)


def live(p):
    return [s for s in SLOTS if p.byte(s)]


class SceneSlots(LastStage):
    """Keep scheduler PC counters and grants, never worker output."""

    def __init__(self, image):
        super().__init__(image)
        self.phases = {pc: [] for pc in (0x00AF4A, 0x00AF9C, 0x00AFC2, 0x00AFDB, 0x00B15D,
                                         0x00AFF6, 0x00B004, 0x00B022, 0x00B069)}
        self.sent = []
        self.releases = []

    def __contains__(self, pc):
        if pc == 0x00B071:
            return True
        if pc in self.phases:
            self.phases[pc].append(self.grants)
            if pc == 0x00AF4A:
                return False
        elif pc == 0x04BCA2 and self.d == 0x0D18:
            self.sent.append(self.grants)
        elif pc == 0x02F456 and not self.byte(self.word(self.d + 12)):
            self.releases.append((self.grants, self.d, self.byte(self.d + 3)))
        return super().__contains__(pc)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class X3FinalSlotsTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_initial_copies_job_limit_and_independent_busy_gates(self):
        p = Probe(self.image, db=6)
        p.put(0xD4, 4)
        for a in (0xC5, 0xC6, 0xE1):
            p.put(a, 255)
        visit(p)
        self.assertEqual([p.trace.count(a) for a in (0x00AF56, 0x00AF62)], [14, 11])
        for src, dest, size in ((0x068972, 0x08D1, 14), (0x068980, 0x0952, 11)):
            self.assertTrue(all(p.byte(src + i) == p.byte(dest + i) for i in range(size)))
        self.assertEqual((p.word(0xC5), p.word(0xC8), p.byte(0xCA)), (0, 0x0203, 3))
        self.assertEqual((p.byte(0xD4), p.word(0xDF), p.byte(0xE1), p.byte(0x1F18)), (6, 0x7869, 0, 19))
        for i in range(17):
            # Supply the countdown's last two visits. Retire both tasks manually here.
            p.put(0xE0, 2)
            visit(p)
            self.assertEqual((p.byte(0xD4), p.byte(0xE0), p.byte(0x40)), (6, 1, 0))
            visit(p)
            self.assertEqual((p.byte(0xD4), p.byte(0xE0)), (8, 60))
            self.assertEqual(0x00B1DC in p.trace, i < 15)
            self.assertEqual(p.byte(0x40), int(i < 15))
            if i < 15:
                self.assertEqual((p.word(0x40), p.word(0x42)), (0x0101, 0xB1FC))
            for status in (1, 2, 0x80):
                p.put(0x40, status)
                visit(p)
                self.assertEqual((p.byte(0xD4), p.byte(0xE0)), (8, 60))
            p.put(0x40, 0)
            visit(p)
            self.assertEqual(p.byte(0xE0), 59)
            p.put(0xE0, 1)
            visit(p)
            self.assertEqual((p.word(0x60), p.word(0x62), p.byte(0x1F46), p.byte(0x1F5E)),
                             (0x0101, 0xE624, 0xE9 + i, 64))
            self.assertEqual((p.byte(0xD4), p.byte(0xE0), p.byte(0xDF), p.byte(0x1F18)),
                             (10, 240, 0x6A + i, 20 + i))
            for status in (1, 2, 0x80):
                p.put(0x60, status)
                visit(p)
                self.assertEqual((p.byte(0xD4), p.byte(0xE1), p.byte(0xE0)), (10, i * 2, 240))
            p.put(0x60, 0)
            visit(p)
            self.assertEqual((p.byte(0xD4), p.byte(0xE1), p.byte(0xE0)), (12, i * 2 + 2, 240))
            # Here we skip each intermediate ramp and actor pass. Check the actual decision.
            p.put(0xD4, 16)
            visit(p)
            self.assertEqual((p.byte(0xD4), p.byte(0xE0), p.byte(0xDE)), (6 if i < 16 else 18, 120, 0))
        self.assertEqual((p.byte(0x08D1), p.byte(0xC9)), (0, 0))

    def test_different_copy_and_clear_extents_and_last_hold_yield(self):
        p = Probe(self.image, db=6)
        for i in range(-2, 36):
            p.put(0x0480 + i, 32 + i)
            p.put(0x7FCAC0 + i, 128 + i)
        p.run(0x00B1A9)
        self.assertEqual((p.trace.count(0x00B1B5), p.trace.count(0x00B1BF), p.db), (32, 17, 6))
        for i in range(-2, 36):
            self.assertEqual(p.byte(0x0480 + i), 0 if 0 <= i < 34 else 32 + i)
            self.assertEqual(p.byte(0x7FCAC0 + i), 32 + i if 0 <= i < 32 else 128 + i)
        p.put(0xD4, 14)
        p.put(0xE0, 2)
        p.put(0xA3, 0x21)
        visit(p)
        self.assertEqual((p.byte(0xE0), p.byte(0xA3), p.byte(0xD4)), (1, 0x21, 14))
        p.run(0x00AFFB, stop=(0x008162,))
        self.assertEqual((p.pc, p.byte(0xE0), p.byte(0xA3), p.byte(0xD4)), (0x008162, 0, 0x25, 14))
        self.assertEqual(p.word(0x7FCAC0), 0x2120)
        p.run(0x00B007)  # Isolate the post-yield suffix.
        self.assertEqual((p.trace.count(0x00B1D1), p.byte(0xD4)), (17, 16))
        for i in range(-2, 36):
            self.assertEqual(p.byte(0x7FCAC0 + i), 0 if 0 <= i < 34 else 128 + i)

    def test_both_ramps_require_a_clean_pass_before_switching(self):
        for phase, start in ((12, 0x00AFE3), (16, 0x00B00F)):
            p = Probe(self.image, db=6)
            p.put(0xD4, phase)
            p.put(0xDE, 1)
            p.put(0xDF, 0x79)
            for k in range(16):
                p.put((0x7FCAC0 if phase == 12 else 0x480) + 2 * k, 0x7FFF, 2)
            p.put(0x04A0, 0x6318, 2)
            for t in range(1, 33):
                p.run(start, limit=1400)
                self.assertEqual((p.d, p.db, p.m, p.ix, p.x, p.y), (0, 6, 8, 16, 416, 0))
                self.assertEqual((p.byte(0xA1), p.word(8), p.word(10), bool(p.p & C)),
                                 (1, 16, 0 if t <= 31 else 16, t <= 31))
                amount = min(31, t) if phase == 12 else max(0, 31 - t)
                self.assertEqual([p.word(0x480 + i * 2) for i in range(16)], [amount * 0x421] * 16)
                self.assertEqual(p.word(0x04A0), 0x6318)
                self.assertEqual(p.byte(0xD4), phase if t <= 31 else (14 if phase == 12 else 6))
                self.assertEqual(p.byte(0xDE), int(phase == 12 or t <= 31))
        # Artificial bit-15-only target, outside the normal component domain.
        p = Probe(self.image, db=6)
        p.put(0xD4, 12)
        p.put(0x7FCAC0, 0x8000, 2)
        for _ in range(2):
            p.run(0x00AFE3)
            self.assertEqual((p.word(0x480), p.word(10), bool(p.p & C), p.byte(0xD4)), (0, 15, True, 12))

    def test_window_equality_still_updates_then_crossing_changes_the_outer_state(self):
        p = Probe(self.image, db=6)
        p.put(0xD3, 2)
        p.put(0xD4, 18)
        p.put(0xD5, 7)
        p.put(0xB4, 15)
        p.put(0xE0, 2)
        p.put(0xDC, 224)
        visit(p)
        self.assertEqual((p.byte(0xE0), p.byte(0xD4), p.word(0xDA), p.word(0xDC)), (1, 18, 0, 224))
        for t in range(1, 30):
            visit(p)
            self.assertEqual(0x009571 in p.trace, t == 1)
            self.assertEqual(0x03B97C in p.trace, t <= 28)
            self.assertEqual((p.word(0xDA), p.word(0xDC)), (4 * t, 224 - 4 * t))
            if t <= 28:
                self.assertEqual((p.byte(0xD4), p.byte(0x1F36), p.pc), (20, 0, 0x00AED8))
        self.assertEqual((p.word(0xD3), p.byte(0xD5), p.byte(0x1F36), p.byte(0xB4), p.pc),
                         (4, 0, 255, 0, 0x00AED7))

    def test_all_actor_selectors_retire_through_the_shared_byte(self):
        for i in range(17):
            p = Probe(self.image, db=6, a=2 * i)
            p.put(0xDF, 0x6A + i)
            p.run(0x00B12E)
            self.assertEqual((p.d, p.m, p.ix, p.db, p.byte(0xDE)), (0, 8, 8, 6, int(i < 15)))
            self.assertEqual(0x00B142 in p.trace, i < 15)
            if i < 15:
                self.assertEqual(p.word(0x06898B + i * 2), POINTERS[i])
            variants = [] if i >= 15 or i == 10 else ([0x2F, 0x3E] if not i else [0x2F + i])
            slots = list(SLOTS)[:len(variants)]
            self.assertEqual(live(p), slots)
            self.assertEqual(p.trace.count(0x02D8A7), len(slots))
            for s, v in zip(slots, variants):
                self.assertEqual((p.word(s), p.word(s + 2), p.word(s + 5), p.word(s + 8)),
                                 (1, 32, 56, 1856))
                self.assertEqual((p.byte(s + 10), p.byte(s + 11), p.word(s + 12),
                                  p.word(s + 16), p.word(s + 49)), (0x66, v, 0xDE, 0x60FF, POINTERS[i]))
            if not variants:
                continue
            scan(p)
            self.assertEqual((p.trace.count(0x02F263), p.trace.count(0x04B967), p.trace.count(0x02F456)),
                             (len(slots), len(slots), 0))
            for s in slots:
                self.assertEqual((p.word(s), p.word(s + 2), p.byte(s + 11)), (0x0101, 32, 0))
                self.assertTrue(p.byte(s + 23) & 128)
            scan(p)
            self.assertEqual((p.trace.count(0x02F456), p.trace.count(0x04BCA2), p.trace.count(0x02D636)),
                             (len(slots), int(i in SIZES), len(slots)))
            self.assertEqual((p.byte(0x1F38), p.byte(0xA4)), SIZES.get(i, (0, 0)))
            for s in slots:
                self.assertEqual(p.byte(s + 3), int(i in SIZES))
            scan(p)
            self.assertNotIn(0x04BCA2, p.trace)
            self.assertEqual(p.trace.count(0x02D636), len(slots))
            p.put(0xDE, 0)
            scan(p)
            self.assertEqual((p.trace.count(0x02D928), p.trace.count(0x02D636), live(p)), (len(slots), 0, []))

    def test_busy_transfer_retries_before_submission_and_zero_marker_consumes_the_attempt(self):
        for marker in (0, 128):
            p = Probe(self.image, db=6, a=2)
            p.put(0xDF, 0x6B)
            p.run(0x00B12E)
            scan(p)
            self.assertEqual(p.byte(0x0D2F), 128)
            p.put(0x0D2F, marker)  # Zero is a forced variant.
            p.put(0x1F38, 1)
            scan(p)
            self.assertIn(0x02F476, p.trace)
            self.assertNotIn(0x02D636, p.trace)
            self.assertEqual((p.byte(0x0D2F), p.byte(0x0D1B)), (marker, 0))
            p.put(0x1F38, 0)
            scan(p)
            self.assertIn(0x04BCA2, p.trace)
            self.assertIn(0x02D636, p.trace)
            self.assertEqual((p.byte(0x0D2F), p.byte(0x0D1B), p.byte(0xA4)), (0, 1, 16 if marker else 0))
            p.put(0x0D2F, 128)
            scan(p)
            self.assertNotIn(0x04BCA2, p.trace)
            self.assertIn(0x02D636, p.trace)

    def test_zero_one_or_two_slots_for_the_first_double_request(self):
        for free in range(3):
            p = Probe(self.image, db=6)
            # Mark the low slots busy with only their high header byte set.
            available = list(SLOTS)[len(SLOTS) - free:]
            for s in SLOTS:
                if s not in available:
                    p.put(s + 1, 1)
            p.put(0xDF, 0x6A)
            p.put(0x10D8, 0xCAFE, 2)
            p.run(0x00B12E)
            self.assertEqual((p.trace.count(0x02D8A7), p.trace.count(0x02D8C1), p.trace.count(0x02D8BC)),
                             (2, free, 2 - free))
            self.assertEqual((p.byte(0xDE), p.word(0x10D8), p.m, p.ix), (1, 0xCAFE, 8, 8))
            self.assertEqual(live(p), available)
            self.assertTrue(all(p.word(s) == 256 for s in SLOTS if s not in available))
            self.assertEqual([p.byte(s + 11) for s in available], [0x2F, 0x3E][:free])
        # The first guard is a signed subtraction-result branch. These DF values are synthetic.
        for df in (0x78, 0x79, 0xF8, 0xF9):
            p = Probe(self.image, db=6, a=20)  # Valid sentinel at offset 20.
            p.put(0xDF, df)
            p.run(0x00B12E)
            self.assertEqual(0x00B142 in p.trace, df in (0x78, 0xF9))
            self.assertEqual(p.byte(0xDE), int(df in (0x78, 0xF9)))

    def test_header_alone_does_not_describe_lifetime_or_first_transfer(self):
        for stale in (0, 1):
            p = Probe(self.image, db=6, a=2)
            p.put(0xDF, 0x6B)
            p.put(0x1E60, 1728, 2)  # Bring the actor inside the vertical gate.
            p.put(0x0D1B, stale)  # Synthetic stale +03 with a free header.
            p.run(0x00B12E)
            scan(p)
            self.assertEqual((p.word(0x0D1A), p.word(0x0D26)), (32 + stale * 256, 0))
            scan(p)
            self.assertEqual(0x04BCA2 in p.trace, not stale)
            self.assertIn(0x02D65B, p.trace)
            self.assertEqual((p.word(0x0D1A), p.word(0x0D26), p.byte(0x1F38)),
                             (288, 129, 0 if stale else 32))
            p.put(0xDE, 0)
            scan(p)
            self.assertEqual(tuple(p.word(a) for a in (0x0D18, 0x0D1A, 0x0D26, 0x0D49)), (0, 0, 0, 0xF0DD))

    if COMPLETE:
        def test_all_seventeen_selections_from_the_reload_to_the_next_outer_dispatch(self):
            p = SceneSlots(self.image)
            p._grants(29000000)
            self.assertEqual((p.grants, p.pc, p.trace.total), (8757, 0x00B071, 27177061))
            self.assertEqual((p.word(0xD3), p.word(0xDA), p.word(0xDC), p.byte(0x1F36)), (4, 116, 108, 255))
            self.assertEqual((p.byte(0xE1), p.byte(0xDF), p.byte(0x1F18)), (34, 122, 36))
            self.assertEqual(len(p.starts), 15)
            self.assertEqual(p.phases[0x00AF4A], [261])
            self.assertEqual(p.phases[0x00B069], [8756])
            self.assertEqual(p.begins, [141, 450, 951, 1453, 1954, 2448, 2949, 3444, 3944, 4445, 4945,
                                        5443, 5943, 6440, 6941, 7440, 7927, 8361])
            self.assertEqual(p.ends, [258, 457, 958, 1460, 1961, 2455, 2956, 3451, 3951, 4451, 4951,
                                      5451, 5949, 6446, 6952, 7447, 7937, 8364])
            self.assertEqual(p.phases[0x00AFC2], p.begins[1:])
            admitted = p.phases[0x00AFDB]
            self.assertEqual(admitted, [g + 1 for g in p.ends[1:]])
            requests = [0, 0] + [i for i in range(1, 15) if i != 10]
            self.assertEqual(p.phases[0x00B15D], [admitted[i] for i in requests])
            ready = p.phases[0x00AFF6]
            self.assertEqual(ready, [490, 990, 1493, 1991, 2488, 2986, 3484, 3984, 4484, 4983, 5483,
                                     5981, 6478, 6985, 7477, 7939, 8366])
            self.assertEqual(p.phases[0x00B004], [g + 240 for g in ready])
            down = p.phases[0x00B022]
            self.assertEqual(down, [763, 1262, 1766, 2261, 2761, 3256, 3757, 4257, 4757, 5255, 5755,
                                    6253, 6750, 7258, 7747, 8181, 8608])
            self.assertEqual(p.phases[0x00AF9C], [381] + [g + 120 for g in down[:14]])
            self.assertEqual(p.sent, [961, 1964, 2459, 2961, 3953, 4954, 5953, 6448])
            self.assertEqual(p.releases, [(down[i], 0x0D58 if j == 1 else 0x0D18, int(i in SIZES))
                                          for j, i in enumerate(requests)])


if __name__ == "__main__":
    unittest.main()

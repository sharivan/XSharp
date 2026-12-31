"""X3 USA. Opening visits for the stage 13 Sigma body and two successors.

Run the enemy and small effect walkers. The supplied player stays on the floor
at X=$0740 and ignores the requests at $0A7B. Use a fixed camera, fresh queues,
$1FB2=1, one grant per scan and mapped bit 7 throughout each window job.
Run queued background transfers before the next visit. Omit the separate
projectile walker, hit inputs, physical devices, video timing and audio.
Start each actor independently. The two lethal handoffs are tested separately
in test_x3_sigma_defeat. These counts are relative visits, not video frames.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from native_probe import C, Z, Probe
from test_x3_boot_tail import Retired
from test_x3_boss_defeat import BODY, advance
from test_x3_maoh_exit import MaohText
from test_x3_sigma_defeat import CAP, KAISER, LINKS


def opening_slot(image, actor):
    """Supply the placed $5E or an isolated successor at the same slot."""
    events = placements.decode_directory(image, placements.DIRECTORIES["X3"])[13][2]
    marker, = [e for e in events if e.kind == 3 and e.selector == CAP]
    if (marker.index, marker.x, marker.y) != (30, 1984, 2576):
        raise ValueError("Unexpected stage 13 placement")
    p = Probe(image, db=6)
    for addr, value in ((BODY, 1), (BODY + 5, marker.x), (BODY + 8, marker.y),
                        (0x1E5D, 0x0700), (0x1E60, 0x0A00), (0x1F1F, BODY),
                        (0x09D8, 0x0201), (0x09DD, 0x0740), (0x09E0, 0x0AB7),
                        (0x09F8, 0xB404), (0xC1, 0x1313)):
        p.put(addr, value, 2)
    for addr, value in ((BODY + 10, actor), (0x09FF, 16), (0x1FAE, 13), (0x1FB2, 1),
                        (0x1F18, 6), (0x0A03, 4), (0xD2, 4), (0x09F6, 64)):
        p.put(addr, value)
    p.s = p.word(0x068067)
    for slot in (0x10, 0x30, 0x60):
        p.put(0x36 + slot, p.word(0x068067 + slot // 8), 2)
    p.run(0x008016, stop=(0x008047,), limit=6000)
    return p


def visit(p, t):
    p.d = 0
    if p.word(0xA4) or p.word(0xA6):
        p.run(0x7E2239, stop=(0x7E22CC,), limit=10000)
    p.put(0x09CB, t)
    p.put(0x1F38, 0)
    advance(p, t)


def sigma_opening(p, *, body=BODY, links=LINKS):
    """Run until combat with resource workers and dialogue, starting at visit zero."""
    result = dict(states=[], jobs=[], request=[], cleared=[], links=[], wobble=[], gates=[],
                  awards=[], refill=[], cues=[], releases=[], timer=[], palette=[], queues=[], assembly=[])
    t = -1

    def step():
        nonlocal t
        t += 1
        visit(p, t)
        state = p.byte(body + 1), p.byte(body + 2), p.byte(body + 3)
        if not result["states"] or result["states"][-1][1:] != state:
            result["states"].append((t, *state))
        if p.byte(0xA4):
            result["queues"].append((t, p.byte(0xA4)))
        if 0x0598CA in p.trace:
            result["wobble"].append((t, p.byte(body + 57), p.word(body + 26),
                                     p.word(body + 28), p.word(body + 8)))
        if 0x05996C in p.trace or 0x059ADA in p.trace:
            result["timer"].append((t, p.byte(body + 57)))
        if 0x05998B in p.trace:
            result["gates"].append((t, p.byte(0x40)))
        if 0x0599F5 in p.trace:
            result["assembly"].append((t, p.byte(body + 2), p.byte(body + 17),
                                       p.word(body + 5), p.word(body + 8)))
        if 0x059A37 in p.trace:
            result["links"] = [(i, p.word(i + 10), p.word(i + 62)) for i in links]
        if 0x02FCB1 in p.trace:
            window, = (i for i in range(0x1818, 0x1D18, 32) if p.byte(i) and p.byte(i + 10) == 0x2A)
            result["request"].append((t, window, p.byte(window + 6), p.byte(0x1F3F)))
        if 0x0594CA in p.trace or 0x059AD1 in p.trace:
            result["cleared"].append((t, p.byte(0x1F3F)))
        if t >= 28 and (not result["palette"] or result["palette"][-1][1] != p.byte(0x1F57)):
            result["palette"].append((t, p.byte(0x1F57)))
        if 0x0594E5 in p.trace or 0x059B12 in p.trace:
            result["refill"].append((t, p.byte(body + 57), p.byte(body + 39)))
            if 0x0594F8 in p.trace or 0x059B25 in p.trace:
                result["awards"].append(t)
            if 0x01802B in p.trace:
                result["cues"].append(t)
            if 0x04D169 in p.trace:
                result["releases"].append((t, p.byte(0x0A7B), 0x0084BC in p.trace))
        p.d = 0
        p.run(0x00DA16, stop=(0x00DA23,), limit=30000)

    def service(slot):
        def between():
            step()
            # The scheduler itself executes INC $09CB on the next admission.
            p.put(0x09CB, t - 1)

        start, target = t, p.word(0x32 + slot)
        q = MaohText(p, 0, between)
        q.isolated = slot
        p.put(0x09CB, t - 1)
        q.run(0x0080FB, stop=Retired(q), limit=300000)
        result["jobs"].append((start, slot, target, t, q.admissions, q.s, p.byte(0x30 + slot)))

    while t < 1000:
        step()
        for slot in (0x10, 0x30):
            if p.byte(0x30 + slot):
                service(slot)
        if p.byte(body + 1) == 2:
            return result
    raise ValueError("Opening did not reach combat")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3SigmaOpeningTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_a_lethal_cap_hit_on_either_side_rebuilds_the_same_kaiser_slot(self):
        from test_x3_sigma_defeat import prepare_sigma, sigma_timeline

        # Reuse WRAM across the two existing controlled runs. Supply only
        # the starting side, facing and scheduler stacks of the opening.
        initial = prepare_sigma(self.image, CAP)
        for x, flags in ((2000, 0x29), (1840, 0x69)):
            with self.subTest(x=x):
                p = deepcopy(initial)
                p.put(BODY + 5, x, 2)
                p.put(BODY + 17, flags)
                sigma_timeline(p)
                self.assertEqual((p.byte(BODY + 10), p.word(BODY + 5), p.byte(BODY + 17)),
                                 (KAISER, x, flags))
                for slot in (0x10, 0x30, 0x60):
                    p.put(0x36 + slot, p.word(0x068067 + slot // 8), 2)
                result = sigma_opening(p)
                self.assertEqual(result["assembly"], [(28, 6, 0x39, 1972, 2688)])
                self.assertEqual((p.byte(BODY + 17), p.word(BODY + 5), p.word(BODY + 8)),
                                 (0x39, 1972, 2688))

    def check_refill(self, p, result, start, row):
        expected = [(start + age, 2 - (age & 1),
                     0 if age == 1 else 128 + min(age // 2, 32)) for age in range(1, 67)]
        self.assertEqual(result["refill"], expected)
        self.assertEqual(result["awards"], list(range(start + 2, start + 65, 2)))
        self.assertEqual(result["cues"], result["awards"])
        self.assertEqual(result["releases"], [(start + 66, 0x80, True)])
        self.assertEqual((p.word(BODY), p.word(BODY + 2), p.byte(BODY + 18),
                          p.byte(BODY + 40), p.byte(0x1F57), p.byte(0x1F4F)),
                         (0x0201, 0, 6, row, row, 0))

    def test_cap_entrance_decay_granted_text_and_both_jump_directions(self):
        p = opening_slot(self.image, CAP)
        r = sigma_opening(p)
        self.assertEqual(r["states"], [(0, 0, 2, 0), (1, 0, 4, 0), (2, 0, 4, 2),
                                        (3, 0, 4, 4), (4, 0, 4, 6), (36, 0, 4, 8),
                                        (503, 0, 4, 10), (569, 2, 0, 0)])
        self.assertEqual(r["request"], [(36, 0x1818, 0x32, 128)])
        self.assertEqual(r["jobs"], [(127, 48, 0xE624, 452, 326, 0x1FF, 0)])
        self.assertEqual(r["cleared"], [(503, 0)])
        self.assertEqual(r["palette"], [(28, 31)])
        self.assertEqual(r["queues"][0], (0, 16))
        amplitude, delta, expected = 240, 32, []
        for i in range(1, 33):
            if not i % 8:
                delta //= 2
            if i & 1:
                amplitude -= delta
            y = 2720 + (amplitude if i & 1 else -amplitude)
            expected.append((i + 4, i, amplitude, delta, y))
        self.assertEqual(r["wobble"], expected)
        self.assertEqual((p.word(BODY + 5), p.word(BODY + 8), p.byte(BODY + 54)), (2000, 2720, 2))
        self.check_refill(p, r, 503, 31)
        # Force action $04 at the combat boundary. Its selector is a separate question.
        for sign in (-1, 1):
            q = deepcopy(p)
            q.put(BODY + 2, 4)
            q.put(BODY + 17, 0x29 | (0x40 if sign == 1 else 0))
            visit(q, 570)
            self.assertEqual((q.word(BODY + 2), q.byte(BODY + 59), q.byte(BODY + 15)),
                             (0x0204, 0, 0x81))
            hold = deepcopy(q)
            hold.put(BODY + 15, 0)
            visit(hold, 571)
            self.assertIn(0x059682, hold.trace)
            self.assertNotIn(0x02D6F8, hold.trace)
            self.assertEqual((hold.word(BODY + 5), hold.word(BODY + 8), hold.byte(BODY + 59)),
                             (2000, 2720, 0))
            y = 2720 * 256
            for i in range(1, 11):
                visit(q, 570 + i)
                self.assertIn(0x059619, q.trace)
                self.assertIn(0x059682, q.trace)
                y -= 1536 - 64 * i
                self.assertEqual((q.word(BODY + 5), q.word(BODY + 8) * 256 + q.byte(BODY + 7),
                                  q.word(BODY + 28), q.byte(BODY + 59)),
                                 (2000 + sign * 4 * i, y, 1536 - 64 * i, 1))

    def test_kaiser_jobs_children_text_underflow_and_clocked_palette_before_hp(self):
        p = opening_slot(self.image, KAISER)
        r = sigma_opening(p)
        self.assertEqual(r["states"], [(0, 0, 0, 1), (17, 0, 2, 0), (27, 0, 4, 0),
                                        (28, 0, 6, 0), (29, 0, 8, 0), (89, 0, 10, 0),
                                        (128, 0, 10, 2), (456, 0, 10, 4), (517, 0, 10, 6),
                                        (761, 0, 10, 8), (827, 2, 0, 0)])
        self.assertEqual(r["jobs"], [(0, 16, 0xB51C, 1, 2, 0x17F, 0),
                                     (17, 16, 0xB1FC, 26, 10, 0x17F, 0),
                                     (219, 48, 0xE624, 405, 187, 0x1FF, 0)])
        self.assertEqual(r["gates"], [(t, 2) for t in range(18, 27)])
        self.assertEqual(r["timer"], [(t, 16 - t) for t in range(1, 17)] + [(17, 0)] +
                         [(456 + i, (60 - i) & 255) for i in range(1, 62)])
        self.assertEqual(r["links"], list(zip(LINKS, (0x0444, 0x0044, 0x0244), (BODY,) * 3)))
        self.assertEqual(r["request"], [(128, 0x1838, 0x33, 128)])
        self.assertEqual(r["cleared"], [(456, 0)])
        self.assertEqual(r["palette"], [(28, 32), (517, 0), (520, 1), (760, 3), (827, 32)])
        self.assertEqual((p.word(BODY + 5), p.word(BODY + 8), p.byte(0x1F18)), (1972, 2688, 3))
        self.check_refill(p, r, 761, 32)

    def test_cap_waits_for_worker_floor_and_x_but_does_not_retry_either_full_pool(self):
        p = opening_slot(self.image, CAP)
        visit(p, 0)
        self.assertEqual((p.byte(BODY + 22), p.word(BODY + 39), p.byte(0x1F57), p.byte(0x1F5D)),
                         (0xB1, 0x1F20, 31, 8))
        p.put(0x40, 1)
        visit(p, 1)
        self.assertIn(0x059408, p.trace)
        self.assertEqual((p.word(BODY + 2), p.byte(BODY + 39)), (2, 32))
        p.put(0x40, 0)
        visit(p, 2)
        self.assertEqual((p.word(BODY + 2), p.word(BODY + 5), p.word(BODY + 8),
                          p.word(BODY + 26), p.word(BODY + 28), p.word(BODY + 30),
                          p.word(BODY + 32), p.byte(BODY + 39), p.byte(BODY + 57)),
                         (4, 2000, 0, 240, 32, 2720, 0xED9B, 0, 30))
        p.put(0x0A03, 0)
        visit(p, 3)
        self.assertEqual((p.word(BODY + 2), p.byte(0x0A7B)), (4, 0))
        p.put(0x0A03, 4)
        visit(p, 4)
        self.assertEqual((p.word(BODY + 2), p.byte(0x0A7B)), (0x0204, 0xE6))
        p.put(0x09DD, 0x0742, 2)
        visit(p, 5)
        self.assertEqual((p.word(BODY + 2), p.byte(0x09E9)), (0x0204, 0))
        p.put(0x09DD, 0x0741, 2)
        p.put(0x1F1F, 0, 2)
        visit(p, 6)
        self.assertEqual((p.word(BODY + 2), p.byte(0x09E9), p.word(0x1F1F)), (0x0404, 64, BODY))
        free = deepcopy(p)
        visit(free, 7)
        self.assertEqual((free.word(0x1322), free.word(0x1350)), (0x2C, BODY))
        # Isolate admission by holding owner words nonzero, including only
        # the high byte. Neither of the occupied pools runs in this control.
        for addr in range(0x1318, 0x1518, 64):
            p.put(addr, 0x100, 2)
        visit(p, 7)
        self.assertEqual((p.trace.count(0x02D8E3), p.word(BODY + 2)), (8, 0x0604))
        self.assertNotIn(0x059899, p.trace)
        p.put(0x1318, 0, 2)
        for addr in range(0x1818, 0x1D18, 32):
            p.put(addr, 0x100, 2)
        for t in range(8, 40):
            visit(p, t)
            self.assertNotIn(0x02D8DE, p.trace)
        self.assertEqual((p.trace.count(0x02D85E), p.word(BODY + 2), p.byte(0x1F3F)), (40, 0x0804, 0))
        p.put(0x1818, 0, 2)
        visit(p, 40)
        self.assertEqual((p.word(0x1318), p.word(0x1818), p.word(BODY + 2), p.byte(BODY + 57)),
                         (0, 0, 0x0A04, 2))
        self.assertNotIn(0x02FCB1, p.trace)

    def test_both_refills_compare_for_equality_and_decrement_before_testing_zero(self):
        for pc, write in ((0x0594E5, 0x0594F8), (0x059B12, 0x059B25)):
            p = Probe(self.image, db=6, d=BODY)
            p.put(BODY + 39, 0xA1)
            p.run(pc)
            self.assertEqual((p.byte(BODY + 57), p.byte(BODY + 39)), (255, 0xA1))
            p.put(BODY + 57, 1)
            p.run(pc)
            self.assertIn(write, p.trace)
            self.assertEqual((p.byte(BODY + 57), p.byte(BODY + 39)), (2, 0xA2))

    def test_virus_shadow_pairs_transfers_and_delayed_publication(self):
        p = opening_slot(self.image, 0x60)
        p.put(BODY + 2, 2)
        p.put(0x0894, 0xFFFF, 2)
        visit(p, 0)
        self.assertEqual((p.word(BODY + 5), p.word(BODY + 8), p.word(BODY + 32),
                          p.byte(BODY + 39), p.byte(BODY + 58)), (1920, 2632, 0xEDAF, 64, 126))
        self.assertEqual((p.word(0x0894), p.word(0x0882), p.word(0x0896), p.byte(0xA1),
                          p.word(0xCE), p.byte(0xC1)), (0x0100, 0x7272, 0x1F1F, 1, 0x0909, 0x13))
        self.assertEqual([p.word(i) for i in (0x0302, 0x0304, 0x0306)], [0x1B62] * 3)
        self.assertEqual([p.word(i) for i in (0xA4, 0x501, 0x503, 0x505)], [8, 0x0800, 0x0800, 0xD000])
        for t in range(1, 127):
            visit(p, t)
            self.assertNotIn(0x05A216, p.trace)
            self.assertEqual((p.byte(BODY + 58), p.word(BODY + 2), p.byte(0xA4)),
                             (126 - t, 4 if t < 126 else 6, 0 if t < 126 else 8))
        self.assertEqual([p.word(i) for i in (0x501, 0x503, 0x505)], [0x0C00, 0x0800, 0xD800])
        visit(p, 127)
        self.assertIn(0x05A216, p.trace)
        self.assertEqual((p.word(BODY), p.word(BODY + 2)), (0x0201, 0))

    def test_virus_helper_reuses_one_word_truncates_the_selector_and_wraps_dirty_count(self):
        for selector, value in ((0, 0x1B62), (1, 0), (2, 0x0418), (32, 0x1B62)):
            p = Probe(self.image, db=6, d=BODY, a=selector)
            p.put(0xA1, 0xFF)
            p.run(0x05A28B)
            self.assertEqual([p.word(i) for i in (0x0302, 0x0304, 0x0306)], [value] * 3)
            self.assertEqual((p.x, p.a, p.m, p.ix, p.byte(0xA1), p.p & (Z | C)),
                             ((selector << 3) & 255, value, 8, 8, 0, Z | (C if selector == 32 else 0)))

    def test_kaiser_bg2_write_and_two_color_ranges_need_an_extra_equality_check(self):
        p = Probe(self.image, d=BODY, db=6)
        p.put(BODY + 57, 1)
        p.run(0x059A5E)
        self.assertIn((0x062108, 0x58), p.writes)
        self.assertEqual((p.word(0x1EA2), p.word(0x1EA4), p.byte(BODY + 2)), (76, 0, 10))
        # Supply a one-channel target at the start of each range.
        p.put(0x7FC960, 2, 2)
        p.put(0x7FCAC0, 3, 2)
        p.put(0x1F5F, 0xC0)
        p.put(BODY + 3, 6)
        for t, calls, first, second, done in ((7, 0, 0, 0, 0), (8, 2, 1, 1, 0),
                                               (15, 0, 1, 1, 0), (16, 2, 2, 2, 0),
                                               (24, 2, 2, 3, 1), (32, 1, 2, 3, 3)):
            p.put(0x09CB, t)
            p.run(0x059AF6, limit=12000)
            self.assertEqual((p.trace.count(0x02E016), p.word(0x0320), p.word(0x0480),
                              p.byte(0x1F57), p.byte(0x1F5F), p.byte(BODY + 3)),
                             (calls, first, second, done, 0xC0, 6))
        p.put(0x09CB, 33)
        p.run(0x059AF6)
        self.assertEqual((p.byte(0x1F5F), p.byte(BODY + 3), p.byte(BODY + 57)), (0x40, 8, 2))

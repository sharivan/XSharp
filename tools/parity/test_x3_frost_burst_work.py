"""Check $01:A80E and all four effect searches before the fragment dispatch."""
import os
import unittest

from native_probe import Probe
from test_x2_airborne_buster_work import cost
from test_x3_task_resume import asm
from x3_task_work import CameraTrace


def impact(image, page, routine, mask, *, timeout=False):
    p = Probe(image, d=page, db=6)
    for offset, value in ((0, 1), (1, routine), (2, 10 if timeout else 2), (5, 88), (8, 81),
                          (10, 13), (14, 1), (16, 255), (17, 0x66), (22, 16), (27, 4), (56, 255)):
        p.put(page + offset, value)
    if timeout:
        p.put(page + 59, 2)
    p.put(0xA82, 255)
    p.put(0x9D6, 0xFF55, 2)
    for slot in range(40):
        p.put(0x1818 + 32 * slot, (mask >> slot) & 1)
    p.trace = CameraTrace(p)
    p.run(0x01A672, limit=3000)
    clocks = [cost(*op, dest) for op, dest in zip(p.trace.operations, p.trace[1:] + [p.pc])]
    if timeout:
        assert not p.trace.visibility.calls and 0x04C0F7 not in p.trace
        start = stop = 0
    else:
        (start, stop, _), = p.trace.visibility.calls
    used = tuple(i for i in range(40) if p.byte(0x1818 + 32 * i) and not (mask >> i) & 1)
    return (p.trace.count(0x02D859), used, p.byte(0xA82), p.word(0x9D6),
            p.byte(page + 1), p.byte(page + 2), sum(clocks) - sum(clocks[start:stop]))


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3FrostBurstWork(unittest.TestCase):
    def test_ground_timeout_bypasses_visibility_and_floor_checks(self):
        image = asm.load_game("X3")
        for used, ordinary, aligned in ((0, 8128, 7966), (2, 9520, 9358),
                                        (37, 32920, 32788), (40, 31084, 31042)):
            slots = tuple(range(used, min(40, used+4)))
            for page, cycles in ((0x1118, ordinary), (0x1100, aligned)):
                self.assertEqual((4, slots, (255 + len(slots)) & 255, 0xFF55, 10, 10, cycles),
                                 impact(image, page, 2, (1 << used) - 1, timeout=True))

    def test_charged_parent_waits_for_fragments_before_releasing_the_arm(self):
        image = asm.load_game("X3")
        for page in (0x10D8, 0x1100, 0x1118):
            for fragments, phase, aligned, unaligned in ((4, 0, 208, 220), (1, 0, 208, 220), (0, 1, 240, 258)):
                with self.subTest(page=page, fragments=fragments):
                    p = Probe(image, d=page, db=6)
                    for offset, value in ((0, 1), (1, 10), (10, 22), (14, 1), (17, 38),
                                          (22, 16), (23, 53), (32, 202), (33, 186), (39, 255)):
                        p.put(page+offset, value)
                    p.put(0x0A82, fragments)
                    p.put(0x1F35, 1)
                    p.trace = trace = CameraTrace(p)
                    p.run(0x01BAC8, limit=1200)
                    cycles = sum(cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc]))
                    self.assertEqual(unaligned if page & 255 else aligned, cycles)
                    self.assertEqual((10, phase, 1), (p.byte(page+1), p.byte(page+2), p.byte(0x1F35)))
                    self.assertNotIn(0x04CC0E, trace)

    def test_charged_ice_releases_each_slot_after_phase_zero(self):
        image = asm.load_game("X3")
        for page, family in ((0x10D8, 22), (0x1118, 33)):
            p = Probe(image, d=page, db=6)
            for offset, value in ((0, 1), (1, 10), (2, 1), (10, family), (14, 1), (17, 38)):
                p.put(page+offset, value)
            p.put(0x1F35, 2)
            p.put(0xA55, 2)
            p.trace = trace = CameraTrace(p)
            p.run(0x01BAC8, limit=1200)
            clocks = sum(cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc]))
            self.assertEqual((538, 0, 1, 1), (clocks, p.byte(page), p.byte(0x1F35), p.byte(0xA55)))

    def test_expiry_reserves_four_fragments_before_the_detached_gun_lookup(self):
        image = asm.load_game("X3")
        for routine, used, pose, right, parent, child, x, y in (
                (2, 2, 50, True, 10544, 5146, 114, 86), (6, 9, 59, False, 15670, 5064, 67, 91),
                (2, 2, 59, True, 10544, 5128, 133, 91), (2, 2, 50, False, 10544, 5082, 86, 86)):
            p = Probe(image, d=0x10D8, db=6)
            for offset, value in ((0, 1), (1, routine), (2, 4), (5, 110), (8, 89), (10, 22),
                                  (14, 129), (17, 102 if right else 38), (23, 53), (58, 1)):
                p.put(0x10D8+offset, value)
            for address, value in ((0x1F35, 1), (0xA55, 1), (0x9E9, 98 if right else 34),
                                   (0x9EF, pose), (0x9DD, 100), (0x9E0, 90), (0x9D6, 255), (0x9D7, 255)):
                p.put(address, value)
            for i in range(used):
                p.put(0x1818 + 32*i, 1)
            for page, expected in ((0x10D8, parent), (0x1118, child)):
                p.d = page
                p.p |= 0x10  # The actor dispatcher enters with 8-bit indexes.
                p.trace = trace = CameraTrace(p)
                p.run(0x01BAC8, limit=12000)
                clocks = sum(cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc]))
                self.assertEqual(expected, clocks)
                if page == 0x10D8:
                    self.assertEqual(4, trace.count(0x02D859))
                    self.assertLess(trace.index(0x01BD9E), trace.index(0x01BD43))
                    self.assertNotIn(0x04CC0E, trace)
                    self.assertEqual((4, 1, 1), (p.byte(0xA82), p.byte(0x1F35), p.byte(0xA55)))
            self.assertEqual((2, 2, 33, 12, x, y), (p.byte(0x1F35), p.byte(0xA55), p.byte(0x1122),
                                                    p.byte(0x111A), p.byte(0x111D), p.byte(0x1120)))

    def test_sliding_ice_only_allocates_and_accelerates_on_the_eighth_tick(self):
        image = asm.load_game("X3")
        page = 0x1118
        for mask, target, work in ((0, 0, 1472), (5, 1, 1646), (63, 6, 2516),
                                   ((1 << 39) - 1, 39, 8258), ((1 << 40) - 1, None, 7792)):
            for right in (False, True):
                for phase in range(8):
                    p = Probe(image, d=page, db=6)
                    p.put(page + 17, 0x66 if right else 0x26)
                    p.put(page + 26, 256, 2)
                    p.put(page + 28, 0xFC00, 2)
                    p.put(0x9CC, phase)
                    for i in range(40):
                        p.put(0x1818 + 32 * i, mask >> i & 1)
                    p.trace = trace = CameraTrace(p)
                    p.run(0x01BCBE, stop=(0x01BCDB,), limit=3000)
                    actual = sum(cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc]))
                    self.assertEqual(130 if phase else work + 32 * right, actual)
                    self.assertEqual(0, p.word(page + 28))
                    self.assertEqual(256 if phase else 768 if right else 0xFD00, p.word(page + 26))
                    allocated = [i for i in range(40) if not (mask >> i & 1) and p.byte(0x1818 + 32 * i)]
                    self.assertEqual([] if phase or target is None else [target], allocated)
                    if allocated:
                        self.assertEqual(page, p.word(0x1818 + 32 * target + 12))

    def test_ice_trail_follows_integer_pixels_before_retiring(self):
        image = asm.load_game("X3")
        for page in (0x1818, 0x18D8, 0x1CF8):
            p = Probe(image, d=page, db=6)
            for offset, value in ((0, 0x88), (2, 18), (4, 66), (7, 33), (10, 16), (16, 63), (17, 0x66)):
                p.put(page + offset, value)
            p.put(page + 12, 0x1118, 2)
            for tick, expected in enumerate((1628, 1598, 2172, 1598, 2172, 1598, 2172, 658)):
                p.put(0x111D, 100 + tick, 2)
                p.put(0x1120, 101, 2)
                p.put(page + 14, 0)
                p.trace = trace = CameraTrace(p)
                p.run(0x02F263, limit=2000)
                cycles = sum(cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc]))
                self.assertEqual(expected, cycles)
                self.assertEqual((66, 33), (p.byte(page + 4), p.byte(page + 7)))
                self.assertEqual(tick < 7, bool(p.byte(page)))
                self.assertEqual(0 < tick < 7, bool(p.byte(page + 14)))
                if tick:
                    self.assertEqual((100 + tick, 101), (p.word(page + 5), p.word(page + 8)))

    def test_surviving_shell_allocates_impact_then_four_pieces_on_the_next_visit(self):
        image = asm.load_game("X3")
        page, ice = 0x0D58, 0x1118
        for used, release, shell_cycles in ((0, False, 13692), (6, False, 17868),
                                            (6, True, 16998), (35, False, 38052)):
            for gap in (24, 29, 34):
                p = Probe(image, d=page, db=6)

                def fields(base, values):
                    for offset, value in values.items():
                        p.put(base + offset, value)

                def visit(actor, entry):
                    p.d = actor
                    p.trace = trace = CameraTrace(p)
                    p.run(entry, limit=5000)
                    return sum(cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc]))

                fields(page, {0: 1, 1: 2, 5: 120, 8: 100, 10: 17, 14: 129, 16: 45, 17: 45, 19: 3,
                              20: 3, 21: 145, 22: 32, 23: 132, 24: 128, 32: 195, 33: 189, 38: 2,
                              39: 12, 40: 2, 41: 24, 42: 17, 43: 4, 44: 128, 46: 59, 57: 2})
                fields(0x10D8, {0: 1, 1: 10, 10: 22, 48: 180})
                fields(ice, {0: 1, 1: 2, 2: 12, 5: 120 - gap, 8: 108, 10: 33, 14: 129, 16: 255,
                             17: 102, 22: 16, 23: 151, 27: 3, 32: 216, 33: 186, 39: 3, 58: 125})
                for i in range(used):
                    p.put(0x1818 + i * 32, 1)
                self.assertEqual(13578, visit(page, 0x07B68F))
                self.assertEqual((8, 0x83, 1), (p.byte(page + 2), p.byte(page + 39), p.byte(ice + 48)))
                self.assertEqual(1132 + 174 * used, visit(ice, 0x01BAC8))
                self.assertIn(0x01BD19, p.trace)
                self.assertNotIn(0x01BCFE, p.trace)
                impact = 0x1818 + 32 * used
                self.assertEqual(9, p.byte(impact + 10))
                self.assertEqual(2966, visit(impact, 0x01F4DE))

                # A previous ice fragment may retire in the late effects pass.
                if release:
                    p.put(impact - 32, 0)
                p.put(page + 39, 3)
                self.assertEqual(shell_cycles, visit(page, 0x07B68F))
                self.assertEqual(6, p.byte(page + 2))
                slots = [i for i in range(40) if p.byte(0x1822 + 32 * i) == 0x2B]
                self.assertEqual([used - 1, used + 1, used + 2, used + 3] if release
                                 else list(range(used + 1, used + 5)), slots)

    def test_vacancies_and_saturation(self):
        image = asm.load_game("X3")
        for mask, added, ordinary, aligned in (
                (0, (0, 1, 2, 3), 10372, 10042),
                (3, (2, 3, 4, 5), 11764, 11434),
                (0x5555555555, (1, 3, 5, 7), 12112, 11782),
                ((1 << 36) - 1, (36, 37, 38, 39), 35428, 35098),
                ((1 << 37) - 1, (37, 38, 39), 35164, 34864),
                ((1 << 38) - 1, (38, 39), 34726, 34456),
                ((1 << 39) - 1, (39,), 34114, 33874),
                ((1 << 40) - 1, (), 33328, 33118)):
            for page, work in ((0x10D8, ordinary), (0x1100, aligned)):
                for routine in (4, 6):
                    with self.subTest(page=page, mask=mask, routine=routine):
                        actual = impact(image, page, routine, mask)
                        self.assertEqual((4, added, (255 + len(added)) & 255, 0xFF55, 2, 4, work), actual)

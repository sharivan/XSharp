"""Isolated X3 USA controls for the two player dispatches and the common return."""
import os
import unittest

from native_probe import Probe
from x3_player_action import PlayerActionTrace
from x3_task_work import CameraTrace, asm, cost


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class PlayerActionChecks(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_sparse_shoulder_lists_and_return_with_both_buttons(self):
        for old, held, edge, full, arms, new, scan, guards in (
            (0, 32, 32, 0, 2, 16, 25990, 530),
            (16, 32, 32, 0, 2, 14, 22120, 438),
            (14, 16, 16, 1, 2, 16, 19104, 848),
            (16, 48, 32, 1, 2, 0, 12546, 438),
            (16, 48, 32, 1, 0, 0, 12484, 438),
        ):
            p = Probe(self.image, d=0x9D8, db=6, s=0x130)
            for offset, value in ((0x33, old), (0x36, held), (0x37, 64*full), (0x3A, edge),
                                  (0x57, 201*full), (0x58, 10*full), (0x5B, 1), (0x7E, 64),
                                  (0x8E, 2*full), (0x8F, 2)):
                p.put(p.d + offset, value)
            p.put(0x1FC8, 0x59)
            p.put(0x1FCA, 0x40)
            p.put(0x1FD1, arms)
            p.trace = trace = CameraTrace(p)
            p.run(0x04804B, stop=(0x048054,), limit=6000)
            costs = [cost(*op, dest) for op, dest in zip(trace.operations, trace[1:] + [p.pc])]
            split = trace.index(0x04804E)
            self.assertEqual((p.byte(p.d+0x33), p.byte(p.d+0x5B), trace.count(0x00872F)),
                             (new, full, int(new != 0)))
            self.assertEqual((sum(costs[:split]), sum(costs[split:])), (scan, guards))

    def test_dash_reaches_the_charge_lock_only_below_the_shot_limit(self):
        for slots in (1, 2):
            for pressed in (0, 64):
                p = Probe(self.image, d=0x9D8, db=6, s=0x130)
                for offset, value in ((2, 20), (3, 1), (0x33, 14), (0x35, slots), (0x37, pressed | 1),
                                      (0x3B, pressed), (0x50, 255), (0x67, 2), (0x7D, slots), (0x7E, 64)):
                    p.put(p.d + offset, value)
                p.put(0x1FC8, 0x59)
                p.trace = trace = CameraTrace(p)
                p.run(0x048A60, stop=(0x048A6F,), limit=1000)
                work = sum(cost(*op, dest) for op, dest in zip(trace.operations, trace[1:] + [p.pc]))
                self.assertEqual(114 if not pressed else 530 if slots == 2 else 764, work)
                self.assertEqual(bool(pressed and slots == 1), 0x04A361 in trace)
                self.assertEqual(slots, p.byte(p.d+0x35))

    def visit(self, fields):
        p = Probe(self.image, d=0x9D8, db=6, s=0x130)
        # Ground walk, held fire, ordinary arms, no script transition.
        values = {1: 2, 2: 4, 3: 2, 0x13: 4, 0x1A: 0x78, 0x1B: 1, 0x27: 21, 0x2E: 0x3B,
                  0x33: 14, 0x37: 0x41, 0x50: 0xFF, 0x57: 69, 0x58: 4, 0x5A: 4, 0x5B: 4,
                  0x5E: 4, 0x69: 0x40, 0x7E: 0x40, 0x1FD1: 0xDA, 0x1FD2: 22}
        for offset, value in (values | fields).items():
            p.put(p.d+offset if offset < 0x100 else offset, value)
        p.trace = trace = CameraTrace(p)
        p.run(0x048054, stop=(0x048059,), limit=10000)
        # The observer needs $8059 to sample the result, but this call
        # ends before its execution and thus excludes the crossing check.
        p.executed[p.pc, p.p & 0x30] = asm.decode(p.image, p.pc, p.m, p.ix)
        trace.append(p.pc)
        clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [0x04B180])]
        return trace, clocks, trace.services(clocks, [(0, len(trace)-1)], [])

    def test_dash_jump_starts_the_dash_cell_but_preserves_the_first_vertical_impulse(self):
        for action, gate in ((0, 52), (4, 116)):
            t, clocks, _ = self.visit({2: action, 0x11: 98, 0x1A: 0, 0x1B: 0, 0x2B: 4, 0x36: 128,
                                       0x37: 129, 0x3A: 128, 0x3B: 128, 0x57: 0, 0x58: 0,
                                       0x5E: 4, 0x6F: 80, 0x9CC: 93, 0x9DD: 100, 0x9E0: 100})
            self.assertEqual(gate, sum(clocks[t.index(0x04A93F):t.index(0x04A952)]))
            self.assertEqual(3750, sum(clocks[t.index(0x048A29):t.index(0x048A5D)]))
            self.assertEqual((54, 6, 1363), (t.cpu.byte(0x09EF) & 127, t.cpu.word(0x09DA), t.cpu.word(0x09F4)))
            self.assertNotIn(0x04B862, t)

    def test_dash_leaves_the_ledge_before_starting_the_fall(self):
        for budget, expected in ((4, 1206), (6, 1142)):
            t, clocks, _ = self.visit({2: 20, 3: 1, 0x11: 0x62, 0x13: 1, 0x17: 56, 0x1A: 117,
                                      0x1B: 3, 0x2E: 0, 0x36: 128, 0x37: 65, 0x55: 16,
                                      0x5E: 0, 0x6F: 80, 0x75: budget, 0x9CC: 159})
            work = sum(clocks[t.index(0x048241)+1:t.index(0x048244)])
            self.assertEqual((expected, 8, 56, 1), (work, t.cpu.word(0x09DA),
                                                    t.cpu.byte(0x09EF) & 127, t.cpu.byte(0x09EB)))
            self.assertNotIn(0x04B862, t)

    def test_ceiling_changes_action_one_visit_before_gravity(self):
        fields = {0x11: 0x22, 0x13: 1, 0x17: 23, 0x1A: 0x8B, 0x1B: 0xFC, 0x1C: 0x93, 0x1D: 4,
                  0x1E: 64, 0x36: 128, 0x37: 0x82, 0x55: 16, 0x5C: 0x75, 0x5D: 3, 0x5F: 128,
                  0x60: 250, 0x69: 0, 0x6F: 80, 0x57: 0, 0x58: 0}
        for action, phase, contact, expected in (
                (6, 2, 8, (550, 8, 1171, 23, 1)), (8, 0, 0, (6286, 0x208, 0xFFC0, 25, 3))):
            t, clocks, _ = self.visit(fields | {2: action, 3: phase, 0x5E: contact})
            work = sum(clocks[t.index(0x048241)+1:t.index(0x048244)])
            self.assertEqual(expected, (work, t.cpu.word(0x09DA), t.cpu.word(0x09F4),
                                        t.cpu.byte(0x09EF) & 127, t.cpu.byte(0x09EB)))
            self.assertEqual(not contact, 0x04B86C in t)

    def test_ordinary_walk_keeps_charged_and_idle_paths_separate(self):
        for fields, expected, timer, charge in (
                ({}, 5510, 70, 4), ({0x57: 79}, 5626, 80, 6), ({0x57: 255}, 5510, 0, 4),
                ({0x58: 6, 0x57: 139}, 5888, 140, 8), ({0x37: 1, 0x58: 0}, 5368, 0, 0)):
            with self.subTest(fields=fields):
                _, _, sweep = self.visit(fields)
                self.assertEqual(expected, sweep["Motion"]["Other"])
                action = sweep["Action"]
                self.assertEqual(0, action["Other"])
                self.assertEqual((timer, charge), (action["Prepare"]["TimerAfter"], action["Prepare"]["LevelAfter"]))
                self.assertEqual(0, action["AfterAC"])

    def test_full_charge_holds_rewrite_the_counter_only_on_the_ordinary_path(self):
        # The palette and the dash terrain reads have their own clocks.
        # Include both indexed JSRs in the preparation interval.
        for timer in (0, 1, 199, 200, 201, 202, 255):
            for start in (False, True):
                with self.subTest(timer=timer, start=start):
                    fields = {0x58: 10, 0x57: timer, 5: 20, 8: 40, 0x11: 0x62}
                    if start:
                        fields.update({0x36: 128, 0x3A: 128})
                    trace, clocks, _ = self.visit(fields)
                    self.assertIn(0x04AD32, trace)
                    self.assertEqual((10, 201), (trace.cpu.byte(0x0A30), trace.cpu.byte(0x0A2F)))
                    begin, select, palette, resume = (trace.index(pc) for pc in
                        (0x048054, 0x048241, 0x04AF13, 0x04AB6A))
                    terrain = PlayerActionTrace.terrain(trace, clocks, begin, select,
                                                         (0x04CA04, 0x04CA20) if start else ())
                    self.assertIsNotNone(terrain)
                    work = sum(clocks[begin:palette]) + sum(clocks[resume:select+1]) - terrain
                    self.assertEqual(4770 if start else 3192, work)
        for blocked in ({0x7D: 1}, {0x33: 0x12}):
            trace, _, _ = self.visit({0x58: 10, 0x57: 200} | blocked)
            self.assertNotIn(0x04AD32, trace)
            self.assertEqual(200, trace.cpu.byte(0x0A2F))
        released, _, _ = self.visit({0x58: 10, 0x57: 200, 0x37: 1})
        self.assertNotIn(0x04AD32, released)
        self.assertEqual(0, released.cpu.byte(0x0A30))

    def test_charged_shield_is_submitted_on_both_weapon_passes(self):
        for phase, stock, release in ((8, 1, 7764), (10, 2, 7816)):
            for right in (0, 64):
                t, costs, _ = self.visit({5: 100, 8: 100, 0x11: right | 0x22, 0x17: 7, 0x14: 0x12,
                                          0x15: 0xCF, 0x31: 0x45, 0x32: 0xCE, 0x37: 1 if right else 2,
                                          0x57: 173 if stock == 1 else 201, 0x58: phase, 0x5B: 1,
                                          0x69: right, 0x67: 2, 0x8E: stock, 0x8F: stock, 0x1FC8: 0x59})
                self.assertEqual(release, sum(costs[t.index(0x04AB6A):t.index(0x04820A)]))
                self.assertEqual(7316, sum(costs[t.index(0x04A32F):t.index(0x048410)]))
                p = t.cpu
                self.assertEqual((0, 0, 0, 22), tuple(p.byte(a) for a in (0xA30, 0xA66, 0xA67, 0x10E2)))
                p.d = 0x10D8
                for ticks, entry, left in ((3, 0x01BB21, 7660), (2, 0x01BBDB, 2742)):
                    p.trace = trace = CameraTrace(p)
                    p.run(0x01BAC8, limit=4500)
                    clocks = sum(cost(*op, dest) for op, dest in zip(trace.operations, trace[1:] + [p.pc]))
                    self.assertEqual(left + (32 if right else 0), clocks)
                    self.assertIn(entry, trace)
                    self.assertEqual(1, trace.count(0x02D636))
                    self.assertEqual((1, 41, ticks), (p.byte(0x1F35), p.byte(0x10EF), p.byte(0x10EB)))

    def test_releasing_full_stock_binds_the_ground_arm_before_the_first_tick(self):
        for right in (0, 64):
            t, c, _ = self.visit({2: 0, 0x1A: 0, 0x1B: 0, 0x33: 0, 0x37: 0, 0x57: 201, 0x58: 10,
                                  0x8E: 2, 0x8F: 2, 0x69: right, 0x11: right | 0x22,
                                  0x1FCA: 64, 0x1FC8: 64, 0x1FB2: 1})
            release, restore, back, tap, arm, end = (t.index(pc) for pc in
                (0x04AB6A, 0x04B6D6, 0x04AD3B, 0x04A8C8, 0x0493FC, 0x048244))
            self.assertEqual((1396, 5630, 774, 3060), (sum(c[release:restore]), sum(c[restore:back]),
                                                       sum(c[back:tap]), sum(c[arm:end])))
            self.assertEqual((0x024A, 82, 1), (t.cpu.word(0x09DA), t.cpu.byte(0x09EF) & 127, t.cpu.byte(0x09EB)))
            self.assertEqual(0, t.cpu.byte(0x0A30))

    def test_ground_dash_resets_all_armor_controls_before_the_follower_pass(self):
        for start in (False, True):
            for left in (False, True):
                with self.subTest(start=start, left=left):
                    markers = {0x0AE9: 1, 0x0B09: 2, 0x0B29: 255}
                    fields = {5: 20, 8: 40, 0x11: 0x22 if left else 0x62,
                              0x37: 0x42 if left else 0x41, 0x69: 0 if left else 64}
                    if start:
                        fields.update({0x36: 128, 0x3A: 128})
                    trace, _, _ = self.visit(fields | markers)
                    for pc, (address, value) in zip((0x04A680, 0x04A683, 0x04A686), markers.items()):
                        self.assertEqual(start, pc in trace)
                        self.assertEqual(0 if start else value, trace.cpu.byte(address))

    def test_ground_dash_checks_both_sides_only_during_the_first_step(self):
        sides = (0x04CA94, 0x04CAAA, 0x04CAC0) * 2
        for action, work in ((0, 4012), (2, 6680), (4, 4076)):
            for facing in (34, 98):
                for left in (False, True):
                    with self.subTest(action=action, facing=facing, left=left):
                        trace, clocks, _ = self.visit({
                            2: action, 3: 2, 5: 20, 8: 40, 17: facing, 23: 81,
                            26: 0, 27: 255 if facing == 34 else 1, 0x36: 128, 0x37: 2 if left else 1,
                            0x3A: 128, 0x4E: 3, 0x50: 255, 0x57: 201, 0x58: 0, 0x69: 0 if left else 64,
                            0x6F: 0x50, 0x7D: 1, 0x9CC: 3, 0x1F35: 1})
                        start, palette, resume, select, end = (trace.index(pc) for pc in
                            (0x048054, 0x04AF13, 0x04AB6A, 0x048241, 0x048244))
                        probes = (sides if action == 2 else ()) + (0x04CA04, 0x04CA20)
                        terrain = PlayerActionTrace.terrain(trace, clocks, start, select, probes)
                        self.assertIsNotNone(terrain)
                        self.assertEqual(work + 24 * (facing == 34),
                                         sum(clocks[start:palette]) + sum(clocks[resume:select+1]) - terrain)
                        self.assertEqual(6042 if left else 5984, sum(clocks[select:end]))
                        self.assertEqual(54, trace.cpu.byte(0x9EF) & 127)
                        self.assertEqual((-885 if left else 885) & 65535, trace.cpu.word(0x9F2))

    def test_dash_entry_uses_the_old_facing_before_selecting_its_heading(self):
        for carried in (False, True):
            for facing_left in (False, True):
                for left in (False, True):
                    with self.subTest(carried=carried, facing_left=facing_left, left=left):
                        fields = {5: 20, 8: 40, 0x11: 0x22 if facing_left else 0x62,
                                  0x36: 128, 0x37: 2 if left else 1, 0x3A: 128,
                                  0x57: 0, 0x58: 0, 0x69: 0 if left else 64, 0x9CC: 3}
                        if carried:
                            fields.update({0x50: 18, 0x57: 201, 0x6F: 0, 0x7D: 1, 0x1F35: 1})
                        trace, clocks, _ = self.visit(fields)
                        self.assertEqual(facing_left, 0x04C9EF in trace)
                        self.assertEqual(left, 0x04AF7B in trace)
                        self.assertEqual(carried, 0x04AB60 in trace)
                        self.assertEqual(carried, 0x04A5E0 in trace)
                        begin, select, palette, resume, end = (trace.index(pc) for pc in
                            (0x048054, 0x048241, 0x04AF13, 0x04AB6A, 0x048244))
                        terrain = PlayerActionTrace.terrain(trace, clocks, begin, select,
                                                             (0x04CA04, 0x04CA20))
                        self.assertIsNotNone(terrain)
                        prepare = sum(clocks[begin:palette]) + sum(clocks[resume:select+1]) - terrain
                        self.assertEqual((4076 if carried else 4678) + 24 * facing_left, prepare)
                        move, moved, tick, ticked = (trace.index(pc, select, end) for pc in
                            (0x02D7F3, 0x04B866, 0x04B94A, 0x04B8FF))
                        body = sum(clocks[select+1:move]) + sum(clocks[moved:tick]) + sum(clocks[ticked:end])
                        self.assertEqual(5316 + 60 * carried + 52 * left, body)

    def test_carried_dash_marker_uses_the_same_ground_spark_search(self):
        for occupied in (0, 3, 7, 8, 40):
            for marker in (False, True):
                with self.subTest(occupied=occupied, marker=marker):
                    fields = {2: 0x14, 3: 1, 5: 20, 8: 40, 0x0F: 0x42 if marker else 1,
                              0x11: 0x62, 0x13: 1, 0x14: 0x74 if marker else 0x71, 0x15: 0xD0,
                              0x17: 0xBA if marker else 0x3A, 0x36: 128, 0x37: 1, 0x50: 18,
                              0x52: 8, 0x57: 201, 0x58: 0, 0x69: 64, 0x6F: 0, 0x75: 1,
                              0x7D: 1, 0x09CC: 3, 0x1F35: 1}
                    fields.update({0x1818 + 32 * i: 1 for i in range(occupied)})
                    trace, clocks, _ = self.visit(fields)
                    begin, end = (trace.index(pc) for pc in (0x048AA8, 0x048AB1))
                    work = 7364 if occupied == 40 else 730 + 174 * occupied
                    self.assertEqual(52 + (work if marker else 0), sum(clocks[begin:end]))
                    self.assertEqual(59 if marker else 58, trace.cpu.byte(0x09EF) & 127)
                    spawned = [page for page in range(0x1818, 0x1D18, 32)
                               if trace.cpu.word(page + 10) == 0x010B]
                    self.assertEqual([0x1818 + 32 * occupied] if marker and occupied < 40 else [], spawned)

    def test_walk_lead_in_releases_without_moving_and_can_restore_the_firing_strip(self):
        # Entry, entry as the firing timer clears, an ordinary step
        # and the final decrement of +4E. The latter skips both services.
        for start, arm, count, ticks, right, left in (
                (True, False, 0, 59, 4410, 4394), (True, True, 0, 1, 5550, 5534),
                (False, False, 4, 7, 1722, 1674), (False, False, 1, 4, 882, 828)):
            for facing_left in (False, True):
                with self.subTest(start=start, arm=arm, count=count, facing_left=facing_left):
                    speed = 0 if start else -256 if facing_left else 256
                    trace, clocks, _ = self.visit({
                        2: 2, 3: 0 if start else 2, 5: 20, 8: 40, 0x0F: 128 if arm or not start else 0,
                        0x11: 0x22 if facing_left else 0x62, 0x13: ticks, 0x14: 0x4E if arm else 0xBD if start else 0x13,
                        0x15: 0xCF if arm else 0xCE if start else 0xD0, 0x17: 0xB2 if arm else 0 if start else 81,
                        0x1A: 0, 0x1B: speed >> 8 & 255, 0x37: 2 if facing_left else 1, 0x4E: count,
                        0x50: 0 if arm else 255, 0x57: 0, 0x58: 0, 0x69: 0 if facing_left else 64,
                        0x6F: 0 if arm else 80, 0x75: 0 if arm else 6, 0x09CC: 3})
                    begin, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                    self.assertEqual(left if facing_left else right, sum(clocks[begin+1:end]))
                    self.assertEqual(4 if count == 1 else 2, trace.cpu.byte(0x09DA))
                    self.assertEqual(4 if start else count-1, trace.cpu.byte(0x0A26))
                    self.assertEqual(81, trace.cpu.byte(0x09EF) & 127)
                    self.assertEqual(8 if arm else 7 if start else ticks - (count != 1), trace.cpu.byte(0x09EB))
                    self.assertEqual(count != 1, 0x02D7F3 in trace)
                    self.assertEqual(count != 1 and not arm, 0x04B94A in trace)
                    self.assertEqual(start + arm, trace.count(0x04B967))

    def test_carried_jump_steers_twice_only_on_entry(self):
        for left in (False, True):
            for first, ticks, vy, work in ((True, 1, 1363, 6492 if left else 6528),
                                           (False, 3, 1299, 3306 if left else 3320),
                                           (False, 1, 1171, 3880 if left else 3894)):
                with self.subTest(left=left, first=first, ticks=ticks):
                    speed = -885 if left else 885
                    vx = 0 if first else speed
                    trace, clocks, _ = self.visit({
                        2: 6, 3: 0 if first else 2, 5: 20, 8: 40, 0x0F: int(first), 0x11: 34 if left else 98,
                        0x13: ticks, 0x14: 0x71 if first else 0xD3, 0x15: 0xD0 if first else 0xCF,
                        0x17: 58 if first else 32, 0x1A: vx & 255, 0x1B: vx >> 8 & 255,
                        0x1C: vy & 255, 0x1D: vy >> 8, 0x1E: 64, 0x20: 4, 0x21: 0xB4, 0x2E: 0, 0x2F: 8,
                        0x37: 130 if left else 129, 0x50: 19, 0x57: 0, 0x58: 0, 0x5C: 117, 0x5D: 3,
                        0x5F: 128, 0x60: 250, 0x69: 0 if left else 64, 0x6F: 0, 0x75: 1, 0x7D: 1, 0x1F35: 1})
                    begin, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                    self.assertEqual(work, sum(clocks[begin+1:end]))
                    self.assertEqual(1 + first, trace.count(0x04AFA6))
                    self.assertEqual(first, 0x04B967 in trace)
                    self.assertEqual((speed & 65535, vy-64), (trace.cpu.word(0x09F2), trace.cpu.word(0x09F4)))
                    self.assertEqual(33 if not first and ticks == 1 else 32, trace.cpu.byte(0x09EF) & 127)

    def test_stationary_shield_rechecks_steering_on_the_first_fall(self):
        for left in (False, True):
            for direction in (0, 1, 2):
                for vy, held in ((147, False), (-45, True), (-45, False), (19, True)):
                    with self.subTest(left=left, direction=direction, vy=vy, held=held):
                        trace, clocks, _ = self.visit({
                            2: 6, 3: 2, 5: 20, 8: 40, 0x0F: 130, 0x11: 34 if left else 98,
                            0x13: 2, 0x14: 0xD9, 0x15: 0xCF, 0x17: 34, 0x1A: 0, 0x1B: 0,
                            0x1C: vy & 255, 0x1D: vy >> 8 & 255, 0x1E: 64, 0x20: 4, 0x21: 0xB4,
                            0x2E: 0, 0x2F: 8, 0x37: 128 * held + direction, 0x50: 19, 0x57: 0,
                            0x58: 0, 0x5C: 117, 0x5D: 3, 0x5E: 0, 0x5F: 128, 0x60: 250,
                            0x69: 0 if left else 64, 0x6F: 0, 0x75: 1, 0x7D: 1, 0x1F35: 1})
                        begin, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                        fall = vy < 0 or not held
                        work = ((7318 + 32 * left, 7702, 7698)[direction] - 68 * (vy < 0)
                                if fall else (3168, 3360, 3346)[direction])
                        self.assertEqual(work, sum(clocks[begin+1:end]))
                        self.assertEqual(vy < 0, 0x0484A4 in trace)
                        self.assertEqual(fall, 0x04A680 in trace)
                        self.assertEqual(1 + fall, trace.count(0x04AFA6))
                        self.assertEqual((0, 885, -885)[direction] & 65535, trace.cpu.word(0x09F2))
                        self.assertEqual(65472 if fall else 65491, trace.cpu.word(0x09F4))

    def test_carried_jump_release_cancels_before_the_fall_integrator(self):
        for left in (False, True):
            for magnitude in (376, 885):
                with self.subTest(left=left, magnitude=magnitude):
                    speed = -magnitude if left else magnitude
                    trace, clocks, _ = self.visit({
                        2: 6, 3: 2, 5: 20, 8: 40, 0x0F: 1, 0x11: 34 if left else 98,
                        0x13: 3, 0x14: 0xD6, 0x15: 0xCF, 0x17: 33, 0x1A: speed & 255,
                        0x1B: speed >> 8 & 255, 0x1C: 19, 0x1D: 4, 0x1E: 64, 0x20: 4, 0x21: 0xB4,
                        0x2E: 0, 0x2F: 8, 0x37: 2 if left else 1, 0x50: 19, 0x57: 0, 0x58: 0,
                        0x5C: magnitude & 255, 0x5D: magnitude >> 8, 0x5E: 0, 0x5F: 128, 0x60: 250,
                        0x69: 0 if left else 64, 0x6F: 0, 0x75: 1, 0x7D: 1, 0x1F35: 1})
                    begin, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                    self.assertEqual(7698 if left else 7702, sum(clocks[begin+1:end]))
                    self.assertEqual(left, 0x04AF7B in trace)
                    self.assertEqual(2, trace.count(0x04AFA6))
                    self.assertEqual(1, trace.count(0x04B967))
                    self.assertLess(trace.index(0x0484B0), trace.index(0x02D6F8))
                    self.assertEqual((speed & 65535, 65472), (trace.cpu.word(0x09F2), trace.cpu.word(0x09F4)))
                    self.assertEqual((8, 34), (trace.cpu.byte(0x09DA), trace.cpu.byte(0x09EF) & 127))

    def test_walk_entry_seeds_speed_before_selecting_the_new_direction(self):
        for was_left in (False, True):
            for left in (False, True):
                for velocity in (-376, 0, 376):
                    with self.subTest(was_left=was_left, left=left, velocity=velocity):
                        trace, clocks, _ = self.visit({
                            3: 0, 5: 20, 8: 40, 0x11: 0x22 if was_left else 0x62,
                            0x14: 0x13, 0x15: 0xD0, 0x17: 0x51, 0x1A: velocity & 255,
                            0x1B: velocity >> 8 & 255, 0x37: 2 if left else 1, 0x57: 0, 0x58: 0,
                            0x69: 0 if was_left else 64, 0x6F: 0x50, 0x75: 6, 0x09CC: 3})
                        self.assertEqual(was_left, 0x04AF7B in trace)
                        self.assertEqual(was_left, 0x04CB0D in trace)
                        self.assertEqual(left, 0x04AF9D in trace)
                        self.assertEqual(2, trace.cpu.byte(0x09DB))
                        self.assertEqual(3, trace.cpu.byte(0x09EF) & 127)
                        begin, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                        move, moved, tick, ticked = (trace.index(pc, begin, end) for pc in
                            (0x02D7F3, 0x04B866, 0x04B94A, 0x04B8FF))
                        body = sum(clocks[begin+1:move]) + sum(clocks[moved:tick]) + sum(clocks[ticked:end])
                        self.assertEqual(4932 + 42 * was_left - 22 * left, body)

    def test_ground_dash_release_and_walk_return_keep_velocity_without_stepping(self):
        # A full dust budget, an off-cycle request and a successful
        # claim in slot zero. The last includes both terrain queries.
        for release, budget, logic, work in ((True, 6, 3, 1222), (True, 3, 3, 1286),
                                              (True, 3, 0, 7338), (False, 6, 3, 3154)):
            for carried in (False, True):
                for left in (False, True):
                    with self.subTest(release=release, budget=budget, logic=logic, carried=carried, left=left):
                        velocity = -885 if left else 885
                        trace, clocks, _ = self.visit({
                            2: 0x14 if release else 0x20, 3: int(release), 5: 20, 8: 40, 0x0F: 131,
                            0x11: 0x22 if left else 0x62, 0x13: 2, 0x14: 0x77 if carried else 0x47,
                            0x15: 0xD0, 0x17: 0xBB if carried else 0xB8, 0x1A: velocity & 255,
                            0x1B: velocity >> 8 & 255, 0x20: 0x18, 0x21: 0xB4, 0x31: 69,
                            0x37: (2 if left else 1) | (0 if carried else 64), 0x50: 18 if carried else 255,
                            0x52: 6, 0x57: 201 if carried else 117, 0x58: 0 if carried else 6,
                            0x69: 0 if left else 64, 0x6F: 0 if carried else 0x50, 0x75: budget,
                            0x7D: int(carried), 0x09CC: logic, 0x1F35: int(carried)})
                        begin, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                        self.assertNotIn(0x02D7F3, trace)
                        self.assertNotIn(0x04B94A, trace)
                        self.assertEqual(not release, 0x04B967 in trace)
                        self.assertEqual(logic == 0, 0x04B454 in trace)
                        self.assertEqual(work + 20 * (release and left), sum(clocks[begin+1:end]))
                        self.assertEqual(0x20 if release else 4, trace.cpu.word(0x09DA))
                        self.assertEqual(velocity & 0xFFFF, trace.cpu.word(0x09F2))
                        self.assertEqual((56 if release else 54) + 3 * carried, trace.cpu.byte(0x09EF) & 127)

    def test_waiting_frost_parent_rejects_a_press_without_starting_charge(self):
        fields = {2: 0, 3: 2, 5: 40, 8: 40, 0x11: 98, 0x14: 0xBD, 0x15: 0xCE, 0x17: 0,
                  0x1A: 0, 0x1B: 0, 0x35: 2, 0x37: 64, 0x57: 0, 0x58: 0, 0x67: 2,
                  0x7D: 1, 0x1F35: 2, 0x10D8: 1, 0x1118: 1}
        for pressed, expected in ((0, 4164), (64, 4586)):
            trace, clocks, _ = self.visit(fields | {0x3B: pressed})
            self.assertEqual(expected, sum(clocks))
            self.assertEqual(bool(pressed), 0x04AE4D in trace)
            self.assertEqual(bool(pressed), 0x04A414 in trace)
            self.assertNotIn(0x04A511, trace)
            self.assertEqual(0, trace.cpu.byte(0xA30))

    def test_frost_limit_rejects_an_extra_press_without_resetting_the_pose(self):
        # +35 is compared to +67 before allocation. Compare the action
        # with an otherwise identical visit without a new press.
        for action, pose, phase, vx, latch, extra in (
                (0, 0, 2, 0, 0, 376), (2, 81, 2, 256, 0, 332),
                (4, 6, 2, 376, 0, 416), (20, 55, 1, 885, 16, 416)):
            with self.subTest(action=action):
                fields = {2: action, 3: phase, 5: 40, 8: 40, 0x11: 98, 0x13: 4, 0x14: 0xBD, 0x15: 0xCE,
                          0x17: pose, 0x1A: vx & 255, 0x1B: vx >> 8, 0x35: 2, 0x37: 65 if action else 64,
                          0x4E: 4, 0x50: 255, 0x55: latch, 0x57: 0, 0x58: 0, 0x67: 2, 0x6F: 0x50,
                          0x75: 6, 0x10D8: 1, 0x1118: 1}
                costs = []
                for pressed in (0, 64):
                    trace, clocks, _ = self.visit(fields | {0x3B: pressed})
                    start, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                    costs.append(sum(clocks[start+1:end]))
                    self.assertNotIn(0x04A511, trace)
                    self.assertEqual((2, 255, 0), tuple(trace.cpu.byte(a) for a in (0xA0D, 0xA28, 0x1158)))
                self.assertEqual(extra, costs[1] - costs[0])

    def test_second_frost_press_scans_the_occupied_slot_and_restarts_firing(self):
        for armed in (False, True):
            with self.subTest(armed=armed):
                trace, clocks, _ = self.visit({
                    2: 0, 3: 2, 0x0F: 1, 0x1FC8: 0x5C, 5: 40, 8: 40, 0x11: 98, 0x13: 1, 0x14: 0xBD, 0x15: 0xCE,
                    0x17: 50 if armed else 0, 0x1A: 0, 0x1B: 0, 0x35: 1, 0x37: 64, 0x3B: 64,
                    0x50: 6 if armed else 255, 0x57: 0, 0x58: 0, 0x67: 2, 0x6F: 0 if armed else 0x50,
                    0x10D8: 1, 0x10E2: 13})
                start, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                self.assertEqual(7114 + 174, sum(clocks[start+1:end]))
                self.assertEqual((2, 15, 0x80 | 49, 4, 1, 13), tuple(trace.cpu.byte(a) for a in
                                 (0xA0D, 0xA28, 0x9EF, 0x9EB, 0x1118, 0x1122)))

    def test_first_frost_press_reserves_slot_and_rebinds_before_the_tick(self):
        for left in (False, True):
            for dash, latch, resume, total in ((False, 0, 0, 7114), (False, 0, 1, 7152),
                                              (True, 0, 0, 9238), (True, 16, 0, 9332)):
                with self.subTest(left=left, dash=dash, latch=latch, resume=resume):
                    trace, clocks, _ = self.visit({
                        2: 32 if dash else 0, 3: 0 if dash else 2, 5: 40, 8: 40, 0x0F: 1,
                        0x11: 34 if left else 98, 0x13: 4, 0x14: 0xBD, 0x15: 0xCE,
                        0x17: 56 if dash else 0, 0x1A: 0, 0x1B: 0, 0x37: 64, 0x3B: 64,
                        0x4F: resume, 0x50: 255, 0x55: latch, 0x57: 0, 0x58: 0, 0x67: 2,
                        0x69: 0 if left else 64, 0x6F: 0x50, 0x75: 6, 0x1FC8: 0x5C})
                    palette, charge, begin, end = (trace.index(pc) for pc in
                        (0x04AF13, 0x04AB6A, 0x048241, 0x048244))
                    self.assertEqual(3262, sum(clocks[:palette]) + sum(clocks[charge:begin+1]))
                    self.assertEqual(total, sum(clocks[begin+1:end]))
                    self.assertEqual(1 + dash, trace.count(0x04B8F4))
                    self.assertEqual(bool(latch), 0x04A513 in trace)
                    self.assertEqual((1, 13, 0xDB, 15, 2), tuple(trace.cpu.byte(a) for a in
                                     (0x10D8, 0x10E2, 0x1FC8, 0xA28, 0xA30)))
                    self.assertEqual(57 if dash else 49, trace.cpu.byte(0x9EF) & 127)
                    self.assertEqual(1 if dash else 4, trace.cpu.byte(0x9EB))

    def test_ground_recovery_timeout_and_steering_precede_fire_and_tick(self):
        for left in (False, True):
            for firing in (False, True):
                for count, ticks, steer, work in ((0, 2, 0, 3394), (7, 1, 0, 1394),
                                                  (6, 6, 0, 820), (1, 1, 0, 464), (4, 4, 1, 580)):
                    with self.subTest(left=left, firing=firing, count=count, steer=steer):
                        speed = -885 if left else 885
                        script = (0x96 if firing else 0x66) + (3 if count == 6 else 0)
                        trace, clocks, _ = self.visit({
                            2: 32, 3: int(count != 0), 5: 20, 8: 40, 0x0F: 1, 0x11: 34 if left else 98,
                            0x13: ticks, 0x14: script, 0x15: 0xD0, 0x17: 57 if firing else 54,
                            0x1A: speed & 255, 0x1B: speed >> 8 & 255, 0x20: 4, 0x21: 0xB4,
                            0x37: steer, 0x4E: count, 0x50: 15 if firing else 255, 0x57: 0,
                            0x58: 0, 0x69: 0 if left else 64, 0x6F: 0 if firing else 0x50, 0x75: 6})
                        begin, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                        tick = not steer and count != 1
                        self.assertEqual(work + 60 * (tick and firing), sum(clocks[begin+1:end]))
                        self.assertEqual(tick, 0x04B94A in trace)
                        self.assertEqual(count == 0, 0x04A680 in trace)
                        self.assertEqual(32 if tick else 4 if steer else 0, trace.cpu.byte(0x9DA))
                        self.assertEqual((count or 8)-1, trace.cpu.byte(0xA26))
                        self.assertEqual(speed & 65535, trace.cpu.word(0x9F2))
                        self.assertNotIn(0x02D7F3, trace)

    def test_left_dash_executes_both_sign_adjustments(self):
        for left in (False, True):
            trace, clocks, _ = self.visit({
                2: 0x14, 3: 1, 5: 56, 8: 56, 0x11: 0x22 if left else 0x62,
                0x36: 128, 0x37: 2 if left else 1, 0x52: 8, 0x57: 0, 0x58: 0,
                0x69: 0 if left else 64, 0x6F: 0x50, 0x75: 6, 0x9CC: 3})
            self.assertEqual(left, 0x048A93 in trace)
            self.assertEqual(left, 0x04B578 in trace)
            begin, end = (trace.index(pc) for pc in (0x048241, 0x048244))
            move, moved, tick, ticked = (trace.index(pc, begin, end) for pc in
                (0x02D7F3, 0x04B866, 0x04B94A, 0x04B8FF))
            work = sum(clocks[begin+1:move]) + sum(clocks[moved:tick]) + sum(clocks[ticked:end])
            self.assertEqual(1574 if left else 1554, work)

    def test_held_shield_sign_extends_both_offsets_before_horizontal_mirroring(self):
        for pose, up in ((57, True), (58, True), (59, False), (32, True)):
            for right in (False, True):
                with self.subTest(pose=pose, right=right):
                    cpu = Probe(self.image, d=0x10D8, db=6, s=0x130)
                    cpu.put(0x09EF, pose)
                    cpu.put(0x09E9, 0x62 if right else 0x22)
                    cpu.trace = trace = CameraTrace(cpu)
                    cpu.run(0x018C24, limit=100)
                    self.assertEqual(up, 0x018C51 in trace)
                    self.assertIn(0x018C66, trace)
                    self.assertEqual(up, cpu.word(cpu.d+8) >= 0x8000)
                    self.assertEqual(right, cpu.word(cpu.d+5) < 0x8000)
                    clocks = sum(cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [0x01BBF7]))
                    self.assertEqual((976 if right else 944) + (18 if up else 0), clocks)

    def test_facing_velocity_and_terrain_thresholds_change_the_walk_body(self):
        for fields, expected in (({0x37: 0x42}, 5488), ({0x2E: 0}, 5312), ({0x2E: 3}, 5432),
                                 ({0x2E: 9}, 5536), ({0x1B: 0xFF}, 5520), ({0x1A: 0, 0x1B: 0}, 5526)):
            with self.subTest(fields=fields):
                _, _, sweep = self.visit(fields)
                self.assertEqual(expected, sweep["Motion"]["Other"])
                self.assertEqual(0, sweep["Action"]["Other"])

    def test_incomplete_or_alternate_paths_are_left_measured(self):
        _, _, alternate = self.visit({0x50: 0})
        self.assertNotIn("Walk", alternate["Action"])
        _, _, unpriced = self.visit({0x58: 2})
        self.assertNotIn("Prepare", unpriced["Action"])
        trace, clocks, _ = self.visit({})
        for begin, end in ((1, len(trace)-1), (0, len(trace)-2)):
            self.assertNotIn("Action", trace.services(clocks, [(begin, end)], []))

    def test_firing_walk_decrements_before_returning_to_the_ordinary_cell(self):
        for right in (True, False):
            for timer in (255, 128, 127, 20, 1, 0):
                with self.subTest(right=right, timer=timer):
                    fields = {0x50: timer, 0x11: 0x62 if right else 0x22,
                              0x37: 0x41 if right else 0x42, 0x69: 64 if right else 0,
                              0x1A: 120 if right else 136, 0x1B: 1 if right else 254,
                              0x17: 13, 0x12: 1}
                    trace, clocks, sweep = self.visit(fields)
                    arm = trace.index(0x04A5DE)
                    end = trace.index(0x04A5FD, arm)
                    self.assertLess(end, trace.index(0x04B94A))
                    extra = 0 if timer >= 128 else 60 if timer else 1674
                    self.assertEqual(22 + extra, sum(clocks[arm:end]))
                    self.assertEqual((5510 if right else 5498) + extra, sweep["Motion"]["Other"])
                    after = trace.cpu
                    self.assertEqual(timer if timer >= 128 else (timer-1) & 255, after.byte(0x09D8 + 0x50))
                    self.assertEqual(13 if timer else 0x83, after.byte(0x09D8 + 0x17))

    def test_terminal_walk_cell_loops_only_while_the_arm_remains_active(self):
        for arm, ticks, image, remaining, work in (
                (1, 2, 22, 1, 232), (1, 1, 0x8D, 3, 914),
                (0, 2, 0x83, 1, 232), (0, 1, 0x84, 2, 806)):
            with self.subTest(arm=arm, ticks=ticks):
                fields = {0x50: arm, 0x0F: 128, 0x11: 0x62, 0x17: 22, 0x13: ticks, 0x14: 0xA3, 0x15: 0xCF}
                trace, clocks, _ = self.visit(fields)
                tick = trace.index(0x04B94A)
                self.assertEqual(work, sum(clocks[tick:trace.index(0x04B8FF, tick)]))
                self.assertEqual((image, remaining), (trace.cpu.byte(0x09EF), trace.cpu.byte(0x09EB)))

    def test_protection_blinks_before_the_last_decrement_even_with_a_live_parent(self):
        for protection in (0, 1, 2, 3, 37, 38, 42, 60):
            for held in (False, True):
                with self.subTest(protection=protection, held=held):
                    fields = {0x6B: protection, 0x30: int(protection > 0), 0x0E: 1, 0x7D: 1,
                              0x58: 0, 0x57: 201, 0x37: 65 if held else 1}
                    trace, clocks, _ = self.visit(fields)
                    start, end, arm, resume = (trace.index(pc) for pc in
                                               (0x048054, 0x048241, 0x04AF13, 0x04AB6A))
                    extra = 268 if protection == 1 else 198 if protection else 0
                    self.assertEqual(2498 + extra, sum(clocks[start:arm]) + sum(clocks[resume:end+1]))
                    self.assertEqual((max(0, protection-1), int(not protection or protection & 1),
                                      int(protection > 1)),
                                     tuple(trace.cpu.byte(0x09D8+i) for i in (0x6B, 0x0E, 0x30)))

    def test_protected_contact_skips_the_pair_at_the_sampled_gate(self):
        body = 0x0DD8
        for gate in (0, 1, 2, 8, 11):
            with self.subTest(gate=gate):
                p = Probe(self.image, d=body, db=6)
                for a, v in ((body+5, 142), (body+8, 84), (body+32, 0xBDC3),
                             (0x09DD, 16), (0x09E0, 64), (0x09F8, 0xB404)):
                    p.put(a, v, 2)
                for a, v in ((body, 1), (body+1, 2), (body+14, 129), (body+17, 45), (body+39, 12),
                             (0x0A62, gate), (0x09D8, 1), (0x09D9, 2), (0x09E6, 1), (0x09FF, 22)):
                    p.put(a, v)
                p.trace = trace = CameraTrace(p)
                p.run(0x04CB31, limit=990)
                clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc])]
                pair = sum(sum(clocks[a:b]) for a, b, *_ in trace.collisions.calls)
                self.assertEqual(int(gate == 0), len(trace.collisions.calls))
                self.assertEqual(358 if gate else 454, sum(clocks)-pair)

    def test_recoil_clears_the_vertical_velocity_before_applying_gravity_on_the_floor(self):
        for floor in (0, 4):
            p = Probe(self.image, d=0x09D8, db=6)
            p.put(p.d + 0x5E, floor)
            p.put(p.d + 0x2F, 8)
            p.put(p.d + 0x1C, 0xFB00, 2)
            p.put(p.d + 0x1E, 64)
            p.trace = trace = CameraTrace(p)
            p.run(0x0486CD, stop=(0x0486DC,))
            costs = [cost(*op, dest) for op, dest in zip(trace.operations, trace[1:] + [p.pc])]
            self.assertEqual(152 if floor else 68, sum(costs[:trace.index(0x0486D9)]))
            self.assertEqual((0, 0xFFC0) if floor else (8, 0xFAC0), (p.byte(p.d+0x2F), p.word(p.d+0x1C)))

    def test_pending_hit_replaces_rise_and_fall_before_the_first_recoil_step(self):
        for action, hp, image, vy, timer in ((6, 20, 0x99, 595, 255), (8, 17, 0xA2, -192, 18)):
            with self.subTest(action=action):
                trace, clocks, _ = self.visit({
                    2: action, 3: 2, 15: 0x82 if action == 6 else 0, 17: 98, 23: image,
                    26: 0, 27: 0, 28: vy & 255, 29: vy >> 8 & 255, 30: 64, 39: hp,
                    0x2E: 0, 0x30: 1, 0x37: 128, 0x50: timer, 0x55: 16, 0x57: 0,
                    0x58: 0, 0x5E: 0, 0x7D: 2, 0x8A: 1, 0xA3: 0x8E})
                load, ready, start, end = (trace.index(pc) for pc in (0x048215, 0x04823C, 0x048241, 0x048244))
                self.assertEqual((564, 3850), (sum(clocks[load:ready]), sum(clocks[start:end])))
                p = trace.cpu
                self.assertEqual((0x020E, 0xFF76, 512), (p.word(0x09DA), p.word(0x09F2), p.word(0x09F4)))
                self.assertEqual((4, 0xB3, hp, 8, 0, 0),
                                 tuple(p.byte(0x09D8 + off) for off in (19, 23, 39, 0x30, 0x50, 0xA3)))

    def test_recoil_exit_arms_protection_without_an_extra_step_on_ground_or_in_air(self):
        for floor in (0, 4):
            for facing in (34, 98):
                with self.subTest(floor=floor, facing=facing):
                    trace, clocks, _ = self.visit({
                        2: 14, 3: 2, 15: 128, 17: facing, 20: 0xCE, 21: 0xCF, 23: 51,
                        26: 0x76, 27: 255, 28: 0xC0, 29: 255 if floor else 250, 30: 64,
                        0x2B: floor, 0x30: 8, 0x37: 2 if floor else 0, 0x50: 0 if floor else 1,
                        0x55: 16, 0x57: 0, 0x58: 0, 0x5E: floor, 0x7D: 2})
                    start, exit_pc, end = (trace.index(pc) for pc in (0x048241, 0x04868D, 0x048244))
                    self.assertEqual(1384 if floor else 2356, sum(clocks[start:end]))
                    self.assertEqual(1118 if floor else 2090, sum(clocks[exit_pc:end]))
                    self.assertEqual(204, sum(clocks[trace.index(0x048613):exit_pc]))
                    self.assertNotIn(0x04A680, trace[start:end])
                    self.assertEqual(not floor, 0x04B8F4 in trace[start:end])
                    self.assertNotIn(0x04B86C, trace[start:end])
                    p = trace.cpu
                    self.assertEqual((60, 8, 0xFF76), (p.byte(0x0A43), p.byte(0x0A08), p.word(0x09F2)))
                    self.assertEqual((0, 51, 0, 0xFFC0) if floor else (0x208, 153, 16, 0xFAC0),
                                     (p.word(0x09DA), p.byte(0x09EF), p.byte(0x0A2D), p.word(0x09F4)))

    def test_recoil_uses_the_new_marker_before_requesting_the_short_slot(self):
        for pose, flags, cursor, timer, after, ticks, work in (
                (51, 0, 0xCFB3, 2, 51, 1, 928), (51, 0, 0xCFB3, 1, 52, 1, 928),
                (52, 1, 0xCFB6, 1, 52, 1, 928), (52, 0, 0xCFB9, 1, 53, 2, 938),
                (53, 64, 0xCFBC, 2, 53, 1, 938), (53, 64, 0xCFBC, 1, 52, 2, 928)):
            request = pose == 51 and timer == 1
            for occupied in ((0, 6, 7, 39, 40) if request else (0,)):
                with self.subTest(cursor=cursor, timer=timer, occupied=occupied):
                    p = Probe(self.image, d=0x09D8, db=6)
                    for k, value in ((2, 14), (3, 2), (0x0F, flags), (0x11, 98), (0x13, timer),
                                     (0x17, pose), (0x1E, 64), (0x27, 20), (0x37, 2), (0x69, 64), (0x7D, 2)):
                        p.put(p.d+k, value)
                    for k, value in ((5, 1919), (8, 1116), (0x14, cursor), (0x1A, -138), (0x1C, 64)):
                        p.put(p.d+k, value & 65535, 2)
                    for i in range(occupied):
                        p.put(0x1818+32*i, 1)
                    p.put(0x1FD1, 0xDA)
                    p.trace = trace = CameraTrace(p)
                    p.run(0x048613, limit=2500)
                    clocks = [cost(*op, dest) for op, dest in zip(trace.operations, trace[1:] + [p.pc])]
                    (a, b, *_), = trace.display.calls
                    (s, e, *_), = trace.motion.calls
                    self.assertLess(b, s)
                    self.assertEqual(806 if timer == 1 else 232, sum(clocks[a:b]))
                    extra = (7364 if occupied == 40 else 730 + 174*occupied) if request else 0
                    self.assertEqual(work + extra, sum(clocks)-sum(clocks[a:b])-sum(clocks[s:e]))
                    self.assertEqual((after, ticks, 0), (p.byte(p.d+0x17) & 127, p.byte(p.d+0x13), p.word(p.d+0x1C)))
                    allocated = [i for i in range(occupied, 40) if p.byte(0x1818+32*i)]
                    self.assertEqual([occupied] if request and occupied < 40 else [], allocated)

    def test_waiting_ice_does_not_keep_the_dash_firing_timer_alive(self):
        for timer, work in ((0, 7042), (1, 5428), (18, 5428), (128, 5368), (255, 5368)):
            with self.subTest(timer=timer):
                fields = {5: 20, 8: 40, 0x11: 0x22, 0x36: 128, 0x37: 2, 0x3A: 128,
                          0x50: timer, 0x57: 201, 0x58: 0, 0x69: 0, 0x6F: 0x50, 0x7D: 2,
                          0x1F35: 2, 0x9CC: 3}
                trace, clocks, _ = self.visit(fields)
                self.assertEqual(timer < 128, 0x04A5E0 in trace)
                self.assertEqual((timer - 1) & 255 if timer < 128 else timer, trace.cpu.byte(0x0A28))
                select, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                move, moved, tick, ticked = (trace.index(pc, select, end) for pc in
                                            (0x02D7F3, 0x04B866, 0x04B94A, 0x04B8FF))
                body = sum(clocks[select+1:move]) + sum(clocks[moved:tick]) + sum(clocks[ticked:end])
                self.assertEqual(work, body)

    def test_health_lock_skips_sustained_charge_and_checks_the_carried_shield_first(self):
        for level, timer, shield, cost in ((6, 97, 0, 2870), (8, 149, 0, 2870), (0, 173, 1, 2436)):
            with self.subTest(level=level, shield=shield):
                trace, clocks, work = self.visit({
                    2: 0x18, 3: 0, 5: 40, 8: 40, 0x13: 2, 0x17: 56, 0x36: 128, 0x37: 0x41,
                    0x57: timer, 0x58: level, 0x6E: 1, 0x7D: shield, 0x1F35: shield})
                self.assertEqual(timer, trace.cpu.byte(0x0A2F))
                self.assertEqual(level, trace.cpu.byte(0x0A30))
                self.assertEqual(cost + 42, work["Action"]["Other"])

    def test_health_pause_selects_the_idle_dispatch_once_and_preserves_motion(self):
        for action, phase in ((4, 2), (6, 2), (0x14, 1), (0x18, 0)):
            with self.subTest(action=action):
                entering = action != 0x18
                trace, clocks, _ = self.visit({
                    2: action, 3: phase, 5: 40, 8: 40, 0x11: 0x62, 0x13: 2, 0x17: 56,
                    0x1A: 0x75, 0x1B: 3, 0x36: 128, 0x37: 1, 0x57: 0, 0x58: 0,
                    0xA3: 0x98 if entering else 0})
                start, done, dispatch, end = (trace.index(pc) for pc in
                    (0x048215, 0x04823C, 0x048241, 0x048244))
                self.assertEqual(564 if entering else 22, sum(clocks[start:done]))
                self.assertEqual([0x049364], trace[dispatch+1:end])
                self.assertEqual(42, sum(clocks[dispatch+1:end]))
                self.assertEqual(0x18, trace.cpu.word(0x09DA))
                self.assertEqual(0, trace.cpu.byte(0x0A7B))
                self.assertEqual(40 * 256, trace.cpu.word(0x09DC))
                self.assertEqual(885, trace.cpu.word(0x09F2))
                self.assertEqual(2, trace.cpu.byte(0x09EB))

    def test_dash_timeout_steps_once_before_requesting_recovery(self):
        for left in (False, True):
            speed = -885 if left else 885
            for budget, logic, dust in ((6, 3, 256), (4, 3, 320)):
                with self.subTest(left=left, budget=budget):
                    trace, clocks, _ = self.visit({
                        2: 20, 3: 1, 5: 40, 8: 40, 0x11: 34 if left else 98, 0x13: 2,
                        0x14: 0x47, 0x15: 0xD0, 0x17: 56, 0x1A: speed & 255, 0x1B: speed >> 8 & 255,
                        0x36: 128, 0x37: 2 if left else 1, 0x52: 0, 0x55: 16, 0x57: 0, 0x58: 0,
                        0x69: 0 if left else 64, 0x6F: 0x50, 0x75: budget, 0x9CC: logic})
                    start, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                    moves = [sum(clocks[i:j]) for i, j, *_ in trace.motion.calls if start <= i < end]
                    self.assertEqual([380 if left else 374], moves)
                    self.assertNotIn(0x04B94A, trace)
                    self.assertEqual(1188 + dust + 20 * left, sum(clocks[start+1:end]) - moves[0])
                    self.assertEqual(0x20, trace.cpu.word(0x09DA))
                    self.assertEqual(255, trace.cpu.byte(0x0A2A))
                    self.assertEqual(40 * 256 + speed, trace.cpu.word(0x09DC))

    def test_dash_can_coast_reverse_and_walk_with_the_button_still_held(self):
        for left in (False, True):
            speed = -885 if left else 885
            opposite = 1 if left else 2
            for action, steer, expected, work in (
                    (20, 0, 0x114, 1618 + 20 * left),
                    (20, opposite, 0x20, 1262 + 20 * left),
                    (32, opposite, 4, 3154), (32, 3 - opposite, 4, 3154)):
                with self.subTest(left=left, action=action, steer=steer):
                    trace, clocks, _ = self.visit({
                        2: action, 3: int(action == 20), 5: 40, 8: 40, 0x11: 34 if left else 98, 0x13: 2,
                        0x14: 0x47, 0x15: 0xD0, 0x17: 56, 0x1A: speed & 255, 0x1B: speed >> 8 & 255,
                        0x36: 128, 0x37: steer, 0x52: 6, 0x55: 16, 0x57: 0, 0x58: 0,
                        0x69: 0 if left else 64, 0x6F: 0x50, 0x75: 4, 0x9CC: 3})
                    start, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                    moves = [sum(clocks[i:j]) for i, j, *_ in trace.motion.calls if start <= i < end]
                    ticks = [sum(clocks[i:j]) for i, j, *_ in trace.display.calls if start <= i < end]
                    self.assertEqual(int(not steer), len(moves))
                    self.assertEqual([232] if not steer else [], ticks)
                    self.assertEqual(work, sum(clocks[start+1:end]) - sum(moves + ticks))
                    self.assertEqual(expected, trace.cpu.word(0x09DA))
                    self.assertEqual(speed & 65535, trace.cpu.word(0x09F2))

    def test_dash_release_checks_the_opposite_direction_before_recovery(self):
        for left in (False, True):
            for steer in (0, 1, 2):
                with self.subTest(left=left, steer=steer):
                    speed = -885 if left else 885
                    trace, clocks, _ = self.visit({
                        2: 20, 3: 1, 5: 40, 8: 40, 0x11: 34 if left else 98, 0x13: 2,
                        0x17: 56, 0x1A: speed & 255, 0x1B: speed >> 8 & 255, 0x37: steer,
                        0x55: 16, 0x57: 0, 0x58: 0, 0x69: 0 if left else 64, 0x75: 4, 0x9CC: 3})
                    start, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                    opposite = steer == (1 if left else 2)
                    self.assertEqual(opposite, 0x04B583 in trace)
                    self.assertEqual(1286 + 20 * left - 24 * opposite, sum(clocks[start+1:end]))
                    self.assertEqual(0x20, trace.cpu.word(0x9DA))

    def test_resumed_jump_installs_both_strips_if_jump_was_released_during_the_refill(self):
        for refill in (False, True):
            trace, costs, _ = self.visit({
                2: 0x18 if refill else 6, 3: 0 if refill else 2, 0x11: 98, 0x17: 33,
                0x1A: 117, 0x1B: 3, 0x1C: 19, 0x1D: 4, 0x1E: 64, 0x37: 1,
                0x57: 0, 0x58: 0, 0x5E: 0, 0x7D: 1, 0xA3: 0x86 if refill else 0})
            start, end = (trace.index(pc) for pc in (0x048241, 0x048244))
            self.assertEqual(10944 if refill else 7736, sum(costs[start:end]))
            self.assertEqual(2 if refill else 1, trace.count(0x04A680))
            self.assertEqual((34, 0xFFC0), (trace.cpu.byte(0x09EF) & 127, trace.cpu.word(0x09F4)))
            if refill:
                self.assertEqual(3208, sum(costs[trace.index(0x048467):trace.index(0x04847F)]))

    def test_refill_restores_dash_substate_but_restarts_walk(self):
        for action, clocks, phase in ((4, 564, 0), (6, 564, 0), (0x14, 678, 1)):
            with self.subTest(action=action):
                trace, costs, _ = self.visit({2: 0x18, 3: 0, 0x37: 1, 0x57: 0, 0x58: 0,
                                              0xA3: 128 | action, 0xA5: 128 * phase, 0xA6: 1})
                start, end = (trace.index(pc) for pc in (0x048215, 0x04823C))
                self.assertEqual(clocks, sum(costs[start:end]))
                self.assertEqual(bool(phase), 0x048238 in trace)
                self.assertEqual(0, trace.cpu.byte(0x0A7B))
                self.assertEqual(0, trace.cpu.byte(0x0A7D))
                ordinary, base, _ = self.visit({})
                start, end = (ordinary.index(pc) for pc in (0x048215, 0x04823C))
                self.assertEqual(22, sum(base[start:end]))

    def test_floor_contact_can_start_both_landing_and_walk_before_one_tick(self):
        # $800C copies contact into +5E before the indexed action call.
        for left in (False, True):
            for timer in (255, 21, 0):
                armed = timer != 255
                for touch in (False, True):
                    for walk in (False, True):
                        with self.subTest(left=left, timer=timer, touch=touch, walk=walk):
                            direction = (2 if left else 1) if walk else 0
                            fields = {2: 8 if touch else 10, 5: 20, 8: 40, 0x11: 0x22 if left else 0x62,
                                      0x13: 2, 0x14: 0xA8 if armed else 0x40, 0x15: 0xCF,
                                      0x17: (36 if armed else 27) if touch else (37 if armed else 28),
                                      0x1A: 0, 0x1B: 0, 0x1C: 0xC0, 0x1D: 0xFA, 0x1E: 64, 0x2B: 4,
                                      0x37: direction, 0x50: timer, 0x57: 0, 0x58: 0,
                                      0x6F: 0 if armed else 0x50, 0x5E: 4, 0x69: 0 if left else 64, 0x9CC: 3}
                            trace, clocks, _ = self.visit(fields)
                            p = trace.cpu
                            self.assertEqual((4 if walk else 10, 2), (p.byte(0x09DA), p.byte(0x09DB)))
                            self.assertEqual(((-376 if left else 376) if walk else 0) & 65535, p.word(0x09F2))
                            self.assertEqual(0 if walk else 0xFAC0, p.word(0x09F4))
                            self.assertEqual(touch + walk, trace.count(0x04A680))
                            firing = armed and timer != 0
                            self.assertEqual((13 if firing else 3) if walk else (37 if firing else 28),
                                             p.byte(0x09EF) & 127)
                            self.assertEqual((2 if armed else 1) if walk else (2 if touch else 1), p.byte(0x09EB))
                            start, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                            moves = [sum(clocks[i:j]) for i, j, *_ in trace.motion.calls if start <= i < end]
                            ticks = [sum(clocks[i:j]) for i, j, *_ in trace.display.calls if start <= i < end]
                            self.assertEqual([232], ticks)
                            self.assertEqual([380 if left else 374] if walk else [], moves)
                            body = sum(clocks[start+1:end]) - sum(moves + ticks)
                            expected = 3516 * touch + 60 * armed + 1614 * (timer == 0)
                            self.assertEqual(expected + (5582 + 20 * left if walk else 644), body)

    def test_air_dash_enters_from_a_firing_fall_even_without_steering(self):
        for right in (False, True):
            for dpad in (0, 1 if right else 2):
                fields = {2: 8, 3: 2, 5: 100, 8: 100, 0x11: 98 if right else 34, 0x17: 35,
                          0x1A: 0, 0x1B: 0, 0x1C: 192, 0x1D: 255, 0x20: 4, 0x21: 180, 0x2E: 0,
                          0x35: 1, 0x36: 128, 0x37: dpad, 0x3A: 128, 0x50: 31, 0x57: 0, 0x58: 0,
                          0x5E: 0, 0x5F: 128, 0x69: 64 if right else 0, 0x7D: 1, 0x1F35: 1}
                trace, clocks, _ = self.visit(fields)
                p = trace.cpu
                self.assertEqual((84, 57, 885 if right else 65536-885, 65472),
                                 (p.byte(0x9DA), p.byte(0x9EF) & 127, p.word(0x9F2), p.word(0x9F4)))
                self.assertEqual(23484 if right else 23572, sum(clocks[trace.index(0x04A994):trace.index(0x048210)]))
                self.assertEqual(5114 if right else 5158, sum(clocks[trace.index(0x048AB6):trace.index(0x048244)]))

    def test_unarmed_fall_counts_a_live_timer_and_ticks_the_last_cell_once(self):
        for direction, speed, steer in ((0, 0, 330), (1, 885, 522), (2, -885, 500)):
            for timer, ticks, resume in ((33, 1, False), (255, 1, False), (33, 3, False), (255, 3, False),
                                         (33, 2, True), (255, 2, True)):
                with self.subTest(direction=direction, timer=timer, ticks=ticks, resume=resume):
                    fields = {2: 8, 5: 20, 8: 40, 0x0F: 0x82, 0x11: 0x62 if direction == 1 else 0x22,
                              0x13: ticks, 0x14: 0x2A, 0x15: 0xCF, 0x17: 27, 0x1A: speed & 255,
                              0x1B: speed >> 8 & 255, 0x1C: 0x80, 0x1D: 255, 0x1E: 64, 0x20: 4, 0x21: 0xB4,
                              0x2E: 0, 0x2F: 8, 0x36: 128, 0x37: direction, 0x50: timer, 0x55: 64,
                              0x57: 0, 0x58: 0, 0x5C: 0x75, 0x5D: 3, 0x5E: 0, 0x5F: 128, 0x60: 250,
                              0x69: 64 if direction == 1 else 0, 0x75: 1, 0x7D: 1, 0x9CC: 3, 0x1F35: 1}
                    if resume:
                        fields.update({3: 0, 0x0F: 0, 0x14: 0x96, 0x15: 0xD0, 0x17: 57, 0x1A: 0, 0x1B: 0,
                                       0x1C: 0, 0x1D: 0, 0x87: 4})
                    trace, clocks, _ = self.visit(fields)
                    self.assertEqual(int(resume), trace.count(0x04B967))
                    self.assertEqual(0, trace.cpu.byte(0x0A5F))
                    p = trace.cpu
                    self.assertEqual(speed & 65535, p.word(0x09F2))
                    self.assertEqual((27, 0xCF2A, 3 if resume else 4 if ticks == 1 else ticks - 1),
                                     (p.byte(0x09EF) & 127, p.word(0x09EC), p.byte(0x09EB)))
                    start, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                    moves = [sum(clocks[i:j]) for i, j, *_ in trace.motion.calls if start <= i < end]
                    ticks_paid = [sum(clocks[i:j]) for i, j, *_ in trace.display.calls if start <= i < end]
                    self.assertEqual(1, len(moves))
                    self.assertEqual([914 if ticks == 1 else 232], ticks_paid)
                    self.assertEqual(1596 + steer + (60 if timer < 128 else 0) + (2202 if resume else 0),
                                     sum(clocks[start+1:end]) - moves[0] - ticks_paid[0])

    def test_horizontal_recovery_prioritizes_timeout_over_steering_and_the_arm_tick(self):
        for direction in (0, 1, 2):
            for remaining in (8, 7, 6, 1):
                for arm in (33, 255):
                    with self.subTest(direction=direction, remaining=remaining, arm=arm):
                        first = remaining == 8
                        vx = (885 if direction == 1 else -885) if first else 0
                        vy = -64 * (8 - remaining)
                        fields = {2: 0x56, 3: int(not first), 5: 20, 8: 40, 0x0F: 0x83 if first else 0,
                                  0x11: 0x62 if direction == 1 else 0x22,
                                  0x13: 2 if first else 1 if remaining == 7 else remaining,
                                  0x14: 0x77 if first else 0x96 if remaining == 7 else 0x99,
                                  0x15: 0xD0, 0x17: 59 if first else 57, 0x1A: vx & 255, 0x1B: vx >> 8 & 255,
                                  0x1C: vy & 255, 0x1D: vy >> 8 & 255, 0x1E: 64, 0x20: 0x18 if first else 4,
                                  0x21: 0xB4, 0x2E: 0, 0x2F: 8, 0x36: 128, 0x37: direction,
                                  0x4E: 3 if first else remaining, 0x50: arm, 0x52: 255, 0x55: 64,
                                  0x57: 0, 0x58: 0, 0x5C: 0x75, 0x5D: 3, 0x5E: 0, 0x5F: 128, 0x60: 250,
                                  0x69: 64 if direction == 1 else 0, 0x75: 1, 0x7D: 1, 0x9CC: 3, 0x1F35: 1}
                        trace, clocks, _ = self.visit(fields)
                        p = trace.cpu
                        exited = remaining == 1 or direction != 0
                        self.assertEqual((8 if exited else 0x56, remaining - 1, 4 if exited else 0),
                                         (p.byte(0x09DA), p.byte(0x0A26), p.byte(0x0A5F)))
                        self.assertEqual((0, (vy if exited else vy - 64) & 65535, 57),
                                         (p.word(0x09F2), p.word(0x09F4), p.byte(0x09EF) & 127))
                        self.assertEqual((int(first), int(not exited)),
                                         (trace.count(0x04B967), trace.count(0x04B94A)))
                        start, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                        services = [sum(clocks[i:j]) for group in (trace.motion, trace.display)
                                    for i, j, *_ in group.calls if start <= i < end]
                        self.assertEqual(0 if exited else 2, len(services))
                        work = 614 if remaining == 1 else 688 if direction else 724 if arm < 128 else 664
                        self.assertEqual(work + (2576 if first else 0), sum(clocks[start+1:end]) - sum(services))

    def test_walk_request_probes_with_incoming_facing_and_keeps_speed_zero(self):
        for was_left in (False, True):
            for right in (False, True):
                for timer, extra in ((255, 0), (13, 60), (0, 1140)):
                    with self.subTest(was_left=was_left, right=right, timer=timer):
                        idle = timer == 255
                        old = 0x22 if was_left else 0x62
                        trace, clocks, _ = self.visit({
                            2: 0, 3: 2, 5: 20, 8: 40, 0x11: old, 0x13: 2,
                            0x14: 0xBD if idle else 0x4B, 0x15: 0xCE if idle else 0xCF,
                            0x17: 0 if idle else 49, 0x1A: 0, 0x1B: 0, 0x37: 1 if right else 2,
                            0x50: timer, 0x57: 0, 0x58: 0, 0x69: 0 if was_left else 64, 0x6F: 0x50})
                        begin, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                        self.assertEqual(6968 + 88 * was_left + 54 * right + extra, sum(clocks[begin+1:end]))
                        self.assertEqual(2, trace.count(0x04BE53))
                        self.assertEqual((2, 0, old, 64 * right),
                                         tuple(trace.cpu.byte(0x09D8+i) for i in (2, 3, 0x11, 0x69)))
                        self.assertEqual(0, trace.cpu.word(0x09F2))
                        self.assertEqual(timer == 0, 0x04B967 in trace)
                        self.assertEqual(timer != 0, 0x04B94A in trace)
                        self.assertEqual(80 if timer == 0 else 1, trace.cpu.byte(0x09EB))

    def test_walk_stop_installs_the_first_cell_only_on_entry(self):
        for left in (False, True):
            for phase in (0, 2):
                for timer in (255, 13, 0):
                    with self.subTest(left=left, phase=phase, timer=timer):
                        trace, clocks, _ = self.visit({
                            2: 4, 3: phase, 5: 20, 8: 40, 0x11: 0x22 if left else 0x62, 0x13: 2,
                            0x1A: 0, 0x1B: 0, 0x2E: 0x3B, 0x2F: 4, 0x37: 0, 0x4F: 1,
                            0x50: timer, 0x57: 0, 0x58: 0, 0x69: 0 if left else 64, 0x6F: 0x50})
                        begin, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                        self.assertEqual(888 if phase else 3724 + 32 * left, sum(clocks[begin+1:end]))
                        self.assertEqual((0, 0, 10, timer),
                                         tuple(trace.cpu.byte(0x09D8+i) for i in (2, 3, 0x4F, 0x50)))
                        self.assertEqual(phase == 0, 0x04A680 in trace)
                        self.assertNotIn(0x04B94A, trace)

    def test_walk_resume_tests_the_decremented_window_before_the_firing_tick(self):
        for was_left in (False, True):
            for right in (False, True):
                for resume in (1, 2, 10):
                    with self.subTest(was_left=was_left, right=right, resume=resume):
                        old = 0x22 if was_left else 0x62
                        trace, clocks, _ = self.visit({
                            2: 0, 3: 2, 5: 20, 8: 40, 0x11: old, 0x13: 2, 0x14: 0x4B, 0x15: 0xCF,
                            0x17: 49, 0x1A: 0, 0x1B: 0, 0x37: 1 if right else 2, 0x4F: resume,
                            0x50: 13, 0x57: 0, 0x58: 0, 0x69: 0 if was_left else 64, 0x6F: 0x50})
                        begin, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                        expired = resume == 1
                        self.assertEqual((7066 if expired else 6510) + 88 * was_left + 54 * right,
                                         sum(clocks[begin+1:end]))
                        self.assertEqual((2 if expired else 4, 0, old, 2 - expired, resume - 1,
                                          13 - expired, 64 * right), tuple(trace.cpu.byte(0x09D8+i)
                                          for i in (2, 3, 0x11, 0x13, 0x4F, 0x50, 0x69)))
                        self.assertEqual(expired, 0x04B94A in trace)
                        self.assertEqual(0, trace.cpu.word(0x09F2))

    def test_unarmed_rise_releases_steering_even_when_the_same_image_loops(self):
        for left in (False, True):
            for first, coast, loop, total in (
                    (True, False, False, 6432 if left else 6468), (False, False, False, 3246 if left else 3260),
                    (False, True, False, 3068), (False, False, True, 3928 if left else 3942), (False, True, True, 3750)):
                with self.subTest(left=left, first=first, coast=coast, loop=loop):
                    speed = -885 if left else 885
                    vx, vy = (0 if first else speed), (1363 if first else 651 if loop else 1299)
                    trace, clocks, _ = self.visit({
                        2: 6, 3: 0 if first else 2, 5: 20, 8: 40, 0x0F: 130 if loop else 0, 0x11: 34 if left else 98,
                        0x13: 1 if loop else 3, 0x14: 0x3E if first else 9 if loop else 3, 0x15: 0xD0 if first else 0xCF,
                        0x17: 54 if first else 25 if loop else 23, 0x1A: vx & 255, 0x1B: vx >> 8 & 255,
                        0x1C: vy & 255, 0x1D: vy >> 8, 0x1E: 64, 0x20: 4, 0x21: 0xB4, 0x2E: 0, 0x2F: 8,
                        0x37: 128 if coast else 130 if left else 129, 0x57: 0, 0x58: 0, 0x5C: 117, 0x5D: 3,
                        0x5F: 128, 0x60: 250, 0x69: 0 if left else 64, 0x6F: 0x50, 0x75: 1})
                    begin, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                    self.assertEqual(total, sum(clocks[begin+1:end]))
                    self.assertEqual(1 + first, trace.count(0x04AFA6))
                    self.assertEqual(first, 0x04B967 in trace)
                    self.assertEqual(loop, 0x04B95F in trace)
                    self.assertEqual((0 if coast else speed & 65535, vy - 64),
                                     (trace.cpu.word(0x09F2), trace.cpu.word(0x09F4)))
                    self.assertEqual((25 if loop else 23, 4 if loop else 3 if first else 2),
                                     (trace.cpu.byte(0x09EF) & 127, trace.cpu.byte(0x09EB)))

    def test_ground_jump_probes_three_points_before_immediate_or_deferred_rise(self):
        for left in (False, True):
            for action, dust, dash, work in (
                    (0, 0, 0, 9408), (4, 0, 0, 15902), (20, 6, 1, 9782), (20, 3, 1, 9846), (20, 6, 0, 9864)):
                with self.subTest(left=left, action=action, dust=dust, dash=dash):
                    walk = action == 4
                    vx = (0 if not action else 376 if walk else 885) * (-1 if left else 1)
                    pose = {0: 49, 4: 15, 20: 59}[action]
                    trace, clocks, _ = self.visit({
                        2: action, 3: 1 if action == 20 else 2, 5: 20, 8: 40, 0x11: 34 if left else 98,
                        0x13: 3, 0x14: 0x4B, 0x15: 0xCF, 0x17: pose, 0x1A: vx & 255, 0x1B: vx >> 8 & 255,
                        0x20: 24 if action == 20 else 4, 0x21: 0xB4, 0x36: 128 if action == 20 else 0,
                        0x37: 128 if not action else 130 if left else 129, 0x3B: 128, 0x50: 19, 0x55: dash,
                        0x57: 0, 0x58: 0, 0x5C: 117 if action == 20 else 120, 0x5D: 3 if action == 20 else 1,
                        0x5F: 128, 0x60: 250, 0x69: 0 if left else 64, 0x6F: 0,
                        0x75: dust, 0x7D: 1, 0x1F35: 1, 0x09CC: 3})
                    begin, end = (trace.index(pc) for pc in (0x048241, 0x048244))
                    self.assertEqual([(0, -20), (6, -20), (-6, -20)],
                                     [(x, y) for i, direct, x, y in trace.terrain if begin < i < end and direct])
                    self.assertEqual(work + left * (28 if walk else 32), sum(clocks[begin+1:end]))
                    self.assertEqual(2 if walk else 0, trace.count(0x04AFA6))
                    self.assertEqual(walk, 0x04B967 in trace)
                    self.assertEqual((6, 2 if walk else 0, 4, 18 if walk else 19),
                                     tuple(trace.cpu.byte(0x09D8+i) for i in (2, 3, 0x20, 0x50)))
                    self.assertEqual((vx & 65535 if walk else 0, 1299 if walk else 1363),
                                     (trace.cpu.word(0x09F2), trace.cpu.word(0x09F4)))

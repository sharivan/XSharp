"""Clock isolated X3 dust slots, admitted terrain reads, and rightward ground dashes."""
import os
import unittest

from test_x3_catfish_dash_dust import FX, PLAYER, SLOTS, materials
from x3_task_work import CameraTrace, asm, cost


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class DashDustWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def dust(self, kind=0, initialized=False, marker=False):
        p = materials(self.image)
        p.d = FX
        for offset, value in ((0, 1), (10, 0x31), (11, kind), (17, 0xBB)):
            p.put(FX+offset, value)
        p.put(FX+5, 100, 2)
        p.put(FX+8, 110, 2)
        if initialized:
            p.run(0x01FE20, limit=5000)
            p.put(FX+15, 128 if marker else 0)
        p.trace = trace = CameraTrace(p)
        p.run(0x01FE20, limit=5000)
        clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [0xF527])]
        return trace, clocks, trace.services(clocks, [(0, len(trace))], [])

    def test_initialization_motion_and_delayed_marker(self):
        for kind in (0, 1):
            for active, marker, work in ((False, False, 1762+kind*18), (True, False, 260), (True, True, 332)):
                with self.subTest(kind=kind, active=active, marker=marker):
                    trace, clocks, row = self.dust(kind, active, marker)
                    self.assertEqual(0, row["Dust"]["Other"])
                    self.assertEqual(work, row.get("Visibility", {}).get("Other", row["Measured"]))
                    self.assertNotIn("Dust", trace.services(clocks, [(0, len(trace)-1)], []))

    def dash(self, fields, occupied=0, material=0):
        p = materials(self.image, first=material)
        p.s = 0x130
        values = {1: 2, 2: 4, 3: 2, 0x11: 0x40, 0x13: 4, 0x1A: 0x78, 0x1B: 1, 0x27: 21, 0x2E: 0x3B,
                  0x33: 14, 0x36: 128, 0x37: 0x41, 0x3A: 128, 0x50: 0xFF, 0x57: 91, 0x58: 6,
                  0x5A: 4, 0x5B: 4, 0x5E: 4, 0x69: 0x40, 0x7E: 0x40, 0x1FD1: 0xDA, 0x1FD2: 22}
        for offset, value in (values | fields).items():
            p.put(PLAYER+offset if offset < 0x100 else offset, value)
        for slot in SLOTS[:occupied]:
            p.put(slot, 1)
        p.trace = trace = CameraTrace(p)
        p.run(0x048054, stop=(0x048059,), limit=10000)
        p.executed[p.pc, p.p & 0x30] = asm.decode(p.image, p.pc, p.m, p.ix)
        trace.append(p.pc)
        clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [0x04B180])]
        return trace.services(clocks, [(0, len(trace)-1)], [])

    def test_first_free_slot_and_full_pool_only_consume_successful_budget(self):
        for slot in (0, 1, 10, 39, 40):
            with self.subTest(occupied=slot):
                row = self.dash({}, slot)
                self.assertEqual(4, len(row["Terrain"]["Queries"]))
                self.assertEqual(0, row["Action"]["Other"])
                self.assertEqual(int(slot < 40), row["Action"]["Dash"]["After"])
                self.assertEqual(172+4820+4996+(1836+174*slot if slot < 40 else 8274), row["Motion"]["Other"])

    def test_secondary_dash_checks_and_alternate_material(self):
        for level, count, expected in ((6, 6, 1554), (8, 0, 1618)):
            row = self.dash({2: 20, 3: 1, 0x3A: 0, 0x52: 20, 0x58: level, 0x75: count, 0x09CC: 1})
            self.assertEqual(172+3242+expected, row["Motion"]["Other"])
            self.assertEqual(0, row["Action"]["Other"])
        self.assertNotIn("Dash", self.dash({}, material=0x11)["Action"])
        self.assertNotIn("Dash", self.dash({0x36: 0})["Action"])

    def test_dust_search_reads_the_whole_header(self):
        row = self.dash({FX + 1: 1})
        self.assertEqual(1, row["Action"]["Dash"]["FirstFree"])
        self.assertEqual(172+4820+4996+1836+174, row["Motion"]["Other"])

    def test_charge_overflow_and_inhibit_gates(self):
        active = {2: 20, 3: 1, 0x3A: 0, 0x52: 20, 0x58: 8, 0x09CC: 1}
        for fields, expected, level, time in (({0x57: 199}, 3456+1618, 10, 200),
                                              ({0x57: 255}, 3242+1618, 8, 0),
                                              ({0x70: 1}, 3242+1430, 8, 92),
                                              ({0xAE: 1}, 3242+1492, 8, 92)):
            row = self.dash(active | fields)
            self.assertEqual(172+expected, row["Motion"]["Other"])
            charge = row["Action"]["Prepare"]
            self.assertEqual((level, time), (charge["LevelAfter"], charge["TimerAfter"]))

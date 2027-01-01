"""P04. Independent CPU and scheduling evidence for X3 Catfish Begin."""
import csv
import os
import unittest

import annotated_routines as asm
from native_x3_catfish_opening import OPENING, after_external, markers, opening
from native_x3_catfish_routes import Census
from native_x3_catfish_scenes import BEGIN, load_scene
from native_x3_catfish_scheduler import replay_tasks


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
BEAM = os.environ.get("XSHARP_TEST_X3_BEGIN_VECTORS")


class Positions(unittest.TestCase):
    def test_opening_positions(self):
        self.assertEqual(sorted(OPENING), [1, 2, 5, 8, 9, 10, 15, 16, 17, 22, 28])
        self.assertEqual([t for t, v in OPENING.items() if v.sample_pc], [2, 15])


@unittest.skipUnless(ROOT, "Requires private X3 Catfish scenes")
class Opening(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = load_scene(ROOT, BEGIN)

    def test_external_operation_holds_the_logic_clock(self):
        rows = dict(markers(self.scene))
        self.assertEqual(len(rows), 38)
        self.assertEqual(sum(bool(state[3]) for state in rows.values()), 36)

    @unittest.skipUnless(BEAM, "Requires the private X3 Begin vector log")
    def test_external_interval_against_interrupt_entry_markers(self):
        previous = dict(markers(self.scene))
        with open(BEAM, newline="", encoding="utf-8-sig") as source:
            rows = [r for r in csv.DictReader(source) if int(r["pc"]) == 0x7E2000]
        self.assertEqual([int(r["frame"]) for r in rows], list(range(1, 76)))
        for t, v in OPENING.items():
            fields = ("stacked", "sp", "a", "x", "y", "db", "status", "d")
            observed = tuple(int(rows[t - 1][k]) for k in fields)
            self.assertEqual(observed, (v.pc, v.stack, v.a, v.x, v.y, v.db, v.status, 0))
        for t in range(38, 76):
            r = rows[t - 1]
            fields = ("passes", "logic", "cd", "post", "task", "wait", "current")
            self.assertEqual(tuple(int(r[k]) for k in fields), previous[t - 1][:7])
            self.assertEqual(int(r["v"]), 225)
            self.assertIn(int(r["h"]), range(26, 34))
            expected = 0x2FB if t in (38, 75) else 0x131 if t < 70 else 0x137
            self.assertEqual(int(r["sp"]), expected)
        self.assertEqual(int(rows[74]["cycles"]) - int(rows[37]["cycles"]), 13222526)
        self.assertEqual((int(rows[74]["stacked"]), int(rows[74]["y"])), (0x008106, 0xC9))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
    def test_worker_and_blank_before_the_external_interval_and_wait_after_it(self):
        image = asm.load_game("X3")
        census = Census(self.scene.sample(0))
        for t, p in opening(image, self.scene):
            census.visit(t, p)
            # $00:DF3B scans the newly exposed band, even in forced blank.
            # It allocates both records, but does not run either program.
            requests = 2 if t == 33 else 0
            self.assertEqual(p.trace.count(0x00DF3B), requests)
            self.assertEqual(p.trace.count(0x02D859), requests)
            self.assertNotIn(0x02FE6C, p.trace)
            self.assertEqual(bool(p.byte(0x1818)), t >= 33)
            self.assertEqual(bool(p.byte(0x1838)), t >= 33)
            self.assertEqual(p.byte(0x1858), 0)
            if t == 33:
                self.assertEqual((p.word(0x1E60), p.word(0x1820), p.word(0x1840)), (2432, 2688, 2688))
                self.assertEqual((p.byte(0x1823), p.byte(0x1843)), (0x36, 0x35))
                self.assertEqual((p.byte(0x1819), p.byte(0x1839)), (0, 0))
            if t == 27:
                self.assertEqual((p.pc, p.byte(0x137), p.a & 255), (0x0087F2, 2, 3))
        self.assertEqual(census.advances, {(1, 0): 36, (0, 0): 1})
        self.assertEqual(census.totals(), (0, 0, 0, 0, 0, 0, 0, 10, 0))
        for t, p in replay_tasks(image, self.scene, 75, 78, {}, prepare=after_external):
            self.assertEqual((p.byte(0x09CB), p.byte(0x09CC)), (190 + t - 74, 30))
            self.assertEqual(p.trace.count(0x02FE6C), 0 if t == 75 else 2)
            self.assertEqual((p.byte(0x1819), p.byte(0x1839)), (min(4, 2 * (t - 75)),) * 2)

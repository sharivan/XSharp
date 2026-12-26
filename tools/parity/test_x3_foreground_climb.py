"""X3 USA. Door #34 can suspend event #6 on the same visit as admission.

Exercise the two native records alone. The full input sequence is optional in
native_x3_foreground_climb. No private snapshots or video data are required.
"""
from copy import deepcopy
import csv
from io import StringIO
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
import native_x3_foreground_climb as route
from test_x3_foreground_band import EVENT, MASKS, OFF, ROW, event_pass, markers, shadows


DOOR = 0x1518


def prepare(image):
    """Install only the two records. Hold player and scroll tasks at their supplied coordinates."""
    p = Probe(image, db=6)
    records = markers(image, 4)
    for slot, index in ((EVENT, 6), (DOOR, 34)):
        e = records[index]
        for offset, value in ((0, 1), (5, e.x), (8, e.y), (10, e.selector | e.parameter << 8)):
            p.put(slot + offset, value, 2)
    p.put(0x1FAE, 4)
    p.put(EVENT + 12, ROW & 65535, 2)
    p.put(ROW, 1)
    p.put(ROW + 1, records[6].y, 2)
    p.put(0x09DD, 1024, 2)
    p.put(0x09E0, 1919, 2)
    event_pass(p)
    p.put(0x1E5D, 1792, 2)
    p.put(0x1E60, 512, 2)
    p.d = DOOR
    p.run(0x01E037)
    p.d = 0
    p.put(0x1F24, 1)
    p.put(0x1F2B, 1)
    p.put(0x09F8, 0xB404, 2)
    p.put(0x09DA, 0x0208, 2)
    p.put(0x09F2, 376, 2)
    p.put(0x09F4, 0xFF00, 2)
    return p


def attempt(before, x, y, fraction, overrides=()):
    p = deepcopy(before)
    for a, value in ((0x09DC, fraction), (0x09DF, fraction), *overrides):
        p.put(a, value)
    p.put(0x09DD, x, 2)
    p.put(0x09E0, y, 2)
    p.run(0x00D957, limit=5000)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class ForegroundClimbTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def check_result(self, p, admitted):
        self.assertNotIn(0x048000, p.trace)
        self.assertLess(p.trace.index(0x01E0AE), p.trace.index(0x00DA23))
        self.assertEqual((0x01E0F1 in p.trace, 0x01E11A in p.trace), (admitted, admitted))
        self.assertEqual((p.word(DOOR), p.byte(0x0A7B), p.byte(0x1F2A)),
                         (0x04FF, 0x98, 1) if admitted else (0x0201, 0, 0))
        self.assertEqual((0x00DB7E in p.trace, 0x39B9FD in p.trace), (admitted, not admitted))
        cleared = not admitted and p.word(0x09DD) >= 2032
        self.assertEqual(0x39BA03 in p.trace, cleared)
        self.assertEqual((p.word(EVENT), p.byte(ROW), shadows(p)),
                         (0, 0, OFF) if cleared else (0x0201, 1, MASKS))
        self.assertEqual((p.db, p.d, p.m, p.ix), (6, 0, 8, 8))

    def test_falling_player_admission_precedes_the_foreground_exclusion(self):
        p = prepare(self.image)
        self.assertEqual((p.word(DOOR + 5), p.word(DOOR + 8), p.word(DOOR + 32)),
                         (2040, 615, 0xD597))
        self.assertEqual(tuple(asm.read(self.image, 0x06D597, 4)), (0, 0, 13, 12))
        self.assertEqual(tuple(asm.read(self.image, 0x06B404, 4)), (0, 255, 6, 14))
        for x, y, fraction, admitted in (
                (2020, 612, 255, False), (2021, 612, 0, True),
                (2021, 612, 204, True), (2032, 607, 255, False),
                (2032, 608, 0, True), (2032, 642, 255, True), (2032, 643, 0, False),
                (2059, 612, 255, True), (2060, 612, 0, False)):
            with self.subTest(x=x, y=y, fraction=fraction):
                q = attempt(p, x, y, fraction)
                self.assertEqual((q.word(0x09DD), q.word(0x09E0)), (x, y))
                self.assertIn(0x01E0DC, q.trace)
                self.assertEqual(0x04CC5C in q.trace, y >= 608)
                self.check_result(q, admitted)

    def test_rejected_approach_allows_immediate_color_reset_at_the_right_edge(self):
        p = prepare(self.image)
        for controls, admitted in (
                ((), True), (((0x09DA, 0x12),), False), (((0x09DA, 0x58),), False),
                (((0x1F5F, 1),), False), (((0x0A7D, 0x10),), False),
                (((0x0A08, 4),), False), (((0x0A08, 4), (0x0A43, 1)), True)):
            with self.subTest(controls=controls):
                q = attempt(p, 2032, 612, 0, controls)
                self.assertEqual(0x01E0DC in q.trace, admitted)
                self.check_result(q, admitted)


class ClimbComparisonTests(unittest.TestCase):
    def test_controls_use_absolute_visit_numbers_and_exclude_shots_on_the_ladder(self):
        self.assertEqual([route.climb_input(t) for t in (914, 915, 917, 918, 920, 946, 948)],
                         [0x100, 0x180, 0x180, 0x8180, 0xC180, 0x180, 0x8180])
        self.assertEqual([route.climb_input(t) & 0xB00 for t in
                          (1311, 1312, 1612, 1913, 2173, 2633, 2752, 2883, 2971, 3203)],
                         [0x100, 0x200, 0x100, 0x200, 0x100, 0xA00, 0xA00, 0x100, 0x200, 0x100])
        self.assertEqual({route.climb_input(t) for t in range(2753, 2883)}, {0x800})

    def test_compare_ignores_callbacks_and_preserves_first_difference_per_field(self):
        rows = [dict(t=i, buttons=route.climb_input(i), **{key: i for key in route.FIELDS}) for i in range(3)]
        cpu = StringIO()
        route.write_cpu(rows, cpu)
        cpu.seek(0)
        stage = StringIO()
        writer = csv.DictWriter(stage, ["frame", "site", "stage", "cp", "logic", *route.FIELDS])
        writer.writeheader()
        for i in range(3):
            fields = {key: i for key in route.FIELDS}
            if i == 1:
                fields["hp"] |= 128
            if i:
                fields["y"] = 30 + i
            for site in ("39B9FD", "state"):
                writer.writerow(dict(frame=110 + i, site=site, stage=4, cp=0, logic=(255, 0, 0)[i], **fields))
        stage.seek(0)
        self.assertEqual(route.repeated_visits(stage, 110), {2})
        stage.seek(0)
        result = route.compare(route.load_cpu(cpu), stage, 110)
        self.assertEqual(result["samples"], 3)
        self.assertEqual((result["repeated_logic"], result["other_logic_jumps"]), ([112], []))
        self.assertEqual(result["hud_refresh"], {"first": dict(t=1, frame=111, cpu=1, observed=129), "count": 1})
        self.assertEqual(result["differences"], {"y": dict(t=1, frame=111, cpu=1, observed=31, count=2)})
        stage.seek(0)
        with self.assertRaises(ValueError):
            route.compare(rows[1:], stage, 110)


if __name__ == "__main__":
    unittest.main()

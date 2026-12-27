"""X3 USA family 03/$4D, marker admission through the two contact gates.

The ROM camera boundary supplies a real slot, and the enemy scans resolve
the solids and both contacts. Inventory, later camera motion, player state
and player positions are probes, not a replay of a walk into the capsule.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_placements import DIRECTORIES, decode_directory
from native_probe import Probe


BODY = 0x0D18
POSITIONS = {
    # stage: event address, parameter, marker X/Y, fixed body X/Y, reward index
    1: (0x3CD265, 0x10, 2464, 608, 2496, 626, 4),
    2: (0x3CD83E, 0x80, 5504, 640, 5552, 642, 3),
    3: (0x3CDC88, 0x20, 6848, 1168, 6872, 1154, 5),
    4: (0x3CDF65, 0x80, 4552, 610, 4568, 610, 7),
    5: (0x3CE11D, 0x40, 1208, 656, 1240, 642, 2),
    6: (0x3CE568, 0x40, 1328, 1936, 1344, 1922, 6),
    7: (0x3CEAD3, 0x10, 3520, 672, 3560, 642, 0),
    8: (0x3CEE46, 0x20, 3008, 448, 3016, 386, 1),
    10: (0x3CF3F0, 0x10, 3664, 1664, 3632, 1682, 8),
}
CAMERA = {1: (2304, 512), 2: (0, 0), 3: (6656, 1024), 4: (4352, 512),
          5: (1024, 512), 6: (1280, 1792), 7: (3328, 512), 8: (2816, 256), 10: (3584, 1536)}
# Supply dx at admission and optionally replace it at t2. Residual solid
# corrections are retained unless the two dx values differ. Last flag keeps
# the one-pixel moving camera at the column boundary.
CAPSULE_CASES = {
    "x3capsule_inside": (27, 27, 11, False),
    "x3capsule_right": (40, 40, 11, False),
    "x3capsule_left": (-40, -40, 11, False),
    "x3capsule_outside": (41, 41, 11, False),
    "x3capsule_outside_left": (-41, -41, 11, False),
    "x3capsule_late": (41, 40, 11, False),
    "x3capsule_depart": (40, 41, 11, False),
    "x3capsule_upper": (27, 27, -32, False),
    "x3capsule_above": (27, 27, -33, False),
    "x3capsule_lower": (27, 27, 50, False),
    "x3capsule_below": (27, 27, 51, False),
    "x3capsule_column": (-40, -40, 11, True),
}


def marker(image, stage):
    """Copy the stage stream and advance one pixel across the $4D column."""
    rows = decode_directory(image, DIRECTORIES["X3"])[stage][2]
    event, = (e for e in rows if (e.kind, e.selector) == (3, 0x4D))
    if (event.address, event.parameter, event.x, event.y) != POSITIONS[stage][:4]:
        raise AssertionError(event)
    p = Probe(image, db=6)
    p.put(0x1FAE, stage)
    p.run(0x00DD75, limit=55000)
    x, y = 32 * event.column - 256, event.y - 112
    for at, value in ((0x1E5D, x), (0x1E7A, x - 1), (0x1E60, y), (0x1E7C, y)):
        p.put(at, value, 2)
    p.run(0x00DE3A, limit=3400)
    status = (p.word(BODY), p.word(BODY + 10), p.word(BODY + 5), p.word(BODY + 8))
    if status != (1, 0x4D | event.parameter << 8, event.x, event.y):
        raise AssertionError((stage, status))
    if 0x00DED3 not in p.trace or 0x02D8A7 not in p.trace or 0x00FC88 in p.trace:
        raise AssertionError("The placement reader must admit the record before its first body visit")
    if any(p.byte(at) for at in range(BODY + 64, 0x10D8, 64)):
        raise AssertionError("Unexpected second actor at marker admission")
    return p


def player(p, dx=27, dy=11, column=False, part=4, chip=0):
    """Stage a standing X, one control owner and an unobstructed camera."""
    x, y = POSITIONS[p.byte(0x1FAE)][4:6]
    for at, value in ((0x09D8, 0x0201), (0x09DD, x + dx), (0x09E0, y + dy), (0x09F8, 0xB404)):
        p.put(at, value, 2)
    if not column:
        for at, value in ((0x1E5D, x - 128), (0x1E60, y - 128),
                          (0x1E7A, x - 128), (0x1E7C, y - 128)):
            p.put(at, value, 2)
    for at, value in ((0x1FD1, part), (0x1FD7, chip), (0x1FD2, 16), (0x09FF, 16),
                      (0x0A03, 4), (0x4210, 0x82)):
        p.put(at, value)


def visit(p):
    p.run(0x00DCC0, limit=4400)
    if (p.pc, p.trace.count(0x00FC88), p.m, p.ix, p.db) != (0x00DCE1, 1, 8, 8, 6):
        raise AssertionError("Expected one $4D visit in a complete enemy sweep")


def capsule_contact_runs(image):
    """Return t, dx, dy, phase, remaining, request and local control indicator.

    Phase 1/2 = idle/camera wait. Request 1/2 = initialize/enter scene.
    Control means a nonzero $1F4F with pending $0A7B=$9E in these one-owner
    cases. No player service runs here to consume the request.
    """
    start = marker(image, 6)
    result = {}
    for key, (first, later, dy, column) in CAPSULE_CASES.items():
        p = deepcopy(start)
        player(p, first, dy, column)
        rows = result[key] = []
        for t in range(3):
            if t == 2 and first != later:
                p.put(0x09DD, 1344 + later, 2)
                p.put(0x09E0, 1922 + dy, 2)
            visit(p)
            request = 1 if 0x13C075 in p.trace else 2 if 0x13C16A in p.trace else 0
            control = int(p.byte(0x1F4F) != 0)
            if (p.byte(0x0A7B), p.byte(0x1F4F)) != (0x9E * control, control):
                raise AssertionError("The only control request must be $9E")
            phase = {2: 1, 4: 2}[p.byte(BODY + 2)]
            rows.append([t, p.word(0x09DD) - 1344, p.word(0x09E0) - 1922,
                         phase, p.byte(BODY + 19), request, control])
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class CapsuleAdmission(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_body_admission_matrix_on_all_nine_marker_rows(self):
        for stage, (*_, x, y, reward) in POSITIONS.items():
            start = marker(self.image, stage)
            flag = 0x7E0000 | start.word(BODY + 12)
            self.assertEqual(start.byte(flag), 1)
            if stage == 6:
                self.assertEqual((flag, start.word(0x1E5D), start.word(0x1E60)), (0x7EFA70, 1056, 1824))
            self.assertEqual(start.byte(0x06CCFA + stage), reward)
            mask = 1 << reward if stage != 10 else 0xF0
            self.assertEqual(start.byte(0x06BBFD + reward), mask)
            # Part inventory, second inventory, chip bits, current HP,
            # then reason. None denotes removal with the presence byte retained.
            if stage == 10:
                cases = [(255, 255, 15, 16, 0), (254, 255, 15, 16, None),
                         (255, 254, 15, 16, None), (255, 255, 14, 16, None),
                         (255, 255, 31, 16, None), (255, 255, 15, 15, None),
                         (255, 255, 15, 17, None)]
            elif reward < 4:
                cases = [(255 ^ mask, 0, 0xF0, 16, 0), (mask, 0, 0, 16, None)]
            else:
                base, conflict = mask >> 4, (0x10 if mask != 0x10 else 0x20)
                cases = [(base, 0, 0x0F, 16, 0), (0, 0, 0, 16, 1), (0, 0, conflict, 16, 1),
                         (base, 0, conflict, 16, 2), (0, 0, mask, 16, None)]
            for part, second, chip, hp, reason in cases:
                with self.subTest(stage=stage, part=part, second=second, chip=chip, hp=hp):
                    p = deepcopy(start)
                    for at, value in ((0x1FD1, part), (0x1FD4, second), (0x1FD7, chip),
                                      (0x09FF, hp), (0x1FD2, 16), (0x7FCFFF, 0xAB)):
                        p.put(at, value)
                    visit(p)
                    self.assertEqual(p.byte(flag), 1)
                    self.assertEqual(p.byte(0x7FCFFF), reason or 0)
                    self.assertEqual(0x02D928 in p.trace, reason is None)
                    if reason is None:
                        self.assertEqual([p.word(BODY + i) for i in (0, 2, 14)], [0, 0, 0])
                        self.assertNotIn(0x13C075, p.trace)
                        continue
                    self.assertIn(0x13C075, p.trace)
                    self.assertIn(0x13C0B1, p.trace)
                    self.assertNotIn(0x02D611, p.trace)
                    self.assertEqual([p.word(BODY + i) for i in (0, 2, 5, 8, 14, 32)],
                                     [0x0201, 2, x, y, 0, 0xCC96])
                    self.assertEqual([p.byte(BODY + i) for i in (16, 17, 18, 24, 38, 39, 48)],
                                     [0x88, 0x3F, 2, 0xA0, 0, 1, 2])
                    if reason == 0:
                        player(p, part=part, chip=chip)
                        visit(p)
                        visit(p)
                        left, top = CAMERA[stage]
                        self.assertEqual((p.word(BODY + 2), p.byte(0x0A7B)), (4, 0x9E))
                        self.assertEqual(tuple(p.word(a) for a in (0x1E6E, 0x1E70, 0x1E78, 0x1E7E)),
                                         (left, left, top, top))
                        self.assertEqual(0x13C1A9 in p.trace, stage != 2)

    def test_outer_edges_are_tested_after_solids_and_first_submission(self):
        cases = capsule_contact_runs(self.image)
        for key, (first, later, dy, _) in CAPSULE_CASES.items():
            with self.subTest(key=key):
                dx = 31 if dy in (-32, -33) else first
                entered = int(-40 <= later <= 40 and -32 <= dy <= 50)
                end = dx if later == first else later
                self.assertEqual(cases[key], [[0, first, dy, 1, 0, 1, 0], [1, dx, dy, 1, 9, 0, 0],
                                              [2, end, dy, 1 + entered, 8, 2 * entered, entered]])

    def test_prior_submission_and_player_inhibitors_are_independent(self):
        p = marker(self.image, 6)
        player(p)
        visit(p)
        self.assertEqual(p.byte(BODY + 14), 0)
        before = deepcopy(p)
        visit(p)
        self.assertEqual(p.byte(BODY + 14), 0x81)
        contact = p.trace[p.trace.index(0x13C15E):p.trace.index(0x13C1B4)]
        self.assertIn(0x04CB3C, contact)
        self.assertIn(0x04CB6F, contact)
        self.assertNotIn(0x04CC5C, contact)
        self.assertLess(p.trace.index(0x13C1B4), p.trace.index(0x02D65F))
        # Artificially change only the prior submission byte after initialization.
        # Bit seven alone is cleared by the scanner and cannot enable contact.
        for saved, accepted in ((0x80, False), (1, True), (0x81, True)):
            q = deepcopy(before)
            q.put(BODY + 14, saved)
            visit(q)
            self.assertEqual(0x13C16A in q.trace, accepted)
            self.assertEqual([b for a, b in q.writes if a == BODY + 14], [saved & 127, 0x81])
        for at in (0x0A8E, 0x1F1D):
            q = deepcopy(p)
            q.put(at, 1)
            visit(q)
            self.assertEqual(0x13C15E in q.trace, at != 0x0A8E)
            self.assertNotIn(0x13C16A, q.trace)
            self.assertEqual(q.word(BODY + 2), 0x0102)
        visit(p)
        contact = p.trace[p.trace.index(0x13C15E):p.trace.index(0x13C1B4)]
        for pc in (0x04CB50, 0x04CC5C, 0x04CD6A, 0x04CD65, 0x13C16A, 0x04D1CA):
            self.assertIn(pc, contact)
        self.assertEqual((p.word(BODY + 32), p.byte(0x0A08)), (0xCCB6, 0))

    def test_stationary_camera_not_target_equality_and_no_target_stage(self):
        limits = (0x1E6E, 0x1E70, 0x1E78, 0x1E7E)
        saved = (101, 222, 303, 444)
        for stage in (2, 6):
            p = marker(self.image, stage)
            player(p, -40, column=True, part=4)
            for at, value in zip(limits, saved):
                p.put(at, value, 2)
            for _ in range(3):
                visit(p)
            self.assertEqual(p.word(BODY + 2), 4)
            self.assertEqual(tuple(p.word(0x7FF000 + 2 * i) for i in range(4)), saved)
            self.assertEqual(tuple(p.word(a) for a in limits),
                             saved if stage == 2 else (1280, 1280, 1792, 1792))
            self.assertNotEqual(p.word(0x1E5D), p.word(0x1E7A))
            visit(p)
            if stage == 2:
                self.assertNotIn(0x13C1D4, p.trace)
            else:
                self.assertEqual(p.word(BODY + 2), 4)
                self.assertIn(0x13C1E4, p.trace)
                p.put(0x1E7A, p.word(0x1E5D), 2)
                p.put(0x1E7C, p.word(0x1E60) + 1, 2)
                visit(p)
                self.assertEqual(p.word(BODY + 2), 4)
                p.put(0x1E7C, p.word(0x1E60), 2)
                self.assertNotEqual((p.word(0x1E5D), p.word(0x1E60)), (1280, 1792))
                visit(p)
            self.assertEqual((p.word(BODY + 2), p.byte(BODY + 19)), (0x0204, 8))

    def test_opening_marker_inner_edges_and_refusal_order(self):
        start = marker(self.image, 6)
        for part, chip, reason in ((4, 0, 0), (0, 16, 1), (4, 16, 2)):
            p = deepcopy(start)
            player(p, part=part, chip=chip)
            for t in range(11):
                visit(p)
                self.assertEqual(0x13C1EE in p.trace, t == 4)
                self.assertEqual(0x13C20F in p.trace, 4 <= t <= 9)
                self.assertEqual(0x13C208 in p.trace, t == 10)
                self.assertEqual(0x13C591 in p.trace, t == 10)
                self.assertEqual(p.byte(BODY + 15), 0x80 if t >= 9 else 0)
            self.assertEqual((p.word(BODY + 2), p.byte(0x7FCFFF)), (6, reason))
            if not reason:
                opened = deepcopy(p)
            visit(p)
            if reason:
                self.assertEqual(p.word(BODY + 2), 0x1008)
                self.assertIn(0x13C45C, p.trace)
                self.assertNotIn(0x13C24A, p.trace)
                self.assertEqual((p.byte(0x0A08), p.byte(0x1F4F)), (0, 1))
                continue
            self.assertIn(0x13C22F, p.trace)
            self.assertIn(0x13C24A, p.trace)
            self.assertEqual((p.word(BODY + 2), p.byte(BODY + 15), p.byte(BODY + 19)), (0x0106, 8, 9))
            # Insert X at t11 with the upper solid skipped by action $1E.
            # The lower solid still uses the old marker and moves X before the check.
            for dx, moved in ((-8, -14), (0, -6), (8, 14)):
                q = deepcopy(opened)
                q.put(0x09DD, 1344 + dx, 2)
                q.put(0x09DA, 0x1E)
                visit(q)
                self.assertEqual(q.word(0x09DD) - 1344, moved)
                self.assertEqual(0x13C250 in q.trace, dx == 0)
            # Reposition X only at t12 in the open body. The injected nonzero
            # reason isolates the repeated gate after a successful admission.
            for dx, block, changed in ((-9, 0, 0), (-8, 0, 0), (8, 0, 0), (9, 0, 0), (0, 1, 0), (0, 0, 1)):
                q = deepcopy(p)
                q.put(0x09DD, 1344 + dx, 2)
                q.put(0x0A8E, block)
                q.put(0x7FCFFF, changed)
                visit(q)
                self.assertNotIn(0x13C22F, q.trace)
                self.assertIn(0x13C237, q.trace)
                self.assertEqual(q.word(0x09DD) - 1344, dx)
                self.assertEqual(0x13C24A in q.trace, not (block or changed))
                accepted = not (block or changed) and abs(dx) <= 8
                self.assertEqual(0x13C259 in q.trace, accepted)
                self.assertEqual((q.word(BODY + 2), q.byte(0x0A08), q.byte(0x1F4F)),
                                 (8, 8, 2) if accepted else (0x0106, 0, 1))
                self.assertEqual(q.byte(BODY + 19), 8)


if __name__ == "__main__":
    unittest.main()

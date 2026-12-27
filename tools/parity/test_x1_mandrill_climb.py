"""Control Spark Mandrill's ceiling stride and terrain checks in the stage 06 room."""
from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import M, X
from test_x1_boss_victory import B, _room, _scan
from test_x1_bee_capacity import Reads


FIRST = 430
# X, fixed target X, last included visit. Only the left wall control moves the actor.
STARTS = {"room": (7632, 7576, 626), "right": (7632, 7656, 594), "left": (7472, 7456, 594)}
COLUMNS = ("visit", "x", "y", "upward", "substate", "before", "after", "marker", "stride",
           "wall", "floor", "shake", "previousX", "samples",
           *(f"{axis}{i}" for i in range(1, 7) for axis in ("probeX", "probeY")))


def _check(ok, message):
    if not ok:
        raise ValueError(message)


def material(x, y):
    """The inclusive bounds are the outer edges of the checked 16-pixel cells."""
    _check(7408 <= x < 7712 and 720 <= y < 992, f"Outside measured cells at {x}, {y}")
    if y < 784:
        return 0x3B if y >= 768 and x < 7680 else 0
    if x < 7440:
        return 0x3D if 848 <= y < 896 else 0x3B
    return 0x3B if x < 7680 and (x >= 7664 or y >= 960) else 0


@lru_cache(maxsize=1)
def _choice(image):
    p = _room(image, 6)
    for t in range(1, 429):
        _scan(p, t)
        _check(p.pc in (0x80D50F, 0x80D538), f"Unexpected entrance boundary on visit {t}")
    # Control the RNG input only before the original first-action draw.
    p.put(0xBA6, 1, 2)
    _scan(p, 429)
    _check(p.pc == 0x80D50F and 0x889D62 in p.trace and p.word(B+2) == 2,
           "Did not choose Climb at the end of the entrance")
    _check((p.word(B+5), p.word(B+8), p.byte(B+4), p.byte(B+7), p.word(B+28),
            p.word(0xBAD), p.byte(0xC32)) == (7632, 930, 0, 128, (-1728 & 65535), 7576, 1),
           "Unexpected first action registers")
    return p


def check_cells(image):
    p = deepcopy(_choice(image))
    for x in range(7408, 7712, 16):
        for y in range(720, 992, 16):
            p.d = B
            p.p |= M | X
            p.x &= 255
            p.y &= 255
            p.put(B+5, x, 2)
            p.put(B+8, y, 2)
            p.put(B+41, 0, 2)
            p.run(0x8490A0)
            _check((p.a & 255) == material(x, y), f"Unexpected map cell at {x}, {y}")


def climb_trace(image, case):
    """Run the first boss slot with the map, ordinary animation and motion helpers intact."""
    x, target, last = STARTS[case]
    p = deepcopy(_choice(image))
    if case == "left":
        p.put(B+5, x, 2)
    if case != "room":
        p.put(0xBAD, target, 2)
    rows, points, reads = [], {}, {}
    write = p._write

    def record(address, value, bits):
        pc = p.trace[-1]
        if pc == 0x849101:
            samples.append((p.word(0), p.word(2)))
        if pc in (0x889FBF, 0x88A00B):
            _check(address == B+32 and bits == 16 and p.d == B and p.db == 0x86,
                   "Bad terrain pointer store")
            stores.append((pc, value, p.byte(B+15)))
        if pc in (0x889FC7, 0x889FCB):
            _check(address == B+34 and bits == 16, "Bad previous-X correction")
            bias.append((pc, value))
        write(address, value, bits)

    for t in range(FIRST, last+1):
        samples, stores, bias = [], [], []
        pre_x, sub, before = p.word(B+5), p.byte(B+3), p.byte(B+15)
        p._write = record
        try:
            with Reads(p, 0x86CFB8, 0x86CFDB) as raw:
                _scan(p, t, stop=(0x88A362,))
        finally:
            del p._write
        _check(p.pc == 0x80D50F, f"Unexpected action boundary on visit {t}")
        traverse, drop = sub == 6, sub == 8
        sweep = traverse or drop
        _check((0x8491BE in p.trace) == sweep, "Unexpected terrain pass")
        _check(len(samples) <= 6, "Unexpected sample count")
        wall = floor = previous_x = after = 0
        if sweep:
            _check(len(stores) == 1, f"Missing descriptor on visit {t}")
            writer, address, after = stores[0]
            expected = 0xCFBD + 5*(after & 15) if traverse else 0xCFB8
            _check(address == expected and writer == (0x889FBF if traverse else 0x88A00B),
                   "Unexpected terrain descriptor")
            right = target >= x
            previous_x = pre_x + ((-1 if right else 1) if traverse else 0)
            wanted = [(0x889FCB if right else 0x889FC7, previous_x)] if traverse else []
            _check(bias == wanted and p.word(B+34) == previous_x, "Previous-X mismatch")
            ordered = [writer] + [pc for pc, _ in bias] + [0x8491BE]
            if traverse:
                ordered += [0x8492B9, 0x8492BB]
            indices = [p.trace.index(pc) for pc in ordered]
            _check(indices == sorted(indices), "Wrong sweep order")
            reads[t] = [(pc, a) for pc, a in raw if 0x8491F7 <= pc <= 0x849300]
            _check(reads[t] and all(5 <= a - (0x860000 | address) <= 9 for _, a in reads[t]),
                   "Reads left the measured field range")
            points[t] = samples
            wall = int(bool(p.byte(B+43) & 3))
            floor = int(bool(p.byte(B+43) & 4))
        rows.append([t, p.word(B+5)*256 + p.byte(B+4), p.word(B+8)*256 + p.byte(B+7),
                     (p.word(B+28) ^ 32768)-32768, p.byte(B+3), before if traverse else 0,
                     after if traverse else 0, p.byte(B+15), int(0x889FA2 in p.trace), wall, floor,
                     p.byte(0x1E7A) if 0x84A333 in p.trace else 0, previous_x,
                     len(samples) if sweep else 0,
                     *(v for xy in samples for v in xy), *([0]*(12-2*len(samples)))])
    return rows, points, reads


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class MandrillCeiling(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_loaded_room_and_domain_limits(self):
        check_cells(self.image)
        for x, y in ((7407, 842), (7712, 842), (7632, 719), (7632, 992)):
            with self.assertRaisesRegex(ValueError, "Outside measured"):
                material(x, y)

    def test_grab_old_and_new_markers_stride_and_drop(self):
        rows, points, reads = climb_trace(self.image, "room")
        by_visit = {row[0]: row for row in rows}
        self.assertEqual([r[0] for i, r in enumerate(rows) if i == 0 or r[4] != rows[i-1][4]],
                         [430, 477, 523, 587, 614, 626])
        self.assertEqual([(r[0], r[2], r[3]) for r in rows if r[0] in (430, 449, 450, 477, 588, 614)],
                         [(430, 238208, 1731), (449, 238208, 1731), (450, 236541, 1667),
                          (477, 215724, -61), (588, 215788, -64), (614, 238124, -1728)])
        self.assertEqual([(r[0], r[11]) for r in rows if r[11]], [(477, 10), (614, 30)])
        self.assertEqual([(r[0], r[1]//256, r[5:8]) for r in rows if r[8]],
                         [(555, 7604, [131, 0, 0]), (587, 7576, [131, 0, 0])])
        self.assertEqual((min(points), max(points), len(points)), (524, 614, 91))
        self.assertEqual(points[524][0], (7604, 815))
        self.assertEqual(points[555][0], (7576, 815))
        self.assertEqual(points[614], [(7576, 966)])
        for t, start in ((524, 0x86CFC2), (531, 0x86CFC7), (539, 0x86CFCC),
                         (547, 0x86CFD1), (554, 0x86CFD1), (555, 0x86CFC2)):
            self.assertEqual({a for _, a in reads[t]}, set(range(start, start+5)))
            self.assertEqual(reads[t][0], (0x8492BB, start))
            self.assertEqual(len(points[t]), 6)
        self.assertEqual({a for t in range(588, 615) for _, a in reads[t]},
                         set(range(0x86CFBD, 0x86CFC1)))
        self.assertEqual(by_visit[587][9:11], [0, 0])
        self.assertEqual(by_visit[614][9:11], [0, 1])

    def test_stationary_marker_contacts_both_walls(self):
        # A wall can change the state before the first 28-pixel step.
        for case, t, marker, old, x, first in (
                ("right", 539, 2, 7631, 7631, (7664, 815)),
                ("left", 547, 3, 7473, 7481, (7431, 814))):
            rows, points, reads = climb_trace(self.image, case)
            r = rows[t-FIRST]
            self.assertFalse(any(record[8] for record in rows))
            self.assertEqual((r[1], r[4], r[6:11], r[12]), (x*256, 8, [marker, 0, 0, 1, 0], old))
            self.assertEqual(points[t][0], first)
            self.assertEqual(material(*first), 0x3B)
            self.assertEqual(reads[t][0], (0x8492BB, 0x86CFC2+marker*5))
            self.assertEqual([(a[0], a[1]) for a in rows if a[10]], [(t+27, x*256)])

    def test_target_equality_uses_horizontal_facing(self):
        # Hold X and the room constant. The last player placement is synthetic.
        for target, expected in ((7576, 8), (7632, 6)):
            p = deepcopy(_choice(self.image))
            p.put(0xBAD, target, 2)
            for t in range(430, 524):
                _scan(p, t)
            self.assertEqual(p.byte(B+3), 6)
            p.put(0xBAD, p.word(B+5), 2)
            _scan(p, 524)
            self.assertIn(0x889FDF, p.trace)
            self.assertEqual((p.pc, p.byte(B+43), p.byte(B+3)), (0x80D50F, 0, expected))

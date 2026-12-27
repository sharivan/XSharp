"""Read Spark Mandrill’s actual side probes and wall response in the X1 power plant."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import M, X
from test_x1_boss_victory import B, _opening, _scan
from test_x1_bee_capacity import Reads


FIRST, LAST = 430, 478
STARTS = {"left": (7632, -56), "right": (7504, 56), "tie": (7632, 0)}
COLUMNS = ("visit", "x", "y", "substate", "marker", "timer", "stride", "wall", "shake",
           "fist", "firstProbeX", "firstProbeY", "samples")


def _check(ok, message):
    if not ok:
        raise ValueError(message)


def material(x, y):
    """Only the 17 by 5 map cells checked against the loaded room."""
    _check(7424 <= x < 7696 and 880 <= y < 960, f"Outside measured cells at {x}, {y}")
    if x < 7440:
        return 0x3D if y < 896 else 0x3B
    return 0x3B if 7664 <= x < 7680 else 0


def check_cells(image):
    p = deepcopy(_opening(image, 6)[0])
    for x in range(7424, 7696, 16):
        for y in range(880, 960, 16):
            p.d = B
            p.p |= M | X
            p.x &= 255
            p.y &= 255
            p.put(B+5, x, 2)
            p.put(B+8, y, 2)
            p.put(B+41, 0, 2)
            p.run(0x8490A0)
            _check((p.a & 255) == material(x, y), f"Wrong map cell at {x}, {y}")


def dash_trace(image, case):
    """Keep the original room, target height and gate. Reposition only the rightward control."""
    x, distance = STARTS[case]
    p = deepcopy(_opening(image, 6)[0])
    _check((p.word(B+5), p.word(B+8), p.byte(B+4), p.byte(B+7), p.word(B+28), p.byte(B+47)) ==
           (7632, 930, 0, 128, (-1728 & 65535), 0), "Unexpected first dash input")
    if case == "right":
        p.put(B+5, x, 2)
    p.put(0xBAD, x+distance, 2)
    p.put(0xC32, 1)
    rows, points, operands = [], {}, {}
    write = p._write

    def record(address, value, bits):
        if p.trace[-1] == 0x849101:
            # The map resolver preserves $00/$02 until staging the material table pointer.
            samples.append((p.word(0), p.word(2)))
        write(address, value, bits)

    for t in range(FIRST, LAST+1):
        samples = []
        p._write = record
        try:
            with Reads(p, 0x86CFD1, 0x86CFDB) as raw:
                _scan(p, t, stop=(0x88A362,))
        finally:
            del p._write
        _check(p.pc == 0x80D50F, f"Unexpected action boundary on visit {t}")
        stride = 0x88A0D6 in p.trace
        contact = bool(p.byte(B+43) & 3)
        if stride:
            ordered = (0x88A0D6, 0x88A0DF, 0x88A0E3, 0x8492B9, 0x8492BB, 0x8492D5, 0x88A104, 0x88A108)
            order = [p.trace.index(pc) for pc in ordered]
            _check(order == sorted(order), f"Unexpected descriptor order on visit {t}")
            points[t] = samples
            operands[t] = [(pc, addr) for pc, addr in raw if 0x8491F7 <= pc <= 0x849300]
        first_x, first_y = samples[0] if stride else (0, 0)
        rows.append([t, p.word(B+5)*256 + p.byte(B+4), p.word(B+8)*256 + p.byte(B+7),
                     p.byte(B+3), p.byte(B+15), p.byte(B+52), int(stride), int(stride and contact),
                     p.byte(0x1E79) if 0x84A311 in p.trace else 0,
                     int(0x88A108 in p.trace or 0x88A12B in p.trace),
                     first_x, first_y, len(samples) if stride else 0])
    return rows, points, operands


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class MandrillDashGeometry(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_materials_for_both_shapes_are_present_in_the_room(self):
        check_cells(self.image)
        with self.assertRaisesRegex(ValueError, "Outside measured"):
            material(7423, 928)

    def test_geometry_includes_the_fist_and_the_fifth_byte(self):
        # The direct read tested by X1MandrillAtlasTests is five bytes earlier.
        def fields(addr):
            raw = asm.read(self.image, addr, 5)
            return tuple([(v ^ 128)-128 for v in raw[:2]] + list(raw[2:]))

        self.assertEqual(fields(0x86CFD1), (-29, -28, 12, 15, 0))
        self.assertEqual(fields(0x86CFD6), (-24, -4, 24, 7, 3))
        for case, hit, x, head, first, wall in (
                ("left", 470, 7488, 0x8492CA, (7580, 926), (7436, 926)),
                ("right", 461, 7615, 0x8492D0, (7556, 926), (7664, 926))):
            rows, points, reads = dash_trace(self.image, case)
            self.assertEqual(list(points), list(range(434, hit+1)))
            self.assertEqual([r[0] for r in rows if r[7]], [hit])
            self.assertEqual([(r[0], r[1], r[2], r[8]) for r in rows if r[8]],
                             [(hit, x*256, 930*256+128, 30)])
            self.assertEqual(points[434][:3], [first, (first[0], 922), (first[0], 930)])
            self.assertEqual(points[hit][0], wall)
            self.assertEqual(points[hit][1:],
                             ([(7464, 937), (7440, 937), (7488, 937)] if case == "left" else
                              [(7639, 937), (7615, 937), (7663, 937)]))
            self.assertEqual([len(points[t]) for t in points], [6]*(hit-434) + [4])
            self.assertEqual([t for t, pair in points.items() if material(*pair[0])], [hit])
            for t, operands in reads.items():
                self.assertEqual(operands[:3], [(0x8492BB, 0x86CFD6), (head, 0x86CFD8), (0x8492D5, 0x86CFD7)])
                if t < hit:
                    self.assertIn((0x8492E9, 0x86CFDA), operands)
                    self.assertIn((0x8492FD, 0x86CFDA), operands)
                else:
                    self.assertNotIn(0x86CFDA, [addr for _, addr in operands])

    def test_same_x_hits_the_wall_gate_without_a_stride(self):
        rows, points, reads = dash_trace(self.image, "tie")
        self.assertEqual((points, reads), ({}, {}))
        self.assertEqual({(r[1], r[2]) for r in rows}, {(7632*256, 930*256+128)})
        self.assertEqual([r[0] for r in rows if r[8]], [460])
        self.assertEqual([r[0] for r in rows if r[9]], list(range(461, LAST+1)))


if __name__ == "__main__":
    unittest.main()

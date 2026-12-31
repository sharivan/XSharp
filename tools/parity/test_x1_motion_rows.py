"""X1 USA. Separate state velocities, terrain grade and the crossing axis."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_placements import decode_directory, DIRECTORIES
from native_probe import C, N, V, Z, Probe

PLAYER = 0x0BA8
EVENT = 0x1D08
ROWS = {2: (256, 0, 0), 4: (376, 0, 0), 0x14: (885, 0, 0), 0x2E: (-138, 512, 64)}


class ReadProbe(Probe):
    """Observe only the five reviewed data sites and the two orientation loads."""
    def __init__(self, image, **kwargs):
        super().__init__(image, db=0x86, **kwargs)
        self.reads = []

    def _data(self, name, mode, arg, pc):
        if pc in (0x819937, 0x819944, 0x81994B, 0x819968, 0x81F96C, 0x849AE7, 0x849AFF):
            self.reads.append((pc, self._effective(mode, arg), self.m, self.ix, name, self.db))
        return super()._data(name, mode, arg, pc)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to the approved X1 image")
class MotionRows(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_five_bytes_per_state_and_no_sixth_byte(self):
        for action, (vx, vy, gravity) in ROWS.items():
            for face in (0, 64):
                p = ReadProbe(self.image, d=PLAYER, y=0xCD)
                p.put(PLAYER + 2, 0xEE00 | action, 2)
                p.put(PLAYER + 0x11, face ^ 64)
                p.put(PLAYER + 0x68, ((face | 0x80) << 8) | 0x40, 2)
                p.put(PLAYER + 0x1F, 0xA1)
                p.run(0x81992A, stop=(0x819950,))
                base = 0x86B9B1 + 3 * action
                with self.subTest(action=action, facing=face):
                    self.assertEqual(p.reads, [(0x819937, base, 16, 8, "LDA", 0x86),
                                               (0x819944, base + 2, 16, 8, "LDA", 0x86),
                                               (0x81994B, base + 4, 8, 8, "LDA", 0x86)])
                    self.assertEqual((p.word(PLAYER + 26), p.word(PLAYER + 28), p.byte(PLAYER + 30)),
                                     ((vx if face else -vx) & 65535, vy, gravity))
                    self.assertEqual((p.x, p.y, p.byte(0), p.byte(PLAYER + 31)), (3 * action, 0xCD, action, 0xA1))
                    self.assertEqual((p.pc, p.d, p.m, p.ix, p.s), (0x819950, PLAYER, 8, 8, 0x1FF))
                    self.assertEqual(p.p & (V | Z), (V if face else 0) | (0 if gravity else Z))

    def test_grade_uses_velocity_then_pose_but_velocity_sign_uses_facing(self):
        powers = (456, 376, 408, 376, 376, 376)
        used = set()
        for raw in (*range(14), 0x82, 0x83, 255):
            if raw == 0 or 13 <= raw <= 0x82:
                grade = 4
            elif raw > 0x82:
                grade = 0
            else:
                grade = sum(raw >= v for v in (3, 5, 9))
            for previous in (0, -1, 1):
                for pose in (0, 64):
                    right = previous > 0 if previous else bool(pose)
                    if grade == 4:
                        row = 4 if right else 5
                    else:
                        row = grade ^ int(right)
                    used.add(row)
                    for facing in (0, 64):
                        p = ReadProbe(self.image, d=PLAYER, y=0xA5)
                        p.put(PLAYER + 0x2E, raw)
                        p.put(PLAYER + 0x11, pose)
                        p.put(PLAYER + 0x69, facing)
                        p.put(PLAYER + 26, previous & 65535, 2)
                        p.put(PLAYER + 28, 0x9971, 2)
                        p.run(0x819960)
                        expected = []
                        if right and grade < 4:
                            site = 0x849AE7 if previous else 0x849AFF
                            expected.append((site, 0x86BB9A + grade, 8, 8, "LDA", 0x86))
                        expected.append((0x819968, 0x86BA65 + row * 2, 16, 8, "LDA", 0x86))
                        with self.subTest(code=raw, old=previous, pose=pose, facing=facing):
                            self.assertEqual(p.reads, expected)
                            speed = (powers[row] if facing else -powers[row]) & 65535
                            self.assertEqual((p.a, p.word(PLAYER + 26), p.word(PLAYER + 28)), (speed, speed, 0x9971))
                            self.assertEqual((p.x, p.y, p.m, p.ix, p.db, p.d, p.s), (2 * row, 0xA5, 8, 8, 0x86, PLAYER, 0x1FF))
        self.assertEqual(used, set(range(6)))

    def test_unscaled_word_read_uses_one_axis_and_reads_the_neighbor(self):
        markers = [(stage, e) for stage, (_, _, events, *_) in
                   enumerate(decode_directory(self.image, DIRECTORIES["X1"]))
                   for e in events if (e.kind, e.selector) == (2, 4)]
        self.assertEqual(len(markers), 18)
        self.assertEqual({e.parameter for _, e in markers}, set(range(12)))
        addresses = set()
        for stage, event in markers:
            parameter = event.parameter
            axis = 8 if parameter == 0 else 5
            for difference in (-1, 0, 1):
                p = ReadProbe(self.image, d=EVENT, m=16, ix=8, y=0xAB, p=V)
                p.put(EVENT + 11, parameter)
                for offset, value in ((5, event.x), (8, event.y)):
                    p.put(EVENT + offset, value, 2)
                    p.put(PLAYER + offset, value + (difference if offset == axis else 1 - difference), 2)
                p.run(0x81F96A)
                with self.subTest(stage=stage, parameter=parameter, difference=difference):
                    self.assertEqual(p.reads, [(0x81F96C, 0x86E45B + parameter, 16, 8, "LDA", 0x86)])
                    addresses.update((p.reads[0][1], p.reads[0][1] + 1))
                    self.assertEqual((p.x, p.y, p.a), (axis, 0xAB, p.word(PLAYER + axis)))
                    flags = N if difference < 0 else C | Z if difference == 0 else C
                    self.assertEqual(p.p & (N | V | C | Z), flags | V)
                    self.assertEqual((p.m, p.ix, p.db, p.d, p.s), (16, 8, 0x86, EVENT, 0x1FF))
        self.assertEqual(addresses, set(range(0x86E45B, 0x86E468)))


if __name__ == "__main__":
    unittest.main()

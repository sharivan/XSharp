"""Native X3 USA position, velocity and timing controls for actor motion."""
import os
import unittest

from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x3_task_resume import asm
from x3_task_work import MotionTrace


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3ActorMotionWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def exercise(self, kind, x, y, vx, vy, ax, ay, after, expected, penalty):
        for page in (0x1118, 0x1100):
            with self.subTest(kind=kind, page=hex(page), vx=vx, vy=vy, ax=ax, ay=ay):
                p = Probe(self.image, d=page, db=6)
                if kind == 8 and vx < 0:
                    p.p &= ~0x20  # $01:A928 enters horizontal recoil with M=16.
                original = p.p
                for offset, value, width in ((4, x, 3), (7, y, 3), (26, vx & 65535, 2),
                                             (28, vy & 65535, 2), (30, ay, 1), (31, ax, 1)):
                    p.put(page + offset, value, width)
                p.trace = PlayerTrace(p)
                trace = MotionTrace()
                start = trace.entries[kind]
                trace.observe(p, 0, start)
                p.run(start, limit=80)
                self.assertEqual(original, p.p)
                final = p.trace[-1]
                trace.observe(p, len(p.trace)-1, final)
                clocks = [cost(*op, dest) for op, dest in zip(p.trace.operations, p.trace[1:] + [p.pc])]
                self.assertEqual(expected - (0 if page & 255 else penalty), sum(clocks))
                result = trace.project([(0, len(clocks))], clocks, sum(clocks) + 13)
                self.assertEqual(13, result["Other"])
                move, = result["Moves"]
                self.assertEqual(dict(Kind=kind, Page=page, Ax=ax, Ay=ay), move["Entry"])
                self.assertEqual(dict(X=x, Y=y, Vx=vx, Vy=vy), move["Before"])
                self.assertEqual(dict(zip(("X", "Y", "Vx", "Vy"), after)), move["After"])
                self.assertIsNone(trace.project([(0, len(clocks)-1)], clocks, sum(clocks)))

    def test_signed_and_unsigned_acceleration_before_axis_integration(self):
        for kind, ax, vx, vy, dx, dy, clocks, penalty in (
            (0, 8, -6, -2, -6, 2, 1200, 108), (1, 8, 10, -2, 10, 2, 1154, 108),
            (2, 8, -6, 8, -6, -8, 1122, 108), (3, 8, 10, 8, 10, -8, 1076, 108),
            (4, 8, 2, -2, 2, 2, 1002, 90), (5, 8, 2, 8, 2, -8, 924, 90),
            (6, 8, 2, 3, 2, -3, 728, 72), (7, 128, 130, -2, 130, 2, 1302, 108),
            (7, 255, 3, -2, 3, 2, 1302, 108), (8, 8, 2, 3, 2, 0, 374, 36),
            (9, 8, 2, 3, 0, -3, 388, 36),
        ):
            after = ((0xFFFFF0 + dx) & 0xFFFFFF, 16 + dy, vx, vy)
            self.exercise(kind, 0xFFFFF0, 16, 2, 3, ax, 5, after, clocks, penalty)

    def test_speed_word_and_position_wraps(self):
        for kind, vx, vy, ax, ay, new_x, new_y, clocks, penalty in (
            (0, -32768, -32768, 1, 1, 32767, 32767, 1152, 108),
            (3, 32767, 32767, 1, 1, -32768, -32768, 1124, 108),
            (7, -32768, 32767, 127, 128, 32641, -32641, 1302, 108),
            (7, 32767, 32767, 128, 255, -32641, -32768, 1328, 108),
            (6, -1, -1, 12, 3, -1, -1, 776, 72),
            (8, -1, -1, 0, 0, -1, -1, 380, 36),
            (9, -1, -1, 0, 0, -1, -1, 394, 36),
        ):
            x = 0 if kind == 9 else new_x & 0xFFFFFF
            y = 0xFFFFFF if kind == 8 else (0xFFFFFF - new_y) & 0xFFFFFF
            self.exercise(kind, 0, 0xFFFFFF, vx, vy, ax, ay, (x, y, new_x, new_y), clocks, penalty)


if __name__ == "__main__":
    unittest.main()

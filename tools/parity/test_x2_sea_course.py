"""P04. X2 USA Sea Canthller's waypoint and velocity path, with no movie or device dump."""
from math import asin, isqrt, pi, sin
import os
import re
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game, read
from native_cx4_bridge import SynchronousMath, cpu
from native_cx4_segments import signed
from native_probe import C, M, N, V, X, Z


BODY = 0x0D18
ENTRY = 0x07D817
END = 0x07D827


class Polar:
    """Supply the three numerical lookups used by these two commands, on demand."""
    def __getitem__(self, i):
        if 0x100 <= i < 0x200:
            return isqrt((i-0x100) << 40)
        if 0x200 <= i < 0x280:
            return int(sin(pi*(i-0x200)/256)*(1 << 24))
        if 0x280 <= i < 0x300:
            # The consumer at 09:76 reads only the high byte.
            return int(asin((i-0x280)/128)*256/pi) << 16
        raise ValueError(f"Unexpected mathematical lookup {i:03X}")


def word(p, at):
    return signed(p.word(at), 16)


def point(p):
    return tuple(p.word(BODY+i)*256+p.byte(BODY+i-1) for i in (5, 8))


def velocity(p):
    return tuple(word(p, BODY+i) for i in (26, 28))


def body(image, x=32999, y=307245, cursor=0, speed=512, player=355):
    p = cpu("X2", image, BODY)
    p.put(BODY, 0x0201, 2)
    p.put(BODY+4, x, 3)
    p.put(BODY+7, y, 3)
    p.put(BODY+0x35, cursor, 2)
    p.put(BODY+0x37, speed, 2)
    p.put(0x1F57, 4, 2)
    p.put(0x09DD, player, 2)
    return p


def target(image, dx, up, heading=0, speed=384):
    p = body(image, 500*256+255, 600*256+1, 5, speed)
    p.put(0x1F53, 500+dx, 2)
    p.put(0x1F55, 600-up, 2)
    p.put(BODY+0x39, heading, 2)
    p.put(BODY+3, 2)
    p.put(0x09CC, 1)
    return p


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2")
class SeaCourse(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_first_target_then_gate_request_and_post_command_velocity(self):
        # Use the body fields before 205. Hold player X at 355 throughout so
        # the magnitude lookup stays in the same bin. Stop before the tail.
        p = body(self.image)
        p.put(BODY+26, 128, 2)
        requests = []
        with SynchronousMath(self.image, Polar()).attach(p) as unit:
            for n in range(205, 238):
                clock = n-26
                p.put(0x09CC, clock)
                before = len(unit.calls)
                p.run(ENTRY, stop=(END,), hooks={0x851E: lambda q: requests.append((n, q.a & 255))})
                self.assertEqual((p.db, p.d, p.m, p.ix), (6, BODY, 8, 8))
                self.assertEqual((p.word(0x1F53), p.word(0x1F55), p.word(BODY+53)), (192, 1200, 5))
                self.assertEqual((p.byte(BODY+2), p.byte(BODY+3)), (2, 0) if n == 237 else (0, 2))
                self.assertEqual(point(p), (33510+(n-205)*383, 307245))
                self.assertEqual(velocity(p), (511 if n == 205 else 383, 0))
                self.assertEqual(p.word(BODY+55), 384)
                self.assertLess(p.trace.index(0x07DB87), p.trace.index(0x00D9AF))
                pcs = [call.pc for call in unit.calls[before:]]
                self.assertEqual(pcs, [16] if n == 205 else [] if n == 237 else [31, 16])
                if n < 237:
                    self.assertLess(p.trace.index(0x07DB57), p.trace.index(0x07DB87))
                    self.assertEqual(unit.calls[-1].args, (0, 512 if n == 205 else 384))
        self.assertEqual(requests, [(n, 0x70) for n in (210, 218, 226, 234)])
        self.assertEqual(point(p), (45766, 307245))

    def test_next_waypoint_does_not_steer_on_the_loading_visit(self):
        p = body(self.image, 94918, 307245, 8, 128, 313)
        with SynchronousMath(self.image, Polar()).attach(p) as unit:
            for n, pose, pair in ((468, (95045, 307245), (127, 0)), (469, (95172, 307239), (127, 6))):
                p.put(0x9CC, n-287)
                p.run(ENTRY, stop=(END,))
                self.assertEqual((p.word(0x1F53), p.word(0x1F55), p.word(BODY+53)), (576, 1152, 13))
                self.assertEqual((point(p), velocity(p)), (pose, pair))
            self.assertEqual([(v.pc, v.args) for v in unit.calls],
                             [(16, (0, 128)), (31, (205, 48)), (16, (4, 128))])

    def test_all_34_waypoints_and_the_next_operation_at_each_cursor(self):
        source = ROOT/"XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerRoute.cs"
        rows = re.findall(r"\[0x([0-9A-F]{2})\] = new\(0x([0-9A-F]{2}), Operation\.Waypoint, (\d+), (\d+)\)",
                          source.read_text(encoding="utf-8"))
        self.assertEqual(len(set(a for a, _, _, _ in rows)), 34)
        for key, following, x, y in rows:
            start, end = int(key, 16), int(following, 16)
            self.assertEqual(read(self.image, 0x06CB7D+start, 1)[0], 0)
            p = body(self.image, int(x)*256, int(y)*256, start)
            p.put(0x09CC, 1)
            with SynchronousMath(self.image, Polar()).attach(p) as unit:
                p.run(0x07D858)
                self.assertEqual((p.word(0x1F53), p.word(0x1F55)), (int(x), int(y)), key)
                self.assertEqual((p.byte(BODY+3), p.word(BODY+53)), (2, end))
                self.assertEqual(p.byte(0x1F5D), int(end >= 0xB8))
                p.run(0x07D858)
                self.assertEqual((p.byte(BODY+3), p.word(BODY+53)), (0, end))
                self.assertEqual(p.byte(BODY+2), read(self.image, 0x06CB7D+end, 1)[0])
                self.assertEqual([c.pc for c in unit.calls], [16])

    def test_advance_flag_uses_the_incremented_cursor_and_never_clears_here(self):
        # Three consecutive real route records. $B3+$05 is the first one
        # that posts the late-route flag. A preexisting flag survives $AE.
        for old, location in ((0xAE, (2880, 1360)), (0xB3, (2816, 1280)), (0xB8, (2816, 1168))):
            for prior in (0, 0xA4):
                p = body(self.image, cursor=old)
                p.put(0x1F5D, prior)
                with SynchronousMath(self.image, Polar()).attach(p):
                    p.run(0x07D858)
                self.assertEqual((p.word(0x1F53), p.word(0x1F55)), location)
                self.assertEqual((p.word(BODY+53), p.byte(BODY+3)), (old+5, 2))
                self.assertEqual(p.byte(0x1F5D), 1 if old+5 >= 0xB8 else prior)
                self.assertEqual(0x07D87C in p.trace, old >= 0xB3)

    def test_both_integer_deltas_must_be_strictly_inside(self):
        for dx in (-16, -15, 0, 15, 16):
            for up in (-16, -15, 0, 15, 16):
                p = target(self.image, dx, up)
                p.put(BODY+26, 0xFF31, 2)
                p.put(BODY+28, 123, 2)
                with SynchronousMath(self.image, Polar()).attach(p) as unit:
                    p.run(0x07D858)
                hit = abs(dx) < 16 and abs(up) < 16
                self.assertEqual(0x07D8A7 in p.trace, abs(dx) < 16)
                self.assertEqual(0x07D8B8 in p.trace, hit)
                self.assertEqual((p.byte(BODY+2), p.byte(BODY+3)), (2, 0) if hit else (0, 2))
                if hit:
                    self.assertFalse(unit.calls)
                    self.assertEqual(velocity(p), (-207, 123))
                else:
                    self.assertEqual([c.pc for c in unit.calls], [31, 16])
                    self.assertEqual(unit.calls[0].args, (dx & 65535, up & 65535))
        for axis in (0, 1):
            p = target(self.image, 0, 0)
            p.put((0x1F53, 0x1F55)[axis], (500, 600)[axis]+0x8000, 2)
            p.run(0x07D858, stop=(0x07D8C8,))
            self.assertEqual((p.pc, p.a, p.m), (0x07D8C8, 0x8000, 16))

    def test_signed_difference_and_unclamped_step_across_the_boundary(self):
        trials = ((100, 42, 31, 32, 35), (100, 42, 35, 32, 31), (100, 42, 32, 32, 32),
                  (-16, 0, 252, 256, 248), (100, -1, 0, 512, 0), (100, -42, -30, 480, -34))
        for dx, up, current, raw, expected in trials:
            p = target(self.image, dx, up, current)
            with SynchronousMath(self.image, Polar()).attach(p) as unit:
                p.run(0x07D858)
            self.assertEqual(unit.calls[0].result[2], raw)
            self.assertEqual(0x07D8F8 in p.trace, raw >= 256)
            self.assertEqual(0x07D911 in p.trace, expected != current)
            self.assertEqual(word(p, BODY+57), expected)
            self.assertEqual(unit.calls[1].args, (expected & 511, 384))

    def test_polar_call_restores_status_and_copies_the_low_words(self):
        for heading, speed, expected in ((0, 512, (511, 0)), (4, 128, (127, 6)),
                                         (-128, 256, (0, -256)), (512, 384, (383, 0))):
            p = body(self.image, speed=speed)
            p.put(BODY+57, heading, 2)
            p.p = flags = M | X | C | N | V | Z
            p.x = 0xFE
            with SynchronousMath(self.image, Polar()).attach(p) as unit:
                p.run(0x07DB57)
            call, = unit.calls
            self.assertEqual((call.pc, call.args), (0x10, (heading & 511, speed)))
            self.assertEqual((p.p, p.d, p.db, p.x, p.y), (flags, BODY, 6, 0xFE, 0x10))
            self.assertEqual(velocity(p), expected)
            self.assertEqual(p.a, expected[1] & 65535)
            self.assertEqual(p.word(BODY+57), heading & 65535)


if __name__ == "__main__":
    unittest.main()

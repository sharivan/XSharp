"""US X3 Frost windup, including nested graphics work in bank zero."""
import os
import unittest

from native_probe import Probe
from native_x3_catfish_scenes import FROST, load_scene, word
from native_x3_catfish_scheduler import TaskProbe
from x3_task_work import CameraTrace, asm, cost


ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


def clocks(trace, p):
    return [cost(*op, dest) for op, dest in zip(trace.operations, trace[1:] + [p.pc])]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3")
class FrostWindup(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def body(self, routine=2, upload=255, disabled=0, right=True, resident=1,
             pose=0x39, flags=0, previous=0, outside=False):
        p = Probe(self.image, d=0x10D8, db=6)
        for k, v in ((0, 1), (1, routine), (5, 80), (8, 100), (10, 13), (14, 1), (16, 255),
                     (17, 64 if right else 0), (22, 16), (48, disabled), (55, previous),
                     (56, upload), (0x9DD, 80), (0x9E0, 100), (0x9E9, 64 if right else 0),
                     (0x9EF, pose), (0x1F64, resident), (0x09D3, 30)):
            p.put(p.d+k if k < 64 else k, v)
        p.put(0x1E5D, 1024 if outside else 0, 2)
        # Keep the terrain JSR, wrapper and return. Stub only the nested
        # services that the production replay prices independently.
        hooks = {0x04BE53: lambda q: setattr(q, "a", 0),
                 0x04C0F7: lambda q: q.put(q.d+43, 0),
                 0x04B94A: lambda q: q.put(q.d+15, flags)}
        p.trace = trace = CameraTrace(p)
        p.run(0x01A672, hooks=hooks, limit=9000)
        counts = clocks(trace, p)
        work = sum(counts)
        for calls in (trace.motion.calls, trace.visibility.calls):
            for start, end, *_ in calls:
                work -= sum(counts[start:end])
        return p, work

    def test_launch_facing_anchor_and_deferred_uploads(self):
        for right, pose, resident, expected, x in ((True, 0x39, 0, 6748, 110), (True, 0x39, 1, 4896, 110),
                                                    (False, 0x39, 1, 4800, 50), (True, 0, 1, 4230, 80)):
            p, work = self.body(routine=0, right=right, pose=pose, resident=resident)
            self.assertEqual((work, p.word(p.d+5), p.byte(p.d+48)), (expected, x, 4))
            self.assertEqual((p.byte(p.d+56), p.byte(0x1F64), p.byte(0xA4)),
                             (255, 1, 0) if resident else (1, 1, 8))
        for upload, pending, disabled, expected in ((1, 4, 3, 3060), (0, 3, 0, 3046), (255, 4, 3, 1192)):
            p, work = self.body(upload=upload, disabled=pending)
            self.assertEqual((work, p.byte(p.d+48), p.byte(0xA4)), (expected, disabled, 0 if upload == 255 else 8))

    def test_cue_change_flight_transition_and_visibility(self):
        for flags, previous, expected, cursor in ((0, 0, 1154, 30), (1, 0, 1814, 0),
                                                   (1, 1, 1200, 30), (2, 1, 1292, 30)):
            p, work = self.body(flags=flags, previous=previous)
            self.assertEqual((work, p.byte(p.d+55), p.byte(0x09D3)), (expected, flags, cursor))
        for right, expected, acceleration in ((True, 3614, 240), (False, 3550, 16)):
            p, work = self.body(flags=128, right=right)
            self.assertEqual((work, p.byte(p.d+2), p.byte(p.d+31)), (expected, 2, acceleration))
        p, work = self.body(outside=True)
        self.assertEqual((work, p.byte(p.d+1)), (1194, 10))

    @unittest.skipUnless(ROOT, "Requires Frost Shield")
    def test_live_wrapper_retains_uploads_and_links_every_nested_service(self):
        scene = load_scene(ROOT, FROST)
        for n, expected in ((168, 6748), (169, 3060), (170, 3046), (171, 1154),
                            (182, 1814), (183, 1200), (220, 1154), (236, 1292),
                            (238, 3614), (573, 4896), (574, 1192), (621, 2308),
                            (643, 4768), (653, 3614), (683, None)):
            with self.subTest(sample=n):
                p = TaskProbe(self.image, scene.sample(n-1))
                start = p.admit(scene.pad(n), word(scene.sample(n), 0x02FD))
                p.run(start, stop=(0x9987,), limit=20000)
                p.trace = trace = CameraTrace(p)
                p.run(0x9987, stop=(0x9C54,), limit=45000)
                work = clocks(trace, p)
                data = trace.sweep(work)
                if n in (168, 573):
                    # The windup subtotal excludes the terrain query at the muzzle.
                    at = trace.index(0x01A6B6)
                    start, direct, x, y = next(row for row in trace.terrain if row[0] > at)
                    self.assertEqual((0x04BE53, True, 0, 0), (trace[start], direct, x, y))
                    self.assertEqual(2268, sum(work[start:trace.index(0x04BE52, start)]))
                for begin, end, *_ in trace.frost.calls:
                    self.assertEqual(trace[begin-1]+4, trace[end])
                if expected is None:
                    self.assertNotIn("Windups", data)
                    continue
                before = next(data[k]["Other"] for k in ("Taps", "Idle", "Markers", "Sparks", "Dust", "Arcs", "Action")
                              if k in data)
                self.assertEqual(before - data["Windups"]["Other"], expected)
                if n in (220, 621):
                    self.assertEqual(data["Windups"]["Other"], 0)

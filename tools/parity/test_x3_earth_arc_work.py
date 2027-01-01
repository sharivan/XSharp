"""X3 USA Earth Commander pair, from the projectile handler through its RTL."""
import os
import unittest

from native_probe import Probe
from x3_task_work import CameraTrace, asm, cost


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class EarthArcWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def visit(self, *, routine=2, timer=7, owner=2, phase=0, visible=129, vx=0, vy=208,
              submitted=0, carry=0, x=2000, protected=0, variant=0, facing=43, cached=None):
        arc, body = 0x1358, 0x0D18
        p = Probe(self.image, d=arc, db=6)
        for address, value in ((arc, 1), (arc+10, 4), (arc+11, variant), (arc+17, 107), (arc+22, 9),
                               (body, 1), (body+1, owner), (body+2, phase), (body+10, 6),
                               (body+14, visible), (body+17, facing), (body+4, 107), (body+7, 249),
                               (0x0A62, protected)):
            p.put(address, value)
        for address, value in ((arc+62, body), (body+5, x), (body+8, 1095), (body+26, vx & 65535),
                               (body+28, vy & 65535), (0x1E5D, 1745), (0x1E60, 1024),
                               (0x09DD, 1875), (0x09E0, 1167), (0x09F8, 0xB404)):
            p.put(address, value, 2)
        if routine:
            p.run(0x04EC0A, limit=2000)
            p.put(arc+1, routine)
            p.put(arc+57, timer)
            p.put(arc+14, submitted)
        if cached is not None:
            p.put(arc+56, cached)
        p.p = p.p & ~1 | carry
        p.trace = trace = CameraTrace(p)
        p.run(0x04EC0A, limit=5000)
        clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [0xDAC0])]
        return p, trace, clocks, trace.services(clocks, [(0, len(trace))], [])

    def test_initialization_through_retirement_excludes_existing_services(self):
        for args, expected in ((dict(routine=0), 2176), (dict(), 2232),
                               (dict(submitted=1), 2478), (dict(submitted=1, timer=1), 2518),
                               (dict(routine=4, timer=0), 502)):
            with self.subTest(args=args):
                _, _, _, row = self.visit(**args)
                call = row["Arcs"]
                self.assertEqual(0, call["Other"])
                rest = row.get("Collisions", row.get("Visibility", row))
                self.assertEqual(expected, rest.get("Other", row["Measured"]))

    def test_phase_and_countdown_can_both_request_retirement_before_the_last_projection(self):
        for args, clocks in ((dict(owner=4), 1736), (dict(visible=0), 1790), (dict(x=2222), 1930),
                             (dict(phase=4, submitted=1, timer=1), 2558)):
            with self.subTest(args=args):
                p, _, _, row = self.visit(vx=-256, vy=-256, carry=1, **args)
                self.assertEqual(0, row["Arcs"]["Other"])
                rest = row.get("Collisions", row.get("Visibility", row))
                self.assertEqual(clocks+48, rest.get("Other", row["Measured"]))
                self.assertEqual((4, 108, 249), (p.byte(0x1359), p.byte(0x135C), p.byte(0x135F)))

    def test_rotating_pair_starts_before_the_released_owner_is_read(self):
        for variant, cost in ((0x80, 4146), (0x81, 4216)):
            for facing in (43, 107):
                args = dict(owner=0, visible=0, variant=variant, facing=facing)
                cpu, trace, clocks, _ = self.visit(routine=0, **args)
                self.assertEqual(cost, sum(clocks))
                self.assertEqual((2, facing ^ 64, 5, 2),
                                 tuple(cpu.byte(0x1358 + i) for i in (1, 56, 57, 58)))
                self.assertNotIn(0x04EC85, trace)
                for cached in (43, 107):
                    for vx, vy, extra in ((0, 0, 0), (-256, 0, 8), (0, -501, 40), (-256, -501, 48)):
                        with self.subTest(variant=variant, facing=facing, cached=cached, vx=vx, vy=vy):
                            cpu, trace, clocks, _ = self.visit(timer=5, cached=cached, vx=vx, vy=vy, **args)
                            self.assertEqual(1826 + (cached != facing) * 100 + extra, sum(clocks))
                            self.assertEqual((4, facing, 4, 2),
                                             tuple(cpu.byte(0x1358 + i) for i in (1, 56, 57, 58)))
                            self.assertLess(trace.index(0x04ED55), trace.index(0x04EC85))
                            self.assertNotIn(0x04B94A, trace)

    def test_rotating_protected_and_truncated_calls_remain_measured(self):
        self.assertNotIn("Arcs", self.visit(variant=128)[3])
        self.assertNotIn("Arcs", self.visit(submitted=1, protected=1)[3])
        _, trace, clocks, _ = self.visit()
        self.assertNotIn("Arcs", trace.services(clocks, [(0, len(trace)-1)], []))

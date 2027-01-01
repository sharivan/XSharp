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
              submitted=0, carry=0, x=2000, protected=0, variant=0, facing=43, cached=None, segment=2):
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
        if variant in (128, 129) and routine:
            p.put(arc+58, segment)
        p.p = p.p & ~1 | carry
        p.trace = trace = CameraTrace(p)
        p.run(0x04EC0A, limit=5000)
        clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [0xDAC0])]
        return p, trace, clocks, trace.services(clocks, [(0, len(trace))], [])

    def test_rotating_arcs_leave_as_soon_as_the_owner_starts_to_break(self):
        for variant in (128, 129):
            for phase in (0, 2):
                with self.subTest(variant=variant, phase=phase):
                    p, _, clocks, _ = self.visit(owner=4, phase=phase, timer=3, variant=variant,
                                                 cached=43, vx=-512, vy=0, visible=129, submitted=129)
                    self.assertEqual(1780, sum(clocks))
                    self.assertEqual(4, p.byte(0x1359))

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
        for args, clocks in ((dict(owner=4), 1736), (dict(owner=4, phase=4), 1776),
                             (dict(visible=0), 1790), (dict(x=2222), 1930),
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

    def test_rotating_segments_keep_the_prior_submission_and_wrap_after_fourth(self):
        for variant in (128, 129):
            for cached in (43, 107):
                for submitted in (0, 129):
                    for timer, segment, rebind in ((5, 2, 0), (1, 2, 1820), (1, 3, 1790)):
                        with self.subTest(variant=variant, cached=cached, submitted=submitted,
                                          timer=timer, segment=segment):
                            cpu, trace, clocks, _ = self.visit(variant=variant, cached=cached, facing=107,
                                                              owner=2, phase=4, visible=129, vx=0, vy=-384,
                                                              submitted=submitted, segment=segment, timer=timer)
                            nested = sum(sum(clocks[i:j]) for service in
                                         (trace.display, trace.visibility, trace.collisions)
                                         for i, j, *_ in service.calls)
                            base = 2308 + (100 if cached != 107 else 0) + (246 if submitted else 0)
                            self.assertEqual(base + rebind, sum(clocks) - nested)
                            self.assertEqual((6 if rebind else timer-1, (segment + bool(rebind)) % 4),
                                             (cpu.byte(0x1391), cpu.byte(0x1392)))
                            self.assertEqual(bool(submitted), bool(trace.collisions.calls))

    def test_rotating_protected_and_truncated_calls_remain_measured(self):
        self.assertNotIn("Arcs", self.visit(variant=128)[3])
        self.assertNotIn("Arcs", self.visit(submitted=1, protected=1)[3])
        _, trace, clocks, _ = self.visit()
        self.assertNotIn("Arcs", trace.services(clocks, [(0, len(trace)-1)], []))

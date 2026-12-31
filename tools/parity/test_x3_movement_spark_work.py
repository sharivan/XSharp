"""Price X3 movement sparks at the dispatcher boundary and the ground dash caller."""
import os
import unittest

import test_x3_dash_dust_work as dust_work
from test_x3_movement_sparks import FX, PLAYER, SLOTS, issue
import test_x3_movement_sparks as source
from x3_task_work import CameraTrace, asm, cost


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class MovementSparkWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def spark(self, kind, first, mismatch, marker):
        fixture = source.Sparks()
        fixture.image = self.image
        p = fixture.prepare(kind)
        issue(p, kind)
        p.d = FX
        if not first:
            p.run(0x01F5BC, limit=5000)
            for i in range(0xE8, 0xEE):
                p.put(i, 0)
        if mismatch:
            p.put(PLAYER+2, 0x20)
        p.put(FX+15, marker)
        p.put(PLAYER+5, 95, 2)
        p.trace = trace = CameraTrace(p)
        p.run(0x01F5BC, limit=5000)
        clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [0xF527])]
        return trace, clocks, trace.services(clocks, [(0, len(trace))], [])

    def test_script_setup_player_sampling_and_retirement(self):
        for kind in range(4):
            for first, mismatch, marker, work in (
                (True, False, 0, 2182 if kind == 3 else 1904),
                (True, True, 0, 2276 if kind == 3 else 1904),
                (False, False, 0, 524 if not kind else 330),
                (False, False, 128, 658 if not kind else 464),
                (False, True, 128, 618 if not kind else 424),
            ):
                with self.subTest(kind=kind, first=first, mismatch=mismatch, marker=marker):
                    trace, clocks, row = self.spark(kind, first, mismatch, marker)
                    self.assertEqual(0, row["Sparks"]["Other"])
                    self.assertEqual(work, row.get("Visibility", {}).get("Other", row["Measured"]))
                    self.assertNotIn("Sparks", trace.services(clocks, [(0, len(trace)-1)], []))

    def test_dash_allocates_after_the_dust_search(self):
        active = {2: 20, 3: 1, 0x3A: 0, 0x52: 20, 15: 64}
        for occupied in (0, 1, 11, 39, 40):
            for logic in (0, 1):
                fields = active | {0x09CC: logic} | {slot+1: 1 for slot in SLOTS[:occupied]}
                row = dust_work.DashDustWork.dash(self, fields)
                slot = min(40, occupied + (logic == 0))
                self.assertEqual(slot, row["Action"]["Dash"]["SparkFirstFree"])
                dust = 320 if logic else 8274 if occupied == 40 else 1836 + 174*occupied
                spark = 7364 if slot == 40 else 730 + 174*slot
                self.assertEqual(172+3242+1298+dust+spark, row["Motion"]["Other"])
                self.assertEqual(0, row["Action"]["Other"])

"""B362. Door admission and transfer waits for X3 stage 00."""
import os
from pathlib import Path
import unittest

import managed_x3_maoh_plane as study

ROM = os.environ.get("XSHARP_TEST_ROM_X3")
BUILD = os.environ.get("XSHARP_TEST_X3_STAGE_BUILD")


class Admission(unittest.TestCase):
    def test_gate_and_one_stationary_control(self):
        self.assertTrue(study.call(381,"panel",165))
        self.assertTrue(study.call(487,"released",165))
        self.assertFalse(study.call(487,"gated",165))
        self.assertTrue(study.call(488,"gated",165))
        self.assertEqual([t for t in range(488,701) if not study.call(t,"skipped",165)],
                         list(range(628,653)))
        for wait,name in ((139,"loaded"),(165,"other")):
            with self.assertRaises(ValueError):
                study.call(500,name,wait)

    def test_only_service_grants_after_the_map_reset(self):
        jobs = ((487,497,45564,11), (621,623,45564,3), (624,632,46540,9),
                (633,635,45564,3), (636,643,46540,8), (644,646,45564,3), (647,651,46540,5))
        self.assertEqual(study.delay(study.Route((),(),jobs,{})),165)
        self.assertEqual(study.delay(study.Route((),(),jobs[1:],{})),165)

    def test_host_uses_the_package_and_after_camera_dispatch(self):
        source = study.program()
        for name in ("LevelPackage.Read(", "EntitySchema.ReadProperties(", "plane.ApplyLevelProperties(",
                     "engine.FreezeSprites(player)", "engine.AdvanceAfterCameraControllers(engine.FreezingSprites)"):
            self.assertEqual(source.count(name),1)
        self.assertNotIn("plane.Advance(",source)
        self.assertEqual(len(set(study.SOURCES)),19)
        self.assertEqual(study.native.package(),(6672,132,140,127,30,6910,157))


@unittest.skipUnless(ROM,"Requires X3 USA")
class PlaneComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = study.native.asm.load_game("X3")
        cls.routes = study.cpu(cls.image)
        if BUILD:
            cls.rows = study.parse(study.run(Path(BUILD),cls.routes),cls.routes)

    def test_native_reset_and_fallthrough(self):
        base, extra = self.routes
        self.assertEqual([r.addresses[0x39BD19] for r in self.routes],[[620],[620]])
        self.assertEqual(base.addresses[0x39BD94],list(range(653,780)))
        self.assertEqual(base.addresses[0x02E963],list(range(811,968)))
        self.assertEqual(base.views[380].pilot[0],6671)
        self.assertEqual(base.views[381].pilot[0],6672)
        self.assertEqual(base.history[653],(576,0))
        self.assertEqual(base.views[620].bg2,(0,0))
        self.assertEqual(base.views[621].bg2,(3372,880))
        self.assertEqual(base.views[811].bg2,(3648,1138))
        self.assertEqual(base.views[967].bg2,(3648,1293))
        self.assertEqual(base.views[:621],extra.views[:621])

    @unittest.skipUnless(BUILD,"Requires .NET 9 and the pinned release")
    def test_profile_joins_lock_and_loading(self):
        r = self.rows
        self.assertEqual(r[0,"free"],r[0,"locked"])
        self.assertEqual(r[0,"locked"],r[0,"panel"])
        self.assertEqual(study.milestones(r[0,"panel"]),(381,513,521,647,679,835))
        self.assertEqual(study.milestones(r[0,"gated"]),(488,620,628,754,786,942))
        self.assertEqual(study.milestones(r[0,"loaded"]),(488,620,653,779,811,967))
        self.assertEqual(study.mismatches(self.routes[0],r[0,"skipped"])[1],tuple(range(628,664)))
        self.assertEqual(study.mismatches(self.routes[0],r[0,"loaded"]),((),(),()))

    @unittest.skipUnless(BUILD,"Requires .NET 9 and the pinned release")
    def test_first_busy_poll_moves_the_threshold_independently(self):
        self.assertEqual(tuple(map(study.delay,self.routes)),(165,166))
        self.assertEqual(self.routes[1].jobs[1][5],((1,1,96,130,8192,698),))
        self.assertEqual(study.milestones(self.rows[0,"released"]),(487,619,627,753,785,941))
        self.assertEqual(study.milestones(self.rows[1,"loaded"]),(488,620,654,780,812,968))
        self.assertEqual(study.mismatches(self.routes[1],self.rows[1,"loaded"]),((),(),()))
        self.assertEqual(tuple(map(len,study.mismatches(self.routes[1],self.rows[1,"fixed"]))),(31,157,16))

    @unittest.skipUnless(BUILD,"Requires .NET 9 and the pinned release")
    def test_report(self):
        self.assertEqual(study.render(self.image,self.routes,self.rows),study.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()

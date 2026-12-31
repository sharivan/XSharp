"""B361. Compare the X3 fixed actor and the published package states."""
import os
from pathlib import Path
import unittest

import managed_x3_mac_transfer as study

ROM = os.environ.get("XSHARP_TEST_ROM_X3")
BUILD = os.environ.get("XSHARP_TEST_X3_STAGE_BUILD")


class Controls(unittest.TestCase):
    def test_fixture_has_no_background_write(self):
        source = study.program()
        self.assertEqual(source.count("AdvancePlayerControl(player)"),1)
        self.assertIn("engine.BackgroundTile",source)
        self.assertNotIn("engine.BackgroundTile =",source)
        self.assertNotIn("ParallaxPlane",source)
        self.assertEqual(len(set(study.SOURCES)),16)

    def test_bad_phase_timer_and_selector_are_separate_errors(self):
        trial = study.Trial(0,3,4,11,64,65,(28,),(60,),42)
        rows = [f"{profile} 0 1 28 60 2 1 0 0 0 56" for profile in study.maoh.PROFILES]
        self.assertEqual(study.compare((trial,),rows),(((28,60,2,1,0,0,0),),))
        for index in (3,4,5,6,7,8,9,10):
            wrong = rows[-1].split()
            wrong[index] = str(int(wrong[index])+1)
            with self.assertRaises(ValueError):
                study.compare((trial,),[rows[0]," ".join(wrong)])
        with self.assertRaises(ValueError):
            study.compare((trial,),rows+["extra"])


@unittest.skipUnless(ROM,"Requires X3 USA")
class NativeAndManaged(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = study.asm.load_game("X3")
        cls.trials = study.original(cls.image)
        if BUILD:
            cls.rows = study.compare(cls.trials,study.run(Path(BUILD)))

    def test_native_advance_is_independent_of_tile_completion(self):
        self.assertEqual([(t.grants,t.start,t.end,t.floor,t.release) for t in self.trials],
                         [(3,4,11,64,65),(4,5,12,65,66),(8,9,16,69,70),(20,21,28,81,82)])
        for x in self.trials:
            self.assertEqual(x.landed,42)
            self.assertEqual(x.timers[x.start-1:x.end],tuple(range(60,52,-1)))
            self.assertEqual(x.phases,(28,)*x.grants+(30,)*60+(32,32))

    def test_busy_branch_and_release_clear(self):
        asm = study.maoh.listing(self.image,study.SITES)
        for item in ("$03:ACCC  $01ACCC  8  8   BNE $03:ACDB", "$03:ABD1  $01ABD1  8  8   DEC $3C",
                     "$03:ACD4  $01ACD4  8  8   STA $1F19", "$03:ACEE  $01ACEE  8  8   STZ $1F19"):
            self.assertIn(item,asm)

    @unittest.skipUnless(BUILD,"Requires .NET 9 and the pinned test build")
    def test_only_one_request_per_trial(self):
        self.assertEqual(sum(map(len,self.rows)),283)
        self.assertEqual([r[2] for r in self.rows[0][:4]],[2,1,0,0])
        for case,group in zip(self.trials,self.rows,strict=True):
            self.assertEqual([t for t,r in enumerate(group,1) if r[4]],[case.start])
            self.assertTrue(all(r[-1]==0 for r in group))

    @unittest.skipUnless(BUILD,"Requires .NET 9 and the pinned test build")
    def test_report(self):
        self.assertEqual(study.render(self.image,self.trials,self.rows),study.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()

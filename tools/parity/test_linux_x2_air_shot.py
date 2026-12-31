"""Input and optional paired-presentation checks for X2 arm colors."""
import os
from pathlib import Path
import sys
import tempfile
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x2_air_shot as live


class X2AirShot(unittest.TestCase):
    def test_same_controller_in_both_modes(self):
        with tempfile.TemporaryDirectory() as temp:
            path = Path(temp)
            normal = live.script(path, "normal")
            paused = live.script(path, "paused")
            self.assertEqual(normal, paused.replace("local STEP = true", "local STEP = false"))
            self.assertIn('client.speedmode(100)', normal)
            self.assertIn('client.SetSoundOn(false)', normal)
            self.assertIn('movie.stop()', normal)
            self.assertIn('assert(emu.framecount()==i and b(0x1FAD)==2 and b(0x1FD0)==15)', normal)
            self.assertEqual(1, normal.count("memory.write_"))
            self.assertIn('memory.write_u8(0x1FD0,15,"WRAM")', normal)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_X2_AIR_SHOT"), "Private paired BSNESv115+ recordings")
    def test_air_and_floor(self):
        root = Path(os.environ["XSHARP_TEST_X2_AIR_SHOT"])
        proof = live.compare(root / "normal", root / "paused")
        self.assertEqual(823, proof["count"])
        self.assertEqual("547A3C9288CFE0CBEF82C3C8464AC4940F0E5D9FC1CCF298C780ECC9EBD79BEC", proof["air_layers"])
        self.assertEqual("5366B7208D9AA75C57E9937A394E7145C981FDA48AD8401D0A7048472A329969", proof["all_poses"])
        self.assertEqual("4DA9A0D82EC1580E1C1F48D68CA6E10067F2BD44496D67331C13B87AE268DF29", proof["matching_poses"])
        self.assertEqual([429, 444, 731, 747, 750, 755], proof["highlights"])
        self.assertEqual("FACAD6ACECDBF640BD01A535BFB9914549D727BE08532F5E1C3425C3341B4007", proof["domains"])
        self.assertEqual("ba3dddb055b978a176042af01093f192ac67deb9cde2eb7bc9ec117fe884a674", proof["pixels"])
        self.assertEqual("372be0017f1121ee9c12763c549efc9cf5d6c516297ac4eef1e1fa8a1d7b697b", proof["ppu"])
        self.assertEqual("4A83FB68DD592A8CFC761274B2BB483D38123A6A309AEC3DAD11B740E67427D9", proof["lower"])
        self.assertEqual(["184C266B4D97DD5FBF321C8522B93C379C44D51FBB17CB4AE0D8C11285AC7D93",
                          "0715E75D3BDBDEE3436141F569F6EB5A8A02481167F9A9E96E512E1E843A1B66"],
                         proof["history"])


if __name__ == "__main__":
    unittest.main()

"""Source receipts protect revision, stored aim and the separate projectile pool."""
import json
import os
from pathlib import Path
import unittest
from extract_x1_snow_shooter_source import extract, ROOT, SHA1

class SnowShooterSourceTests(unittest.TestCase):
    def test_unsupported_revision_is_rejected(self):
        with self.assertRaisesRegex(ValueError, "Unsupported X1"):
            extract(bytes(0x80000))

    def test_retained_source_distinguishes_stored_aim_and_separate_projectile_pool(self):
        d=json.loads((ROOT/"docs/enemies/native/snow-shooter-source.json").read_text(encoding="utf-8-sig"))
        self.assertEqual(SHA1,d["romSha1"])
        self.assertEqual((20,90,48,68,138),tuple(d["body"][k] for k in ["initialCounter","retryCounter","windupCounter","firstShotAfterInitialization","subsequentInterval"]))
        self.assertEqual("enemy-projectile",d["projectile"]["pool"])
        self.assertEqual(8,d["projectile"]["nativeCapacity"])
        self.assertEqual([0,-16],d["projectile"]["hitboxOffset"])
        self.assertEqual(63,d["projectile"]["movingUpdates"])
        self.assertTrue(d["limits"])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Provide the pinned source ROM")
    def test_supported_rom_regenerates_the_exact_retained_receipt(self):
        d=extract(Path(os.environ["XSHARP_TEST_ROM_X1"]).read_bytes())
        expected=json.loads((ROOT/"docs/enemies/native/snow-shooter-source.json").read_text(encoding="utf-8-sig"))
        self.assertEqual(expected,d)

if __name__=="__main__":unittest.main()

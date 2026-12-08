"""Source receipts protect revision and the separate small-pool helper binding."""
import json
import os
from pathlib import Path
import unittest
from extract_x1_snowball_controller import extract, ROOT, SHA1

class SnowballSourceTests(unittest.TestCase):
    def test_unsupported_revision_is_rejected(self):
        with self.assertRaisesRegex(ValueError, "Unsupported X1"):
            extract(bytes(0x80000))

    def test_retained_receipt_distinguishes_small_pool_dust_and_deferred_breakup(self):
        d=json.loads((ROOT/"docs/enemies/native/snowball-controller-source.json").read_text(encoding="utf-8-sig"))
        self.assertEqual(SHA1,d["romSha1"])
        self.assertEqual("small",d["dust"]["pool"])
        self.assertEqual((0x10,0x27,0x8B,7,8,9),tuple(d["dust"][k] for k in ["objectId","program","assembly","selector","drawnUpdates","removalUpdate"]))
        source={s["address"]:s for s in d["source"]}
        self.assertEqual("85 8B 07 00",source["86DDBD"]["bytes"])
        self.assertEqual(515,source["87E037"]["length"])
        self.assertIn("without drawing",d["behavior"]["wallOrder"])
        self.assertTrue(d["remaining"])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Provide the pinned source ROM")
    def test_supported_rom_regenerates_the_exact_retained_receipt(self):
        d=extract(Path(os.environ["XSHARP_TEST_ROM_X1"]).read_bytes())
        expected=json.loads((ROOT/"docs/enemies/native/snowball-controller-source.json").read_text(encoding="utf-8-sig"))
        self.assertEqual(expected,d)

if __name__=="__main__":unittest.main()

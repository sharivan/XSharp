import os
from pathlib import Path
import unittest

from x2_stage_backdrops import OUTPUT, generate


class X2StageBackdropTests(unittest.TestCase):
    def test_unsupported_source_never_generates_a_table(self):
        with self.assertRaisesRegex(ValueError, "Unsupported"):
            generate(bytes(32768))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Provide the supported X2 ROM")
    def test_all_packaged_selectors_match_the_generated_backdrop(self):
        actual = generate(Path(os.environ["XSHARP_TEST_ROM_X2"]).read_bytes())
        self.assertEqual(OUTPUT.read_text(encoding="utf-8"), actual)

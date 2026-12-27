import os
from pathlib import Path
import unittest

from x1_stage_backdrops import OUTPUT, generate


class X1StageBackdropTests(unittest.TestCase):
    def test_unsupported_source_never_generates_a_table(self):
        with self.assertRaisesRegex(ValueError, "Unsupported"):
            generate(bytes(32768))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Provide the supported X1 ROM")
    def test_all_packaged_selectors_preserve_the_generated_base_color(self):
        actual = generate(Path(os.environ["XSHARP_TEST_ROM_X1"]).read_bytes())
        self.assertEqual(OUTPUT.read_text(encoding="utf-8"), actual)

"""X3 USA. Execute the opening message's two visibility writes up to the yield."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3StoryDialogueTests(unittest.TestCase):
    def test_opening_visibility_sets_the_operand_before_one_unconditional_yield(self):
        image = load_game("X3")
        for index in (6, 65):
            for old in (0, 1, 255):
                with self.subTest(index=index, previous=old):
                    p = Probe(image, db=6)
                    p.put(0x68, p.word(0x39C1BC + 2 * 0x30), 2)
                    p.y = index
                    p.put(0x1F50, old)
                    p.run(0x00E66F, stop=(0x008162,))
                    self.assertIn(0x00E90F, p.trace)
                    self.assertEqual(2, p.trace.count(0x00E921))
                    self.assertEqual((index + 2, 1, 0x00E915), (p.y, p.byte(0x1F50), p.trace[-1]))

"""R48/B52. Separate Kaiser hull tint from burst selection and the two exit waits."""
import os
from pathlib import Path
import unittest

import managed_x3_sigma_exit as study

ROM = os.environ.get("XSHARP_TEST_ROM_X3")
BUILD = os.environ.get("XSHARP_TEST_X3_KAISER_BUILD")


class Boundaries(unittest.TestCase):
    def test_ranges_do_not_merge_a_white_flash(self):
        self.assertEqual(study.label([315,318,319,320,328]), "315, 318–320, 328")
        self.assertEqual(study.segments([]), ())
        for seq in ((1,1),(2,1)):
            with self.assertRaises(ValueError):
                study.segments(seq)

    def test_reject_incomplete_or_out_of_order_color_samples(self):
        for lines in ([], ["153"], ["154 "+"0 "*67], ["153 "+"0 "*67]*2,
                      ["153 "+"0 "*66+"32768"]):
            with self.assertRaises(ValueError):
                study.parse(lines)

    def test_symbol_checks_precede_the_actor(self):
        code = study.program()
        self.assertLess(code.index("Assembly mismatch"), code.index("var host"))
        self.assertLess(code.index("Source mismatch"), code.index("var host"))
        self.assertIn("engine.WorldSpritePalette(hull)", code)
        self.assertIn('owner.GetMethod("OnThink"', code)
        self.assertIn('owner.GetMethod("AdvanceExit"', code)
        self.assertEqual(len(set(study.SOURCES)), 16)


@unittest.skipUnless(ROM, "Requires X3 USA")
class ColorControl(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = study.asm.load_game("X3")
        cls.native = study.worker(cls.image)
        if BUILD:
            cls.managed = study.parse(study.control(Path(BUILD)))
            cls.result = study.compare(cls.native,cls.managed)

    def test_native_admissions_and_waits(self):
        rows = self.native
        self.assertEqual([(t,n.phase) for t,n in rows.items() if t==153 or n.phase!=rows[t-1].phase],
                         [(153,0),(216,1),(308,2),(400,3),(522,4),(642,5),(674,255)])
        self.assertEqual([(t,n.main,n.step,n.delay) for t,n in rows.items() if t in (642,643,672,673,702)],
                         [(642,19,4,0),(643,17,6,30),(672,17,6,1),(673,17,8,30),(702,17,8,1)])
        self.assertEqual(rows[672].offset, (0,0))
        self.assertEqual(rows[673].offset, (32768,32768))
        self.assertTrue(rows[153].tile == rows[153].armor == rows[674].tile == rows[674].armor)
        self.assertTrue(rows[247].tile == rows[247].armor)
        self.assertTrue(all(a!=b for a,b in zip(rows[248].tile,rows[248].armor,strict=True)))
        self.assertTrue(rows[316].tile == rows[316].armor == (32767,)*15)
        self.assertTrue(rows[522].tile == rows[522].armor == (32767,)*15)

    def test_control_instructions(self):
        listing = study.listing(self.image)
        for expected in ("$3F:E2D3  $1FE2D3  8  8   LDY #$C8", "$3F:E21B  $1FE21B  8  8   JSL $0081AF",
                         "$05:9E04  $029E04  8  8   STA $00C1", "$05:9E2A  $029E2A  8 16   JSL $01804A"):
            self.assertIn(expected,listing)

    @unittest.skipUnless(BUILD,"Requires the local ce0f310a6 build")
    def test_compiled_encounter_hides_before_counter_retirement(self):
        self.assertEqual([(t,r.counter,r.age,r.exploding,r.visible,r.links,r.delay)
                          for t,r in self.managed.items() if t in (642,643,672,673,674,702)],
                         [(642,642,488,1,1,1,0),(643,643,489,1,0,0,0),(672,672,518,1,0,0,0),
                          (673,673,519,0,0,0,30),(674,673,519,0,0,0,29),(702,673,519,0,0,0,1)])

    @unittest.skipUnless(BUILD,"Requires the local ce0f310a6 build")
    def test_different_indexed_planes_and_both_boundaries(self):
        self.assertEqual(study.segments(self.result["hull"]),((248,315),(318,325),(328,335),(338,521),(674,702)))
        self.assertEqual(study.segments(self.result["effects"]),((153,153),(673,702)))
        self.assertEqual(set(self.result["effects"].values()), {(2,3,4,5,6,12)})
        for key in ("tile","armor"):
            self.assertEqual(study.segments(self.result[key]), ((674,702),))
        for key in ("tile","armor","hull"):
            self.assertEqual(set(self.result[key].values()), {tuple(range(1,16))})
        self.assertEqual(len([t for t in self.result["hull"] if t<643]), 268)
        self.assertEqual(sum(len(v) for t,v in self.result["hull"].items() if 308<=t<=339),390)
        self.assertEqual(study.render(self.image,self.result),study.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()

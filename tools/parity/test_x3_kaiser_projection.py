"""B195. Distinguish projection, rank, tint and palette input on the X3 defeat displays."""
from collections import Counter
import os
from pathlib import Path
import unittest

import managed_x3_kaiser_projection as study

ROOT = os.environ.get("XSHARP_TEST_KAISER_CONTROLS")
BUILD = os.environ.get("XSHARP_TEST_X3_KAISER_BUILD")
ROM = os.environ.get("XSHARP_TEST_ROM_X3")


class Controls(unittest.TestCase):
    def test_rank_first_opaque_then_high_background(self):
        table = study.rank_cache()
        self.assertEqual(len(table),30)
        for state in (None,False,True):
            self.assertEqual(table[3,state,True],1)
            self.assertEqual(table[2,state,True],0 if state else 2)
            self.assertEqual(table[2,state,False],0 if state else 1)
            self.assertEqual(table[None,state,True],0 if state else 2)
        self.assertEqual(table[1,False,False],0)
        self.assertEqual(table[1,None,False],1)

    def test_two_color_inputs_and_single_battle_setup(self):
        source = study.program()
        self.assertEqual(source.count("= inputRow();"),3)
        self.assertEqual(source.count("scene.SetColors(96, builder)"),1)
        self.assertEqual(source.count("sheet.SetColors(0, builder)"),1)
        self.assertNotIn("sheet.SetColors(0, normal)",source)
        self.assertEqual(source.count("armor.SetColors(0, normal)"),1)
        self.assertEqual(len(set(study.SOURCES)),21)

    def test_holds_count_once_for_the_command_clock(self):
        def row(n,t,dma):
            return study.Frame(n,t,dma,Counter(selector=n),{})
        values = (row(23,9,23),row(24,9,23),row(25,10,25))
        first = study.selected(values,holds=False)
        self.assertEqual(first,[values[0],values[2]])
        self.assertEqual(study.total(first)["selector"],48)
        self.assertEqual(study.total(values)["selector"],72)
        self.assertEqual(study.window(values,"selector"),"9–10")
        for invalid in ((),values[::2],values[::-1],(row(1,1,2),),(row(1,1,1),row(2,3,2))):
            with self.assertRaises(ValueError):
                study.selected(invalid,holds=True)
        with self.assertRaises(ValueError):
            study.selected(values,holds=1)


@unittest.skipUnless(ROOT and ROM and BUILD,"Requires private X3 USA, lift pair and the pinned test output")
class LinkedDisplay(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image,cls.frames = study.compute(Path(ROOT),Path(BUILD))
        cls.first = study.selected(cls.frames,holds=False)
        cls.by_update = {r.t:r for r in cls.first}

    def test_physical_union_and_no_overflow(self):
        self.assertEqual((self.frames[0].n,self.frames[-1].n,len(self.frames)),(6743,7331,589))
        self.assertEqual(tuple(self.by_update),tuple(range(153,643)))
        self.assertEqual(study.total(self.frames),Counter(
            checked=7210954,joint=3128489,camera=2584219,hull=2309185,both=1808543,selector=1305835,
            input=1287788,link=448687,covered=96049,by_hull=96049,rank=73574))
        self.assertEqual(study.total(self.first),Counter(
            checked=5997275,joint=2354953,hull=1909217,camera=1829058,both=1408575,selector=1047947,
            input=907993,link=370721,covered=79006,by_hull=79006,rank=57439))
        for f in self.frames:
            self.assertEqual(f.counts["skipped"],0)
            self.assertLessEqual(f.counts["rank"],f.counts["covered"])
            self.assertLessEqual(f.counts["covered"],f.counts["link"])
            self.assertLessEqual(f.counts["joint"],f.counts["checked"])

    def test_split_and_two_independent_convergences(self):
        self.assertEqual(study.window(self.frames,"selector"),"248–315, 318–325, 328–335, 338–521")
        self.assertEqual(study.window(self.frames,"input"),
                         "153–223, 226–233, 236–243, 246–315, 318–325, 328–335, 338–399")
        self.assertEqual(study.window(self.frames,"joint"),"153–521")
        self.assertEqual(self.by_update[153].first["rank"],(55,96,90,76))
        self.assertEqual(self.by_update[248].first["selector"],(129,65,95,None))
        self.assertEqual(self.by_update[248].counts["selector"],3537)
        self.assertEqual(self.by_update[316].first["camera"],(102,72,90,174))
        self.assertEqual(self.by_update[316].counts["camera"],387)
        self.assertEqual(self.by_update[400].counts["both"],3983)
        self.assertEqual(self.by_update[400].counts["input"],0)
        self.assertEqual(self.by_update[522].counts["covered"],161)
        self.assertEqual(self.by_update[522].counts["joint"],0)

    def test_report(self):
        self.assertEqual(study.render(self.image,self.frames),study.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()

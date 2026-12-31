"""B52. Resolve the first surviving OBJ and identify color changes across display holds."""
from collections import Counter
import os
from pathlib import Path
import unittest

import linux_x3_sigma_colors as colors
from native_obj_order import Entry

BASE = os.environ.get("XSHARP_TEST_KAISER_CONTROLS")
ROM = os.environ.get("XSHARP_TEST_ROM_X3")


class Partitions(unittest.TestCase):
    def test_wrapped_character_indices_and_rejected_pages(self):
        def selected(tile,attr,side):
            return tuple(colors.common_tiles(Entry(32,128,200,tile,attr,side)))
        self.assertEqual(selected(0x8F,0x24,16), (0xD1E0,0xD000,0xD3E0,0xD200))
        self.assertEqual(selected(0xFF,0x34,8), (0xDFE0,))
        for args in ((0xFF,0x34,16),(0x7F,0x24,8),(0x80,0x35,8)):
            with self.assertRaises(ValueError):
                selected(*args)

    def test_repeats_count_displays_not_new_commands(self):
        rows = [(age,n,dma-1,dma,(),Counter(changed=3,blue=3,unique=1),{"blue":(n,)})
                for age,n,dma in ((1,300,300),(1,301,300),(154,522,522),(162,535,535),(162,536,535))]
        self.assertEqual(colors.total(rows,"first",repeats=False)[0],1)
        self.assertEqual(colors.total(rows,"first",repeats=True)[0],2)
        self.assertEqual(colors.total(rows,"cyan",repeats=True)[0],1)
        self.assertEqual(colors.total(rows,"white",repeats=True)[0],2)
        self.assertEqual(colors.total(rows,"all",repeats=False)[1]["blue"],9)
        self.assertEqual(colors.total(rows,"all",repeats=True)[1]["blue"],15)
        with self.assertRaises(ValueError):
            colors.total(rows,"other",repeats=True)


@unittest.skipUnless(ROM, "Requires X3 USA")
class PaletteSource(unittest.TestCase):
    def test_projectile_retirement_also_on_full_pool(self):
        image = colors.asm.load_game("X3")
        self.assertEqual(colors.impact(image,0,8),(0x1818,36))
        self.assertEqual(colors.impact(image,5,8),(0x18B8,36))
        self.assertEqual(colors.impact(image,5,9),(0x18B8,52))
        self.assertEqual(colors.impact(image,39,8),(0x1CF8,36))
        self.assertIsNone(colors.impact(image,40,8))
        for occupied in (-1,41,True):
            with self.assertRaises(ValueError):
                colors.impact(image,occupied,8)

    def test_priority_switch_and_opaque_indices(self):
        from linux_x3_kaiser_exit import listing
        image = colors.asm.load_game("X3")
        text = listing(image,colors.SITES)
        for entry in ("$01:F322  $00F322  8  8   LDA $1F5D","$01:F329  $00F329  8  8   LDA #$34",
                      "$01:F32D  $00F32D  8  8   LDA $09E9","$01:F334  $00F334  8  8   STA $11"):
            self.assertIn(entry,text)
        self.assertEqual(colors.changed_indices(image,"X3"),frozenset((2,3,4,5,6,12)))


@unittest.skipUnless(BASE and ROM, "Requires the private early pair and X3 USA")
class DisplayColors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from linux_x3_kaiser_exit import read
        cls.scene,_,_ = read(Path(BASE),"lift")
        cls.changes,cls.cap,cls.kaiser,cls.prior = colors.verify(cls.scene)

    def test_both_actor_passes_and_the_full_hold_sequence(self):
        for calls, records in (self.cap,self.kaiser):
            self.assertEqual(len(calls[-1]),43)
            self.assertEqual([r[0] for r in records if r[1]==r[3]],list(range(1,509)))
            self.assertEqual(len([r for r in records if r[1]==r[3] and r[0] in colors.WHITE]),6)
            for band, length in (("first",1),("white",6),("cyan",26)):
                count,tally,example = colors.total(records,band,repeats=False)
                self.assertEqual(count,length)
                self.assertGreater(tally["unique"],0)
                self.assertIn(example[5],range(162,167))
        self.assertEqual(self.changes[:3],((4088,"ordinary"),(4742,"defeat"),(5488,"ordinary")))

    def test_cap_with_and_without_repeated_displays(self):
        calls, rows = self.cap
        self.assertEqual(calls[:3],(4741,4742,4742))
        self.assertEqual((rows[0][1],rows[-1][1]),(4744,5371))
        self.assertEqual(colors.counts(colors.total(rows,"all",repeats=False)),
                         (508,946,1984,186092,0,10172,3841,0,172079,171337))
        self.assertEqual(colors.counts(colors.total(rows,"all",repeats=True)),
                         (628,1134,2712,223786,0,13935,4151,0,205700,204571))

    def test_red_before_blue(self):
        self.assertEqual(tuple(n for n,_,_,_ in self.prior),tuple(range(6591,6613)))
        self.assertEqual(sum(count for _,count,_,_ in self.prior),3146)
        self.assertEqual(tuple(n for n,_,v,_ in self.prior if v is None),tuple(range(6595,6607)))
        self.assertEqual(self.prior[0][3],(6591,6589,24,20,119,165))
        self.assertEqual(self.prior[0][2]["BG1H"],42)
        self.assertEqual(self.prior[0][2]["red"],166)
        self.assertEqual(self.changes[-2:],((6743,"defeat"),(7439,"ordinary")))

    def test_kaiser_priority_and_retirement(self):
        calls, rows = self.kaiser
        self.assertEqual(calls[:3],(6742,6743,6743))
        self.assertEqual((rows[0][1],rows[-1][1]),(6745,7372))
        self.assertEqual(colors.counts(colors.total(rows,"all",repeats=False)),
                         (508,946,1984,190073,0,8938,0,0,181135,180839))
        self.assertEqual(colors.counts(colors.total(rows,"all",repeats=True)),
                         (628,1134,2712,227772,0,12838,0,0,214934,214473))
        self.assertEqual(colors.total(rows,"off",repeats=False)[0],20)
        self.assertEqual([r[0] for r in rows if r[1]==r[3] and r[5]["BG2off"]],list(range(489,509)))
        total = colors.total(rows,"all",repeats=True)[1]
        self.assertEqual(total["BG1H"]+total["BG2H"],0)

    def test_report(self):
        self.assertEqual(colors.render(self.scene.image,self.changes,self.cap,self.kaiser,self.prior),
                         colors.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()

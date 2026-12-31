"""R48. Independently verify each resumed wall route and the defeat clock."""
from hashlib import sha256
import os
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

import linux_x3_kaiser_exit as study
import linux_x3_kaiser_release as release
from linux_x3_kaiser_release import live

BASE = os.environ.get("XSHARP_TEST_KAISER_CONTROLS")
ROM = os.environ.get("XSHARP_TEST_ROM_X3")


class Routes(unittest.TestCase):
    def test_script_identities_and_single_frames(self):
        hashes = {
            "timed": ("2e36f9c5a6e415d10263dce8d37a8726c4bb09899925e1d4890714a0b36dbbdf",
                      "42ba46b2b6b178c4b7632262a756d67d88d48a95cbbaa03a05c7dacbbb46df3d"),
            "lift": ("33332dd51c9047480429bc49685907d5ece1b0acb7ccbe4b81c9c9f7c6cc3815",
                     "965d5858371434edce6a9c278d8360ca7a974a1df02e3aef6b860678a6586a47"),
        }
        with TemporaryDirectory() as work:
            folder = Path(work).resolve()
            for name, trial in release.TRIALS.items():
                for mode, expected in zip(live.MODES, hashes[name], strict=True):
                    lua = trial.observer(folder, mode).replace(folder.as_posix(), "/PLACE")
                    self.assertEqual(sha256(lua.encode()).hexdigest(), expected)
                    self.assertEqual(lua.count("memory.write_u8("), 4)
                    self.assertIn("assert((k==0x5E or k==0x5F) and not hit[k] and b(0xD7F)&127==32)", lua)
                    self.assertLess(lua.index("emu.frameadvance()"), lua.index("if STEP then client.pause() end"))
                    self.assertLess(lua.index("if STEP then client.pause() end"), lua.index("  display(n)"))
                with self.assertRaises(ValueError):
                    trial.observer(folder, "turbo")
            with self.assertRaises(ValueError):
                release.read_pair(folder, "unknown")
        with self.assertRaises(ValueError):
            release.trial(1)

    def test_expected_controller_edges(self):
        data = bytearray(live.SIZE*(release.END-live.FIRST+1))
        for n in range(6349, release.END):
            index = (n-live.FIRST)*live.SIZE+288
            data[index+1] = 2
            data[index+10] = 95
        for name, jumps in (("timed", (6544, 6568)), ("lift", (6524, 6548))):
            pads = dict(live.controls(data, release.TRIALS[name]))
            self.assertEqual([n for n in range(6350, 6602) if pads[n] & 32768 and not pads[n-1] & 32768], list(jumps))
            self.assertEqual([n for n in range(6350, 6602) if not pads[n] & 16384 and pads[n-1] & 16384], [6583])


@unittest.skipUnless(ROM, "Requires X3 USA")
class Instructions(unittest.TestCase):
    def test_lethal_compare_waits_and_real_main_mask_writer(self):
        image = study.asm.load_game("X3")
        listing = study.listing(image)
        for code in ("$04:CF3D  $024F3D  8 16   SBC $E4A5,Y",
                     "$04:CF40  $024F40  8 16   BMI $04:CF5C",
                     "$08:8336  $040336  8  8   STA $212C",
                     "$05:9E1B  $029E1B  8 16   LDX #$8000",
                     "$05:9E43  $029E43  8  8   LDA #$1F"):
            self.assertIn(code, listing)
        self.assertEqual(study.asm.read(image,0x06E4A5+0x04BD,1), b"\x02")


OPENING = os.environ.get("XSHARP_TEST_KAISER_LIVE")


@unittest.skipUnless(ROM and BASE and OPENING, "Requires the opening pair, both adjusted pairs and X3 USA")
class DisplayRoutes(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.evidence = study.proof(Path(BASE),Path(OPENING))
        cls.n, cls.hide, cls.reset, cls.message, cls.tm, cls.v, cls.h, cls.total, cls.dma, cls.rows, cls.views, cls.colors = (
            cls.evidence[-1])

    def test_two_independently_verified_controller_routes(self):
        self.assertEqual(self.evidence[1:3],(study.HASHES["timed"],study.HASHES["lift"]))
        self.assertEqual(self.evidence[4], (79,0))
        self.assertEqual(self.n,6588)
        self.assertEqual(self.evidence[5],(95,5))

    def test_hide_and_two_waits(self):
        self.assertGreater(self.hide-self.n,643)
        self.assertEqual((self.reset-self.hide,self.message-self.reset), (60,78))
        self.assertEqual(self.tm,self.hide+1)
        self.assertEqual(self.dma, (self.hide-1,self.hide,self.hide,self.tm+1))
        self.assertEqual([r[3:6] for r in self.rows],[(4,17,19),(4,17,17)]+[(0,17,17)]*7)
        self.assertTrue(all(r[6:8]==(32768,32768) for r in self.rows[3:]))

    def test_projection_reuses_the_page_after_hide(self):
        self.assertEqual(tuple(v[0] for v in self.views), (*range(7331,7338),7391,7392))
        self.assertEqual([r[6]["distinct"] for r in self.views], [0,0,0,0,2279,2279,2868,5822,5822])
        self.assertEqual(self.colors, ((6743,6873,7439,7441,7469),727))
        self.assertEqual(self.total,984)
        for n, _, _, _, _, _, points, _ in self.views:
            self.assertGreater(points["checked"],0)
            self.assertGreaterEqual(points["checked"],points["changes"])
            self.assertGreaterEqual(points["changes"],points["distinct"])

    def test_report(self):
        self.assertEqual(study.render(*self.evidence), study.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()

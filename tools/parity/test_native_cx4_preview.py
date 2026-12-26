"""Rebuild the full X3 preview comparison and check it against the optional private data ROM."""
import os
import unittest

import native_cx4_preview as preview


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "X3 USA image required")
class PreviewCatalog(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = preview.asm.load_game("X3")
        cls.data = preview.catalogue(cls.image)

    def test_full_transition_set(self):
        preview.asm.verify(preview.documents(self.data), preview.DEST)
        first = self.data["initial"]
        paths = self.data["routes"]
        self.assertEqual((len(first), len(paths), len(self.data["controls"])), (10, 56, 14))
        self.assertEqual([r.get("visit") for r in first], [48, 48, None, 48, 49, 48, 48, None, 49, 49])
        self.assertEqual([(a["cursor"], b["cursor"]) for a, b in paths
                          if first[b["cursor"]]["visit"] != b["elapsed"]],
                         [(1, 4), (1, 8), (1, 9), (6, 4), (6, 8), (6, 9)])
        self.assertEqual({b["elapsed"] for a, b in paths}, {48, 49})
        for a, b in paths:
            self.assertEqual(a["endFraction"], b["startFraction"])
            self.assertEqual(b["launch"], a["arrival"]+2)
            self.assertEqual(a["elapsed"], first[a["cursor"]]["visit"])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_CX4"), "Private CX4 data ROM required")
    def test_device_and_arithmetic_callbacks_agree(self):
        firmware = preview.data_rom(os.environ["XSHARP_TEST_CX4"])
        root = preview.SquareRoot()
        self.assertTrue(all(firmware[k] == root[k] for k in range(0x101, 0x200)))
        self.assertEqual(preview.catalogue(self.image, firmware), self.data)


if __name__ == "__main__":
    unittest.main()

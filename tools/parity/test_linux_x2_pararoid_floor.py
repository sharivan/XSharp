"""B164/B165. Image order in the first controlled S-38 room."""
from pathlib import Path
import os
import unittest

import linux_x2_pararoid_floor as check


class Composition(unittest.TestCase):
    def test_unique_run_for_each_part_even_with_other_sprites_between_them(self):
        packed = (1, 2, -1, 3, 4, 5, 6, 7)
        items = tuple((part, (i,)) for i, part in enumerate(check.FRONT, 1))
        owners = check.identify(packed, tuple(reversed(items)))
        self.assertNotIn(2, owners)
        self.assertEqual([owners[i] for i in sorted(owners)], list(check.FRONT))
        for altered in (packed + (2,), packed[:-1], (1, 2, -1, 4, 3, 5, 6, 7)):
            with self.subTest(packed=altered), self.assertRaises(ValueError):
                check.identify(altered, items)

    def test_stale_cover_request_has_no_owner(self):
        w, slot = bytearray(0x2000), 0xF58
        for role in check.COVERS:
            w[slot+10:slot+12] = role.to_bytes(2, "big")
            w[slot+14], w[slot+22] = 128, 1
            w[slot] = 1
            self.assertEqual([s.owner for s in check.submissions(w)], [role])
            w[slot] = 0
            self.assertEqual(list(check.submissions(w)), [])

    @unittest.skipUnless(os.getenv("XSHARP_TEST_PARAROID_FLOOR") and os.getenv("XSHARP_TEST_ROM_X2"),
                         "Requires the X2 USA image and private normal/paused first room pair")
    def test_all_872_producers(self):
        summary = check.verify(Path(os.environ["XSHARP_TEST_PARAROID_FLOOR"]))
        self.assertEqual(summary["maximum"], (25, 36))
        self.assertEqual(summary["dust"], {
            "starts": 131, "poses": 2943, "OBJ2": 35173, "BG1H": 19866, "covered": 43920})
        self.assertEqual(summary["glass"], {"poses": 518, "submitted": 233, "outside": 4, "pixels": 9531})
        self.assertEqual(summary["opening"], "CDD244738AB4CBFE5A446D78800050FB9C95874D42A9195ABBBB6E79E78A7EFF")
        self.assertEqual(summary["effects"], "8557C5FB785B9171043B0D09C7A4F1F0AB66C503A38658C443A946F07C605164")
        self.assertEqual(summary["approach"], "4326AE10567C3A242F614B8C84327C36FF688BC8C5B164B16BD1E1E63E2B5D3B")
        self.assertEqual(summary["combat"], "935728FEA68E9EB2B8E0DBF75536E3D535F0C62F6BD746EA003C8A46E663616E")
        self.assertEqual(summary["totals"], {
            "OBJ2": 2004939, "BG1H": 621718, "parent": 89868, "assigned": 41874, "overflow": 28,
            "cut": 66, "1404>1504": 47851, "1504>1508": 15616, "1506>1404": 118, "1404>1508": 49})
        self.assertEqual(summary["parent"], {
            1438: 45, 1715: 0, 1716: 383, 1717: 0, 1774: 383, 1775: 383, 1776: 20, 1781: 50, 1788: 62})
        self.assertEqual(summary["first"], {
            "1504>1508": (1401, 255, 188, 51, 57), "1404>1504": (1403, 254, 165, 47, 53),
            "1506>1404": (1998, 221, 174, 44, 52), "1404>1508": (2146, 116, 129, 35, 47)})
        self.assertEqual(summary["assembly"], "6499246C7E4E514220360AA72560ACA9AB3A2467655ED92EE51ADEE366ECC276")
        self.assertEqual(summary["player"], "65853F109EEF2D0F613875B1A58683FF83F672B1A334C12312079BD2EC88F6BC")
        self.assertEqual(summary["stage"], "90655B94050ED28F66BE3A990F63C54FE2E6179A0AE09D82DDCEDE7E61707068")
        self.assertEqual(summary["relative"], "9F31E3BC498B57944CCC67A4DC77A22253B2A0F03C072B5F4F25D0A728309FF1")
        self.assertEqual(summary["scroll"], [(n, 2816, 258) for n in range(2153, 2182, 2)])


if __name__ == "__main__":
    unittest.main()

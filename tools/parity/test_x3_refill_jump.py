"""B99. X3 ordinary refills on a ground jump before its apex."""
import os
import unittest

import native_x3_refill_jump as study


class InputControls(unittest.TestCase):
    def test_only_b_changes_and_control_boundaries(self):
        for policy, expected in (("hold", [1, 1, 1]), ("early", [0, 0, 0]), ("fresh", [0, 1, 1]),
                                 ("release", [1, 0, 0]), ("later", [1, 1, 0])):
            self.assertEqual(study.button(-1, policy, None, None), 0)
            self.assertEqual(study.button(0, policy, None, None), 0x8000)
            self.assertEqual([study.button(t, policy, 6, 15 if t > 15 else None)
                              for t in (7, 16, 17)], [v << 15 for v in expected])
        with self.assertRaises(ValueError):
            study.button(1, "up", None, None)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class RisingRefill(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = study.asm.load_game("X3")
        cls.control, cls.data = study.measure(cls.image)

    def test_contact_freeze_awards_and_release(self):
        for (gain, policy), (c, r, rows) in self.data.items():
            small = gain == 2
            with self.subTest(gain=gain, policy=policy):
                self.assertEqual((c, r), (6, 15) if small else (5, 38))
                self.assertEqual((rows[c].order, rows[c].pending),
                                 ((0x048213, 0x0484CE, 0x01D82D, 0x04D115), 0x98))
                self.assertEqual((rows[c].move, rows[c+1].move, rows[c+1].action_writes), (0x0206, 24, (24,)))
                for n in range(c, r+1):
                    visit = rows[n]
                    self.assertEqual(visit.saved, (6, 2, 0))
                    self.assertEqual((visit.y, visit.vy), (431182, 0x03D3) if small else (432161, 0x0413))
                    self.assertEqual(visit.pose, (0xCF06, 24, 2 if small else 3))
                    self.assertEqual(visit.frozen, int(n < r))
                    self.assertEqual(visit.hp, 4+(n-c)//4)
                    self.assertEqual(visit.bias, 0x25 if n-c < 5 else 0)
                    self.assertEqual(0x01D8ED in visit.order, n > c and (n-c) % 4 == 0)
                    if n < r:
                        self.assertEqual(visit.item, (0x0281, 0x0406 if n == r-1 else 0x0206,
                                                      4-(n-c)%4, gain-(n-c)//4, 1668 if small else 1667))
                self.assertEqual(rows[r].item[:2], (0x0401, 0x0406))
                self.assertEqual(rows[r+1].item[:2], (0, 0))
                self.assertEqual((rows[r].move, rows[r].pending), (24, 0x86))
                self.assertEqual(rows[r].order, (0x048213, 0x01D91C, 0x04D15C, 0x04B58A))

    def test_hold_and_repress_preserve_motion_but_restart_the_cell(self):
        for gain in (2, 8):
            for policy in ("hold", "fresh", "later"):
                c, r, rows = self.data[gain, policy]
                v = rows[r+1]
                no_item = self.control[c+1]
                self.assertEqual((v.y, v.vy, v.move), (no_item.y, no_item.vy, no_item.move))
                self.assertEqual((v.y, v.vy), (430267, 0x0393) if gain == 2 else (431182, 0x03D3))
                self.assertEqual(v.mapped, (0x8000, 0x8000 if policy == "fresh" else 0))
                self.assertEqual(v.order, (0x048213, 0x04822B, 0x048467, 0x04847C, 0x0484CE, 0x04B58A))
                self.assertEqual((v.action_writes, v.images), ((6,), (23, 23, 23)))
                self.assertEqual((v.pose, no_item.pose), ((0xCF03, 23, 3), (0xCF06, 24, 1 if gain == 2 else 2)))
                if policy == "later":
                    self.assertEqual((rows[r+2].move, rows[r+2].pose, rows[r+2].vy),
                                     (0x0208, (0xCF24, 25, 3), 0xFFC0))
                else:
                    self.assertEqual([rows[r+i].pose for i in (2, 3, 4)],
                                     [(0xCF03, 23, 2), (0xCF03, 23, 1), (0xCF06, 24, 4)])

    def test_early_or_immediate_release_executes_both_entries(self):
        for gain in (2, 8):
            for policy in ("early", "release"):
                c, r, rows = self.data[gain, policy]
                v = rows[r+1]
                self.assertEqual((v.mapped, v.y-rows[c].y, v.vy), ((0, 0), 64, 0xFFC0))
                self.assertEqual(v.order, (0x048213, 0x04822B, 0x048467, 0x04847C, 0x0484B0, 0x0484DA, 0x04B58A))
                self.assertEqual((v.action_writes, v.images), ((6, 8), (23, 23, 25, 25, 25)))
                self.assertEqual(v.move, 0x0208)
                self.assertEqual([rows[r+i].pose for i in range(1, 5)],
                                 [(0xCF24, 25, 3), (0xCF24, 25, 2), (0xCF24, 25, 1), (0xCF27, 26, 4)])

    def test_jump_table_and_report(self):
        self.assertEqual(study.asm.read(self.image, 0x048461, 6), bytes.fromhex("67847F84D184"))
        self.assertEqual(study.render(self.control, self.data), study.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()

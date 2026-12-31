"""B308 regression controls for the press, queue, player and terrain edges."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_factory_press as press


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 to the approved image")
class FactoryPress(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = press.Factory(press.asm.load_game("X1"))
        cls.result = press.describe(cls.scene)
        cls.strips, cls.runs, cls.contacts, cls.gates, cls.pairs = cls.result

    def test_ceiling_gaps_and_real_belt_extents(self):
        self.assertEqual(self.strips, {
            56: ((4560, 4592), (4448, 4640), 432, 0x38), 58: ((4800, 4832), (4672, 4896), 400, 0x38),
            59: ((4960, 4992), (4928, 5120), 400, 0x37), 61: ((5216, 5248), (5184, 5344), 432, 0x38)})
        self.assertEqual([self.scene.rows[i].x - sum(self.strips[i][0]) // 2 for i in press.ROWS],
                         [0, 2, 2, 0])

    def test_temporary_shift_lifetime_and_restoration(self):
        self.assertEqual(self.gates, [(310, 1, 1, 1, 246), (311, 0, 1, 1, 246),
                                      (358, 0, 1, 1, 246), (359, 0, 0, 0, 294)])

    def test_all_poses_share_the_physical_lower_edge(self):
        for run in self.runs.values():
            self.assertEqual(run["idle"], (22, (-32, 8, 32, 64)))
            self.assertEqual(run["poses"], {
                0: (36, (-32, -104, 32, 64)), 1: (28, (-32, -103, 32, 64)), 2: (28, (-32, -102, 32, 64)),
                3: (28, (-32, -100, 32, 64)), 4: (28, (-32, -104, 32, 64))})

    def test_impact_idle_and_return_by_height(self):
        for i in press.ROWS:
            x = self.scene.rows[i].x
            run = self.runs[i]
            low = i in (56, 61)
            self.assertEqual(run["transitions"], [
                (1, 4, x, 246, 0), (21, 6, x - 2, 246, 0),
                (43, 8, x, 367, 16) if low else (39, 8, x, 335, 112),
                (167, 2, x, 245, 144) if low else (142, 2, x, 245, 112)])
            self.assertEqual(run["rise"], 87 if low else 83)
            _, origin, (count, rect) = run["impact"]
            self.assertEqual((count, origin + rect[3]), (36, 431) if low else (34, 399))

    def test_upper_face_side_and_double_contact(self):
        self.assertEqual({k: v[:3] for k, v in self.contacts.items()}, {
            (25, 18): (0, 0, 0), (25, 19): (4, 0, 0), (25, 25): (4, 0, -2), (25, 26): (2, 6, 0),
            (36, 19): (4, 0, 0), (37, 19): (0, 0, 0), (19, 19): (6, 0, 0), (20, 19): (4, 0, 0),
            (0, -87): (4, 0, 0), (0, -80): (1, -6, 0), (25, 79): (8, 0, 1)})

    def test_transfer_before_floor_correction_and_no_ascent_carry(self):
        self.assertEqual(self.runs[56]["carry"], {
            22: (4, 0, 2, 2, 2, 1), 40: (4, 0, 8, 0, 8, 1), 43: (4, 0, 9, 0, 7, 1),
            44: (4, 0, 0, 0, 0, 0), 87: (4, 0, 0, 0, -2, 0)})

    def test_one_child_field_changes_final_y_without_changing_carry(self):
        self.assertEqual(self.pairs, [
            (55, 235, 360, (9, 361, 425), (9, 367, 431)),
            (57, 198, 327, (8, 329, 393), (8, 335, 399)),
            (60, 188, 327, (8, 329, 393), (8, 335, 399))])

    def test_report_is_current(self):
        self.assertEqual(press.DEST.read_text(encoding="utf-8"), press.render(self.scene, self.result))

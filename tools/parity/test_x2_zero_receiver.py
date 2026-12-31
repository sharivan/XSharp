"""B408. Keep the queue write distinct from the damage latch, raw HP and forced retreat."""
import os
import unittest

import native_x2_zero_receiver as scan


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the private X2 USA image")
class Receiver(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = scan.asm.load_game("X2")
        cls.launch, cls.inhibit, cls.matrix = scan.collect(cls.image)

    def test_directory_and_columns(self):
        self.assertEqual([scan.addr(self.image, row) for row in scan.ROWS], [0x06F74D, 0x06F430, 0x06F456])
        self.assertEqual(len(self.matrix), 684)
        self.assertEqual([scan.cell(self.image, 5, j) for j in (0, 1, 4, 7, 29)], [0, 0, 8, 128, 1])
        self.assertEqual({scan.cell(self.image, 0, j) for j in range(38)}, {128})

    def test_real_launch_matches_post_contact_column_control(self):
        for (shot, hp, flash, action), r in self.launch.items():
            self.assertEqual(r, self.matrix[0 if action else 5 if flash else 26, shot, hp])
            self.assertEqual(r.pairs, tuple((key, 12) for _, key in r.calls))

    def test_reflection_precedes_the_zero_test(self):
        for case in ((0, 32, 0, 0), (1, 32, 10, 10)):
            r = self.launch[case]
            self.assertEqual((r.result, r.flags, r.action, r.shot_mode, r.latch), (0, 66, 10, 4, 0))
            self.assertEqual(r.calls, ((0x08DB9E, 42),))

    def test_zero_cell_and_closed_receiver_have_different_metadata(self):
        r = self.launch[1, 32, 10, 0]
        for q in (self.inhibit, r):
            self.assertEqual((q.result, q.flags, q.hp & 127, q.latch), (0, 2, 32, 0))
        self.assertEqual((self.inhibit.raw, self.inhibit.pairs, self.inhibit.shot_mode), (32, (), 2))
        self.assertEqual((r.raw, r.pairs, r.shot_mode, r.clock), (160, ((32, 12),), 8, 9))

    def test_hit_and_two_different_paths_to_one(self):
        r = self.launch[1, 32, 0, 0]
        self.assertEqual((r.raw, r.hp, r.clock, r.calls), (159, 159, 59, ((0x08DB0D, 32),)))
        for shot, amount in ((1, 1), (14, 2)):
            for hp in range(1, amount+2):
                r = self.launch[shot, hp, 0, 0]
                self.assertEqual((r.body_mode, r.hp, r.latch, r.clock), (8, 1, 1, 0))
                self.assertEqual((r.raw, r.result, r.shot_mode, r.pairs),
                                 (129, 1, 8, ((32, 12),)) if hp > amount else (128, 255, 6, ()))

    def test_double_command_wraps_in_program_order(self):
        for shot in (25, 26):
            r = self.matrix[26, shot, 32]
            self.assertEqual((r.cursor, r.pairs), (2, ((52, 12), (32, 12))))
            self.assertEqual((self.matrix[26, shot, 1].cursor, self.matrix[26, shot, 1].pairs), (0, ((52, 12),)))
            self.assertEqual(self.matrix[0, shot, 1].pairs, ((42, 12),))
        self.assertEqual(self.matrix[26, 4, 17].pairs, ((32, 12),))
        self.assertEqual(self.matrix[26, 4, 16].pairs, ())

    def test_report(self):
        self.assertEqual(scan.render(self.image, (self.launch, self.inhibit, self.matrix)),
                         scan.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()

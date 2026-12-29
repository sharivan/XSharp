"""Player buster columns against exposed receivers in the three USA releases."""
import os
import unittest

import native_damage_rows as rows


class DashPelletReceivers(unittest.TestCase):
    def contacts(self, game, expected):
        if not os.environ.get("XSHARP_TEST_ROM_" + game):
            self.skipTest("Supply the original " + game + " image")
        image = rows.asm.load_game(game)
        spec = rows.PROFILES[game]
        starts = rows.layout(image, spec)
        for row, damage in expected.items():
            columns = (0, 6) if len(damage) == 2 else (0, 1, 3, 6)
            for column, value in zip(columns, damage):
                with self.subTest(game=game, row=row, column=column):
                    contact = rows.direct(image, spec, starts, row, column)
                    self.assertEqual(int(contact[3], 16), value)
                    self.assertEqual(contact[6] & 127, 32 if value == 128 else 32 - value)
                    self.assertEqual(contact[9], 4 if value == 128 else 8)

    def test_x1_mavericks_and_two_sigma_forms(self):
        self.contacts("X1", {
            **{row: (1, 2) for row in range(6, 14)},
            0x12: (1, 1, 1, 1), 0x13: (128, 128, 128, 128),
        })

    def test_x2_chambers_and_two_sigma_forms(self):
        self.contacts("X2", {
            3: (3, 5, 8, 5),
            **{row: (1, 1, 2, 2) for row in (6, 7, 8, 9, 0x0D, 0x0E, 0x0F)},
            0x10: (128, 128, 2, 128),  # Wheel Gator guarding
            0x16: (1, 1, 2, 1), 0x1D: (1, 2, 2, 2),
            0x1E: (1, 1, 2, 1), 0x1F: (1, 1, 2, 1),
            0x1B: (1, 2, 2, 1), 0x1C: (128, 128, 1, 128),
        })

    def test_x3_actors_and_two_sigma_forms(self):
        self.contacts("X3", {
            3: (3, 5, 9, 5), 7: (3, 4), 0x10: (2, 3), 0x21: (3, 5),
            0x0D: (128, 128, 128, 128),  # Neon Tiger guarding
            **{row: (1, 1, 2, 1) for row in range(0x12, 0x1D)},
            0x1D: (1, 2, 3, 1), 0x1E: (1, 1, 2, 1),  # Vile's armor and pilot
            0x1F: (1, 1, 2, 1), 0x20: (128, 1, 2, 128),
        })
        image = rows.asm.load_game("X3")
        # Descriptor byte +4 at $06:E28E + 5 * (id - 1). Kaiser replaces
        # the header default in its own setup. See test_x3_sigma_hits.
        for actor, receiver in {0x27: 0x21, 0x30: 0x19, 0x42: 0x1A, 0x5E: 0x1F,
                                0x52: 0x13, 0x53: 0x12, 0x54: 0x17, 0x55: 0x18,
                                0x56: 0x19, 0x57: 0x15, 0x58: 0x16, 0x59: 0x14}.items():
            self.assertEqual(rows.asm.read(image, 0x06E28E + 5 * (actor - 1) + 4, 1)[0], receiver)


if __name__ == "__main__":
    unittest.main()

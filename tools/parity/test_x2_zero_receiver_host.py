"""B408. Pin the command discrepancy independently of X2 Zero's correct HP branch."""
import os
import unittest

import managed_x2_zero_receiver as host


@unittest.skipUnless(os.getenv(host.BUILD) and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Needs the private X2 USA ROM and .NET 9 build at " + host.cpu.HOST)
class Duel(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = host.cpu.asm.load_game("X2")
        cls.original = host.launches(cls.image)
        cls.observations = host.trace(os.environ[host.BUILD])
        cls.rows = host.compare(cls.image, cls.original, cls.observations)

    def test_all_response_cells_and_eleven_launches(self):
        self.assertEqual(len(self.observations[0]), 114)
        self.assertEqual(self.observations[0], [host.cpu.cell(self.image, r, j)
                                                for r in (26, 5, 0) for j in range(38)])
        self.assertEqual(list(self.rows), list(host.cpu.LAUNCHES))
        self.assertEqual(sum(m["state"] == "Shattered" for _, m, _, _ in self.rows.values()), 5)

    def test_guard_is_owned_by_the_weapon(self):
        for key, issuer in (((0, 32, 0, 0), "BusterLemon"), ((1, 32, 10, 10), "X2StoredBuster")):
            n, m, expected, seen = self.rows[key]
            self.assertEqual((n.shot_mode, m["mode"], expected, seen), (4, 4, [42], [42]))
            self.assertEqual(m["codes"][0]["owner"].split(".")[-1], issuer)
            self.assertEqual(m["posture"], 10)

    def test_sprite_hp_preserves_the_distinction_at_request(self):
        for shot, amount in ((1, 1), (14, 2)):
            for hp in range(1, amount+2):
                _, m, requested, actual = self.rows[shot, hp, 0, 0]
                self.assertEqual((requested, actual), ([32] if hp > amount else [], [33]))
                self.assertEqual((m["Health"], m["Timer"]), (1, 60))
                self.assertEqual((m["codes"][0]["hpAtCall"], m["codes"][0]["rawAtCall"]),
                                 (1, int(hp > amount)))

    def test_recovery_cell_consumes_the_shot(self):
        _, m, requested, actual = self.rows[1, 32, 10, 0]
        self.assertEqual((m["Receiver"], m["mode"], m["raw"], m["flashOut"]), (5, 8, 32, 9))
        self.assertEqual((requested, actual), ([32], []))

    def test_command_histories(self):
        self.assertEqual(sum(before == after for _, _, before, after in self.rows.values()), 2)
        self.assertEqual(sum(after == [33] for _, _, _, after in self.rows.values()), 8)
        self.assertEqual(sum(before == [32] for _, _, before, _ in self.rows.values()), 6)

    def test_report(self):
        self.assertEqual(host.render(self.image, self.original, self.observations),
                         host.DEST.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()

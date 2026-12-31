"""B306. Keep the guard claim, reflection and counter as three separately tested facts."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x1_armadillo_guard as guard


@unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), "Set XSHARP_TEST_ROM_X1 to X1 USA 1.0")
class GuardBuster(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = guard.asm.load_game("X1")
        cls.table, cls.timeline, cls.pressure, cls.controls = guard.describe(cls.image)

    @classmethod
    def tearDownClass(cls):
        guard.describe.cache_clear()

    def test_two_room_records_and_mirrored_wait(self):
        self.assertEqual(len(self.table), 60)
        for (stage, *key), row in self.table.items():
            if stage == 3:
                self.assertEqual(row, self.table[11, *key])
        for req in guard.REQUESTS:
            near = self.table[3, 425, 4, False, req]
            self.assertEqual(self.controls[False, req], near)
            self.assertEqual(self.controls[True, req], dict(near, dx=-near["dx"] - int(req == 0)))

    def test_wait_and_volley_distinguish_guard_from_reflection(self):
        for n, guard_word in ((425, 0x404), (456, 0x402)):
            for req, column, slot, claim, hit, dx, dy in (
                    (0, 0, 0x1228, 0, 9, 16, -3), (2, 1, 0x1228, 0, 13, 40, -3),
                    (8, 3, 0x1228, 1, 10, 32, -3), (4, 2, 0x1268, 0, 13, 22, -20)):
                row = self.table[3, n, 4, False, req]
                self.assertEqual(row, dict(attempts=[(claim, slot, 29 if req == 4 else column, 4)],
                                           tick=hit, column=column, slot=0x1228, dx=dx, dy=dy,
                                           action=6 if req else guard_word, protection=1, hp=32,
                                           reflected=True, counter=bool(req), guard=1, push=2))

    def test_rolling_flag_alone_is_insufficient(self):
        for req, tick in zip(guard.REQUESTS, (4, 5, 5, 6), strict=True):
            row = self.table[3, 335, 4, False, req]
            self.assertEqual((row["tick"], row["hp"], row["action"], row["protection"]), (tick, 32, 0x800, 128))
            self.assertEqual((row["attempts"], row["reflected"], row["counter"]), ([], True, False))

    def test_exposed_and_rejected_threats_still_take_damage(self):
        for fork in (425, 456):
            for req in guard.REQUESTS:
                a = self.table[3, fork, 4, True, req]
                b = self.table[3, fork, 3, False, req]
                self.assertEqual(a, dict(b, attempts=[]))
                self.assertEqual([v[3] for v in b["attempts"]], [3] * (4 if req == 4 else 1))
                self.assertEqual((b["action"], b["hp"], b["reflected"], b["counter"]), (8, 0x9F, False, False))

    def test_arm_wave_can_claim_four_different_slots(self):
        attempts = [(0, 0x1268, 29, 0), (6, 0x1228, 2, 0), (7, 0x12A8, 2, 2), (8, 0x12E8, 2, 9)]
        for seed, expected in ((0x80, [(0, 0x1268, 29, 1), (6, 0x1228, 2, 5)]), (0x1000, attempts)):
            row = self.table[3, 425, seed, False, 4]
            self.assertEqual(row, dict(self.table[3, 425, 4, False, 4], attempts=expected))

    def test_two_secondary_waves_push_without_restarting_the_fan(self):
        self.assertEqual(len(self.timeline), 6)
        for fork in (425, 456):
            for req in (2, 8, 4):
                row = self.timeline[fork, req]
                self.assertEqual(row["marker"] - self.table[3, fork, 4, False, req]["tick"], 109)
                self.assertEqual(row["displacement"], -12 if req == 4 else -4)
                self.assertEqual(row["extra"], [(17, 0x12E8, 2), (20, 0x12A8, 2)] if req == 4 else [])

    def test_pressure_stops_after_the_first_failed_search(self):
        self.assertEqual(self.pressure, [(min(n + 1, 8), 8 - n, tuple(range(8, 8 - n, -1))) for n in range(9)])

    def test_rebuild(self):
        self.assertEqual(guard.render(self.image), guard.PAGE.read_text(encoding="utf-8"))


if __name__ == "__main__":
    unittest.main()

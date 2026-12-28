"""X3 stage 05, enemy $3A. Only the two outgoing effect and map services are
intercepted. Run contact, countdown, sequencing and marker release in the ROM.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class CatfishFloorTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def contact(self, dx, dy, hp=32, box=0xB503, active=1):
        p = Probe(self.image, db=6, d=0x0D18)
        for pos, n, size in ((0, 1, 1), (1, 2, 1), (5, 3280, 2), (8, 1488, 2),
                             (10, 0x3A, 1), (0x20, 0xC616, 2)):
            p.put(p.d + pos, n, size)
        for pos, n, size in ((0, active, 1), (5, 3280 + dx, 2), (8, 1488 + dy, 2),
                             (0x20, box, 2), (0x27, hp, 1)):
            p.put(0x0CC8 + pos, n, size)
        p.run(0x01CD1D, limit=4000)
        self.assertEqual(p.word(0x0CE8), box)
        return p

    def test_admission_uses_vehicle_second_record_and_only_top_response(self):
        for box in (0xB503, 0xB50D):
            for dx, dy, hp, active, accepted in (
                (0, -51, 32, 1, False), (0, -50, 32, 1, True), (0, -49, 1, 1, True),
                (46, -49, 32, 1, True), (46, 0, 32, 1, False), (0, 49, 32, 1, False),
                (0, -49, 0x80, 1, False), (0, -49, 32, 0, False),
            ):
                with self.subTest(box=box, dx=dx, dy=dy, hp=hp, active=active):
                    p = self.contact(dx, dy, hp, box, active)
                    self.assertEqual([p.byte(p.d + i) for i in (2, 44, 52, 53)],
                                     [2, 129, 32, 0] if accepted else [0, 128, 0, 0])
                    if accepted:
                        self.assertEqual(p.word(0x0CD0), 1438)

    def test_two_pairs_and_terminal_dispatch(self):
        p = self.contact(0, -49)
        p.put(0x0CC8, 0)
        for visit in range(1, 18):
            calls = []
            p.run(0x01CD36, limit=4000, hooks={
                0x02DED5: lambda q: calls.append(q.a),
                0x02C411: lambda q: calls.append((q.a, q.word(0x2C), q.word(0x2E)))})
            self.assertEqual(calls, {
                1: [0xF8, 0x10F8, (0, 3272, 1480), 8, 0x1008, (0, 3288, 1480)],
                17: [0xE8, 0x10E8, (0, 3256, 1480), 24, 0x1018, (0, 3304, 1480)],
            }.get(visit, []))
            self.assertEqual([p.byte(p.d + i) for i in (1, 2, 52, 53)],
                             [2, 2, 32 - visit, 2] if visit < 17 else [4, 2, 16, 4])
        p.run(0x01CD18)
        self.assertEqual(p.word(p.d), 0)


if __name__ == "__main__":
    unittest.main()

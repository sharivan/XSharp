"""B239. Shoulder edges, player colors and weapon meter while riding in X1 and X2."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import test_x1_ride_boarding as x1
import test_x2_bank03_rabbit as x2
from annotated_routines import load_game


# R, hold, release, R again, add L, release, L from the Buster.
PAD = (0, 16, 16, 0, 16, 48, 0, 32)
SELECTOR = (0, 2, 2, 2, 4, 0, 0, 16)


def meter(p, routine):
    # Call the OAM writer with the normal 8-bit accumulator and 16-bit
    # indexes. Keep its temporary storage out of the next player visit.
    q = deepcopy(p)
    q.d = 0
    q.p = (q.p | 0x20) & ~0x10
    q.run(routine, limit=1500)
    return q


class MountedWeapons(unittest.TestCase):
    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires X1 USA")
    def test_x1_ride_armor(self):
        _, _, forks, _ = x1.boarding_trace(load_game("X1"), save=(162,))
        p = forks[162]
        p.put(0x1F12, 4)
        for weapon in (2, 4, 16):
            p.put(0x1F86 + weapon, 0x5C)
        for t, (held, selected) in enumerate(zip(PAD, SELECTOR, strict=True), 162):
            x1._begin(p, t, held)
            x1._player(p, t)
            # The boarding probe stops before the SRAM echo. Continue at
            # the shoulder handler called immediately after that check.
            p.run(0x8199C9, limit=9000)
            self.assertEqual((p.word(x1.V+2), p.word(x1.P+2)), (0x102, 0x12C))
            self.assertEqual(p.byte(x1.P+0x33), selected)
            self.assertEqual(p.byte(0x1F12), 0 if selected else 4)
            self.assertEqual(p.word(0x432), {0: 0x40C4, 2: 0x2168, 4: 0x1541, 16: 0x79C7}[selected])
            q = meter(p, 0x80D90B)
            self.assertEqual(q.pc, 0x80DA0F if selected else 0x80DA23)
            self.assertEqual(q.byte(0x71D), 80 if selected else 224)
            if selected:
                self.assertEqual((q.byte(0x71C), q.word(0x71E)), (24, 0x3620))
                self.assertEqual(p.word(0x476), {2: 0x52F1, 4: 0x03D6, 16: 0x6F91}[selected])
            x1._world(p, t)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_x2_rabbit(self):
        for helmet in (False, True):
            with self.subTest(helmet=helmet):
                self._rabbit(helmet)

    def _rabbit(self, helmet):
        p = x2.mounted(load_game("X2"))
        if helmet:
            p.put(0x1FD0, 1)
            p.put(0x1FB9 + 20, 0x5C)  # Item Tracer becomes the last choice.
        p.put(0x1F23, 4)
        for weapon in (2, 4, 16):
            p.put(0x1FB9 + weapon, 0x5C)
        last = 0
        order = (*SELECTOR[:-1], 20) if helmet else SELECTOR
        for t, (held, selected) in enumerate(zip(PAD, order, strict=True), 65):
            p.d = 0
            x2.step(p, t, held, held & ~last)
            p.run(0xCE9F, stop={0xCEA8}, limit=11000)
            self.assertIn(0x08BECC, p.trace)
            self.assertEqual((p.byte(x2.ARMOR+16) & 64, p.word(0xA09)), (64, 0x9B46))
            self.assertEqual(p.byte(0xA0B), selected)
            self.assertEqual(p.byte(0x1F23), 0 if selected else 4)
            self.assertEqual(p.word(0x432), {0: 0x40C4, 2: 0x59A5, 4: 0x01B1, 16: 0x0452, 20: 0x40C4}[selected])
            q = meter(p, 0xD5D1)
            self.assertEqual(q.pc, 0xD6D0 if selected else 0xD6E4)
            self.assertEqual(q.trace.count(0xD5FA), 9 if selected else 0)
            if selected:
                writes = dict(q.writes)
                self.assertEqual(bytes(writes[0x06601C+j] for j in range(4)), bytes((24, 80, 0x28, 0x36)))
                self.assertEqual(p.word(0x476), {2: 0x404D, 4: 0x4157, 16: 0x08FC, 20: 0x08F7}[selected])
            last = held


if __name__ == "__main__":
    unittest.main()

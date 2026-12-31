"""B195. Independent admission limits for weapon $03 and effect $34."""
from copy import deepcopy
import os
from pathlib import Path
import unittest

import native_x3_kaiser_redirect as redirect

ROOM = os.getenv("XSHARP_TEST_KAISER_LIVE")
ROM = os.getenv("XSHARP_TEST_ROM_X3")
START = 0x1818


@unittest.skipUnless(ROM and ROOM, "Requires X3 USA and the established opening pair")
class TrailSlots(unittest.TestCase):
    def test_weapon_resets_its_list_and_uses_the_full_small_pool(self):
        p = redirect.prepare(redirect.evidence(Path(ROOM)))
        shot = redirect.WEAPON
        probe = redirect.Observe(p)
        for t in range(1, 189):
            if t == 184:
                p.put(shot+18, 6)
            probe.step(t, 20, 205)
            if t >= 185:
                self.assertEqual((p.byte(shot+10), p.byte(shot+18)), (3, 0))
        self.assertEqual((p.word(shot+5), p.word(shot+8)), (1852, 2635))

        class Watch(redirect.Observe):
            def __contains__(self, pc):
                if pc == 0x0187DD:
                    visits.append(self.cpu.d)
                return super().__contains__(pc)

        cases = [(0, fx, 0) for fx in (0, 39, 40, 255)]
        for count, fx, counter in cases + [(16, 40, 0), (39, 40, 15), (40, 40, 0), (16, 40, 16)]:
            with self.subTest(count=count, fx=fx, counter=counter):
                q = deepcopy(p)
                q.put(0x0A82, counter)
                for i in range(40):
                    a = START+32*i
                    q.put(a, int(i < count))
                    q.put(a+1, 0)
                    q.put(a+4, fx)
                    q.put(a+7, 173)
                    q.put(a+18, 8)
                    q.put(a+12, 0x45)
                    q.put(a+13, 0x4A)
                visits = []
                Watch(q).step(189, 20, 205)
                if count == 40 or counter == 16:
                    self.assertEqual(q.byte(0x0A82), counter)
                    self.assertEqual(visits, [])
                    continue
                self.assertEqual(q.byte(0x0A82), counter+1)
                slot = START+32*count
                self.assertEqual(visits, [slot])
                self.assertEqual((q.byte(slot+10), q.word(slot+12), q.byte(slot+18)), (0x34, shot, 2))
                self.assertEqual(q.word(slot+5)*256 + q.byte(slot+4), 1841*256 + 216 + fx)
                self.assertEqual(q.word(slot+8)*256 + q.byte(slot+7), 2621*256 + 173)
                self.assertEqual((q.word(slot+26), q.byte(slot+31)), (0x05D8, 40))


if __name__ == "__main__":
    unittest.main()

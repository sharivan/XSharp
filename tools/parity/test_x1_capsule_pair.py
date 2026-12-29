"""Two controlled stage 09 crossings and a one-visit release pulse.

Hold the camera after both admissions. Only the two capsules and their
small objects advance. No player input, encounter controller or device work.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_camera_preload import OCCUPANCY
import test_x1_capsule_release as cap


def _pair(image, markers, checkpoint=1):
    p = cap.admit(image, markers, checkpoint)
    cap.entry.layers._camera(p, 2944, 1280, 3040)
    p.put(0x1E56, 2944, 2)
    p.put(0x1E58, 2944, 2)
    return p


def _position(p, s):
    return cap._fraction(p, s + 4), cap._fraction(p, s + 7)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class CapsulePair(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def _retired(self, p):
        self.assertEqual((p.word(cap.ACTOR), p.word(cap.CAP)), (0, 0))
        self.assertEqual([a for a, v in p.writes if 0x7E2000 <= a < 0x7EF000],
                         [a + i for a in cap.EDITS for i in (0, 1)] * 2)
        self.assertEqual([p.word(a) for a in cap.EDITS], [16, 171, 173, 271, 161, 162, 212, 213])

    def _retry(self, p):
        events = cap._map(self.image)[1]
        for marker in (49, 54):
            e = events[marker]
            self.assertEqual(p.byte(OCCUPANCY + 5 * marker), 1)
            self.assertEqual(cap.entry._right(p, events, 32 * (e.column - 8), 1280, e.x - 88), [])

    def test_bypass_repeats_the_map_edit_and_keeps_both_claims(self):
        p = _pair(self.image, (49, 54), 2)
        cap._actors(p, 0)
        self.assertEqual(p.trace.count(0x87EDA9), 2)
        self.assertNotIn(0x8282D3, p.trace)
        self._retired(p)
        self._retry(p)

    def test_release_competes_in_address_order_then_fragments_exit_before_the_next_move(self):
        for markers in ((49, 54), (54, 49)):
            p = _pair(self.image, markers)
            cap._actors(p, 0)
            self.assertEqual([p.word(a + 53) for a in (cap.ACTOR, cap.CAP)], list(cap.SLOTS[:2]))
            with cap.Reads(p, 0x86DDD9, 0x86DDDD) as reads:
                cap._small(p)
            self.assertEqual(reads, [(0x82EDA9, 0x86DDD9), (0x82EDC1, 0x86DDDC),
                                     (0x82EDC6, 0x86DDDA), (0x82EDCB, 0x86DDDB)] * 2)
            for t in range(1, 34):
                p.put(0x1F40, int(t == 1))
                cap._actors(p, t)
                for a in (cap.ACTOR, cap.CAP):
                    self.assertEqual((p.byte(a + 1), p.byte(a + 52)), (4 if t < 33 else 6, 33 - t))
                cap._small(p)
                self.assertEqual([p.word(s) for s in cap.SLOTS[:2]], [0x101 if t < 33 else 0] * 2)
            with cap.Reads(p, 0x86D6B9, 0x86D76D) as reads:
                cap._actors(p, 34)
            self.assertEqual(reads, cap._read_order(20) + cap._read_order(11))
            self.assertEqual([p.trace.count(k) for k in (0x87EE1C, 0x8282EC, 0x848000)], [32, 1, 2])
            self._retired(p)
            for i, s in enumerate(cap.SLOTS):
                x = cap.MARKERS[markers[i // 20]][2]
                self.assertEqual(p.word(s + 5), x + cap._signed(p.word(0x86D6B9 + 2 * (i % 20))))
            cap._small(p)
            if markers == (49, 54):
                self._lifetime(p)
                self._retry(p)

    def _lifetime(self, p):
        active = {s: (*_position(p, s), cap._signed(p.word(s + 26)), p.word(s + 28))
                  for s in cap.SLOTS}
        removed = []
        for age in range(1, 70):
            cap._queue_reset(p, age + 34)
            cap._small(p)
            drops, attempts = [], 0
            for s, (x, y, vx, up) in active.items():
                if not (-64 <= x // 256 - 2944 < 320 and -64 <= y // 256 - 1280 < 288):
                    drops.append(s)
                    self.assertEqual([p.word(s + n) for n in (0, 2, 14)], [0, 0, 0])
                    self.assertEqual(_position(p, s), (x, y))
                else:
                    up -= 64
                    active[s] = (x + vx, y - up, vx, up)
                    self.assertEqual(_position(p, s), (x + vx, y - up))
                    self.assertEqual((p.word(s), cap._signed(p.word(s + 28))), (0x101, up))
                    attempts += int(bool((s - cap.SMALL) & 32) != bool(age & 1))
                self.assertEqual(p.byte(s + 16), age)
            for s in drops:
                removed.append((age, cap.SLOTS.index(s)))
                del active[s]
            self.assertEqual([p.trace.count(pc) for pc in (0x83F9D6, 0x83F9DA, 0x83F9EF)],
                             [len(drops), len(active), attempts], age)
        self.assertEqual((len(removed), removed[0], removed[-1][0]), (31, (9, 10), 69))
        self.assertFalse(active)


if __name__ == "__main__":
    unittest.main()

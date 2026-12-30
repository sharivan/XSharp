"""A17. Airport checkpoint two to the first Storm Eagle weapon pass.

Use the actual level preload and stage scheduler with the action windows of
test_x1_sky_claw_capture. Hold right after READY. Observe the two external
requests at their call sites and leave both services outside the test.
No HP, terrain, camera, pool or position adjustments during the approach.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_probe import M
from test_x1_sky_claw_capture import CaptureWindow, P, RIGHT, begin, fork, load_game, location, tick


ROOM, BOSS = 0x1D08, 0x0E68
LIMITS = (0x1E5E, 0x1E60, 0x1E68, 0x1E6E)


class Checkpoint(CaptureWindow):
    def run(self, start, *, stop=(), hooks=None, limit=1000):
        def external(q):
            if q.d != BOSS or q.m != 8 or q.ix != 8:
                raise ValueError("Unexpected request caller")
            self.requests.append(q.trace[-1])

        self.requests = []
        super().run(start, stop=stop, hooks={**(hooks or {}), 0x8087A2: external}, limit=limit)


def camera(p):
    return p.word(0x1E4D), p.word(0x1E50)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class EagleCheckpoint(unittest.TestCase):
    def test_right_from_checkpoint_two(self):
        p = Checkpoint(begin(load_game("X1"), stage=5, point=2))
        q = fork(p, share=True)
        q.p &= ~M
        q.run(0x808077, stop=(0x80807D,), limit=4)
        self.assertEqual((location(p, P), camera(p), p.word(0xBA6)), ((6800, 0), (6672, 0), 0x0D37))
        self.assertEqual((p.byte(0x1932), p.byte(0x1952), p.byte(0x1F45)), (0x2F, 0x33, 2))
        for t in range(175, 760):
            pcs = tick(p, RIGHT)
            self.assertEqual(p.byte(P+39), 16, t)
            self.assertEqual(p.requests, {408: [0x87D884], 728: [0x87D989]}.get(t, []), t)
            if t <= 407:
                self._approach(p, t, pcs)
            if 378 <= t <= 757:
                self.assertEqual((location(p, P), p.byte(P+2)), ((7041, 207), 0x1E), t)
            if t >= 408:
                self._boss(p, t, pcs)

    def _approach(self, p, t, pcs):
        if t == 288:
            self.assertEqual((location(p, P), camera(p)), ((6909, 207), (6784, 47)))
            self.assertEqual((p.word(ROOM), p.word(ROOM+10), p.word(ROOM+12), location(p, ROOM)),
                             (1, 0x20, 0xFC0F, (7040, 160)))
        if 289 <= t <= 377:
            self.assertEqual(p.word(ROOM), 0x201, t)
        self.assertEqual(0x87FD62 in pcs, t == 289)
        self.assertEqual(0x87FD70 in pcs, 290 <= t <= 378)
        self.assertEqual(0x849FE6 in pcs, t == 378)
        self.assertEqual(0x87FDAF in pcs, 378 <= t <= 407)
        self.assertEqual(p.byte(0x1F49), int(378 <= t < 407))
        self.assertEqual(0x87FDB1 in pcs, t == 407)
        self.assertNotIn(0x87D85C, pcs)
        if t == 377:
            self.assertEqual((location(p, P), camera(p), p.word(P+2)), ((7040, 207), (6912, 47), 0x204))
        if 378 <= t <= 407:
            self.assertEqual(tuple(p.word(i) for i in LIMITS), (7008, 7008, 47, 47))
            self.assertEqual(p.word(ROOM), 0x401 if t < 407 else 0)
            self.assertEqual(p.word(0x1E4D) == 7008, t == 407)
        if t == 406:
            self.assertEqual((camera(p), p.word(BOSS)), ((7009, 47), 0))
        if t == 407:
            self.assertEqual((camera(p), p.word(BOSS), p.byte(BOSS+10)), ((7008, 47), 1, 0x52))
            self.assertLess(pcs.index(0x87FDBC), pcs.index(0x87FDBF))

    def _boss(self, p, t, pcs):
        self.assertIn(0x87D85C, pcs)
        self.assertEqual(0x87D88D in pcs, t == 467)
        self.assertEqual(0x87D8EA in pcs, t == 468)
        self.assertEqual(0x87D95C in pcs, t in range(666, 729, 2), t)
        self.assertEqual(0x849FFE in pcs, t == 758)
        self.assertEqual(0x87D9B7 in pcs, t == 759)
        if t < 467:
            self.assertEqual((p.word(BOSS), p.byte(BOSS+52)), (1, 467-t), t)
        if t == 468:
            self.assertEqual(location(p, BOSS), (7216, 47))
        if 469 <= t <= 758:
            self.assertEqual(location(p, BOSS), (7216, min(196, t-421)), t)
        if 666 <= t <= 758:
            self.assertEqual(p.byte(BOSS+39) & 127, min(32, (t-664)//2), t)
        if 728 <= t <= 758:
            self.assertEqual(p.byte(BOSS+52), 758-t)
            self.assertEqual((p.word(0x1E5E), p.word(0x1E60)), (6656, 7168))
        if t == 758:
            self.assertEqual((p.word(P+2), p.byte(P+110), p.word(BOSS+1)), (0, 0, 4))
        if t == 759:
            self.assertLess(pcs.index(0x87D9A7), pcs.index(0x87D9B7))


if __name__ == "__main__":
    unittest.main()

"""P04. Count qualifying player visits and place the Sea breath before the floor response."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import linux_x2_sea_bubble as live
import native_x2_sea_clock as clk
import native_x2_sea_replay as gate
import test_x2_tile_breath as breath

MOMENTS = (25, 85, 145, 205, 268, 330, 390, 450, 510, 629, 721)
PLAYER = 0x09D8
SLOT = 0x1878
STOP = 0x00CF49


def fixed(w, a):
    return int.from_bytes(w[a:a+3], "little")


def word(w, a):
    return int.from_bytes(w[a:a+2], "little")


class Landing(clk.Trace):
    def append(self, pc):
        if pc in (0x00CEA4, 0x08962F, 0x08C12D, 0x08C141, 0x08C16A, 0x00CEA8,
                  0x08D261, 0x08D263, 0x01EB6A, 0x01EBD7):
            self.save(pc)
        super().append(pc)

    def save(self, pc):
        p = self.p
        tick = clk.cx.stamp(p.phase, p.start+self.elapsed)
        p.points.append((pc, tick, p.d, p.a, p.x, p.y, p.p, p.s))
        if pc == 0x08D261:
            p.contact = (p.word(8) & 127, p.word(0), p.x, p.word(0x9E0), p.a, p.byte(0x9DF))
        p.heights[pc] = (p.word(0x9E0), p.byte(0x9DF), p.word(SLOT+8), p.byte(SLOT+7))


def landing(image, prefix, low):
    """Replay a single display from the observed idle vector, stopping before camera work."""
    p, phase, _, _, pads = gate.origin(image, prefix/"recording.bk2", prefix/"emulator/Firmware/SNES_cx4.rom")
    p._ram.update({0x7E0000+i: v for i, v in enumerate(low)})
    p.p = 0x34
    p.saved = {0: (("RTS", 0x13B),)}
    p.phase = phase.at(145)
    p.trace = Landing(p, None)
    p.points, p.heights = [], {}
    visits, p.start, kind, *_ = p.service(0x8100, p.phase, 120, pads[144])
    p.run(p.pc, stop=(STOP,), limit=9000)
    p.trace.save(p.pc)
    return p, visits[0], kind


@unittest.skipUnless(os.getenv("XSHARP_TEST_SEA_TIMING") and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Set XSHARP_TEST_SEA_TIMING and XSHARP_TEST_ROM_X2")
class SeaBreath(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.prefix = Path(os.environ["XSHARP_TEST_SEA_TIMING"])
        cls.low, cls.calls, _ = live.start.receipt(cls.prefix)
        cls.image = load_game("X2")

    def test_player_floor_response_is_later_than_the_request(self):
        start, want = (live.start.block(self.low, n) for n in (144, 145))
        p, vector, kind = landing(self.image, self.prefix, start)
        self.assertEqual((p.pc, kind, p.start), (STOP, "poll", 11988))
        self.assertEqual((vector[0], vector[1]), (0x7E2000, 120))
        actual = {a[1]: a for a in self.calls if a[0] == 145}
        self.assertEqual(actual[0x7E2000][2], p.phase.origin+120)
        self.assertEqual(word(want, 0x2FD), 0x8100)
        self.assertEqual([v[0] for v in p.points], [0xCEA4, 0x08962F, breath.GATE, breath.RESULT,
                         0x08C16A, 0xCEA8, 0x08D261, 0x08D263, 0x01EB6A, 0x01EBD7, STOP])
        for site, tick, *regs in p.points:
            if site in actual:
                self.assertEqual((tick, *regs), (actual[site][2], *actual[site][5:11]))
        self.assertEqual(p.contact, (0, 3, PLAYER, 962, 959, 202))
        self.assertEqual(p.heights[breath.GATE][:2], (962, 202))
        self.assertEqual(p.heights[0xCEA8], (962, 202, 957, 0))
        self.assertEqual(p.heights[0x08D263], (959, 202, 957, 0))
        self.assertEqual(p.heights[0x01EBD7], (959, 202, 955, 192))
        for base in (PLAYER, SLOT):
            for i in (4, 7):
                self.assertEqual(p.byte(base+i)+256*p.word(base+i+1), fixed(want, base+i))
        self.assertEqual((p.byte(0xA49), p.byte(SLOT+1), p.word(SLOT+10)), (0, 1, 0x030C))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_SEA_BUBBLE"), "Set XSHARP_TEST_SEA_BUBBLE")
    def test_every_qualifying_visit_and_first_displacement(self):
        more, calls, _ = live.receipt(Path(os.environ["XSHARP_TEST_SEA_BUBBLE"]), self.prefix)
        turns = [r[0] for r in self.calls+calls if r[1] == 0xCEA4]
        self.assertEqual(len(turns), 667)
        self.assertEqual(tuple(turns[24::60]), MOMENTS)
        before = live.start.block(self.low, 0)
        self.assertEqual(before[0xA49], 35)
        different = []
        slots = []
        for n in range(1, 806):
            w = live.start.block(self.low, n) if n <= 660 else live.block(more, n)
            self.assertTrue(w[0xA48] and w[0x9FF], n)
            self.assertEqual(w[0xA49], (before[0xA49]+int(n in turns)) % 60, n)
            if n in MOMENTS:
                s = next(s for s in breath.SLOTS if word(before, s) == 0)
                slots.append(s)
                self.assertEqual((word(w, s), word(w, s+10), word(w, s+28)), (0x0101, 0x030C, 320))
                self.assertEqual((w[s+4], w[s+7]), (before[s+4], (before[s+7]-64) & 255))
                # An isolated request using the displayed final player position
                # should reveal the one request that preceded a floor correction.
                q = breath.player(self.image, hp=w[0x9FF], right=bool(w[0xA41] & 64),
                                  x=word(w, 0x9DD), y=word(w, 0x9E0))
                q.put(breath.SLOTS[0]+4, before[s+4])
                q.put(breath.SLOTS[0]+7, before[s+7])
                q.run(breath.GATE)
                x, y = breath.rising(q, breath.SLOTS[0])
                self.assertEqual(x, fixed(w, s+4), n)
                if fixed(w, s+7) != y:
                    different.append((n, fixed(w, s+7)-y))
            before = w
        self.assertEqual(slots, [0x1878, 0x18B8, 0x1878]+[0x1878, 0x1878, 0x18B8, 0x1878,
                                                           0x18B8, 0x1878, 0x18B8, 0x1878])
        self.assertEqual(different, [(145, 768)])
        self.assertEqual(before[0xA49], 42)


if __name__ == "__main__":
    unittest.main()

"""R27 / B175. Follow the mounted rear pellet through the X3 player scheduler."""
from copy import deepcopy
from dataclasses import dataclass
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_bank01_pickups import foreground
from test_x3_banks08_3f import place_rider
from test_x3_player_actions import D, available, player


RIDER = 0x0D18
SHOT = 0x1318
LATCH = RIDER + 0x3B
EDGES = range(16, 31, 2)


@dataclass(frozen=True)
class Contact:
    phase: str
    x: int
    jump: int | None
    hit: int
    action: int
    y: int
    vy: int
    floor: int
    final_y: int
    final_vy: int


# Times are local scheduler visits. Y and VY use 1/256 px, positive VY rises.
CASES = (
    Contact("ascent", 5130, 57, 65, 6, 224616, 851, 18, 233384, -1088),
    Contact("apex", 5130, 44, 65, 6, 219377, 19, 22, 233393, -1344),
    Contact("descent", 5130, 32, 65, 8, 223646, -704, 19, 233310, -1152),
    Contact("landing", 5160, 37, 80, 8, 233438, -1344, 0, 233438, -1344),
    Contact("standing", 5160, None, 80, 0, 233216, 0, 0, 233216, 0),
)


def pos(p, addr):
    return p.word(addr) * 256 + p.byte(addr - 1)


def signed(word):
    return (word ^ 0x8000) - 0x8000


def motion(p):
    return (p.byte(D + 2), p.byte(D + 3), pos(p, D + 5), pos(p, D + 8),
            signed(p.word(D + 26)), signed(p.word(D + 28)), p.byte(D + 30))


def warm(image, x):
    # Marker 91. Let the actor pass the chosen X without submitting a player body.
    base = foreground(image, 2, 2)
    base.put(0x1E5D, 4992, 2)
    base.put(0x1E60, 800, 2)
    place_rider(base, 5168, 910, x)
    for _ in range(31):
        base.run(0x00DCC0)
    p = player(image, stage=2, x=x, y=911, base=base)
    for addr in (0x1E5D, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(addr, 4992, 2)
    for addr in (0x1E60, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(addr, 800, 2)
    # Initialize standing action and both floor samples.
    for offset, value in ((0x2B, 4), (0x5E, 4), (0x33, 6), (0x67, 1)):
        p.put(D + offset, value)
    p.d = D
    p.run(0x04823F)
    return p


def visit(p, case, t, *, edge=None):
    available(p)
    p.put(0x09CB, t)
    p.put(0x09CC, t)
    p.put(D + 55, 128 if case.jump is not None and t >= case.jump else 0)
    p.put(D + 59, 128 if t == case.jump else 0)
    if edge is None:
        edge = 0x0800 if t - case.hit in EDGES else 0
    p.put(0xAC, edge, 2)
    p.run(0x00D957, limit=30000)


class Watch(list):
    """Observe a boundary before the CPU executes the instruction there."""

    def __init__(self, probe):
        super().__init__()
        self.probe = probe
        self.samples = {}

    def append(self, pc):
        super().append(pc)
        if pc in (0x048213, 0x04823F, 0x08BD51, 0x04D1CA, 0x08BD62, 0x08BD75, 0x08BDA8,
                  0x04B58A, 0x00DA05):
            p = self.probe
            self.samples[pc] = (motion(p), p.byte(0x0A7B), p.byte(LATCH))


def observe(p, case, t):
    trace = p.trace
    p.trace = watch = Watch(p)
    try:
        visit(p, case, t)
    finally:
        p.trace = trace
    return watch


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class RiderIceTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = asm.load_game("X3")
        cls.starts = {x: warm(image, x) for x in (5130, 5160)}

    def ordered(self, trace, *pcs):
        index = -1
        for pc in pcs:
            index = trace.index(pc, index + 1)

    def before_contact(self, case):
        p = deepcopy(self.starts[case.x])
        self.assertEqual((pos(p, RIDER + 5), p.byte(RIDER + 62)), (1303168, 17))
        for t in range(32, case.hit):
            visit(p, case, t)
            self.assertNotIn(0x04D1CA, p.trace)
            self.assertEqual((p.byte(0x09FF), p.byte(0x0A08), p.byte(LATCH)), (16, 0, 0))
            if t == 45:
                self.assertEqual((pos(p, RIDER + 5), p.byte(RIDER + 2)), (1294208, 2))
            elif t == 48:
                self.ordered(p.trace, 0x07E110, 0x07E136, 0x07E162)
                self.assertEqual((p.byte(SHOT), p.byte(SHOT + 1), p.byte(SHOT + 10),
                                  p.byte(SHOT + 11), p.word(SHOT + 60)), (1, 0, 1, 0, RIDER))
            elif t >= 49:
                n = t - 49
                self.assertEqual((p.byte(SHOT + 1), p.byte(SHOT + 2)), (2, 0))
                self.assertEqual((pos(p, SHOT + 5), pos(p, SHOT + 8)),
                                 ((5087 + 2 * n) * 256, 902 * 256 - 1024 * n + 32 * n * (n + 1)))
                if n:
                    self.assertIn(0x08BD51, p.trace)
                    self.assertNotIn(0x08BD57, p.trace)
        return p

    def contact(self, p, case):
        trace = observe(p, case, case.hit)
        self.ordered(trace, 0x04823F, 0x08BD32, 0x08BD36, 0x08BD3E, 0x08BD51, 0x04CB31,
                     0x04CC5C, 0x08BD57, 0x08BD5B, 0x08BE04, 0x04D1CA, 0x04D1DA, 0x08BD62)
        impact = (case.action, 2, 256 * case.x, case.y, 0, case.vy, 64 if case.jump else 0)
        at_hit = (*impact[:3], 234206, *impact[4:]) if case.phase == "landing" else impact
        self.assertEqual(trace.samples[0x08BD51], (at_hit, 0, 0))
        self.assertEqual(trace.samples[0x04D1CA], (at_hit, 0, 1))
        self.assertEqual(trace.samples[0x08BD62], (at_hit, 0x9E, 1))
        self.ordered(trace, 0x08BD62, 0x00DA01, 0x04B58A, 0x04B597, 0x04C0F7, 0x00DA05)
        self.assertEqual(trace.samples[0x04B58A], (at_hit, 0x9E, 1))
        self.assertEqual(trace.samples[0x00DA05], (impact, 0x9E, 1))
        self.assertEqual(motion(p), impact)
        self.assertEqual((p.byte(0x0A46), p.byte(0x09FF), p.byte(0x0A08)), (128, 16, 0))
        self.assertEqual((p.byte(D + 43) & 4, p.byte(D + 94) & 4),
                         (0 if case.floor else 4, 4 if case.phase == "standing" else 0))
        self.assertEqual((p.byte(SHOT + 2), p.byte(SHOT + 58), p.byte(SHOT + 56)), (2, 30, 0))
        self.assertEqual((p.word(SHOT + 5), p.word(SHOT + 8), signed(p.word(SHOT + 28))),
                         (case.x - 11, 872, 0) if case.floor else (case.x - 11, 902, -960))
        return impact

    def held(self, p, case, impact):
        for k in range(1, 31):
            with self.subTest(after_contact=k):
                trace = observe(p, case, case.hit + k)
                self.ordered(trace, 0x04823F, 0x04936E, 0x08BD75, 0x08BD95, 0x08BDA8, 0x08BE57)
                if k == 1:
                    self.assertEqual(trace.samples[0x048213], (impact, 0x9E, 1))
                    self.assertEqual(trace.samples[0x04823F], ((30, 0, *impact[2:]), 0, 1))
                    self.ordered(trace, 0x04822B, 0x04B900, 0x04823A, 0x049379, 0x049385,
                                 0x049394 if case.floor else 0x049397)
                    if case.floor:
                        self.ordered(trace, 0x049394, 0x04AF67, 0x08BD75)
                    self.assertNotIn(0x0493B8, trace)
                elif k <= case.floor:
                    self.ordered(trace, 0x0493A4, 0x0493B8, 0x04B86C, 0x02D6F8, 0x08BD75)
                elif k == case.floor + 1:
                    self.assertIn(0x0493AD, trace)
                else:
                    self.ordered(trace, 0x0493C8, 0x0493D6, 0x08BD75)
                # Integrate from zero only after the first wait pass. The floor
                # correction leaves the fractional Y and the incoming VY intact.
                n = k - 1
                before_floor = case.y + 32 * n * (n + 1) if k <= case.floor else case.final_y
                y = before_floor if k < case.floor else case.final_y
                vy = -64 * n if k < case.floor else case.final_vy
                expected = (30, 2 if k <= case.floor else 4, case.x * 256, y, 0, vy, impact[6])
                self.assertEqual(motion(p), expected)
                at_shot = (*expected[:3], before_floor, *expected[4:])
                for pc in (0x08BD75, 0x08BDA8):
                    self.assertEqual(trace.samples[pc], (at_shot, 0, 1))
                if k == case.floor:
                    self.ordered(trace, 0x08BDA8, 0x00DA01, 0x04B58A, 0x04B597, 0x04C0F7, 0x00DA05)
                    self.assertEqual(trace.samples[0x04B58A], (at_shot, 0, 1))
                    self.assertEqual(trace.samples[0x00DA05], (expected, 0, 1))
                self.assertEqual((p.byte(D + 43) & 4, p.byte(D + 94) & 4),
                                 (4 if k >= case.floor else 0, 4 if k > case.floor else 0))
                self.assertEqual((p.word(SHOT + 5), p.word(SHOT + 8)), (case.x, before_floor // 256 - 1))
                self.assertEqual((p.byte(SHOT + 58), p.byte(SHOT + 56)),
                                 (30 - k, sum(edge <= k for edge in EDGES)))
                self.assertEqual((p.byte(0x09FF), p.byte(0x0A08)), (16, 0))
                if k < 30:
                    self.assertEqual((p.byte(SHOT + 2), p.byte(0x0A7B), p.byte(LATCH)), (2, 0, 1))
                else:
                    self.ordered(trace, 0x08BE5F, 0x08BE61, 0x08BE67, 0x04D1EF, 0x04D200, 0x08BE04)
                    self.assertEqual((p.byte(SHOT + 2), p.byte(0x0A7B), p.byte(LATCH)), (4, 128, 0))
        visit(p, case, case.hit + 31)
        self.ordered(p.trace, 0x04822B, 0x04823A, 0x04823F, 0x08BDBC)
        self.assertEqual(motion(p), (0, 2, case.x * 256, case.final_y, 0, 0, 0))
        self.assertEqual((p.byte(SHOT), p.byte(SHOT + 1), p.byte(0x0A7B)), (1, 4, 0))
        visit(p, case, case.hit + 32)
        self.assertIn(0x08BD09, p.trace)
        self.assertEqual((p.byte(SHOT), p.byte(LATCH)), (0, 0))

    def test_five_first_overlaps_through_the_release_and_retirement(self):
        for case in CASES:
            with self.subTest(phase=case.phase):
                p = self.before_contact(case)
                impact = self.contact(p, case)
                self.held(p, case, impact)

    def test_immunity_taken_owner_two_simultaneous_hits_and_last_edge(self):
        case = CASES[1]
        p = self.before_contact(case)
        for addr in (0x0A08, LATCH):
            with self.subTest(blocker=hex(addr)):
                blocked = deepcopy(p)
                blocked.put(addr, 1)
                visit(blocked, case, case.hit)
                self.assertEqual(0x08BD57 in blocked.trace, addr == LATCH)
                self.assertEqual(0x08BD51 in blocked.trace, addr == LATCH)
                self.assertNotIn(0x04D1CA, blocked.trace)
                self.assertEqual((blocked.byte(SHOT + 2), blocked.byte(0x0A7B), blocked.byte(LATCH)),
                                 (0, 0, int(addr == LATCH)))
        # Only this control inserts another live record, sharing the same owner.
        pair = deepcopy(p)
        for i in range(64):
            pair.put(SHOT + 64 + i, p.byte(SHOT + i))
        visit(pair, case, case.hit)
        self.assertEqual(pair.trace.count(0x08BD57), 2)
        self.assertEqual(pair.trace.count(0x04D1CA), 1)
        self.assertEqual((pair.byte(SHOT + 2), pair.byte(SHOT + 66), pair.byte(LATCH)), (2, 0, 1))
        self.assertEqual(pair.byte(SHOT + 64 + 0x3B), 1)
        self.contact(p, case)
        for k in range(1, 30):
            visit(p, case, case.hit + k)
        self.assertEqual((p.byte(SHOT + 58), p.byte(SHOT + 56)), (1, 7))
        visit(p, case, case.hit + 30, edge=0)
        self.ordered(p.trace, 0x08BE61, 0x08BE67, 0x08BE6B, 0x08BE6F)
        self.assertNotIn(0x04D1EF, p.trace)
        self.assertEqual((p.byte(SHOT + 58), p.byte(SHOT + 56)), (30, 0))
        self.assertEqual((p.byte(0x0A7B), p.byte(LATCH), p.byte(SHOT + 2)), (0, 1, 2))


if __name__ == "__main__":
    unittest.main()

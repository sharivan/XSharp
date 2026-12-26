"""X2 USA. Jump requests interrupt airborne stored shots before contact and emission.

Start at the player dispatcher. Keep the script and near wall checks in the
original image. Compare weapon reservations without running the weapon pool.
"""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X, Probe
from test_x2_bank01_buster import SHOT
from test_x2_bank01_pickups import foreground
import test_x2_bank08_player as player
from test_x2_bank08_spikes import prepare


D = 0x09D8
STATES = (0x4E, 0x50)
RESUME = (0x08AE8C, 0x08AFDE)
CHECK = (0x08AE2B, 0x08AF7D)
SCENARIOS = [(stock, wall, jump) for stock in (0, 1) for wall, jump in ((0, 1), (1, 0), (1, 1), (2, 1))]
NATIVE = ("t x y vx vy facing first second state script remaining weapon pose step jump saved "
          "probe request auxiliary marker").split()


def signed(v):
    return (v ^ 32768) - 32768


def setup(p, stock, x=136, y=192, armor=False, immune=False):
    p.d, p.db = D, 6
    p.p |= M | X
    prepare(p, x, y, x, y, armor, immune)
    p.put(0x1FD0, p.byte(0x1FD0) | 2)
    p.put(D + 2, STATES[stock])
    p.put(D + 0x11, 64)
    p.put(D + 0x69, 64)
    p.put(D + 0x5C, 0x178, 2)
    p.put(D + 0x5F, 0xFA80, 2)
    p.put(D + 0x67, 3)
    p.put(D + 0x8E, 0 if stock else 2)
    p.put(D + 0x8F, 2)
    return p


def action(p, edge=False, held=False, stop=()):
    p.put(D + 0x3B, 0x80 if edge else 0)
    p.put(D + 0x37, 0x80 if held else 0)
    p.put(0x1F1E, 0)
    p.run(0x08962F, stop=stop, limit=3000)


def kick_trial(image, stock, wall, jump):
    """Visit zero enters the first or second air script. B is the only button."""
    p = setup(Probe(image, db=6), stock)
    player.X2Bank08Player.terrain(p, [] if wall == 0 else [(122 if wall == 1 else 150, 200, 0x3B)])
    rows = []
    for t in range(9):
        action(p, jump and t == 1, jump and t > 0)
        rows.append(dict(t=t, x=p.word(D + 5) * 256 + p.byte(D + 4), y=p.word(D + 8) * 256 + p.byte(D + 7),
                         vx=signed(p.word(D + 26)), vy=-signed(p.word(D + 28)), facing=p.byte(D + 0x69),
                         first=p.byte(D + 0x8E), second=p.byte(D + 0x8F), state=p.byte(D + 2),
                         script=p.word(D + 20), remaining=p.byte(D + 19), weapon=p.byte(SHOT + 10),
                         pose=p.byte(SHOT + 60), step=p.byte(D + 3), jump=int(CHECK[stock] in p.trace),
                         saved=p.byte(D + 0x4F), probe=p.byte(D + 0x81), request=p.byte(D + 0x59),
                         auxiliary=p.byte(D + 0xA9), marker=p.byte(D + 15)))
    return rows


def arm_kick_samples(image):
    return {case: kick_trial(image, *case) for case in SCENARIOS}


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08StoredAir(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_kick_priority_and_first_pass_without_motion_for_the_second_stock(self):
        for (stock, wall, jump), r in arm_kick_samples(self.image).items():
            with self.subTest(stock=stock, wall=wall, jump=jump):
                self.assertEqual((r[0]["state"], r[0]["step"], r[0]["script"], r[0]["remaining"]),
                                 (STATES[stock], 2, 0xA3C8 if stock else 0xA3A0, 2 if stock else 1))
                self.assertEqual((r[0]["x"], r[0]["y"], r[0]["vy"]), (34816, 49152 if stock else 49216,
                                                                     0 if stock else 64))
                self.assertEqual([v["t"] for v in r if v["jump"]], [1] if jump else [])
                if not (wall and jump):
                    self.assertEqual([v["state"] for v in r], [STATES[stock]] * 9)
                    self.assertEqual([v["t"] for v in r if v["weapon"]], [8] if stock else [7, 8])
                    self.assertEqual((r[8]["weapon"], r[8]["pose"]), (29, 132) if stock else (3, 120))
                    continue
                side = 64 if stock or wall == 2 else 0
                self.assertEqual((r[1]["state"], r[1]["step"], r[1]["saved"]), (16, 0, side))
                self.assertEqual((r[1]["request"], r[1]["auxiliary"]), (6, 8) if stock else (8, 0))
                self.assertEqual((r[1]["weapon"], r[1]["first"], r[1]["second"]), (0, 0, 0 if stock else 2))
                self.assertEqual((r[2]["request"], r[2]["weapon"], r[2]["pose"]), (0, 29 if stock else 3, 54))
                self.assertEqual([v["step"] for v in r[2:]], [2, 2, 2, 2, 4, 4, 4])
                self.assertEqual([v["facing"] for v in r[2:]], [side] * 7)
                self.assertEqual([v["x"] for v in r[:7]], [34816] * 7)
                vx = -376 if side else 376
                self.assertEqual((r[6]["vx"], r[6]["vy"], r[7]["x"]), (vx, -1363, 34816 + vx))

    def active(self, stock, points=(), *, armor=False, immune=False):
        p = setup(Probe(self.image, db=6), stock, armor=armor, immune=immune)
        p.put(D + 3, 2)
        p.put(D + 0x7E, 1)
        player.X2Bank08Player.terrain(p, points)
        return p

    def test_second_stock_palette_call_changes_the_saved_side_only_when_it_runs(self):
        for stock in (0, 1):
            for mode in ("pending", "spent", "empty"):
                for latch in (0, 0xC0):
                    with self.subTest(stock=stock, mode=mode, latch=latch):
                        p = self.active(stock, [(122, 200, 0x3B)])
                        p.put(D + 0x2C, latch)
                        if mode == "spent":
                            p.put(D + 0xA5, 8 if stock else 2)
                        elif mode == "empty":
                            p.put(D + 0x8E + stock, 0)
                        before = deepcopy(p)
                        action(before, True, True, {0x08B047 if stock else 0x08B034})
                        self.assertEqual(before.y, 64)
                        action(p, True, True)
                        reset = bool(stock and mode == "pending")
                        self.assertEqual((p.y, p.byte(D + 0x4F)), (0, 64) if reset else (64, 0))
                        self.assertEqual(p.word(D + 2), 16)
                        self.assertEqual(0x08D673 in p.trace, not latch)
                        self.assertEqual(p.byte(D + 0x81), int(bool(latch)))
                        self.assertEqual((p.byte(D + 0x8E + stock), p.byte(D + 0x7E)),
                                         (2 if mode == "spent" else 0, 0))
                        self.assertEqual(0x018011 in p.trace, reset)
                        if reset:
                            chain = (0x08B047, 0x08BD51, 0x08C400, 0x018011, 0x018033, 0x018067, 0x08BA47)
                            self.assertEqual([pc for pc in p.trace if pc in chain][-3:], list(chain[-3:]))
                            self.assertEqual([p.trace.index(pc) for pc in chain],
                                             sorted(p.trace.index(pc) for pc in chain))

    def test_deferred_request_uses_a_fixed_type_and_can_be_lost_on_the_next_visit(self):
        for stock in (0, 1):
            for level in (1, 2):
                p = self.active(stock)
                p.put(D + 0x2C, 0x80)
                p.put(D + 0x8E + stock, level)
                action(p, True, True)
                self.assertEqual((p.word(SHOT), p.byte(D + 0x59), p.byte(D + 0x8E + stock)),
                                 (0, 6 if stock else 8, 0))
                for blocked in ("none", "cap", "full"):
                    with self.subTest(stock=stock, level=level, blocked=blocked):
                        q = deepcopy(p)
                        if blocked == "cap":
                            q.put(D + 0x35, 3)
                        if blocked == "full":
                            for addr in range(SHOT, 0x1318, 64):
                                q.put(addr + 1, 1)
                        action(q, held=True)
                        self.assertIn(0x08B79A, q.trace)
                        self.assertEqual(0x00DB02 in q.trace, blocked != "cap")
                        self.assertEqual((q.byte(D + 0x59), q.byte(D + 0x8E + stock)), (0, 0))
                        self.assertEqual((q.byte(SHOT), q.byte(SHOT + 10), q.byte(SHOT + 24), q.byte(SHOT + 60)),
                                         (1, 29 if stock else 3, 8 if stock else 0, 54)
                                         if blocked == "none" else (0, 0, 0, 0))
                        action(q, held=True)
                        self.assertNotIn(0x08B79A, q.trace)

    def test_probe_order_and_two_overflow_results_rejoin_at_the_same_instruction(self):
        for stock in (0, 1):
            for idx, y in enumerate((200, 191, 174)):
                for material in (0x3B, 0x3C):
                    p = self.active(stock, [(150, y, material), (122, 200, 0x3F)])
                    action(p, True, True)
                    self.assertEqual(p.word(D + 2), 16)
                    self.assertEqual((p.byte(D + 0x81), p.byte(D + 0x4F)), (idx, 64))
                    branch = 0x08AFA5 if stock else 0x08AE53
                    self.assertEqual(p.trace[p.trace.index(branch) + 1], branch + 2)
                    self.assertEqual(0x08D6F7 in p.trace, not idx and material == 0x3C)
            for kind, helm, accepted in ((0x32, 0, True), (0x33, 0, False), (0x3C, 0, False), (0x3C, 1, True)):
                p = self.active(stock, [(136, 172, kind), (150, 200, 0x3B)])
                p.put(0x1FD0, 2 | helm)
                action(p, True, True, RESUME)
                self.assertEqual(0x08D673 in p.trace, accepted)
                self.assertEqual(p.pc == RESUME[stock], not accepted)
            p = self.active(stock, [(150, 200, 0x36)])
            action(p, True, True, RESUME)
            self.assertEqual((p.pc, p.byte(D + 0x7E)), (RESUME[stock], 1))

    def test_no_side_grace_precedes_material_0e_and_both_precede_motion(self):
        for stock in (0, 1):
            for grace, y, expected in ((1, 192, 6), (0, 192, 72), (0, 208, 72), (0, 224, STATES[stock])):
                p = self.active(stock, [(136, y, 14)])
                p.put(D + 0x3C, grace)
                action(p, True, True, RESUME)
                self.assertEqual((p.byte(D + 2), p.byte(D + 0x8E + stock)), (expected, 2))
                self.assertEqual(0x08B6C7 in p.trace, not grace)
                self.assertEqual(p.byte(D + 0x7E), int(expected == STATES[stock]))
                self.assertEqual((p.byte(D + 0x59), p.word(SHOT)), (0, 0))

    def test_nonlethal_stage_nine_intervals_and_immunity_before_wall_jump(self):
        base = foreground(self.image, 9)
        for stock in (0, 1):
            for y, low, high in ((1096, 1830, 1837), (1448, 2002, 2009)):
                for x in range(low - 1, high + 2):
                    for armor, immune in ((False, False), (True, False), (False, True)):
                        with self.subTest(stock=stock, x=x, y=y, armor=armor, immune=immune):
                            p = setup(deepcopy(base), stock, x, y, armor, immune)
                            p.put(D + 3, 2)
                            p.put(D + 0x7E, 1)
                            action(p, True, True, RESUME)
                            spike = low <= x <= high
                            self.assertEqual(0x08DBE4 in p.trace, spike and not immune)
                            self.assertEqual(p.pc == RESUME[stock], not spike)
                            if not spike:
                                self.assertEqual(0x08D673 in p.trace, x in (1838, 2001))
                                continue
                            self.assertEqual(p.byte(D + 0x7E), 0)
                            if immune:
                                self.assertEqual((p.word(D + 2), p.byte(D + 0x26), p.byte(D + 0x27)), (16, 0, 16))
                                self.assertEqual(p.byte(D + 0x8E + stock), 0)
                            else:
                                self.assertEqual((p.byte(D + 2), p.byte(D + 3)), (STATES[stock], 2))
                                self.assertEqual((p.byte(D + 0x26), p.byte(D + 0x27)), (2, 0x8F if armor else 0x8E))
                                self.assertEqual((p.byte(D + 0x8E + stock), p.byte(D + 0x30)), (2, 1))

    def test_lethal_side_exits_to_death_unless_immune(self):
        for stock in (0, 1):
            for immune in (False, True):
                p = self.active(stock, [(150, 200, 0x3F)], armor=True, immune=immune)
                action(p, True, True)
                self.assertEqual((p.byte(D + 0x7E), p.byte(D + 0x26), p.word(SHOT)), (0, 0, 0))
                self.assertNotIn(0x08DBE4, p.trace)
                self.assertEqual((p.word(D + 2), p.byte(D + 0x27), p.byte(D + 0x30)),
                                 (16, 16, 0) if immune else (12, 128, 128))
                self.assertEqual(p.byte(D + 0x8E + stock), 0 if immune else 2)

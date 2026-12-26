"""X2 USA Flame Stag wall rise and volleys probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import Probe
from test_x2_bank04_hunters import SHOT, fire
from test_x2_bank04_stag import BODY
from test_x2_bank04_stag_rush import body_visit, decision


def _fire(p, rise=True, blocked=True, saved=8, shot=None, player_x=100, trail=()):
    p.put(0x09DD, player_x, 2)
    p.put(0x09E0, 200 if rise else 256, 2)
    p.put(0x09D6, 5 if rise else 12, 2)
    # Match the bytes observed after key $5D is loaded or omit its palette bits as a control.
    p.put(BODY + 54, saved)
    p.put(BODY + 17, 0x61 | saved)
    for n in range(-1, 62 if rise else 117):
        if n == shot:
            # Construct a genuine Buster through the player-shot scan before occupying hostiles.
            target = p.word(0x09DD), p.word(0x09E0)
            fire(p, hp=32)
            p.put(0x09DD, target[0], 2)
            p.put(0x09E0, target[1], 2)
        if n in ((23,) if rise else (0, 54)) and blocked:
            for a in range(0x1318, 0x1518, 64):
                p.put(a, 1)
        p.put(0x7FCD93, int(n in trail))
        body_visit(p, n, "wall" if rise and n == 8 else None)
        yield n, p
        if n == shot or p.word(BODY + 2) in (0x0808, 0):
            return
    raise ValueError("Attack exceeded bound")


def _row(p):
    receiver = next(i for i in p.executed.values() if i.bus == 0x04C0AC)
    children = {0x04C5BC: "RisingFlame", 0x04C634: "FirstShot", 0x04C68B: "SecondShot"}
    return dict(action=p.byte(BODY + 2), substep=p.byte(BODY + 3), timer=p.byte(BODY + 52),
                x256=p.word(BODY + 5) * 256 + p.byte(BODY + 4),
                y256=p.word(BODY + 8) * 256 + p.byte(BODY + 7),
                flags=p.byte(BODY + 15), pose=p.byte(BODY + 23) & 127, ticks=p.byte(BODY + 19),
                row=p.byte(BODY + 40), flash=p.byte(BODY + 53), saved=p.byte(BODY + 54),
                ix=receiver.x, hp=p.byte(BODY + 39), attempted=0xDB1C in p.trace,
                spawn=next((kind for site, kind in children.items() if site in p.trace), None),
                signal=any(pc in p.trace for pc in (0x04C5EF, 0x04C65A, 0x04C6B1)))


def fire_samples(image, rise=True, blocked=True, saved=8):
    """Owner decision at -1. Force a wall at 8 for rise, leave every other terrain probe clear."""
    p = decision(image, 4)
    return {n: _row(p) for n, p in _fire(p, rise, blocked, saved)}


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank04StagFire(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.initial = decision(cls.image, 4)

    def test_x16_reads_saved_palette_alongside_zero_flash_only_on_exhaustion(self):
        for rise, attempts in ((True, (23,)), (False, (0, 54))):
            for blocked in (False, True):
                for saved in (0, 8):
                    q = deepcopy(self.initial)
                    calls = []
                    for n, p in _fire(q, rise, blocked, saved):
                        r = _row(p)
                        wide = blocked and n in attempts
                        if r["attempted"]:
                            calls.append(n)
                        self.assertEqual((r["ix"], r["flash"], r["saved"]), (16 if wide else 8, 0, saved))
                        self.assertEqual(r["row"], 5 if wide and saved else 14)
                        self.assertEqual((p.m, p.ix), (8, 8))
                        self.assertEqual(0xDB31 in p.trace, wide)
                        if wide:
                            self.assertLess(p.trace.index(0xDB31), p.trace.index(0x04C0AC))
                            self.assertLess(p.trace.index(0x04C0AC), p.trace.index(0x08D752))
                            self.assertEqual(p.trace.count(0xDB21), 8)
                            self.assertIsNone(r["spawn"])
                            self.assertFalse(r["signal"])
                    self.assertEqual(tuple(calls), attempts)

    def test_real_buster_on_the_three_allocation_visits(self):
        for rise, shot, xy in ((True, 23, (93, 254)), (False, 0, (100, 259)), (False, 54, (100, 259))):
            for blocked in (False, True):
                for saved in (0, 8):
                    q = deepcopy(self.initial)
                    for n, p in _fire(q, rise, blocked, saved, shot):
                        pass
                    self.assertEqual(n, shot)
                    self.assertEqual((p.word(SHOT + 5), p.word(SHOT + 8)), xy)
                    self.assertEqual((p.byte(SHOT + 48), p.byte(0x1F2F)), (1, 0))
                    path = (0xDB1C, 0x04C0AC, 0x04C0B2, 0x08D752, 0x08D79A, 0x08DA9B)
                    self.assertEqual(tuple(pc for pc in p.trace if pc in path), path)
                    shielded = blocked and saved != 0
                    self.assertEqual((p.byte(BODY + 40), p.byte(BODY + 39), p.byte(BODY + 53)),
                                     (5, 160, 0) if shielded else (14, 159, 59))
                    self.assertEqual(0x04C0CE in p.trace, not shielded)
                    self.assertEqual(0x04C0DA in p.trace, not shielded)

    def test_wall_rise_allocates_once_and_failure_defers_only_one_move(self):
        for player_x in (100, 101):
            for blocked in (False, True):
                q = deepcopy(self.initial)
                q.put(BODY + 62, 1)
                for n, p in _fire(q, True, blocked, player_x=player_x):
                    r = _row(p)
                    self.assertEqual(p.byte(BODY + 62), 1)
                    if n < 0:
                        continue
                    self.assertEqual(p.byte(BODY + 2), 8)
                    vx = 1792 if player_x > 100 else -1792
                    x = 100 + (vx // 256 if n >= 8 else 0)
                    self.assertEqual((r["x256"], r["attempted"]), (x << 8, n == 23))
                    if n < 8:
                        self.assertEqual((r["substep"], p.word(BODY + 26)), (2 if n < 7 else 4, vx & 65535))
                        continue
                    first = 23 + int(blocked)
                    self.assertEqual((p.byte(BODY + 52), r["signal"]), (int(n >= 23), n == first + 21))
                    self.assertEqual(r["y256"], 64320 - 1792 * max(0, min(n - first + 1, 22)))
                    self.assertEqual(p.word(BODY + 26), (-vx & 65535) if n == first + 36 else 0)
                    if n == 23:
                        self.assertEqual((r["flags"], r["ticks"]), (150, 15))
                        self.assertEqual(r["spawn"], None if blocked else "RisingFlame")
                        if not blocked:
                            self.assertEqual((p.word(0x1318), p.word(0x1322), p.word(0x134F)), (1, 0x021A, BODY))
                    if n == first + 20:
                        self.assertEqual((p.word(BODY + 8), r["substep"]), (104, 6))
                    if n == first + 21:
                        self.assertEqual((p.word(BODY + 8), r["substep"]), (97, 10))
                self.assertEqual((n, r["substep"], p.word(BODY + 28)), (59 + int(blocked), 8, 0))

    def test_air_without_a_wall_does_not_change_the_rise_phase(self):
        p = deepcopy(self.initial)
        p.put(0x09D6, 5, 2)
        p.put(0x09E0, 200, 2)
        for n in range(-1, 9):
            body_visit(p, n)
        self.assertEqual((p.word(BODY + 2), p.word(BODY + 32)), (0x0408, 0xD04E))
        self.assertEqual((p.word(BODY + 26), p.word(BODY + 28)), (63744, 1216))
        self.assertIn(0x04C5A1, p.trace)
        self.assertNotIn(0x04C590, p.trace)

    def test_volley_two_stalls_and_final_pose_timing(self):
        for player_x in (100, 101):
            q = deepcopy(self.initial)
            for n, p in _fire(q, False, False, player_x=player_x, trail=(0, 55)):
                r = _row(p)
                self.assertEqual((r["signal"], r["attempted"]), (n in (1, 56), n in (1, 56)))
                if n == 0:
                    self.assertEqual((r["action"], r["substep"], r["ticks"]), (10, 0, 14))
                elif n in (1, 56):
                    slot = 0x1318 if n == 1 else 0x1358
                    self.assertEqual((p.word(slot), p.word(slot + 10), p.word(slot + 55)),
                                     (255, 0x041A if n == 1 else 0x061A, BODY))
                    self.assertEqual((p.word(slot + 5), p.word(slot + 8)), (100, 256))
                    self.assertEqual(bool(p.byte(slot + 17) & 64), player_x > 100)
                    self.assertEqual((r["spawn"], r["substep"]),
                                     ("FirstShot", 2) if n == 1 else ("SecondShot", 6))
                    self.assertEqual(0x08C673 in p.trace, n == 1)
                elif n in (25, 54, 55):
                    self.assertEqual((r["timer"], r["substep"]), (30 if n == 25 else 1, 4))
                elif n >= 76:
                    self.assertEqual((r["timer"], r["flags"], r["substep"]), (116 - n, 164, 8 if n < 116 else 0))
                    self.assertEqual(0x08C673 in p.trace, n == 76)
            self.assertEqual((n, r["action"]), (116, 0))


if __name__ == "__main__":
    unittest.main()

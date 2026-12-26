"""X2 USA. Ascending stage-seven body pass through landing, HUD and battle release."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X
from test_x2_bank08_ostrich_runner import BODY, runner_start, runner_turn, signed


COLUMNS = ("visit step timer x y256 upward right hp frame flags remaining command draws hud battle").split()


def opening_start(image):
    """Use the event and room-ready player fixture, plus the prior controller lock and full player HP."""
    p = runner_start(image, audio=True)
    p.put(0x09D6, 0x0D37, 2)
    p.put(0x1FD1, 16)
    p.put(0x6620, 0)
    p.put(0x0A46, 0x80)
    return p


def limits(p):
    return tuple(p.word(a) for a in (0x1E6E, 0x1E70, 0x1E78, 0x1E7E, 0x1E84, 0x1E86))


def opening_samples(p):
    """t=0 is the first ready actor pass. Submit the real CPU HUD command list before the next pass."""
    for t in range(460):
        requests = runner_turn(p, t)
        calls = tuple(p.trace)
        tracked = p.word(0x1F1F)
        # The runner owns the early call at t=111. Compare only primary commands here.
        command = p.byte(0x9A2) if tracked and p.byte(0x9D3) else 0
        raw = p.byte(BODY + 39)
        p.d = 0
        p.p |= M | X
        p.run(0xD25A, limit=9000)
        io = {a & 65535: v for a, v in p.writes if 0x6000 <= a & 65535 < 0x6630}
        yield dict(visit=t, step=p.byte(BODY + 3), timer=p.byte(BODY + 52), x=p.word(BODY + 5),
                   y256=p.word(BODY + 8) * 256 + p.byte(BODY + 7), upward=signed(p.word(BODY + 28)),
                   right=int(bool(p.byte(BODY + 17) & 64)), hp=p.byte(BODY + 39),
                   frame=p.byte(BODY + 23) & 127, flags=p.byte(BODY + 15), remaining=p.byte(BODY + 19),
                   command=command, draws=calls.count(0x08CB42) if tracked else 0,
                   hud=int(0xD708 in p.trace), battle=int(0x08E91A in calls),
                   raw=raw, tracked=tracked, requests=requests, lock=p.byte(0xA46),
                   room=p.byte(0xA7B), terrain=p.byte(BODY + 43),
                   header=tuple(io.get(0x6626 + i) for i in range(4)),
                   gauges=tuple(io.get(i) for i in (0x6041, 0x6045, 0x6046)),
                   hold_step=int(0x08E8F9 in calls))
        if 0x08E91A in calls:
            return
    raise AssertionError("No battle release from the landing route")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08OstrichOpening(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_stage_seven_complete_opening_and_gauge_submissions(self):
        p = opening_start(self.image)
        data = list(opening_samples(p))

        def transitions(key):
            return [(r["visit"], r[key]) for i, r in enumerate(data) if not i or r[key] != data[i - 1][key]]

        self.assertEqual(len(data), 445)
        self.assertEqual(transitions("step"),
                         [(0, 2), (173, 4), (197, 6), (258, 8), (276, 10), (318, 12), (378, 14), (444, 0)])
        self.assertEqual(transitions("flags"), [(0, 128), (173, 0), (237, 64), (257, 128), (258, 0),
                                                 (275, 128), (276, 0), (297, 64), (298, 0), (317, 128)])
        self.assertEqual(transitions("right"), [(0, 0), (173, 1), (276, 0)])
        self.assertEqual(transitions("terrain"), [(0, 0), (197, 4)])
        for n, r in enumerate(data[173:198]):
            self.assertEqual((r["x"], r["upward"]), (6226, -768 - 64 * n))
            self.assertEqual(r["y256"], 775 * 256 + 768 * n + 32 * n * (n + 1) if n < 24 else 925 * 256)
        self.assertEqual([(r["visit"], r["draws"]) for r in data if r["draws"]],
                         [(t, 1) for t in range(200, 233, 8)])
        self.assertEqual([r["timer"] for r in data[318:]], [*range(60, 0, -1), *([2, 1] * 33), 2])
        self.assertEqual(transitions("hold_step"), [(0, 0), (319, 1), (379, 0)])
        self.assertEqual({(r["frame"], r["remaining"]) for r in data[318:444]}, {(23, 1)})
        self.assertEqual([(r["visit"], r["command"]) for r in data if r["command"]],
                         [(258, 0x71), (298, 0x7B), *((t, 0x15) for t in range(380, 443, 2))])
        self.assertEqual([(r["visit"], r["requests"]) for r in data if r["requests"]],
                         [(0, (0x5E, 0x27)), (444, (0x1A,))])
        self.assertEqual(transitions("tracked"), [(0, 0), (173, BODY)])
        self.assertEqual(transitions("hud"), [(0, 0), (173, 1)])
        self.assertEqual(transitions("header"), [(0, (16, 64, 0, 4)), (173, (24, 96, 0, 6))])
        self.assertEqual(transitions("gauges"), [(0, (None, None, None)), (173, (80, 64, 130)),
                                                  *((378 + 2 * n, (80, 80 - 2 * n, 128)) for n in range(1, 9))])
        for t, r in enumerate(data):
            hp = min(32, max(0, (t - 378) // 2))
            dirty = 128 if 380 <= t <= 442 and t % 2 == 0 else 0
            self.assertEqual((r["raw"], r["hp"]), (hp | dirty, hp), t)
        self.assertEqual(transitions("lock"), [(0, 128), (444, 0)])
        self.assertEqual(transitions("room"), [(0, 0), (444, 128)])
        self.assertEqual(transitions("battle"), [(0, 0), (444, 1)])
        self.assertEqual(limits(p), (4096, 7680, 792, 792, 64, 192))
        self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 2), p.byte(BODY + 3)), (2, 4, 0))
        p.d = 0
        p.p |= M | X
        p.run(0x089428, limit=8000)
        self.assertEqual((p.byte(0xA7B), p.byte(0xA46)), (0, 0))
        runner_turn(p, 445)
        self.assertIn(0x08EB15, p.trace)
        self.assertEqual(p.byte(BODY + 3), 4)

    def fill(self, stage, health, timer, enabled=1):
        p = opening_start(self.image)
        p.d = BODY
        for off, value in ((1, 0), (2, 6), (3, 14), (22, 0x49), (39, health), (52, timer)):
            p.put(BODY + off, value)
        p.put(0x1FAD, stage | 0x0300, 2)
        p.put(0x1F39, enabled)
        p.put(0x0A7D, 0xFF)
        return p

    def test_fill_masks_dirty_and_compares_equality_after_expiry(self):
        p = self.fill(12, 31, 2)
        for raw, left, result in ((31, 1, 0x08E97C), (160, 2, 0x08E919),
                                  (160, 1, 0x08E97C), (160, 2, 0x08E97C)):
            p.run(0x08E8FE, hooks={0x8457: lambda cpu: None})
            self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 52), p.pc), (raw, left, result))
            self.assertEqual((p.d, p.db, p.m, p.ix), (BODY, 6, 8, 8))
        self.assertIn(0x08E91A, p.trace)
        # Deliberately unreachable on the clean opening. These discriminate
        # equality from saturation and an 8-bit decrement from an early exit.
        for hp, timer, after, left in ((33, 1, 0xA2, 2), (8, 0, 8, 255)):
            q = self.fill(7, hp, timer)
            q.run(0x08E8FE)
            self.assertEqual((q.byte(BODY + 39), q.byte(BODY + 52)), (after, left))
            self.assertNotIn(0x08E91A, q.trace)

    def test_release_branches_on_stage_low_byte_and_command_enable(self):
        for stage, bounds in ((7, (4096, 7680, 792, 792)), (12, (0, 3840, 1816, 1816))):
            for enabled in (0, 1):
                p = self.fill(stage, 32, 1, enabled)
                commands = []
                p.run(0x08E8FE, hooks={0x8457: lambda cpu: commands.append(cpu.a & 255)})
                self.assertEqual(commands, [0x1A] if enabled else [])
                self.assertEqual(limits(p), (*bounds, 64, 192))
                self.assertEqual((p.byte(0x0A7B), p.byte(0x0A7D), p.byte(0x0A46)), (128, 95, 0))
                self.assertEqual((p.d, p.db, p.m, p.ix), (BODY, 6, 8, 8))
                self.assertEqual([pc for pc in p.trace if pc in
                                  (0x08E91A, 0x08E949, 0x08DD02, 0x08C690, 0x08E970)],
                                 [0x08E91A, 0x08E949, 0x08DD02, 0x08C690, 0x08E970])


if __name__ == "__main__":
    unittest.main()

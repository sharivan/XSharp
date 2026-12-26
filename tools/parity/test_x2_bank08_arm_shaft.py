"""X2 USA. Run the arm transitions with raw input inside the first stage-12 shaft."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_bank01_buster import SHOT
from test_x2_bank08_stored_air import D, signed
from test_x2_crab_rematch import play, select, start


SCENARIOS = [(s, left, mode) for s in (0, 1) for left in (0, 1) for mode in (0, 1, 2)]
NATIVE = ("t x y vx vy facing first second state script remaining weapon pose action step raw "
          "contact previous request count rootX rootY shotFacing saved material fallback").split()


def sample(p, t, raw):
    pending = p.byte(D + 0x59)
    play(p, raw)
    actor = p.byte(D + 2)
    state = actor if actor in (16, 18, 78, 80) else 0
    live = p.byte(SHOT) != 0
    queued = 0x08B034 in p.trace or 0x08B047 in p.trace
    if queued and p.byte(D + 0x59) and live:
        raise ValueError("First slot already in use on the request visit")
    if pending:
        admission = 0x08B79A if 0x089A99 in p.trace else 0x08B6E7
        chain = (0x08962F, admission, 0x00DB02, 0x08B837, 0x00D0A0)
        times = [p.trace.index(pc) for pc in chain]
        if times != sorted(times) or not live or p.byte(D + 0x59):
            raise ValueError("Expected the pending request to survive into the next weapon pass")
    return dict(t=t, x=p.word(D + 5) * 256 + p.byte(D + 4), y=p.word(D + 8) * 256 + p.byte(D + 7),
                vx=signed(p.word(D + 26)), vy=-signed(p.word(D + 28)), facing=p.byte(D + 0x69),
                first=p.byte(D + 0x8E), second=p.byte(D + 0x8F), state=state, script=p.word(D + 20),
                remaining=p.byte(D + 19), weapon=p.byte(SHOT + 10) if live else 0,
                pose=p.byte(SHOT + 60) if live else 0, action=actor, step=p.byte(D + 3), raw=raw,
                contact=p.byte(D + 0x2B), previous=p.byte(D + 0x5E), request=p.byte(D + 0x59),
                count=p.byte(D + 0x35), rootX=p.word(SHOT + 5) if live else 0, rootY=p.word(SHOT + 8) if live else 0,
                shotFacing=p.byte(SHOT + 17) & 64 if live else 0, saved=p.byte(D + 0x4F),
                material=p.byte(D + 0x2D), fallback=int(queued))


def shaft_samples(image):
    """Fork only at input boundaries. No change to movement, timer, stock or wall state."""
    p = select(image)
    start(p)
    for _ in range(40):
        play(p)
    p.put(0x1FD0, 2)
    for _ in range(126):
        play(p, 0x4000)
    records = {}
    for stock in (0, 1):
        if stock:
            # Finish the 141-visit hold and release the first stock standing still.
            for _ in range(15):
                play(p, 0x4000)
            for _ in range(42):
                play(p)
        charge = 0 if stock else 0x4000
        seed = deepcopy(p)
        base = [sample(seed, -15, charge)]
        for left, side in enumerate((0x0100, 0x0200)):
            for run in (12, 14):
                q = deepcopy(seed)
                rows = base.copy()
                for t in range(-14, 0):
                    raw = charge
                    if t >= -run:
                        raw |= side | (0x8000 if t < -1 else 0)
                    rows.append(sample(q, t, raw))
                for mode in ((0,) if run == 12 else (1, 2)):
                    trial = deepcopy(q)
                    trace = rows.copy()
                    for t in range(9):
                        raw = 0x4000 if stock and t == 0 else 0
                        raw |= side if mode == 2 else 0x8000 if t else 0
                        trace.append(sample(trial, t, raw))
                    records[stock, left, mode] = trace
    return records


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08ArmShaft(unittest.TestCase):
    def test_air_shot_jump_or_slide_from_the_same_pad_prefix(self):
        for (stock, left, mode), rows in shaft_samples(load_game("X2")).items():
            with self.subTest(stock=stock, left=left, mode=mode):
                r = {v["t"]: v for v in rows}
                self.assertEqual((r[-15]["x"], r[-15]["y"]), (128 * 256, 943 * 256))
                self.assertEqual((r[-1]["first"], r[-1]["second"]), (1 - stock, 1))
                self.assertEqual((r[0]["action"], r[0]["step"], r[0]["script"]),
                                 (80, 2, 0xA3C8) if stock else (78, 2, 0xA3A0))
                self.assertEqual(r[-1]["x"], 32768 + (-376 if left else 376) * (13 if mode else 11))
                self.assertEqual(r[0]["vy"], 64 if stock else 128)
                self.assertEqual(r[0]["vx"], (-376 if left else 376) if stock or mode == 2 else 0)
                shot = next(v for v in rows if v["weapon"])
                tick = (7 + stock, 2, 6 + stock)[mode]
                self.assertEqual((shot["t"], shot["weapon"], shot["pose"], shot["count"]),
                                 (tick, 29 if stock else 3 if mode else 1, (120 + stock * 12, 54, 48)[mode],
                                  3 if stock else 1))
                use_right = not left or stock and mode == 1
                self.assertEqual(shot["shotFacing"], 64 if use_right else 0)
                self.assertEqual((shot["rootX"], shot["rootY"]),
                                 (((87 if left else 168), 911),
                                  ((123 if stock else 93) if left else 162, 894 - stock),
                                  ((84 if left else 171), 894))[mode])
                self.assertEqual((shot["first"], shot["second"]), (0, 1 - stock))
                self.assertEqual([v["t"] for v in rows if v["request"]], [tick - 1] if mode else [])
                if not mode:
                    self.assertFalse(any(v["fallback"] for v in rows))
                    continue
                req = r[tick - 1]
                self.assertEqual((req["request"], req["fallback"], req["action"], req["weapon"]),
                                 (6 if stock else 8, 1, 16 if mode == 1 else 18, 0))
                self.assertEqual((req["first"], req["second"]), (0, 1 - stock))
                if mode == 1:
                    self.assertEqual(req["saved"], 64 if use_right else 0)
                    self.assertEqual((r[6]["vx"], r[6]["vy"]), (-376 if use_right else 376, -1363))
                else:
                    self.assertEqual((r[tick - 2]["contact"], req["previous"], req["material"]),
                                     (2 if left else 1, 2 if left else 1, 0x3B))
                    self.assertEqual((shot["action"], shot["step"]), (8, 0))

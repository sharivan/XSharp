"""X2 US, Wheel Gator from checkpoint 3 with the starting Buster.

The CSV contains button intervals only. There are no position, clock,
health or RNG corrections after checkpoint setup. Exercise the posted
palette task on its own stack, sharing WRAM with the stage.
"""

from copy import deepcopy
import csv
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

ROOT = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_probe import Probe
from test_x2_gator_wave import BODY, PLAYER, load_game, play, prefix


def gamepad():
    masks = {"Right": 0x100, "Left": 0x200, "Jump": 0x8000, "Shot": 0x4000}
    words = [0] * 8267
    with (ROOT / "docs/parity/x2-gator-input.csv").open(newline="", encoding="utf-8") as stream:
        for row in csv.DictReader(stream):
            key = masks[row["button"]]
            start, end, period, hold = (int(row[k]) for k in ("start", "end", "period", "hold"))
            if not (0 <= start <= end < len(words) and 0 < hold <= period):
                raise ValueError(row)
            for t in range(start, end + 1):
                if (t - start) % period < hold:
                    words[t] |= key
    return words


class DefeatTask(Probe):
    """Dispatch only the posted task at $50 after the gameplay visit."""

    def __init__(self, game):
        super().__init__(game.image, db=6, m=8, ix=8)
        self._ram = game._ram
        self.frames = []
        self.s = game.s

    def _call_stack(self):
        return self.frames

    def advance(self):
        self.x = 0x20
        self.run(0x810A, stop={0x8118}, limit=200000)


def transfers(p, keys):
    """Record the direct pages that actually advanced the transfer cursor."""
    owners = []
    write = p._write

    def watch(address, value, bits):
        if (address & 65535) == 0x1F38 and p.d not in owners:
            owners.append(p.d)
        write(address, value, bits)

    # play() wraps this observer and removes the instance hook on return.
    p._write = watch
    play(p, keys)
    return tuple(owners)


# t is the visit, +$27 for each actor, then X's +$57, +$58 and hurt action.
BITE = {
    4905: (12, 10, 66, 0, False), 4906: (12, 10, 0, 2, False),
    4994: (12, 10, 88, 6, False), 4995: (12, 10, 88, 0, False),
    4997: (12, 10, 0, 2, False), 5031: (12, 10, 34, 4, False),
    5105: (12, 10, 108, 6, False), 5128: (12, 8, 108, 0, False),
}
NO_JUMP = {
    5276: (9, 8, 15, 2, False), 5277: (9, 8, 16, 2, True),
    5307: (9, 8, 46, 4, False), 5367: (9, 7, 27, 4, False),
    5368: (6, 7, 28, 4, False), 5369: (6, 7, 29, 4, True),
}
UPLOADS = {
    5257: (BODY,), 5258: (PLAYER, 0x10D8), 5259: (0x10D8,),
    6348: (0x10D8,), 6349: (PLAYER,), 6350: (BODY,),
}


def contact(p):
    return (p.byte(PLAYER + 39), p.byte(BODY + 39), p.byte(PLAYER + 87),
            p.byte(PLAYER + 88), p.byte(PLAYER + 2) == 14)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class GatorPlaythrough(unittest.TestCase):
    def check_drill_contact(self, p, pad):
        # Same state as the winning route. Only release the movement buttons.
        for t in range(5254, 5370):
            play(p, pad[t] & 0x4000)
            if t in NO_JUMP:
                self.assertEqual(NO_JUMP[t], contact(p), t)
            if t in (5276, 5368):
                self.assertIn(0x08D969, p.trace)
                self.assertEqual(1, p.byte(PLAYER + 0x30))
            if t in (5277, 5369):
                self.assertLess(p.trace.index(0x08BC2F if t == 5277 else 0x08BC79),
                                p.trace.index(0x08C664))
            if t == 5367:
                self.assertIn(0x0895F7, p.trace)
                self.assertNotIn(0x08D969, p.trace)

    def test_starting_buster_to_room_clear_and_departure(self):
        pad = gamepad()
        self.assertEqual(pad[:540], [0x100 if 20 <= t <= 97 else 0 for t in range(540)])
        p, _ = prefix(load_game("X2"), lambda *_: None, 540)
        task = DefeatTask(p)
        motion, charge, departure = hashlib.sha256(), hashlib.sha256(), hashlib.sha256()
        clocks = hashlib.sha256()

        def position(slot, axis):
            return p.word(slot + axis) * 256 + p.byte(slot + axis - 1)

        for t in range(539, len(pad)):
            if t == 5254:
                self.check_drill_contact(deepcopy(p), pad)
            if t in UPLOADS:
                self.assertEqual(UPLOADS[t], transfers(p, pad[t]), t)
            elif t > 539:
                play(p, pad[t])
            if p.byte(0x50):
                task.advance()
            if t in BITE:
                self.assertEqual(BITE[t], contact(p), t)
            if t == 4995:
                self.assertIn(0x08BCA8, p.trace)
                self.assertNotIn(0x08B81E, p.trace)
            if t == 5106:
                self.assertIn(0x08B81E, p.trace)
            if t in (6348, 6349, 6350):
                self.assertEqual(0x03BD7E in p.trace, t == 6350)
            self.assertEqual(t < 7235, bool(p.byte(BODY + 39)), t)
            self.assertEqual(t < 7879, bool(p.byte(BODY)), t)
            self.assertEqual(4 if t < 7879 else 8 if t < 8266 else 10, p.byte(0xD2), t)
            if t >= 7879:
                self.assertEqual(480 - (t - 7879), p.word(0xD6), t)
            player = position(PLAYER, 5), position(PLAYER, 8), p.byte(PLAYER + 39)
            speed = p.word(PLAYER + 26), p.word(PLAYER + 28)
            if t <= 7235:
                # The engine keeps both sheets in one atlas.
                group = p.byte(BODY + 22)
                self.assertIn(group, (0x61, 0x62), t)
                frame = (p.byte(BODY + 23) & 127) + (41 if group == 0x62 else 0)
                motion.update(struct.pack("<HHIIHIIHHHHHHHH", p.byte(0x09CC), p.word(0x09D6),
                                          *player, position(BODY, 5), position(BODY, 8), p.byte(BODY + 39),
                                          frame, p.byte(0x1F54), p.word(0x1E9D),
                                          p.word(BODY + 26), p.word(BODY + 28), *speed))
                charge.update(bytes((p.byte(PLAYER + 87), p.byte(PLAYER + 88))))
            else:
                departure.update(struct.pack("<IIHHH", *player, *speed))
                clocks.update(struct.pack("<HHH", p.byte(0x09CC), p.word(0x09D6), p.word(0x1E9D)))
                self.assertEqual((108, 0), (p.byte(PLAYER + 87), p.byte(PLAYER + 88)), t)
                remaining = 7296 - t if t <= 7296 else 7878 - t if 7818 <= t <= 7878 else 0
                self.assertEqual(remaining, p.byte(BODY + 52), t)
                self.assertEqual(0x03EA92 in p.trace, not 7237 <= t <= 7296, t)
                self.assertEqual(0x08CB57 in p.trace, t <= 7879, t)
                if t in (7236, 7818, 7879, 7880):
                    self.assertIn({7236: 0x2ABFF5, 7818: 0x2AC05C, 7879: 0x00993A, 7880: 0x0099E8}[t], p.trace)

        self.assertEqual("5ebea83981ea7e4d1bc9daae62203de9613a30d6257e0de933e4dd3d89a6d1d1", motion.hexdigest())
        self.assertEqual("6636950a0bcca0247a1d95dddedf7c90a7b44d6e982294d82fe8720144487a77", charge.hexdigest())
        self.assertEqual("f7c2eb2d9a6a89584ada733d7e47c7197b672966acccf3087759f3dcfa3d697c", departure.hexdigest())
        self.assertEqual("5347bd9ec2c3d302beca575fbdcd37703802cbeca988bbf272f9b0a9d5c7242f", clocks.hexdigest())


if __name__ == "__main__":
    unittest.main()

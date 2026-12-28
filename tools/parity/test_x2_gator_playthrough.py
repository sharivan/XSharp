"""X2 US, Wheel Gator from checkpoint 3 with the starting and upgraded Buster.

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


def gamepad(*, full_armor=False):
    masks = {"Right": 0x100, "Left": 0x200, "Jump": 0x8000, "Shot": 0x4000}
    words = [0] * (9369 if full_armor else 8267)
    files = ["x2-gator-input.csv"]
    if full_armor:
        files.append("x2-gator-full-armor-input.csv")
    for file in files:
        rows = (ROOT / "docs/parity" / file).read_text(encoding="utf-8").splitlines()
        for row in csv.DictReader(rows):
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
ARM_UPLOADS = {
    6548: (PLAYER,), 6549: (PLAYER,), 6550: (0x10D8,), 6551: (0x10D8,), 6552: (0x1318,),
    6745: (BODY,), 6746: (PLAYER,), 6747: (BODY,), 6750: (PLAYER,), 6751: (BODY,),
    6752: (PLAYER,), 6766: (PLAYER,), 6767: (BODY,), 6768: (PLAYER,),
    7359: (PLAYER,), 7360: (BODY,), 7379: (PLAYER,), 7380: (BODY,), 7381: (PLAYER,),
}


def contact(p):
    return (p.byte(PLAYER + 39), p.byte(BODY + 39), p.byte(PLAYER + 87),
            p.byte(PLAYER + 88), p.byte(PLAYER + 2) == 14)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class GatorPlaythrough(unittest.TestCase):
    def check_startup_turn(self, p):
        # Leave the left wall and let the walk-resume timer expire.
        for t in range(931, 966):
            play(p, 0x100 if t <= 945 else 0)
        for key, sign in ((0x100, 1), (0x200, -1)):
            trial = deepcopy(p)
            x = p.word(PLAYER + 5) * 256 + p.byte(PLAYER + 4)
            for age in range(7):
                play(trial, key if age == 0 else key ^ 0x300)
                speed = 0 if age == 0 else sign * 256 if age <= 5 else -sign * 376
                if age != 5:
                    x += speed
                self.assertEqual((2, 0) if age == 0 else (2, 2) if age < 5 else (4, 0) if age == 5 else (4, 2),
                                 (trial.byte(PLAYER + 2), trial.byte(PLAYER + 3)), age)
                self.assertEqual(x, trial.word(PLAYER + 5) * 256 + trial.byte(PLAYER + 4), age)
                self.assertEqual(speed & 65535, trial.word(PLAYER + 26), age)
                self.assertEqual(64 if (sign > 0) == (age == 0) else 0, trial.byte(PLAYER + 0x69), age)
                if 1 <= age <= 5:
                    self.assertEqual(81, trial.byte(PLAYER + 23), age)
                if age == 1:
                    self.assertIn(0x08975A, trial.trace)
                if age == 6:
                    self.assertIn(0x0897BA, trial.trace)

    def check_stored_shot(self, p, pad):
        # Branch before the grab. Keep charging until the selected release
        # visit, including the one on which the boss releases the player.
        for t in range(1129, 1277):
            if t in (1270, 1275, 1276):
                branch = deepcopy(p)
                play(branch, pad[t])
                self.assertEqual(t < 1276, bool(branch.byte(0x1F54)), t)
                self.assertIn(0x08BCD8, branch.trace)
                self.assertNotIn(0x08B81E, branch.trace)
                self.assertEqual((t - 1130, 0, 0, 1),
                                 tuple(branch.byte(PLAYER + a) for a in (0x57, 0x58, 0x8E, 0x8F)), t)
            play(p, pad[t] | 0x4000)

    def check_pinned_fall(self, p, pad):
        # Skip the first escape. The equipped recoil row expires in the
        # jaws, leaving four movement visits before the next grip.
        for t in range(1129, 1304):
            play(p, pad[t] & ~0x300)
        for key, recoil, steering, fx in ((0, -138, 0, 80), (0x100, 138, 376, 192), (0x200, 138, -376, 0)):
            trial = deepcopy(p)
            for t in range(1304, 1333):
                play(trial, key)
                self.assertEqual(15 if t < 1305 else 14, trial.byte(PLAYER + 39), t)
                self.assertEqual(1, trial.byte(0x1F54), t)
                if t == 1306:
                    self.assertEqual((recoil & 65535, 256), (trial.word(PLAYER + 26), trial.word(PLAYER + 28)))
                if 1326 <= t <= 1332:
                    action, image = ((14, 77) if t == 1326 else (8, 25) if t < 1331 else
                                     (8, 26) if t == 1331 else (22, 51))
                    self.assertEqual((action, image), (trial.byte(PLAYER + 2), trial.byte(PLAYER + 23) & 127), t)
                if t in (1331, 1332):
                    self.assertEqual((fx, 128, steering & 65535, 64256),
                                     (trial.byte(PLAYER + 4), trial.byte(PLAYER + 7),
                                      trial.word(PLAYER + 26), trial.word(PLAYER + 28)), t)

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
        self.check_room(full_armor=False)

    def test_full_armor_to_room_clear_and_departure(self):
        self.check_room(full_armor=True)

    def check_room(self, *, full_armor):
        pad = gamepad(full_armor=full_armor)
        defeat = 8337 if full_armor else 7235
        clear = defeat + 644
        uploads = ARM_UPLOADS if full_armor else UPLOADS
        self.assertEqual(pad[:540], [0x100 if 20 <= t <= 97 else 0 for t in range(540)])
        p, _ = prefix(load_game("X2"), lambda *_: None, 540, armor=15 if full_armor else 0)
        task = DefeatTask(p)
        motion, charge, departure = hashlib.sha256(), hashlib.sha256(), hashlib.sha256()
        clocks = hashlib.sha256()

        def position(slot, axis):
            return p.word(slot + axis) * 256 + p.byte(slot + axis - 1)

        for t in range(539, len(pad)):
            if t == 931:
                self.check_startup_turn(deepcopy(p))
            if full_armor and t == 1129:
                self.check_stored_shot(deepcopy(p), pad)
                self.check_pinned_fall(deepcopy(p), pad)
            if not full_armor and t == 5254:
                self.check_drill_contact(deepcopy(p), pad)
            if t in uploads:
                self.assertEqual(uploads[t], transfers(p, pad[t]), t)
            elif t > 539:
                play(p, pad[t])
            if p.byte(0x50):
                task.advance()
            if full_armor:
                if t == 1745:
                    self.assertEqual((14, 26, 58, 4, True), contact(p))
                    self.assertLess(p.trace.index(0x08BC79), p.trace.index(0x08C664))
                if t == 1776:
                    self.assertIn(0x08B81E, p.trace)
                    self.assertEqual((14, 26, 88, 0, False), contact(p))
                if t == 1788:
                    self.assertEqual((14, 24, 88, 0, False), contact(p))
                if 6549 <= t <= 6556:
                    self.assertEqual(49 if t < 6555 else 50, p.byte(PLAYER + 23) & 127, t)
                if 6678 <= t <= 6681:
                    self.assertIn(0x03BCF1, p.trace)
                    self.assertEqual(t == 6681, 0x03BCF3 in p.trace)
                    self.assertEqual(0 if t == 6681 else 1, p.byte(0x1F55), t)
                if t in (6071, 6072, 6073, 6084, 6085, 6099, 6100):
                    expected = {
                        6071: (22, 1005776, 378751, 0, 0),
                        6072: (14, 1005776, 378751, 138, 256),
                        6073: (14, 1005658, 378815, 138, 192),
                        6084: (14, 1005640, 378879, 138, 65024),
                        6085: (22, 1005640, 378623, 138, 65024),
                        6099: (22, 1005640, 375039, 138, 65024),
                        6100: (8, 1005264, 375103, 65160, 65472),
                    }
                    self.assertEqual(expected[t], (p.byte(PLAYER + 2), position(PLAYER, 5), position(PLAYER, 8),
                                                  p.word(PLAYER + 26), p.word(PLAYER + 28)), t)
            elif t in BITE:
                self.assertEqual(BITE[t], contact(p), t)
            if not full_armor and t == 4995:
                self.assertIn(0x08BCA8, p.trace)
                self.assertNotIn(0x08B81E, p.trace)
            if not full_armor and t == 5106:
                self.assertIn(0x08B81E, p.trace)
            if not full_armor and t in (6348, 6349, 6350):
                self.assertEqual(0x03BD7E in p.trace, t == 6350)
            self.assertEqual(t < defeat, bool(p.byte(BODY + 39)), t)
            self.assertEqual(t < clear, bool(p.byte(BODY)), t)
            self.assertEqual(4 if t < clear else 8 if t < clear + 387 else 10, p.byte(0xD2), t)
            if t >= clear:
                self.assertEqual(480 - (t - clear), p.word(0xD6), t)
            player = position(PLAYER, 5), position(PLAYER, 8), p.byte(PLAYER + 39)
            speed = p.word(PLAYER + 26), p.word(PLAYER + 28)
            if t <= defeat:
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
                self.assertEqual((80 if full_armor else 108, 0), (p.byte(PLAYER + 87), p.byte(PLAYER + 88)), t)
                remaining = defeat + 61 - t if t <= defeat + 61 else clear - 1 - t if clear - 61 <= t < clear else 0
                self.assertEqual(remaining, p.byte(BODY + 52), t)
                self.assertEqual(0x03EA92 in p.trace, not defeat + 2 <= t <= defeat + 61, t)
                self.assertEqual(0x08CB57 in p.trace, t <= clear, t)
                if t in (defeat + 1, clear - 61, clear, clear + 1):
                    self.assertIn({defeat + 1: 0x2ABFF5, clear - 61: 0x2AC05C, clear: 0x00993A,
                                   clear + 1: 0x0099E8}[t], p.trace)

        if full_armor:
            self.assertEqual("872f04ec1f81feb3d0a793fe8d7061c277c8e241c0a0b1eede2d6cc8522c974b", motion.hexdigest())
            self.assertEqual("052b9e28fb67980a647c0e56a10adec31f09eae1da82352f18b306906100400c", charge.hexdigest())
            self.assertEqual("d8eee102e4c6ac93100e7fc0a58d0045de9f56ce965aeb986b1c8a7d938541e7", departure.hexdigest())
            self.assertEqual("02ddf0b0fa095882d3be5e4508c977f66f5e3ff03369fe2bfcfbb2082805fc5d", clocks.hexdigest())
            return

        self.assertEqual("5ebea83981ea7e4d1bc9daae62203de9613a30d6257e0de933e4dd3d89a6d1d1", motion.hexdigest())
        self.assertEqual("6636950a0bcca0247a1d95dddedf7c90a7b44d6e982294d82fe8720144487a77", charge.hexdigest())
        self.assertEqual("f7c2eb2d9a6a89584ada733d7e47c7197b672966acccf3087759f3dcfa3d697c", departure.hexdigest())
        self.assertEqual("5347bd9ec2c3d302beca575fbdcd37703802cbeca988bbf272f9b0a9d5c7242f", clocks.hexdigest())


if __name__ == "__main__":
    unittest.main()

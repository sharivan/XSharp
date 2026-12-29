"""B99. Isolate ordinary X2 pickups at three real airborne contact boundaries."""
from copy import deepcopy
from hashlib import sha256
import json
import os
from pathlib import Path
import unittest

from annotated_routines import ROOT, load_game
from test_x2_bank01_pickups import foreground
from test_x2_health_stance import ITEM, PLAYER, body, fields, visit


BASIC = "Basic Movements"
BURNER = "Moth Stage (begin with burner)"
NEONS = "Moth Stage (begin with neons)"
CONTACT = {BASIC: 3705, BURNER: 610, NEONS: 686}
FILES = (BASIC, BURNER, NEONS, "Gap Jumps", "Gator Capsule", "Stag Final Climb",
         "Moth Stage (reaching the capsule)", "Moth Stage (capsule)", "Moth Stage (slope jumps)")
LOW = 8192


def recordings(root):
    """Pin each low-WRAM file by the local Linux audit. Retain only the three short windows."""
    receipt = json.loads((ROOT / "docs/parity/cloud-reviews/linux-wram.json").read_bytes())
    rows = {r["lowWramSha256"]: r for r in receipt["recordings"] if r["game"] == "X2"}
    windows = {}
    for name in FILES:
        data = (root / name / "scene-memory.bin").read_bytes()
        row = rows.pop(sha256(data).hexdigest().upper())
        if len(data) != row["samples"] * LOW or row["lagAfterInput"]:
            raise ValueError(f"Unexpected samples for {name}")
        # A hold entered before sample zero would evade a search for just the request.
        held = [i for i, pos in enumerate(range(0, len(data), LOW))
                if data[pos + 0x09DA] == 0x18 or data[pos + 0x0A7B] == 0x98 or data[pos + 0x0A46] == 1]
        # The capsule lock uses bit seven of the same byte.
        if data[0x0A46::LOW].count(128) != (398 if name == "Moth Stage (reaching the capsule)" else 0):
            raise ValueError("Changed secondary control flag")
        contact = CONTACT.get(name)
        expected = [] if contact is None else list(range(contact, contact + 90))
        if held != expected:
            raise ValueError(f"Unexpected active pickup window in {name}")
        if contact is not None:
            window = {i: data[(contact+i)*LOW:(contact+i+1)*LOW] for i in range(-1, 91)}
            if window[0][ITEM + 10] != 11 or window[-1][0x09FF] != window[-1][0x1FD1]:
                raise ValueError("Expected a permanent pickup at full HP")
            windows[name] = window
    if rows:
        raise ValueError("Unaudited X2 recording")
    return windows


def held(frame):
    return int.from_bytes(frame[PLAYER + 0x36:PLAYER + 0x38], "little")


def position(p, base):
    return p.byte(PLAYER + base) + 256 * p.word(PLAYER + base + 1)


def motion(before, after):
    return (*fields(after, 2, 3, 0x17, 0x13),
            *(position(after, i) - position(before, i) for i in (4, 7)))


def sample_pair(p, window, index):
    """Change only the preceding and current mapped buttons at the same first free visit."""
    q = deepcopy(p)
    q.put(PLAYER + 0x36, held(window[index-1]), 2)
    visit(q, held(window[index]))
    return q


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR") and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Requires the X2 USA image and the pinned Linux low-WRAM captures")
class AirborneRecovery(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.windows = recordings(Path(os.environ["XSHARP_TEST_SCENE_DIR"]))
        image = load_game("X2")
        cls.starts = {}
        for name, window in cls.windows.items():
            p = foreground(image, window[-1][0x1FAD])
            p._ram.update({0x7E0000+i: v for i, v in enumerate(window[-1])})
            cls.starts[name] = p

    def test_unmodified_boundary_controls_match_all_192_player_bytes(self):
        # Two independent one-pass checks per movie. No claim to replay the 89 intervening visits here.
        for name, window in self.windows.items():
            for i in (0, 90):
                p = deepcopy(self.starts[name])
                p._ram.update({0x7E0000+j: v for j, v in enumerate(window[i-1])})
                visit(p, held(window[i]))
                self.assertEqual(bytes(fields(p, *range(192))), window[i][PLAYER:PLAYER+192], (name, i))
                self.assertIn(0x08DC64 if i == 0 else 0x08962B, p.trace)

    def recover(self, name, amount, missing):
        """Fork only HP and the two selector bytes of the supported slot before contact."""
        p = deepcopy(self.starts[name])
        window = self.windows[name]
        hp = p.byte(0x1FD1) - missing
        p.put(0x09FF, hp)
        p.put(ITEM + 10, 2)
        p.put(ITEM + 11, int(amount == 2))
        visit(p, held(window[0]))
        self.assertIn(0x01D5EE, p.trace)
        self.assertIn(0x08DC64, p.trace)
        self.assertEqual(fields(p, 0x6A, 0xA6), tuple(window[0][PLAYER+2:PLAYER+4]))
        self.assertEqual(fields(p, 0x17, 0x13), (window[0][0x09EF], window[0][0x09EB]))
        self.assertEqual(position(p, 4), int.from_bytes(window[0][0x09DC:0x09DF], "little"))
        self.assertEqual(position(p, 7), int.from_bytes(window[0][0x09DF:0x09E2], "little"))
        stopped = body(p)
        release = 4 * min(amount, missing) + 1
        for i in range(1, release + 1):
            visit(p, held(window[i]))
            self.assertIn(0x08A734, p.trace)
            self.assertEqual(p.word(0x09DA), 0x18)
            self.assertEqual(body(p), stopped)
            self.assertEqual(p.byte(0x09FF) & 127, hp + i // 4)
            self.assertEqual(0x01D64D in p.trace, i % 4 == 0)
            self.assertEqual(0x08DC9C in p.trace, i == release)
        self.assertEqual((p.byte(0x0A7D) & 128, p.byte(0x0A7B)), (128, p.byte(0x0A42) | 128))
        return p

    def test_small_and_large_against_the_mapped_input_pair_at_each_gate(self):
        differences, changed_input = [], []
        for name, window in self.windows.items():
            for amount, missing in [(8, n) for n in range(1, 9)] + [(2, 1), (2, 8)]:
                n = min(amount, missing)
                tag = name, amount, n
                before = self.recover(name, amount, missing)
                early, other = 4*n + 2, 5*n
                normal = deepcopy(before)
                visit(normal, held(window[early]))
                shifted = sample_pair(before, window, other)
                self.assertIn(0x08962B, normal.trace)
                self.assertIn(0x08962B, shifted.trace)
                self.assertEqual(normal.byte(0x09FF) & 127, before.byte(0x09FF) & 127)
                if normal.word(0x0A0E) != shifted.word(0x0A0E):
                    changed_input.append(tag)
                result = motion(before, normal)
                if name == BASIC:
                    self.assertEqual(result, (
                        6 if n < 4 else 8, 2, 0x99, 3,
                        -885 if n <= 2 else 885 if n == 8 else 0, -83 if n < 4 else -1472,
                    ), tag)
                elif name == BURNER:
                    self.assertEqual(result, (0x5E, 1, 0x38, 2, 1141, 0), tag)
                else:
                    self.assertEqual(result, (8, 2, 0x1B, 2, 885 if n <= 2 else 0, 128), tag)
                charge = (0x57, 0x58, 0x50, 0xA5)
                if (result, fields(normal, *charge)) != (motion(before, shifted), fields(shifted, *charge)):
                    differences.append(tag)
                    if name == BASIC and n == 7:
                        self.assertEqual(motion(before, shifted), (8, 2, 0x99, 3, 885, -1472))
                    elif name == BASIC and n == 8:
                        self.assertEqual(motion(before, shifted), (6, 2, 0x22, 3, 885, -83))
                    else:
                        self.assertEqual(motion(before, shifted), result)
                        self.assertEqual(fields(normal, *charge), (134, 6, 255, 11))
                        self.assertEqual(fields(shifted, *charge), (133, 0, 255, 10))
        self.assertEqual(changed_input, [(BASIC, 8, 7), (BASIC, 8, 8), (BURNER, 8, 5), (NEONS, 8, 6)])
        self.assertEqual(differences, [(BASIC, 8, 7), (BASIC, 8, 8), (NEONS, 8, 6)])

    def test_jump_and_shot_have_separate_effects_at_the_later_basic_input(self):
        p = self.recover(BASIC, 8, 8)
        window = self.windows[BASIC]
        self.assertEqual([held(window[i]) for i in (33, 34, 39, 40)], [0x100, 0x100, 0x180, 0xC180])
        for jump in (0, 0x8000):
            for shot in (0, 0x4000):
                q = deepcopy(p)
                q.put(0x0A0E, 0x180, 2)
                visit(q, 0x180 | jump | shot)
                self.assertIn(0x08987E if jump else 0x089878, q.trace)
                self.assertEqual(0x089853 in q.trace, bool(shot))
                self.assertEqual(0x08D261 in q.trace, not jump)
                self.assertEqual(motion(p, q), (6 if jump else 8, 2, 0x22 if shot else 0x99,
                                                3, 885, -83 if jump else -1472))
                self.assertEqual(q.byte(0x0A28), 15 if shot else 255)


if __name__ == "__main__":
    unittest.main()

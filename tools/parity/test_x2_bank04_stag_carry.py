"""X2 USA Flame Stag rematch. Follow the two player captures and the slam."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from test_x2_bank04_stag import BODY
from test_x2_crab_rematch import play, select, start, transfer, world


def _ready(image):
    p = select(image)
    # Start at the hub with full HP. Default controls, no changes to the
    # selector or actors after the hub loads. B is released before t70.
    p.put(0x1FB4, 1)
    p.put(0x09FF, 16)
    start(p)
    p.hub = world(p)
    p.pad = []
    for t in range(180):
        play(p, 0 if t < 40 else 0x8200 if t < 70 else 0x0200)
        if 0x2AF06E in p.trace or 0x2AF0DB in p.trace:
            p.pad.append((t, world(p), p.byte(0x1FB4), p.word(0x1552)))
        if p.byte(0xD2) != 4:
            break
    if (p.byte(0x1FB4), p.byte(0xD2)) != (5, 14):
        raise AssertionError("Missed the hub pad")
    p.handoff = transfer(p)
    p.map_entry = p.word(BODY + 10), p.word(BODY + 5), p.word(BODY + 8), p.word(0x1E78)
    for t in range(760):
        play(p)
        if p.byte(BODY + 1) == 2 and p.word(BODY + 2) == 0:
            p.decision = t, world(p), p.word(BODY + 5), p.word(BODY + 8), p.byte(0x09FF)
            return p
    raise AssertionError("No decision after the wall jump")


def _sample(p):
    watched = {0x00998A, 0x00CE8C, 0x08A632, 0x089428, 0x08A726, 0x08A72E, 0x08A731, 0x0899D6, 0x089A01, 0x08BE74,
               0x04C7B9, 0x04C7CE, 0x04C804, 0x04C838, 0x04C848, 0x04C8B7, 0x04C8E3,
               0x04C90C, 0x04CB51, 0x04CB5B, 0x04CB78, 0x08DBAC, 0x08DC3C, 0x08DBE4,
               0x08DFB2, 0x04C86E, 0x04C877, 0x04C858, 0x04C88E, 0x04C8A8, 0x04C0BC}
    return dict(phase=p.byte(BODY + 3), action=p.byte(BODY + 2), timer=p.byte(BODY + 52),
                x=p.word(BODY + 5), y=p.word(BODY + 8), horizontal=p.word(BODY + 26),
                upward=p.word(BODY + 28), floor=p.byte(BODY + 43), top=p.word(0x1E78),
                contact=p.byte(BODY + 58), lift=p.byte(BODY + 59), attached=p.byte(BODY + 60),
                px=p.word(0x09DD), py=p.word(0x09E0), hp=p.byte(0x09FF), request=p.byte(0x0A7B),
                player=p.word(0x09DA), pvx=p.word(0x09F2), pvy=p.word(0x09F4), scene=p.byte(0xD2),
                clock=p.byte(0x09CC), requests=[v for a, v in p.writes if a & 65535 == 0xA7B],
                pcs=[pc for pc in p.trace if pc in watched])


def _advance(p):
    # Exercise the original powered action draw with the reproducible seed
    # eight just before the decision. Never force contact or a grab substate.
    p.put(0x09D6, 8, 2)
    rows = {}
    for n in range(-1, 205):
        if n == 157:
            p.fork = deepcopy(p)
        play(p)
        rows[n] = _sample(p)
        if n >= 40 and p.byte(BODY + 2) != 12:
            return rows
    raise AssertionError("No return from grab")


def _impact(p, hp, armor):
    q = deepcopy(p)
    q.put(0x09FF, hp)
    q.put(0x1FD0, 4 if armor else 0)
    rows = {}
    for n in range(157, 160):
        play(q)
        rows[n] = _sample(q)
    return rows


def carry_samples(image):
    """Return the baseline by zero-based windup visit, then isolated pre-impact forks."""
    p = _ready(image)
    rows = _advance(p)
    rows[-1].update(hub=p.hub, pad=p.pad, handoff=p.handoff, map_entry=p.map_entry, decision=p.decision)
    controls = {(hp, armor): _impact(p.fork, hp, armor)
                for hp, armor in ((12, True), (6, False), (5, False), (5, True), (4, True))}
    return rows, controls


def _script(image, phase, timer=0, right=False, contacts=0, limit=128):
    p = Probe(image, d=BODY, db=6)
    p.put(BODY + 2, 12)
    p.put(BODY + 3, phase)
    p.put(BODY + 17, 64 if right else 0)
    p.put(BODY + 52, timer)
    p.put(BODY + 59, 49)
    p.put(0x1E78, limit, 2)
    p.put(0x09FF, 16)
    p.put(0x09E0, 320, 2)
    p.poses = []
    # Isolate the branch under test. Full script and terrain execution are
    # exercised separately on the checkpoint path.
    p.hooks = {0x08C690: lambda c: c.poses.append(c.a & 255),
               0x08C673: lambda c: None, 0x851E: lambda c: None,
               0x08CD5E: lambda c: c.put(BODY + 43, contacts)}
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank04StagCarry(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_signed_hold_and_launch_directions(self):
        for timer, last in ((15, False), (1, False), (0, True), (0x80, False)):
            for right in (False, True):
                p = _script(self.image, 8, timer, right)
                p.run(0x04C6D3, hooks=p.hooks)
                self.assertEqual((p.byte(BODY + 52), p.byte(BODY + 3)), ((timer - 1) & 255, 10 if last else 8))
                self.assertEqual((p.byte(BODY + 59), p.word(0x09E0)), (48, 313))
                self.assertEqual(p.poses, [15] if last else [])
                if last:
                    self.assertEqual((p.word(BODY + 26), p.word(BODY + 28), p.word(BODY + 32)),
                                     (0x90 if right else 0xFF70, 0xC80, 0xD062))
                self.assertEqual((p.m, p.ix, p.db, p.d), (8, 8, 6, BODY))

    def test_first_below_top_plus_24_turns_equality_keeps_rising(self):
        for y in (151, 152, 153):
            p = _script(self.image, 10)
            p.put(BODY + 7, ((y + 12) << 8) + 128, 3)
            p.put(BODY + 28, 0xC80, 2)
            p.run(0x04C6D3, hooks=p.hooks)
            self.assertEqual((p.word(BODY + 8), p.byte(BODY + 7)), (y, 0))
            self.assertEqual((p.byte(BODY + 3), p.word(BODY + 28), p.byte(BODY + 30), p.poses),
                             (12, 0xFC00, 104, [17]) if y < 152 else (10, 0xC80, 0, []))
            self.assertEqual((p.byte(BODY + 59), p.word(0x09E0)), (48, 313))

    def test_land_reverses_the_bias_then_wall_or_negative_speed_switches_to_drop(self):
        for right in (False, True):
            p = _script(self.image, 16, right=right)
            p.run(0x04C6D3, hooks=p.hooks)
            self.assertEqual((p.byte(BODY + 3), p.poses), (16, []))
            p.put(BODY + 15, 128)
            p.run(0x04C6D3, hooks=p.hooks)
            self.assertEqual((p.byte(BODY + 3), p.word(BODY + 26), p.word(BODY + 28), p.byte(BODY + 30), p.poses),
                             (18, 0xFE00 if right else 512, 768, 64, [22]))
        for contacts, speed, drop in ((0, 64, False), (0, 63, True), (1, 768, True), (2, 768, True),
                                      (4, 768, False)):
            p = _script(self.image, 18, contacts=contacts)
            p.put(BODY + 30, 64)
            p.put(BODY + 28, speed, 2)
            p.run(0x04C6D3, hooks=p.hooks)
            self.assertEqual((p.byte(BODY + 3), p.word(BODY + 28), p.poses),
                             (20, 0, [16]) if drop else (18, speed - 64, []))

    def test_hub_pad_to_two_captures_and_following_player_dispatch(self):
        rows, controls = carry_samples(self.image)
        opening = rows[-1]
        self.assertEqual(opening["hub"], (512, 768, 384, 768))
        self.assertEqual(opening["pad"], [(98, (440, 922, 313, 784), 1, 0x50D),
                                          (148, (464, 927, 312, 784), 5, 0x50D)])
        self.assertEqual(opening["handoff"][2:4], ((1328, 1024, 1280, 1024), 149))
        self.assertEqual(opening["map_entry"], (0x38, 1408, 1176, 1024))
        t, position, x, y, hp = opening["decision"]
        self.assertEqual((t, position[:2], x, y, hp), (538, (1318, 1455), 1392, 1447, 14))
        transitions = [(n, r["action"], r["phase"]) for n, r in rows.items()
                       if n == -1 or r["phase"] != rows[n - 1]["phase"]]
        self.assertEqual(transitions, [(-1, 12, 0), (0, 12, 2), (39, 12, 4), (53, 12, 6), (60, 12, 8),
                                       (76, 12, 10), (108, 12, 12), (119, 12, 14), (158, 12, 16),
                                       (170, 12, 18), (183, 12, 20), (193, 0, 0)])
        self.assertEqual([(n, r["request"]) for n, r in rows.items() if r["request"]],
                         [(52, 0x8E), (60, 0x96), (110, 0x88), (131, 0x96), (157, 0x8E)])
        self.assertEqual((rows[52]["contact"], rows[52]["x"], rows[52]["hp"]), (1, 1336, 12))
        self.assertEqual((rows[53]["player"], rows[53]["x"], rows[53]["pvy"]), (0x20E, 1332, 512))
        self.assertEqual((rows[60]["timer"], rows[60]["py"], rows[60]["player"]), (15, 1448, 0x20E))
        self.assertEqual([n for n, r in rows.items() if 0x04CB51 in r["pcs"]], list(range(61, 110)))
        for n in range(61, 110):
            r = rows[n]
            self.assertEqual((r["player"], r["py"], r["lift"], r["pvx"], r["pvy"]),
                             (0x116, 1448 - 7 * (n - 60), 109 - n, 0xFF76, 64))
        self.assertEqual((rows[76]["timer"], rows[76]["upward"]), (255, 0xC80))
        self.assertEqual((rows[108]["y"], rows[108]["top"], rows[108]["upward"]), (1047, 1024, 0xFC00))
        self.assertEqual((rows[110]["player"], rows[110]["lift"], rows[110]["py"]), (0x116, 255, 1105))
        self.assertEqual((rows[111]["player"], rows[111]["pvx"], rows[111]["pvy"]), (0x208, 0, 0xFFC0))
        self.assertEqual((rows[130]["contact"], rows[130]["attached"], rows[130]["py"]), (1, 0, 1157))
        self.assertEqual((rows[131]["player"], rows[131]["attached"], rows[131]["px"], rows[131]["py"]),
                         (0x208, 1, 1328, 1170))
        # Attach with the previous overlap, then start the lower probe on the
        # following visit. At the bottom the player coordinate stops at 1455.
        self.assertEqual([n for n, r in rows.items() if 0x04C858 in r["pcs"]], list(range(132, 158)))
        for n in range(132, 158):
            r = rows[n]
            self.assertEqual((r["player"], r["pvy"], r["pvx"]), (0x116, 0xFAC0, 0))
        self.assertEqual((rows[156]["y"], rows[156]["py"], rows[156]["hp"]), (1423, 1455, 12))
        for n in (61, 132):
            self.assertIn(0x08A72E, rows[n]["pcs"])
            self.assertIn(0x08A731, rows[n + 1]["pcs"])
        self.assertEqual([n for n, r in rows.items() if 0x08DFB2 in r["pcs"]], [157, 158])
        first = [0x08A726, 0x04C848, 0x04C858, 0x08DFB2, 0x04C86E, 0x08DC3C, 0x04C877, 0x08DBE4, 0x04C88E]
        second = [0x0899D6, 0x089A01, 0x08BE74, 0x04C848, 0x04C88E, 0x04C8A8, 0x08DFB2]
        self.assertEqual([pc for pc in rows[157]["pcs"] if pc in first], first)
        self.assertEqual([pc for pc in rows[158]["pcs"] if pc in second], second)
        self.assertEqual((rows[157]["x"], rows[157]["y"], rows[157]["attached"]), (1322, 1435, 255))
        self.assertEqual((rows[158]["y"], rows[158]["floor"], rows[159]["py"]), (1447, 6, 1453))
        self.assertEqual((rows[183]["upward"], rows[193]["upward"]), (0, 0xFD80))
        self.assertEqual((rows[187]["player"], rows[188]["player"], rows[189]["player"]), (0x20E, 0, 0x200))
        controls[12, False] = rows
        for (hp, armor), series in controls.items():
            with self.subTest(hp=hp, armor=armor):
                a, b, c = (series[n] for n in (157, 158, 159))
                left = hp - (4 if armor else 5)
                self.assertEqual((a["hp"], a["player"], a["px"], a["py"], a["clock"]),
                                 (left, 0x116, 1328, 1455, 79))
                self.assertEqual(a["requests"], [0x88, 0x8E] if left else [0x88, 0x8E, 0x8C])
                self.assertEqual((a["scene"], b["player"], b["request"], b["clock"]),
                                 (4, 0x20E, 0, 80) if left else (6, 0x20C, 0, 81))
                if left:
                    self.assertEqual((b["pvx"], b["pvy"], c["py"]),
                                     (0xFF76, 256 if armor else 512, 1454 if armor else 1453))
                else:
                    self.assertEqual([pc for pc in b["pcs"] if pc in (0x998A, 0xCE8C, 0x08A632)],
                                     [0x998A, 0xCE8C, 0x08A632])


if __name__ == "__main__":
    unittest.main()

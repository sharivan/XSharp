"""X2 USA Slidame field contacts, the paired crush gate and its player requests."""

from copy import copy
import csv
import json
import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game
from test_x2_slidame_defeat import prefix
from test_x2_slidame_exit import visit
from test_x2_slidame_pressure import BODY, SIDES, point

PLAYER = 0x09D8
PAIR = 0x1548, 0x15D8


def fork(p):
    """Fork the register set, sparse RAM, ports and observation records. Decoded instructions are immutable."""
    q = copy(p)
    for key, val in vars(p).items():
        if isinstance(val, (list, dict)):
            setattr(q, key, val.copy())
    return q


class Watch(list):
    """Observe the live CPU immediately before the indicated instruction."""

    def __init__(self, watch):
        super().__init__()
        self.watch = watch

    def append(self, pc):
        self.watch(pc)
        super().append(pc)


def place(p, x, y, hp=16, phase=2, action=0, armor=0):
    for off, value in ((0, 1), (1, phase), (2, action), (39, hp), (44, 0), (45, 0)):
        p.put(PLAYER + off, value)
    p.put(PLAYER + 32, 0xA153, 2)
    p.put(PLAYER + 5, x, 2)
    p.put(PLAYER + 8, y, 2)
    p.put(0x1FD0, armor)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SlidameContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        packet = ROOT / "docs/enemies/native/slidame-encounter-source.json"
        cls.contact = json.loads(packet.read_text(encoding="utf-8"))["contactObservation"]

    def test_all_archived_field_entries_and_auxiliary_carry(self):
        with (ROOT / self.contact["probe"]["fixture"]).open(encoding="utf-8-sig", newline="") as f:
            rows = csv.reader(f)
            next(rows)
            rows = [list(map(int, row)) for row in rows]
        self.assertEqual(len(rows), self.contact["probe"]["cases"])
        tick, p = next(prefix(self.image, (181,)))
        p.put(PLAYER + 4, 205)
        p.put(PLAYER + 7, 113)
        words = []
        for n, (frame, slot, fx, fy, x, y, *expected) in enumerate(rows):
            with self.subTest(frame=frame, slot=slot):
                entered, resolved, carried = [], [], []

                def watch(pc):
                    if p.d != slot:
                        return
                    if pc == 0x01D822:
                        # The capture injects at the helper boundary. The CPU prefix supplies both centers.
                        entered.append(point(p, slot))
                        place(p, x, y)
                    if pc in (0x01D837, 0x01D8E8):
                        resolved.append([*point(p, PLAYER), p.byte(0x0A04), p.word(4), p.word(6),
                                         p.word(0), p.word(2), p.word(0x09F8)])
                        words.append((frame, p.word(0x0A04)))
                    if pc == 0x08CD2E:
                        carried.append((point(p, slot), (p.word(slot + 34), p.word(slot + 36)), point(p, PLAYER)))
                    if pc == 0x08CD4C:
                        self.assertEqual(point(p, PLAYER), carried[-1][2])

                with patch.object(p, "trace", Watch(watch)):
                    visit(p, tick + n + 51)
                self.assertEqual(entered, [(fx, fy)])
                self.assertEqual(resolved, [expected])
                self.assertEqual((p.byte(PLAYER + 4), p.byte(PLAYER + 7)), (205, 113))
                self.assertTrue(all(now == old for now, old, _ in carried))
                if frame == 2067:
                    self.assertEqual(carried, [((6460, 551), (6460, 551), (6456, 547))])
                # Return the scripted player to the observation point before the next injection.
                place(p, 6455, 688, hp=0)
        self.assertEqual([(f, w) for f, w in words if w >> 8], [(2070, 0x09DC), (2072, 0x09D8)])

    def test_crush_limits_and_direct_damage_handoff(self):
        evidence = self.contact["crush"]
        active = []
        _, base = next(prefix(self.image, (288,)))
        for t in range(288, 311):
            p = fork(base)
            place(p, 6528, 551)
            centers = [p.word(s + 5) for s in PAIR]
            pcs, _ = visit(p, 51 + t)
            if 0x01ADEF in pcs:
                active.append(t)
                self.assertEqual((p.byte(0x09FF), p.byte(0x0A7B)), (128, 0x8C))
            else:
                self.assertEqual((p.byte(0x09FF), p.byte(0x0A7B)), (16, 0))
            if t == 290:
                # At exactly 17 pixels from both centers neither displacement needs a pixel.
                self.assertEqual((centers, point(p, PLAYER), p.byte(0x0A04)), ([6511, 6545], (6528, 551), 0x83))
            if t == 296:
                self.assertEqual((centers, p.byte(0x0A04), list(point(p, PLAYER)), p.byte(0x09FE)),
                                 (evidence["fieldCentersX"], evidence["rawContactByte"],
                                  evidence["after"], evidence["damage"]))
                self.check_damage(base, t)
                self.check_gate(base)
            if t in (306, 307):
                self.assertEqual((p.byte(0x0A04), [p.byte(s + 55) for s in SIDES]),
                                 (0x87, [0, 128] if t == 306 else [129, 129]))
            if t in (288, 289):
                self.assertEqual(p.byte(0x0A04), 0 if t == 288 else 0x81)
                self.check_ladder(base, t)
            visit(base, 51 + t)
        self.assertEqual(active, list(range(290, 307)))

    def check_damage(self, base, t):
        for armor in (0, 4):
            damage = 48 if armor else 50
            # Above-standard HP isolates the arithmetic limit and the surviving request.
            for hp in (16, 32, damage, damage + 1, 60):
                with self.subTest(hp=hp, armor=armor):
                    p = fork(base)
                    place(p, 6528, 551, hp, armor=armor)
                    p.put(0x0A08, 9)
                    p.put(0x0A62, 1)
                    p.put(0x0A7D, 0x91)
                    pcs, _ = visit(p, 51 + t)
                    self.assertLess(pcs.index(0x01ADEF), pcs.index(0x08DBE4))
                    self.assertEqual(0x08DA15 in pcs, bool(armor))
                    self.assertEqual((p.byte(0x0A08), p.byte(0x0A07), p.byte(0x0A7D)), (10, 8, 0x11))
                    self.assertEqual((p.byte(0x09FE), p.byte(0x09FF)), (50, 128 + max(0, hp - damage)))
                    request = 0x8C if hp <= damage else 0x8E
                    self.assertEqual(p.byte(0x0A7B), request)
                    p.d = PLAYER
                    p.run(0x089611, stop={0x08962F})
                    self.assertEqual((p.word(PLAYER + 2), p.byte(0x0A7B)), (request & 127, 0))

    def check_ladder(self, base, t):
        for phase, action in ((2, 0x24), (2, 0x26), (2, 0x28), (2, 0x2A), (2, 0x2C), (4, 0x26)):
            with self.subTest(t=t, phase=phase, action=action):
                p = fork(base)
                place(p, 6528, 551, phase=phase, action=action)
                pcs, _ = visit(p, 51 + t)
                accepted = t == 289 and phase == 2 and action in (0x26, 0x28, 0x2A)
                self.assertEqual(0x01ADEF in pcs, accepted)
                self.assertEqual(p.byte(0x09FF), 128 if accepted else 16)

    def check_gate(self, base):
        # Hold the gate's inputs fixed to distinguish stale slot IDs from missing headers.
        for active0, active1, id0, id1, stops, accepted in (
                (1, 1, 6, 6, (0, 0), True), (0, 1, 6, 6, (1, 0), True),
                (1, 0, 6, 6, (0, 1), True), (0, 0, 6, 6, (0, 0), False),
                (0, 1, 4, 6, (0, 0), False), (1, 0, 6, 4, (0, 0), False),
                (1, 1, 6, 6, (1, 1), False), (1, 1, 6, 6, (128, 128), True)):
            p = fork(base)
            p.d = BODY
            place(p, 6528, 551)
            p.put(0x0A04, 0x83)
            for s, alive, code, stop in zip(SIDES, (active0, active1), (id0, id1), stops):
                p.put(s, alive)
                p.put(s + 10, code)
                p.put(s + 55, stop)
            p.run(0x01AD90, stop={0x01ADF3})
            self.assertEqual((0x01ADEF in p.trace, p.byte(0x09FF)), (accepted, 128 if accepted else 16))

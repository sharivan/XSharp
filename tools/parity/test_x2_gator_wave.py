"""Wheel Gator's second door, room and switch latch on X2 USA."""

from collections import defaultdict
from copy import deepcopy
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_layouts as layouts
from native_probe import M, X, Probe
from test_x2_bank01_pickups import foreground
from test_x2_bank07_snail_entry import _RoomLoader
from test_x2_crab_rematch import play, run, start, world


ARENA, BODY, PLAYER = 0x0D18, 0x0D58, 0x09D8
EDGES = ("held", "three", "four", "five", "swap")


class WaveRam(Probe):
    """Persist CPU writes to the 128-byte sample buffer only."""

    def _write(self, address, value, bits):
        super()._write(address, value, bits)
        if (address >> 16) & 127 < 64 and 0x6B00 <= (address & 65535) < 0x6B80:
            self.put(address, value, bits // 8)


class CameraTask(Probe):
    """Run the posted $9371 task after gameplay, with its own saved stack."""

    def __init__(self, player_task):
        super().__init__(player_task.image, db=6, m=16, ix=16)
        self._ram = player_task._ram
        self.frames = []
        self.run(0x8085, stop={0x809F})
        player_task.s = self.word(0x36)
        self.p |= M | X

    def _call_stack(self):
        return self.frames

    def advance(self):
        self.put(0x09CE, 1)
        self.run(0x80F8, stop={0x8100})
        self.run(0x8100, stop={0x80F8})


def checkpoint(image, *, armor=0):
    """Stage 08 CP3 from the same HP and seed as the previous stage probes."""
    p = WaveRam(image, db=6)
    p._ram = foreground(image, 8)._ram
    p.run(0x801A, stop={0x8047}, limit=4000)
    row = layouts.pointer_rows(image, layouts.GAMES["X2"])[8]
    p.put(0x09C5, row[3], 3)
    p.put(0x09C8, row[8], 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0x82A7, stop={0x82B4})
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0x6620, 0)
    if armor:
        p.put(0x1FD0, armor)
    p.put(0x1FD1, 16)
    p.put(0x09D6, 0x634B, 2)
    p.put(0x1FAD, 8)
    p.put(0x1FB4, 3)
    p.put(0xD0, 2)
    p.keys, p.requests = [], []
    run(p, 0x972A, limit=50000)
    p.put(0x1FB4, 3)
    start(p)
    p.put(0x213F, 0)  # NTSC status
    for a in range(0x6000, 0x6220):
        p.put(a, 0)  # blank device output for the presentation copy at $D2C0
    return p


def prefix(image, observe, count=680, *, armor=0):
    """t0 is the first $D2=4 pass. The task loads and camera are native CPU paths."""
    p = checkpoint(image, armor=armor)
    display = CameraTask(p)
    t = 0
    jobs = []

    def step(_=0):
        nonlocal t
        play(p, 0x0100 if 20 <= t <= 97 else 0)
        shown = p.byte(0x80)
        if shown:
            display.advance()
        observe(t, p, display if shown else None)
        t += 1

    while t < count:
        if p.byte(0xD2) != 4 or p.byte(0x50):
            raise AssertionError((t, p.byte(0xD2), p.word(0x50)))
        if not p.byte(0x40):
            step()
            continue
        if p.word(0x42) != 0xAD38 or p.byte(0x80):
            raise AssertionError((t, p.word(0x42), p.byte(0x80)))
        at = t
        job = _RoomLoader(p, step)
        jobs.append((at, t, tuple(job.polls)))
    return p, jobs


def raw(key, t):
    if t == 680 or key == "held" and 680 <= t < 688 or t == {"three": 683, "four": 684, "five": 685}.get(key):
        return 0x20
    if key == "swap" and t == 684:
        return 0x10
    return 0


def snapshot(t, p):
    """Logical two-pixel samples in left-to-right order. Report only a digest."""
    cursor = p.byte(0x1F57)
    samples = bytes(p.byte(0x6B00 + ((cursor + i) & 127)) for i in range(128))
    digest = hashlib.sha256(samples).digest()
    velocity = p.word(ARENA + 51)
    return [t, p.byte(0x0A12) & 0x30, p.byte(0x0A83), cursor, p.byte(ARENA + 1), p.byte(ARENA + 57),
            p.word(ARENA + 8) * 256 + p.byte(ARENA + 7), velocity - 65536 if velocity >= 32768 else velocity,
            samples[(3867 >> 1) & 127], p.word(0x09E0), p.byte(0x1F53),
            *(int.from_bytes(digest[i:i + 4], "little", signed=True) for i in range(0, 32, 4))]


def reduced_turn(p, t, key, *, skip_player=False):
    """Project a fixed sensor through the two ordered calls, using the observed request time."""
    p.put(0x09DD, 3867, 2)
    p.put(0x09E0, 1492, 2)
    held = raw(key, t)
    p.put(0x0A0E, held)
    p.put(0x0A12, held & ~raw(key, t - 1))
    if t == 541:
        p.put(0x1F53, 1)
    if not skip_player:
        p.d = PLAYER
        p.run(0x08BECC)
    p.d = ARENA
    p.run(0x058639)
    return snapshot(t, p)


def samples(image):
    """Short replay for the managed comparator. The checkpoint test checks it against play."""
    p = WaveRam(image, db=6)
    for addr in range(0x6B00, 0x6B80):
        p.put(addr, 0)
    reduced_turn(p, 203, "approach")
    approach = [reduced_turn(p, t, "approach") for t in range(204, 680)]
    result = {"approach": approach, "crossing": approach[:146], "waiting": approach[:146]}
    for key in EDGES:
        branch = deepcopy(p)
        result[key] = [reduced_turn(branch, t, key) for t in range(680, 730)]
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class GatorWave(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_oil_wait_starts_before_the_visible_gator_jump(self):
        # Use the stock short reload with selector nine. No player, boss,
        # oil controller, camera or floor state is supplied to gameplay.
        from test_x2_crab_rematch import buttons, select, transfer

        p = select(self.image)
        start(p)
        for t in range(450):
            play(p, buttons(0, t))
            if p.byte(0xD2) != 4:
                break
        self.assertEqual((p.byte(0xD2), p.byte(0x1FB4)), (14, 1))
        room = WaveRam(self.image, db=6)
        room._ram = p._ram
        room.keys, room.requests = [], []
        p = room
        p.put(0x1FB4, 9)
        p.put(0x7F5E, 0)
        # Empty CX4 scratch on entry. WaveRam persists the live $6B00 ring.
        for a in range(0x6000, 0x7000):
            p.put(a, 0)
        self.assertEqual(transfer(p)[2], (816, 1280, 768, 1280))
        for t in range(180):
            play(p)
            self.assertEqual((p.byte(0xD22), p.byte(0xD62)), (0x45, 0x3C))
            self.assertEqual(p.byte(0xA46), 128 if t < 179 else 0)
            if t == 0:
                self.assertIn(0x03B6A1, p.trace)
                self.assertEqual((p.word(0x9DA), p.word(0x9F4)), (0x0022, 0))
            if t == 1:
                self.assertIn(0x08A73E, p.trace)
                self.assertEqual((p.word(0x9E0), p.word(0x9F4), p.byte(0xA3C)), (1280, 0, 0))
                self.assertEqual((p.word(0xD5A), p.word(0xD60)), (0x204, 1512))
            if 1 <= t < 179:
                self.assertEqual(p.word(0x9DA), 0x021E if t < 46 else 0x041E)
            if t == 44:
                self.assertEqual((p.word(0x9E0), p.byte(0x9DF), p.word(0x9F4)), (1464, 0, 0xFA80))
            if 45 <= t < 179:
                cursor = p.byte(0x1F57)
                sample = p.byte(0x6B00 + ((cursor + 24) & 127))
                surface = 1280 + ((sample + 208) & 255)
                self.assertEqual((p.word(0x9E0), p.byte(0x9DF), p.word(0x9F4)), (surface - 16, 192, 0xFA80))
                if t == 45:
                    self.assertEqual((cursor, sample, p.word(0x9E0)), (38, 255, 1471))
                self.assertEqual(p.byte(0xA36) & 4, 4 if t >= 46 else 0)
        self.assertIn(0x03B7D3, p.trace)
        self.assertEqual((p.byte(0xD7F), p.byte(0x9FF)), (32, 16))


    def test_oil_support_outlives_the_defeated_boss(self):
        from test_x2_bank01_buster import SHOT, buster, visit
        from test_x2_boss_victory import STATUS

        # Isolate the terminal hit on the first vulnerable pass. Position a
        # real initialized pellet at the body and lower its HP to one.
        p, _ = prefix(self.image, lambda *_: None, 540)
        pellet = buster(self.image, 0)
        visit(pellet)
        for i in range(64):
            p.put(SHOT + i, pellet.byte(SHOT + i))
        p.put(SHOT + 5, p.word(BODY + 5) - 4, 2)
        p.put(SHOT + 8, p.word(BODY + 8), 2)
        p.put(SHOT + 0x1A, 0, 2)
        p.put(SHOT + 0x1C, 0, 2)
        p.put(PLAYER + 0x35, 1)
        p.put(BODY + 0x27, 1)
        heights = {1184: 1466, 1185: 1466, 1186: 1467, 1187: 1467, 1200: 1472,
                   1260: 1469, 1320: 1470, 1380: 1473, 1440: 1472, 1500: 1469}
        support, departure = hashlib.sha256(), hashlib.sha256()
        for t in range(540, 1572):
            # The independently reviewed palette task runs after slot
            # zero. Only its completion status is needed by the body.
            if p.byte(0x50):
                age = t - 603
                p.put(0x58, next(value for start, value in reversed(STATUS) if age >= start))
                if age > STATUS[-1][0]:
                    p.put(0x50, 0, 2)
            play(p)
            if t == 540:
                self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 0x27)), (4, 0))
            if t == 602:
                self.assertEqual(p.word(0x50), 0x0101)
            self.assertEqual(p.word(ARENA + 10), 0x45, t)
            self.assertEqual(0x058639 in p.trace, not 542 <= t < 602, t)
            self.assertEqual(bool(p.byte(BODY)), t < 1184, t)
            self.assertEqual(p.byte(0xD2), 4 if t < 1184 else 8 if t < 1571 else 10, t)
            if t >= 1184:
                self.assertEqual(p.word(0xD6), 480 - (t - 1184), t)
                departure.update(struct.pack("<7H", p.word(PLAYER + 5), p.byte(PLAYER + 4),
                                             p.word(PLAYER + 8), p.byte(PLAYER + 7),
                                             p.word(PLAYER + 0x1A), p.word(PLAYER + 0x1C), p.word(0xD6)))
            if 1184 <= t < 1550:
                self.assertEqual((p.byte(PLAYER + 4), p.byte(PLAYER + 7)), (224, 128), t)
                self.assertEqual((p.word(PLAYER + 0x1A), p.word(PLAYER + 0x1C)),
                                 (376 if t >= 1186 else 0, 0), t)
                support.update(struct.pack("<HHH", *world(p)[:2], p.word(0xD6)))
            if t >= 1550:
                self.assertEqual((p.word(PLAYER + 0x1A), p.word(PLAYER + 0x1C)), (0, 2726), t)
                self.assertEqual(0x08B234 in p.trace, t > 1550, t)
                self.assertEqual(0x0587C3 in p.trace, t in (1550, 1570), t)
                self.assertEqual(p.byte(0x1F36), 255 if t == 1571 else 1, t)
            if t in heights:
                self.assertEqual(world(p), (3867, heights[t], 3840, 1280), t)
        self.assertEqual(support.hexdigest(), "881b269e4d3eaf650e8bcdcb7b9e9f337cc4b26e83854722a8a9111d41e1be7b")
        self.assertEqual(departure.hexdigest(), "96dec8404f01b741e95509122af35f05891f1b8be322f9d38b16b445eb5287a2")

    def test_checkpoint_three_final_door_to_first_pulse_and_shoulder_edges(self):
        reduced = samples(self.image)
        expected = {
            0x01E01D: [97], 0x01E0BD: [149], 0x01E31D: [149], 0x01E118: [267], 0x01E133: [349],
            0x01E185: [349], 0x01E187: [349], 0x058672: [203], 0x03B691: [349], 0x03B6F4: [361], 0x03B733: [361],
            0x03B7BF: [539], 0x03B98E: [562], 0x03C008: [361, 367, 415, 562],
        }
        hits = defaultdict(list)
        tasks = defaultdict(list)
        checkpoints = {
            20: (3712, 1391, 3584, 1280), 97: (3814, 1391, 3584, 1280), 149: (3814, 1391, 3584, 1280),
            202: (3838, 1391, 3713, 1280), 266: (3867, 1391, 3840, 1280), 293: (3867, 1472, 3840, 1280),
            349: (3867, 1469, 3840, 1280), 361: (3867, 1470, 3840, 1280), 539: (3867, 1473, 3840, 1280),
            679: (3867, 1465, 3840, 1280),
        }

        # The contact visit submits the first open cell. $01:E126
        # advances selector one on subsequent visits until $0F goes
        # negative. Neither wait is the reverse of the other.
        def cells(entries):
            return [image for image, duration in entries for _ in range(duration)]

        opening = cells(((0, 4), (4, 2), (5, 4), (4, 2), (1, 4), (2, 4), (3, 4), (0, 4),
                         (1, 2), (2, 4), (3, 2), (4, 2), (5, 4), (4, 2), (6, 4), (7, 4)))
        closing = cells(((8, 16), (7, 4), (6, 4), (4, 2), (5, 4), (4, 2), (0, 16), (1, 4),
                         (2, 4), (3, 4), (0, 4), (1, 4), (2, 4), (3, 4), (4, 2), (5, 4)))
        self.assertEqual((52, 82), (len(opening), len(closing)))
        entry = hashlib.sha256()
        scenery = hashlib.sha256()
        panels = bytearray()

        def observe(t, p, display):
            pcs = set(p.trace)
            if t <= 539:
                # The door excludes the $16 actor. The camera still consumes
                # an already requested pulse on the same sequence of visits.
                self.assertEqual(0x03EA61 in pcs, t == 0, t)
                self.assertEqual(0x03EA7B in pcs, 1 <= t < 97 or t >= 349, t)
                self.assertEqual(0x08DF90 in pcs, t == 63, t)
                self.assertEqual(0x00E104 in pcs, 63 <= t <= 113, t)
                if t == 2:
                    self.assertEqual(p.word(0x09D6), 30310)
                if t >= 2:
                    scenery.update(struct.pack("<7H", p.byte(0x09CC), p.word(0x09D6),
                                               p.word(0x1E5D), p.word(0x1E60), p.word(0x1E9D),
                                               p.word(0x1EA0), p.byte(0x1E88) & 1))
            if 3 <= t <= 539:
                x, y, left, top = world(p)
                entry.update(struct.pack("<4H", x, p.byte(PLAYER + 4), y, p.byte(PLAYER + 7)))
                if t >= 149:
                    entry.update(struct.pack("<2H", left, top))
            if 97 <= t < 349:
                slot = 0x1548
                self.assertEqual((7, 0x8F, 0x1B), tuple(p.byte(slot + x) for x in (10, 11, 22)), t)
                image = opening[t - 97] if t < 149 else 8 if t < 267 else closing[t - 267]
                panels.append(p.byte(slot + 23) & 127)
                self.assertEqual((4 if t < 149 else 6 if t < 267 else 8, image),
                                 (p.byte(slot + 1), panels[-1]), t)
            for pc in pcs.intersection(expected):
                hits[pc].append(t)
            if t in checkpoints:
                self.assertEqual(world(p), checkpoints[t], t)
            if 149 <= t <= 267:
                self.assertEqual(p.word(PLAYER + 0x1A), 116)
                x = (p.word(PLAYER + 5) << 8) | p.byte(PLAYER + 4)
                self.assertEqual(x, 976488 + (t - 149) * 116, t)
            if t in (150, 203, 267):
                self.assertEqual(world(p)[2], {150: 3586, 203: 3715, 267: 3840}[t])
            if t in (268, 292, 293, 294):
                y = (p.word(PLAYER + 8) << 8) | p.byte(PLAYER + 7)
                self.assertEqual(y, {268: 356096, 292: 375232, 293: 376960, 294: 376960}[t])
                self.assertEqual(p.byte(PLAYER + 23) & 127, 27 if t < 294 else 0)
            self.assertEqual(p.byte(0x09CC), (t + 1) & 255, t)
            self.assertEqual(p.byte(0x1F27), 0)
            self.assertEqual(p.byte(0x1F25), int(97 <= t < 349), t)
            self.assertEqual(p.byte(0x1F62), 128 if t >= 349 else 0, t)
            self.assertEqual(display is not None, 149 <= t <= 267, t)
            if display:
                for pc in (0x9371, 0x9388, 0x93A5):
                    if pc in display.trace:
                        tasks[pc].append(t)
                self.assertEqual(p.word(0xBD), p.word(0xB5))
                self.assertEqual(p.byte(0x80), 0 if t == 267 else 2)
                self.assertEqual(bool(display.frames), t < 267)
            if t == 97:
                self.assertEqual(p.byte(0x1FDD), 0)
            self.assertEqual(0x01E0EF in pcs, 150 <= t <= 267)
            if t == 267:
                self.assertLess(p.trace.index(0x01E0EF), p.trace.index(0x01E118))
            if t == 149:
                self.assertEqual((p.word(0x1E6E), p.word(0x1E70), p.word(0x82)), (3840, 3840, 0x9371))
            if t == 202:
                self.assertEqual((p.word(ARENA + 10), p.word(BODY + 10)), (0x45, 0x3C))
                self.assertEqual([p.word(d + 5) for d in (ARENA, BODY)], [3968, 3968])
            if t == 349:
                ordered = (0x01E133, 0x01E185, 0x01E187, 0x058639, 0x0587C3, 0x03B67E, 0x03B691)
                self.assertEqual([pc for pc in p.trace if pc in ordered], list(ordered))
                self.assertEqual((p.word(0x40), p.word(0x42)), (0x0101, 0xAD38))
            self.assertEqual(0x058639 in pcs, t >= 203)
            self.assertEqual(0x058732 in pcs, t >= 204)
            self.assertEqual(0x0587C3 in pcs, t >= 293)
            self.assertEqual(0x03B67E in pcs, 203 <= t <= 349)
            self.assertEqual(0x03B6BB in pcs, 350 <= t <= 361)
            self.assertEqual(0x03B74C in pcs, 361 <= t <= 393)
            self.assertEqual(0x03B769 in pcs, 394 <= t <= 415)
            self.assertEqual(0x03B7A3 in pcs, 416 <= t <= 539)
            self.assertEqual(0x03B7DD in pcs, t >= 540)
            if t >= 203:
                self.assertLess(p.trace.index(0x08BECC), p.trace.index(0x058639))
                self.assertLess(p.trace.index(0x058639), p.trace.index(0x03B65D))
            if t >= 204:
                row = snapshot(t, p)
                control = reduced["approach"][t - 204]
                # A fixed projected Y is comparable once the full player
                # actually lands. On t540 the body requests a wave after $45.
                self.assertEqual(row[:9], control[:9], t)
                self.assertEqual(row[11:], control[11:], t)
                self.assertEqual(row[10], int(t >= 540))
                self.assertEqual(control[10], int(t >= 541))
                if t >= 293:
                    self.assertEqual(row[9], control[9], t)
            if 202 <= t <= 360:
                self.assertEqual((p.byte(BODY + 4), p.byte(BODY + 7)), (0, 0), t)
            if t == 361:
                self.assertEqual((p.byte(0x7F8362), p.byte(BODY + 0x11), p.byte(BODY + 0x36)), (0x29, 0x29, 8))
                # Fifteen visible BGR555 colors per OBJ row, after the room packet.
                for row, digest in (
                        (0, "fa49724cc8eb938e0785afd052c32cb7511fe44e2903e16ddf8e2a8ef5118a8f"),
                        (4, "5f10223c097a7025360b87af7c03045575d7a2122ca125155ac1680cafd101a4"),
                        (5, "ad60a5b1bd49f94f8db722fe83e9fa02941ba90602843e68f8973f28b8b3f198")):
                    colors = bytes(p.byte(0x0400 + row * 32 + j) for j in range(2, 32))
                    self.assertEqual(hashlib.sha256(colors).hexdigest(), digest, row)
            if 361 <= t <= 415:
                self.assertEqual(p.byte(BODY + 4), 0, t)
                self.assertEqual(p.word(BODY + 5), 4024)
                self.assertEqual(p.word(BODY + 28), (2048 - 64 * (t - 360)) & 65535)
                if t < 415:
                    n = t - 360
                    y = 1520 * 256 - 2048 * n + 32 * n * (n + 1)
                    self.assertEqual((p.word(BODY + 8), p.byte(BODY + 7)), (y >> 8, y & 255))
                else:
                    self.assertEqual((p.word(BODY + 8), p.byte(BODY + 7)), (1465, 0))
            if 415 <= t <= 539:
                self.assertEqual(p.byte(BODY + 39), min(32, max(0, t - 473) // 2), t)
            if t == 604:
                self.assertEqual((p.byte(ARENA + 1), p.byte(ARENA + 57)), (12, 0))

        branch, jobs = prefix(self.image, observe)
        self.assertEqual("2263aa0c9b41ab5423318f7c2790c720ad9350f0607bf27eb845ddfb2fba6d7e", scenery.hexdigest())
        self.assertEqual("07a63f07342e75d31d4bbed2ee868426d220641f98d66e49647f43f52f6db7c1", entry.hexdigest())
        self.assertEqual("488b1f9158996ec63b3de73fd2f8e96329d3c34f57a6063d32e1f7d10ac56cda", hashlib.sha256(panels).hexdigest())
        self.assertEqual(hits, expected)
        self.assertEqual(tasks, {0x9371: [149], 0x9388: list(range(149, 267)), 0x93A5: [267]})
        self.assertEqual(len(jobs), 1)
        first, end, polls = jobs[0]
        self.assertEqual((first, end, len(polls)), (350, 361, 12))
        self.assertEqual((polls[0], polls[-1]), ((1, 0, 8, 0), (2, 99, 8, 0)))
        self.assertEqual({p[1] for p in polls[1:]}, {98, 99})
        for key in EDGES:
            with self.subTest(key=key):
                p = deepcopy(branch)
                skips = []
                for t in range(680, 730):
                    play(p, raw(key, t))
                    self.assertEqual((p.trace.count(0x08BECC), p.trace.count(0x058639)), (1, 1))
                    self.assertEqual(snapshot(t, p), reduced[key][t - 680], t)
                    if 0x058655 in p.trace:
                        self.assertNotIn(0x058732, p.trace)
                        self.assertIn(0x0587C3, p.trace)
                        skips.append(t)
                    if t == 684 and key in ("four", "swap"):
                        self.assertLess(p.trace.index(0x08BED0), p.trace.index(0x058657))
                        self.assertEqual([v for a, v in p.writes if a & 65535 == 0x0A83], [0, 4])
                self.assertEqual(skips, [680, 684] if key in ("four", "swap") else
                                 [680, 685] if key == "five" else [680])

    def test_omitting_the_player_countdown_changes_the_fourth_edge(self):
        states = {}
        for skip in (False, True):
            p = WaveRam(self.image, db=6)
            for addr in range(0x6B00, 0x6B80):
                p.put(addr, 0)
            reduced_turn(p, 203, "approach")
            states[skip] = [reduced_turn(p, t, "four", skip_player=skip and t == 682) for t in range(680, 686)]
        self.assertEqual([r[2] for r in states[False]], [4, 3, 2, 1, 4, 3])
        self.assertEqual([r[2] for r in states[True]], [4, 3, 3, 2, 1, 0])
        self.assertEqual([r[3] for r in states[False]], [0, 126, 124, 122, 122, 120])
        self.assertEqual([r[3] for r in states[True]], [0, 126, 124, 122, 120, 118])


if __name__ == "__main__":
    unittest.main()

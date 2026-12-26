"""X2 USA falling, landing priority, ladder capture and gun pose at contact."""

from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game, read
import native_layouts as layouts
from native_probe import M, X, Probe
from test_x2_bank01_buster import SHOT
from test_x2_bank01_pickups import foreground
from test_x2_crab_rematch import play, select, start


D = 0x09D8
BUTTONS = (0x4000, 0x4200, 0x4100, 0xC200)
SCENARIOS = [(tick, mode) for tick in range(79, 85) for mode in range(len(BUTTONS))]
NATIVE = ("visit x y vx vy state step count floor facing pose shotRight shotX shotY "
          "sourceX sourceY attempts allocations").split()


def signed(v):
    return (v ^ 32768) - 32768


def position(p):
    return bytearray(p.byte(D + i) for i in range(4, 10))


def dispatch(p, t, raw):
    source = position(p)
    play(p, raw)
    shots = p.trace.count(0x0185B6)
    if shots:
        # Reconstruct the source position at weapon creation, before the later floor pass.
        for bus, v in p.writes:
            a = bus & 65535
            if a == SHOT + 5:
                break
            if D + 4 <= a < D + 10:
                source[a - D - 4] = v
        else:
            raise ValueError("No first buster position")
        if not (shots == 1 and p.trace.index(0x00D0A0) < p.trace.index(0x0185B6) < p.trace.index(0x08C314)):
            raise ValueError("Expected a single weapon between player control and the late terrain pass")
    else:
        source = position(p)
    return dict(visit=t, x=p.word(D + 5) * 256 + p.byte(D + 4), y=p.word(D + 8) * 256 + p.byte(D + 7),
                vx=signed(p.word(D + 26)), vy=-signed(p.word(D + 28)), state=p.byte(D + 2), step=p.byte(D + 3),
                count=p.byte(D + 78), floor=p.byte(D + 43) & 4, facing=(p.byte(D + 105) >> 6) & 1,
                pose=p.byte(SHOT + 60) if shots else 255, shotRight=(p.byte(SHOT + 17) >> 6) & 1,
                shotX=p.word(SHOT + 5), shotY=p.word(SHOT + 8),
                sourceX=int.from_bytes(source[:3], "little"), sourceY=int.from_bytes(source[3:], "little"),
                attempts=p.trace.count(0x08B6E7), allocations=shots)


def floor_gun_samples(image):
    """One CP0 jump with independent single-edge forks from the neutral path."""
    p = select(image)
    start(p)
    for _ in range(40):
        play(p)
    results, rows = {}, []
    for t in range(40, 85):
        if t >= 79:
            for mode, raw in enumerate(BUTTONS):
                q = deepcopy(p)
                fired = dispatch(q, t, raw)
                if q.word(SHOT) != 0x201 or q.byte(SHOT + 10) or q.byte(D + 53) != 1:
                    raise ValueError("Expected one regular buster slot")
                if t == 80 and mode == 1:
                    watched = (0x0898CD, 0x08B6E7, 0x08B711, 0x08B78A, 0x08BA31, 0x089982,
                               0x08999B, 0x0899AA, 0x0899BC, 0x08B9BF, 0x0897BA, 0x00D0A0, 0x0185B6, 0x08C314)
                    actual = [a for a in q.trace if a in watched]
                    if actual != [*watched[:7], 0x08B6E7, *watched[7:11], 0x08B6E7, *watched[11:]]:
                        raise ValueError("Fall must reserve the only shot before the Land and Walk checks")
                results[t, mode] = [*rows, fired]
        rows.append(dispatch(p, t, 0x8000 if 44 <= t < 60 else 0))
    return results


def falling(base, x, y, speed=885, held=0x8A):
    """Relative gap-fixture position, +5344 X on stage 2, facing right before the left edge."""
    p = deepcopy(base)
    p.d = D
    for off, value in ((1, 2), (2, 8), (3, 2), (4, x & 255), (7, y & 255), (30, 64),
                       (55, held), (59, held & 15), (80, 255), (105, 64)):
        p.put(D + off, value)
    for off, value in ((5, 5344 + (x >> 8)), (8, y >> 8), (28, -64), (32, 0xA153), (92, speed), (95, -1536)):
        p.put(D + off, value & 65535, 2)
    p.a = 4
    p.run(0x08C690)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08Landing(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_98cd_fall_then_landing_input_and_weapon_priority(self):
        runs = floor_gun_samples(self.image)
        self.assertEqual(list(runs), SCENARIOS)
        neutral = {r["visit"]: r for r in runs[84, 0][:-1]}
        self.assertEqual([(neutral[t]["state"], neutral[t]["count"], neutral[t]["floor"]) for t in range(78, 84)],
                         [(8, 0, 0), (8, 0, 4), (10, 3, 4), (10, 2, 4), (10, 1, 4), (0, 0, 4)])
        self.assertEqual([(neutral[t]["y"], neutral[t]["vy"]) for t in (44, 59, 60, 78, 79, 83)],
                         [(241408, -1363), (228643, -403), (228707, 64), (240803, 1216),
                          (241571, 1280), (241571, 1280)])
        for (tick, mode), rows in runs.items():
            with self.subTest(tick=tick, mode=mode):
                row = rows[-1]
                self.assertEqual((row["pose"], row["shotY"]), ((12, 939), (12, 937), (14, 938), (14, 938),
                                                                (16, 939), (0, 940))[tick - 79])
                self.assertEqual(row["sourceY"], 242083 if tick == 79 else 241571)
                self.assertEqual((row["allocations"], row["attempts"]),
                                 (1, ((1, 1, 1, 1), (2, 3, 3, 2), (1, 2, 2, 1),
                                      (1, 2, 2, 1), (1, 1, 1, 1), (0, 0, 0, 0))[tick - 79][mode]))
                moves = tick < 83 and (mode in (1, 2) or (tick == 79 and mode == 3))
                x = 128 * 256 + ((376 if mode == 2 else -376) if moves else 0)
                left = (mode == 1 and tick != 83) or (mode == 3 and tick == 79)
                offset = 16 if tick == 84 else 25
                self.assertEqual((row["x"], row["sourceX"], row["shotRight"], row["shotX"]),
                                 (x, x, int(not left), x // 256 + (-offset if left else offset)))
                self.assertEqual(row["state"], ((8, 8, 8, 8), (10, 4, 4, 6), (10, 4, 4, 6),
                                                (10, 4, 4, 6), (0, 0, 0, 0), (0, 2, 2, 6))[tick - 79][mode])

    def test_98cd_standing_map_under_the_jump(self):
        spec = layouts.GAMES["X2"]
        row = layouts.pointer_rows(self.image, spec)[12]
        terrain = layouts.read_layer(layouts.Footprint(self.image), spec, row, False, descriptors=False)
        # All translated columns touched by the player in the managed fixture are flat.
        for y in range(864, 961, 16):
            scene = terrain.layout.grid[(y // 256) * terrain.layout.width]
            maps = terrain.map_words(scene)
            for x in range(96, 160, 16):
                index = maps[(y // 16 % 16) * 16 + x // 16]
                self.assertEqual(read(self.image, row[4] + index, 1)[0], 0x3B if y == 960 else 0)

    def test_9962_ladder_request_matches_original_gap_frames(self):
        path = ROOT / "XSharp.Tests/Fixtures/X2/gap-first-ladder-mount.json"
        fixture = json.loads(path.read_text(encoding="utf-8-sig"))
        trace = fixture["trace"]
        first = trace[0]
        self.assertEqual((fixture["x_offset"], first["frame"], first["x"], first["y"], first["vy"]),
                         (5344, 161, 50195, 90865, -64))
        p = falling(foreground(self.image, 2), first["x"], first["y"])
        for event in trace[1:10]:
            frame = event["frame"]
            p.put(D + 55, 0x8A if frame <= 163 else 0x82)
            p.put(D + 59, 0x0A if frame == 162 else 0)
            p.run(0x08962F)
            self.assertEqual(((p.word(D + 5) - 5344) * 256 + p.byte(D + 4), p.word(D + 8) * 256 + p.byte(D + 7),
                              signed(p.word(D + 26)), signed(p.word(D + 28)), p.byte(D + 2), p.byte(D + 3)),
                             tuple(event[k] for k in ("x", "y", "vx", "vy", "state", "substate")), frame)
            if frame == 162:
                self.assertLess(p.trace.index(0x08C61A), p.trace.index(0x089962))
                self.assertLess(p.trace.index(0x08C2D3), p.trace.index(0x08C418))
                self.assertEqual((p.byte(D + 134), p.byte(D + 78)), (0, 42))
                self.assertNotIn(0x08B930, p.trace)
        self.assertEqual(trace[9]["frame"], 170)

    def test_9962_offsets_cover_one_ladder_and_eight_pixels_either_side(self):
        base = foreground(self.image, 2)
        for dx in range(-10, 26):
            p = falling(base, 50195 + 256 * dx, 90865)
            p.run(0x0898CD)
            accepted = -8 <= dx <= 23
            probes, offset = (1, 0) if 0 <= dx < 16 else (2, 8) if -8 <= dx < 0 else (3, 248)
            self.assertEqual((p.trace.count(0x08C327), p.byte(D + 134)), (probes, offset))
            self.assertEqual((p.word(D + 5), p.byte(D + 4)), (5536 + dx, 158))
            self.assertEqual((p.byte(D + 2), p.byte(D + 3)), (36, 0) if accepted else (8, 2))
            if accepted:
                p.run(0x08962F)
                self.assertEqual((p.word(D + 5), p.byte(D + 4)), (5544, 158))
        p = falling(base, 50195, 90865, held=0x82)
        p.run(0x0898CD)
        self.assertNotIn(0x08C418, p.trace)
        self.assertEqual((p.byte(D + 2), p.byte(D + 3)), (8, 2))

    def test_98cd_pending_request_rejected_then_cleared_before_landing(self):
        for in_fall in (False, True):
            for pending in (0, 1):
                p = falling(foreground(self.image, 2), 50195, 90865, held=0)
                p.put(D + 2, 8 if in_fall else 10)
                p.put(D + 3, 2)
                p.put(D + 78, 2)
                p.put(D + 89, pending)
                p.put(D + 94, 4)
                p.put(D + 103, 0)  # No remaining capacity.
                p.run(0x08962F)
                self.assertEqual(p.trace.count(0x08B6E7), pending)
                self.assertEqual(p.byte(D + 89), 0)
                self.assertEqual((p.byte(D + 2), p.byte(D + 3), p.byte(D + 78)), (10, 2, 3 if in_fall else 1))
                self.assertNotIn(0x00DB02, p.trace)

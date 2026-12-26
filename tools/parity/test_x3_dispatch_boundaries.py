"""X3 USA. Secondary scroll, actor bridge and player equipment boundaries.

The background controls run the CPU service with the tile streaming gate
clear. Physical records come from the native checkpoint directories. They do
not imply that a route reaches every row. Artificial sign and wrap cases are
separate. No media, image data or emulator state is required.
"""
from collections import Counter
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_checkpoints as checkpoints
import native_placements as placements
from native_probe import C, N, V, Z, Probe
from test_x3_bank01_pickups import foreground
from test_x3_boss_defeat import BODY, player_visit


MODES = {2: "Half", 4: "Full", 12: "Hold", 14: "HalfX", 16: "HalfY"}


def _signed(value):
    return (value + 32768) % 65536 - 32768


def _position(p, x):
    return _signed(p.word(x)), _signed(p.word(x + 3))


def _request(camera, offset, mode):
    return ((camera[0] >> int(mode in ("Half", "HalfX"))) + offset[0],
            (camera[1] >> int(mode in ("Half", "HalfY"))) + offset[1])


def expected_managed(row):
    """Integer calculation in BackgroundFollow.Advance and Track, without a .NET call."""
    def track(start, target):
        diff = target - start
        if abs(diff) < 16:
            return target
        if abs(diff) >= 264:
            return target - (256 if diff > 0 else -256)
        return start + (16 if diff > 0 else -16)

    if row["mode"] == "Hold":
        return row["previous"]
    wanted = _request(row["camera"], row["offset"], row["mode"])
    return tuple(track(start, end) for start, end in zip(row["previous"], wanted))


def _row(p, stage, point, tick):
    mode = MODES[p.byte(0x1E99)]
    prior = _position(p, 0x1E9D)
    camera = _position(p, 0x1E5D)
    offset = _signed(p.word(0x1EA2)), _signed(p.word(0x1EA4))
    caller = p.d, p.db, p.p
    p.run(0x00E0C6)
    current = _position(p, 0x1E9D)
    if (p.d, p.db, p.p) != caller or current != (_signed(p.word(0xB9)), _signed(p.word(0xBB))) or 0x00B889 in p.trace:
        raise ValueError("Expected restored state and only the coordinate publication")
    if prior != (_signed(p.word(0x1EBA)), _signed(p.word(0x1EBC))):
        raise ValueError("Unexpected previous position")
    return dict(kind="checkpoint" if stage >= 0 else "edge", stage=stage, point=point,
                tick=tick, mode=mode, previous=prior, camera=camera, offset=offset, native=current)


def background_cases(image):
    """Yield signed integer inputs and CPU results for the two-axis follow modes.

    Physical rows use the actual loader and a fixed foreground for up to
    seventeen visits, stopping at the first target hit. Edge ticks identify
    independent inputs, each applied to a fresh record in all five modes.
    """
    for row in checkpoints.resolve(image, checkpoints.LAYOUTS["X3"])[0]:
        p = Probe(image, db=6)
        stage, point = row["stage"], row["index"]
        p.put(0x1FAE, stage)
        p.put(0x1FB5, point)
        p.run(0x00E552)
        if (p.byte(0x1E99), _position(p, 0x1E9D)) != (row["installedControl"], tuple(row["background"])):
            raise ValueError("Unexpected secondary scroll setup")
        for tick in range(1, 18):
            sample = _row(p, stage, point, tick)
            if sample["camera"] != tuple(row["camera"]) or sample["offset"] != tuple(row["parameters"]):
                raise ValueError("Foreground or checkpoint offset changed")
            yield sample
            target = _request(sample["camera"], sample["offset"], sample["mode"])
            if sample["mode"] == "Hold" or sample["native"] == target:
                break
        else:
            raise ValueError("Did not reach the target in seventeen visits")

    zero = (0, 0)
    inputs = [(zero, (11, 13), zero)]
    inputs += [(zero, zero, (delta, -delta)) for delta in (15, 16, 17, 255, 256, 263, 264, 265, 511, 512)]
    inputs += [
        ((-64, -32), (256, 128), (-181, -122)),  # Ordinary signed offsets and negative previous values.
        (zero, (-1, -3), zero),                    # Logical or arithmetic halving.
        (zero, (-32768, 32767), zero),
        ((32766, -32767), zero, (-32767, 32766)),  # Delta wraps to +3 and -3.
        ((32760, 20), (21, 23), (32760, 32760)),  # Target addition crosses the sign bit.
        (zero, zero, (-32768, 32767)),
        ((-1, 0), zero, (32767, -32768)),          # Exactly $8000 after subtraction.
    ]
    for tick, (previous, camera, offset) in enumerate(inputs, 1):
        for mode in MODES:
            p = Probe(image, db=6, d=0x0D18, p=C | V | Z | N)
            p.put(0x1E99, mode)
            for address, pair, stride in ((0x1E9D, previous, 3), (0x1E5D, camera, 3), (0x1EA2, offset, 2)):
                for axis in (0, 1):
                    p.put(address + stride * axis, pair[axis], 2)
            yield _row(p, -1, -1, tick)


def triad_clock(image, *, air=False, air_y=1342, equipment=0, final=212):
    """Visit t0 fires through idle or fall, then advances the real weapon pool.

    Use X3 stage 01 under the player and both arcs. Set the charged request
    after one action initialization. Each visit runs the ordinary player,
    slot scans and final floor publisher. Hold the camera still, consume
    commands between visits and omit other scenes, input sampling and video.
    The damage flag means field contact is enabled, without an enemy hit.
    """
    p = foreground(image, 1, 1)
    d, field, arcs = 0x09D8, 0x10D8, (0x1118, 0x1158)
    p.d = d
    y = air_y if air else 1439
    for address, word in ((d, 0x0201), (d + 5, 2495), (d + 8, y), (0x09FA, 2495), (0x09FC, y),
                          (0x09D6, 0x8A95), (0x09F8, 0xB404), (0x0A37, 0xFA80),
                          (0x1E5D, 2304), (0x1E60, 1280), (0x1FBF, 0x5C00)):
        p.put(address, word, 2)
    for address, value in ((0x1FD1, equipment), (0x1F18, 2), (0x09F6, 64), (0x09FF, 16),
                           (0x0A03, 0 if air else 4), (d + 0x67, 1), (d + 0x33, 6), (d + 2, 8 if air else 0)):
        p.put(address, value)
    p.run(0x04823F)
    p.put(d + 0x59, 4)
    for tick in range(final + 1):
        p.d = 0
        for address in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0x09D3):
            p.put(address, 0)
        p.put(0x09CB, tick)
        p.run(0x00D98B, stop=(0x00DA08,), limit=12000)
        if not tick:
            path = (0x04823F, 0x04A32F if air else 0x04A407, 0x04A600, 0x04A7FD, 0x00DB9F,
                    0x01B167, 0x01B230, 0x04B58A)
            order = [p.trace.index(address) for address in path]
            if order != sorted(order) or (p.word(d + 2), p.byte(field + 10), p.trace.count(0x01B230)) != (0x72, 0x12, 2):
                raise ValueError("Charged weapon admission failed")
        yield dict(tick=tick, action=p.word(d + 2), pose=p.byte(d + 0x17) & 127,
                   marker=p.byte(d + 15), assembly=p.byte(d + 0x16), vy=_signed(p.word(d + 28)),
                   field=p.word(field + 1), count=p.byte(d + 0x35),
                   damage=bool(p.byte(field) and p.byte(field + 48) == 0),
                   shake=0x04D5A2 in p.trace,
                   arcs=tuple(p.word(s + 1) for s in arcs),
                   point=(p.word(field + 5), p.word(field + 8)),
                   x=p.word(d + 5), y=p.word(d + 8), fraction=p.byte(d + 7),
                   floor=p.byte(d + 0x5E), published=p.byte(d + 0x2B),
                   energy=p.word(0x1FBF) & 0x3FFF, actor=p.byte(field))


def admission(image, *, stage=8, room=11, cleared=0, action=0, load_map=False):
    events = placements.decode_directory(image, placements.DIRECTORIES["X3"])[stage][2]
    marker, = [e for e in events if e.kind == 3 and e.selector == 0x56]
    expected = (107, 7632, 1408) if stage == 8 else (61, 2944, 1152)
    if (marker.index, marker.x, marker.y) != expected:
        raise ValueError("Unexpected Neon Tiger marker")
    left, top = marker.x - (208 if stage == 8 else 128), marker.y - 128
    p = foreground(image, stage, stage) if load_map else Probe(image, db=6)
    for address, word in ((BODY, 1), (BODY + 10, marker.selector), (BODY + 5, marker.x),
                          (BODY + 8, marker.y), (0x09D8, 0x0201), (0x09DD, left + 128), (0x09E0, top + 167),
                          (0x09F8, 0xB404), (0x1E5D, left), (0x1E60, top)):
        p.put(address, word, 2)
    for address, value in ((0x09FF, 16), (0x1FAE, stage), (0x1FB2, 1), (0x1FE0, room),
                           (0x1FC4, cleared), (0x09DA, action), (0x0A03, 4), (0xD2, 4)):
        p.put(address, value)
    return p


def tiger_step(p, tick):
    """Visit the ordinary actor pool. Stop the transfer at the sound command boundary."""
    p.d = 0
    p.put(0x09CB, tick)
    p.put(0x09CC, tick)
    for address in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0x09D3, 0x1F38):
        p.put(address, 0)
    requests = []
    p.run(0x00D9CB, stop=(0x00D9D8,), limit=6000,
          hooks={0x0083D5: lambda q: requests.append((q.a & 255, q.y & 255))})
    return requests


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3DispatchBoundaryTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_secondary_follow_all_physical_records_and_separate_sign_controls(self):
        rows = list(background_cases(self.image))
        physical = [r for r in rows if r["kind"] == "checkpoint"]
        self.assertEqual((len(rows), len(physical)), (458, 368))
        self.assertEqual(Counter(r["mode"] for r in physical if r["tick"] == 1),
                         {"Half": 44, "HalfX": 7, "Hold": 2})
        visits = Counter((r["stage"], r["point"]) for r in physical)
        self.assertEqual(Counter(visits.values()), {1: 31, 8: 4, 16: 1, 17: 17})
        self.assertEqual([r["native"] for r in physical if (r["stage"], r["point"]) == (1, 1)],
                         [(1024 - i * 16, min(608, 512 + i * 16)) for i in range(1, 9)])
        self.assertTrue(all(row["native"] == expected_managed(row) for row in physical))
        artificial = [r for r in rows if r["kind"] == "edge"]
        different = [r for r in artificial if r["native"] != expected_managed(r)]
        self.assertEqual(Counter(r["tick"] for r in different), {13: 3, 14: 2, 15: 4, 16: 4, 18: 4})
        by_case = {(r["tick"], r["mode"]): r["native"] for r in artificial}
        self.assertEqual(by_case[13, "Half"], (32511, 32510))
        self.assertEqual(by_case[15, "Full"], (-32767, 32766))
        self.assertEqual(by_case[16, "Full"], (-32760, 32527))
        self.assertEqual(by_case[18, "Full"], (-32513, -32512))

    def test_saved_secondary_reference_in_place_hold_and_fixed_vertical_modes(self):
        p = Probe(self.image, db=6, d=0x0D18)
        p.put(0x1E99, 0x12)
        p.put(0x1EA6, 40, 2)
        p.put(0x1EA8, 64, 2)
        for x, y in ((16, 16), (32, 32), (40, 48), (40, 64), (40, 64)):
            p.run(0x00E0C6)
            self.assertEqual((p.word(0xB9), p.word(0xBB)), (x, y))
            # Both values are written even for a target already reached.
            self.assertIn((0x061E9D, 40), p.writes)
            self.assertIn((0x061EA0, 64), p.writes)
        p.put(0x1E99, 0x14)
        p.put(0x1E5D, 61, 2)
        p.put(0x1EA2, 12, 2)
        p.put(0x1EA4, 17, 2)
        p.run(0x00E0C6)
        self.assertEqual((p.word(0xB9), p.word(0xBB)), (42, 80))
        self.assertIn((0x061EA1, 1), p.writes)
        p.put(0x1E99, 10)
        p.put(0x1EAA, 1)
        p.put(0x1EBA, 90, 2)
        p.put(0x1EBC, 180, 2)
        p.run(0x00E0C6)
        self.assertEqual((p.word(0xB9), p.word(0xBB)), (74, 164))
        p.put(0x1E99, 12)
        p.run(0x00E0C6)
        self.assertEqual((p.word(0xB9), p.word(0xBB)), (74, 164))
        p.put(0x1E99, 0)
        p.run(0x00E0C6)
        self.assertEqual((p.byte(0x1E99), p.word(0xB9), p.word(0xBB)), (2, 74, 164))

    def test_rise_resaves_y_but_keeps_original_mode_and_clears_two_words_only_at_equality(self):
        p = Probe(self.image, db=6, d=0x0D18, p=N | C | V)
        status = p.p
        p.put(0x1E99, 14)
        p.put(0x1EA0, 0xFF60, 2)
        p.put(0x1F3B, 0xCC)
        p.run(0x00E22C)
        self.assertEqual((p.p, p.d, p.word(0x1E99), p.byte(0x1E9B), p.word(0x1F3A)),
                         (status, 0x0D18, 6, 14, 0xCC06))
        p.run(0x00E0C6)
        self.assertEqual((p.word(0x1EB4), p.word(0xBB), p.word(0x1E9A)), (0xFF60, 0x0060, 0x0E02))
        p.run(0x00E22C)
        p.run(0x00E0C6)
        self.assertEqual((p.word(0x1EB4), p.word(0xBB), p.word(0x1E9A)), (0x0060, 0x0160, 0x0E02))
        for tick in range(1, 17):
            p.run(0x00E0C6)
            self.assertEqual((p.p, p.d, p.word(0xBB)), (status, 0x0D18, 0x160 - 16 * tick))
            self.assertEqual((p.byte(0x1E99), p.word(0x1E9A), p.word(0x1F3A)),
                             (6, 0x0E02, 0xCC06) if tick < 16 else (14, 0, 0))
        p.run(0x00E22C)
        p.run(0x00E0C6)
        p.put(0x1EA0, p.word(0x1EA0) + 1, 2)
        for _ in range(17):
            p.run(0x00E0C6)
        self.assertEqual((p.word(0x1EA0), p.byte(0x1E99), p.byte(0x1F3A)), (0x51, 6, 6))
        p.put(0x1E98, 1)
        p.run(0x00E21C)
        self.assertEqual((p.p, p.byte(0x1E98), p.byte(0x1E99), p.byte(0x1EAA), p.byte(0x1F3A)),
                         (status, 0, 12, 12, 6))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1") and os.environ.get("XSHARP_TEST_ROM_X2"),
                         "Requires all three USA images")
    def test_three_secondary_rise_handlers_clear_title_specific_word(self):
        sample = asm.read(self.image, 0x00E1F7, 37)
        for game, entry, d, latch in (("X1", 0x80DFF9, 0x1E88, 0x1F27),
                                       ("X2", 0x00DFE4, 0x1E98, 0x1F3A),
                                       ("X3", 0x00E1F7, 0x1E98, 0x1F3A)):
            image = asm.load_game(game)
            body = asm.read(image, entry, 37)
            self.assertEqual([i for i, (a, b) in enumerate(zip(sample, body)) if a != b],
                             [34] if game == "X1" else [])
            p = Probe(image, db=6, m=16, d=d)
            p.put(d + 1, 6)
            p.put(d + 3, 2)
            p.put(d + 8, 0x567, 2)
            p.put(latch, 0xAB06, 2)
            p.run(entry)
            self.assertEqual((p.word(d + 8), p.word(d + 28), p.word(d + 2)), (0x667, 0x567, 0x202))
            for tick in range(1, 17):
                p.run(entry + 15)
                self.assertEqual((p.word(d + 8), p.word(latch)),
                                 (0x667 - tick * 16, 0xAB06 if tick < 16 else 0))
            self.assertEqual((p.byte(d + 1), p.word(d + 2)), (2, 0))

    def test_charged_triad_pool_launch_real_floor_and_exit_markers(self):
        for air, helmet, delay, cost in ((False, 0, 0, 768), (True, 1, 28, 512)):
            with self.subTest(air=air):
                rows = list(triad_clock(self.image, air=air, equipment=helmet, final=212 + delay))
                self.assertEqual((rows[0]["action"], rows[0]["field"], rows[0]["arcs"],
                                  rows[0]["count"], rows[0]["energy"]), (0x72, 2, (2, 2), 3, 7168 - cost))
                if air:
                    fall = rows[1:29]
                    self.assertTrue(all(r["action"] == 0x0272 and r["pose"] == 27
                                        and r["marker"] == 0x82 and not r["floor"] for r in fall))
                    self.assertEqual([r["vy"] for r in fall], [-64 * min(i, 23) for i in range(28)])
                    self.assertEqual([(rows[t]["y"], rows[t]["fraction"]) for t in (0, 1, 2, 24, 27, 28)],
                                     [(1342, 192), (1342, 192), (1343, 0), (1411, 192), (1429, 0), (1439, 192)])
                    self.assertEqual([r["published"] for r in fall], [0] * 27 + [4])
                # Script visit one consumes one tick. The floor signal was published a visit earlier.
                cast = rows[delay:]
                self.assertTrue(all(r["action"] == 0x0472 and r["assembly"] == 0x33 + helmet
                                    and (r["x"], r["y"], r["floor"]) == (2495, 1439, 4)
                                    for r in cast[1:211]))
                self.assertEqual([r["marker"] for r in cast[1:211]],
                                 [0] * 23 + [32] * 60 + [64] * 120 + [0] * 6 + [128])
                self.assertEqual([cast[t]["pose"] for t in (1, 3, 6, 9, 12, 20, 22, 24, 84, 204, 207, 210)],
                                 [39, 41, 29, 30, 31, 32, 33, 34, 34, 29, 41, 39])
                self.assertEqual([cast[t]["field"] for t in (23, 24, 25, 210, 211, 212)],
                                 [2, 0x0202, 0x0202, 0x0202, 10, 0])
                self.assertEqual([cast[t]["arcs"] for t in (83, 84)], [(2, 2), (0x0202, 0x0202)])
                self.assertEqual([r["tick"] for r in rows if r["damage"]], list(range(25 + delay, 211 + delay)))
                self.assertEqual([r["tick"] for r in rows if r["shake"]], list(range(25 + delay, 211 + delay, 8)))
                self.assertTrue(all(r["point"] == (2432, 1392) for r in cast[25:211]))
                self.assertEqual((cast[211]["action"], cast[211]["actor"], cast[211]["assembly"]),
                                 (0, 1, 0x33 + helmet))
                self.assertEqual((cast[212]["action"], cast[212]["actor"], cast[212]["assembly"],
                                  cast[212]["count"]), (0x200, 0, 0x18 * helmet, 0))

    def test_triad_wind_overrides_simultaneous_floor_only_in_air_wait(self):
        for substate in (0, 2):
            p = Probe(self.image, db=6, d=0x09D8)
            p.put(p.d + 2, 0x72 | (substate << 8), 2)
            p.put(p.d + 0x3C, 1)
            p.put(p.d + 0x5E, 4)
            p.put(p.d + 0x64, 99)
            p.run(0x04823F)
            if substate:
                self.assertIn(0x04A75B, p.trace)
                self.assertNotIn(0x04A68A, p.trace)
                self.assertEqual((p.word(p.d + 2), p.byte(p.d + 0x2F)), (8, 8))
            else:
                self.assertIn(0x04A6BF, p.trace)
                self.assertEqual((p.word(p.d + 2), p.byte(p.d + 0x64), p.byte(p.d + 0x13)), (0x0472, 0, 2))

    def test_equipment_triplet_shared_across_special_actions_and_ordinary_restore(self):
        pieces = (0x0AE8, 0x0B08, 0x0B28)
        for actor in (0, 1, 255):
            for helmet in (0, 1):
                p = Probe(self.image, db=6, d=0x09D8)
                p.put(p.d + 0xB6, actor)
                p.put(0x1FD1, helmet)
                for index, base in enumerate(pieces):
                    p.put(base + 16, 0xA340 + index, 2)
                    p.put(base + 1, 0xCC55, 2)
                for entry in (0x04A63C, 0x04A68A, 0x04A63C):
                    special = entry == 0x04A68A
                    p.run(entry)
                    if actor:
                        header, assembly = (0xDB47, 0x4B) if special else (0xD6A8, 0x4A)
                        self.assertFalse(any((address & 0xFFFF) - 16 in pieces for address, _ in p.writes))
                        self.assertTrue(p.p & N)
                    else:
                        header, assembly = (0xD334, 0x33 + helmet) if special else (0xCE45, 0x18 * helmet)
                        self.assertEqual(p.p & (N | Z), 0)
                    self.assertEqual((p.byte(p.d + 22), p.word(p.d + 49)), (assembly, header))
                    self.assertEqual((p.d, p.db, p.m, p.ix), (0x09D8, 6, 8, 8))
                    for index, base in enumerate(pieces):
                        expected = 0x40 + index if actor else 0x35 if special else 0x5D
                        self.assertEqual((p.word(base + 1), p.word(base + 16)),
                                         (0xCCFF if actor else 0xCC00, 0xA300 + expected))

    def test_neon_tiger_bridge_to_first_combat_and_player_release(self):
        p = admission(self.image, load_map=True)
        probes, increments, player = [], [], []
        for tick in range(195):
            requests = tiger_step(p, tick)
            self.assertEqual(requests, [(0x59, 0xF9)] if not tick else [])
            self.assertEqual((p.m, p.ix, p.db), (8, 8, 6))
            self.assertIn(0x00FCB5, p.trace)
            self.assertIn(0x13DCA0, p.trace)
            if tick >= 2:
                self.assertIn(0x13DD95, p.trace)
                self.assertLess(p.trace.index(0x13DD98), p.trace.index(0x13DD9C))
                self.assertLess(p.trace.index(0x13DD9C), p.trace.index(0x13DDA0))
            if 0x04C0F7 in p.trace:
                probes.append(tick)
            if 0x13DE1B in p.trace:
                increments.append(tick)
            if tick == 1:
                self.assertEqual((p.word(BODY + 5), p.word(BODY + 8), p.word(BODY + 28)),
                                 (7632, 1248, 0xFD00))
                self.assertEqual((p.word(BODY + 32), p.word(BODY + 49), p.word(0x1F1F), p.byte(0x1F57)),
                                 (0xECA1, 0xF23C, BODY, 0x19))
            if 2 <= tick <= 67:
                self.assertEqual((p.word(BODY + 2), p.word(BODY + 8)), (0x0204, 1248 + (tick - 2) * 3))
            if 68 <= tick < 194:
                self.assertEqual((p.word(BODY + 8), p.word(BODY + 2)),
                                 (1447, 0x0404 if tick < 78 else 0x0604 if tick < 128 else 0x0804))
            if tick in (77, 127):
                self.assertTrue(p.byte(BODY + 15) & 0x80)
            if 128 <= tick <= 194:
                hp = min((tick - 128) // 2, 32)
                self.assertEqual((p.byte(BODY + 57), p.byte(BODY + 39)), (2 - tick % 2, (128 | hp) if hp else 0))
            if tick >= 192:
                self.assertEqual((p.byte(BODY + 1), p.byte(0x1F54)), (2, 2) if tick == 194 else (0, 0))
            if p.byte(0x0A7B) & 0x80:
                request = p.byte(0x0A7B)
                player.append((tick, request, player_visit(p)))
        self.assertEqual(probes, list(range(64, 69)))
        self.assertEqual(increments, list(range(130, 193, 2)))
        self.assertEqual(player, [(0, 0x9E, 0x041E), (194, 0x80, 0x0200)])
        self.assertEqual((p.word(BODY), p.word(BODY + 2)), (0x0201, 0))

    def test_neon_tiger_rematch_bypass_and_preparation_order(self):
        for params, occupied, step, clear, completion in (
                (dict(cleared=64), 0, 0, 255, 1),
                (dict(action=2), 1, 2, 0, 0),
                (dict(stage=12, room=10), 0, 0, 0, 0),
                (dict(stage=12, action=2), 1, 0, 0, 0),
                (dict(stage=12, cleared=64), 1, 2, 64, 0)):
            with self.subTest(**params):
                p = admission(self.image, **params)
                for a in (0x1F54, 0x1F55, 0x1F56):
                    p.put(a, 0x55)
                tiger_step(p, 0)
                self.assertEqual((p.byte(BODY), p.byte(BODY + 2)), (occupied, step))
                self.assertEqual((p.byte(0x1FC4), p.byte(0x1F36)), (clear, completion))
                self.assertEqual([p.byte(a) for a in (0x1F54, 0x1F55, 0x1F56)], ([0] if step else [85]) * 3)
                self.assertEqual(p.byte(0x0A7B), 0x9E if step else 0)
        # Last case. Stage 0C has the initial player and marker at equal X.
        self.assertEqual((p.byte(0x1F18), p.word(0x40), p.word(0x42)), (11, 0x0101, 0xB1FC))
        tiger_step(p, 1)
        self.assertNotIn(0x13DD36, p.trace)
        self.assertEqual(p.byte(BODY + 2), 2)
        p.put(0x40, 0)
        p.put(0x0A03, 0)
        tiger_step(p, 2)
        self.assertIn(0x13DD36, p.trace)
        self.assertNotIn(0x13DD3D, p.trace)
        p.put(0x0A03, 4)
        tiger_step(p, 3)
        self.assertEqual((p.word(BODY + 5), p.word(BODY + 8)), (3024, 992))
        self.assertTrue(p.byte(BODY + 17) & 0x40)
        self.assertGreater(p.word(BODY + 5), p.word(0x09DD))

    def test_neon_tiger_injected_reaction_edges_stop_before_the_consumers(self):
        for phase, counter, flags, stop, expected in (
                (6, 1, 1, 0x02DB3F, 0), (6, 2, 1, 0x13DE40, 1), (6, 2, 0x81, 0x02DB3F, 2),
                (8, 2, 0, 0x13DE40, 2)):
            p = admission(self.image)
            p.put(BODY + 1, phase)
            p.put(BODY + 48, counter)
            p.put(BODY + 51, flags)
            p.run(0x00D9CB, stop=(0x02DB3F, 0x13DE40))
            self.assertEqual((p.pc, p.byte(BODY + 48)), (stop, expected))
            self.assertEqual(p.byte(BODY + 1), 2 if phase == 8 else 6)

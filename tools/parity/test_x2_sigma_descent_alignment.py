"""B275. Preserve both corridor entries and compare complete visits after Zero releases X."""
from contextlib import nullcontext
from functools import lru_cache
from hashlib import sha256
import json
import os
from struct import unpack
import sys
import unittest
from unittest.mock import patch

import annotated_routines as asm
import native_x2_sigma_descent as drop
import native_stage_jobs as jobs
import native_tile_programs as tiles
import native_layouts as layouts
import native_resource_streams as streams
from native_probe import Probe
from linux_movie_audit import require

REFERENCE = asm.ROOT / "docs/parity/cloud-reviews/b275-sigma-shaft-alignment.json"


def characters(image):
    p = Probe(image, db=6)
    p.put(0x4210, 128)
    p.x = 0
    p.run(0x87AF, limit=3000)
    ports = [(a & 65535, v) for a, v in p.writes if 0x2115 <= a & 65535 <= 0x2119]
    require(ports[:3] == [(0x2115, 128), (0x2116, 0), (0x2117, 16)] and
            [r for r, _ in ports[3:]] == [0x2118, 0x2119] * 256, "Different initial patterns")
    first = bytes(v for _, v in ports[3:])
    report = jobs.catalogue("X2", image)
    req = report["stages"][5]
    _, queue = jobs.probe(image, report, int(req["selector"], 16), deferred=False)
    require(len(queue) == 1 and unpack("<BHHHB", queue[0]) == (128, 0x1100, 28160, 0, 127),
            "Changed X2 final stage DMA")
    dynamic = tiles.catalogue("X2", image)
    require(len(dynamic["stages"][5]["selectors"]) == 1 and not tiles.probe(image, dynamic, 5, 0)[1],
            "Unexpected dynamic tile stream")
    p, _ = streams.probe("X2", image, int(req["resource"], 16))
    return first + bytes(p.byte(0x7F0000 + j) for j in range(28160))


def projection(image):
    chars = characters(image)
    spec = layouts.GAMES["X2"]
    row = layouts.pointer_rows(image, spec)[5]
    fg, bg = (layouts.read_layer(layouts.Footprint(image), spec, row, back) for back in (False, True))

    @lru_cache(maxsize=None)
    def strip(word, v):
        v ^= 7 if word & 0x8000 else 0
        base = (word & 1023) * 32 + v * 2
        pixels = bytearray()
        for x in range(8):
            bit = x if word & 0x4000 else 7 - x
            ink = sum(((chars[base + off] >> bit) & 1) << k for k, off in enumerate((0, 1, 16, 17)))
            pixels.append(((word >> 10 & 15) << 4) | ink if ink else 0)
        return pixels

    def plane(layer, column, top):
        result = bytearray()
        # The first visible line samples vertical scroll + 1.
        for y in range(top + 1, top + 225):
            scene = layer.layout.grid[(y >> 8) * layer.layout.width + column]
            maps = layer.map_words(scene)
            for x in range(0, 256, 8):
                cell = maps[(y >> 4 & 15) * 16 + x // 16]
                word = layer.maps[cell][(y >> 3 & 1) * 2 + (x >> 3 & 1)]
                result.extend(strip(word, y & 7))
        return result

    rows = []
    for k in (0, 13, 26, 39, 52, 200):
        cy = 1923 + (1 + 23 * k) // 4
        a = plane(fg, 14, cy)
        b = plane(bg, 7, (cy >> 1) + 128)
        joint = bytes(x if x and (x & 128 or not y & 128) else y for x, y in zip(a, b))
        palette = asm.read(image, 0x05F094 + 32 * min(k // 13, 4), 32)
        samples = [slot & 15 for slot in joint if 96 < slot & 127 < 112]
        words = b"".join(palette[i*2:i*2+2] for i in samples)
        rows.append(dict(visit=354 + k, bg1=sha256(a).hexdigest(), bg2=sha256(b).hexdigest(),
                         visible=len(samples), shade=sha256(words).hexdigest()))
    return rows


def route(image, start, held):
    p = drop.initial(image)
    # Choose the current and previous upper-room X before the first dispatcher.
    for address in (0x09DD, 0x09FA):
        p.put(address, start, 2)
    play = drop.play
    motion, sites = [], []
    watch = {0x08DCED, 0x08C664, 0x08A757, 0x08BE8C, 0x08BE91, 0x00D928,
             0x08A78A, 0x08D199, 0x08A776, 0x08DD29, 0x08B6B4}

    def step(probe, keys=0):
        if probe is p and motion:
            keys = 256 if len(motion) <= held else 0
        play(probe, keys)
        if probe is not p or not motion and 0x29C3D8 not in p.trace:
            return
        x, y, _, _ = drop.world(p)
        motion.append((x * 256 + p.byte(0x09DC), y * 256 + p.byte(0x09DF),
                       p.word(0x09F2), -p.word(0x09F4) & 65535))
        sites.append(watch.intersection(p.trace))

    # The independent full-pool experiment forks at absolute visit 2463.
    # Only the original route reaches its pre-allocation point at that visit.
    allocation = nullcontext() if start == 3648 else patch.object(drop, "blocked", return_value=[])
    with patch.object(drop, "initial", return_value=p), patch.object(drop, "play", step), allocation:
        result = drop.replay(image)
    return result, motion, sites


def fall(t):
    n = min(23, t)
    return 32 * n * (n + 1) + 1472 * (t - n)


def virus_window(image):
    """Recreate the five overlapping weapon samples without replaying either full fight."""
    from test_x2_room_effects import VIRUS, replacement, virus_visit

    v = replacement(image)
    v.put(0x09DD, 3632, 2)
    v.put(0x09E0, 3502, 2)
    for t in range(1, 711):
        virus_visit(v, t)
    require(v.word(VIRUS + 2) == 0x0C0A and v.byte(VIRUS + 39) == 64,
            "Unexpected stationary virus receiver")

    # Retain the actual $5E actor and give it the packaged contact position.
    # Use the lower camera and the room's real foreground for player sweeps.
    p = drop.initial(image)
    for a in range(0x0D18, 0x1E18):
        p.put(a, v.byte(a) if VIRUS <= a < VIRUS + 64 else 0)
    for a, value in ((VIRUS+5, 3695), (VIRUS+8, 3471), (0x1E5D, 3584), (0x1E60, 3328),
                     (0xB5, 3584), (0xB7, 3328), (0x1E7A, 3584), (0x1E7C, 3328)):
        p.put(a, value, 2)
    p.put(VIRUS+4, 213)
    # The active action $42 has already consumed the direction sequence.
    for off, value in ((0, 1), (1, 2), (2, 0x42), (3, 0), (4, 74), (14, 0x81), (0x11, 0x40),
                       (0x1E, 64), (0x27, 32), (0x2B, 4), (0x2E, 0x3B), (0x50, 0),
                       (0x69, 64), (0x6E, 0), (0xA3, 0), (0xA5, 0)):
        p.put(0x09D8+off, value)
    for off, value in ((5, 3687), (8, 3503), (0x20, 0xA153), (0x31, 0x9609), (0x5C, 376), (0x5F, 0xFA80)):
        p.put(0x09D8+off, value, 2)
    p.put(0x1FD1, 32)
    p.put(0x1FD0, 15)
    return p


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the private X2 USA image")
class Alignment(unittest.TestCase):
    def test_shaft_planes_and_visible_row_six(self):
        self.assertEqual(projection(asm.load_game("X2")), json.loads(REFERENCE.read_text(encoding="utf-8")))

    def test_virus_shoryuken_window_uses_the_logic_clock(self):
        from test_x2_bank08_shoryuken import visit
        from test_x2_room_effects import VIRUS

        base = virus_window(asm.load_game("X2"))
        positions = [(3687, 3503), (3693, 3494), (3699, 3486), (3704, 3478), (3709, 3470)]
        for initial in (0, 1, 247, 248):
            # First overlapping visit increments $09CC for the seventh time.
            hp = [62, 62, 54, 54, 46, 8, 0] if initial & 1 else [64, 62, 62, 54, 54, 0]
            p = drop.fork(base)
            p.put(0x09CC, initial)
            for i in range(6 + len(hp)):
                if i == 11:
                    # Match the test's controlled finishing hit. Keep the
                    # receiver's pending damage flag when reducing HP.
                    p.put(VIRUS+39, (p.byte(VIRUS+39) & 128) | 8)
                record = visit(p, i)  # Same $09CB in both runs.
                if i < 6:
                    self.assertNotIn(0x018C96, p.trace)
                    continue
                if i < 11:
                    self.assertEqual(record[1:3], positions[i-6])
                self.assertEqual((p.word(VIRUS+5), p.word(VIRUS+8)), (3695, 3471))
                self.assertEqual(p.byte(0x09CC), (initial + i + 1) & 255)
                self.assertIn(0x018C96, p.trace)
                self.assertIn(0x08D79A, p.trace)
                self.assertEqual(0x018C9F in p.trace, bool(p.byte(0x09CC) & 1))
                self.assertEqual(0x08D8A5 in p.trace, not p.byte(0x09CC) & 1)
                self.assertEqual(p.byte(VIRUS+39) & 127, hp[i-6])

    def test_supported_approach_to_zero_starts_with_no_vertical_speed(self):
        # The historical handoff at Y=440 falls to the floor. The packaged
        # corridor reaches the same X already walking on the floor at 447.
        image = asm.load_game("X2")
        for x, steps in ((3648, 10), (3649, 11)):
            p = drop.initial(image)
            for a in (0x09DD, 0x09FA):
                p.put(a, x, 2)
            p.put(0x09E0, 447, 2)
            p.put(0x09F2, 376, 2)
            p.put(0x09DA, 0x0202, 2)
            observed = []

            def visit(_=0):
                p.put(0xA1, 0)
                p.put(0xA2, 0)
                drop.play(p, 0)
                observed.append((p.word(0x09DA), p.byte(0x0A7B), p.word(0x09F2), p.word(0x09F4),
                                 p.word(0x09DD) * 256 + p.byte(0x09DC)))

            while len(observed) < 22:
                if p.byte(0x40):
                    drop.Resources(p, visit)
                else:
                    visit()
            self.assertEqual(observed[2][1], 0xBA)
            self.assertEqual(observed[3], (0x043A, 0, 0, 0, x * 256))
            for i, row in enumerate(observed[4:]):
                self.assertEqual(row, (0x063A if i <= steps else 0x083A, 0, 65536 - 376, 0,
                                       x * 256 - min(i, steps) * 376))

    def test_alignment_changes_the_stored_horizontal_speed_only_once(self):
        from test_x2_hunter_walk import PLAYER, start, step

        image = asm.load_game("X2")
        for x in (45, 47, 48, 49, 51):
            for vx, vy in ((376, 0), (0, 512), (0, 1408), (944, -784)):
                with self.subTest(x=x, vx=vx, vy=vy):
                    p = start(image, x, 192)
                    p.put(PLAYER + 26, vx, 2)
                    p.put(PLAYER + 28, -vy & 65535, 2)
                    pos = 256 * x + 192
                    speed = 376 if x < 48 else -376
                    for t in range(8):
                        phase = step(p, True)
                        writes = [a & 65535 for a, _ in p.writes if 0x09F2 <= a & 65535 < 0x09F6]
                        self.assertEqual(writes, [0x09F2, 0x09F3] if t == 1 else [], t)
                        self.assertEqual((p.word(0x09F2), -p.word(0x09F4) & 65535),
                                         ((vx if t == 0 else speed) & 65535, vy & 65535), t)
                        if t < 2:
                            self.assertEqual(phase, 4 + 2 * t)
                        elif abs((pos >> 8) - 48) < 2:
                            self.assertEqual(phase, 8)
                            self.assertNotIn(0x08B6C0, p.trace)
                        else:
                            self.assertIn(0x08B6C0, p.trace)
                            pos += speed
                        self.assertEqual((p.word(PLAYER + 5) - 3072) * 256 + p.byte(PLAYER + 4), pos)
                        self.assertEqual((p.word(PLAYER + 8), p.byte(PLAYER + 7)), (655, 0))

    def test_entry_command_support_and_lower_walk(self):
        image = drop.asm.load_game("X2")
        for start, held, release, upper, lower in ((3648, 52, 2136, 10, 48), (3649, 54, 2135, 11, 49)):
            with self.subTest(start=start, held=held):
                result, motion, sites = route(image, start, held)
                self.assertEqual(result.release, release)
                r = [obs for obs in result.rows if obs.tick >= release]
                light = 687 + lower
                self.assertEqual((len(motion), len(r)), (light + 61,) * 2)
                x0 = start * 256 - 376 * upper
                for d, (x, y, vx, vy) in enumerate(motion):
                    walk = 256 * min(max(0, d - 1), 4) + 376 * min(max(0, d - 6), 45)
                    air = 376 * max(0, min(held, d) - 52)
                    approach = 376 * min(max(0, d - 641), lower)
                    first = min(max(0, d - 52), 266)
                    second = max(0, d - 319)
                    self.assertEqual((x, y), (x0 + walk + air - approach,
                                             min(3503 * 256, 447 * 256 + fall(first) + fall(second))), d)
                    self.assertEqual(r[d].player[1], 4 if d <= 50 or d >= 607 else 0, d)
                    if 319 <= d <= 639:
                        self.assertEqual((vx, vy), (0, min(1408, 64 * second)), d)
                    if d >= 640:
                        self.assertEqual((vx, vy), (0 if d == 640 else 65536 - 376, 1408), d)
                        expected = 0x043A if d == 640 else 0x063A if d < 642 + lower else 0x083A
                        self.assertEqual(r[d].player[0], expected, d)
                    if d >= 354:
                        cy = min(3328, (y >> 8) - 128)
                        self.assertEqual(r[d].world[2:], (3584, cy), d)
                        self.assertEqual(r[d].background, (1792, (cy >> 1) + 128), d)
                self.assertEqual(r[318].player[2], 0x9E)
                self.assertIn(0x08DCED, sites[318])
                self.assertTrue({0x08C664, 0x08A757, 0x08BE8C, 0x08BE91} <= sites[319])
                self.assertNotIn(0x00D928, sites[319])
                self.assertIn(0x00D928, sites[320])
                self.assertIn(0x08A78A, sites[342])
                self.assertEqual([o.player[0] for o in r[319:608]], [0x021E] * 289)
                self.assertIn(0x08D199, sites[607])
                self.assertIn(0x08A776, sites[608])
                self.assertEqual((r[607].neo[2], r[608].neo[2]), (0x0202, 0x0402))
                self.assertEqual([o.player[0] for o in r[608:640]], [0x041E] * 32)
                self.assertEqual(r[639].player[2], 0xBA)
                self.assertIn(0x08DD29, sites[639])
                self.assertIn(0x08B6B4, sites[642 + lower])
                self.assertEqual([d for d, obs in enumerate(r) if 0x08C981 in obs.sites],
                                 list(range(354, 554, 13)))
                self.assertEqual([d for d, obs in enumerate(r) if 0x2AE02D in obs.sites],
                                 list(range(light, light + 61, 15)))


if __name__ == "__main__":
    if sys.argv[1:] == ["--write"]:
        REFERENCE.write_text(json.dumps(projection(asm.load_game("X2")), indent=2) + "\n", encoding="utf-8")
    else:
        unittest.main()

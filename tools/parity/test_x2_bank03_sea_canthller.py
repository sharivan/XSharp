"""X2 USA Sea Canthller linked part probes."""

from collections import Counter
from copy import deepcopy
import csv
import hashlib
import math
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game, read
from native_probe import C, M, X, Z, Probe
from test_x2_bank01_buster import SHOT, buster, visit


PART = 0x0D58
BODY = 0x0D18
OFFSETS = ((0, 100), (1, 100), (256, 100), (257, 100), (100, 0), (100, 1),
           (100, 224), (100, 225), (1, 1), (256, 224))


def heading(dx, up):
    """X2Cx4Geometry.Heading as an explicit test input. No Cx4 arithmetic in the CPU probe."""
    length = math.isqrt(dx * dx + up * up)
    index = 0 if up == 0 else min(127, (abs(up) * 128 - 1) // length)
    angle = int(math.asin(index / 128) * 256 / math.pi)
    if dx < 0:
        angle = 256 - angle
    if up < 0:
        angle = -angle
    return angle & 511


def beam(image, origin=(400, 400)):
    """Part 1 in action eight. The parent and child coordinates agree before the first update."""
    p = Probe(image, db=6)
    p.run(0x00CE41, limit=1400)
    p.put(0x7F5E, 0)
    p.d = PART
    p.put(PART + 51, BODY, 2)
    p.put(PART + 2, 8)
    p.put(PART + 39, 40)
    p.put(0x09FF, 16)
    for slot in (BODY, PART):
        p.put(slot + 5, origin[0], 2)
        p.put(slot + 8, origin[1], 2)
    for i in range(226):
        p.put(0x6800 + i, 0)
        p.put(0x6900 + i, 0)
    return p


def aim(p, player, camera, source=PART):
    x, y = player
    for addr, value in ((0x09DD, x), (0x09E0, y), (0x1E5D, camera[0]), (0x1E60, camera[1])):
        p.put(addr, value, 2)
    p.put(0x7F86, heading(p.word(source + 5) + 23 - x, y - p.word(source + 8) - 21), 2)


def acquisition_samples(image, origin=(400, 400), left=False, offsets=OFFSETS):
    """Return phase, body command, sound, aim request, heading and signed turn for each camera offset."""
    base = beam(image, origin)
    ox, oy = origin
    base.run(0x0391B2)
    if left:
        # Start just above the beam on the left and let it sweep to 33 before the test visit.
        aim(base, (ox - 77, oy - 21), (ox - 100, oy - 100))
        for tick in range(1, 192):
            base.put(0x09CC, tick)
            base.run(0x0391B2, hooks={0x039671: lambda _: None})
    result = {}
    for sx, sy in offsets:
        p = deepcopy(base)
        p.put(0x09CC, 0)
        aim(p, (ox - 77 if left else ox + 123, oy + 63), (ox - sx, oy - sy))
        commands = []
        p.run(0x0391B2, hooks={0x00851E: lambda cpu: commands.append(cpu.a & 255)}, limit=2500)
        command = next((value for addr, value in p.writes if addr & 65535 == BODY + 59), -1)
        turn = p.byte(PART + 30)
        result[sx, sy] = (p.byte(PART + 3), command, commands[0] if commands else 0,
                          0x039596 in p.trace, p.byte(PART + 31), turn if turn < 128 else turn - 256)
    return result


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank03SeaCanthller(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_real_subtype_dispatch_and_searchlight_initialization(self):
        for subtype, target in enumerate((0x0391B1, 0x0391B2, 0x039384, 0x0391B1, 0x0391B1,
                                          0x0391B1, 0x0393F8, 0x0391B1)):
            p = beam(self.image)
            p.put(PART, 1, 2)
            p.put(PART + 10, 0x2A | subtype << 8, 2)
            p.run(0x0390C5)
            entry = 0x06CC5A + 8 * subtype
            self.assertEqual((p.byte(PART + 1), p.byte(PART + 2), p.byte(PART + 39)),
                             (2, p.byte(entry + 6), p.byte(entry + 2)))
            p.put(BODY + 5, 500, 2)
            p.put(BODY + 8, 700, 2)
            p.run(0x0390C5, stop={0x03916C})
            self.assertEqual((p.word(PART + 5), p.word(PART + 8)), (500, 700))
            self.assertEqual(p.trace[p.trace.index(0x039169) + 1], target)
            if subtype == 1:
                self.assertEqual((p.byte(PART + 3), p.word(PART + 30)), (2, 0xE0FF))
                self.assertEqual((p.word(0x1FA8), p.word(0x1FAA)), (0x1317, 0))
                self.assertEqual([p.byte(a) for a in (0x8ED, 0x8F4, 0xC5)], [0] * 3)
                self.assertEqual([(a & 65535, b) for a, b in p.writes if 0x2126 <= a & 65535 <= 0x212F],
                                 [(0x212A, 0), (0x212B, 0), (0x212E, 23), (0x212F, 19),
                                  (0x2126, 255), (0x2127, 0)])

    def test_reflecting_parent_and_retained_piece_have_independent_damage_passes(self):
        pellet = buster(self.image, 0)
        visit(pellet)

        def shoot(p, x, y):
            for j in range(64):
                p.put(SHOT + j, pellet.byte(SHOT + j))
            p.put(SHOT + 5, 128 + x, 2)
            p.put(SHOT + 8, 128 + y, 2)

        def dispatch(p, owner):
            p.p |= M | X
            p.d = owner
            p.put(owner + 14, 1 if owner == BODY else 0x81)
            p.run(0x07D82B if owner == BODY else 0x0390C5,
                  hooks={0x00851E: lambda _: None}, limit=4000)
            return p.byte(SHOT + 1)

        base = beam(self.image, (128, 128))
        base.d = BODY
        base.put(BODY, 1, 2)
        base.put(BODY + 10, 0x29)
        base.run(0x07D776)
        base.put(BODY + 1, 2)
        base.put(BODY + 8, 128, 2)
        base.put(0x1F5C, 0)
        self.assertEqual((base.word(BODY + 32), base.byte(BODY + 39), base.byte(BODY + 40)), (0xCB2C, 127, 0))
        for x, y in ((-39, 0), (-38, 0), (52, 0), (53, 0), (0, -19), (0, -18), (0, 16), (0, 17)):
            p = deepcopy(base)
            shoot(p, x, y)
            self.assertEqual(dispatch(p, BODY), 4 if -38 <= x <= 52 and -18 <= y <= 16 else 2)

        for subtype, (x, y) in enumerate(((45, -2), (24, 11), (-1, -12), (-26, -17), (-32, -1))):
            p = deepcopy(base)
            p.d = PART
            p.put(PART, 1, 2)
            p.put(PART + 10, 0x2A | subtype << 8, 2)
            p.run(0x0390C5)
            p.put(0x7F86, 0, 2)  # Cx4 aim input if the searchlight needs it.
            p.put(PART + 39, 1)
            shoot(p, x, y)
            self.assertEqual(dispatch(p, BODY), 4)
            self.assertEqual(dispatch(p, PART), 4)
            self.assertEqual(p.byte(PART + 39), 1)
            shoot(p, x, y)
            p.put(0x1F5C, 1)
            self.assertEqual(dispatch(p, PART), 4)
            p.put(0x1F5C, 0)
            shoot(p, x, y)
            self.assertEqual(dispatch(p, PART), 6)
            self.assertEqual((p.byte(BODY + 63), p.byte(PART + 39)), (5, 128))
            for _ in range(3):
                shoot(p, x, y)
                self.assertEqual(dispatch(p, PART), 2)
                self.assertEqual(dispatch(p, BODY), 4)
                self.assertEqual((p.byte(BODY + 63), p.byte(PART + 39)), (5, 0))

    def test_narrow_fixed_color_follows_wrapped_rng_offset_and_ordered_coldata_writes(self):
        # $03:930B uses a byte index even beyond the eight contiguous ramp entries.
        # The NMI ORs channel selectors into the raw bytes, allowing later writes
        # to replace earlier channels ($08:8118..812A).
        colors = bytearray()
        for sample in range(256):
            channels = [0] * 3
            for raw, select in zip(read(self.image, 0x06CD3A + (sample * 3 & 255), 3), (32, 64, 128)):
                for channel in range(3):
                    if (raw | select) & (32 << channel):
                        channels[channel] = raw & 31
            packed = channels[0] | channels[1] << 5 | channels[2] << 10
            colors.extend(packed.to_bytes(2, "little"))
        self.assertEqual(hashlib.sha256(colors).hexdigest(),
                         "67398021fe38c61bf0e79322aa9a69a10d6963f633768a06e8ae0bd6b67cd00d")
        p = beam(self.image)
        p.put(PART + 3, 4)
        p.put(PART + 30, 0x2002, 2)
        aim(p, (523, 463), (300, 300))
        for tick, seed in enumerate((0, 1, 7, 85, 86, 127, 255)):
            p.put(0x09CC, tick)
            p.put(0x09D6, seed, 2)
            p.run(0x0391B2, limit=2500, hooks={0x00851E: lambda _: None})
            self.assertEqual(p.trace.count(0x08CB42), 1)
            self.assertEqual((p.byte(0xC5), p.byte(0xC6), p.byte(0xC8)), (0x22, 2, 0 if tick & 1 else 0x22))
            self.assertEqual(span(p, 0xCB, 3), read(self.image, 0x06CD3A + (3 * p.byte(0x09D6) & 255), 3))

    def test_half_open_exclusions_and_strict_rearm_distance(self):
        d = PART
        for i, box in enumerate(((768, 1152, 1216, 1344), (2112, 2240, 1152, 1664), (2688, 2944, 1152, 1280))):
            self.assertEqual([int.from_bytes(read(self.image, 0x06CD52 + 8 * i + 2 * j, 2), "little")
                              for j in range(4)], list(box))
            x0, x1, y0, y1 = box
            for x in (x0 - 1, x0, x1 - 1, x1):
                for y in (y0 - 1, y0, y1 - 1, y1):
                    p = self.probe(d)
                    p.put(0x09DD, x, 2)
                    p.put(0x09E0, y, 2)
                    p.run(0x039561)
                    inside = x0 <= x < x1 and y0 <= y < y1
                    self.assertEqual((bool(p.p & C), p.x, p.m, p.ix), (inside, 8 * i if inside else 24, 8, 8))
        for dx in (-1024, -1023, 0, 1023, 1024):
            for dy in (-1024, -1023, 0, 1023, 1024):
                p = self.probe(d)
                p.put(d + 3, 6)
                p.put(d + 5, 5000, 2)
                p.put(d + 8, 5000, 2)
                p.put(0x09DD, 5000 + dx, 2)
                p.put(0x09E0, 5000 + dy, 2)
                p.run(0x0391B2)
                inside = abs(dx) < 1024 and abs(dy) < 1024
                self.assertEqual((0x039561 in p.trace, p.byte(d + 3)), (inside, 0 if inside else 6))
        p = self.probe(d)
        p.put(d + 3, 6)
        for a, value in ((d + 5, 800), (d + 8, 1200), (0x09DD, 800), (0x09E0, 1220)):
            p.put(a, value, 2)
        p.run(0x0391B2)
        self.assertEqual(p.byte(d + 3), 6)
        p.put(0x09E0, 1215, 2)
        p.put(0x1F5D, 1)
        p.run(0x0391B2)
        self.assertEqual(p.byte(d + 3), 0)
        p.run(0x0391B2)
        self.assertEqual(p.byte(d + 3), 2)
        p.run(0x0391B2)
        self.assertEqual(p.byte(d + 3), 6)

    def test_sweep_and_narrow_inhibit_tests_in_order(self):
        d = PART
        base = beam(self.image)
        base.run(0x0391B2)
        aim(base, (523, 463), (300, 300))
        for phase in (2, 4):
            for seed, value, blocked_phases in (
                (0x09DD, 800, (2, 4)), (0x1F5D, 1, (2, 4)), (BODY + 59, 128, (2, 4)),
                (d + 39, 0, (2, 4)), (0x09FF, 0, (4,)), (0x09DD, 1424, (2,)),
            ):
                p = deepcopy(base)
                p.put(d + 3, phase)
                p.put(0x1F5F, 0x1D33BE, 3)
                if seed == 0x09DD and value == 800:
                    p.put(0x09E0, 1220, 2)
                p.put(seed, value, 2 if seed == 0x09DD else 1)
                p.run(0x0391B2, limit=2500)
                stopped = phase in blocked_phases
                self.assertEqual((0x03963F in p.trace, 0x039671 in p.trace), (stopped, not stopped))
                if stopped:
                    self.assertEqual((p.byte(d + 3), span(p, 0xCB, 3)), (6, span(p, 0x1F5F, 3)))
                    self.assertNotIn(0x039596, p.trace)

    def test_camera_edges_gate_both_command_and_angle_request_in_both_directions(self):
        for left in (False, True):
            for (sx, sy), result in acquisition_samples(self.image, left=left).items():
                if 1 <= sx <= 256 and 1 <= sy <= 224:
                    self.assertEqual(result, (4, 64, 115, True, 224 if left else 32, -2 if left else 2))
                else:
                    self.assertEqual(result, (2, -1, 0, False, 32 if left else 223, -1))

    def test_wide_and_narrow_aim_result_bounds_preserve_ordered_cx4_parameters(self):
        d = PART
        p = beam(self.image)
        aim(p, (523, 463), (300, 300))
        for site, radius in ((0x039508, 16), (0x03952F, 4)):
            for center in (30, 128, 224):
                p.put(d + 31, center)
                for sampled in (0, center - radius, center - radius + 1, center, center + radius,
                                center + radius + 1, 255, 256, 511, 65535):
                    p.put(0x7F86, sampled, 2)
                    p.put(d + 56, 0xAF)
                    p.run(site)
                    self.assertEqual((bool(p.p & Z), p.m, p.ix, p.d, p.db),
                                     (center - radius < sampled <= center + radius, 8, 8, d, 6))
                    self.assertEqual(p.byte(d + 56), sampled if sampled < 256 else 0xAF)
                    ports = [(a & 65535, n) for a, n in p.writes if 0x7F80 <= a & 65535 <= 0x7F85]
                    self.assertEqual(ports, [(0x7F80, 156), (0x7F81, 255), (0x7F83, 42),
                                             (0x7F84, 0), (0x7F82, 0), (0x7F85, 0)])
                    self.assertIn(0x7E2683, p.trace)
                    self.assertIn((0x7F4F, 31), [(a & 65535, n) for a, n in p.writes])
        p.put(0x0A62, 128)
        p.run(0x03952F)
        self.assertEqual(p.p & Z, 0)
        self.assertNotIn(0x039596, p.trace)

    def test_lock_saves_colors_and_uses_player_center_for_direction(self):
        d = PART
        p = beam(self.image)
        p.run(0x0391B2)
        p.put(0xCB, 0xA31DBC, 3)
        p.put(0x09CC, 1)
        for player_x in (399, 400, 401):
            q = deepcopy(p)
            aim(q, (player_x, 463), (300, 300))
            # Isolate the direction compare from the physical aim calculation.
            q.put(0x7F86, 223, 2)
            q.run(0x0391B2, limit=2500)
            self.assertEqual((q.byte(d + 3), q.word(d + 30), q.byte(d + 55), q.byte(BODY + 59)),
                             (4, 0xE0FE if player_x < 400 else 0x2002, 0, 64))
            self.assertEqual((span(q, 0x1F5F, 3), span(q, 0xCB, 3)), (bytes((188, 29, 163)), bytes((255, 255, 0))))
            self.assertNotIn(0x03925D, q.trace)
            self.assertEqual([n for a, n in q.writes if a & 65535 == 0x7F4F], [0x22, 0x1F])
            self.assertLess(q.trace.index(0x039671), q.trace.index(0x039596))

    def test_narrow_hit_or_inhibit_precedes_second_reversal_release_even_offscreen(self):
        d = PART
        base = beam(self.image)
        base.put(d + 3, 4)
        base.put(d + 30, 0xDE02, 2)
        base.put(d + 55, 1)
        base.put(0x1F5F, 0xA31DBC, 3)
        base.put(BODY + 59, 4)
        aim(base, (523, 463), (400, 300))
        self.assertEqual(base.word(0x7F86), 224)
        for hurt, hp, armor in ((0, 16, 0), (0, 16, 4), (0, 1, 0), (0, 128, 0), (8, 16, 0)):
            p = deepcopy(base)
            p.put(0x0A62, hurt)
            p.put(0x09FF, hp)
            p.put(0x1FD0, armor)
            p.run(0x0391B2, limit=2500)
            self.assertEqual((p.byte(d + 3), p.word(d + 30), p.byte(d + 55), p.byte(BODY + 59)),
                             (2, 0xE0FF, 0, 0))
            self.assertEqual(span(p, 0xCB, 3), bytes((188, 29, 163)))
            self.assertEqual((0x039596 in p.trace, 0x08DBE4 in p.trace), (not hurt, not hurt))
            self.assertEqual(p.trace.count(0x08CB42), 1)
            self.assertNotIn(0x0394E6, p.trace)
            if hurt:
                self.assertEqual((p.byte(0x09FF), p.byte(0x0A7B), p.byte(0x09FE)), (16, 0, 0))
            else:
                self.assertLess(p.trace.index(0x08DBE4), p.trace.index(0x03934B))
                self.assertEqual((p.byte(0x09FE), p.byte(0x0A08), p.byte(0x0A07)), (1, 1, 8))
                self.assertEqual((p.byte(0x09FF), p.byte(0x0A7B)), (143, 0x8E) if hp == 16 else (128, 0x8C))
        p = deepcopy(base)
        p.put(d + 55, 0)
        p.put(0x7F86, 220, 2)
        p.run(0x0391B2, limit=2500)
        self.assertEqual((p.byte(d + 3), p.byte(BODY + 59), p.byte(0x09FF)), (4, 4, 16))
        self.assertNotIn(0x08DBE4, p.trace)

    def test_two_reversals_take_193_or_194_continuous_narrow_visits(self):
        d = PART
        for direction, initial, end in ((2, 32, 193), (-2, 224, 194)):
            p = beam(self.image)
            p.put(d + 3, 4)
            p.put(d + 30, direction)
            p.put(d + 31, initial)
            p.put(BODY + 59, 64)
            p.put(0x0A62, 8)
            aim(p, (523, 463), (400, 300))
            commands = []
            for visit in range(1, end + 1):
                p.put(0x09CC, visit)
                p.run(0x0391B2, hooks={0x039671: lambda _: None,
                                      0x00851E: lambda cpu: commands.append(cpu.a & 255)})
                self.assertEqual((p.trace.count(0x08CB42), 0x03934B in p.trace), (1, visit == end))
                if visit == end - 97:
                    self.assertEqual((p.byte(d + 31), p.byte(d + 55)), (224 if direction == 2 else 30, 1))
                if visit < end:
                    self.assertEqual((p.byte(d + 3), p.byte(BODY + 59)), (4, 64))
            self.assertEqual((p.byte(d + 3), p.word(d + 30), p.byte(d + 55), p.byte(BODY + 59)), (2, 0xE0FF, 0, 0))
            self.assertEqual(commands, [0x2D] * 24)

    def test_existing_searchlight_fixture_advances_both_captures_without_reseeding_phase(self):
        # Reuse the same public inputs as SeaCanthllerSearchlightTests. The separate camera
        # boundary controls above exercise alignments that these two capture segments miss.
        fixture = ROOT / "XSharp.Tests/Fixtures/Enemies/sea-canthller-searchlight.csv"
        counts = Counter()
        previous = None
        with fixture.open(encoding="utf-8-sig", newline="") as stream:
            for row in csv.DictReader(stream):
                data = {key: int(value) for key, value in row.items()}
                if previous != data["capture"]:
                    p = beam(self.image)
                    p.put(PART + 3, 0)
                    previous = data["capture"]
                    counts["segments"] += 1
                marker = (previous, data["frame"])
                self.assertEqual((p.byte(PART + 3), p.word(PART + 30), p.byte(PART + 55)),
                                 (data["step"], data["angleWord"], data["bounces"]), marker)
                for address, key in ((0x09CC, "tick"), (0x09FF, "health"), (0x0A62, "hurt"),
                                     (BODY + 59, "command"), (0x1F5D, "disabled"), (0x1F5A, "teardown")):
                    p.put(address, data[key])
                p.put(BODY + 5, data["x"], 2)
                p.put(BODY + 8, data["y"], 2)
                # Let the child copy the body position before evaluating the camera and aim.
                aim(p, (data["playerX"], data["playerY"]), (data["camX"], data["camY"]), source=BODY)
                sounds = []
                p.run(0x039132, stop={0x03916C, 0x03915F}, hooks={
                    0x039671: lambda _: None,  # transfer already covered by test_x2_banks01_03
                    0x00851E: lambda cpu: sounds.append(cpu.a & 255),
                }, limit=1800)
                self.assertEqual((p.word(PART + 5), p.word(PART + 8)), (data["x"], data["y"]))
                command = next((v for a, v in p.writes if a & 65535 == BODY + 59), -1)
                self.assertEqual((sounds, int(0x03933B in p.trace), command, p.trace.count(0x08CB42)),
                                 ([data["sound"]] if data["sound"] else [], data["hit"],
                                  data["nextCommand"], data["draws"]), marker)
                counts["visits"] += 1
                counts["aim"] += p.trace.count(0x039596)
                counts["hit"] += int(0x03933B in p.trace)
                counts["lock"] += int(0x039267 in p.trace)
                counts["release"] += int(0x03934B in p.trace)
        self.assertEqual(counts, dict(segments=2, visits=976, aim=470, hit=4, lock=2, release=2))


if __name__ == "__main__":
    unittest.main()

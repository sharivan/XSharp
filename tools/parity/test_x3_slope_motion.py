"""X3 half and quarter slopes, nested floor dispatch and slippery transitions.

Only the stage 2 runs below execute the player controller. Other tests isolate
the collision dispatcher or individual material handlers. Cursor resets do not
model DMA. Synthetic coordinates, flags and map cells are local to each Probe.
"""
from collections import Counter
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_materials as materials
from native_probe import C, M, N, V, Z, Probe
from test_x3_bank01_03_hud import foreground


PLAYER = 0x09D8


def signed(value):
    return value - 65536 if value >= 32768 else value


def place(p, x, y):
    for a, v in ((0x09DD, x), (0x09E0, y), (0x09FA, x), (0x09FC, y), (0x09F8, 0xB404)):
        p.put(a, v, 2)
    p.put(0x09DC, 64)
    p.put(0x09DF, 128)
    p.put(0x09FF, 16)


def ice_slope_runs(image):
    """Map (downhill sign, sampled before visit one) to rows at visits 0..13.

    The original stage 2 foreground supplies the terrain. For a local physics
    test place a standing player at X=872.25 with collision bottom 682.5 for
    positive motion. Use X=3288.25 and bottom 1530.5 for negative motion.
    Starting at x=832, y=672, the rightward top row is 8C 8B 8A 89 then
    empty. Below that row are four BA then BB through x=959. Starting at
    x=3264, y=1520, the leftward top row is 85 86 87 88. Below are four
    B9 with BB to the left from x=3184 through x=3263. Values are hex.
    No walker velocity or input. Both starts supply floor bit four.
    The sampled case additionally executes the late terrain pass at visit
    zero, arming the native drift before the first scheduled player update.
    x, y and bottom are absolute subpixels. dx and dy are per-visit changes.
    The nominal bottom is Y+17, one past the box's last included pixel.
    """
    base = foreground(image, 2)
    base.trace.clear()
    base.writes.clear()
    results = {}
    for direction, x0, y0 in ((1, 872, 665), (-1, 3288, 1513)):
        for sampled in (False, True):
            p = deepcopy(base)
            place(p, x0, y0)
            for a, v in ((0x1E5D, x0 - 128), (0x1E60, y0 - 128), (0x1E66, x0 - 128),
                         (0x1E68, x0 - 128), (0x1E6C, y0 - 128), (0x09D6, 0x8A95)):
                p.put(a, v, 2)
            for a, v in ((0x1F18, 9), (0x09D9, 2), (0x09DA, 0), (0x09F6, 64), (0x0A03, 4)):
                p.put(a, v)
            if sampled:
                p.run(0x00D9F7, stop=(0x00DA08,), limit=3000)
            rows = []
            for t in range(14):
                if t:
                    p.put(0x09D3, 0)
                    p.put(0xA4, 0)
                    for a in range(0xE8, 0xEE):
                        p.put(a, 0)
                    p.run(0x00D957, limit=20000)
                    order = (0x048000, 0x04B876, 0x04B892, 0x04B8AC, 0x04B8DE, 0x00D9F7, 0x04C537)
                    indices = [p.trace.index(pc) for pc in order]
                    if indices != sorted(indices) or p.byte(0x1F2E):
                        raise ValueError("Expected player decay before the final terrain service")
                x = p.word(0x09DD) * 256 + p.byte(0x09DC)
                y = p.word(0x09E0) * 256 + p.byte(0x09DF)
                rows.append(dict(visit=t, x=x, y=y, bottom=y + 17 * 256,
                                 dx=x - rows[-1]["x"] if t else 0, dy=y - rows[-1]["y"] if t else 0,
                                 slope=signed(p.word(0x0A7F)), flat=signed(p.word(0x0A8C)),
                                 vx=signed(p.word(0x09F2)), vy=signed(p.word(0x09F4)),
                                 action=p.byte(0x09DA), step=p.byte(0x09DB), flags=p.byte(0x0A03),
                                 material=p.byte(0x0A06), base=int(0x04C7FF in p.trace)))
            results[direction, sampled] = rows
    return results


def height(shape, u):
    """Use the dispatcher's one-based input in the range 1..16."""
    left = (16, 8, 8, 0, 16, 12, 8, 4, 12, 8, 4, 0)[shape - 1]
    return left + sign(shape) * (u >> (1 if shape <= 4 else 2))


def sign(shape):
    return -1 if shape in (1, 2, 5, 6, 7, 8) else 1


def material_case(p, game, code, u, v, *, center=True, active=1, slope=0, flat=666, offset=16, top=512):
    """Resume after the material read, retaining the signed nominal offset on the stack."""
    spec = materials.SAMPLERS[game]
    p.d, p.x, p.s, p.p, p.a = 0, PLAYER, 0x1FE, M | C | V, 0xA500 | code
    p.put(0x1FF, offset)
    p.put(0x1F1C if game == "X1" else 0x1F2E, active)
    p.put(PLAYER + 0x2B, 4)
    p.put(PLAYER + 0xA7, slope, 2)
    p.put(PLAYER + 0xB4, flat, 2)
    p.put(8, 0x84 if center else 4)
    p.put(10, top, 2)
    p.put(12, u)
    p.put(14, v)
    # Keep a clear lateral sample area on the bit-six tests.
    p.put(spec.material, 0x7FC000, 3)
    place(p, 0x220, 0x210)
    p.run(spec.store, stop=(spec.call + 3,), limit=1500)
    if (p.pc, p.d, p.db, p.s, p.m, p.ix, p.word(0x28), p.word(0x2C),
            p.byte(PLAYER + 46), p.byte(PLAYER + 43), p.byte(PLAYER + 7)) != (
                spec.call + 3, 0, 0x86 if game == "X1" else 6, 0x1FF, 8, 16,
                2 * (code & 63), PLAYER, code, 0, 128):
        raise ValueError("Unexpected floor return before the caller publishes support")
    return (p.a & 255, p.word(0x09E0), p.word(0x09DD) * 256 + p.byte(0x09DC) - 0x22040,
            signed(p.word(0x0A7F)), signed(p.word(0x0A8C)))


def floor_at(p, x, y, *, center=True, active=128):
    """Place a single foot sample at x,y with six pixels of extra reach."""
    place(p, x, y - 22)
    p.d, p.x, p.p = 0, PLAYER, M
    p.put(0x0A01, 0)
    p.put(0x0A02, 16)
    p.put(0x0A03, 0)
    p.put(0x1F2E, active)
    p.put(0x0A7F, 32, 2)
    p.put(0x0A8C, 77, 2)
    p.put(8, 134 if center else 6)
    p.run(0x04C4F7, limit=2000)
    return [v for a, v in p.writes if a & 65535 == 0x0A06]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3SlopeMotionTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_two_stage_2_slopes_transfer_speed_to_level_ice(self):
        for (direction, sampled), rows in ice_slope_runs(self.image).items():
            with self.subTest(direction=direction, sampled=sampled):
                right = direction > 0
                x, y, ramp, loss = (872, 665, 6, 15) if right else (3288, 1513, 7, 17)
                self.assertEqual((rows[0]["x"], rows[0]["y"]), (256 * x + 64, 256 * y + 128))
                for i, row in enumerate(rows):
                    armed = i > 0 or sampled
                    moved = max(0, i - int(not sampled))
                    decays = max(0, moved - ramp)
                    speed = direction * (1016 - decays * loss)
                    self.assertEqual(row["dx"], speed if moved else 0)
                    self.assertEqual(row["dy"], 256 if 1 <= moved <= 6 else 0)
                    self.assertEqual(row["bottom"], (y + 17 + min(6, moved)) * 256 + 128)
                    self.assertEqual((row["vx"], row["vy"], row["flags"], row["action"], row["step"]),
                                     (0, 0, 4, 0, 2 if i else 0))
                    self.assertEqual(row["base"], int(2 <= moved < ramp))
                    if moved >= ramp:
                        self.assertEqual((row["material"], row["slope"], row["flat"]), (0xBB, 0, speed))
                    else:
                        code = (0x8A if moved < 2 else 0x89) if right else (0x86 if moved < 3 else 0x85)
                        self.assertEqual((row["material"], row["slope"], row["flat"]),
                                         (code, direction * 1024, 0) if armed else (0, 0, 0))

    def test_every_column_equality_one_deeper_and_edge_rejection(self):
        p = Probe(self.image, db=6)
        for shape in range(1, 13):
            for u in range(1, 17):
                h = height(shape, u)
                for v, center in ((h, True), (h + 1, True), (128, False)):
                    # 0 and 17 are injected boundaries. Ordinary samples give
                    # 1..16. The base handler can submit 128 to the center.
                    result = material_case(p, "X3", shape, u, v, center=center, slope=123)
                    accepted = center and v > h
                    self.assertEqual(result, (1, 512 + h - 17, 0, 0, 0) if accepted else
                                     (0, 528, 0, 123, 666), (shape, u, v, center))
                    self.assertEqual(p.p & (N | Z), 0 if accepted else Z)

    def test_injected_high_coordinate_exposes_carry_into_subtraction(self):
        # No stock foreground reaches $FFF0. These cases distinguish three
        # instruction orders which agree in ordinary coordinates.
        p = Probe(self.image, db=6)
        for shape, u, expected in ((1, 1, 0xFFEF), (3, 16, 0xFFF0), (5, 1, 0xFFF0),
                                   (5, 9, 0xFFEE), (9, 16, 0xFFF0), (6, 1, 0xFFEB)):
            result = material_case(p, "X3", shape, u, 128, top=0xFFF0)
            self.assertEqual(result[1], expected)

    def test_ice_and_conveyor_bits_are_independent(self):
        p = Probe(self.image, db=6)
        for shape in range(1, 13):
            for status in (0, 64, 128, 192):
                for enabled in (0, 128):
                    for drift in (-600, 0, 600):
                        result = material_case(p, "X3", shape | status, 9, 16, active=enabled, slope=drift)
                        impulse = sign(shape) * (288 if shape <= 4 else 256)
                        speed = max(-1024, min(1024, drift + sign(shape) * 1024)) if status & 128 else 0
                        self.assertEqual(result, (1, 512 + height(shape, 9) - 17,
                                                  impulse if status & 64 else 0,
                                                  speed if enabled else drift, 0 if enabled else 666))
                        self.assertEqual(p.trace.count(0x04C1E5), int(bool(status & 64)))

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in ("X1", "X2")),
                         "Requires the other two original images")
    def test_cross_title_controls_and_negative_offset_extension(self):
        for game, spec in materials.SAMPLERS.items():
            image = asm.load_game(game)
            p = Probe(image, db=0x86 if game == "X1" else 6)
            table = materials.slots(image, spec)
            for shape in range(1, 13):
                # The shared probe record observes the same offsets in all
                # three games. Field ownership is title-specific.
                for u in (1, 9, 16):
                    h = height(shape, u)
                    self.assertEqual(material_case(p, game, shape, u, h)[0], 0)
                    self.assertEqual(material_case(p, game, shape, u, h + 1)[:3], (1, 512 + h - 17, 0))
                    self.assertIn(table[shape], p.trace)
                result = material_case(p, game, shape | 192, 9, 16)
                self.assertEqual(result, (1, 512 + height(shape, 9) - 17,
                                          sign(shape) * (288 if shape <= 4 else 256),
                                          0 if game == "X1" else sign(shape) * 1024,
                                          0 if game == "X3" else 666))
            # Inject a negative offset independently of any production box.
            result = material_case(p, game, 1, 9, 13, offset=0xFB)
            self.assertEqual((p.word(2), result[1]), (251, 272) if game == "X1" else (65531, 528))

    def test_count_stacked_bases_across_original_fourteen_foregrounds(self):
        spec = layouts.GAMES["X3"]
        counts = Counter()
        for row in layouts.pointer_rows(self.image, spec)[:spec.stages]:
            layer = layouts.read_layer(layouts.Footprint(self.image), spec, row, False)
            width = layer.layout.width
            scenes = [layer.map_words(i) for i in range(layer.layout.count)]
            for i, scene in enumerate(layer.layout.grid):
                for cell, word in enumerate(scenes[scene]):
                    material = layer.materials[word]
                    if material & 63 not in (57, 58):
                        continue
                    depth = 0
                    above, index = i, cell
                    while material & 63 in (57, 58):
                        depth += 1
                        index -= 16
                        if index < 0:
                            index += 256
                            above -= width
                        self.assertGreaterEqual(above, 0)
                        material = layer.materials[scenes[layer.layout.grid[above]][index]]
                    self.assertTrue(1 <= material & 63 <= 12 or material in (0x3B, 0xBB))
                    counts[depth, material in (0x3B, 0xBB)] += 1
        self.assertEqual(counts, {(1, False): 391, (1, True): 19, (2, False): 8, (2, True): 7, (3, False): 2})

    def test_real_stack_and_flat_over_base_under_forced_penetration(self):
        for stage, examples in (
            (2, [(3272, 1552, [185, 185, 133], 1517, -992, 0), (824, 688, [186, 187], 534, 0, 77)]),
            (3, [(3112, 2448, [57, 57, 57, 1], 2395, 0, 0), (3560, 2176, [57, 57, 59], 2012, 0, 0)]),
        ):
            p = foreground(self.image, stage)
            for x, y, cells, snap, slope, flat in examples:
                self.assertEqual(floor_at(p, x, y), cells)
                self.assertEqual((p.word(0x09E0), p.byte(0x09DF), p.byte(0x0A03), p.byte(0x0E)),
                                 (snap, 128, 4, 128))
                self.assertEqual((signed(p.word(0x0A7F)), p.word(0x0A8C)), (slope, flat))
                self.assertEqual((p.trace.count(0x04C537), p.trace.count(0x04C544)), (len(cells), len(cells)))
                self.assertEqual(floor_at(p, x, y, center=False), cells[:2])
                self.assertEqual((p.word(0x09E0), p.byte(0x0A03), p.trace.count(0x04C537)), (y - 17, 4, 1))

    def test_base_corner_uses_upper_ice_bit_and_lower_direction(self):
        # A single synthetic scene supplies its two map IDs and material bytes in WRAM.
        p = Probe(self.image, db=6)
        p.put(0x09C2, 0x7FC000, 3)
        p.put(0x7E28C8, 1, 2)
        p.put(0x7E28E8, 2, 2)
        for lower in (57, 58, 121, 122, 185, 186):
            for upper in (5, 133):
                for active in (0, 128):
                    p.put(0x7FC001, upper)
                    p.put(0x7FC002, lower)
                    self.assertEqual(floor_at(p, 72, 112, center=False, active=active), [lower, upper])
                    direction = 1 if lower & 63 == 58 else -1
                    belt = lower & 64
                    slope, flat = 32, 77
                    if active and upper & 128:
                        slope, flat = slope + direction * 64, 0
                    if active and belt:
                        slope, flat = 0, slope if upper & 128 else 0
                    self.assertEqual((p.word(0x09DD) * 256 + p.byte(0x09DC) - 72 * 256 - 64,
                                      p.word(0x09E0), signed(p.word(0x0A7F)), p.word(0x0A8C)),
                                     (direction * 128 if belt else 0, 95, slope, flat & 65535))
        # A missing upper material takes the inner zero path. The center
        # wrapper forces contact despite that return.
        p.put(0x7FC001, 0)
        self.assertEqual(floor_at(p, 72, 112), [186, 0])
        self.assertIn(0x04C54D, p.trace)
        self.assertEqual((p.a & 255, p.byte(0x0A03), p.word(0x09E0)), (1, 4, 80))


if __name__ == "__main__":
    unittest.main()

"""X2 USA spike contact and damage probes."""

from collections import Counter
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
import native_layouts as layouts
from test_x2_bank01_pickups import foreground
from native_probe import Probe, X


# Stage, movement, current and previous player centers from the controlled input.
CASES = (
    (0, "down", 5480, 977, 5480, 976),
    (1, "down", 3688, 1441, 3688, 1440),
    (4, "down", 1400, 1697, 1400, 1696),
    (9, "down", 1816, 1073, 1816, 1072),
    (9, "up", 1816, 1137, 1816, 1138),
    (9, "left", 1829, 1096, 1830, 1096),
    (9, "right", 2010, 1448, 2009, 1448),
)


def prepare(p, x, y, old_x, old_y, armor, immune):
    for addr, v in ((0x09DD, x), (0x09E0, y), (0x09FA, old_x), (0x09FC, old_y), (0x09F8, 0xA153)):
        p.put(addr, v, 2)
    p.put(0x09FF, 16)
    p.put(0x1FD1, 16)
    p.put(0x1FD0, 4 if armor else 0)
    p.put(0x0A62, int(immune))


def spike_damage(image):
    """Use real static foreground cells and the ordinary player terrain pass."""
    results = {}
    stage_id = None
    for stage, direction, x, y, old_x, old_y in CASES:
        if stage != stage_id:
            base = foreground(image, stage)
            stage_id = stage
        for armor in (0, 1):
            for immune in (False, True):
                p = deepcopy(base)
                prepare(p, x, y, old_x, old_y, armor, immune)
                p.run(0x00CF10, stop={0x00CF21}, limit=4000)
                entry = {"down": 0x08D509, "up": 0x08D116, "left": 0x08CFD6, "right": 0x08CFD6}[direction]
                if entry not in p.trace or p.trace.count(0x08DBE4) != int(not immune):
                    raise AssertionError((stage, direction, "damage route"))
                if (p.byte(0x1F2E), p.byte(0x09FF) >> 7, p.byte(0x0A08), p.byte(0x0A7B)) != (
                        (0, 0, 0, 0) if immune else (0, 1, 1, 0x8E)):
                    raise AssertionError((stage, direction, "reaction"))
                results[stage, direction, armor, immune] = (
                    p.byte(0x09FE), p.byte(0x09FF) & 127, x, y, old_x, old_y,
                    p.word(0x09DD), p.word(0x09E0), p.byte(0x0A03))
    return results


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank08Spikes(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_four_directions_nonlethal_spikes_on_native_foregrounds(self):
        results = spike_damage(self.image)
        self.assertEqual(len(results), 28)
        for (stage, direction, armor, immune), result in results.items():
            request, remaining, x, y, old_x, old_y, final_x, final_y, flags = result
            self.assertEqual((request, remaining), (2, 16 if immune else 14 + armor))
            self.assertEqual(flags, {"down": 4, "up": 8, "left": 2, "right": 1}[direction])
            self.assertEqual((final_x, final_y), (old_x, old_y if direction == "up" else y))

    def test_static_nonlethal_cell_distribution_with_supported_material_indices(self):
        spec = layouts.GAMES["X2"]
        counts = Counter()
        outside = set()
        cells = set()
        for stage, row in enumerate(layouts.pointer_rows(self.image, spec)[:spec.stages]):
            layer = layouts.read_layer(layouts.Footprint(self.image), spec, row, False, descriptors=False)
            for scene in range(layer.layout.count):
                for k, word in enumerate(layer.map_words(scene)):
                    if word >= layouts.MAP_COUNT:
                        outside.add((stage, word))
                        continue
                    if read(self.image, row[4] + word, 1)[0] & 63 != 62:
                        continue
                    for i, active in enumerate(layer.layout.grid):
                        if scene != active:
                            continue
                        x = (i % layer.layout.width) * 256 + k % 16 * 16
                        y = (i // layer.layout.width) * 256 + k // 16 * 16
                        cells.add((stage, x, y))
                        counts[stage] += 1
        self.assertEqual(counts, {0: 8, 1: 30, 4: 325, 9: 21})
        self.assertEqual(outside, {(9, 0x04FE), (9, 0x0BFE)})
        self.assertTrue({(0, 5472, 992), (1, 3680, 1456), (4, 1392, 1712), (9, 1808, 1088),
                         (9, 1808, 1104), (9, 2016, 1440)} <= cells)

    def test_d509_and_d116_player_context_and_floor_rejection_after_request(self):
        for player in (False, True):
            for material in (62, 63):
                for y, old_y, flag in ((1137, 1138, 8), (1073, 1072, 4), (1072, 1071, 0)):
                    p = Probe(self.image, d=0x09D8, db=6)
                    prepare(p, 1816, y, 1816, old_y, 1, 0)
                    # Uniform synthetic cells can pair both materials and contexts
                    # without changing the static maps or their material bytes.
                    p.put(0x09C2, 0x7F0000, 3)
                    p.put(0x7F0000, material)
                    p.put(0x0A7F, 0x3030, 2)
                    p.put(0x09E9, 0x44)
                    if player:
                        p.run(0x00CF10, stop={0x00CF21}, limit=4000)
                    else:
                        p.run(0x08CD5E, limit=4000)
                    accepted = player and bool(flag)
                    self.assertEqual((p.byte(0x0A03), p.word(0x09E0)), (flag, 1138 if flag == 8 else y))
                    self.assertEqual(p.byte(0x09FE), (2 if material == 62 else 127) if player else 0)
                    self.assertEqual(0x08D52E in p.trace, not flag)
                    self.assertEqual(0x08DBE4 in p.trace, accepted)
                    self.assertEqual((p.word(0x0A7F), p.byte(0x1F2D)), (0, 64) if accepted else (0x3030, 0))
                    self.assertEqual(p.byte(0x09FF), (0x8F if material == 62 else 0x80) if accepted else 16)
                    self.assertEqual((p.d, p.db, p.m, p.ix), (0x09D8, 6, 8, 8))

    def test_real_stage_nine_floor_subthreshold_and_reaction_gates(self):
        base = foreground(self.image, 9)
        for current_y, immune, lock, block in ((1072, 0, 0, 0), (1073, 1, 0, 0),
                                              (1073, 0, 1, 0), (1073, 0, 0, 1)):
            p = deepcopy(base)
            prepare(p, 1816, current_y, 1816, current_y - 1, 0, immune)
            p.put(0x1F2B, lock)
            p.put(0x0A3C, block)
            p.put(0x0A7F, 0xABCD, 2)
            p.run(0x00CF10, stop={0x00CF21}, limit=4000)
            self.assertEqual((p.byte(0x1F2E), p.byte(0x09FF), p.byte(0x0A7B)), (0, 16, 0))
            self.assertEqual(0x08C314 in p.trace, not lock)
            self.assertEqual(0x08CD5E in p.trace, not (lock or block))
            self.assertEqual(p.byte(0x09FE), 0 if lock or block else 2)
            self.assertEqual((p.byte(0x0A03), p.word(0x0A7F)), (4, 0) if immune else (0, 0xABCD))

    def test_hud_consumes_the_native_health_marker_after_floor_or_ceiling(self):
        base = foreground(self.image, 9)
        for y, previous in ((1073, 1072), (1137, 1138)):
            for armor in (0, 1):
                for immune in (False, True):
                    p = deepcopy(base)
                    prepare(p, 1816, y, 1816, previous, armor, immune)
                    p.run(0x00CF10, stop={0x00CF21}, limit=4000)
                    p.put(0x1F22, 2)  # Existing HUD. Refresh only if health bit seven is set.
                    p.p &= ~X
                    p.run(0xD4A7)
                    self.assertEqual(p.byte(0x09FF), 16 if immune else 14 + armor)
                    second = [v for a, v in p.writes if a == 0x066009]
                    self.assertEqual(second, [] if immune else [52 - 2 * armor])
                    p.run(0xD4A7)
                    self.assertFalse(any(a == 0x066009 for a, _ in p.writes))


if __name__ == "__main__":
    unittest.main()

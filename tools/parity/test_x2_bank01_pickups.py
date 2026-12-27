"""X2 USA pickup misses and timer probes."""

from collections import Counter
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_layouts as layouts
import native_placements as placements
from native_probe import Probe


ITEM = 0x1518


def setup(p, item, selector, parameter, x=128, y=112):
    p.d = item
    p.put(item, 1)
    p.put(item + 5, x, 2)
    p.put(item + 8, y, 2)
    p.put(item + 10, selector | parameter << 8, 2)
    if item == ITEM:
        p.put(0x1E5D, (x - 128) & 65535, 2)
        p.put(0x1E60, (y - 112) & 65535, 2)
    return p


def step(p):
    p.d = ITEM
    for address in (0xE9, 0xEA, 0xA4):
        p.put(address, 0)
    p.run(0x00CFF1, limit=3500)


def flat(image, selector, parameter, game="X2"):
    x1 = game == "X1"
    item = 0x1628 if x1 else ITEM
    p = setup(Probe(image, db=0x86 if x1 else 6), item, selector, parameter)
    p.put(0x0B92 if x1 else 0x9C2, 0x7F0000, 3)
    p.put(0x7F0001, 0x34 if x1 else 0x3B)
    for column in range(16):
        p.put(layouts.GAMES[game].map_base + 2 * (128 + column), 1, 2)
    return p


def foreground(image, stage):
    spec = layouts.GAMES["X2"]
    row = layouts.pointer_rows(image, spec)[stage]
    layer = layouts.read_layer(layouts.Footprint(image), spec, row, False, descriptors=False)
    p = Probe(image, db=6)
    for i, value in enumerate(layer.layout.grid):
        r, c = divmod(i, layer.layout.width)
        p.put(0x7EE800 + 32 * r + c, value)
    for i, value in enumerate(layer.expanded()):
        p.put(spec.map_base + i, value)
    p.put(0x9C2, row[4], 3)
    p.put(0x1FAD, stage)
    return p


def pickup_traces(image):
    """Original static X2 foregrounds, with the camera centered on each pickup.

    Count dispatches from one. Coordinates and rates are in 1/256 pixels with
    positive axes pointing right and down. Keep two visits after first support.
    """
    traces = []
    streams = placements.decode_directory(image, placements.DIRECTORIES["X2"])
    for stage, (_, _, events) in enumerate(streams):
        base = None
        for event in events:
            if event.kind != 0 or event.selector not in (1, 2):
                continue
            if base is None:
                base = foreground(image, stage)
            p = setup(deepcopy(base), ITEM, event.selector, event.parameter, event.x, event.y)
            visits = []
            arrival = None
            for tick in range(1, 65):
                step(p)
                phase = p.byte(ITEM + 2)
                visits.append(dict(
                    x=p.word(ITEM + 5) * 256 + p.byte(ITEM + 4),
                    y=p.word(ITEM + 8) * 256 + p.byte(ITEM + 7),
                    vx=(p.word(ITEM + 26) ^ 32768) - 32768,
                    vy=32768 - (p.word(ITEM + 28) ^ 32768),
                    phase=phase, step=p.byte(ITEM + 3), visible=int(bool(p.byte(ITEM + 14) & 128)),
                    floor=int(bool(p.byte(ITEM + 43) & 4)), collected=int(phase == 6),
                    remaining=p.byte(ITEM + 38), animated=int(0x08C673 in p.trace)))
                if phase == 4 and arrival is None:
                    arrival = tick
                if arrival is not None and tick == arrival + 2:
                    break
            else:
                raise AssertionError((stage, event.index, event.selector, event.x, event.y))
            traces.append(dict(stage=stage, index=event.index, selector=event.selector, parameter=event.parameter,
                               x=event.x, y=event.y, visits=visits))
    return traces


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank01Pickups(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_all_64_original_placements_over_static_foregrounds(self):
        traces = pickup_traces(self.image)
        self.assertEqual(Counter((t["selector"], t["parameter"]) for t in traces),
                         {(1, 128): 7, (1, 129): 3, (2, 128): 41, (2, 130): 13})
        outcomes = Counter()
        for t in traces:
            visits = t["visits"]
            move = visits[2]
            self.assertEqual((move["y"] - t["y"] * 256, move["phase"], move["vy"]), (55, 2, 0))
            landing = visits[-3]
            outcomes[len(visits) - 2, landing["y"] - t["y"] * 256] += 1
            self.assertEqual((landing["remaining"], landing["animated"]), (240, int(t["selector"] == 1)))
            for r in visits[-3:]:
                self.assertEqual((r["phase"], r["floor"], r["remaining"], r["x"]),
                                 (4, 1, 240, t["x"] * 256))
            self.assertTrue(visits[-1]["animated"])
        self.assertEqual(outcomes, {(5, -1572): 4, (5, -548): 5, (5, -36): 1, (7, 93): 1,
                                    (7, 349): 4, (8, 368): 30, (9, 698): 4, (10, 827): 4,
                                    (11, 1267): 4, (12, 1762): 6, (14, 2405): 1})

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1") and os.environ.get("XSHARP_TEST_ROM_X3"),
                         "Set the original X1 and X3 images to compare all three games")
    def test_three_games_same_flat_recovery_kinematics_and_support_clocks(self):
        for game, pc in (("X1", 0x80D344), ("X3", 0x00DAF0)):
            other = load_game(game)
            for selector in (1, 2):
                for parameter in (0, 128):
                    p = flat(self.image, selector, parameter)
                    q = flat(other, selector, parameter, game)
                    slot = q.d
                    offsets = (1, 2, 3, 4, 5, 6, 7, 8, 9, 14, 26, 27, 28, 29, 38, 39, 43)
                    for i in range(35):
                        step(p)
                        q.d = slot
                        q.run(pc, limit=3500)
                        self.assertEqual(tuple(p.byte(ITEM + a) for a in offsets),
                                         tuple(q.byte(slot + a) for a in offsets),
                                         (game, selector, parameter, i + 1))

    def test_d205_d257_d2a0_ammo_ticks_on_miss_health_waits_for_supported_script(self):
        for selector in (1, 2):
            p = flat(self.image, selector, 0)
            for tick in range(1, 35):
                step(p)
                if tick == 2:
                    self.assertEqual((p.word(ITEM + 28), p.word(ITEM + 30)), (757, 55))
                    self.assertNotIn(0xD859, p.trace)
                if tick == 16:
                    self.assertEqual((p.word(ITEM + 8), p.byte(ITEM + 7), p.word(ITEM + 28)), (93, 41, 0))
                    self.assertNotIn(0x01D40B, p.trace)
                if tick == 32:
                    self.assertEqual((p.byte(ITEM + 2), p.byte(ITEM + 43), p.byte(ITEM + 38)), (2, 4, 255))
                if tick == 33:
                    self.assertEqual((p.byte(ITEM + 2), p.byte(ITEM + 3), p.byte(ITEM + 38)),
                                     (4, int(selector == 1), 240))
                miss = (3 <= tick <= 15 or 17 <= tick <= 34)
                self.assertEqual(0x01D40B in p.trace, miss)
                self.assertEqual(0x08C673 in p.trace, miss and (selector == 1 or tick == 34))
            self.assertEqual((p.byte(ITEM + 38), p.byte(ITEM + 3)), (239, 1))

    def test_placed_health_reuses_vertical_contact_through_setup(self):
        # Keep the placement and flat terrain fixed while varying only the
        # released record. The floor tile starts at Y=128.
        for fraction, contact, settled in ((186, 4, 40), (40, 4, 150), (186, 0, 150)):
            with self.subTest(fraction=fraction, contact=contact):
                p = flat(self.image, 2, 128)
                p.put(ITEM + 8, 120, 2)
                p.put(ITEM + 7, fraction)
                p.put(ITEM + 43, contact)
                for _ in range(3):
                    step(p)
                    self.assertEqual(p.byte(ITEM + 43), contact)
                self.assertEqual((p.byte(ITEM + 2), p.byte(ITEM + 7)), (2, fraction + 55))
                step(p)
                self.assertEqual((p.byte(ITEM + 2), p.byte(ITEM + 3)), (4, 0) if contact else (2, 1))
                step(p)
                self.assertEqual((p.word(ITEM + 8), p.byte(ITEM + 7)), (121, settled))
                self.assertEqual(p.word(ITEM + 28), 65536 - (55 if contact else 110))
                self.assertEqual(0x08C673 in p.trace, bool(contact))

        for contact in (4, 8):
            with self.subTest(empty=True, contact=contact):
                p = flat(self.image, 2, 128)
                p.put(ITEM + 43, contact)
                for _ in range(3):
                    step(p)
                if contact == 8:
                    self.assertNotIn(0xD919, p.trace)
                    self.assertNotIn(0xD859, p.trace)
                    self.assertEqual((p.byte(ITEM + 2), p.byte(ITEM + 7)), (2, 0))
                    step(p)
                    self.assertEqual((p.byte(ITEM + 7), p.byte(ITEM + 43) & 8), (55, 0))
                else:
                    step(p)
                    self.assertEqual((p.byte(ITEM + 2), p.byte(ITEM + 7)), (4, 110))
                    step(p)
                    self.assertEqual((p.byte(ITEM + 2), p.byte(ITEM + 7), p.word(ITEM + 28)), (2, 110, 0))

    def test_ceiling_skips_integration_while_fall_clamp_happens_after_motion(self):
        for selector in (1, 2):
            p = flat(self.image, selector, 0)
            step(p)
            step(p)
            p.put(ITEM + 43, 8)
            step(p)
            self.assertEqual((p.byte(ITEM + 2), p.word(ITEM + 28), p.word(ITEM + 8)), (2, 0, 112))
            self.assertNotIn(0xD919, p.trace)
            self.assertNotIn(0xD859, p.trace)
            p.put(ITEM + 43, 0)
            p.put(ITEM + 28, 0xFB00, 2)
            p.put(0x7F0001, 0)
            step(p)
            self.assertEqual((p.word(ITEM + 8), p.byte(ITEM + 7), p.word(ITEM + 28)), (117, 55, 0xFB00))
            self.assertIn(0x01D220 if selector == 1 else 0x01D4FC, p.trace)

    def test_fall_blink_threshold_preserved_lifetime_and_contact_branch(self):
        for selector in (1, 2):
            for count, logic in ((60, 0), (59, 0), (59, 1)):
                p = flat(self.image, selector, 0)
                step(p)
                step(p)
                p.put(ITEM + 2, 2)
                p.put(ITEM + 28, 0, 2)
                p.put(ITEM + 38, count)
                p.put(ITEM + 43, 4)
                p.put(0x09CC, logic)
                step(p)
                self.assertEqual((p.byte(ITEM + 2), p.byte(ITEM + 38)), (4, count))
                self.assertEqual(0xD859 in p.trace, bool(count >= 60 or logic & 1))
                self.assertEqual(0x08C673 in p.trace, selector == 1)
            for phase in (0, 2, 4):
                p = flat(self.image, selector, 0)
                step(p)
                step(p)
                p.put(ITEM + 2, phase)
                p.put(ITEM + 40, 1)  # attachment bypasses terrain
                p.put(ITEM + 43, 4 if phase == 4 else 0)
                p.put(ITEM + 28, 0 if phase else 757, 2)
                p.put(0x09FF, 16)
                p.put(0x09F8, 0xE278, 2)
                p.put(0x09DD, 128, 2)
                p.put(0x09E0, 112, 2)
                target = 0x01D2A5 if selector == 1 else 0x01D58D
                p.run(0xCFF1, stop={target})
                self.assertEqual((p.pc, p.byte(ITEM + 2), p.byte(ITEM + 3)), (target, 6, 0))
                self.assertNotIn(0x08C673, p.trace)
                self.assertNotIn(0x08CD5E, p.trace)

    def test_supported_timer_and_type_specific_animation_resumption(self):
        for selector in (1, 2):
            p = flat(self.image, selector, 0)
            for _ in range(34):
                step(p)
            p.put(ITEM + 38, 60)
            step(p)
            self.assertEqual((p.byte(ITEM + 38), p.byte(ITEM + 39)), (59, 0))
            step(p)
            self.assertEqual((p.byte(ITEM + 38), p.byte(ITEM + 39)), (58, 255))
            self.assertNotIn(0xD859, p.trace)
            self.assertIn(0x08C673, p.trace)
            p.put(ITEM + 38, 1)
            step(p)
            self.assertEqual((p.byte(ITEM + 1), p.byte(ITEM + 38)), (4, 0))
            self.assertNotIn(0x01D40B, p.trace)
            self.assertNotIn(0x08C673, p.trace)
            step(p)
            self.assertEqual(p.byte(ITEM), 0)


if __name__ == "__main__":
    unittest.main()

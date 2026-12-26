"""X2 USA Rabbit Ride Armor mounted states probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_placements as placements
from native_probe import Probe
from test_x2_bank01_pickups import foreground


ARMOR = 0x0CC8
PILOT = 0x0D18


def placed(image, stage=6, index=11, dx=0):
    """Dispatch the real type-three $2F placement with player X at event X + dx."""
    e = placements.decode_directory(image, placements.DIRECTORIES["X2"])[stage][2][index]
    if (e.kind, e.selector) != (3, 0x2F):
        raise ValueError("Expected a Rideroid G event")
    p = foreground(image, stage)
    for addr, value in (
        (PILOT, 1), (PILOT + 5, e.x), (PILOT + 8, e.y), (PILOT + 10, e.selector | e.parameter << 8),
        (0x09DD, e.x + dx), (0x09E0, e.y - 16), (0x09F8, 0xA153), (0x09FF, 16),
        (0x1E5D, e.x - 128), (0x1E60, e.y - 128), (0x1E66, e.x - 128),
        (0x1E68, e.x + 1024), (0x1E6C, e.y + 128),
    ):
        p.put(addr, value, 2)
    p.run(0x00D1C1)
    return p


def step(p, tick, held=0, pressed=0):
    """One normal singleton update with independent controller words and an empty submission list."""
    p.put(0x09CC, tick & 255)
    for address in (0xE9, 0xEA, 0xA4, 0x09D3, 0x1F1E):
        p.put(address, 0)
    p.put(0x0A0E, held, 2)
    p.put(0x0A12, pressed, 2)
    p.run(0x00CE92, stop={0x00CE9F}, limit=10000)


def boarding_samples(image, stage=6, index=11, dx=0, visits=65):
    """Align the player with the emerging armor at the seeded Y, then advance only the singleton."""
    p = placed(image, stage, index, dx)
    v = ARMOR
    p.put(0x09DD, p.word(v + 5), 2)
    for tick in range(visits):
        step(p, tick)
        yield tick, p


def mounted(image):
    """Consume the queued $AC command once using the active player's dispatch."""
    p = next(p for tick, p in boarding_samples(image) if tick == 64)
    p.put(0x09D8, 0x0201, 2)
    p.run(0x089428, limit=7000)
    return p


def hit(p, hp, power=2, side=1):
    """Synthetic attack source. Real overlap, target choice, cooldown and damage writers."""
    q = 0x1318
    p.d = q
    p.put(q, 1)
    p.put(q + 5, p.word(ARMOR + 5) + side, 2)
    p.put(q + 8, p.word(ARMOR + 8) - 8, 2)
    p.put(q + 14, 1)
    p.put(q + 32, 0xB5DA, 2)
    p.put(q + 38, power)
    p.put(q + 39, 1)
    p.put(ARMOR + 39, hp)
    p.run(0x08D752)


def damage_samples(image, hp, power=2, side=1, visits=525):
    """Visit zero is the contact, visit one the first update after it. Stop on retirement."""
    p = mounted(image)
    hit(p, hp, power, side)
    yield 0, p
    for visit in range(1, visits + 1):
        step(p, 64 + visit)
        yield visit, p
        if not p.byte(ARMOR):
            break


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank03Rabbit(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_type_three_placements_and_settling_on_mapped_foreground(self):
        v = ARMOR
        directory = placements.decode_directory(self.image, placements.DIRECTORIES["X2"])
        cases = (
            (6, 11, -1, 0x29E975, 1120, 856, 868, 13, True),
            (6, 11, 0, 0x29E975, 1057, 856, 868, 13, True),
            (8, 24, -1, 0x29F169, 832, 1680, 1684, 9, True),
            (8, 24, 0, 0x29F169, 769, 1680, 1700, 16, False),
        )
        for stage, index, dx, address, x, y, floor, landed, boards in cases:
            e = directory[stage][2][index]
            self.assertEqual((e.address, e.parameter), (address, 1))
            for tick, p in boarding_samples(self.image, stage, index, dx):
                self.assertEqual((p.byte(PILOT), p.byte(v), p.byte(v + 1), p.word(v + 5), p.byte(v + 39)),
                                 (0, 1, 2, x, 32))
                self.assertEqual(p.byte(v + 51), 0 if dx < 0 else 64)
                if tick == 0:
                    self.assertEqual((p.word(v + 8), p.word(v + 32)), (y, 0xB2BA))
                if tick in (2, landed, landed + 17, landed + 19, landed + 49):
                    self.assertEqual(p.byte(v + 2), {
                        2: 24, landed: 22, landed + 17: 0, landed + 19: 20 if boards else 0,
                        landed + 49: 2 if boards else 0,
                    }[tick])
                if tick >= landed:
                    self.assertEqual((p.word(v + 8), p.byte(v + 43) & 4), (floor, 4))
                if not boards:
                    self.assertNotIn(0x038739, p.trace)
                    continue
                if tick == landed + 19:
                    self.assertEqual((p.word(v + 32), p.byte(v + 16), p.byte(0x0A7B), p.byte(0x0A53)),
                                     (0xB2B0, 64, 0xAC, 9))
                    self.assertEqual((p.word(0x09DD), p.word(0x09E0), p.word(0x09F8), p.word(0x0A09)),
                                     (x, floor, 0xB2C4, 0x9B46))
                    self.assertEqual(p.trace.count(0x03888E), 2)
                if tick == landed + 48:
                    self.assertIn(0x038BFF, p.trace)
                    self.assertEqual(p.byte(v + 15), 128)
                if tick == landed + 49:
                    self.assertEqual((p.byte(v + 48), p.trace.count(0x03888E)), (0, 1))
        # Ordinary pilot plus available armor, versus pre-mounted enemy only.
        q = placed(self.image, 8, 13)
        self.assertEqual((q.byte(PILOT), q.byte(PILOT + 39), q.byte(v)), (1, 3, 1))
        q = placed(self.image, 8, 25)
        self.assertEqual((q.byte(PILOT), q.byte(PILOT + 39), q.byte(v)), (1, 48, 0))

    def test_unoccupied_overlap_edges_and_gate_order(self):
        v = ARMOR
        for dx, low, high in ((-1, -12, 32), (0, -32, 12)):
            source = next(p for tick, p in boarding_samples(self.image, dx=dx) if tick == 31)

            def check(x=0, y=0, *seeds):
                # Keep only the player and armor for the idle callback, before the terrain pass.
                p = self.probe(v)
                for start, size in ((0x09D8, 176), (v, 80)):
                    for a in range(start, start + size):
                        p.put(a, source.byte(a))
                p.put(0x09DD, p.word(v + 5) + x, 2)
                p.put(0x09E0, p.word(v + 8) + y, 2)
                for address, value in seeds:
                    p.put(address, value)
                p.run(0x038128, limit=3000)
                self.assertEqual((p.m, p.ix, p.d), (8, 8, v))
                return p

            self.assertEqual([x for x in range(-35, 36) if check(x).byte(v + 2) == 20], list(range(low, high + 1)))
            self.assertEqual([y for y in range(-24, 25) if check(0, y).byte(v + 2) == 20], list(range(-19, 22)))
            for addr, value, branch in ((v + 16, 128, 0x03814B), (v + 16, 2, 0x03814F), (0x1F1D, 1, 0x038154),
                                        (0x1F36, 128, 0x038166), (0x09FF, 128, 0x03816D), (0x0A60, 1, 0x038172)):
                p = check(0, 0, (addr, value))
                self.assertEqual((p.trace[-2:], p.byte(v + 2)), ([branch, 0x03818E], 0))
            for variant in (0, 1):
                p = check(0, 0, (0x1FD0, variant), (0x09FF, 129), (0x0A7F, 2), (0x0A80, 7))
                self.assertEqual((p.byte(0x09EE), p.word(0x0A7F), p.byte(v + 2)), (0x6A + variant, 0, 20))
                self.assertEqual([p.byte(a) for a in (0x0A08, 0x0A3C, 0x0A54)], [128] * 3)
                self.assertEqual([p.byte(a) for a in (0x0AF8, 0x0B18, 0x0B38)], [0x6C] * 3)

    def test_damage_recovers_before_blink_and_rearms_only_on_expiry(self):
        v = ARMOR
        for hp, side in ((3, -1), (32, 1)):
            for t, p in damage_samples(self.image, hp, side=side, visits=121):
                if t == 0:
                    self.assertEqual((p.byte(0x09DA), p.byte(0x0A62), p.byte(0x0A60), p.byte(0x09FF)),
                                     (0x2C, 128, 0, 16))
                    self.assertIn(0x08DA28, p.trace)
                    self.assertEqual((p.byte(v + 39), p.byte(v + 63)), (128 | hp - 2, -2 * side & 255))
                else:
                    self.assertEqual((p.byte(v + 39), p.byte(v + 16), p.byte(v + 64)),
                                     (hp - 2, 0x42 if t <= 8 else 0x40, 4 if t <= 8 else 0))
                    self.assertEqual((p.byte(0x09E6), 0x00D834 in p.trace), (t & 1, bool(t & 1)))
                    self.assertEqual((p.byte(v + 62), p.byte(v + 71), p.byte(v + 50)), (0, 0, 0))
                self.assertEqual((p.byte(v + 38), p.byte(v + 48)), (121 - t, int(t < 121)))
                if t == 1:
                    self.assertEqual((p.word(v + 65), p.word(v + 67), p.word(v + 69)), (0, 0xFFC0, 64))
                    self.assertEqual((p.word(v + 26), p.word(v + 28), p.word(v + 30)),
                                     (-512 * side & 65535, 0, 0x4040))
                if t == 8:
                    self.assertEqual(p.word(v + 26), -64 * side & 65535)
                if t == 9:
                    self.assertEqual((p.word(v + 26), p.word(v + 28), p.word(v + 30)), (0, 0, 64))
                    self.assertEqual((p.word(v + 5), p.word(0x09DD)), (1057 - side * 7,) * 2)
                if t in (120, 121):
                    q = deepcopy(p)
                    hit(q, hp - 2, side=side)
                    self.assertEqual(0x08DA28 in q.trace, t == 121)

    def test_lethal_contact_ejects_then_arms_retirement_before_slot_clear(self):
        v = ARMOR
        flashes = []
        for t, p in damage_samples(self.image, 2):
            if t == 0:
                self.assertEqual((p.byte(v + 39), p.byte(v + 38), p.byte(v + 16)), (128, 121, 64))
                continue
            if t <= 494:
                if 0x0389A4 in p.trace:
                    flashes.append(t)
                self.assertEqual(p.byte(v + 39), 0)
            if t < 494:
                self.assertEqual((p.byte(v + 16) & 0xC0, p.byte(v + 38), p.byte(v + 62)), (0xC0, 0, 0))
                self.assertNotIn(0x0387B4, p.trace)
            if t in (1, 30, 60, 493):
                self.assertEqual((p.byte(v + 50), p.byte(v + 71)), {
                    1: (29, 30), 30: (30, 29), 60: (29, 28), 493: (1, 1),
                }[t])
            if t == 494:
                self.assertEqual((p.byte(v + 62), p.byte(v + 38), p.byte(v + 44), p.byte(v + 11)), (4, 255, 30, 0))
                self.assertEqual((p.byte(v + 16), p.byte(v + 14), p.byte(0x0A7B)), (0x84, 0, 0x86))
                self.assertEqual((p.word(0x09F4), p.word(0x09F8), p.word(0x0A09)), (0x0553, 0xA153, 0x9609))
                sequence = [0x03899A, 0x00D834, 0x0389BE, 0x0387B4, 0x038B11, 0x038B7C, 0x038931]
                self.assertEqual([pc for pc in p.trace if pc in sequence], sequence)
                self.assertEqual(p.trace.count(0x00DA97), 17)
                self.assertEqual(sum(p.byte(a + 10) == 0x2B for a in range(0x1818, 0x1D18, 32)), 17)
            if 495 <= t <= 524:
                self.assertNotIn(0x08CD5E, p.trace)
                self.assertEqual((p.byte(v + 44), p.byte(v + 38)), (524 - t, 255 - (t - 494)))
                self.assertEqual((0x08E10B in p.trace, 0x08E0F0 in p.trace), (t < 524, t == 524))
                self.assertEqual((p.byte(v), p.byte(v + 1)), (1, 2 if t < 524 else 4))
            if t == 525:
                self.assertIn(0x00DB5C, p.trace)
                self.assertEqual((p.word(v), p.word(v + 2), p.word(v + 14)), (0, 0, 0))
        self.assertEqual(t, 525)
        self.assertEqual(flashes, [30 + sum(range(n, 31)) for n in range(31, 1, -1)])

    def test_ground_and_air_exit_writers_and_optional_boarding_effect(self):
        v = ARMOR
        base = mounted(self.image)
        # Up alone and the next Up+B edge are two visits before the rider impulse.
        p = deepcopy(base)
        for tick, buttons in enumerate(((0x0800, 0), (0x8800, 0x8000), (0, 0))):
            step(p, 65 + tick, *buttons)
            self.assertEqual((p.byte(v + 2), p.byte(v + 16), p.byte(0x0A7B)),
                             [(2, 64, 0), (22, 64, 0), (22, 0, 0x86)][tick])
        self.assertEqual((p.word(0x09F2), p.word(0x09F4), p.word(0x0A34)), (0, 0x0553, 0x0178))
        self.assertEqual((p.byte(0x09EE), p.word(0x09F6)), (0, 64))
        for grounded, hurt in ((True, False), (True, True), (False, False), (False, True)):
            p = deepcopy(base)
            p.put(v + 16, 0x41 | (2 if hurt else 0))
            p.put(v + 43, 4 if grounded else 0)
            p.put(v + 52, 0x0374, 2)
            p.put(0x1FD0, 1)
            step(p, 66)
            self.assertIn(0x0380CA, p.trace)
            self.assertIn(0x0387B4, p.trace)
            self.assertEqual((p.byte(v + 2), p.byte(v + 16)), (22 if grounded else 24, 2 if hurt else 0))
            self.assertEqual((p.byte(0x09EE), p.word(0x0A34), p.word(0x09F4)), (24, 0x0375, 0x0553))
            self.assertEqual([p.byte(a) for a in (0x0A08, 0x0A3C, 0x0A54)], [0] * 3)
            self.assertEqual([p.byte(a) for a in (0x0AF8, 0x0B18, 0x0B38)], [0x5D] * 3)
            self.assertEqual(0x00D919 in p.trace, grounded and not hurt)
        p = self.probe(v)
        p.put(v + 3, 1)
        p.put(v + 15, 128)
        p.put(v + 38, 1)
        p.put(v + 48, 3)
        p.run(0x0384CC)
        self.assertEqual((p.word(v + 2), p.byte(v + 48)), (2, 3))
        for full in (False, True):
            p = self.probe(v)
            p.put(v + 5, 100, 2)
            p.put(v + 8, 200, 2)
            p.put(v + 17, 5)
            p.put(v + 51, 64)
            if full:
                for a in range(0x1818, 0x1D18, 32):
                    p.put(a, 1)
            p.run(0x038BFF)
            self.assertEqual((p.m, p.ix, 0x08E2D4 in p.trace), (8, 8, not full))
            if not full:
                self.assertEqual((p.byte(0x1818), p.word(0x1822), p.byte(0x1829)), (1, 0x1310, 69))
                self.assertEqual((p.word(0x181D), p.word(0x1820)), (100, 200))

    def test_fall_control_priority_hover_fuel_and_terminal_comparison(self):
        v = ARMOR
        base = mounted(self.image)
        for flags, ground, held, edge, next_action in (
            (0x40, 0, 0x0800, 0x8000, 22), (0x40, 4, 0, 0x4000, 10), (0, 4, 0, 0, 22),
            (0x42, 0, 0, 0x4000, 24), (0x40, 0, 0, 0x4000, 12),
        ):
            p = deepcopy(base)
            p.d = v
            p.put(v + 2, 24, 2)
            p.put(v + 16, flags)
            p.put(v + 43, ground)
            p.put(v + 54, held, 2)
            p.put(v + 58, edge, 2)
            p.run(0x038569)
            self.assertEqual((p.byte(v + 2), p.byte(v + 74)), (next_action, 40))
            self.assertEqual(0x03882D in p.trace, bool(flags & 64))
            self.assertEqual(0x08DFB2 in p.trace, not flags)
            self.assertNotIn(0x00D919, p.trace)
        p = deepcopy(base)
        p.d = v
        p.put(v + 2, 24, 2)
        p.put(v + 43, 0)
        for tick in range(41):
            p.put(v + 55, 128 | tick % 4)
            p.run(0x038569)
            self.assertEqual((p.word(v + 26), p.word(v + 28)), (
                (0, 0x0178, 0xFE88, 0xFE88)[tick % 4], 0x00C0 if tick < 40 else 0x0080))
            self.assertEqual(p.byte(v + 74), max(39 - tick, 0))
            self.assertEqual(0x038BD1 in p.trace, tick < 40 and tick % 4 == 0)
        for flags, vy in ((0, 0xF9C0), (64, 0xFA80), (64, 0xFA81)):
            p.put(v + 16, flags)
            p.put(v + 55, 0)
            p.put(v + 28, vy, 2)
            p.run(0x038569)
            self.assertEqual(p.word(v + 28), max(vy, 0xFA80) - 64)

    def test_blink_without_mount_and_early_return_on_terminal_fall(self):
        v = ARMOR
        p = self.probe(v)
        p.put(v + 16, 2)
        p.put(v + 38, 1)
        p.put(v + 48, 1)
        p.put(0x09E6, 0x33)
        p.run(0x03807A, stop={0x0380C0})
        self.assertEqual((p.byte(v + 38), p.byte(v + 48), p.byte(0x09E6)), (0, 1, 0x33))
        p.put(v + 64, 4)
        p.put(v + 26, 128, 2)
        p.put(v + 30, 0x4040, 2)
        p.run(0x038A2D)
        self.assertEqual((p.word(v + 26), p.word(v + 28), p.byte(v + 64)), (64, 0xFFC0, 4))
        self.assertNotIn(0x038C66, p.trace)
        # Independent injected controls on two post-action sites.
        p.put(v + 16, 4)
        p.run(0x0380F7, stop={0x038106})
        self.assertNotIn(0x00D834, p.trace)
        p.put(v + 16, 2)
        p.put(v + 28, 0xFF11, 2)
        p.run(0x038548, stop={0x038564})
        self.assertEqual(p.word(v + 28), 0xFF11)
        for mounted_flag in (0, 64):
            for x, out in ((111, 112), (112, 112), (559, 559), (560, 560), (561, 560)):
                for y in (767, 768):
                    p = self.probe(v)
                    p.put(v + 1, 0x0202, 2)
                    p.put(v + 16, mounted_flag)
                    p.put(v + 4, 0x77)
                    p.put(v + 5, x, 2)
                    p.put(v + 8, y, 2)
                    p.put(v + 51, 64)
                    p.put(0x1E66, 96, 2)
                    p.put(0x1E68, 320, 2)
                    p.put(0x1E6C, 512, 2)
                    p.put(0x09DC, 0x55)
                    p.run(0x0380EA)
                    self.assertEqual((p.word(v + 5), p.byte(v + 4), p.byte(0x09DC)),
                                     (out if mounted_flag else x, 0x77, 0x55))
                    self.assertEqual((p.word(0x09DD), p.word(0x09E0), p.byte(0x0A41)),
                                     (x, y, 64) if mounted_flag else (0, 0, 0))
                    self.assertEqual(p.word(v + 1), 0x0202 if y == 767 else 4)

    def test_empty_armor_late_effect_offsets_and_inner_camera_edges(self):
        v = ARMOR
        for facing in (0, 64):
            p = self.probe(v)
            p.put(v + 16, 128)
            p.put(v + 62, 2)
            p.put(v + 51, facing)
            p.put(0x0A7B, 0x33)
            p.run(0x0389B3, limit=8000)
            self.assertEqual((p.byte(v + 11), p.byte(v + 44), p.byte(0x0A7B)), (13, 30, 0x33))
            self.assertNotIn(0x0387B4, p.trace)
            p.put(0x1E5D, 100, 2)
            p.put(0x1E60, 100, 2)
            for dx, dy, inside in ((-65, 0, False), (-64, -64, True), (319, 287, True),
                                   (320, 0, False), (0, -65, False), (0, 288, False)):
                p.put(v + 5, 100 + dx, 2)
                p.put(v + 8, 100 + dy, 2)
                p.run(0x0389B3, stop={0x038A28})
                self.assertEqual(p.pc, 0x038A28 if inside else 0x038A2C)
                self.assertEqual((p.word(0), p.word(2), p.word(4), p.word(6), p.byte(8)),
                                 (0xFFE6 if facing else 0, 0, 31, 31, 7))


if __name__ == "__main__":
    unittest.main()

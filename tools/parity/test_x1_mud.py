"""Floor dispatch for mud, including repeated X1 contacts on an unmodified stage."""
from collections import Counter
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
from native_probe import C, N, V, Z, Probe
from test_x1_bank81_effects import foreground
from test_x1_bank84_suffixes import PLAYER, pass_at, player_pass, surface, terrain


# Data bank, indexed JSR, floor table, class $11, class $1C, player slot.
FLOORS = {
    "X1": (0x86, 0x849600, 0x84961C, 0x84992C, 0x84977A, 0x0BA8),
    "X2": (0x06, 0x08D18E, 0x08D1AA, 0x08D589, 0x08D351, 0x09D8),
    "X3": (0x06, 0x04C537, 0x04C553, 0x04C95C, 0x04C716, 0x09D8),
}


def census(game, image):
    """Count placed cells in the published base layouts. Retain unsupported map words separately."""
    spec = layouts.GAMES[game]
    counts, excluded = Counter(), Counter()
    for stage, row in enumerate(layouts.pointer_rows(image, spec)[:spec.stages]):
        fg = layouts.read_layer(layouts.Footprint(image), spec, row, False)
        for scene, repeats in Counter(fg.layout.grid).items():
            for cell in fg.map_words(scene):
                if cell not in fg.materials:
                    excluded[stage] += repeats
                    continue
                value = fg.materials[cell]
                if value & 63 in (17, 28):
                    counts[stage, cell, value] += repeats
    return dict(counts), dict(excluded)


def check_table(case, game, image):
    """Execute each title's indexed JSR, local routine and common carry-out path."""
    db, site, table, mud, empty, slot = FLOORS[game]
    for code, target in ((0x11, mud), (0x1C, empty)):
        for initial in (0x123400, 0x1234E0, 0x66FFF0, 0x7FFFE0, 0xFFFFE0):
            with case.subTest(game=game, code=code, y=initial):
                p = Probe(image, db=db, ix=16, x=code * 2, p=C)
                case.assertEqual((table & 0xFF0000) | p.word(table + 2 * code), target)
                p.put(0x2C, slot, 2)
                p.put(slot + 7, initial, 3)
                p.put(slot + 43, 3)
                p.run(site)
                case.assertEqual(p.trace[:2], [site, target])
                case.assertEqual((p.d, p.db, p.m, p.ix, p.s, p.x), (0, db, 8, 16, 0x1FF, slot))
                final = p.word(slot + 7) + 65536 * p.byte(slot + 9)
                if code == 17:
                    case.assertEqual(final, (initial + 32) & 0xFFFFFF)
                    case.assertEqual((p.a & 255, p.byte(slot + 43), p.byte(slot + 47), p.byte(30)), (1, 7, 8, 99))
                else:
                    case.assertEqual(final, initial)
                    case.assertEqual((p.a & 255, p.byte(slot + 43), p.byte(slot + 47), p.byte(30)), (0, 3, 0, 0))

    # Isolate final ADC flags before the success value is consumed by the caller.
    for raw, flags in ((0x66FFF0, 0), (0x7FFFE0, V), (0xFFFFE0, C)):
        p = Probe(image, db=db, ix=16, x=34, p=C | Z)
        p.put(0x2C, slot, 2)
        p.put(slot + 7, raw, 3)
        p.run(mud)
        case.assertEqual((p.p & (C | V | Z | N), p.a & 255, p.x), (flags, 1, slot))
        case.assertEqual([a & 65535 for a, _ in p.writes], [slot + 7, slot + 8, slot + 9, slot + 47, 30])


def settling(image, visits=257):
    """Player terrain pass only. No horizontal displacement, gravity or animation between contacts."""
    p = foreground(image, 2)
    terrain(p, PLAYER, 5448, 416)
    p.put(PLAYER + 7, 0)
    rows = []
    for t in range(1, visits + 1):
        p.put(PLAYER + 36, p.word(PLAYER + 8), 2)
        p.put(PLAYER + 28, 0, 2)
        player_pass(p)
        rows.append(dict(visit=t, y=p.word(PLAYER + 8) * 256 + p.byte(PLAYER + 7),
                         material=p.byte(PLAYER + 46), reachGate=p.byte(PLAYER + 47),
                         support=p.byte(PLAYER + 43) & 4, calls=p.trace.count(0x84992C)))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class MudFloor(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_dispatch_carry_and_material_inventory(self):
        check_table(self, "X1", self.image)
        counts, excluded = census("X1", self.image)
        self.assertEqual(set(counts), {(2, m, 17) for m in (0x18E, 0x18F, 0x19F)})
        self.assertEqual((sum(counts.values()), excluded), (158, {2: 104}))

    def test_raw_flags_survive_but_class_1c_never_sets_support(self):
        for flags in (0, 0x40, 0x80, 0xC0):
            for code in (17, 28):
                cpu = surface(self.image, flags | code)
                pass_at(cpu, 5480, 436, 5480, 436)
                self.assertEqual(cpu.byte(PLAYER + 46), flags | code)
                self.assertEqual(cpu.byte(PLAYER + 7), 197 if code == 17 else 165)
                self.assertEqual(cpu.byte(PLAYER + 43) & 4, 4 if code == 17 else 0)
                self.assertEqual(cpu.trace.count(0x84992C), int(code == 17))

    def test_chameleon_center_sinks_two_tiles_then_the_flat_cell_corrects_y(self):
        rows = settling(self.image)
        for row in rows[:256]:
            i = row["visit"]
            self.assertEqual(row, dict(visit=i, y=416 * 256 + 32 * i, material=17, reachGate=8, support=4, calls=1))
        self.assertEqual(rows[-1], dict(visit=257, y=447 * 256, material=59, reachGate=0, support=4, calls=0))

    def test_first_extended_probe_can_reach_mud_then_the_next_visit_loses_support(self):
        p = foreground(self.image, 2)
        pass_at(p, 5448, 410, 5448, 409)
        self.assertEqual((p.byte(PLAYER + 7), p.byte(PLAYER + 47), p.byte(PLAYER + 43)), (197, 8, 4))
        p.put(PLAYER + 36, 410, 2)
        p.put(PLAYER + 28, 0, 2)
        player_pass(p)
        self.assertNotIn(0x84992C, p.trace)
        self.assertEqual((p.byte(PLAYER + 7), p.byte(PLAYER + 47), p.byte(PLAYER + 43)), (197, 8, 0))

    def test_only_the_deeper_path_also_attenuates_lateral_motion(self):
        initial = foreground(self.image, 2)
        for y in (416, 436):
            for dx in (-4, -3, -1, 1, 3, 4):
                p = deepcopy(initial)
                p.put(PLAYER + 4, 0xA5)
                pass_at(p, 5448 + dx, y, 5448, y)
                expected = int(dx / 2) if y == 436 else dx
                self.assertEqual((p.word(PLAYER + 5), p.byte(PLAYER + 4)), (5448 + expected, 0xA5))
                self.assertEqual(p.trace.count(0x8493FF), int(y == 436))
                self.assertEqual(p.trace.count(0x84992C), 1)


if __name__ == "__main__":
    unittest.main()

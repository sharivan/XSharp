"""X1 upper terrain, player state and boss effects on the pinned CPU image.

Run the existing callers through their WRAM outcomes. Bus accesses outside
the probe's supported address space are explicit stop points.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
from native_probe import C, M, X, Z, Probe
from test_x1_bank81_effects import foreground


PLAYER = 0x0BA8
ACTOR = 0x0E68
ITEM = 0x1628


def terrain(p, base=PLAYER, x=128, y=130):
    p.put(base + 0x20, 0xA552, 2)
    p.put(base + 5, x, 2)
    p.put(base + 7, 0xA5)
    p.put(base + 8, y, 2)
    p.put(base + 0x22, x, 2)
    p.put(base + 0x24, y + 1, 2)
    p.put(base + 0x1C, 128, 2)
    p.put(base + 0x2B, 0xABFF, 2)
    return p


def surface(image, material):
    p = Probe(image, db=0x86, d=ACTOR)
    p.put(0x0B92, 0x7F4000, 3)
    p.put(0x7F4000, material)
    return p


def player_pass(p, *, hp=16, armor=False, immune=False, override=False):
    p.put(0x0BCF, hp)
    p.put(0x1F99, 4 if armor else 0)
    p.put(0x0C32, int(immune))
    p.put(0x1F96, 64 if override else 0)
    p.run(0x80D274, stop=(0x80D285,), limit=5000)
    return p


def pass_at(p, x, y, old_x, old_y, **inputs):
    terrain(p, PLAYER, x, y)
    p.put(PLAYER + 0x22, old_x, 2)
    p.put(PLAYER + 0x24, old_y, 2)
    p.put(PLAYER + 0x1C, (old_y - y) * 256 & 0xFFFF, 2)
    p.put(PLAYER + 0x11, 64 if x > old_x else 0)
    return player_pass(p, **inputs)


def spike_damage(image):
    """Measure four $3E contacts using unmodified foreground rows 2, 7 and 11.

    Inputs are constructed positions in pixels. Each result gives requested
    damage, remaining HP, incoming X/Y, previous X/Y, resolved X/Y and flags.
    Direction means player travel. One visit for each armor and immunity case.
    """
    results = {}
    for stage, vertical_x in ((2, 7960), (7, None), (11, 792)):
        original = foreground(image, stage)
        if vertical_x is None:
            visits = (("left", 1318, 2617, 1319, 2617, 0x84943F),
                      ("right", 1497, 2617, 1496, 2617, 0x84943F))
        else:
            visits = (("up", vertical_x, 289, vertical_x, 290, 0x849590),
                      ("down", vertical_x, 241, vertical_x, 240, 0x8498B0))
        for direction, x, y, old_x, old_y, entry in visits:
            for armor in (0, 1):
                for immune in (False, True):
                    p = pass_at(deepcopy(original), x, y, old_x, old_y, armor=armor, immune=immune)
                    if (p.trace.count(entry), p.trace.count(0x849F2A), p.byte(0x1F1C)) != (1, int(not immune), 0):
                        raise AssertionError("Unexpected terrain entry, admission or player gate")
                    if (p.byte(0x0BCF) >> 7, p.byte(0x0BAA), p.byte(0x0BD8)) != (
                            (0, 0, 0) if immune else (1, 14, 1)):
                        raise AssertionError("Unexpected refresh bit, hurt action or hit counter")
                    results[stage, direction, armor, immune] = (
                        p.byte(0x0BCE), p.byte(0x0BCF) & 127, x, y, old_x, old_y,
                        p.word(PLAYER + 5), p.word(PLAYER + 8), p.byte(PLAYER + 0x2B),
                    )
    return results


def spike_cells(image):
    """Find $3E in ordinary map descriptors of each base foreground row."""
    spec = layouts.GAMES["X1"]
    for stage, row in enumerate(layouts.pointer_rows(image, spec)[:spec.stages]):
        layer = layouts.read_layer(layouts.Footprint(image), spec, row, False)
        for scene in range(layer.layout.count):
            cells = [i for i, word in enumerate(layer.map_words(scene))
                     if word in layer.materials and layer.materials[word] & 63 == 62]
            if not cells:
                continue
            for index, current in enumerate(layer.layout.grid):
                if current == scene:
                    page_y, page_x = divmod(index, layer.layout.width)
                    for cell in cells:
                        yield stage, page_x * 256 + cell % 16 * 16, page_y * 256 + cell // 16 * 16


def defeat_owner(image):
    """Admitted actor, synthetic working colors, player at zero HP and all 31 small slots busy."""
    p = Probe(image, db=0x86, d=ACTOR)
    p.put(0x0BCF, 128)
    p.put(0x1F7A, 4)
    p.put(0x0BA6, 0x1234, 2)
    p.put(ACTOR + 5, 150, 2)
    p.put(ACTOR + 8, 70, 2)
    p.put(ACTOR + 0x11, 64)
    for slot in range(0x1928, 0x1D08, 32):
        p.put(slot, 1)
    for i in range(256):
        p.put(0x0300 + i * 2, (i * 79) & 0x7FFF, 2)
    return p


def defeat_dispatch(p, clock):
    p.put(0x0B9C, clock & 255)
    p.run(0x84A66D, stop=(0x84A46D, 0x849FBF), limit=12000)


def defeat_effect(image, tick, phase, free):
    """A single transition visit. Tick zero is the visit which arms the 120 countdown.

    Phase is the low two bits of the gameplay counter on tick zero.
    The supplied smoke and scatter capacity is local to the visit.
    """
    p = defeat_owner(image)
    if 131 <= tick <= 192:
        step = 16
        timer = 1 + tick % 2
        remaining = 31 - (tick - 131) // 2
    elif 283 <= tick <= 313:
        step, timer, remaining = 18, 0, 314 - tick
    elif tick == 314:
        step, timer, remaining = 20, 40, 31
    else:
        raise ValueError("Unsupported defeat tick")
    p.put(ACTOR + 3, step)
    p.put(0x7FE000, timer)
    p.put(0x7FE001, remaining)
    for i in range(free):
        p.put(0x1928 + i * 32, 0)
    defeat_dispatch(p, tick + phase)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class FieldSuffixTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_ceiling_all_material_bytes_and_contact_search(self):
        # Assign one material to every cell. The last vertical byte retains
        # both high bits even though only six bits select the response.
        p = surface(self.image, 0)
        for raw in range(256):
            with self.subTest(material=raw):
                terrain(p, ACTOR)
                p.put(0x7F4000, raw)
                p.put(0x1E, 0)
                p.p = M | X | C | Z
                p.run(0x8491BE, limit=1500)
                solid = (raw & 63) >= 0x33
                self.assertEqual((ACTOR, 0x86, M | X | C | Z, 0x1FF), (p.d, p.db, p.p, p.s))
                self.assertEqual((raw, 0xAB08 if solid else 0xAB00, 0xA5, 146 if solid else 130),
                                 (p.byte(ACTOR + 46), p.word(ACTOR + 43), p.byte(ACTOR + 7), p.word(ACTOR + 8)))
                self.assertEqual((1, 0, 0) if solid else (0, 3, 7),
                                 (p.trace.count(0x849495), p.trace.count(0x8494A3), p.byte(ACTOR + 41)))
                self.assertEqual((99 if raw & 63 == 17 else 0, 0, 0),
                                 (p.byte(0x1E), p.byte(0x0BCE), p.word(0x0BC6)))

    def test_ceiling_row_carry_and_alternate_miss_flags(self):
        for pixel in range(16):
            # Put the sample at $E0..$EF. Every resolved center crosses $FF.
            p = terrain(surface(self.image, 52), ACTOR, y=0xF2 + pixel)
            p.run(0x8491BE)
            self.assertEqual((pixel + 1, 0x0102), (p.byte(14), p.word(ACTOR + 8)))
        for y in (0, 130):
            for material in (1, 62):
                p = terrain(surface(self.image, material), ACTOR, y=y)
                p.run(0x8491AD, limit=1500)
                # The last LDY in $9308 sets Z on the miss return. This
                # suppresses both edge probes when the saved Y is nonzero.
                self.assertEqual((y, 8 if material == 62 else 0, 1 if y or material == 62 else 3),
                                 (p.word(ACTOR + 8), p.byte(ACTOR + 43), p.trace.count(0x849473)))

    def test_ceiling_wet_and_dry_have_different_gravity_widths(self):
        for material in (0, 13, 14, 15, 16):
            p = terrain(surface(self.image, material))
            p.put(0x0BC6, 0xAB55, 2)
            p.put(0x0C18, 0x12)
            p.put(0x0C09, 0xAAAA, 2)
            player_pass(p)
            expected = (0x13, 0xAB21, 0xFD40, 0xFF00) if material in (13, 14) else (0x12, 64, 0xFA80, 0xAAAA)
            self.assertEqual(expected, (p.byte(0x0C18), p.word(0x0BC6), p.word(0x0C07), p.word(0x0C09)))
            self.assertEqual((0x80D285, 0, 3), (p.pc, p.byte(0x1F1C), p.trace.count(0x8494A3)))

    def test_nonlethal_spike_directions_armor_and_immunity(self):
        cases = spike_damage(self.image)
        self.assertEqual(24, len(cases))
        for (stage, direction, armor, immune), result in cases.items():
            raw, hp, x, y, old_x, old_y, final_x, final_y, flags = result
            self.assertEqual((8, 16 if immune else 12 if armor else 8), (raw, hp))
            axis = {"up": 8, "down": 4, "left": 2, "right": 1}[direction]
            self.assertEqual((old_x, y if axis == 4 else old_y, axis), (final_x, final_y, flags))
            self.assertEqual((stage == 7, 1), (x != old_x, abs(x - old_x) + abs(y - old_y)))

    def test_all_base_foreground_spike_cells_and_two_lower_corners(self):
        # Exercise both vertical approaches on the horizontal strips and
        # the inward faces of both walls. Restore contact inputs each time.
        targets = [(stage, x, 256) for stage, start in ((2, 7952), (11, 784))
                   for x in range(start, start + 224, 16)]
        for x, gap in ((1296, 4368), (1504, 2672)):
            targets += [(7, x, y) for y in range(2592, 4576, 16) if y not in range(gap, gap + 96)]
        self.assertEqual(sorted(targets), sorted(spike_cells(self.image)))
        states = {stage: foreground(self.image, stage) for stage in (2, 7, 11)}
        count = 0
        for stage, x, y in targets:
            p = states[stage]
            if stage == 7:
                path = (x + 22, y + 9, x + 23, y + 9, 2) if x == 1296 else (x - 7, y + 9, x - 8, y + 9, 1)
                visits = (path,)
            else:
                visits = ((x + 8, y + 33, x + 8, y + 34, 8), (x + 8, y - 15, x + 8, y - 16, 4))
            for new_x, new_y, old_x, old_y, flags in visits:
                p.put(0x0BAA, 0, 2)
                p.put(0x0BD8, 0)
                p.put(0x0BCE, 0)
                p.put(PLAYER + 47, 0)
                pass_at(p, new_x, new_y, old_x, old_y)
                self.assertEqual((8, 0x88, 1, 1, flags | (4 if y == 4560 else 0)),
                                 (p.byte(0x0BCE), p.byte(0x0BCF), p.byte(0x0BD8),
                                  p.trace.count(0x849F2A), p.byte(PLAYER + 43)), (stage, x, y))
                count += 1
        self.assertEqual(292, count)

    def test_lava_clear_bit_changes_both_contact_depth_and_damage(self):
        base = foreground(self.image, 4)
        for cleared in (False, True):
            for y, previous, entry in ((513, 514, 0x84957C), (465, 464, 0x84989C)):
                p = pass_at(deepcopy(base), 4424, y, 4424, previous, override=cleared)
                self.assertIn(entry, p.trace)
                self.assertEqual((0, 16) if cleared else (8, 0x88), (p.byte(0x0BCE), p.byte(0x0BCF)))
                self.assertEqual(514 if y == 513 else 463 if cleared else 465, p.word(PLAYER + 8))

    def test_lethal_tiles_use_the_same_immunity_and_round_up_the_half(self):
        paths = ((7, 1336, 3057, 1336, 3058, 0x84959C), (1, 904, 449, 904, 448, 0x8498BC),
                 (7, 1382, 3033, 1383, 3033, 0x84944B), (7, 1385, 3129, 1384, 3129, 0x84944B))
        for stage, x, y, old_x, old_y, entry in paths:
            base = foreground(self.image, stage)
            for armor, immune, hp, result in ((True, False, 16, 0), (False, True, 16, 16),
                                              (True, False, 65, 1), (False, False, 65, 0)):
                # 65 HP is an arithmetic boundary beyond ordinary capacity.
                p = pass_at(deepcopy(base), x, y, old_x, old_y, hp=hp, armor=armor, immune=immune)
                self.assertIn(entry, p.trace)
                self.assertEqual((127, result | (0 if immune else 128), 0 if immune else 14 if result else 12,
                                  0 if result else 12), (p.byte(0x0BCE), p.byte(0x0BCF),
                                                         p.byte(0x0BAA), p.byte(0x0C12)))

    def test_two_synthetic_contacts_can_spend_all_sixteen_hp_in_one_pass(self):
        # A uniform material is an adversarial contact fixture. The two
        # real bottom corners above only produce one spike request apiece.
        for armor in (False, True):
            p = pass_at(surface(self.image, 62), 126, 97, 125, 97, armor=armor)
            self.assertLess(p.trace.index(0x84946A), p.trace.index(0x8498F1))
            self.assertEqual((2, 2, 5, 64), (p.trace.count(0x849F2A), p.byte(0x0BD8),
                                              p.byte(PLAYER + 43), p.byte(0x1F1B)))
            self.assertEqual((0x88, 14) if armor else (0x80, 12), (p.byte(0x0BCF), p.byte(0x0BAA)))

    def test_floor_padding_can_set_pending_damage_three_times_without_a_hit(self):
        original = foreground(self.image, 2)
        for y in range(238, 244):
            p = pass_at(deepcopy(original), 7960, y, 7960, y - 1)
            count = 3 if y < 241 else 1
            self.assertEqual(count, p.trace.count(0x8498B0))
            self.assertEqual([8] * count, [v for a, v in p.writes if a == 0x860BCE])
            self.assertEqual((0, 16, y, 0) if y < 241 else (1, 0x88, 241, 4),
                             (p.trace.count(0x849F2A), p.byte(0x0BCF), p.word(PLAYER + 8), p.byte(PLAYER + 43)))

    def test_hold_is_idempotent_and_each_release_path_draws_once(self):
        for take, release in ((0x81E081, 0x81E0D2), (0x81E715, 0x81E788), (0x81EB0E, 0x81EB7C)):
            p = Probe(self.image, db=0x86, d=ITEM)
            p.put(0x0BAA, 6)
            p.put(0x0BA6, 0x1234, 2)
            p.put(0x1F9F, 45)
            p.run(take, stop=(take + 4,))
            self.assertIn(0x849F97, p.trace)
            self.assertNotIn(0x849FA1, p.trace)
            self.assertEqual((ITEM, 0x1FF, 45, Z | C), (p.d, p.s, p.byte(0x1F9F), p.p & (C | Z)))
            p.run(take, stop=(take + 4,))
            self.assertNotIn(0x849F97, p.trace)
            self.assertEqual((24, 6, 6), (p.byte(0x0BAA), p.byte(0x0C12), p.byte(0x0C16)))
            # Observe the original read only through the supported ROM bank.
            p.run(release, stop=(0x849FBF,))
            self.assertEqual((0x849FBF, 1, 0x366A, 0x6A, 0x9C), (p.pc, p.trace.count(0x849086),
                                                                p.word(0x0BA6), p.x, p.a >> 8))
            self.assertEqual((6, 6, 0, 8, 8), (p.byte(0x0BAA), p.byte(0x0C12), p.byte(0x0C16), p.m, p.ix))
            self.assertEqual(p.byte(0x008000 + p.x), p.a & 255)

    def test_life_checks_slot_word_and_retains_reused_bytes(self):
        for occupied in range(17):
            p = Probe(self.image, db=0x86, d=ACTOR)
            p.put(ACTOR + 0x38, 1)
            p.put(ACTOR + 4, 0x1234AA, 3)
            p.put(ACTOR + 7, 0x5678BB, 3)
            for i in range(occupied):
                p.put(ITEM + i * 48, 0x0100 if i % 2 == 0 else 1, 2)
            free = ITEM + occupied * 48
            if occupied < 16:
                for index in (4, 7, 11):
                    p.put(free + index, 0x80 + index)
            p.run(0x81AC92, stop=(0x84A417,))
            self.assertNotIn(0x849086, p.trace)
            self.assertEqual(min(16, occupied + 1), p.trace.count(0x8282BE))
            if occupied == 16:
                self.assertEqual((0x81AC9A, 8, 8, 0x1FF), (p.pc, p.m, p.ix, p.s))
                self.assertFalse(any(ITEM <= (a & 65535) < 0x1928 for a, _ in p.writes))
                self.assertNotIn(0x84A413, p.trace)
            else:
                self.assertEqual((0x84A417, 8, 16, free), (p.pc, p.m, p.ix, p.x))
                self.assertEqual((1, 4, 0x8B, 0x84, 0x87), tuple(p.byte(free + i) for i in (0, 10, 11, 4, 7)))
                self.assertEqual((0x1234, 0x5678, p.byte(0x00804E)),
                                 (p.word(free + 5), p.word(free + 8), p.a & 255))

    def test_life_from_weighted_row_draws_before_capacity(self):
        for seed in (251, 252, 253):
            for full in (False, True):
                p = Probe(self.image, db=0x86, d=ACTOR)
                p.put(0x0BA6, seed, 2)
                if full:
                    for address in range(ITEM, 0x1928, 48):
                        p.put(address, 1)
                p.run(0x81AC92, stop=(0x84A417,))
                self.assertLess(p.trace.index(0x849086), p.trace.index(0x8282B9))
                self.assertEqual((1, 0x0200 + seed + 2), (p.trace.count(0x849086), p.word(0x0BA6)))
                self.assertEqual((seed >= 252, seed >= 252 and not full),
                                 (0x84A3F7 in p.trace, p.pc == 0x84A417))
                self.assertEqual(0 if full else 4 if seed >= 252 else 1, p.byte(ITEM + 10))

    def test_boss_defeat_through_the_zero_hp_stage_clear(self):
        p = defeat_owner(self.image)
        original = [p.word(0x300 + 2 * i) for i in range(256)]
        biased = [(v & ~31) + min(31, (v & 31) + 7) if i < 128 or i >= 192 else v
                  for i, v in enumerate(original)]
        changes = []
        smoke_visits = []
        burst_visits = []
        phase = 0
        for visit in range(504):
            defeat_dispatch(p, visit)
            self.assertEqual((ACTOR, 0x86, 8, 8, 0x1FF), (p.d, p.db, p.m, p.ix, p.s))
            self.assertEqual(128 if visit == 503 else 0, p.a & 255)
            self.assertEqual(64 if visit == 503 else 0, p.byte(0x1F8E))
            if phase != p.byte(ACTOR + 3):
                phase = p.byte(ACTOR + 3)
                changes.append((visit, phase, p.byte(0x7FE000), p.byte(0x7FE001)))
            if 0x84AA85 in p.trace:
                smoke_visits.append(visit - 60)
            if 0x84AA63 in p.trace:
                burst_visits.append(visit - 60)
            self.assertEqual(3 if 60 <= visit <= 373 and visit % 4 == 0 else 0, p.trace.count(0x849086))
            if visit == 60:
                self.assertIn(0x84A76D, p.trace)
                self.assertNotIn(0x849FAD, p.trace)
                self.assertEqual(original, [p.word(0x7FE200 + 2 * i) for i in range(256)])
                self.assertEqual(biased, [p.word(0x7FE400 + 2 * i) for i in range(256)])
                self.assertEqual([0] * 6, [p.byte(i) for i in range(0x1F13, 0x1F19)])
            if visit in (60, 180, 182, 184, 186, 188, 190):
                self.assertEqual([0xFFFF] * 256 if visit in (180, 184, 188) else biased,
                                 [p.word(0x300 + 2 * i) for i in range(256)])
            if visit in (192, 252, 342, 343, 373, 413, 473):
                self.assertEqual(original[128:192], [p.word(i) for i in range(0x400, 0x480, 2)])
                expected = {192: (0x0428, 0x3726), 252: (32767, 0), 342: (32767, 0),
                            343: (32767, 0x421), 373: (32767, 32767),
                            413: (0x7BDE, 0x7BDE), 473: (0, original[192])}
                self.assertEqual(expected[visit], (p.word(0x300), p.word(0x480)))
        self.assertEqual([(0, 2, 60, 0), (60, 4, 120, 31), (180, 6, 2, 31), (182, 8, 2, 31),
                          (184, 10, 2, 31), (186, 12, 2, 31), (188, 14, 2, 31), (190, 16, 2, 31),
                          (252, 18, 90, 31), (373, 20, 40, 31), (473, 22, 30, 0), (503, 24, 0, 0)],
                         changes)
        self.assertEqual(list(range(132)) + list(range(133, 192, 2)), smoke_visits)
        self.assertEqual(list(range(314)), burst_visits)
        self.assertEqual((0, 1, 1, 1, 1, 0xDBE0), tuple(p.byte(i) for i in (
            0x1F23, 0x1F49, 0x1F31, 0x1F3B, 0x1F1A)) + (p.word(0x0BA6),))
        self.assertEqual(original, [p.word(0x300 + 2 * i) for i in range(256)])
        defeat_dispatch(p, 504)
        self.assertEqual((0x84AA3D, 0, 24), (p.pc, p.a & 255, p.byte(ACTOR + 3)))

    def test_boss_defeat_surviving_player_restores_before_bus_boundary(self):
        p = defeat_owner(self.image)
        p.put(0x0BCF, 16)
        p.put(0x0BAA, 6)
        defeat_dispatch(p, 0)
        self.assertEqual((24, 6, 6, 0x03F6), (p.byte(0x0BAA), p.byte(0x0C12), p.byte(0x0C16), p.word(0x0B72)))
        for visit in range(1, 61):
            defeat_dispatch(p, visit)
        self.assertIn(0x849FBA, p.trace)
        self.assertNotIn(0x84A76D, p.trace)
        self.assertEqual((0x849FBF, 6, 6, 0, 0x366A, 0), (p.pc, p.byte(0x0BAA), p.byte(0x0C12),
                                                           p.byte(0x0C16), p.word(0x0BA6), p.byte(0x7FE000)))

    def test_boss_smoke_on_odd_fade_ticks_and_last_scatter(self):
        for phase in range(4):
            late = 0
            for tick in range(133, 192, 2):
                p = defeat_effect(self.image, tick, phase, 1)
                active = (phase + tick) % 4 == 0
                self.assertEqual((1, 5 if active else 0, 0x84AA84), (p.trace.count(0x84AA85),
                                                                       p.trace.count(0x849086), p.pc))
                if active:
                    late += 1
                    self.assertEqual((1, 9, 128, 64), tuple(p.byte(0x1928 + i) for i in (0, 10, 11, 12)))
                    self.assertEqual((155, 64, 170, 83, 0x39EC), (p.word(0x192D), p.word(0x1930),
                                                                  p.word(0), p.word(2), p.word(0x0BA6)))
            self.assertEqual(15 if phase & 1 else 0, late)
            for tick in (132, 192, 313, 314):
                p = defeat_effect(self.image, tick, phase, 0)
                active = (phase + tick) % 4 == 0 and tick <= 313
                self.assertNotIn(0x84AA85, p.trace)
                self.assertEqual((3 if active else 0, 0xE9F6 if active else 0x1234),
                                 (p.trace.count(0x849086), p.word(0x0BA6)))
                if active:
                    self.assertEqual((132, 93), (p.word(0), p.word(2)))

    def test_boss_scatter_allocates_only_after_three_draws(self):
        for free, expected_pc, draws, pending in ((0, 0x84AA84, 3, 0), (1, 0x84AA84, 5, 0),
                                                 (2, 0x84A46D, 5, 0x1948)):
            p = defeat_effect(self.image, 133, 3, free)
            self.assertEqual((expected_pc, draws, 2), (p.pc, p.trace.count(0x849086), p.trace.count(0x8282D3)))
            if pending:
                self.assertEqual((pending, 0), (p.x, p.byte(pending)))
            self.assertEqual((0x0508, 3), (p.word(4), p.byte(8)))

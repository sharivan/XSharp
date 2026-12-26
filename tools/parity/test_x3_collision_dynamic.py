"""X3 USA, CPU-only terrain, capsule, Hornet and encounter-release probes.

Initial motion, actor records and inventory are controlled inputs. The two
nonlethal spike examples expand their original stage foregrounds in RAM.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
from native_probe import C, M, V, X, Probe
from test_x3_bank01_03_hud import foreground


def spike_damage(image):
    """Map (stage, body level, immunity) to requested damage, remaining HP and barrier flags."""
    results = {}
    for stage, x, y, old_x, old_y, entry in (
        (4, 4026, 1136, 4025, 1136, 0x04C377),
        (8, 5688, 1185, 5688, 1184, 0x04C8D8),
    ):
        original = foreground(image, stage)
        original.trace.clear()
        original.writes.clear()
        for a, word in ((0x09DD, x), (0x09E0, y), (0x09FA, old_x), (0x09FC, old_y), (0x09F8, 0xB404)):
            original.put(a, word, 2)
        original.put(0x09FF, 16)
        original.put(0x1FD2, 16)
        for armor in (0, 1, 2):
            for immune in (False, True):
                p = deepcopy(original)
                p.put(0x1FD1, 4 if armor else 0)
                p.put(0x1FD7, 64 if armor == 2 else 0)
                p.put(0x0A62, int(immune))
                p.run(0x00D9F7, stop=(0x00DA08,), limit=4000)
                if (p.trace.count(entry), p.trace.count(0x04D06F), p.byte(0x1F2E)) != (1, int(not immune), 0):
                    raise AssertionError("Unexpected material, damage admission or gate restoration")
                if (p.word(0x09DD), p.word(0x09E0), p.byte(0x0A03)) != (old_x, y, 1 if stage == 4 else 4):
                    raise AssertionError("Unexpected position correction or contact flags")
                raw_hp = p.byte(0x09FF)
                remaining = raw_hp & 127
                results[stage, armor, immune] = (p.byte(0x09FE), remaining, p.byte(0x1FFF))
                if (raw_hp >> 7, p.byte(0x0A08), p.byte(0x0A7B)) != ((0, 0, 0) if immune else (1, 1, 0x8E)):
                    raise AssertionError("Unexpected health refresh or reaction")
                # Verify the same HP byte after display acknowledgement. Inspect bus writes only.
                p.p &= ~X
                p.run(0x038FED)
                second = [v for a, v in p.writes if a == 0x066009]
                if p.byte(0x09FF) != remaining or second[-1] != 48 + 2 * (16 - remaining):
                    raise AssertionError("Unexpected HUD health scale or acknowledgement")
    return results


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3DynamicCollisionTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, **kw):
        return Probe(self.image, db=6, **kw)

    def test_nonlethal_spikes_at_the_two_native_layouts(self):
        result = spike_damage(self.image)
        self.assertEqual(result, {
            (stage, armor, immune): (2, 16, 0) if immune else (2, 15 if armor else 14, (0, 128, 32)[armor])
            for stage in (4, 8) for armor in (0, 1, 2) for immune in (False, True)
        })

    def test_unmodified_foreground_nonlethal_spike_positions(self):
        spec = layouts.GAMES["X3"]
        levels = layouts.pointer_rows(self.image, spec)
        positions = []
        for stage, row in enumerate(levels[:spec.stages]):
            layer = layouts.read_layer(layouts.Footprint(self.image), spec, row, False, descriptors=False)
            lookup = {}
            for scene in range(layer.layout.count):
                for k, word in enumerate(layer.map_words(scene)):
                    if word not in lookup:
                        lookup[word] = asm.read(self.image, row[4] + word, 1)[0]
                    if lookup[word] & 63 != 62:
                        continue
                    for i, active in enumerate(layer.layout.grid):
                        if scene == active:
                            positions.append((stage, (i % layer.layout.width) * 256 + k % 16 * 16,
                                              (i // layer.layout.width) * 256 + k // 16 * 16))
        self.assertEqual(sorted(positions), [(4, 4032, y) for y in range(1088, 1216, 16)]
                         + [(8, x, 1200) for x in range(5664, 5728, 16)])

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + game) for game in ("X1", "X2")),
                         "Requires the other two original images")
    def test_floor_spike_tables_across_titles_before_mitigation(self):
        for game, db, table, first, context, slot, request, response, raw in (
            ("X1", 0x86, 0x84961C, 0x8498B0, 0x1F1C, 0x0BA8, 0x0BCE, 0x849F2A, 8),
            ("X2", 0x06, 0x08D1AA, 0x08D509, 0x1F2E, 0x09D8, 0x09FE, 0x08DBE4, 2),
            ("X3", 0x06, 0x04C553, 0x04C8D8, 0x1F2E, 0x09D8, 0x09FE, 0x04D06F, 2),
        ):
            image = asm.load_game(game)
            for material in (62, 63):
                for player in (False, True):
                    for local in (7, 8, 9):
                        with self.subTest(game=game, material=material, player=player, local=local):
                            p = Probe(image, db=db, ix=16, x=2 * material)
                            p.put(0x2C, slot, 2)
                            p.put(slot + 8, 101, 2)
                            p.put(context, 128 if player else 0)
                            p.put(8, 0x86)
                            p.put(14, local)
                            entry = (table & 0xFF0000) | p.word(table + material * 2)
                            self.assertEqual(entry, first + (12 if material == 63 else 0))
                            p.run(entry, stop=(response,))
                            expected = raw if material == 62 else 127
                            self.assertEqual(p.byte(request), expected if player else 0)
                            self.assertEqual(p.pc == response, player and local >= 8)
                            y = 107 - local if game == "X3" and not player else min(101, 109 - local)
                            self.assertEqual((p.word(slot + 8), p.m, p.ix), (y, 8, 16))
                            if not player:
                                self.assertEqual(p.a & 255, int(game == "X3" or local >= 8))

    def uniform_terrain(self, material, axis, context=True, immune=False):
        # Every map word is zero. Supply its material at a private WRAM address.
        p = self.probe(d=0x0200)
        p.put(0x09C2, 0x7E2000, 3)
        p.put(0x7E2000, material)
        for addr, value in ((0x09FF, 16), (0x09E9, 64), (0x0A62, int(immune)), (0x0A48, 0x10)):
            p.put(addr, value)
        for addr, value in ((0x09F8, 0xB404), (0x09DD, 126), (0x09E0, 97),
                            (0x09FA, 125 if axis == "side" else 126),
                            (0x09FC, {"up": 98, "down": 96, "side": 97}[axis]),
                            (0x0A7F, 0x8888), (0x0A8C, 0x7777), (0x0A51, 0xAAAA),
                            (0x0A39, 0x7777), (0x09F6, 0xAA40), (0x0A37, 0x3333)):
            p.put(addr, value, 2)
        if context:
            p.run(0x00D9F7, stop=(0x00DA08,), limit=4000)
            self.assertEqual((p.d, p.byte(0x1F2E)), (0x0200, 0))
        else:
            p.d = 0x09D8
            p.run(0x04C0F7, limit=4000)
        return p

    def test_upper_and_lower_fluid_probes_change_player_parameters_without_blocking(self):
        for axis in ("up", "down"):
            for material in (0, 13, 14, 15, 16):
                for player in (False, True):
                    wet = material in (13, 14)
                    entry = {("up", False): 0x04C469, ("up", True): 0x04C496,
                             ("down", False): 0x04C5D3, ("down", True): 0x04C8BA}[axis, wet]
                    p = self.uniform_terrain(material, axis, player)
                    self.assertEqual((p.trace.count(entry), p.byte(0x0A03), p.word(0x09E0)), (3, 0, 97))
                    values = p.byte(0x0A48), p.word(0x09F6), p.word(0x0A37), p.word(0x0A39)
                    self.assertEqual(values, (0x10, 0xAA40, 0x3333, 0x7777) if not player else
                                     (0x11, 0xAA21, 0xFD40, 0xFF00) if wet else (0x10, 0xAA40, 0xFA80, 0x7777))

    def test_spike_axes_and_repeated_contact_on_a_synthetic_uniform_surface(self):
        for material in (62, 63, 190):
            for axis in ("up", "down", "side"):
                for immune in (False, True):
                    p = self.uniform_terrain(material, axis, immune=immune)
                    x, y, flags = {"up": (126, 98, 8), "down": (126, 97, 4), "side": (121, 97, 5)}[axis]
                    hits = 0 if immune else 2 if axis == "side" else 1
                    request = 127 if material == 63 else 2
                    self.assertEqual((p.word(0x09DD), p.word(0x09E0), p.byte(0x0A03)), (x, y, flags))
                    self.assertEqual((p.word(0x0A7F), p.word(0x0A8C), p.byte(0x1F2D)), (0, 0, 64))
                    self.assertEqual((p.byte(0x09FE), p.byte(0x0A08), p.trace.count(0x04D06F)), (request, hits, hits))
                    self.assertEqual(p.byte(0x09FF), 16 if immune else 128 + max(0, 16 - hits * request))
                    self.assertEqual(p.word(0x0A51), 0xAAAA if axis == "up" else 0)
                    if axis == "side" and hits:
                        self.assertLess(p.trace.index(0x04D06F), p.trace.index(0x04C4F7))

    def test_wet_and_dry_fall_limit_is_applied_before_gravity(self):
        for mat, terminal, gravity in ((0, 1408, 64), (13, 704, 33), (14, 704, 33)):
            for speed in (terminal - 1, terminal, terminal + 1, 1800):
                p = self.uniform_terrain(mat, "down")
                p.d = 0x09D8
                p.p &= ~M
                p.put(0x09F4, -speed, 2)
                y = p.word(0x09E0) * 256 + p.byte(0x09DF)
                p.run(0x048591, stop=(0x04859C,))
                result = min(speed, terminal) + gravity
                self.assertEqual((p.m, p.ix, p.word(0x09F4)), (16, 8, -result & 65535))
                self.assertEqual(p.word(0x09E0) * 256 + p.byte(0x09DF), y + result)

    def capsule_contact(self, dx, dy, *, opened=False, waiting=False, override=None):
        # Actual stage 6 placement, standing player box. Do not enter the scene action.
        p = self.probe(d=0x0D18, p=V | C)
        for a, value in ((0x1E5D, 1280), (0x1E60, 1792), (0x0D18, 0x0201), (0x0D1D, 1344),
                         (0x0D20, 1922), (0x09DD, 1344 + dx), (0x09E0, 1922 + dy), (0x09F8, 0xB404)):
            p.put(a, value, 2)
        for a, value in ((0x0D22, 0x4D), (0x0D27, 0x88 if opened else 0x80), (0x09DB, 0xA5),
                         (0x09DA, 0x1E if waiting else 0), (0x09FF, 16), (0x09DC, 0x77),
                         (0x09DF, 0x45), (0x0A03, 4)):
            p.put(a, value)
        if override:
            p.put(*override)
        p.run(0x13C000, stop=(0x13C0FB,), limit=2500)
        self.assertEqual((p.pc, p.m, p.ix, p.db, p.d), (0x13C0FB, 8, 8, 6, 0x0D18))
        self.assertEqual((p.byte(0x09DC), p.byte(0x09DF)), (0x77, 0x45))
        self.assertNotIn(0x04D06F, p.trace)
        self.assertNotIn(0x04C05B, p.trace)
        pairs = [0xCC9A] if waiting else [0xCC96, 0xCC9A]
        pointers = [a + (8 if opened else 0) + n for a in pairs for n in (0, 16)]
        self.assertEqual([value for addr, value in p.writes if addr & 0xFFFF == 0x0D38],
                         [v & 255 for v in pointers])
        self.assertEqual(p.word(0x0D38), pointers[-1])
        observed = [a for a in p.trace if a in (0x04BFAE, 0x13C588, 0x04CA30)]
        self.assertEqual(observed, [0x04BFAE, 0x13C588, 0x04CA30] * len(pairs))
        return p

    def test_capsule_push_order_opening_edge_depth_and_crush_suppression(self):
        # Player X,Y relative to the capsule, opened, waiting, net movement, player flags, support.
        for x, y, opened, waiting, dx, dy, contact, rider in (
            (0, -59, False, False, 0, 0, 0, False),
            (0, -58, False, False, 0, 0, 0x84, True),
            (0, -57, False, False, 0, -1, 0x84, True),
            (0, -52, False, False, 0, -2, 0x84, True),
            (0, -51, False, False, -6, 0, 0x81, False),
            (0, -51, False, True, 0, 0, 0, False),
            (0, -30, False, False, -6, -1, 0x85, True),
            (0, -30, True, False, -6, 0, 0x81, False),
            (0, -14, False, False, -12, 0, 0x81, False),
            (0, -14, False, True, -6, 0, 0x81, False),
            (0, -14, True, True, 0, 0, 0, False),
            (0, 0, False, False, -6, 1, 0x89, False),
            (0, 0, True, False, 0, 1, 8, False),
            (0, 20, True, True, 0, -2, 0x84, True),
            (0, 60, False, True, 0, 2, 8, False),
            (0, 60, True, True, 0, 3, 0x88, False),
            (39, -29, False, False, 0, 0, 0xC0, False),
            (40, -29, False, False, 0, 0, 0, False),
        ):
            with self.subTest(x=x, y=y, opened=opened, waiting=waiting):
                p = self.capsule_contact(x, y, opened=opened, waiting=waiting)
                self.assertEqual((p.word(0x09DD) - 1344 - x, p.word(0x09E0) - 1922 - y), (dx, dy))
                self.assertEqual((p.byte(0x0A04), p.byte(0x0D44)), (contact, 128 + int(rider)))
                self.assertEqual((p.trace.count(0x04CC5C), p.byte(0x09FF)), (2 if waiting else 4, 16))

    def test_capsule_suppressed_push_can_still_set_side_flags(self):
        for gate in ((0x0CD3, 64), (0x0A3C, 1), (0x09FF, 128), (0x09F8, 0, 2)):
            for dx in (-25, 25):
                p = self.capsule_contact(dx, -14, override=gate)
                self.assertEqual((p.word(0x09DD), p.word(0x09E0)), (1344 + dx, 1908))
                self.assertEqual(p.byte(0x0A04), 0 if len(gate) == 3 else 128 if dx < 0 else 192)
                self.assertEqual(p.trace.count(0x04CC5C), 4 if len(gate) == 3 else 2)

    def test_distant_capsule_frees_its_marker_before_contact(self):
        p = self.probe(d=0x0D18)
        for a, value in ((0x0D18, 0x0201), (0x0D1D, 1344), (0x0D20, 1922),
                         (0x0D24, 0xEE02), (0x7EEE02, 0x8888)):
            p.put(a, value, 2)
        p.run(0x13C000)
        self.assertEqual((p.word(0x0D18), p.word(0x7EEE02)), (0, 0x8800))
        self.assertEqual((p.pc, p.m, p.ix, p.db, p.d, p.x), (0x02D932, 8, 16, 6, 0x0D18, 0xEE02))
        self.assertNotIn(0x04BFAE, p.trace)

    def hornet(self, x, y, selector, right=False):
        p = self.probe(d=0x0D18)
        for off, value in ((0, 1), (1, 2), (0x0A, 0x53), (0x0B, selector), (0x0E, 1),
                           (0x11, 0x69 if right else 0x29), (0x16, 0x52), (0x26, 3),
                           (0x27, 0x91), (0x28, 0x12), (0x2F, 1)):
            p.put(p.d + off, value)
        for a, value in ((p.d + 5, 256), (p.d + 8, 256), (p.d + 32, 0xEAC7),
                         (0x09DD, 256 + x), (0x09E0, 256 + y), (0x09F8, 0xB404)):
            p.put(a, value, 2)
        p.put(0x09FF, 16)
        return p

    def test_hornet_inclusive_contact_boundaries_and_final_descriptor(self):
        for selector in (4, 6):
            for right in (True, False):
                sign = -1 if right else 1
                for x, y in ((0, 0), (0, -38), (0, -37), (20, -37), (21, -37), (26, -37), (27, -37),
                             (-22, 27), (-23, 27), (19, 27), (19, 28), (0, 39), (0, 40), (18, 51),
                             (19, 51), (-14, 51), (-15, 51), (0, 52)):
                    p = self.hornet(sign * x, y, selector, right)
                    p.run(0x399E03, stop=(0x399E6E,), limit=3000)
                    lower = -14 <= x <= 18 and -5 <= y <= 51
                    upper = -22 <= x <= 26 and -37 <= y <= 27
                    single = -20 <= x <= 20 and -37 <= y <= 39
                    hit = (lower or upper) if selector == 4 else single
                    self.assertEqual((p.byte(0x09FF), p.byte(0x0A62), p.byte(0x0A08)),
                                     (0x8D, 1, 1) if hit else (16, 0, 0))
                    self.assertEqual(p.trace.count(0x04CB31), 2 if selector == 4 else 1)
                    self.assertEqual(p.trace.count(0x04CD6A), int(hit))
                    ops = [v for a, v in p.writes if a & 65535 in (0x0D38, 0x0D39)]
                    self.assertEqual(ops, [219, 234, 209, 234] if selector == 4 else [199, 234])
                    self.assertEqual((p.word(0x0D38), p.byte(0x0D3F)), (0xEAD1 if selector == 4 else 0xEAC7, 17))

    def test_hornet_weapon_uses_previous_body_after_action_transition(self):
        p = self.hornet(0, 0, 7)
        p.put(p.d + 2, 0x0404, 2)
        p.put(p.d + 15, 128)
        # Synthetic ID-zero shot carrying the standing rectangle. X=277
        # reaches the newly selected upper part but misses the previous body.
        for a, v in ((0x10D8, 1), (0x10DD, 277), (0x10E0, 256), (0x10E2, 0), (0x10F8, 0xB404)):
            p.put(a, v, 2)
        p.run(0x399DF6, stop=(0x399E6E,), limit=6000)
        self.assertLess(p.trace.index(0x399F24), p.trace.index(0x04CB74))
        self.assertNotIn(0x04CEDC, p.trace)
        self.assertEqual((p.byte(0x0D23), p.word(0x0D38), p.byte(0x0D3F), p.byte(0x09FF)),
                         (4, 0xEAD1, 17, 0x8D))
        # Repeat only the contact portion without moving either record.
        p.run(0x399E03, stop=(0x399E6E,), limit=6000)
        self.assertIn(0x04CEDC, p.trace)
        self.assertNotIn(0x04CB31, p.trace)
        self.assertEqual((p.word(0x0D38), p.byte(0x0D3F), p.byte(0x0D4F), p.byte(0x0D40)),
                         (0xEAD1, 0x90, 60, 1))

    def test_hornet_second_overlap_can_change_its_target(self):
        for occupied in (False, True):
            p = self.hornet(0, 0, 4)
            # Both bodies are deliberately active at one position. No assertion
            # that this arrangement is obtainable in the normal boss room.
            for a, value in ((0x0CC8, 1), (0x0CCD, 256), (0x0CD0, 256), (0x0CE8, 0xB50D)):
                p.put(a, value, 2)
            p.put(0x0CEF, 32)
            p.put(0x0A60, int(occupied))
            p.run(0x399E03, stop=(0x399E6E,), limit=4000)
            targets = [a for a in p.trace if a in (0x04CD6A, 0x04CE8F)]
            self.assertEqual(targets, [0x04CE8F] if occupied else [0x04CD6A, 0x04CE8F])
            self.assertEqual((p.byte(0x09FF), p.byte(0x0CEF), p.byte(0x0CF8), p.byte(0x0D14)),
                             (16 if occupied else 141, 29, 1, 32))

    def test_room_defeat_contact_release_precedes_the_wait_request(self):
        for stage, fixed in ((7, 0), (7, 1), (11, 0), (11, 1)):
            for hp in (0, 16, 128, 144):
                for alternate in (False, True):
                    p = self.probe(d=0x0D18)
                    for a, value in ((0x09FF, hp), (0x1FAE, stage), (0x0CC8, fixed), (0x0A08, 5),
                                     (0x0A42, 14), (0x0A7D, 16 if alternate else 0), (0x1F45, 127),
                                     (0x0D18, 128), (0x0D1B, 2), (0x0D4D, 2), (0x0D23, 1)):
                        p.put(a, value)
                    for a in range(0x1F25, 0x1F2D):
                        p.put(a, 127)
                    p.run(0x3FE1C9, stop=(0x3FE393,))
                    self.assertEqual((p.word(0x0D1A), p.byte(0x0D4D), p.byte(0x1F4F)), (512, 1, 127))
                    self.assertNotIn(0x3FE2BA, p.trace)
                    p.run(0x3FE1C9, stop=(0x3FE393,), limit=3000)
                    self.assertEqual((p.word(0x0D1A), p.byte(0x0D4D), p.byte(0x0D18)), (2, 0, 1))
                    self.assertEqual([p.byte(a) for a in range(0x1F25, 0x1F2D)], [0] * 7 + [127])
                    self.assertEqual([a for a, _ in p.writes if 0x060300 <= a < 0x060500],
                                     list(range(0x060440, 0x060460)))
                    self.assertLess(p.trace.index(0x01805B), p.trace.index(0x3FE2D9))
                    requests = [v for a, v in p.writes if a == 0x060A7B]
                    signals = [v for a, v in p.writes if a == 0x061F4F]
                    alive = bool(hp & 127)
                    special = stage == 11 and fixed
                    self.assertEqual(requests, [] if not alive else [142] if alternate else [142, 158])
                    self.assertEqual(signals, [127] if not alive else [127, 0, 1] if special else [127, 0])
                    self.assertEqual(p.byte(0x1F45), 1 if special and alive else 127)
                    self.assertEqual((p.byte(0x0A46), p.byte(0x0A08)), (128, 0) if alive and not alternate else (0, 5))
                    self.assertEqual(p.byte(0x0A7D), 0 if not alternate else 176 if alive else 16)
                    # Jump to the independently reviewed final countdown with
                    # nonzero variant. The outer worker reasserts $1F4F first.
                    p.put(0x0D1A, 4)
                    p.put(0x0D4D, 1)
                    p.run(0x3FE1C9)
                    self.assertEqual((p.byte(0x0D4C), p.pc), (255, 0x3FE28D))
                    self.assertEqual((p.byte(0x1F45), p.byte(0x1F4F)),
                                     (127, 127) if not alive else (1, 127) if special else (0, 0))


if __name__ == "__main__":
    unittest.main()

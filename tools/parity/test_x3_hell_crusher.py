"""Exercise X3 USA stage 07 with the pinned map layers and CPU object loops.

The fixtures supply module boundaries, static player coordinates and object
capacity. No PPU, DMA, audio playback, live input or engine time is simulated.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_object_programs as programs
import native_placements as placements
from native_probe import C, N, V, Z, Probe


def load_room(image, *, fx=0, fy=0):
    """Expand both layers in one WRAM image, then release the requested object set."""
    spec = layouts.GAMES["X3"]
    row = layouts.pointer_rows(image, spec)[7]
    foreground, background = [
        layouts.read_layer(layouts.Footprint(image), spec, row, back, descriptors=False)
        for back in (False, True)
    ]
    p = layouts.run_layer(image, spec, foreground, False)
    p.p |= 0x30
    p.x = p.y = 0
    layouts.run_layer(image, spec, background, True, probe_factory=lambda image, db: p)
    p.p |= 0x30
    p.x = p.y = 0
    for a, pointer in ((0x09C2, row[4]), (0x09C5, row[3]), (0x09C8, row[8])):
        p.put(a, pointer, 3)
    event = placements.decode_directory(image, placements.DIRECTORIES["X3"])[7][2][101]
    if (event.address, event.kind, event.selector, event.parameter, event.x, event.y, event.flags) != (
            0x3CEB77, 3, 0x30, 0, 4224, 1408, 4):
        raise ValueError("Unexpected stage 07 Hell Crusher marker")
    for a, value in ((0x0D18, 1), (0x0D22, event.selector), (0x0D1D, event.x), (0x0D20, event.y),
                     (0x1FAE, 7), (0x1E5D, 4096), (0x1E60, 1280), (0x1F18, 10),
                     (0x09DD, 4160), (0x09E0, 1415), (0x09D6, 0x8A95)):
        p.put(a, value, 2)
    p.put(0xD1C, fx)
    p.put(0xD1F, fy)
    for _ in range(2):
        p.run(0x00DCC0)
        if (p.word(0x0040), p.word(0x0042), p.byte(0x1F18), p.word(0x0D1A)) != (
                0x0101, 0xB1FC, 9, 2):
            raise ValueError("Expected task pending and child creation blocked")
    # Run the set independently. Copy only CPU metadata, then supply the task release.
    task, _ = programs.probe_set("X3", image, programs.catalogue("X3", image), 7, 9)
    for a, value in task.writes:
        if 0x7F8200 <= a < 0x7F8400:
            p.put(a, value)
    p.put(0x0040, 0)
    p.run(0x00DCC0, limit=5000)
    return p


def effect_vacancies(p, count):
    """Reserve the tail via the high occupancy byte without activating dummy effects."""
    for index in range(40):
        p.put(0x1818 + 32 * index, 0 if index < count else 0x0100, 2)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3HellCrusherTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, **kw):
        return Probe(self.image, db=6, **kw)

    def test_breach_and_entry_patch_the_loaded_rooms(self):
        p = load_room(self.image)
        self.assertIn(0x3CA16D, p.trace)
        self.assertEqual((p.word(0x0D1A), p.byte(0x0D4D), p.byte(0x0D51)), (4, 5, 10))
        self.assertEqual((p.word(0x0D59), p.word(0x0D99)), (0x0202, 0x0402))
        self.assertEqual((p.word(0x1EA2), p.word(0x1EA4), p.byte(0xC1)), (0xFA00, 0xFE80, 0x13))
        self.assertEqual((p.byte(0x7EE800 + 5 * 32 + 16), p.byte(0x7EEC00 + 32 + 11)), (27, 8))
        # Hold every successful effect. Congestion must not stall the wall edits.
        impacts = []
        for tick in range(1, 61):
            p.run(0x00DCC0, limit=8000)
            changes = [(a, v) for a, v in p.writes if 0x7E2800 <= a < 0x7EE800]
            if tick % 10:
                self.assertEqual(changes, [])
                self.assertNotIn(0x3CA73B, p.trace)
                continue
            self.assertEqual((p.trace.count(0x04D6AE), p.trace.count(0x3CA96A)), (6, 7))
            self.assertEqual((p.byte(0x1E89), p.word(0x2C)), (32, 4344))
            self.assertEqual(len(changes), 2)
            (a, lo), (b, hi) = changes
            self.assertEqual(b, a + 1)
            impacts.append((tick, p.word(0x2E) - 1280, a, lo + (hi << 8), p.trace.count(0x04BE35)))
        self.assertEqual(impacts, [
            (10, 136, 0x7E5F1E, 0x02D, 22), (20, 152, 0x7E5F3E, 0x02D, 22),
            (30, 120, 0x7E5EFE, 0x195, 22), (40, 168, 0x7E5F5E, 0x02D, 1),
            (50, 104, 0x7E5EDE, 0x196, 1), (60, 184, 0x7E5F7E, 0x02D, 1),
        ])
        self.assertEqual((p.word(0x0D19), p.byte(0x0D4D), p.word(0x0D32)), (0x0600, 0, 0xFDC0))
        self.assertEqual(sum(bool(p.byte(a)) for a in range(0x1818, 0x1D18, 32)), 40)
        for move in range(1, 108):
            p.run(0x00DCC0, limit=3000)
            pose = move % 3
            left = (4480 * 256 - move * 576) // 256
            self.assertEqual((p.word(0x0D1D), p.word(0x0D9D), p.word(0x1EA2)),
                             (left, left, 0xFA00 + 4480 - left))
            self.assertEqual((p.byte(0x0D4E), p.byte(0x0DCE), p.trace.count(0x3CA763)), (pose, pose, 2))
            tile = (0x3C, 0x48, 0x4C)[pose]
            strip = [(0x7EB76C + j, tile + j // 2 if j % 2 == 0 else 0) for j in range(8)]
            self.assertEqual([(a, v) for a, v in p.writes if 0x7E2800 <= a < 0x7EE800], strip * 2)
        self.assertEqual((p.word(0x0D19), p.byte(0x0D51), p.word(0x0D1D), p.byte(0x0D1C)),
                         (2, 60, 4239, 64))
        p.run(0x00DCC0)
        self.assertEqual((p.byte(0x0D51), p.byte(0x0DCE), p.word(0x7EB76C)), (59, 2, 0x4C))
        self.assertNotIn(0x3CA763, p.trace)

    def test_entry_retains_slot_fractions_then_holds_the_cab_while_the_arm_resets(self):
        for x, y, count, last, pose in ((0xBF, 1, 107, 0x8FFF, 1), (0xC0, 3, 108, 0x8DC0, 0),
                                         (0xC3, 42, 108, 0x8DC3, 0)):
            p = load_room(self.image, fx=x, fy=y)
            self.assertEqual((p.byte(0xD1C), p.byte(0xD1F)), (x, y))
            for _ in range(60):
                p.run(0x00DCC0, limit=8000)
            for move in range(1, count + 1):
                p.run(0x00DCC0, limit=3000)
                cab = move // 2 % 2
                self.assertEqual((p.byte(0xD2F) & 127, p.byte(0xD6F) & 127),
                                 (cab, 11 if move == count else 11 + cab))
                self.assertEqual(p.word(0xD19), 2 if move == count else 0x600)
            self.assertEqual((p.word(0xD1C), p.word(0xD1F)), (last, 0x9000+y))
            for _ in range(59):
                p.run(0x00DCC0, limit=3000)
                self.assertEqual((p.byte(0xD2F) & 127, p.byte(0xD6F) & 127), (pose, 11))

    def test_retreat_and_rush_advance_the_two_scripts_independently(self):
        entry = load_room(self.image)
        for _ in range(167):
            entry.run(0x00DCC0, limit=8000)
        for dx, cab, arm in ((56, (0, 0, 0, 0), (11, 11, 11, 11)), (-130, (0, 0, 1, 1), (11, 12, 12, 11))):
            p = deepcopy(entry)
            p.put(0x09DD, 4239+dx, 2)
            p.put(0xD51, 1)
            for step in range(26):
                p.run(0x00DCC0, limit=8000)
                self.assertEqual((p.byte(0xD2F) & 127, p.byte(0xD6F) & 127), (cab[step % 4], arm[step % 4]))

    def test_burst_group_crosses_the_two_table_ends(self):
        first = []
        for seed in range(4):
            p = self.probe(d=0x0D18)
            p.put(0x1E5D, 4096, 2)
            p.put(0x1E60, 1280, 2)
            p.put(0x09D6, seed, 2)
            p.run(0x3CA694, limit=3000)
            self.assertEqual((p.x, p.m, p.ix, p.p & N), (0xFE, 8, 8, N))
            self.assertEqual((p.trace.count(0x04BE35), p.trace.count(0x04D6AE)), (1, 6))
            first.append((p.word(0x181D), p.word(0x1820)))
        self.assertEqual(first, [(4344, 1384), (490, 1280), (4336, 1376), (4336, 1376)])

    def test_track_phase_uses_the_sign_of_the_wrapped_integer_difference(self):
        for old, current, expected in (
            (1, 0, (1, 2, 0, 0)), (0, 1, (2, 0, 1, 1)),
            (0, 0xFFFF, (1, 2, 0, 0)), (0xFFFF, 0, (2, 0, 1, 1)),
            (0x8000, 0x7FFF, (1, 2, 0, 0)), (7, 7, (0, 1, 2, 0xFF)),
        ):
            for pose, result in zip((0, 1, 2, 0xFF), expected):
                p = self.probe(d=0x0D98)
                p.put(0x0D9D, current, 2)
                p.put(0x0DBA, old, 2)
                p.put(0x0DCE, pose)
                calls = []
                p.run(0x3CA8AA, hooks={0x02C411: lambda c: calls.append((c.word(0x2C), c.word(0x2E), c.a))})
                self.assertEqual((p.byte(0x0DCE), p.m, p.ix, p.db, p.d), (result, 8, 8, 6, 0x0D98))
                self.assertEqual(calls, [] if current == old else [(0x0B60, 0x01B0, 8 + result)])
                if current == old:
                    self.assertEqual(p.p & (N | Z | V | C), C | Z)

    def test_palette_merges_two_independent_nullable_words_without_status_check(self):
        for horizontal in (0, 0x1318):
            for vertical in (0, 0x1358):
                p = self.probe(d=0x0D18, x=0xF6, y=0xA7, p=C | V)
                p.put(0x7FCDC0, horizontal, 2)
                p.put(0x7FCDC2, vertical, 2)
                for a, value in ((0x0D29, 0x27), (0x1329, 0x99), (0x1369, 0xD0), (0, 0xB5)):
                    p.put(a, value)
                p.run(0x3CA9DB)
                self.assertEqual((p.word(0x1318), p.word(0x1358)), (0, 0))
                self.assertEqual((p.byte(0x1329), p.byte(0x1369), p.byte(0)),
                                 (0x97 if horizontal else 0x99, 0xD6 if vertical else 0xD0,
                                  6 if horizontal or vertical else 0xB5))
                self.assertEqual((p.a, p.x, p.y, p.p & (C | V | N | Z), p.m, p.ix, p.d, p.db),
                                 (0x13D6 if vertical else 0, 0x58 if vertical else 0x18 if horizontal else 0xF6,
                                  0xA7, C | V | (N if vertical else Z), 8, 8, 0x0D18, 6))

    def test_player_hold_fade_and_blue_effect_bank_precede_the_palette_task(self):
        p = self.probe(d=0x0D18)
        for a, value in ((0x0D18, 1), (0x0D19, 4), (0x1FAE, 7), (0x09FF, 16),
                         (0x1F72, 1), (0x0A08, 17)):
            p.put(a, value)
        commands = []
        for visit in range(1, 94):
            p.put(0x09CC, (visit + 143) & 255)
            p.run(0x3CA5BD, hooks={0x00856D: lambda c: commands.append((visit, c.a & 255, c.y))}, limit=6400)
            self.assertEqual(p.byte(0x1F25), 127 if 32 <= visit < 92 else 0)
            self.assertEqual(p.byte(0x1F2C), 127 if visit >= 32 else 0)
            self.assertEqual(p.byte(0x0D18), 128 if 32 <= visit < 92 else 1)
            self.assertEqual(p.byte(0x0A7B), 0 if visit < 32 else 0x98 if visit < 92 else 0x9E)
            self.assertEqual(p.byte(0x0A08), int(visit < 92))
            for addr, at in ((0x04D0E8, 32), (0x01805B, 92), (0x04D130, 92),
                             (0x04D1CA, 92), (0x0081AF, 93)):
                self.assertEqual(addr in p.trace, visit == at)
            self.assertEqual(p.word(0x0444), 0x7FB3 if visit >= 92 else 0)
        self.assertEqual(commands, [(32, 0xF6, 3)])
        self.assertEqual([p.word(0x0440 + 2*i) for i in range(16)],
                         [0x3DF2, 0x7FFF, 0x7FB3, 0x7B49, 0x7A8D, 0x7A27, 0x7C62, 0x5294,
                          0x7F45, 0x61E5, 0x5903, 0x031F, 0x051A, 0x6318, 0x4631, 0x0C63])

    def test_hide_fills_include_the_low_horizontal_pointer_before_restore(self):
        for pointer, alias in ((0, 0x0012), (0x1318, 0x1312)):
            p = self.probe(d=0x0D18)
            p.put(0x7FCDC0, pointer, 2)
            p.put(0x7FCD92, 0x0A00, 2)
            p.put(0x7FCD94, 0x1200, 2)
            for a, value in ((0x0D18, 1), (0x0D19, 4), (0x0D29, 0x27), (0x0D53, 2),
                             (0x0D1A, 2), (0x0D1B, 2), (0x58, 5), (0xC1, 0x13)):
                p.put(a, value)
            p.run(0x3CA5BD)
            self.assertEqual((p.byte(0x0D4C), p.byte(0x0D1B), p.byte(0xC1)), (1, 4, 0x11))
            self.assertEqual((p.word(0x1EA2), p.word(0x1EA4)), (0xFA00, 0xFF80))
            self.assertEqual([(a, v) for a, v in p.writes if 0x7FCDA0 <= a <= 0x7FCDC1],
                             [(a, 1) for a in range(0x7FCDC0, 0x7FCD9F, -1)])
            self.assertEqual((p.word(0x7FCDC0), p.byte(alias)), (alias - 0x11, 0))
            p.put(0x1EA2, 1, 2)
            p.run(0x3CA5BD)
            self.assertEqual((p.word(0x1EA2), p.byte(alias)), (0xFA00, 6))
            self.assertIn((0x060000 | alias, 6), p.writes)
            p.put(0x0058, 0xFF)
            for remaining in range(60, 0, -1):
                p.run(0x3CA5BD)
                self.assertEqual((p.word(0x0D1A), p.byte(0x0D4D), p.word(0x1E70)), (4, remaining, 4096))
                self.assertNotIn(0x3CA9CA, p.trace)
            requests = []
            p.run(0x3CA5BD, hooks={0x0084BC: lambda c: requests.append(c.a & 255)}, limit=2000)
            self.assertEqual(requests, [0x1F])
            self.assertEqual((p.word(0x1E6E), p.word(0x1E70), p.byte(0xC1)), (0x0A00, 0x1200, 0x13))
            self.assertEqual((p.word(0x0D18), p.byte(0x0D53)), (0, 4))

    def test_horizontal_stop_depends_on_effect_pressure_and_the_retained_fraction(self):
        # Direct launch with stationary arm. Count active projectile visits AFTER initialization.
        for free, fraction, attempts, hold, done, final_fraction in (
            (40, 0, [1, 7, 13, 19, 26], 29, 162, 128),
            (4, 0, [1, 7, 13, 19, 26], 26, 151, 0),
            (1, 0, [1, 7], 7, 85, 128),
            (0, 0, [1], 1, 64, 128),
            (40, 255, [1, 7, 13, 20, 26], 29, 161, 127),
        ):
            p = self.probe(d=0x0D58)
            for a, value in ((0x0D18, 0x0201), (0x0D1D, 4240), (0x0D20, 1424),
                             (0x0D58, 0x0201), (0x0D5D, 4238), (0x0D60, 1424),
                             (0x0D96, 0x0D18), (0x1FAE, 7), (0x1E5D, 4096), (0x1E60, 1280)):
                p.put(a, value, 2)
            for a, value in ((0x0D69, 0x29), (0x0D6E, 0xB5), (0x0D90, 0x29), (0x131C, fraction)):
                p.put(a, value)
            effect_vacancies(p, free)
            p.run(0x3CA8E1)
            p.run(0x00DC59)
            self.assertEqual((p.word(0x7FCDC0), p.word(0x131D), p.byte(0x131C)), (0x1318, 4223, fraction))
            links = []
            for tick in range(1, done + 1):
                p.run(0x00DC59, limit=3000)
                if 0x39B5D8 in p.trace:
                    links.append(tick)
                expected = 0 if tick < hold or tick == done else 2 if tick < hold + 60 else 4
                self.assertEqual((p.byte(0x131B), p.byte(0x7FCD91)), (expected, 2 if tick == done else 0))
            self.assertEqual(links, attempts)
            self.assertEqual((p.word(0x7FCDC0), p.byte(0x134F), p.byte(0x131C)), (0, 255, final_fraction))

    def test_attack_cycles_with_live_links_and_blocked_effect_pool(self):
        entry = load_room(self.image)
        for _ in range(167):
            entry.run(0x00DCC0, limit=8000)
        for y, free, launches, transitions, done in (
            (1415, 40, [(20, 0x1318, 0)], [(1, 6, 0), (202, 0, 0)], 202),
            (1415, 0, [(20, 0x1318, 0)], [(1, 6, 0), (104, 0, 0)], 104),
            (1350, 40, [(34, 0, 0x1318), (136, 0x1358, 0x1318)],
             [(1, 8, 0), (35, 8, 2), (63, 8, 4), (117, 8, 6), (460, 8, 8),
              (514, 8, 10), (583, 8, 12), (616, 0, 0)], 616),
            (1350, 0, [(34, 0, 0x1318)],
             [(1, 8, 0), (35, 8, 2), (36, 8, 10), (39, 8, 12), (72, 0, 0)], 72),
        ):
            # Single actor group. Hold X still and shorten the initial idle timer to one.
            p = deepcopy(entry)
            p.put(0x09E0, y, 2)
            p.put(0x0D51, 1)
            p.put(0x1E89, 0)
            effect_vacancies(p, free)
            new, body, tracks, vertical, horizontal, returns = [], [], [], [], [], []
            arm_poses, cab_poses = [], []
            for tick in range(1, done + 1):
                p.put(0x09CB, tick)
                p.put(0x09CC, tick)
                p.put(0x09D3, 0)
                # Preserve relative order, omit stage objects, player, camera and hardware.
                p.run(0x00DC59, limit=4500)
                if 0x39B59D in p.trace:
                    vertical.append(tick)
                if 0x39B5D8 in p.trace:
                    horizontal.append(tick)
                if 0x39B48C in p.trace or 0x39B54F in p.trace:
                    returns.append((tick, p.byte(0x7FCD91)))
                if 0x39B4EF in p.trace:
                    self.assertEqual((tick, p.byte(0x7FCD91), p.word(0x1320), p.byte(0x1E89)),
                                     (63, 2, 1306, 60))
                if 0x39B511 in p.trace:
                    self.assertEqual((tick, p.byte(0x0D4D), p.byte(0x7FCD91), p.byte(0x1E89)),
                                     (36, 10, 0, 0))
                p.run(0x00DCC0, limit=8000)
                if 0x3CA8E1 in p.trace:
                    new.append((tick, p.word(0x7FCDC0), p.word(0x7FCDC2)))
                mode = (p.byte(0x0D1B), p.byte(0x0D4D))
                if not body or mode != body[-1][1:]:
                    body.append((tick, *mode))
                if not tracks or p.byte(0x0D9B) != tracks[-1][1]:
                    tracks.append((tick, p.byte(0x0D9B), p.word(0x0D9D) - 4096, p.word(0x0D20) - 1280))
                p.run(0x00DB07, limit=9000)
                for changes, address in ((cab_poses, 0x0D2F), (arm_poses, 0x0D6F)):
                    pose = p.byte(address) & 127
                    if not changes or pose != changes[-1][1]:
                        changes.append((tick, pose))
                # $39:B3A9/$B3CC, then $B5D8/$B59D. A missing slot
                # must not manufacture a link or inherit the other axis.
                if free and tick == (23 if y == 1415 else 37):
                    for address, selector, group in (
                            (0x1318, 0x2F, 0 if y == 1415 else 6),
                            (0x1818, 0x35, 2 if y == 1415 else 8)):
                        self.assertEqual(tuple(p.byte(address + i) for i in (10, 14, 17, 18)),
                                         (selector, 0x81, 0x39 if y == 1415 else 0x29, group))
            self.assertEqual((new, body), (launches, transitions))
            expected_arm = [(1, 11)]
            if y == 1415 or free:
                start = 1 if y == 1415 else 117
                back = start + (182 if free else 84)
                expected_arm += [(start + 6, 13), (start + 12, 14), (start + 18, 15), (start + 20, 16),
                                 (back, 15), (back + 5, 14), (back + 11, 13), (back + 17, 11)]
            self.assertEqual(arm_poses, expected_arm)
            expected_cab = [(1, 0)]
            if y == 1350:
                expected_cab += [(5 + i*4, 2+i) for i in range(8)] + [(35, 10)]
                expected_cab += [(done - 33 + i*4, 9-i) for i in range(9)] + [(done, 0)]
            self.assertEqual(cab_poses, expected_cab)
            self.assertEqual(tracks, [(1, 0, 143, 144)] + (
                [(117, 2, 143, 80), (213, 4, 143, 80), (244, 6, 52, 80),
                 (364, 8, 52, 80), (416, 10, 208, 80), (459, 0, 143, 80)]
                if y == 1350 and free else []))
            if y == 1350:
                self.assertEqual(vertical, [36, 40, 46, 53, 59] if free else [36])
                self.assertEqual(horizontal, [138, 144, 150, 156, 163] if free else [])
                self.assertEqual(returns, [(299, 2), (583, 4)] if free else [(39, 4)])
            else:
                self.assertEqual(vertical, [])
                self.assertEqual(horizontal, [22, 28, 34, 40, 47] if free else [22])
                self.assertEqual(returns, [(183 if free else 85, 2)])
            self.assertEqual((p.word(0x7FCDC0), p.word(0x7FCDC2), p.byte(0x0D51)), (0, 0, 1))
            self.assertFalse(any(p.byte(a) for a in range(0x1818, 0x1D18, 32)))

    def test_attack_priority_and_failed_projectile_request(self):
        for dx, dy, step, speed in (
            (1, -55, 10, 0x0280), (0, 0, 6, 0), (-96, -54, 6, 0),
            (-96, 53, 6, 0), (-96, 54, 8, 0), (-96, -55, 8, 0), (-97, 0, 4, 0xFD80),
        ):
            p = self.probe(d=0x0D18)
            for a, value in ((0x0D1D, 4239), (0x0D20, 1424), (0x09DD, 4239 + dx), (0x09E0, 1424 + dy)):
                p.put(a, value, 2)
            p.run(0x3CA780)
            self.assertEqual((p.byte(0x0D1B), p.word(0x0D32), p.byte(0x7FCD91)),
                             (step, speed, int(step == 6)))
        # Marker 1 attempts the launch. A nonzero marker other than 1 then arms the wait.
        p = self.probe(d=0x0D18)
        for slot in range(0x1318, 0x1518, 64):
            p.put(slot, 1)
        p.put(0x0D27, 1)
        p.run(0x3CA2EE)
        self.assertIn(0x3CA937, p.trace)
        self.assertNotIn(0x3CA92F, p.trace)
        p.put(0x0D27, 0x80)
        p.run(0x3CA2EE)
        self.assertEqual((p.byte(0x0D4D), p.word(0x7FCDC2)), (2, 0))
        for _ in range(4):
            p.run(0x3CA2DA)
            self.assertEqual((p.byte(0x0D4D), p.word(0x0D34), p.byte(0x7FCD91)), (2, 0, 0))
        p.put(0x7FCD91, 2)
        p.run(0x3CA2DA)
        self.assertEqual((p.byte(0x0D4D), p.word(0x0D34)), (4, 304))

    def test_defeat_holds_both_live_drills_until_hide_without_collision_passes(self):
        for mode in (0, 2):
            p = self.probe(d=0x0D18)
            for a, value in ((0x0D18, 1), (0x0D19, 4), (0x1FAE, 7), (0x09FF, 16),
                             (0x1F72, 1), (0x0A08, 17), (0x1318, 1), (0x1319, 2), (0x131A, mode)):
                p.put(a, value)
            p.put(0x1356, 0x0D18, 2)
            p.put(0x131D, 75, 2)
            p.put(0x1320, 114, 2)
            for visit in range(1, 95):
                p.d = 0x0D18
                p.put(0x09CC, (visit + 143) & 255)
                p.run(0x3CA5BD, hooks={0x00856D: lambda c: None}, limit=6400)
                self.assertEqual(p.byte(0x0D53), 2)
                p.d = 0x1318
                p.run(0x39B3F1)
                self.assertIn(0x39B40E, p.trace)
                self.assertFalse(set(p.trace) & {0x39B41C, 0x04CB74, 0x04CB31})
                self.assertEqual((p.word(0x131D), p.word(0x1320)), (75, 114))
                self.assertEqual((p.byte(0x1319), p.byte(0x131A)), (2, mode))
            p.d = 0x0D18
            p.put(0x58, 5)
            p.run(0x3CA5BD)
            self.assertEqual(p.byte(0x0D1B), 4)
            p.d = 0x1318
            p.run(0x39B3F1)
            self.assertEqual((p.byte(0x1319), p.byte(0x131A)), (4, 4))

    def test_projectile_recombines_the_cached_attribute_before_testing_the_owner(self):
        p = self.probe(d=0x1318)
        p.put(0x1328, 0x29)
        p.put(0x1329, 0x21)
        p.put(0x1356, 0x0D18, 2)
        p.run(0x39B3F1)
        self.assertEqual((p.byte(0x1329), p.byte(0x1319), p.byte(0x131A)), (0x29, 4, 4))


if __name__ == "__main__":
    unittest.main()

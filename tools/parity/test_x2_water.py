"""X2 USA BG3 water probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_checkpoints import directory, LAYOUTS, word
from native_placements import decode_directory, DIRECTORIES
from native_probe import Probe
import native_resource_streams as streams
import native_stage_jobs as jobs
import native_stage_palettes as palettes


def ports(cpu):
    return [(bus & 0xFFFF, v) for bus, v in cpu.writes
            if 0x2100 <= (bus & 0xFFFF) < 0x4400 and (bus >> 16) == 6]


def surface(cpu):
    return tuple(cpu.word(0x300 + 2 * i) for i in (9, 10, 11, 13))


def launch(cpu, slot, event):
    cpu.put(slot, 1)
    cpu.put(slot + 5, event.x, 2)
    cpu.put(slot + 8, event.y, 2)
    cpu.put(slot + 10, event.selector)
    cpu.put(slot + 11, event.parameter)


def checkpoint(image, stage, index):
    """Run just the directory, water staging decision and palette calls in source order."""
    p = Probe(image, db=6)
    p.put(0x1FAD, stage)
    p.put(0x1FB4, index)
    p.run(0x9D6E, stop={0x9D95})
    selectors = []
    p.run(0x9DCC, stop={0x9DF6}, hooks={0xAFB6: lambda c: selectors.append(c.y), 0x815F: lambda c: None})
    if selectors:
        p.run(0x9E66, stop={0x9E72}, limit=5000)
        p.run(0x9EEE, stop={0x9F11}, hooks={0xAFB6: lambda c: None}, limit=5000)
        p.run(0x9F2A, stop={0x9F2D}, limit=5000)
    return p, selectors


def water_selector(tilemap, tiles, hofs, vofs, x, y):
    """Predict one visible dot in non-interlaced mode 1. Row 0 is PPU scanline 1.

    The first map page occupies VRAM words $0800..0BFF. The second was cleared.
    No tile flips occur in the loaded page. Return the tile word and CGRAM index
    (zero for transparent), leaving CPU buffers in memory.
    """
    u, v = (x + hofs) & 255, (y + 1 + vofs) & 511
    tile = 0 if v >= 256 else tilemap.word(0x7F0000 + 64 * (v >> 3) + 2 * (u >> 3))
    planes = tiles.word(0x7F0000 + 16 * (tile & 1023) + 2 * (v & 7)) >> (7 - (u & 7))
    c = (planes & 1) + 2 * ((planes >> 8) & 1)
    return tile, (tile >> 10 & 7) * 4 + c if c else 0


def opaque_half(main, sub):
    """BGR555 add-half for $2130=$02, $2131=$5F, eligible main pixel and opaque sub."""
    return sum(((((main >> n) & 31) + ((sub >> n) & 31)) // 2) << n for n in (0, 5, 10))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Water(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.events = [events for _, _, events in decode_directory(cls.image, DIRECTORIES["X2"])]
        cls.tilemap, _ = streams.probe("X2", cls.image, 0x22)
        cls.tiles, _ = streams.probe("X2", cls.image, 0x1C)

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_all_six_markers_and_nine_water_checkpoints(self):
        markers = [(s, e.index, e.address, e.parameter) for s, events in enumerate(self.events) for e in events
                   if (e.kind, e.selector) == (1, 0x20)]
        self.assertEqual(len(self.events), 16)
        self.assertEqual(markers, [(3, 1, 0x29DE0D, 0), (3, 9, 0x29DE48, 0), (3, 121, 0x29E18A, 0),
                                   (3, 148, 0x29E253, 0), (10, 4, 0x29F82C, 0), (12, 6, 0x29FD5D, 0)])
        entries = directory(self.image, LAYOUTS["X2"])
        self.assertEqual(len(entries), 63)
        loaded = {}
        for stage, index, *_ in entries:
            p, requests = checkpoint(self.image, stage, index)
            if not requests:
                self.assertNotIn(0x9DE4, p.trace)
                continue
            self.assertEqual((requests, p.byte(0xC1)), ([0x6A, 0x22], 0x13))
            loaded[stage, index] = (p.byte(0x1F18), p.byte(0x1F1A))
            expected = (0x28C2, 0x1840, 0x1840, 0x1840)
            if (stage, index) == (3, 4):
                expected = (0, 0, 0, 0)
            if stage == 12:
                expected = (0x2082, 0x1840, 0x1400, 0x1400)
            self.assertEqual(surface(p), expected, (stage, index))
        self.assertEqual(loaded, {
            (3, 0): (0, 0), (3, 1): (2, 9), (3, 2): (6, 2), (3, 3): (6, 3),
            (3, 4): (12, 6), (3, 5): (13, 0), (10, 0): (2, 0), (10, 1): (6, 1), (12, 4): (4, 0),
        })

    def test_crab_checkpoint_map_before_animation_and_light_writes(self):
        # $00:9E66, $00:9EEE and $00:9F2A load the map, then apply a single
        # selector. Keep the same normalization as the exported map tiles.
        expected = (
            "ebb0b3175b60024ddcdeae7b06503e357eee2f41e2beae167979dbaaaabaf5ef",
            "aba4d02382c863a917909ed3e9fe11f8f8861dc6c2875523b91b7439be850c07",
            "783cf3965cd9f3ea258dc8498acbcf1078e36747e2dfd5a9df475a8b62d8027f",
            "20552fa5cf51aa89ebeba3ed15e7a95dcc00bc7b57e24eff1460d2d16305fa6a",
        )
        for point, digest in enumerate(expected):
            with self.subTest(point=point):
                p, _ = checkpoint(self.image, 3, point)
                colors = [palettes._rgba(p.word(0x300 + i * 2), i) for i in range(128)]
                self.assertEqual(0x1840, p.word(0x31A))
                self.assertEqual(digest, palettes._digest(colors))

    def test_surface_palette_replacement_is_separate_from_marker_admission(self):
        for selector in range(10):
            p = self.probe()
            p.put(0x1FAD, 3)
            p.put(0x1F1A, selector)
            p.run(0x9E66, stop={0x9E72}, limit=5000)
            before = surface(p)
            self.assertEqual(before, (0x28C2, 0x1840, 0x1840, 0x1840))
            request = palettes.resolve(self.image, palettes.GAMES["X2"], 3, selector, 0)
            self.assertEqual([src for src, dest in request.transfers if dest == 0x300],
                             [0x05F68A] if selector == 6 else [])
            p.run(0x9F2A, stop={0x9F2D}, limit=5000)
            self.assertEqual(surface(p), (0,) * 4 if selector == 6 else before)
            self.assertEqual((p.word(0xC1), p.word(0xC9)), (0, 0))

    def test_edge_programs_change_slots_9_to_11_without_displacing_slot_13(self):
        matches = []
        for stage, events in enumerate(self.events):
            for e in events:
                if (e.kind, e.selector) != (1, 0x33):
                    continue
                header = 0x050000 | word(self.image, 0x058000 + 2 * e.parameter)
                offset, size = read(self.image, header, 2)
                if offset <= 26 and offset + 2 * size > 18:
                    self.assertEqual((offset, size), (18, 3))
                    matches.append((stage, e.index, e.parameter, header))
        self.assertEqual(matches, [(3, i, 0x0E, 0x0581CC) for i in (7, 27, 119, 150)] +
                         [(10, i, 0x41, 0x05846D) for i in (3, 64)])
        for stage, index, param, header in matches:
            p, _ = checkpoint(self.image, stage, 0)
            p.put(0x09FF, 16)
            p.put(0x09DD, 3182, 2)
            p.put(0x09E0, 706, 2)
            p.put(0x1F2C, 1)
            p.put(0xA1, 0)
            d = 0x1818
            launch(p, d, self.events[stage][index])
            p.run(0xD008)
            self.assertEqual((p.word(d), p.byte(0xA1)), (0x281, 0))
            period = 14 if stage == 3 else 15
            source = 0x05E1C8 if stage == 3 else 0x05FA62
            phases = []
            for t in range(4 * period + 1):
                p.put(0xA1, 0)
                p.run(0xD02D)  # $81 header remains eligible on the restricted scan.
                if t % period:
                    self.assertEqual((p.byte(0xA1), p.byte(d + 19)), (0, period - t % period))
                    continue
                slot = t // period % 4
                self.assertIn(0x01F1BB, p.trace)
                self.assertIn(0x08C956 if t == 0 else 0x08C92B, p.trace)
                self.assertEqual(p.trace.count(0x08C9A3), 3)
                self.assertEqual((p.word(d + 20), p.byte(d + 19), p.byte(0xA1), p.db),
                                 ((header & 65535) + 2 + slot * 3, period, 1, 6))
                self.assertEqual([a for a, _ in p.writes if 0x050300 <= a < 0x050400],
                                 list(range(0x050312, 0x050318)))
                self.assertEqual(surface(p), tuple(word(self.image, source + slot * 6 + j) for j in (0, 2, 4))
                                 + (0x1840,))
                phases.append(surface(p))
                if t == 0:
                    # Initial load ignores $1F2C. These three independent gates hold the running timer.
                    for paused, hp, x in ((1, 16, 3182), (0, 0x80, 3182), (0, 16, 0x1FFF)):
                        p.put(0x1F2C, paused)
                        p.put(0x09FF, hp)
                        p.put(0x09DD, x, 2)
                        p.run(0xD008)
                        self.assertNotIn(0x08C933, p.trace)
                        self.assertEqual((p.byte(d + 19), surface(p)), (period, phases[0]))
                    p.put(0x09DD, 0x1FFE, 2)
            self.assertEqual(phases[0], phases[4])
            if param == 0x0E:
                self.assertEqual(phases[1][:3], (0x3482, 0x1840, 0x2882))
                self.assertEqual(phases[2][:3], (0x1840, 0x1840, 0x28C2))

    def test_worker_and_transfer_contracts_cover_both_map_pages(self):
        p = self.probe()
        p.run(0x801A, stop={0x8047}, limit=4000)
        p.run(0x8568)
        self.assertEqual(ports(p)[2:], [(0x2109, 0x0A), (0x210B, 0x11), (0x210C, 0)])
        p.run(0x859D)
        p.run(0x86CD, stop={0x815F}, limit=2000)
        p.run(0x7E219D, stop={0x7E2236})
        writes = ports(p)
        self.assertEqual(writes[:6], [(0x2115, 128), (0x4300, 9), (0x4301, 24), (0x4302, 0xDC),
                                      (0x4303, 0x25), (0x4304, 0x7E)])
        self.assertEqual((p.byte(0x7E25DC), writes[-5:]), (0, [(0x2116, 0), (0x2117, 8),
                                                                 (0x4305, 0), (0x4306, 16), (0x420B, 1)]))
        report = jobs.catalogue("X2", self.image)
        for y, listing, index, table, source, target, worker in [
            (0x6A, "06:F9C1", 0x22, 0x06FAAB, 0x1EAF4D, 0x0800, self.tilemap),
            (0x22, "06:F919", 0x1C, 0x06FA8D, 0x1EA035, 0x0000, self.tiles),
        ]:
            self.assertEqual(report["slots"][y // 2], listing)
            self.assertEqual(streams.descriptor("X2", self.image, index), (table, source, worker.x))
            task, jobs_sent = jobs.probe(self.image, report, y, deferred=False)
            self.assertEqual((len(jobs_sent), task.word(0x501), task.word(0x503), task.word(0x505),
                              task.byte(0x507)), (1, target, worker.x, 0, 0x7F))
        self.assertEqual((self.tilemap.x, self.tiles.x), (2048, 96))
        for i in range(1024):
            self.assertEqual(self.tilemap.word(0x7F0000 + 2 * i), 0x2802 + i % 4 if i < 32 else 0x2C01)
        for y in range(8):
            self.assertEqual((self.tiles.word(0x7F0000 + 2 * y), self.tiles.word(0x7F0010 + 2 * y)), (0, 255))
            for tile in range(2, 6):
                planes = self.tiles.word(0x7F0000 + 16 * tile + 2 * y)
                self.assertEqual((planes | planes >> 8) & 255, 255)

    def marker(self, stage=3, index=0, camera=(0, 0), *, nmi=False):
        p = self.probe()
        if nmi:
            p.run(0x801A, stop={0x8047}, limit=4000)
        p.run(0x8568)
        p.run(0x859D)
        p.put(0x1FAD, stage)
        p.put(0x1FB4, index)
        p.put(0x1E5D, camera[0], 2)
        p.put(0x1E60, camera[1], 2)
        p.run(0x9D6E, stop={0x9D95})
        p.run(0x9DCC, stop={0x9DF6}, hooks={0xAFB6: lambda c: None, 0x815F: lambda c: None})
        self.assertEqual((p.word(0xC1), p.word(0xC9)), (0x13, 0))
        launch(p, 0x1818, self.events[stage][{3: 1, 10: 4, 12: 6}[stage]])
        return p

    def test_dynamic_reference_bands_latch_at_player_y_less_than_1024(self):
        for stage, cp, initial in [(3, 0, 626), (3, 2, 626), (3, 3, 1504), (12, 4, 626)]:
            p = self.marker(stage, cp)
            p.put(0x9E0, 1023, 2)
            p.run(0xD008, limit=2000)
            self.assertEqual((p.byte(0x1819), p.word(0x182C)), (2, initial))
            self.assertEqual([pc for pc in p.trace if pc in (0xD01C, 0xF777, 0x02E389, 0x02E413)],
                             [0xD01C, 0xF777, 0x02E389, 0x02E413])
            p.put(0x9E0, 1024, 2)
            for x, h, n in [(0, 626, 1), (383, 626, 1), (384, 882, 2), (1567, 882, 2),
                            (1568, 1426, 3), (2527, 1426, 3), (2528, 706, 3), (4096, 706, 3)]:
                p.put(0x9DD, x, 2)
                p.run(0xD008)
                self.assertEqual((p.word(0x182C), p.trace.count(0x02E42A)), (h, n))
            p.put(0x9E0, 1023, 2)
            p.put(0x9DD, 100, 2)
            for shared, expected in [(0, 706), (4320, 4320), (1, 1), (0, 1)]:
                p.put(0x1F40, shared, 2)
                p.run(0xD008)
                self.assertEqual((p.word(0x182C), 0x02E41B in p.trace), (expected, not shared))

    def test_duplicate_release_and_dialogue_gate_distinguish_fixed_height(self):
        p = self.marker()
        launch(p, 0x1838, self.events[3][9])
        p.put(0x1824, 0x4900, 2)
        p.put(0x7E4900, 1)
        p.run(0xD008, limit=2500)
        self.assertEqual((p.word(0x1818), p.byte(0x7E4900), p.word(0x1838)), (0, 0, 0x201))
        self.assertEqual((p.trace.count(0x02E394), p.trace.count(0x02E3A5)), (2, 1))
        for stage in (3, 10):
            p = self.marker(stage, camera=(300, 620))
            p.put(0x1F40, 650, 2)
            p.run(0xD008, limit=2000)
            self.assertEqual((p.word(0xC1), p.word(0xC9)), (0x1317, 0x5F02))
            if stage == 10:
                self.assertEqual((p.byte(0x1819), p.word(0x182C), p.word(0xBD), p.word(0xBF)), (4, 738, 0, 0))
                p.run(0xD008)
            h = 650 if stage == 3 else 738
            self.assertEqual((p.word(0xBD), p.word(0xBF)), (300, (620 - h) & 0xFFFF))
            # Execute text startup and release stores with their normal byte index width.
            p.d = 0
            p.run(0xEA26, stop={0xEA2B})
            self.assertEqual(p.byte(0x60), 0x30)
            p.put(0x1F40, 666, 2)
            p.put(0x1E5D, 350, 2)
            p.run(0xD008)
            self.assertEqual((p.word(0xBD), p.word(0xBF)), (300, (620 - h) & 0xFFFF))
            self.assertEqual((p.word(0x1818), p.word(0x182C)), (0x201, 666) if stage == 3 else (0, 738))
            p.d = 0
            p.run(0xE843, stop={0xE846})
            p.run(0xD008)
            self.assertEqual((p.word(0xBD), p.word(0xBF)), (350, 0xFFD2) if stage == 3 else (300, 0xFF8A))
            self.assertEqual((p.word(0xC1), p.word(0xC9)), (0x1317, 0x5F02))

    def test_nmi_and_first_nontransparent_scanline_including_equality_snap(self):
        p = self.marker(camera=(0x123, 0), nmi=True)
        for distance in (257, 256, 255, 225, 224, 223, 150, 112, 8, 1, 0, -1, -200):
            p.put(0x1E60, 626 - distance, 2)
            p.run(0xD008, limit=2000)
            vofs = 8 if distance <= 0 else -min(distance, 256)
            self.assertEqual((p.word(0xBD), p.word(0xBF)), (0x123, vofs & 0xFFFF))
            p.d = 0
            p.run(0x7E2043, stop={0x7E2158})
            writes = ports(p)
            writes = writes[writes.index((0x2111, 0x23)):-1]
            self.assertEqual(writes[:7], [(0x2111, 0x23), (0x2111, 1), (0x2112, vofs & 255),
                                          (0x2112, vofs >> 8 & 255), (0x2105, 9), (0x2130, 2), (0x2131, 0x5F)])
            self.assertEqual(writes[-2:], [(0x2109, 10), (0x210C, 0)])
            p.run(0x7E2334)
            self.assertEqual(ports(p), [(0x212C, 0x17), (0x212D, 0x13)])
            # Verify the visible edge from the actual map and bitplanes. No HDMA or window clipping here.
            for x in (0, 88, 255):
                samples = [water_selector(self.tilemap, self.tiles, p.word(0xBD), p.word(0xBF), x, y)
                           for y in range(224)]
                first = min(max(0, distance - 1), 224)
                self.assertEqual(samples[:first], [(0, 0)] * first)
                for tile, slot in samples[first:]:
                    self.assertTrue(tile & 0x2000)
                    self.assertIn(slot, (9, 10, 11, 13))
                edge = min(8, 224 - first) if distance > 0 else 0
                self.assertTrue(all(slot in (9, 10, 11) for _, slot in samples[first:first + edge]))
                self.assertEqual(samples[first + edge:], [(0x2C01, 13)] * (224 - first - edge))

    def test_high_priority_bg3_over_opaque_objects_and_hud_color_examples(self):
        p, _ = checkpoint(self.image, 3, 0)
        launch(p, 0x1818, self.events[3][1])
        p.put(0x1E60, 530, 2)
        p.run(0xD008, limit=2000)
        self.assertEqual((p.byte(0xCF), p.word(0xC1), p.word(0xC9)), (9, 0x1317, 0x5F02))
        p.d = 0
        p.run(0x801A, stop={0x8047}, limit=4000)
        self.assertNotEqual(p.byte(0xA1), 0)
        p.run(0x7E2043, stop={0x7E2158})
        writes = ports(p)
        i = writes.index((0x2121, 0))
        self.assertEqual(writes[i:i + 7], [(0x2121, 0), (0x4301, 0x22), (0x4302, 0), (0x4303, 3),
                                          (0x4305, 0), (0x4306, 2), (0x420B, 1)])
        self.assertEqual((p.byte(0xA1), p.byte(0xA2)), (0, 0))
        h = self.probe(ix=16)
        h.put(0x9FF, 16)
        h.put(0x1FD1, 16)
        h.run(0xD4A7)
        attrs = [v for a, v in h.writes if 0x066000 <= a <= 0x06601F and a % 4 == 3]
        self.assertEqual(attrs, [0x34] * 8)  # HP bar OBJ priority 3, palette 2.
        self.assertEqual(p.word(0x300 + 2 * 0xA1), 0x7FFF)
        self.assertEqual(p.word(0x300 + 2 * 0xA2), 0x3B9F)
        # Use color fixtures from CGRAM staging. No assertion that these OBJ texels occur at these dots.
        for x, y, expected, base, white, hud in [
            (0, 95, (0x2802, 10), 0x1840, 0x4A0F, 0x29EF),
            (21, 96, (0x2804, 9), 0x28C2, 0x5250, 0x3230),
            (3, 96, (0x2802, 11), 0x1840, 0x4A0F, 0x29EF),
            (8, 103, (0x2C01, 13), 0x1840, 0x4A0F, 0x29EF),
        ]:
            tile, c = water_selector(self.tilemap, self.tiles, p.word(0xBD), p.word(0xBF), x, y)
            self.assertEqual((tile, c), expected)
            main = p.word(0x300 + 2 * c)
            self.assertEqual(main, base)
            self.assertEqual(opaque_half(main, p.word(0x300 + 2 * 0xA1)), white)
            self.assertEqual(opaque_half(main, p.word(0x300 + 2 * 0xA2)), hud)

    def test_searchlight_changes_are_not_undone_by_another_marker_tick(self):
        p = self.marker(nmi=True)
        p.run(0xD008, limit=2000)
        for parity in (0, 1):
            p.put(0x09CC, parity)
            p.run(0x0396CC)
            p.run(0xD008)
            p.d = 0
            p.run(0x7E2043, stop={0x7E2158})
            writes = ports(p)
            i = writes.index((0x2130, 0x82))
            self.assertEqual(writes[i:i + 5], [(0x2130, 0x82), (0x2131, 0x7F), (0x2123, 0), (0x2124, 2),
                                              (0x2125, 0 if parity else 0x22)])
            p.run(0x03963F)
            self.assertEqual(ports(p)[-2:], [(0x212E, 0x17), (0x212F, 0x13)])
            p.run(0xD008)
            self.assertEqual((p.byte(0xC6), p.byte(0xC8), p.word(0xC9)), (0, 0, 0x7F02))

    def threshold(self, x=3103, camera_y=1280):
        p = self.probe(0x1D18)
        launch(p, p.d, self.events[3][117])
        p.put(0x1FAD, 3)
        p.put(0x1E5D, 2976, 2)
        p.put(0x1E60, camera_y, 2)
        p.put(0x1E70, 5000, 2)
        p.put(0x09DD, x, 2)
        p.put(0x09FF, 16)
        p.run(0x2AF533)
        return p

    def test_stage_three_record_117_holds_camera_for_224_admitted_increments(self):
        for x in (3104, 3105):
            self.assertEqual(self.threshold(x).word(0x1D18), 0)
        for dy, live in ((-65, False), (-64, True), (287, True), (288, False), (584, False)):
            p = self.threshold(camera_y=1384 - dy)
            self.assertEqual((p.word(p.d), p.word(0x1F40)), (0x201 if live else 0, 0))
        for interrupt in (False, True):
            p = self.threshold()
            p.put(0x09DD, 3104, 2)
            p.run(0x2AF533)
            self.assertEqual((p.byte(p.d + 2), p.word(0x1F40)), (0, 0))
            p.put(0x09DD, 3105, 2)
            p.run(0x2AF533)
            self.assertEqual((p.byte(p.d + 2), p.word(0x1F40), p.word(p.d + 0x27)), (2, 1280, 1504))
            self.assertEqual((p.word(0x1E6E), p.word(0x1E70), p.byte(0x0A7B)), (2976, 2976, 0x9E))
            if interrupt:
                p.put(0x1E60, 1096, 2)
                p.run(0x2AF533)
                self.assertEqual((p.word(p.d), p.word(0x1F40), p.word(0x1E70), p.byte(0x0A7B)),
                                 (0, 1280, 2976, 0x9E))
                continue
            for visit in range(1, 225):
                p.run(0x2AF533)
                self.assertEqual((p.word(0x1F40), p.word(0x1E6E)), (1280 + visit, 2976))
                self.assertEqual((p.byte(p.d + 1), p.word(0x1E70), p.byte(0x0A7B)),
                                 (2, 2976, 0x9E) if visit < 224 else (4, 5000, 0x80))
            p.run(0x2AF533)
            self.assertEqual((p.word(p.d), p.word(0x1F40)), (0, 1504))

    def test_stage_three_record_126_high_byte_handoff_can_be_delayed(self):
        for delay in (0, 1, 19):
            p = self.probe(0x1818)
            launch(p, p.d, self.events[3][126])
            p.put(0x1FAD, 3)
            p.put(0x1E5D, 3072, 2)
            p.put(0x1E60, 610, 2)
            p.put(0x1F5B, 1)
            p.put(0x1FD6, 3)
            p.put(0x09DD, 3182, 2)
            for y, flags in ((688, 0), (687, 16), (687, 0)):
                p.put(0x09E0, y, 2)
                p.put(0x0A7D, flags)
                p.run(0x29D30E, limit=20000)
                self.assertEqual((p.byte(p.d + 1), p.word(0x1F40)), (0, 0) if y >= 688 or flags else (2, 688))
            self.assertEqual((p.word(0x1E70), p.word(0x1E7E)), (3072, 512))
            p.put(0x1E68, 3072, 2)
            p.put(0x1E6C, 512 if not delay else 511, 2)
            for visit in range(1, 49 + delay):
                done = visit == 48 + delay
                if done:
                    p.put(0x1E6C, 512, 2)
                p.run(0x29D30E)
                h = 688 + visit
                self.assertEqual((p.byte(p.d + 1), p.word(0x1F40)),
                                 (4, 0x1000 | (h & 255)) if done else (2, h))
            self.assertEqual([v for bus, v in p.writes if bus == 0x061F41], [2, 16])

    def test_seed_retained_above_band_while_standing_at_its_height(self):
        p = self.marker(camera=(272, 754))
        p.put(0x1818, 0)
        launch(p, 0x1838, self.events[3][9])
        p.put(0x09DD, 397, 2)
        for y, h, vofs in ((882, 626, 8), (1024, 882, -128), (882, 882, -128)):
            p.put(0x09E0, y, 2)
            p.run(0xD008, limit=2000)
            self.assertEqual((p.word(0x184C), p.word(0xBF)), (h, vofs & 0xFFFF))

    def test_bubble_controller_and_marker_are_ordered_by_slot(self):
        for writer, reader in ((0x1818, 0x1838), (0x1838, 0x1818)):
            p = self.marker(camera=(0, 1024))
            p.put(writer, 1)
            p.put(writer + 10, 0x041C, 2)
            launch(p, reader, self.events[3][1])
            for visit in range(4):
                p.run(0xD008, limit=2200)
                self.assertEqual(p.trace.index(0x04D924) < p.trace.index(0x02E389), writer < reader)
                available = visit - int(reader < writer)
                self.assertEqual(p.word(0x1F40), 1264 - visit if visit else 0)
                self.assertEqual(p.word(reader + 0x14), 1264 - available if available > 0 else 626)
                self.assertEqual(p.word(0xBF), (available - 240) & 0xFFFF if available > 0 else 8)

    def crab(self, shared=0):
        p = self.probe(0x1818)
        p.put(p.d, 1)
        p.put(p.d + 10, 0x041C, 2)
        p.put(0x1E60, 1024, 2)
        p.put(0x1F40, shared, 2)
        p.run(0x04D924)
        self.assertEqual((p.byte(p.d + 1), p.word(p.d + 8), p.word(0x1F40)), (4, 1264, shared))
        return p

    def test_bubble_compare_uses_shared_low_byte_before_first_local_publication(self):
        for shared in (0, 1135, 1136, 1137, 1392):
            p = self.crab(shared)
            p.run(0x04D924)
            if shared in (1136, 1392):
                self.assertEqual((p.byte(p.d + 1), p.word(p.d + 8), p.word(0x1F40)), (2, 1264, shared))
                self.assertNotIn(0x04DA2D, p.trace)
            else:
                self.assertEqual((p.byte(p.d + 1), p.word(p.d + 8), p.word(0x1F40)), (4, 1263, 1263))
                self.assertIn(0x04DA2D, p.trace)

    def test_bubble_all_sixteen_targets_and_fractional_holds(self):
        p = self.crab()
        events = []
        for visit in range(1, 4180):
            p.run(0x04D924)
            if 0x04DA04 in p.trace:
                self.assertEqual((p.byte(p.d + 1), p.byte(p.d + 30)), (2, len(events) + 1))
                events.append((visit, p.word(p.d + 26), p.word(0x1F40) - 1024, p.byte(p.d + 7)))
            if 0x04DA2D in p.trace:
                self.assertEqual(p.word(0x1F40), p.word(p.d + 8))
        self.assertEqual(events, [
            (129, 180, 112, 0), (438, 150, 144, 0), (637, 130, 48, 0), (800, 80, 80, 0),
            (942, 90, 64, 192), (1049, 120, 96, 192), (1234, 180, 80, 192), (1463, 120, 128, 192),
            (1904, 220, 48, 192), (2137, 50, 72, 192), (2345, 300, 112, 0), (2670, 100, 88, 0),
            (2931, 480, 128, 0), (3444, 120, 64, 0), (3626, 200, 48, 192), (3939, 240, 160, 192),
        ])
        self.assertEqual((p.byte(p.d + 1), p.byte(p.d + 30), p.word(p.d + 28)), (4, 16, 0x100))

    def test_bubble_signed_stop_waits_for_motion_and_preserves_the_last_line(self):
        for signal in (1, 0x7F, 0x80, 0xFF):
            p = self.crab(1136)
            p.run(0x04D924)
            p.put(0x7FCD91, signal)
            for _ in range(180):
                p.run(0x04D924)
                self.assertNotIn(0x04D9DA, p.trace)
            self.assertEqual((p.byte(p.d + 1), p.word(0x1F40)), (4, 1136))
            p.run(0x04D924)
            self.assertEqual((p.byte(p.d), p.word(0x1F40)), (0, 1136) if signal & 128 else (1, 1264))


if __name__ == "__main__":
    unittest.main()

"""X3 USA bank $08 and its cross-bank actor and projectile calls.

The slot and camera inputs are synthetic. The Snow Rider stage probe also loads
two original foreground variants in memory. No media is rendered.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_layouts as layouts
import native_placements as placements
from native_probe import C, N, V, Z, Probe


def place_rider(p, x, y, target):
    p.put(0x0D18, 1)
    p.put(0x0D22, 0x23)
    p.put(0x0D1D, x, 2)
    p.put(0x0D20, y, 2)
    p.put(0x09DD, target, 2)
    p.put(0x09E0, y, 2)
    p.run(0x00DCC0)


def rider_fixture(image, target, x, y, material):
    p = Probe(image, db=6)
    p.put(0x09C2, 0x7F6000, 3)
    p.put(0x7E2800 + 2 * y + x // 8, 2, 2)
    p.put(0x7F6002, material)
    place_rider(p, 100, 100, target)
    return p


def snow_rider_upper_steps(image):
    """Return X and Y in subpixels, state and wait byte for the managed upper-cell example."""
    p = rider_fixture(image, 100, 112, 96, 1)
    result = []
    for _ in range(4):
        p.run(0x00DCC0)
        x = p.word(0x0D1D) * 256 + p.byte(0x0D1C)
        y = p.word(0x0D20) * 256 + p.byte(0x0D1F)
        result.append((x, y, p.byte(0x0D1A), p.byte(0x0D4D)))
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3Banks08To3FTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, **kw):
        return Probe(self.image, db=6, **kw)

    @staticmethod
    def fill(p, start, end, stride):
        for slot in range(start, end, stride):
            p.put(slot + 1, 1)

    def test_doppler_emission_depends_on_retained_phase_even_at_completion(self):
        for phase in (0, 1, 2, 3, 255):
            for full in (False, True):
                p = self.probe(d=0x0D18)
                p.put(p.d + 57, phase)
                p.put(p.d + 58, 2)
                p.put(p.d + 59, 60)
                p.put(0x1F57, 3)
                p.put(0x09D6, 0x1273, 2)
                if full:
                    self.fill(p, 0x1818, 0x1D18, 32)
                requests = 0
                for visit in range(1, 62):
                    p.run(0x13DAA6, stop=(0x13DACC, 0x00B1DC))
                    self.assertEqual(p.byte(p.d + 59), max(0, 60 - visit))
                    self.assertEqual(p.pc, 0x13DACC if visit <= 60 else 0x00B1DC)
                    due = (phase + visit) % 4 == 0
                    self.assertEqual(p.trace.count(0x04BE35), 2 * due)
                    self.assertEqual(0x02DF8A in p.trace, due)
                    self.assertEqual((p.byte(p.d + 57), p.m, p.ix, p.db), ((phase + visit) % 4, 8, 8, 6))
                    requests += due
                self.assertEqual((p.byte(p.d + 58), p.byte(0x1F18)), (4, 17))
                self.assertEqual(requests, 16 if phase % 4 == 3 else 15)
                self.assertEqual(p.word(0x09D6), 0xDD95 if requests == 16 else 0x186F)
                self.assertEqual(sum(p.byte(a) for a in range(0x1818, 0x1D18, 32)), 0 if full else requests)

    def test_doppler_parity_sign_then_facing_reflection_and_slot_fractions(self):
        for seed in range(32):
            for mirrored in (False, True):
                p = self.probe(d=0x0D18, p=C | V)
                p.put(p.d + 57, 3)
                p.put(p.d + 17, 64 if mirrored else 0)
                p.put(p.d + 5, 3, 2)
                p.put(p.d + 8, 65530, 2)
                p.put(0x09D6, seed, 2)
                p.put(0x181C, 73)
                p.put(0x181F, 89)
                p.run(0x08972A)
                # These small seeds repeat in both draws.
                delta = -seed if seed & 1 else seed
                self.assertEqual((p.word(0x181D), p.word(0x1820)),
                                 ((3 + (-delta if mirrored else delta)) & 65535, (65530 + delta) & 65535))
                self.assertEqual((p.byte(0x181C), p.byte(0x181F)), (73, 89))
                self.assertEqual([p.word(0x1818 + i) for i in (0, 2, 20, 26, 28)],
                                 [0x101, 16, 0xA98E, 0, 192])
                self.assertEqual((p.d, p.db, p.m, p.ix), (0x0D18, 6, 8, 8))
        p = self.probe(d=0x0D18, p=C | N | Z | V)
        p.run(0x08972A)
        self.assertEqual((p.byte(p.d + 57), p.a, p.p & (C | N | Z | V)), (1, 1, C | V))
        p.put(p.d + 57, 3)
        p.put(0x09D6, 0x1273, 2)
        p.run(0x08972A)
        self.assertEqual((p.word(0x181D), p.word(0x1820)), (10, 16))

    def hornet_bee(self, right, alert):
        p = self.probe(d=0x1318)
        p.put(p.d, 1)
        p.put(p.d + 10, 0x21)
        p.put(p.d + 11, 0x80)
        p.put(p.d + 55, 2)
        p.put(p.d + 56, 0x0D18, 2)
        p.put(p.d + 17, 64 if right else 0)
        p.put(p.d + 22, 0x53)
        p.put(0x0D1D, 8100, 2)
        p.put(0x0D20, 2150, 2)
        p.put(0x0D57, alert)
        p.put(0x1F54, 2)
        p.put(0x1E5D, 8000, 2)
        p.put(0x1E60, 2100, 2)
        return p

    def test_bee_orbit_covers_all_phases_preserves_fractions_and_moves_with_owner(self):
        for right in (False, True):
            p = self.hornet_bee(right, 0)
            p.put(p.d + 4, 76)
            p.put(p.d + 7, 171)
            p.put(0x0D1C, 192)
            p.put(0x0D1F, 64)
            x_offsets, y_offsets = {}, {}
            for tick in range(129):
                p.put(0x0D1D, 8100 + tick, 2)
                p.put(0x0D20, 2150 - tick, 2)
                p.run(0x08A0D7)
                self.assertEqual(p.trace.count(0x08A55F), 1)
                index = (tick + (80 if right else 48)) & 127
                x_offsets[index] = p.word(p.d + 5) - 8100 - tick
                y_offsets[index] = p.word(p.d + 8) - 2150 + tick
                next_x = (index + 1) & 127
                self.assertEqual((p.byte(p.d + 58), p.byte(p.d + 59)), (next_x, (next_x + 32) & 127))
                self.assertEqual(bool(p.byte(p.d + 17) & 64), 32 <= next_x < 96)
                self.assertEqual((p.byte(p.d + 4), p.byte(p.d + 7)), (76, 171))
            for i in range(128):
                self.assertEqual(x_offsets[i], x_offsets[(66 - i) & 127])
                self.assertEqual(y_offsets[i], x_offsets[(i + 32) & 127])
                self.assertEqual(x_offsets[i] & 255, p.byte(0x06EE9D + i))
            self.assertEqual([x_offsets[i] for i in (0, 33, 64, 97)], [-2, -34, -5, 27])

    def test_bee_real_marker_delays_release_then_only_lock_decrements_homing_delay(self):
        for right, dx, dy, heading, vx, vy in [(False, -20, 22, 11, 409, 307), (True, 22, 13, 3, 307, -409)]:
            for alert in (64, 128, 192):
                p = self.hornet_bee(right, alert)
                initial = (17, 19) if right else (-26, 17)
                for tick, phase in enumerate((0, 0, 0, 0, 2, 4)):
                    p.run(0x08A0D7)
                    self.assertEqual((p.byte(p.d + 1), p.byte(p.d + 2)), (2, phase))
                    self.assertEqual(0x08A3EA in p.trace, tick == 5)
                    if tick == 0:
                        self.assertEqual((p.word(p.d + 5) - 8100, p.word(p.d + 8) - 2150), initial)
                self.assertEqual((p.word(p.d + 5), p.word(p.d + 8), p.byte(p.d + 53)),
                                 (8100 + dx, 2150 + dy, heading))
                self.assertEqual((p.word(p.d + 26), p.word(p.d + 28)), (vx, -vy & 65535))
                self.assertEqual((p.word(p.d + 60), p.byte(p.d + 52)), (300, 20))
                for i in range(1, 21):
                    p.run(0x08A0D7)
                    timer = 20 if alert == 64 else (20 - i if i < 20 else 4)
                    self.assertEqual((p.byte(p.d + 52), p.word(p.d + 60)), (timer, 300))
                self.assertEqual(p.byte(p.d + 2), 4 if alert == 64 else 6)

    def test_hornet_failed_tracker_four_bees_and_zero_capacity_wait(self):
        # Force a single missed tracker, then release all eight dummy slots.
        # Only the real projectile and enemy sweeps run. No tracker status
        # or bee returns are supplied until the explicit final notification.
        owner = 0x0D18
        p = self.probe(d=owner, a=4)
        for off, value in [(0, 1), (1, 2), (2, 8), (10, 0x53), (22, 0x52), (39, 17), (57, 1)]:
            p.put(owner + off, value)
        p.put(owner + 5, 8100, 2)
        p.put(owner + 8, 2150, 2)
        p.run(0x04B967)
        self.fill(p, 0x1318, 0x1518, 64)
        spawns, held = [], []
        for tick in range(200):
            p.put(0x09CC, tick)
            if tick == 1:
                for slot in range(0x1318, 0x1518, 64):
                    p.put(slot + 1, 0)
            if tick:
                p.run(0x00DC59, limit=4500)
            p.run(0x00DCC0, limit=4500)
            if not tick:
                self.assertIn(0x39A217, p.trace)
                self.assertNotIn(0x39A219, p.trace)
            if 0x39A1A1 in p.trace:
                spawns.append(tick)
            if 0x39A09F in p.trace and 0x39A0A1 not in p.trace:
                held.append(tick)
            self.assertEqual(p.byte(owner + 63), 0)
        self.assertEqual(spawns, [66, 93, 120, 147])
        self.assertEqual(held, list(range(174, 200)))
        self.assertEqual((p.byte(owner + 3), p.byte(owner + 59), p.byte(0x1F56)), (8, 0, 8))
        for i in range(4):
            slot = 0x1318 + i * 64
            self.assertEqual((p.word(slot + 1), p.byte(slot + 10), p.byte(slot + 55), p.word(slot + 56)),
                             (0x0202, 0x21, 2, owner))
        p.put(owner + 63, 64)
        p.run(0x00DCC0)
        self.assertEqual((p.byte(owner + 3), p.byte(0x1F56)), (12, 12))


    def test_bee_all_release_headings_and_raw_phase_desynchronization(self):
        p = self.hornet_bee(False, 128)
        headings = set()
        for index in range(128):
            p.put(p.d + 58, index)
            p.put(p.d + 59, (index + 32) & 127)
            p.put(p.d + 17, 0xA9)
            p.run(0x08A3EA)
            heading = -(((index + 33) & 127) >> 2) & 31
            headings.add(heading)
            self.assertEqual(p.byte(p.d + 53), heading)
            self.assertEqual((p.word(p.d + 26), p.word(p.d + 28)),
                             (p.word(0x06E18E + 4 * heading), p.word(0x06E190 + 4 * heading)))
            self.assertEqual(p.byte(p.d + 17), 0xE9 if 31 <= index <= 94 else 0xA9)
        self.assertEqual(headings, set(range(32)))
        p.put(p.d + 58, 127)
        p.put(p.d + 59, 33)
        p.put(0x0D1D, 0, 2)
        p.put(0x0D20, 0, 2)
        p.run(0x08A55F)
        self.assertEqual((p.word(p.d + 5), p.word(p.d + 8)), (0, 65502))
        self.assertEqual((p.byte(p.d + 58), p.byte(p.d + 59), p.m, p.ix), (0, 34, 8, 8))
        self.assertFalse(p.p & (C | V))


    def test_snow_rider_mounted_upper_hit_blocks_lower_probe_and_129_wait_visits(self):
        self.assertEqual(snow_rider_upper_steps(self.image),
                         [(26240, 25600, 2, count) for count in (128, 127, 126, 125)])
        # The four managed regression vectors use the same integer start,
        # player X and one foreground cell. Include two extra mask cases.
        cases = [(100, 112, 96, 1), (150, 112, 112, 2), (50, 64, 96, 3),
                 (50, 64, 112, 1), (150, 112, 112, 4), (150, 112, 96, 0x81)]
        for target, x, y, material in cases:
            p = rider_fixture(self.image, target, x, y, material)
            direction = 1 if target >= 100 else -1
            upper = y == 96 and bool(material & 3)
            stopped = upper or not (material & 3)
            p.run(0x00DCC0)
            self.assertEqual(p.trace.count(0x04BE4F), 1 if upper else 2)
            self.assertEqual((p.byte(0x0D1A), p.byte(0x0D4D)), (2, 128) if stopped else (0, 0))
            p.run(0x00DCC0)
            x256 = (100 << 8) + direction * 640 * (1 if stopped else 2)
            self.assertEqual((p.word(0x0D1D), p.byte(0x0D1C)), (x256 >> 8, x256 & 255))
            if target != 100:
                continue
            for remaining in range(126, -1, -1):
                p.run(0x00DCC0)
                self.assertEqual((p.byte(0x0D1A), p.byte(0x0D4D), p.byte(0x0D4E)), (2, remaining, 15))
            p.run(0x00DCC0)
            self.assertEqual((p.byte(0x0D1A), p.word(0x0D32), p.byte(0x0D56)), (4, 0, 14))

    def test_snow_rider_marker_91_stops_on_move_45_with_both_loaded_foregrounds(self):
        spec = layouts.GAMES["X3"]
        rows = layouts.pointer_rows(self.image, spec)
        events = placements.decode_directory(self.image, placements.DIRECTORIES["X3"])
        marker = events[2][2][91]
        self.assertEqual((marker.kind, marker.selector, marker.parameter, marker.x, marker.y), (3, 35, 0, 5168, 910))
        for index in (2, 14):
            row = rows[index]
            layer = layouts.read_layer(layouts.Footprint(self.image), spec, row, False, descriptors=False)
            p = layouts.run_layer(self.image, spec, layer, False)
            p.put(0x09C2, row[4], 3)
            p.put(0x1E5D, 4992, 2)
            p.put(0x1E60, 800, 2)
            place_rider(p, marker.x, marker.y, 4992)
            self.assertEqual(p.word(0x0D32), 0xFD80)
            for move in range(1, 46):
                p.run(0x00DCC0)
                self.assertEqual(p.trace.count(0x04BE4F), 2 if move < 45 else 1)
                self.assertEqual(p.byte(0x0D1A), 0 if move < 45 else 2)
                if move == 44:
                    self.assertEqual((p.word(0), p.word(2)), (5026, 928))
            self.assertEqual((p.word(0), p.word(2)), (5023, 920))
            self.assertEqual((p.word(0x0D1D), p.byte(0x0D1C), p.byte(0x0D4D)), (5055, 128, 128))
            scene = p.byte(0x7EE800 + 32 * (920 // 256) + 5023 // 256)
            self.assertEqual(scene, 29)
            for x, y, block, map_id, material in [(5026, 920, 685, 522, 0), (5026, 928, 103, 38, 0xBB),
                                                   (5023, 920, 684, 174, 0x3B)]:
                cell = (y & 255) // 16 * 16 + (x & 255) // 16
                self.assertEqual(layer.scenes[scene][(y & 255) // 32 * 8 + (x & 255) // 32], block)
                self.assertEqual(p.word(0x7E2800 + scene * 512 + cell * 2), map_id)
                self.assertEqual(p.byte(row[4] + map_id), material)

    def captured_pellet(self):
        p = self.probe(d=0x1318)
        p.put(p.d, 1)
        p.put(p.d + 1, 2)
        p.put(p.d + 4, 37)
        p.put(p.d + 7, 183)
        p.put(p.d + 10, 1)
        p.put(p.d + 22, 0x21)
        p.put(p.d + 60, 0x0D18, 2)
        p.put(0x09FF, 16)
        p.put(0x09DD, 128, 2)
        p.put(0x09E0, 128, 2)
        p.run(0x08BD5B)
        self.assertEqual((p.byte(0x0A7B), p.byte(0x0D53), p.word(p.d + 20)), (0x9E, 1, 0x91AE))
        p.put(0x09DA, 30)
        return p

    def test_snow_rider_capture_stops_script_but_continues_input_and_attachment(self):
        for alternate in (0, 1):
            for presses in (7, 8):
                p = self.captured_pellet()
                p.put(0x0A8E, alternate)
                for tick in range(1, 31):
                    p.put(0x09DD, 128 + tick, 2)
                    p.put(0x00AC, 0x8001 if tick <= 7 else int(tick == 30 and presses == 8), 2)
                    p.run(0x08BCFD)
                    self.assertEqual((p.word(p.d + 5), p.word(p.d + 8)), (128 + tick, 127 + 8 * alternate))
                    self.assertEqual((p.byte(p.d + 4), p.byte(p.d + 7)), (37, 183))
                    frame = 3 if tick < 2 else 4 if tick < 5 else 5 if tick < 9 else 6
                    self.assertEqual((p.byte(p.d + 23), p.byte(p.d + 52)), (128 + frame, int(tick >= 9)))
                    self.assertEqual(p.trace.count(0x04B94A), int(tick <= 9))
                    self.assertLess(p.trace.index(0x08BDF5), p.trace.index(0x08BE57))
                self.assertEqual((p.byte(p.d + 19), p.word(p.d + 20), p.byte(p.d + 15)), (5, 0x91B7, 128))
                if presses == 7:
                    self.assertEqual((p.byte(p.d + 2), p.byte(p.d + 56), p.byte(p.d + 58)), (2, 0, 30))
                    self.assertEqual(p.byte(0x0D53), 1)
                    continue
                self.assertEqual((p.byte(p.d + 2), p.byte(0x0A7B), p.byte(0x0D53)), (4, 128, 0))
                p.run(0x08BCFD)
                self.assertEqual((p.trace.count(0x02D9C0), p.byte(p.d + 1)), (3, 4))
                p.run(0x08BD09)
                self.assertEqual(p.word(p.d), 0)

    def test_snow_rider_capture_interruption_toggles_raw_owner_without_advancing(self):
        for action, status in ((0, 0), (30, 1)):
            p = self.captured_pellet()
            p.put(0x09DA, action)
            p.put(0x0A14, status)
            p.put(0x0D53, 0xA0)
            p.put(0x0D22, 0x2B)
            p.run(0x08BD75)
            self.assertEqual(0x04D1EF in p.trace, action == 30)
            self.assertNotIn(0x08BDF5, p.trace)
            self.assertNotIn(0x08BE57, p.trace)
            self.assertEqual((p.byte(0x0D53), p.byte(p.d + 2), p.byte(p.d + 58)), (0xA1, 4, 30))


    def drill_bit(self, y=148):
        p = self.probe(d=0x1358)
        for off, v in [(16, 0xB6), (17, 0x5A), (22, 0x58), (24, 0x3D), (42, 0xF9), (53, 7), (55, 4)]:
            p.put(p.d + off, v)
        for off, v in [(5, 128), (8, y), (60, 0x0D18), (62, 0x1318)]:
            p.put(p.d + off, v, 2)
        p.put(0x181C, 99)
        p.put(0x181F, 211)
        p.put(0x09C2, 0x7F6000, 3)
        p.put(0x7E2910, 2, 2)
        return p

    def test_drill_ceiling_uses_saved_flags_keeps_slot_fractions_and_always_slows_on_contact(self):
        for y in (146, 148):
            for material in (0, 128, 1, 4, 0x81):
                for full in (False, True):
                    p = self.drill_bit(y)
                    if full:
                        self.fill(p, 0x1818, 0x1D18, 32)
                    p.put(0x7F6002, material)
                    p.run(0x08C4A7)
                    hit = bool(material & 127)
                    self.assertEqual((p.word(p.d + 8), p.word(0x1320), p.word(2)), (y - 4, y + 12, y - 11))
                    self.assertEqual((p.byte(p.d + 53), p.byte(p.d + 54), p.word(p.d + 55)),
                                     (7, int(hit), 2 if hit else 4))
                    self.assertEqual(0x08C69C in p.trace, hit)
                    self.assertEqual(p.byte(0x1818), int(hit and not full))
                    if hit and not full:
                        self.assertEqual((p.word(0x1822), p.word(0x181D), p.word(0x1820), p.word(0x1836)),
                                         (0x0816, 128, y - 16, 0x0D18))
                        self.assertEqual([p.byte(0x1818 + i) for i in (4, 7, 17, 22, 24)], [99, 211, 0xB6, 0x58, 0x3D])
                    if hit:
                        for i in range(7):
                            p.run(0x08C4A7)
                            self.assertNotIn(0x04BE4F, p.trace)
                            self.assertNotIn(0x08C69C, p.trace)
                        self.assertEqual((p.byte(p.d + 3), p.byte(p.d + 53), p.word(p.d + 55)), (8, 48, y - 18))
                        self.assertEqual((p.word(p.d + 8), p.word(0x1320)), (128, y - 2))

    def test_drill_ceiling_reservation_flags_wrapped_y_and_broken_hub_bypass(self):
        for full in (False, True):
            p = self.drill_bit(5)
            if full:
                self.fill(p, 0x1818, 0x1D18, 32)
            p.run(0x08C69C)
            self.assertEqual((p.d, p.db, p.m, p.ix, p.a & 255), (0x1358, 6, 8, 8, int(full)))
            self.assertEqual(p.p & (C | N | Z | V), C if full else Z)
            self.assertEqual(p.word(0x1820), 0 if full else 65529)
        p = self.drill_bit()
        p.put(0x1319, 4)
        p.put(0x7F6002, 1)
        p.run(0x08C4A7)
        self.assertNotIn(0x04BE4F, p.trace)
        self.assertEqual((p.word(p.d + 8), p.byte(p.d + 1), p.byte(p.d + 53)), (148, 4, 48))

    def test_drill_ceiling_effect_holds_fixed_pose_until_the_base_publishes_two(self):
        p = self.drill_bit()
        p.put(0x7F6002, 1)
        p.run(0x08C4A7)
        p.run(0x00DB07)
        self.assertEqual([p.byte(0x1818 + i) for i in (1, 17, 18, 19, 23)], [2, 0x86, 0, 16, 0x9C])
        self.assertEqual(p.word(0x182C), 0x9D59)
        p.put(0x0D18, 0x0401, 2)
        p.put(0x0D4E, 96)
        for count in range(96, 0, -1):
            p.d = 0x0D18
            p.run(0x07F0E3)
            mask = 1 if count >= 32 else 3 if count >= 16 else 7
            expected = 2 if count == 1 else int((count & mask) == 0)
            self.assertEqual((p.byte(0x0D53), p.byte(0x0D18)), (expected, int(count > 1)))
            p.run(0x00DB07)
            self.assertIn(0x02F719, p.trace)
            self.assertNotIn(0x04B94A, p.trace)
            self.assertEqual((p.byte(0x1818), p.byte(0x182B), p.word(0x182C)), (int(count > 1), 16, 0x9D59))
        self.assertLess(p.trace.index(0x02D636), p.trace.index(0x02D928))
        self.assertEqual((p.byte(0x0D53), p.word(0x1818), p.word(0x1836)), (2, 0, 0x0D18))


if __name__ == "__main__":
    unittest.main()

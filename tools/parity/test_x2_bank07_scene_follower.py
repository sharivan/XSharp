"""X2 USA dynamic stage-zero palette pair from the five moving items."""

import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import M, X, Probe
import native_palette_cycles as cycles
import native_placements as placements
from test_x2_bank02_actors import GROUP, intro_setup, point


ITEMS = (0x1518, 0x1548)
CHILDREN = (0x1838, 0x1858)
SELECTORS = (2, 4)
# Parent visit, relative to first item scan after the admitted marker. Children start one pass later.
WINDOWS = {34: (5600, 972), 220: (5871, 942), 407: (6145, 973)}


def opening_inventory(image):
    """Direct placements, packaged programs and generated owners. Recheck added definitions in place."""
    records = placements.decode_directory(image, placements.DIRECTORIES["X2"])[0][2]
    direct = tuple(r.parameter for r in records if (r.kind, r.selector) == (1, 0x33))
    with ZipFile(placements.LEVELS / "X2" / "00.xlevel") as z:
        paths = {n for n in z.namelist() if n.startswith("animations/palette-") and n.endswith(".json")}
        for number in set(direct) | set(SELECTORS):
            path = cycles._file(f"{number:02X}")
            if path in paths:
                program = cycles._program(image, cycles.PROFILES["X2"], number)
                cycles._match_package(image, program, json.loads(z.read(path)))
    definitions = tuple(sorted(int(name[-7:-5], 16) for name in paths))
    absent = tuple(n for n in SELECTORS if n not in definitions)
    return direct, definitions, absent


def opening_pass(p, tick):
    """Use the camera schedule of intro_visit and retain the real item to scene scan order."""
    p.d = 0
    p.p |= M | X
    p.put(0x09CC, tick)
    p.put(0xA1, 0, 2)
    for address in (0xE9, 0xEA, 0xA4, 0x09D3, 0x1F38):
        p.put(address, 0)
    if 110 <= tick < 410:
        p.put(0x1E5D, 5424 + 688 * (tick - 109) // 300, 2)
    p.run(0xCEAB, stop={0xCF3C}, limit=17000)


def request(p, d, member, *, dx=256, flags=2, signal=0):
    """Seed substate 2 with stopped horizontal motion and expired delay."""
    p.d = d
    p.p |= M | X
    p.put(d + 10, 9)
    p.put(d + 11, member)
    p.put(d + 43, signal)
    p.put(d + 5, 384 + dx, 2)
    p.put(d + 8, 927, 2)
    p.put(0x1E5D, 384, 2)
    p.put(GROUP, flags)
    p.run(0x07F346)


def expire(p, d):
    p.d = d
    p.p |= M | X
    p.put(d + 38, 1)
    p.run(0x07F3D9)


def publication_order(p):
    return [a & 65535 for a, _ in p.writes if (a & 65535) in (0xA1, 0xA2) or 0x300 <= (a & 65535) < 0x400]


def staged(p, first, size):
    return bytes(p.byte(first + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank07SceneFollower(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_f387_two_sources_outside_direct_scene_placements(self):
        direct, definitions, absent = opening_inventory(self.image)
        self.assertEqual(direct, (3, 1, 0, 1, 0, 3))
        self.assertTrue(set(direct) <= set(definitions))
        self.assertTrue(set(direct).isdisjoint(SELECTORS))
        # Adding either missing package entry should improve coverage and keep this test valid.
        self.assertTrue({0, 1, 2, 3, 4} <= set(definitions) | set(absent))

    def test_f387_three_pairs_then_the_signal_reaches_eight(self):
        p, marker, _ = intro_setup(self.image)
        self.assertEqual((marker.index, marker.address), (38, 0x29D516))
        p.put(0x9FF, 16)
        p.put(0x1F2B, 1)  # Skip isolated player correction and camera routines. Keep $1F29=0.
        programs = tuple(cycles._program(self.image, cycles.PROFILES["X2"], n) for n in SELECTORS)
        self.assertEqual([(x["firstColor"], x["count"], x["period"]) for x in programs],
                         [(92, 3, 24), (79, 1, 32)])
        seen = []
        for tick in range(544):
            opening_pass(p, tick)
            if 0x07F3AA in p.trace:
                seen.append(tick)
                self.assertEqual(p.trace.count(0x07F3AA), 2)
                self.assertLess(p.trace.index(0x00CFA1), p.trace.index(0x00D1C1))
                self.assertLess(p.trace.index(0x00D1C1), p.trace.index(0x00D008))
                self.assertLess(p.trace.index(0x07F3AA), p.trace.index(0x01F1C6))
            origin = next((t for t in WINDOWS if 0 <= tick - t <= 90), None)
            if origin is None:
                self.assertEqual(publication_order(p), [], tick)
                continue
            age = tick - origin
            if age == 90:
                self.assertEqual([p.word(d + 46) for d in ITEMS], [0, 0])
                self.assertEqual([p.byte(d + 2) for d in ITEMS], [6, 6])
                self.assertEqual([p.word(d) for d in CHILDREN], [0, 0])
                self.assertLess(p.trace.index(0x07F3E8), p.trace.index(0x07F411))
                self.assertLess(p.trace.index(0x07F411), p.trace.index(0x00D008))
                self.assertNotIn(0x01F1BB, p.trace)
                self.assertEqual(publication_order(p), [0x3BC, 0x3BD, 0x3BA, 0x3BB, 0x3B8, 0x3B9,
                                                        0xA1, 0xA2, 0x39E, 0x39F, 0xA1, 0xA2])
                self.assertEqual(staged(p, 0x3B8, 6), read(self.image, 0x05D378, 6))
                self.assertEqual(staged(p, 0x39E, 2), read(self.image, 0x05D35E, 2))
                self.assertEqual(p.word(0xA1), 2)
                continue
            order = []
            for d, child, selector, program in zip(ITEMS, CHILDREN, SELECTORS, programs, strict=True):
                self.assertEqual((p.byte(d + 2), p.byte(d + 38), p.word(d + 46)), (4, 90 - age, child))
                self.assertEqual(point(p, child), WINDOWS[origin])
                self.assertEqual(p.word(child + 10), 0x33 + 256 * selector)
                self.assertEqual(p.word(child), 0x481 if age else 0x281)
                if age:
                    duration = 8 if selector == 2 else 4
                    index = ((age - 1) % program["period"]) // duration
                    frame = program["frames"][index]
                    start = 0x300 + 2 * program["firstColor"]
                    size = 2 * program["count"]
                    self.assertEqual((p.word(child + 20), p.byte(child + 19)),
                                     (cycles.snes(frame["at"]) & 65535, duration - (age - 1) % duration))
                    self.assertEqual(staged(p, start, size), read(self.image, cycles.snes(frame["source"]), size))
                    if (age - 1) % duration == 0:
                        order.extend([*range(start, start + size), 0xA1])
            self.assertEqual(publication_order(p), order, tick)
            self.assertEqual(p.word(0xA1), order.count(0xA1))
        self.assertEqual(seen, list(WINDOWS))
        self.assertEqual([p.byte(d + 43) for d in ITEMS], [8, 8])
        self.assertEqual([p.byte(d + 38) for d in ITEMS], [90, 90])
        self.assertNotIn(0x07F387, p.trace)

    def test_f387_unsigned_camera_interval_member_count_and_pool_full(self):
        for member in range(5):
            for flags in (0, 1, 2, 6):
                for signal in (0, 2, 4, 6, 8):
                    for dx in (-1, 0, 1, 255, 256, 257):
                        p = Probe(self.image, db=6)
                        request(p, ITEMS[0], member, dx=dx, flags=flags, signal=signal)
                        call = member < 2 and signal < 6 and bool(flags & 2) and 0 < dx <= 256
                        self.assertEqual(0x07F387 in p.trace, member < 2 and signal < 6)
                        self.assertEqual(0x00DA97 in p.trace, call)
                        self.assertEqual(p.word(ITEMS[0] + 46), 0x1818 if call else 0)
                        self.assertEqual((p.m, p.ix), (8, 16 if call else 8))
                        self.assertEqual((p.byte(ITEMS[0] + 2), p.byte(ITEMS[0] + 43)), (4, signal + 2))
                        delay = 30 if not flags & 2 else (60 if signal >= 8 else 90)
                        self.assertEqual(p.byte(ITEMS[0] + 38), delay)
                        if call:
                            self.assertEqual((p.word(0x1818), p.word(0x181A), p.word(0x1822)),
                                             (1, 0, 0x233 + 512 * member))
                            self.assertEqual(point(p, 0x1818), (384 + dx, 927))
        for member in (0, 1):
            p = Probe(self.image, db=6)
            for child in range(0x1818, 0x1D18, 32):
                p.put(child, 0x0100, 2)  # Only the high byte is nonzero.
            request(p, ITEMS[member], member)
            self.assertEqual((p.m, p.ix, p.x), (8, 16, 0x1D18))
            self.assertEqual(p.trace.count(0x00DA9C), 40)
            self.assertEqual((p.word(ITEMS[member] + 46), p.byte(ITEMS[member] + 2)), (0, 4))
            p.put(0x1818, 0, 2)
            expire(p, ITEMS[member])
            self.assertNotIn(0x00DA97, p.trace)
            self.assertEqual(publication_order(p), [])

    def test_f3d9_releases_by_saved_address_even_after_duplicate_recycles_slot(self):
        p = Probe(self.image, db=6)
        # Inject a higher peer. Stage zero has no direct placement with this selector.
        p.put(0x1838, 1)
        p.put(0x1842, 0x0233, 2)
        request(p, ITEMS[0], 0)
        p.run(0xD008)
        self.assertIn(0x01F1E0, p.trace)
        self.assertEqual((p.word(0x1818), p.word(0x1838), p.word(ITEMS[0] + 46)), (0, 0x281, 0x1818))
        request(p, ITEMS[1], 1)
        self.assertEqual(p.word(0x1822), 0x0433)
        self.assertEqual([p.word(d + 46) for d in ITEMS], [0x1818, 0x1818])
        p.d = ITEMS[0]
        p.p |= M | X
        for remaining in reversed(range(90)):
            p.run(0x07F3D9)
            self.assertEqual(p.word(0x1818), int(remaining > 0))
        self.assertEqual((p.word(0x1822), p.word(ITEMS[0] + 46), p.word(ITEMS[1] + 46)),
                         (0x0433, 0, 0x1818))
        self.assertEqual(staged(p, 0x3B8, 6), read(self.image, 0x05D378, 6))

    def test_f3d9_dead_player_and_pause_do_not_delay_restore_or_mask_word_carry(self):
        for member in (0, 1):
            for hp, selected in ((0, False), (0x80, False), (16, True)):
                p = Probe(self.image, db=6)
                d = ITEMS[member]
                request(p, d, member)
                p.put(0x09FF, hp)
                p.put(0x1F2C, 1)
                for _ in range(3):
                    p.run(0xD008)
                self.assertEqual(p.word(0x1818), 0x481 if selected else 0x281)
                self.assertEqual(p.byte(0xA1), int(selected))
                if selected:
                    self.assertEqual(p.byte(0x182B), 4 if member else 8)
                p.put(0xA1, 0x44FF, 2)
                expire(p, d)
                self.assertEqual((p.word(0x1818), p.word(d + 46), p.word(0xA1)), (0, 0, 0x4500))
                start, source, size = (0x39E, 0x05D35E, 2) if member else (0x3B8, 0x05D378, 6)
                self.assertEqual(staged(p, start, size), read(self.image, source, size))
        for member in (2, 3, 4):
            p = Probe(self.image, db=6)
            d = ITEMS[0]
            request(p, d, member)
            p.put(d + 46, 0x1818, 2)
            p.put(0x1818, 1)
            expire(p, d)
            self.assertEqual((p.word(0x1818), p.word(d + 46), p.word(0xA1)), (1, 0x1818, 0))

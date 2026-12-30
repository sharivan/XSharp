"""R47/B194. Count occupied positions in two X3 stage $0D planes, without exporting tiles."""
from functools import lru_cache
import os
from struct import unpack
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_resource_streams import probe as decompress
import native_stage_jobs as jobs
import native_tile_programs as dynamic
from native_x3_bg_coverage import initial_tiles, occupied
from test_x3_doppler_background import CAMERAS, GRID, MAPS, loaded


def transfer_visits(image, subtype, x, y, camera, visits):
    """Run an admitted $02 actor in its window with the queue drained after each call."""
    slot = 0x0D18
    p = Probe(image, db=6, d=slot)
    p.put(slot, 1)
    p.put(slot + 5, x, 2)
    p.put(slot + 8, y, 2)
    p.put(slot + 10, 2)
    p.put(slot + 11, subtype)
    p.put(0x1E5D, camera, 2)
    for n in range(visits):
        p.put(0x1F38, 0)
        p.put(0xA4, 0)
        p.run(0x0784EB, limit=5000)
        if p.byte(0xA4):
            if p.byte(0xA4) != 8 or 0x04BCE6 not in p.trace:
                raise ValueError("Unexpected actor queue size or origin")
            flag, dest, size, src, bank = unpack("<BHHHB", bytes(p.byte(0x500 + i) for i in range(8)))
            if flag != 128 or bank != 0x3E:
                raise ValueError("Unrecognized descriptor")
            yield n, dest, size, bank << 16 | src


def coverage(p, tiles):
    """Return a closure computing one 256-bit row, with the high bit at the left."""
    layers = ((0x7EE800, 0x7E2800), (GRID, MAPS))

    @lru_cache(maxsize=None)
    def stripe(layer, scene, y):
        base = layers[layer][1] + 512 * scene + 32 * (y // 16)
        result = 0
        for j in range(16):
            # $00:BADE/BAE8 first two descriptors, next pair one tile row below.
            start = 0x14C200 + 8 * p.word(base + j * 2) + 4 * ((y // 8) & 1)
            for k in (0, 2):
                descriptor = p.word(start + k)
                if layer == 1 and descriptor & 0x2000:
                    raise ValueError("Recheck relative priority of a high-priority BG2 tile")
                result = (result << 8) | occupied(tiles, descriptor, y & 7)
        return result

    def line(layer, x, y):
        page = p.byte(layers[layer][0] + 32 * ((y >> 8) & 31) + ((x >> 8) & 31))
        return stripe(layer, page, y & 255)

    def row(layer, x, y):
        left = line(layer, x, y)
        if not (shift := x & 255):
            return left
        both = left << 256 | line(layer, x + 256, y)
        return (both >> (256 - shift)) & ((1 << 256) - 1)

    return row


def differences(row, x, y):
    """Compare the origins tested in test_x3_doppler_background on the same map data."""
    bx = x // 2 - 128
    by = y - 3072
    default = (y - 3584) // 2 + 512
    uncovered = default_uncovered = lost = gained = 0
    for line in range(1, 225):  # WORLD_OFFSET Y = -1 in the host control.
        fg = row(0, x, y + line)
        bg = row(1, bx, by + line)
        other = row(1, bx, default + line)
        if by < 0 and (bg or fg.bit_count() != 256):
            raise ValueError("Signed vertical sweep no longer has an opaque foreground and clear BG2")
        uncovered += (fg | bg) == 0
        default_uncovered += (fg | other) == 0
        lost += (bg & ~fg & ~other).bit_count()
        gained += (other & ~fg & ~bg).bit_count()
    return uncovered, default_uncovered, lost, gained


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class DopplerOpacity(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        p = loaded()
        for base in (0x09C5, 0x09C8):
            if (p.word(base), p.byte(base + 2)) != (0xC200, 0x14):
                raise ValueError("Expected common metatile descriptors")
        report = jobs.catalogue("X3", cls.image)
        _, (header,) = jobs.probe(cls.image, report, 30, deferred=False)
        if unpack("<BHHHB", header) != (128, 0x1100, 19776, 0, 127):
            raise ValueError("Unexpected initial queue item")
        if (report["slots"][15], report["stages"][13]["resource"]) != ("06:F4FF", "7C"):
            raise ValueError("Unexpected stage resource")
        w, _ = decompress("X3", cls.image, 0x7C)
        if w.x != 19776:
            raise ValueError("Incomplete stage resource")
        cls.tiles = initial_tiles(cls.image) + bytes(w.byte(0x7F0000 + j) for j in range(w.x))
        _, items = dynamic.probe(cls.image, dynamic.catalogue("X3", cls.image), 13, 0)
        if items:
            raise ValueError("Expected an empty dynamic selector")

    def test_actors_and_hatch_preserve_the_occupied_positions(self):
        p = loaded()
        seen = set()
        for grid, maps in ((0x7EE800, 0x7E2800), (GRID, MAPS)):
            pages = {p.byte(grid + i) for i in range(1024)}
            ids = {p.word(maps + 512 * s + i * 2) for s in pages for i in range(256)}
            seen.update(p.word(0x14C200 + 8 * m + i * 2) & 1023 for m in ids for i in range(4))
        self.assertTrue(set(range(618, 634)) <= seen)
        self.assertTrue(seen.isdisjoint(range(286, 299)))
        first = list(transfer_visits(self.image, 6, 384, 3712, 256, 97))
        self.assertEqual(first, [(n, 0x36A0, 512, 0x3EB600 + (i % 8) * 512)
                                 for i, n in enumerate((1, *range(12, 97, 12)))])
        for _, _, size, source in first[:-1]:
            fragment = asm.read(self.image, source, size)
            self.assertTrue(all(occupied(fragment, j, y) == occupied(self.tiles, 618 + j, y) == 255
                                for j in range(16) for y in range(8)))
        last = list(transfer_visits(self.image, 5, 1920, 2624, 1792, 19))
        self.assertEqual(last, [(n, 0x21E0, 416, 0x3EB000 + (i % 3) * 512)
                                for i, n in enumerate((1, 6, 12, 18))])
        self.assertEqual([p.word(0x7E3D8C + 2 * j) for j in range(3)], [161] * 3)
        for m in (161, 1, 2, 3):  # Before and after the only patch in the hatch control.
            self.assertTrue(all(occupied(self.tiles, p.word(0x14C200 + 8 * m + j * 2), y) == 255
                                for j in range(4) for y in range(8)))

    def test_zero_map_start_and_full_camera_sweep(self):
        p = loaded()
        self.assertEqual([p.word(0x14C200 + 2 * j) for j in range(4)], [0] * 4)
        self.assertTrue(all(not occupied(self.tiles, 0, y) for y in range(8)))
        row = coverage(p, self.tiles)
        self.assertEqual([sum(row(1, 0, page * 256 + y).bit_count() for y in range(256))
                          for page in range(3)], [0, 49152, 49150])
        self.assertTrue(all(row(0, 256, 3584 + y).bit_count() == 256 for y in range(192, 225)))
        stats = {camera: differences(row, *camera) for camera in CAMERAS}
        self.assertEqual(len(stats), 609)
        self.assertEqual(stats[256, 3584], (0, 0, 0, 0))
        self.assertEqual(stats[1792, 3584], (33, 33, 0, 0))
        self.assertEqual(stats[1792, 3582], (31, 32, 258, 2))
        self.assertEqual(stats[1792, 3552][:2], (1, 17))
        self.assertEqual(stats[1792, 3520][:2], (0, 1))
        self.assertEqual(stats[1792, 3328], (0, 0, 12290, 0))
        self.assertEqual(stats[1792, 3120], (0, 0, 32, 0))
        self.assertEqual([sum(col) for col in zip(*stats.values())], [289, 561, 1879000, 168])
        self.assertEqual(sum(lost > 0 for _, _, lost, _ in stats.values()), 232)
        self.assertEqual(sum(a != b for a, b, _, _ in stats.values()), 32)
        self.assertTrue(all(stats[1792, y] == (0, 0, 0, 0) for y in range(3118, 2559, -2)))

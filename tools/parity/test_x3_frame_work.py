"""Independent X3 map-transfer and live sprite-list checks against low WRAM."""

import hashlib
import json
import os
from pathlib import Path
import struct
import unittest

from extract_x23_movie_checks import task_boundaries


ROOT = Path(__file__).resolve().parents[2] / "docs/parity/x23-movies"
FRAME = 8192
WORD = struct.Struct("<H")


def word(ram, address):
    return WORD.unpack_from(ram, address)[0]


def map_strips(ram):
    """Count columns and rows prepared in this scan without consulting $A6."""
    # $00:DA08 skips both cameras during suspension, e.g. an HP refill.
    # Old scroll words can still describe a crossing from the last live scan.
    if ram[0x1F2B]:
        return 0, 0
    columns = rows = 0
    for camera in (0x1E58, 0x1E98):
        if not ram[camera]:
            continue
        # $00:BC9E/$BCD5 copy both scroll pairs for $B8A9 and $B8BA.
        columns += (word(ram, camera + 5) >> 3) != (word(ram, camera + 0x22) >> 3)
        rows += (word(ram, camera + 8) >> 3) != (word(ram, camera + 0x24) >> 3)
    return columns, rows


def map_cursor(ram):
    columns, rows = map_strips(ram)
    # The ordinary two-segment row takes $A0. At X column fifteen
    # $BA32..BB68 splits its 18 cells as 1 + 16 + 1 instead.
    extra = 0
    if rows:
        for camera in (0x1E58, 0x1E98):
            if (ram[camera] and (ram[camera + 5] & 0xF0) == 0xF0 and
                    word(ram, camera + 8) >> 3 != word(ram, camera + 0x24) >> 3):
                extra += 8
    return 0x88 * columns + 0xA0 * rows + extra


def sprite_lists(ram):
    """Reconstruct the ordinary submitted lists for a live $03:8DA0 invocation."""
    # $00:D997..D9F7. A nonzero $1F35 moves the weapon passes after
    # enemy dispatch. The small-effect pass at $DA20 still runs last.
    weapons = (range(0x10D8, 0x1318, 64), range(0xB48, 0xCC8, 32))
    actors = (range(0x1318, 0x1518, 64), range(0x1518, 0x1818, 48), range(0xD18, 0x10D8, 64))
    pools = actors + weapons if ram[0x1F35] else weapons + actors
    groups = [[] for _ in range(6)]
    for pool in (*pools, range(0x1818, 0x1D18, 32)):
        for address in pool:
            if not ram[address] or not ram[address + 14] & 0x80:
                continue
            # $02:D661..D6F7. Negative priority selects index $0A.
            priority = ram[address + 18]
            if priority & 0x80:
                priority = 10
            if priority == 12:
                continue
            group = (10, 0, 2, 4, 6, 8).index(priority)
            if len(groups[group]) < 32:
                groups[group].append(address)
    return groups


def sprite_order(ram, groups):
    # $03:8DD7..8DE2 submits three lists, body/boots/arms, player,
    # then three more lists. The player only checks the draw byte.
    fixed = [p for p in (0xB08, 0xB28, 0xAE8) if ram[p] and ram[p + 14]]
    if ram[0x9E6]:
        fixed.append(0x9D8)
    return [address for group in (*groups[:3], fixed, *groups[3:]) for address in group]


class X3FrameWorkTests(unittest.TestCase):
    def test_map_masks_directions_and_suspend(self):
        ram = bytearray(FRAME)
        ram[0x1E58] = 1
        # A decreasing X and increasing Y, both within a single strip.
        for offset, value in ((5, 8), (0x22, 15), (8, 15), (0x24, 8)):
            WORD.pack_into(ram, 0x1E58 + offset, value)
        self.assertEqual((0, 0), map_strips(ram))
        WORD.pack_into(ram, 0x1E5D, 7)
        WORD.pack_into(ram, 0x1E60, 16)
        self.assertEqual((1, 1), map_strips(ram))
        ram[0x1E98:0x1ED8] = ram[0x1E58:0x1E98]
        self.assertEqual((2, 2), map_strips(ram))
        ram[0x1E58] = 0
        self.assertEqual((1, 1), map_strips(ram))
        ram[0x1F2B] = 1
        self.assertEqual((0, 0), map_strips(ram))

    def test_a_row_starting_in_the_last_column_needs_an_extra_header_pair(self):
        ram = bytearray(FRAME)
        ram[0x1E58] = 1
        WORD.pack_into(ram, 0x1E7C, 8)
        for x in (0xEF, 0xF0, 0xFF, 0x100):
            WORD.pack_into(ram, 0x1E5D, x)
            WORD.pack_into(ram, 0x1E7A, x)
            self.assertEqual((0, 1), map_strips(ram))
            self.assertEqual(0xA8 if 0xF0 <= x <= 0xFF else 0xA0, map_cursor(ram))

    def test_order_reverses_only_the_weapon_pass(self):
        ram = bytearray(FRAME)
        for address, priority in ((0x10D8, 0), (0x1518, 0), (0x1818, 0x80),
                                  (0x1858, 12), (0xD18, 6), (0xB28, 0), (0xAE8, 0)):
            ram[address] = 1
            ram[address + 14] = 0x81
            ram[address + 18] = priority
        ram[0x9E6] = 1
        ram[0x1878] = ram[0x1886] = 1  # Last draw bit only.
        tail = [0xB28, 0xAE8, 0x9D8, 0xD18]
        self.assertEqual([0x1818, 0x10D8, 0x1518] + tail, sprite_order(ram, sprite_lists(ram)))
        ram[0x1F35] = 1
        self.assertEqual([0x1818, 0x1518, 0x10D8] + tail, sprite_order(ram, sprite_lists(ram)))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X3_CAPTURES"), "private X3 captures")
    def test_frost_work_counts_do_not_predict_task_completion(self):
        name = "Frost Shield"
        manifest = json.loads((ROOT / "movies.json").read_text(encoding="utf-8"))
        entry = next(m for m in manifest if m["movie"] == name + ".bk2")
        folder = Path(os.environ["XSHARP_TEST_X3_CAPTURES"]) / name
        data = memoryview((folder / "scene-memory.bin").read_bytes())
        self.assertEqual(entry["scene_sha256"], hashlib.sha256(data).hexdigest().upper())

        def sample(index):
            return data[index * FRAME:(index + 1) * FRAME]

        def check_pass(index, advance):
            before, after = sample(index), sample(index + 1)
            self.assertEqual(1, (after[0x9CF] - before[0x9CF]) & 255)
            for address in (0x9CB, 0x9CC):
                self.assertEqual(advance, (after[address] - before[address]) & 255)
            x0 = int.from_bytes(before[0x9DC:0x9DF], "little")
            x1 = int.from_bytes(after[0x9DC:0x9DF], "little")
            self.assertEqual(advance * word(before, 0x9F2), x1 - x0)

        def candidates(index):
            # After a yield the lists are cleared. Reconstruct candidates
            # from slot flags without consulting stale queue pointers.
            ram = sample(index)
            self.assertEqual((2, 0), map_strips(ram))
            self.assertEqual(0x110, word(ram, 0xA6))
            groups = sprite_lists(ram)
            order = sprite_order(ram, groups)
            self.assertEqual(14, len(order))
            return list(map(len, groups)), [ram[slot + 10] for slot in order]

        # Identical walking speed, buttons, group sizes and ordered type bytes.
        for index in (722, 733, 734):
            self.assertEqual(376, word(sample(index), 0x9F2))
            self.assertEqual(0x4100, word(sample(index), 0xA8))
            self.assertEqual(0, word(sample(index), 0xAC))
        self.assertEqual(candidates(722), candidates(733))
        check_pass(722, 1)
        check_pass(733, 0)
        check_pass(734, 1)
        self.assertEqual(sample(733)[0x9D0:0x1E62], sample(734)[0x9D0:0x1E62])

        # A pending interrupt, two columns and 14 candidates also occur
        # after a yield that permits a fresh pass at the next sample.
        paths = {i: (held, path) for _, i, held, path, *_ in task_boundaries(data, name)}
        self.assertEqual((1, "wram"), paths[733])
        self.assertEqual((0, "yielded"), paths[827])
        candidates(827)
        check_pass(827, 1)

        # The same wrapper also spans an interrupt without map transfers.
        self.assertEqual((1, "wram"), paths[789])
        self.assertEqual((0, 0), map_strips(sample(789)))
        self.assertEqual(0, word(sample(789), 0xA6))
        check_pass(789, 0)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X3_CAPTURES"), "private X3 captures")
    def test_scroll_cursor_and_live_call_order(self):
        manifest = json.loads((ROOT / "movies.json").read_text(encoding="utf-8"))
        captures = Path(os.environ["XSHARP_TEST_X3_CAPTURES"])
        # All post-dispatch observations, distinct passes, two-plane
        # crossings, subsequent holds, holds after a two-plane crossing.
        expected = {
            "Catfish Stage (begin)": (1115, 1108, 180, 7, 7),
            "Catfish Stage (climbing to body armor)": (1363, 1355, 204, 8, 8),
            "Catfish Stage (heart tank)": (481, 481, 53, 0, 0),
            "Catfish Stage (neons to heart tank)": (701, 701, 120, 0, 0),
            "Frost Shield": (5515, 5494, 419, 21, 15),
            "Tornado Fang": (2035, 2035, 115, 0, 0),
        }
        actual = {}
        progress = {}
        for entry in manifest:
            if entry["game"] != "x3":
                continue
            name = Path(entry["movie"]).stem
            data = memoryview((captures / name / "scene-memory.bin").read_bytes())
            self.assertEqual(entry["scene_sha256"], hashlib.sha256(data).hexdigest().upper())
            observed = passes = dual = holds = dual_holds = 0
            for offset in range(FRAME, len(data), FRAME):
                ram = data[offset:offset + FRAME]
                if ram[0x9D9] != 2:
                    continue
                observed += 1
                x, y = map_strips(ram)
                self.assertEqual(0x88 * x + 0xA0 * y, word(ram, 0xA6), f"{name} at {offset // FRAME}")
                self.assertEqual(map_cursor(ram), word(ram, 0xA6), f"{name} at {offset // FRAME}")
                if data[offset - FRAME + 0x9CB] == ram[0x9CB]:
                    continue
                passes += 1
                dual += x == 2 or y == 2
                if offset + FRAME < len(data) and data[offset + FRAME + 0x9CB] == ram[0x9CB]:
                    holds += 1
                    dual_holds += x == 2 or y == 2
            actual[name] = observed, passes, dual, holds, dual_holds
            for _, sample, held, path, _, _, current, _ in task_boundaries(data, name):
                if path == "yielded":
                    # $03:8E42 has already reset counts. The pointers are stale.
                    continue
                self.assertTrue(held)
                ram = data[sample * FRAME:(sample + 1) * FRAME]
                groups = sprite_lists(ram)
                for index, slots in enumerate(groups):
                    count = ram[0xE8 + index]
                    self.assertEqual(len(slots), count, f"{name} at {sample}, queue {index}")
                    first = 0x700 + 64 * index
                    self.assertEqual(slots, [word(ram, first + 2 * n) for n in range(count)])
                order = sprite_order(ram, groups)
                self.assertEqual(len(set(order)), len(order))
                prior = len(order) if path == "wram" else order.index(int(current, 16))
                progress[name, sample] = prior, len(order)
        self.assertEqual(expected, actual)
        self.assertEqual(34, len(progress))
        self.assertEqual({537: (10, 12), 877: (11, 11), 880: (9, 11), 883: (10, 12),
                          886: (9, 12), 890: (7, 13), 894: (11, 13)},
                         {f: value for (name, f), value in progress.items() if name == "Catfish Stage (begin)"})


if __name__ == "__main__":
    unittest.main()

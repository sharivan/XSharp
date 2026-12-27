"""Retrospective X3 NMI evidence. Never feed these samples to playback."""
from collections import Counter
from hashlib import sha256
import os
from pathlib import Path
import struct
import unittest

from extract_x23_movie_checks import task_boundaries
from movie_coverage import read
from movie_wram_receipts import RECEIPT, SIZE, expect, read_manifest
from verified_movies import ROOT, require


# $7E:203A JSR $25DC leaves $203C below DB=$06 and D=$0000.
# Hardware stacked four bytes. The NMI software saved nine before JSR.
PREFIX = bytes.fromhex("3C 20 06 00 00")
FRAME = struct.Struct("<HBHHHHBHB")  # return, DB, D, Y, X, A, P, PC, bank


def stack_changes(before, after):
    def marks(row):
        return {pos + FRAME.size - 1 for pos in range(0x100, 0x140 - FRAME.size + 1)
                if row[pos] == 0x3C and row[pos:pos + len(PREFIX)] == PREFIX}

    old, current = marks(before), marks(after)
    return current - old, current & old


def context(before, after, sp, path, slot):
    """Check only the bytes later calls could have preserved at this depth."""
    _, _, _, y, x, a, p, pc, bank = FRAME.unpack_from(after, sp + 1 - FRAME.size)
    if sp == 0x134:
        # The second JSL reused PC and bank. At $03:8DF4 the empty
        # consumer would have left A=0 and Z set, excluding that return.
        require(path == "wram" and before[0x132:0x135] == bytes.fromhex("EF 8D 03")
                and all(before[k] == after[k] == 0 for k in (0x1F69, 0x1F6A, 0x1F6C))
                and before[0xC3] == after[0xC3] == a == 0xB1
                and (x, y, p, bank, pc) == (1, 0, 0xB5, 3, 0x8DF3), "Unexpected command return")
        return "command"
    if sp == 0x138:
        require(path == "yielded" and before[0xA0] == 0 and before[0x30:0x32] == bytes((2, 1))
                and before[0x34:0x36] == sp.to_bytes(2, "little") and before[0x13C:0x13E] == bytes.fromhex("8E 99")
                and (x, y, a, p, bank, pc) == (0, 0, sp, 0x14, 0, 0x817F), "Unexpected yield PC")
        return "saved"
    require(path in ("list", "fixed"), "No sprite call")
    if sp == 0x12F:
        require(bank == 3 and 0x8FA5 <= pc <= 0x8FD4, "Unexpected packing PC")
        return "inner"
    if sp == 0x131:
        # PHX/PHY reused the bank and the upper byte of PC.
        low = pc & 255
        require(x == int(slot, 16) and (0x70 <= low <= 0xA4 or low == 0xBE or 0xD5 <= low <= 0xE1),
                "Unexpected packing slot or PC low byte")
        return "record"
    require(sp == 0x133, "Unrecognized NMI stack depth")
    return "between"  # Later calls also overwrote P and the low byte of PC.


class X3InterruptTests(unittest.TestCase):
    def test_old_or_partial_poll_signatures_are_not_new_interrupts(self):
        before, after = bytearray(SIZE), bytearray(SIZE)
        before[0x126:0x12B] = after[0x126:0x12B] = PREFIX
        after[0x12F] = 1  # Reused register byte with an old return.
        after[0x2F1:0x2F6] = PREFIX  # Scheduler stack, outside task zero.
        self.assertEqual((set(), {0x134}), stack_changes(before, after))
        before[0x126] = 0
        self.assertEqual(({0x134}, set()), stack_changes(before, after))
        after[0x12A] = 1
        self.assertEqual((set(), set()), stack_changes(before, after))

    def test_command_inference_rejects_a_live_consumer_or_fabricated_pc(self):
        before, after = bytearray(SIZE), bytearray(SIZE)
        before[0x132:0x135] = bytes.fromhex("EF 8D 03")
        before[0xC3] = after[0xC3] = 0xB1
        FRAME.pack_into(after, 0x126, 0x203C, 6, 0, 0, 1, 0xB1, 0xB5, 0x8DF3, 3)
        self.assertEqual("command", context(before, after, 0x134, "wram", ""))
        for row, address, value in ((before, 0x1F69, 1), (after, 0x132, 0xF0), (after, 0x131, 0x37)):
            original = row[address]
            row[address] = value
            with self.assertRaisesRegex(ValueError, "command"):
                context(before, after, 0x134, "wram", "")
            row[address] = original

    def test_saved_task_retains_the_actual_return_pc(self):
        before, after = bytearray(SIZE), bytearray(SIZE)
        before[0x30:0x32] = bytes((2, 1))
        before[0x13C:0x13E] = bytes.fromhex("8E 99")
        struct.pack_into("<H", before, 0x34, 0x138)
        FRAME.pack_into(after, 0x12A, 0x203C, 6, 0, 0, 0, 0x138, 0x14, 0x817F, 0)
        self.assertEqual("saved", context(before, after, 0x138, "yielded", ""))
        # The identical SP/PC bytes cannot validate a stale saved descriptor.
        for field in (0x30, 0x31, 0x34, 0xA0, 0x13C, 0x13D):
            damaged = before.copy()
            damaged[field] ^= 1
            with self.subTest(field=hex(field)), self.assertRaisesRegex(ValueError, "yield"):
                context(damaged, after, 0x138, "yielded", "")
        after[0x136] = 0x81
        with self.assertRaisesRegex(ValueError, "yield"):
            context(before, after, 0x138, "yielded", "")

    def recordings(self):
        pins = {r["movieSha256"]: r for r in read_manifest(ROOT / RECEIPT)["movies"] if r["game"] == "x3"}
        movies = [r for r in read(ROOT / "docs/parity/x23-movies/movies.json") if r["game"] == "x3"]
        self.assertEqual((6, 6, 11449), (len(movies), len(pins), sum(r["inputs"] for r in movies)))
        for movie in movies:
            pin = pins.pop(movie["movie_sha256"].lower())
            expect(pin, inputs=movie["inputs"], states=movie["inputs"] + 1, core=movie["core"],
                   sceneSha256=movie["scene_sha256"].lower())
            yield Path(movie["movie"]).stem, pin

    def test_all_six_recordings_have_pinned_wram(self):
        self.assertEqual(6, len(dict(self.recordings())))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X3_CAPTURES"), "private X3 captures")
    def test_new_contexts_and_advancing_visits(self):
        root = Path(os.environ["XSHARP_TEST_X3_CAPTURES"])
        outcomes, paths, yielded = Counter(), Counter(), set()
        for name, pin in self.recordings():
            ram = memoryview((root / name / "scene-memory.bin").read_bytes())
            self.assertEqual(pin["states"] * SIZE, len(ram), name)
            self.assertEqual(pin["sceneSha256"], sha256(ram).hexdigest(), name)
            # Use the earlier caller only. Measure the task change independently.
            live = {i: (path, slot) for _, i, _, path, _, _, slot, _ in task_boundaries(ram, name)}
            for i in range(pin["inputs"]):
                start = i * SIZE
                before, after = ram[start:start + SIZE], ram[start + SIZE:start + 2 * SIZE]
                if after[0x9D9] != 2:
                    continue
                new, stale = stack_changes(before, after)
                delta = (after[0x9CB] - before[0x9CB]) & 255
                sample = f"{name} at {i + 1}"
                self.assertEqual(1, (after[0x9CF] - before[0x9CF]) & 255, sample)
                self.assertIn(delta, (0, 1), sample)
                self.assertEqual(int(delta == 0), len(new), sample)
                outcomes[delta, len(stale)] += 1
                if i in live:
                    path, slot = live[i]
                    if path == "yielded":
                        yielded.add(bytes(before[0x30:0x40]) + bytes(before[0x139:0x140]))
                    if new:
                        self.assertEqual(before[0x9CB:0x9CE], after[0x9CB:0x9CE], sample)
                        self.assertEqual(0, after[0x9CE], sample)
                        paths[context(before, after, new.pop(), path, slot)] += 1
                    else:
                        self.assertEqual("yielded", path)
                        paths["advanced"] += 1
        self.assertEqual({(0, 0): 36, (1, 0): 11155, (1, 1): 19}, outcomes)
        self.assertEqual(1, len(yielded))
        self.assertEqual(dict(command=11, inner=6, record=13, between=4, saved=2, advanced=2), paths)


if __name__ == "__main__":
    unittest.main()

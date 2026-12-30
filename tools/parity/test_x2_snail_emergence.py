"""B169. Controlled stage 06, checkpoint 3, BSNES cold entry and first emergence."""

import hashlib
import os
from pathlib import Path
import unittest

from annotated_routines import load_game
from native_obj_order import Submission, ink, project, row_budget, unpack
import native_resource_streams as streams


def digest(data):
    return hashlib.sha256(data).hexdigest()


def dots(entries, vram):
    result = {}
    for e in entries:
        for y in range(e.y, e.y + e.side):
            for x in range(e.x, e.x + e.side):
                index = ink(e, vram, x, y)
                if index:
                    result.setdefault((x - 208, y - 169), index)
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_SNAIL_ENTRY"),
                     "Set XSHARP_TEST_X2_SNAIL_ENTRY to the private paired BSNES capture")
class SnailEmergence(unittest.TestCase):
    def setUp(self):
        root = Path(os.environ["XSHARP_TEST_X2_SNAIL_ENTRY"])
        self.normal, self.paused = root / "normal", root / "paused"

    def compare(self, name):
        data = (self.normal / name).read_bytes()
        self.assertEqual(data, (self.paused / name).read_bytes(), name)
        return data

    def test_every_video_buffer_and_memory_sample(self):
        video = hashlib.sha256()
        for i in range(1, 2571):
            video.update(self.compare(f"{i}.png"))
        self.assertEqual("c15bf0260377b3420309f2a006278aecf7cc5a461edb0874f9857b56fe1aae37",
                         video.hexdigest())
        for name, expected in (
            ("domains.csv", "3bb6e5520ec11e544f6e50191734957e319aadb95cce8662be6f7ac165285325"),
            ("state.tsv", "8142fbbf571b3b4f5692efaa34554576bceecdc8a12dade8e656a66db9880c31"),
        ):
            self.assertEqual(expected, digest(self.compare(name)))
        self.assertEqual([b"902\t009761\t6\t0\t0\t0", b"936\t009779\t6\t3\t0\t0"],
                         self.compare("events.tsv").splitlines())
        changes = [line.split() for line in self.compare("tiles.tsv").splitlines()]
        self.assertEqual([1, 626, 631], [int(row[0]) for row in changes])
        names = {p.name for p in self.normal.glob("*.bin")}
        self.assertEqual(152, len(names))
        self.assertEqual(names, {p.name for p in self.paused.glob("*.bin")})
        for name in sorted(names):
            self.compare(name)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_first_pose_uses_an_earlier_object_transfer(self):
        image = load_game("X2")
        cpu = streams.probe("X2", image, 0x21)[0]
        tile = bytes(cpu.byte(0x7F0400 + i) for i in range(32))
        self.assertEqual("d47ef13765ff39935fbeb7f1316b2840f2bf378053cd277ba7cbc0caa69a2dde", digest(tile))
        self.assertNotEqual(tile, self.compare("626-VRAM.bin")[0xFEC0:0xFEE0])
        for frame in (631, 2292, 2293):
            vram = self.compare(f"{frame}-VRAM.bin")
            self.assertEqual(tile, vram[0xFEC0:0xFEE0])

        # The actor advances first. The following display shows the new OAM.
        body = Submission(0x0D18, 2, 5584, 681, 41, 46, 19, 0)
        predicted = tuple(p.entry for p in project("X2", image, [body], (5376, 512), 24))
        self.assertEqual(21, len(predicted))
        self.assertNotEqual(predicted, tuple(unpack(self.compare("2292-OAM.bin")))[24:45])
        entries = tuple(unpack(self.compare("2293-OAM.bin")))
        self.assertEqual(predicted, entries[24:45])
        self.assertEqual((8, 246), (entries[25].tile, entries[41].tile))
        for y in range(145, 193):
            count, tiles = row_budget(entries, y)
            self.assertLessEqual(count, 32)
            self.assertLessEqual(tiles, 34)
        # Isolate the actor. Erasing F6 must lose eleven *visible* samples.
        actor = entries[24:45]
        full = dots(actor, vram)
        erased = bytearray(vram)
        erased[0xFEC0:0xFEE0] = bytes(32)
        front = dots(actor, erased)
        self.assertEqual((1149, 1138), (len(full), len(front)))
        self.assertEqual(front, {p: full[p] for p in front})
        self.assertNotIn((-20, 3), full)
        self.assertEqual(195, full[-20, 5])

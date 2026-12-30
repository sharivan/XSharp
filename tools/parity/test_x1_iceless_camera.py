"""B72. Drive the USA 1.0 camera with the historical Iceless Rev 1 positions.

Only frame zero initializes the camera. Each subsequent visit supplies
the next player coordinate. These are controller inputs to a camera
probe, not a second execution of the original movie.
"""
import gzip
from hashlib import sha256
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game
from native_probe import Probe


HISTORY = ROOT / "docs/parity/iceless/native"
SOURCE = "C65216760BA99178100A10D98457CF11496C2097"
SCENE = "875310E5544F4BC8BD4856375918CB7233CE9C19F60780625A5877CCC6377ED2"
SCROLL = (0x1E4D, 0x1E50)
EFFECTIVE = (0x1E56, 0x1E58, 0x1E5A, 0x1E5C)
REQUEST = (0x1E5E, 0x1E60, 0x1E68, 0x1E6E)
BAND = (0x1E70, 0x1E72, 0x1E74, 0x1E76)
BOUNDS = (1280, 1536, 0, 2560)


def word(sample, address, size=2):
    return int.from_bytes(sample[address:address + size], "little")


def samples():
    metadata = json.loads((HISTORY / "metadata.json").read_text(encoding="utf-8-sig"))
    if (metadata["rom_sha1"], metadata["scene_sha256"], metadata["core"], metadata["frames"],
            metadata["scene_bytes_per_frame"]) != (SOURCE, SCENE, "BSNESv115+", 418, 8192):
        raise ValueError("Unexpected Rev 1 reference")
    ram = gzip.decompress((HISTORY / "scene.bin.gz").read_bytes())
    if len(ram) != 419*8192 or sha256(ram).hexdigest().upper() != SCENE:
        raise ValueError("Changed Iceless low WRAM series")
    view = memoryview(ram)
    return [view[i*8192:(i+1)*8192] for i in range(419)]


def position(r):
    return word(r, 0xBAC, 3), word(r, 0xBAF, 3)


def scroll(r):
    return tuple(word(r, address) for address in SCROLL)


class IcelessPositions(unittest.TestCase):
    def test_rev1_route_has_no_held_updates_or_camera_limit_changes(self):
        history = samples()
        self.assertEqual((position(history[0]), scroll(history[0])), ((440468, 284670), (1536, 991)))
        self.assertEqual((position(history[-1]), scroll(history[-1])), ((417224, 220966), (1501, 765)))
        moved_x, moved_y = set(), set()
        for i, r in enumerate(history):
            self.assertEqual((r[0x1F7A], r[0xB9C], word(r, 0x1E48), r[0x1E78]), (7, (i+9) & 255, 0x201, 0), i)
            self.assertEqual(tuple(word(r, a) for a in (*EFFECTIVE, *REQUEST, *BAND)),
                             (*BOUNDS, *BOUNDS, 96, 128, 128, 128), i)
            if i:
                prior = scroll(history[i-1])
                self.assertEqual((word(r, 0x1E6A), word(r, 0x1E6C)), prior, i)
                if scroll(r)[0] != prior[0]:
                    moved_x.add(i)
                if scroll(r)[1] != prior[1]:
                    moved_y.add(i)
        self.assertEqual((len(moved_x), len(moved_y), len(moved_x & moved_y)), (86, 69, 63))
        self.assertEqual((min(moved_x), min(moved_y)), (95, 113))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA 1.0 image")
    def test_single_initial_alignment_and_418_target_camera_updates(self):
        image = load_game("X1")
        history = samples()
        p = Probe(image, db=0x86)
        for address in range(0x1E48, 0x1E86):
            p.put(address, history[0][address])
        transfers = []
        for i, (before, after) in enumerate(zip(history, history[1:]), 1):
            x, y = position(after)
            p.put(0x0BAC, x, 3)
            p.put(0x0BAF, y, 3)
            p.put(0x0BCA, position(before)[0] // 256, 2)
            p.put(0x0BCC, position(before)[1] // 256, 2)
            # Suppress the foreground transfer. The target still runs
            # both focus calculations, clips, converges and publishes.
            p.run(0x80DDF1, hooks={0x80B5E6: lambda cpu: transfers.append(cpu.d)}, stop=(0x80E159,), limit=1300)
            self.assertEqual((p.pc, p.m, p.ix, p.db, p.s, p.d), (0x80DE28, 8, 8, 0x86, 0x1FF, 0), i)
            self.assertEqual((p.byte(0xBAC) + 256*p.word(0xBAD), p.byte(0xBAF) + 256*p.word(0xBB0)), (x, y), i)
            self.assertEqual(tuple(map(p.word, (*SCROLL, 0xB4, 0xB6, *EFFECTIVE, *REQUEST, 0x1E6A, 0x1E6C))),
                             (*scroll(after), *scroll(after), *BOUNDS, *BOUNDS, *scroll(before)), i)
        self.assertEqual(transfers, [0x1E48] * 418)


if __name__ == "__main__":
    unittest.main()

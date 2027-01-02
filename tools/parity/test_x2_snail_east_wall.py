"""B73. The eastern wall through the dive and the next volley. See prioridades-2027-01-02.md."""
import hashlib
from io import BytesIO
import os
import struct
from pathlib import Path
import unittest

from annotated_routines import load_game
from native_obj_order import row_budget, unpack
from test_x2_snail_west_wall import colors, locate, rgb, submission, word


@unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_SNAIL_EAST") and os.environ.get("XSHARP_TEST_ROM_X2"),
                     "Requires paired X2 east wall samples and X2 USA")
class SnailEastWall(unittest.TestCase):
    def setUp(self):
        self.root = Path(os.environ["XSHARP_TEST_X2_SNAIL_EAST"])

    def paired(self, name):
        data = (self.root / "normal" / name).read_bytes()
        self.assertEqual(data, (self.root / "paused" / name).read_bytes(), name)
        return data

    def test_contact_then_release_across_the_paired_window(self):
        digest = hashlib.sha256()
        combat = hashlib.sha256()
        for frame in range(3268, 3570):
            for suffix in (".png", "-CGRAM.bin", "-OAM.bin", "-VRAM.bin", "-WRAM.bin", "-APURAM.bin"):
                data = self.paired(f"{frame}{suffix}")
                digest.update(data)
                if suffix != "-WRAM.bin":
                    continue
                if frame <= 3564:
                    for offset in (0x0D1D, 0x0D20, 0x09D6):
                        combat.update(data[offset:offset+2])
                    self.assertEqual((word(data, 0x09DD), word(data, 0x09E0)), (5609, 687))
                if frame == 3271:
                    self.assertEqual((data[0x131A], word(data, 0x131D), word(data, 0x1320)), (8, 5605, 680))
                self.assertEqual(data[0x09DA] == 22, 3272 <= frame <= 3563)
                self.assertEqual(data[0x09FF], 8 if frame < 3563 else 4)
        self.assertEqual(combat.hexdigest(), "1575ff03fc4e713e8f910ab263995a0482100970359607cd36e8e2a6492e555d")
        self.assertEqual(digest.hexdigest(), "43986987ad4b68683c17c8adb27d064812bd7e314b8ecb583382836d2c6e4c7f")

    def test_gate_upload_waits_and_control_release(self):
        rows = self.paired("probe.csv").splitlines()
        log = {values[0]: values for line in rows[1:] if (values := tuple(map(int, line.split(b","))))}
        self.assertEqual((log[1420][49], log[1420][58]), (30170, 232))
        entry = hashlib.sha256()
        for n in range(1421, 3281):
            row = log[n]
            frozen = 1746 <= n <= 1773 or n == 2165 or 2487 <= n <= 2535 or n in (3020, 3127)
            self.assertEqual((row[58] - log[n-1][58]) & 255, int(not frozen), n)
            if frozen:
                self.assertEqual(row[49], log[n-1][49], n)
            if n >= 2535:
                continue
            entry.update(struct.pack("<iiHHB", row[8]*256 + row[50], row[9]*256 + row[51],
                                     row[1], row[49], row[58]))
            if n >= 1745:
                self.assertEqual(row[64], 2 if 1773 <= n <= 1811 else 0, n)
                entry.update(struct.pack("<HHHHB", row[52], -row[53] & 65535, row[17], row[18], row[60]))
        self.assertEqual((log[2535][6], log[2536][6]), (30, 2))
        self.assertEqual(entry.hexdigest(), "1c12da8bc7d7c23ac5c4d13788988419c693674d5aac5491adf96ca22e22021e")

    def test_both_hits_and_the_wall_exit_in_subpixels(self):
        digest = hashlib.sha256()
        rows = self.paired("probe.csv").splitlines()
        self.assertEqual(b"901,935", rows[0])
        log = {values[0]: values for line in rows[1:] if (values := tuple(map(int, line.split(b","))))}
        for n in range(2535, 3567):
            if n <= 3280:
                row = log[n]
                # The observer records unsigned speeds with positive Y up.
                x, y = row[8]*256 + row[50], row[9]*256 + row[51]
                vx, up = row[52:54]
                rest = row[17], row[18], row[3], row[49]
            if n >= 3268:
                ram = self.paired(f"{n}-WRAM.bin")
                fields = (word(ram, 0x9DD)*256 + ram[0x9DC], word(ram, 0x9E0)*256 + ram[0x9DF],
                          word(ram, 0x9F2), word(ram, 0x9F4),
                          (word(ram, 0xD1D), word(ram, 0xD20), ram[0x9FF], word(ram, 0x9D6)))
                if n <= 3280:
                    self.assertEqual(fields, (x, y, vx, up, rest))
                x, y, vx, up, rest = fields
            digest.update(struct.pack("<iiHHHHBH", x, y, vx, -up & 65535, *rest))
        self.assertEqual(digest.hexdigest(), "9cda0026d55ba7a23965f60a5abccb8ac2c3cce61b5c0ebf5f39fde7286cadb6")

    def test_every_held_display_including_the_other_two_shots(self):
        from PIL import Image

        image = load_game("X2")
        # Closer shots overlap the player on this side. Get the first
        # opaque OBJ for the entire window in the original OAM order.
        visible = [273, 462, 457, 510, 454, 2, 2, 305, 300] + [327]*18 + [339]*262 + [324, 312, 287]
        for frame, count in enumerate(visible, 3273):
            with self.subTest(frame=frame):
                ram = self.paired(f"{frame-1}-WRAM.bin")
                camera = word(ram, 0x1E5D), word(ram, 0x1E60)
                shake = 3286 <= frame <= 3312 and frame % 2 == 0
                self.assertEqual(camera, (5376, 515 if shake else 512))
                trap, player = (submission(ram, a) for a in (0x1318, 0x09D8))
                self.assertEqual((trap.x, trap.y, player.x, player.y), (5609, 687, 5609, 687))
                pose = min(11, 7 + (frame - 3272)//2)
                self.assertEqual((trap.pose, player.pose), (pose, 51 if frame < 3281 else 52))
                entries = tuple(unpack(self.paired(f"{frame}-OAM.bin")))
                ice, body = (locate(self, image, actor, camera, entries) for actor in (trap, player))
                self.assertLess(ice[-1].slot, body[0].slot)
                self.assertEqual({2}, {e.priority for e in ice + body})
                vram = self.paired(f"{frame}-VRAM.bin")
                cover, behind = colors(ice, vram), colors(body, vram)
                self.assertEqual(len(cover), (208, 85, 30, 1076, 502)[pose - 7])
                self.assertEqual(len(behind), 548 if frame < 3281 else 530)
                front = colors(entries[:body[0].slot], vram)
                exposed = behind.keys() - front.keys()
                self.assertEqual(count, len(exposed))
                if pose == 10:
                    self.assertEqual(exposed, {(223, 187), (222, 188)})
                opaque = behind.keys() | cover.keys()
                for y in {y for _, y in opaque}:
                    objects, tiles = row_budget(entries, y)
                    self.assertLessEqual(objects, 32)
                    self.assertLessEqual(tiles, 34)
                palette = self.paired(f"{frame}-CGRAM.bin")
                colors_by_index = [rgb(word(palette, 2*i)) for i in range(256)]
                merged = behind | front
                with Image.open(BytesIO(self.paired(f"{frame}.png"))) as screen:
                    self.assertEqual(screen.size, (256, 224))
                    bitmap = screen.convert("RGB")
                    self.assertEqual([], [xy for xy in opaque if bitmap.getpixel(xy) != colors_by_index[merged[xy]]])


if __name__ == "__main__":
    unittest.main()

"""B73. X2 stage 06 checkpoint 3, a left-wall trap on the first volley."""

from dataclasses import replace
import hashlib
from io import BytesIO
import os
from pathlib import Path
import unittest

from annotated_routines import load_game
from native_obj_order import Submission, ink, project, row_budget, unpack


def word(memory, address):
    return int.from_bytes(memory[address:address+2], "little")


def submission(memory, address):
    return Submission(address, 2, word(memory, address+5), word(memory, address+8),
                      memory[address+17], memory[address+22], memory[address+23] & 127,
                      memory[address+24])


def colors(entries, vram):
    pixels = {}
    for entry in entries:
        for y in range(entry.y, entry.y + entry.side):
            for x in range(entry.x, entry.x + entry.side):
                index = ink(entry, vram, x, y)
                if index:
                    pixels.setdefault((x, y), index)
    return pixels


def rgb(value):
    return tuple((c << 3) | (c >> 2) for c in ((value >> offset) & 31 for offset in (0, 5, 10)))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_SNAIL_WEST"),
                     "Set XSHARP_TEST_X2_SNAIL_WEST to the paired BSNES wall capture")
class SnailWestWall(unittest.TestCase):
    def setUp(self):
        self.root = Path(os.environ["XSHARP_TEST_X2_SNAIL_WEST"])

    def paired(self, name):
        data = (self.root / "normal" / name).read_bytes()
        self.assertEqual(data, (self.root / "paused" / name).read_bytes(), name)
        return data

    def test_consecutive_video_and_memory(self):
        video = hashlib.sha256()
        for frame in range(1, 2881):
            video.update(self.paired(f"{frame}.png"))
        self.assertEqual("c9ff1db686cef66d58119241f1d359976ce1574a8be9f5904d00c94a21f2446c",
                         video.hexdigest())
        for name, expected in (
            ("domains.csv", "8f0d1594c72a228933bc51c4b9c6a4a9d15368421e66c695ac7bdd35ad0079a7"),
            ("state.tsv", "1b533b04199674c34a6d40b1b00057fc965f5e717019b135e68ea106ea18036c"),
        ):
            self.assertEqual(expected, hashlib.sha256(self.paired(name)).hexdigest())
        self.assertEqual([b"902\t009761\t6\t0\t0\t0", b"936\t009779\t6\t3\t0\t0"],
                         self.paired("events.tsv").splitlines())
        self.assertEqual([1, 626, 631],
                         [int(line.split()[0]) for line in self.paired("tiles.tsv").splitlines()])
        names = {p.name for p in (self.root / "normal").glob("*.bin")}
        self.assertEqual(1508, len(names))
        self.assertEqual(names, {p.name for p in (self.root / "paused").glob("*.bin")})
        for name in sorted(names):
            self.paired(name)

    def test_first_volley_latches_before_the_player_changes_state(self):
        for frame in (2627, 2628):
            memory = self.paired(f"{frame}-WRAM.bin")
            active = [a for a in range(0x1318, 0x1518, 64) if memory[a] and memory[a+10] == 11]
            self.assertEqual([] if frame == 2627 else [0x1318, 0x1358, 0x1398], active)
        for frame, phase, mode, state, x, y in (
            (2655, 0, 0, 0, 5417, 676),
            (2656, 8, 0, 0, 5412, 677),
            (2657, 8, 2, 22, 5398, 687),
        ):
            memory = self.paired(f"{frame}-WRAM.bin")
            self.assertEqual((phase, mode, state), (memory[0x131A], memory[0x131B], memory[0x09DA]))
            self.assertEqual((x, y), (word(memory, 0x131D), word(memory, 0x1320)))
            self.assertEqual((5398, 687), (word(memory, 0x09DD), word(memory, 0x09E0)))
            self.assertEqual(16, memory[0x09FF])

    def test_outer_shots_stick_to_the_wall_and_retire_while_x_remains_trapped(self):
        # The wall transition and the eight-pixel snap happen on separate visits.
        for shot, start, y, moving_pose, vx, vy in (
            (0x1358, 2679, 659, 6, -768, -272),
            (0x1398, 2703, 630, 1, -512, -400),
        ):
            for age in range(-1, 28):
                frame = start + age
                with self.subTest(shot=shot, frame=frame):
                    memory = self.paired(f"{frame}-WRAM.bin")
                    self.assertEqual((5394 if age > 0 else 5402, y),
                                     (word(memory, shot+5), word(memory, shot+8)))
                    self.assertEqual((vx & 0xFFFF, vy & 0xFFFF),
                                     (word(memory, shot+26), word(memory, shot+28)))
                    if age == 27:
                        self.assertEqual(bytes(4), memory[shot:shot+4])
                        continue
                    expected = (1, 4 if age == 26 else 2, 6 if age >= 0 else 0, int(age > 0))
                    self.assertEqual(expected, tuple(memory[shot:shot+4]))
                    pose = moving_pose if age <= 0 else 17 if age < 4 else 18 if age < 9 else 19
                    self.assertEqual(pose, memory[shot+23] & 127)

        # Raw slices end at 2820. The paired actor log continues to frame 2880.
        records = self.paired("state.tsv").decode().splitlines()[2729:]
        self.assertEqual(151, len(records))
        for frame, line in enumerate(records, 2730):
            fields = line.split("\t")
            self.assertEqual((frame, 1, 0x1318), (int(fields[0]), int(fields[26]), int(fields[27].split(",")[0])))

    def locate(self, image, actor, camera, entries):
        # Other objects change X's slot even while both poses stay still.
        rows = tuple(p.entry for p in project("X2", image, [actor], camera, 0))
        self.assertTrue(rows)
        matches = [i for i, entry in enumerate(entries) if entry == replace(rows[0], slot=i)
                   and tuple(replace(row, slot=i+j) for j, row in enumerate(rows)) == entries[i:i+len(rows)]]
        self.assertEqual(1, len(matches))
        start, = matches
        return entries[start:start+len(rows)]

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
    def test_same_priority_trap_covers_the_player_in_oam_order(self):
        from PIL import Image

        image = load_game("X2")
        # Last display of each pair, poses, opaque ice, opaque X, exposed X.
        windows = (
            (2658, 7, 51, 208, 548, 368), (2660, 8, 51, 85, 548, 474),
            (2662, 9, 51, 30, 548, 525), (2664, 10, 51, 1076, 548, 2),
            (2665, 11, 51, 502, 548, 350), (2820, 11, 52, 502, 530, 339),
        )
        start = 2658
        for end, pose, x_pose, frozen, full, visible in windows:
            for frame in range(start, end+1):
                with self.subTest(display=frame):
                    memory = self.paired(f"{frame-1}-WRAM.bin")
                    camera = word(memory, 0x1E5D), word(memory, 0x1E60)
                    self.assertEqual((5376, 512), camera)
                    trap, player = (submission(memory, a) for a in (0x1318, 0x09D8))
                    self.assertEqual((48, pose, 72), (trap.group, trap.pose, trap.bias))
                    self.assertEqual((0, x_pose, 0), (player.group, player.pose, player.bias))
                    self.assertEqual((5398, 687), (trap.x, trap.y))
                    self.assertEqual((trap.x, trap.y), (player.x, player.y))
                    entries = tuple(unpack(self.paired(f"{frame}-OAM.bin")))
                    ice = self.locate(image, trap, camera, entries)
                    body = self.locate(image, player, camera, entries)
                    self.assertLess(ice[-1].slot, body[0].slot)
                    self.assertEqual({2}, {e.priority for e in ice + body})
                    vram = self.paired(f"{frame}-VRAM.bin")
                    cover, behind = colors(ice, vram), colors(body, vram)
                    exposed = behind.keys() - cover.keys()
                    self.assertEqual((frozen, full, visible), (len(cover), len(behind), len(exposed)))
                    if pose == 10:
                        self.assertEqual({(31, 187), (32, 188)}, exposed)
                    pixels = behind | cover
                    for row in {y for _, y in pixels}:
                        count, tiles = row_budget(entries, row)
                        self.assertLessEqual(count, 32)
                        self.assertLessEqual(tiles, 34)
                    palette = self.paired(f"{frame}-CGRAM.bin")
                    lookup = {i: rgb(word(palette, i*2)) for i in set(pixels.values())}
                    with Image.open(BytesIO(self.paired(f"{frame}.png"))) as screen:
                        bitmap = screen.convert("RGB")
                        self.assertEqual([], [xy for xy, i in pixels.items() if bitmap.getpixel(xy) != lookup[i]])
            start = end + 1

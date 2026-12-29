"""Neon Tiger. Compare the head, five trail readers and both projectile slots.

The CPU tests need only the local X3 USA image. The PPU checks also need
the private exports described in docs/parity/cloud-reviews/x3-worm-seeker.md.
"""
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
import test_x3_conveyors as terrain
from test_x3_miniboss_defeat import BODY, SEGMENTS, admit, before_hit, next_visit, scene


SHOTS = (0x1318, 0x1358)
SWEEP = "0af9f7487e58d875668992b562447ca228d25e9a46c964f172ee3a316ad77ef5"


def word(ram, i):
    return int.from_bytes(ram[i:i+2], "little")


def body_sweep(ram, turn):
    """Same normalized integer fields as the managed controller regression."""
    result = bytearray([ram[BODY+2], ram[BODY+54], turn])
    result.extend(ram[BODY+52:BODY+54])
    for slot in (BODY, *SEGMENTS):
        if ram[slot]:
            r = ram[slot:slot+64]
            result.extend((r[5], r[8], (r[9]-3) & 255, r[14], r[17] & 64, r[18], r[23], r[57], r[58]))
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class WormSeekerCartridge(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_both_rising_turns_and_all_trail_wraps(self):
        p = scene(self.image, 0x27)
        t = 0

        def step():
            nonlocal t
            t += 1
            next_visit(p, t)

        while t < 69:
            step()
            if p.byte(0x40):
                admit(p, step)
        self.assertEqual(0x0201, p.word(BODY))
        # Isolated enemy passes omit the rest of the game's RNG consumers.
        # This single seed selects the recording's two distinct rising turns.
        p.put(0x09D6, 525, 2)
        ram = bytearray(SEGMENTS[-1] + 64)
        digest = hashlib.sha256()
        for _ in range(1697):
            step()
            for addr in range(BODY, len(ram)):
                ram[addr] = p.byte(addr)
            digest.update(body_sweep(ram, p.byte(0x7FCFFE)))
        self.assertEqual(SWEEP, digest.hexdigest())

    def test_projectile_scan_keeps_slot_queue_fraction_and_contact_position(self):
        p, *_ = before_hit(self.image, 0x27)
        for slot, fx, fy, queue in [(SHOTS[0], 120, 204, 4), (SHOTS[1], 172, 248, 2)]:
            p.put(slot+4, fx)
            p.put(slot+7, fy)
            p.put(slot+18, queue)
        for t in range(139, 172):
            next_visit(p, t)
        self.assertEqual([0x11, 0x11], [p.byte(j+10) for j in SHOTS])
        self.assertEqual([0, 1], [p.byte(j+11) for j in SHOTS])

        def position(slot):
            return (p.word(slot+5)-2560, p.byte(slot+4), p.word(slot+8)-768, p.byte(slot+7),
                    p.word(slot+26), p.word(slot+28), p.byte(slot+43), p.byte(slot+54))

        for t in range(1, 372):
            p.d = 0
            for addr in range(0xE8, 0xEE):
                p.put(addr, 0)
            p.run(0x00D9B1, stop=(0x00D9BE,), limit=6000)
            self.assertEqual([4, 2], [p.byte(j+18) for j in SHOTS])
            pair = [position(j) for j in SHOTS]
            if t == 1:
                self.assertEqual([(176, 120, 67, 204, 0xFF20, 128, 0, 8),
                                  (176, 172, 67, 248, 0xFF20, 128, 0, 8)], pair)
            if t == 34:
                self.assertEqual([(147, 152, 191, 140, 224, 1984, 6, 7),
                                  (147, 204, 191, 184, 0xFF20, 1488, 6, 7)], pair)
            if t == 35:
                self.assertEqual([(148, 120, 184, 12, 224, 1920, 0, 7),
                                  (146, 236, 186, 40, 0xFF20, 1424, 0, 7)], pair)

            if t == 134:
                self.assertEqual((235, 24, 94, 12, 0xFF20, 0xFDC0, 1, 5), pair[0])
            if t == 370:
                self.assertEqual(4, p.byte(SHOTS[0]+1))
                self.assertEqual((28, 152, 191, 140, 0xFF20, 1600, 6, 0), pair[0])
        self.assertEqual(0, p.word(SHOTS[0]))

    def test_flags_only_miss_returns_the_saved_y_zero_flag(self):
        fixture = terrain.X3ConveyorTerrain()
        fixture.image = self.image
        for y, old, x0, y0, expected in [
                (94, 92, 240, 80, (1, 1, 1)), (94, 92, 240, 96, (1, 1, 3)),
                (94, 96, 240, 80, (1, 1, 1)), (94, 92, 224, 96, (4, 1, 3)),
                (94, 96, 224, 80, (8, 1, 3)), (0, 0, 240, 0, (5, 3, 1))]:
            p = fixture.prepare_terrain(0xD2C7, 235, y, 234, old, [(x0, y0, 0x33)], airborne=True)
            j = p.d
            p.put(j+28, 0xFF00 if y >= old else 0x0100, 2)
            p.run(0x04C0E6, limit=2200)
            self.assertEqual((235, y), (p.word(j+5), p.word(j+8)))
            self.assertEqual(expected, (p.byte(j+43), p.trace.count(0x04C4F7) + p.trace.count(0x04C3B3),
                                        p.trace.count(0x04C24E)))


def parts(image):
    result = []
    for index in range(18):
        address = int.from_bytes(read(image, 0x0D996E + index*3, 3), "little")
        count = read(image, address, 1)[0]
        result.append(list(struct.iter_unpack("<BbbB", read(image, address+1, count*4))))
    return result


def expected_pieces(ram, poses):
    # $00:D9BB precedes $00:D9C8. Equal queues preserve that submission
    # order, then the order of the pieces within each object's assembly.
    actors = [j for j in (*range(0x1318, 0x1518, 64), BODY, *SEGMENTS)
              if ram[j] and ram[j+10] in (0x11, 0x27) and ram[j+14] == 0x81]
    for j in sorted(actors, key=lambda addr: ram[addr+18]):
        x = word(ram, j+5) - word(ram, 0x1E5D)
        y = word(ram, j+8) - word(ram, 0x1E60)
        attribute = ram[j+17]
        for flags, dx, dy, tile in poses[ram[j+23]]:
            size = 16 if flags & 32 else 8
            px = x + (-dx-size if attribute & 64 else dx)
            if -size < y + dy < 224:
                yield px, y + dy, tile, (attribute >> 1) & 7, (flags ^ attribute) >> 6, size


def actual_pieces(oam):
    for n in range(128):
        x, y, tile, attr = oam[4*n:4*n+4]
        if 224 <= y <= 240 or attr & 0x3F not in (0x21, 0x29):
            continue
        flags = (oam[512+n//4] >> (2 * (n % 4))) & 3
        yield (x-256*(flags & 1), y-256 if y > 240 else y, tile,
               (attr >> 1) & 7, attr >> 6, 16 if flags & 2 else 8)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_NEON_TIGER") and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires private Neon Tiger recordings and X3 USA")
class WormSeekerRecording(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.root = Path(os.environ["XSHARP_TEST_NEON_TIGER"])
        cls.poses = parts(load_game("X3"))

    def data(self, i, domain="WRAM", run=55):
        return (self.root / f"tiger{run}" / f"{i}-{domain}.bin").read_bytes()

    def test_control_and_room_release(self):
        for i, clock, tile, action in [(22495, 60, 1, 30), (22554, 1, 1, 30), (22555, 0, 3, 30),
                                       (22575, 0, 3, 30), (22576, 1, 3, 0)]:
            r = self.data(i)
            self.assertEqual((clock, tile, action, 1), (r[BODY+57], r[0x1F18], r[0x9DA], r[0x1F5F]))
        self.assertEqual([2]*19 + [0], [self.data(i)[0x40] for i in range(22555, 22575)])
        self.assertEqual([0]*9 + [129], [self.data(i)[BODY+14] for i in range(22575, 22585)])
        digest = hashlib.sha256()
        for i in range(22576, 24273):
            digest.update(body_sweep(self.data(i), self.data(i, "TRAIL")[-2]))
        self.assertEqual(SWEEP, digest.hexdigest())
        visits = 0
        clock = self.data(24273)[0x9CC]
        for i in range(24273, 25125):
            r = self.data(i)
            visits += clock != r[0x9CC]
            clock = r[0x9CC]
            self.assertEqual(int(i < 25124), r[0x1F5F], i)
            self.assertEqual([int(visits < 582)]*5, [r[s] for s in SEGMENTS], i)
            if visits >= 32:
                self.assertEqual((2762, 943), (word(r, 0x9DD), word(r, 0x9E0)), i)
            if visits >= 93:
                self.assertEqual(30, r[0x9DA], i)
        self.assertEqual(674, visits)
        self.assertEqual(0, self.data(25125)[0x9DA])

    def test_obj_packing_and_repeated_frames(self):
        for run, last, counts in [(31, 23427, (27288, 34)), (55, 24955, (58834, 100))]:
            packed = held = 0
            for i in range(22576, last + 1):
                ram = self.data(i-1, run=run)
                oam = self.data(i, "OAM", run)
                if self.data(i, run=run)[0x9CC] == ram[0x9CC]:
                    self.assertEqual(self.data(i-1, "OAM", run), oam, (run, i))
                    ram = self.data(i-2, run=run)
                    held += 1
                actual = list(actual_pieces(oam))
                self.assertEqual(list(expected_pieces(ram, self.poses)), actual, (run, i))
                packed += len(actual)
            self.assertEqual(counts, (packed, held))

    def test_cgram_and_vram_composite_digests(self):
        # Decode independently of the resource writer. The first link has
        # five source pages. All other pieces use the resident tiles.
        ranges = [
            (0, 2, "0f7d74ad37ba898ca3920f59e9a1ec06ca69337987f3636b358e2e259b6f189f"),
            (2, 7, "4c402ca0d9b060a20348fa046222419c399a91cc26948f747c58eff0ffd5922e"),
            (7, 18, "513aee072114075e6a1f6b3ee50427da2a4e6f3013d529ff723b0220c0ca21a7"),
            (18, 21, "0decc66c5bf8f6510fe9d6d89b8df8be7d8b2a59872770f9b784080a5259c0c6"),
        ]
        for start, end, expected in ranges:
            digest = hashlib.sha256()
            for frame in range(start, end):
                pose = frame if frame < 18 else (0, 1, 17)[frame-18]
                palette = 4 if frame < 18 else 0
                index = {2: 22800, 3: 22740, 4: 22710, 5: 22650, 6: 22980}.get(pose, 22710)
                vram = self.data(index, "VRAM", 31)
                colors = self.data(index, "CGRAM", 31)
                pixels = bytearray(96*96*4)
                for flags, dx, dy, tile in reversed(self.poses[pose]):
                    size = 16 if flags & 32 else 8
                    for y in range(size):
                        sy = size-1-y if flags & 128 else y
                        for x in range(size):
                            sx = size-1-x if flags & 64 else x
                            cell = ((tile + sy//8*16) & 240) | ((tile + sx//8) & 15)
                            row = 0xE000 + cell*32 + (sy % 8)*2
                            value = sum(((vram[row+k] >> (7-sx % 8)) & 1) << n
                                        for n, k in enumerate((0, 1, 16, 17)))
                            if value:
                                rgb = word(colors, 0x100 + palette*32 + 2*value)
                                at = 4*((48+dy+y)*96 + 48+dx+x)
                                pixels[at:at+4] = bytes([((rgb >> 10) & 31)*8, ((rgb >> 5) & 31)*8,
                                                       (rgb & 31)*8, 255])
                digest.update(pixels)
            self.assertEqual(expected, digest.hexdigest())

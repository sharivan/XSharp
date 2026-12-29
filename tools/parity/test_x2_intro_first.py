"""Optional B160 command checks. See b160-x2-intro-first.md for the separate cold run."""
from collections import Counter
from copy import deepcopy
from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from managed_x2_intro_first import commands
import native_x2_intro_first as n
from test_x2_intro_arrival import POINTS, pair

MANAGED = __name__ == "__main__" and sys.argv[1:] == ["--managed"]
REPLAY = MANAGED or (__name__ == "__main__" and sys.argv[1:] == ["--replay"])
SEQUENCE = [0] + [i for i in range(1, 12) for _ in range(2)] + [12]*10 + ([13]*8+[12]*8)*6 + [12]


def wanted(bits):
    rows = [(0xB08, 94), (0xB28, 95), (0xAE8, 93)]
    return [(slot, group) for (slot, group), bit in zip(rows, (4, 8, 2)) if bits & bit] + [
        (n.PLAYER, 24 if bits & 1 else 0)]


@unittest.skipUnless(REPLAY, "Use --replay or --managed with the X2 USA revision")
class IntroFirst(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.base = n.entry(cls.image)
        cls.route = tuple(n.opening(cls.base))

    def test_only_checkpoint_zero_scrolls_past_the_opening(self):
        for cp in (None, 0, 1, 2):
            if cp is None:
                p, rows = deepcopy(self.base), self.route
            else:
                p = n.retry(self.base, cp)
                rows = tuple(n.opening(p))
            self.assertEqual(len(rows), 164)
            if cp == 0:
                self.assertEqual(rows, self.route)
            self.assertEqual([r.delay for r in rows], list(range(32, 0, -1))+[0]*132)
            self.assertEqual([i for i,r in enumerate(rows, 1) if r.ready], list(range(34, 164)))
            self.assertEqual([r.pose for r in rows if r.ready], SEQUENCE)
            self.assertEqual([i for i,r in enumerate(rows, 1) if r.slots], list(range(34, 164 if cp else 43)))
            anchor = POINTS[cp or 0][2:]
            for visit, r in enumerate(rows, 1):
                self.assertEqual(r.camera, anchor if cp else (4*(visit-1), 512))
                if r.ready:
                    x, y = anchor if cp else (r.camera[0]-4, 512)
                    expected_gate = 0xD87E if cp or visit <= 42 else 0xD879
                    self.assertEqual(r.admission, ((0xD859, x, y), (expected_gate, x, y)))
                for s in r.slots:
                    self.assertEqual((s.owner, s.x, s.y, s.group, s.bias, s.attr),
                                     (n.INITIAL, anchor[0]+128, anchor[1]+112, 25, 0, 50))
            parts = [p.entry for r in rows for p in r.project(self.image)]
            if cp:
                self.assertEqual((parts[0].x, parts[0].y), (108, 109))
                self.assertEqual((parts[1].x, parts[1].y), (108, 111))
            else:
                self.assertEqual((len(parts), max(e.x+e.side-1 for e in parts)), (25, -17))
            n.play(p)
            n.play(p)
            self.assertEqual(p.word(n.PLAYER+2), 0x222 if cp else 0x25A)
            self.assertEqual(pair(p), [] if cp else [(n.BIKE, 0, 668, 659), (n.PARTNER, 1, 612, 649)])

    def test_all_synthetic_loadouts_at_the_first_mount(self):
        for bits in range(16):
            p = deepcopy(self.base)
            self.assertEqual(p.byte(0x1FD0), 0)
            p.put(0x1FD0, bits)
            n.play(p)
            self.assertIn(0x8C335, p.trace)
            self.assertIn(0x8C339, p.trace)
            self.assertNotIn(0x8B97C, p.trace)
            self.assertEqual(0x8C344 in p.trace, bool(bits & 1))
            active = n.observe(p)
            self.assertEqual(p.trace.count(0x182FA), (bits >> 1).bit_count())
            self.assertEqual([(r.owner, r.group) for r in active.slots], [*wanted(bits), (n.BIKE, 34)])
            for r in active.slots[:-1]:
                self.assertEqual((r.x, r.y, r.pose, r.attr, r.bias), (668, 659, 104, 98, 0))
            self.assertEqual(active.slots[-1].pose, 128)


    def test_three_equipped_rider_poses_through_the_dismount_preparation(self):
        p = deepcopy(self.base)
        p.put(0x1FD0, 15)
        targets = {
            1: (104, (668,659), (0x2CA600,384), (0x2CA780,320), (102,109,44,158)),
            465: (106, (3438,660), (0x2CAB80,480), (0x2CAD60,256), (121,110,48,137)),
            473: (105, (3478,660), (0x2CA8C0,448), (0x2CAA80,256), (125,110,32,139)),
        }
        for t in range(475):
            if t not in targets:
                n.play(p)
                if t in (2, 466, 474):
                    self.assertEqual(p.word(0xA4), 0)
                continue
            pose, position, first, second, front = targets[t]
            row = n.observe(p)
            self.assertIn(0x8A89D, p.trace)
            self.assertEqual((p.byte(0x1FD0), p.trace.count(0x182FA)), (15, 3))
            slots = [r for r in row.slots if r.owner in n.LAYERS]
            self.assertEqual([(r.owner, r.group) for r in slots], wanted(15))
            self.assertTrue(all((s.x, s.y) == position and (s.pose, s.attr, s.bias) == (pose, 98, 0)
                                for s in slots))
            self.assertEqual(p.word(0xA4), 16)
            tiles = bytearray(65536)
            for addr, dest, (source, count) in ((0x500, 0x6000, first), (0x508, 0x6100, second)):
                self.assertEqual((p.byte(addr), p.word(addr+1), p.word(addr+3),
                                  p.byte(addr+7) << 16 | p.word(addr+5)), (128, dest, count, source))
                tiles[dest*2:dest*2+count] = n.read(self.image, source, count)
            self.assertEqual(tiles, n.load_tiles(self.image, pose))
            # Use an unclipped center and only these four records to isolate
            # component coverage from stage particles and the first left crop.
            taken = set()
            counts = []
            for s in slots:
                dots = n.mask(self.image, tiles, s.group, pose, s.attr)
                counts.append(len(dots-taken))
                taken.update(dots)
            self.assertEqual(tuple(counts), front)
            helmet = n.mask(self.image, tiles, 24, pose)
            ordinary = n.mask(self.image, tiles, 0, pose)
            self.assertEqual(len(helmet ^ ordinary), 7)


@unittest.skipUnless(MANAGED, "Use --managed with both local X2 projections")
class ManagedIntro(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")
        cls.obs = list(commands(os.environ["XSHARP_TEST_CLOCK_BUILD"], banked=True))
        cls.empty = list(commands(os.environ["XSHARP_TEST_CLOCK_EMPTY"], banked=False))

    def test_crop_and_horizontal_transform_are_independent(self):
        cuts = {(row[0], row[1]): row[2:] for tag, row in self.obs if tag == "CUT"}
        self.assertEqual(len(cuts), 35)
        for plane, group, resource, poses in ((0, 0, None, n.ANGLES), (1, 34, 0x23, range(14)),
                                              (2, 39, 0x26, range(14))):
            vram = n.bike_tiles(self.image, resource) if plane else None
            for idx, pose in enumerate(poses):
                if not plane:
                    vram = n.load_tiles(self.image, pose)
                points = n.mask(self.image, vram, group, pose)
                width, height, ox, oy, count, digest = cuts[plane, idx]
                self.assertEqual(len(points), count, (plane, pose))
                mask = bytes((x-ox, y-oy) in points for y in range(height) for x in range(width))
                self.assertEqual(sha256(mask).hexdigest().upper(), digest, (plane, pose))
                if plane == 0:
                    right = n.mask(self.image, vram, group, pose, 0x62)
                    self.assertEqual({(-x-1, y) for x, y in points}, right)
                    self.assertNotEqual(points, right)
                    if pose == 104:
                        self.assertEqual((sum(x >= -8 for x,y in points), sum(x >= -8 for x,y in right)),
                                         (391, 287))
        for mask in (0, 15):
            players = {row[1]: row[2:] for tag, row in self.obs if tag == "PLAYER" and row[0] == mask}
            self.assertEqual(list(players), list(range(692)))
            draws = [row for tag, row in self.obs if tag == "DRAW" and row[0] == mask]
            torso = [row for row in draws if row[2] == n.PLAYER]
            self.assertEqual([r[1] for r in torso], list(range(1, 691)))
            self.assertEqual(Counter(r[5] for r in torso), {0:464, 1:8, 2:55, 3:4, 4:4, 5:35, 6:120})
            for row in torso:
                tick, slot, cell, plane, idx, x, y, w, h, *matrix = row[1:]
                px, py, cx, cy, default, facing, auto, mirror, base, equip, lock, land, signal, bits = players[tick]
                self.assertEqual((default, facing, auto, mirror), (4, 4, 1, 0))
                self.assertEqual((cell, plane, base, equip, bits), (-1, 0, idx, 0, mask))
                self.assertEqual((w, h, px-cx-x, py-cy-y), cuts[plane, idx][:4])
                self.assertEqual(matrix, [1, 0, 1, 0])
                self.assertEqual((lock, land, signal), (1, int(tick >= 570), int(tick >= 555)))
            self.assertEqual(players[691][8:11], (-1, 0, 0))
            vehicle = [row for row in draws if row[4] == 1]
            self.assertEqual([r[1] for r in vehicle], list(range(1, 556)))
            self.assertTrue(all(r[-4] == -1 for r in vehicle))

    def test_ready_in_both_managed_passes(self):
        for mask in (0, 15):
            ready = [row[1:] for tag, row in self.obs if tag == "READY" and row[0] == mask]
            self.assertEqual([(v, t, x, y) for v, t, x, y, *_ in ready],
                             [(v, 164-v, 4*(v-1), 512) for v in range(1, 165)])
            for owner, start, end in ((n.INITIAL, 34, 163), (n.BIKE, 604, 691)):
                sparks = [row[1] for tag, row in self.obs
                          if tag == "SPARK" and row[0] == mask and row[2] == owner]
                self.assertEqual(sparks, [start]*4)
                letters = [row for tag, row in self.obs
                           if tag == "DRAW" and row[0] == mask and row[2] == owner and row[3] > 0]
                self.assertEqual([(r[1], r[3]) for r in letters],
                                 [(i, SEQUENCE[i-start]) for i in range(start, end+1)
                                  if 1 <= SEQUENCE[i-start] <= 12])
                self.assertTrue(all(r[6:8] == (108, 107) for r in letters))
        self.assertEqual([row for tag, row in self.obs if tag == "RETRY"],
                         [(i, *POINTS[i], 1, 1) for i in (1, 2)])

    def test_individual_flags_do_not_change_managed_rider(self):
        # Logical order of armor flags in GameManager differs from the ROM.
        flags = {0:0, 1:1, 2:4, 4:2, 8:8, 15:15}
        for bits, actual in flags.items():
            row, = [row for tag, row in self.obs if tag == "PLAYER" and row[:2] == (bits, 1)]
            self.assertEqual(row[-1], actual)
            self.assertEqual(row[10:12], (0, 0))
            torso = [row[3:] for tag, row in self.obs if tag == "DRAW" and row[:3] == (bits, 1, n.PLAYER)]
            self.assertEqual(torso, [(-1, 0, 0, 0, 118, 25, 40, 1, 0, 1, 0)])
        self.assertEqual([row for tag, row in self.empty if tag == "EMPTY"],
                         [(1, "NullReferenceException"), (2, "NullReferenceException")])
        self.assertFalse(any(tag == "DRAW" and row[2] == n.PLAYER for tag, row in self.empty))


if __name__ == "__main__":
    if REPLAY:
        sys.argv[1:] = []
    unittest.main()

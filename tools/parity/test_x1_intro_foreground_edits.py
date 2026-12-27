"""Check the type-2 slot sequence in the original first and second Bee captures."""
import unittest

from test_x1_intro_buster_clocks import CAPTURES, captures


def point(record):
    return tuple(int.from_bytes(record[k:k+2], 'little') for k in (5, 8))


@unittest.skipUnless(CAPTURES, 'Requires all seven numbered Intro WRAM captures')
class X1IntroEditTests(unittest.TestCase):
    def test_both_sources_release_before_the_edit_finishes(self):
        occupied, visits, releases = [], 0, 0
        for clip, scene in captures():
            for start in range(8192, len(scene), 8192):
                for address in range(0x1D08, 0x1E08, 16):
                    offset = start + address
                    slot = scene[offset:offset+16]
                    prior = scene[offset-8192:offset-8192+16]
                    if not slot[0] or slot[10] != 0x1B:
                        if prior[0] and prior[10] == 0x1B:
                            self.assertEqual(bytes(4), slot[:4])
                            self.assertEqual(bytes(2), slot[14:16])
                            self.assertEqual(prior[4:14], slot[4:14])
                            self.assertNotEqual(scene[start+0xB9C], scene[start-8192+0xB9C])
                            releases += 1
                        continue
                    self.assertEqual((1, 1, 0), (slot[0], slot[1], slot[11]))
                    self.assertIn(slot[12], (1, 2))
                    owner, dx, dy = (0x1628, 112, 24) if slot[12] == 1 else (0xE68, 68, 32)
                    old = scene[start+owner:start+owner+16]
                    self.assertEqual(0, old[0])
                    x, y = point(old)
                    self.assertEqual((x - dx, y - dy), point(slot))
                    self.assertEqual((prior[4], prior[7], prior[13]), (slot[4], slot[7], slot[13]))
                    if prior[0]:
                        self.assertEqual(slot, prior)
                        self.assertEqual(scene[start+0xB9C], scene[start-8192+0xB9C])
                    else:
                        self.assertEqual(0, prior[1])
                        self.assertTrue(all(scene[start+other] or scene[start+other+1]
                                            for other in range(0x1D08, address, 16)))
                        visits += 1
                    occupied.append((clip, start // 8192, address, slot[12]))
        self.assertEqual((4, 4), (visits, releases))
        self.assertEqual([(0, 2386, 0x1D28, 1), (0, 2411, 0x1D28, 2),
                          (1, 659, 0x1D38, 1), (1, 660, 0x1D38, 1), (1, 685, 0x1D38, 2)], occupied)

    def test_the_last_camera_axis_survives_slot_reuse(self):
        from x1_intro_locks import REGIONS
        retired = []
        for clip, scene in captures():
            for start in range(8192, len(scene), 8192):
                for address in range(0x1D08, 0x1E08, 16):
                    offset = start + address
                    old = scene[offset-8192:offset-8192+16]
                    if old[0] == 0 or old[1] != 2 or old[10] != 0 or scene[offset]:
                        continue
                    record = scene[offset:offset+16]
                    pointer, left, right, top, bottom, _ = REGIONS[old[11]]
                    x = int.from_bytes(scene[start+0x1E4D:start+0x1E4F], 'little')
                    y = int.from_bytes(scene[start+0x1E50:start+0x1E52], 'little')
                    if right < x-64 or left >= x+320:
                        scroll = x
                    else:
                        self.assertTrue(bottom < y-64 or top >= y+320)
                        scroll = y
                    words = tuple(int.from_bytes(record[k:k+2], 'little') for k in (4, 6, 8))
                    self.assertEqual((pointer, (scroll+320) & 0xFFFF, (scroll-64) & 0xFFFF), words)
                    self.assertEqual(old[10:14], record[10:14])
                    self.assertEqual(bytes(6), bytes(record[:4]) + bytes(record[14:]))
                    retired.append((clip, start // 8192, old[11]))
        self.assertEqual([(1, 15, 0), (1, 33, 1), (2, 94, 2), (2, 138, 3)], retired)

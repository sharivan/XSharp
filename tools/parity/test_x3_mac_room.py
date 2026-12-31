"""B361. Distinguish the Mac foreground transfer from object and palette requests."""
import os
import unittest

import native_x3_mac_room as room
import x3_mac_room_loader


class Character(unittest.TestCase):
    def test_four_planes_and_both_corners(self):
        buf = bytearray(32)
        buf[0] = 0x80
        buf[1] = 0x40
        buf[16] = 0x20
        buf[17] = 0x10
        buf[14] = buf[15] = buf[30] = buf[31] = 1
        rows = room.decode(buf)
        self.assertEqual(rows[0], (1, 2, 4, 8, 0, 0, 0, 0))
        self.assertEqual(rows[-1], (0, 0, 0, 0, 0, 0, 0, 15))
        self.assertEqual(sum(map(sum, rows)), 30)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the pinned X3 USA image")
class MacRoom(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.r = room.measure(room.asm.load_game("X3"))

    def test_post_ceiling_release_and_complete_upload(self):
        jobs, released, parts = self.r["cpu"]
        self.assertEqual(jobs, [(1, 20, 16, 0xB1FC, 20), (21, 28, 32, 0xB5CC, 8)])
        self.assertEqual(released, 82)
        self.assertEqual(len(parts), 7)
        self.assertEqual(parts[0], (128, 0x4000, 1024, 0, 127))
        self.assertEqual(parts[-1], (128, 0x4C00, 352, 6144, 127))
        self.assertEqual(sum(row[2] for row in parts), 6496)
        self.assertEqual(len(set(self.r["windows"])), 3)

    def test_static_palette_and_animation_sources(self):
        self.assertEqual(self.r["palette"], (0x06A239, ((0x0CBC80, 0x03C0), (0x0CBC60, 0x03E0))))
        self.assertEqual(self.r["animations"], ((122, 15), (106, 10)))
        self.assertEqual(self.r["comparison"].counts["palette"], 24192)

    def test_camera_reveals_the_gap_before_the_next_object_job(self):
        jobs, rows, maps = self.r["door"]
        self.assertEqual(jobs, [(258, 260, 16, 0xB1FC, 3), (261, 266, 16, 0xB1FC, 6)])
        self.assertEqual(maps, [(0, ()), (18, ((144, 1, 4), (160, 2, 138), (176, 3, 5))), (258, ())])
        self.assertEqual([rows[i][:3] for i in (76, 77, 100, 167, 168, 176)],
                         [(5902, 6120, 0), (5905, 6120, 145), (5961, 6131, 7638),
                          (6126, 6161, 30458), (6128, 6162, 30752), (6144, 6165, 30752)])
        self.assertTrue(all(r[2] == 30752 for r in rows[168:]))
        self.assertEqual([rows[i][3] for i in (257, 258, 261)], [4, 5, 13])
        self.assertEqual(rows[326][-2:], (0, 0))
        self.assertEqual(rows[327][-2:], (0x0162, 0x014C))

    def test_static_character_and_opacity_counts(self):
        c = self.r["comparison"]
        self.assertEqual(c.rows, {3: 4, 6: 378, 7: 136})
        self.assertEqual(c.bounds, (32, 191))
        self.assertEqual(c.counts, dict(all=1024, affected=518, high=0, opaque=33152, indices=30752,
                                        opacity=5757, static_colors=30752, palette=24192, later=31573))
        self.assertEqual(c.columns[:16], (0,)*16)
        self.assertEqual(c.columns[-16:], (0,)*16)
        self.assertEqual(sum(c.columns), 30752)

    def test_package_deduplication_and_other_uses(self):
        self.assertEqual(self.r["selectors"], (list(range(7)), [0, 2], list(range(8))))
        c = self.r["comparison"]
        self.assertEqual((c.character_slots, c.splits), (183, 11))
        self.assertEqual(c.shared, ((0, 0), (418, 992), (424, 5), (558, 978)))
        fg, bg = self.r["regions"]
        self.assertEqual((len(fg), fg[1, 1], fg[24, 2], fg[27, 2]), (19, 96, 518, 518))
        self.assertEqual(bg, {(14, 5): 207, (15, 5): 207})

    @unittest.skipUnless(os.environ.get("XSHARP_MAC_ROOM_DOTNET"), "Optional managed .NET 9 loader")
    def test_managed_decoder_for_all_three_bank_selections(self):
        sizes = x3_mac_room_loader.check(os.environ["XSHARP_MAC_ROOM_DOTNET"], self.r["windows"])
        self.assertEqual(sizes, (6496, 6496, 6496))

    def test_public_report(self):
        self.assertEqual(room.DEST.read_text(encoding="utf-8"), room.render(self.r))


if __name__ == "__main__":
    unittest.main()

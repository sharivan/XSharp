"""ENG-20261229-07. Keep CPU packing, OBJ selection and BG priority separate."""

from dataclasses import replace
import os
import unittest

from native_obj_order import Entry, Submission, address, ink, mode1_winner, overflow_pixels, project, samples, unpack


def planes():
    # Distinct artificial colors at x=0 and x=1. The second object has
    # greater tile priority and a different palette but a later OAM index.
    oam = bytearray(544)
    oam[1:512:4] = bytes([0xF0])*128
    oam[0:8] = bytes((0, 10, 1, 0x12, 0, 10, 2, 0x34))
    vram = bytearray(65536)
    vram[0xC020] = 0x80
    vram[0xC041] = 0xC0
    return oam, vram


class ObjectOrder(unittest.TestCase):
    def test_pick_opaque_obj_before_interleaving_the_backgrounds(self):
        from linux_x2_emitter import point_owner
        oam, vram = planes()
        hits = samples(oam, vram, 0, 10)
        self.assertEqual([(e.slot, e.priority, i) for e, i in hits], [(0, 1, 145), (1, 3, 162)])
        for x, first in ((0, (0, 145)), (1, (1, 162))):
            owner = point_owner(oam, vram, x, 10)
            self.assertEqual((owner[0], owner[-1]), first)
            e, i = samples(oam, vram, x, 10)[0]
            self.assertEqual((e.slot, i), first)
        self.assertEqual(samples(oam, vram, 2, 10), ())
        self.assertEqual(mode1_winner(9, hits[0][0], {1: False}), "BG1L")
        self.assertEqual(mode1_winner(9, hits[1][0], {1: False}), "OBJ3")
        oam[7] = 0x14
        tied = samples(oam, vram, 0, 10)
        self.assertEqual([(e.priority, i) for e, i in tied], [(1, 145), (1, 162)])
        oam[0:4], oam[4:8] = oam[4:8], oam[0:4]
        self.assertEqual([i for _, i in samples(oam, vram, 0, 10)], [162, 145])

    def test_x_sign_wrapped_y_table_boundary_and_two_axis_mirror(self):
        oam, vram = planes()
        oam[16:20] = bytes((0xFF, 0xFF, 0xFF, 0xE1))
        oam[513] = 3
        entry = unpack(oam)[4]
        self.assertEqual(entry, Entry(4, -1, 255, 255, 0xE1, 16))
        # Local (1,1) becomes (14,14). Both tile nibbles wrap to zero.
        vram[0xE01D] = 0x02
        self.assertEqual(ink(entry, vram, 0, 0), 136)
        self.assertEqual(ink(replace(entry, attr=1), vram, 0, 0), 0)
        self.assertEqual(ink(entry, vram, 15, 0), 0)
        self.assertRaises(ValueError, unpack, bytes(543))

    def test_time_over_counts_transparent_columns_in_screen_order(self):
        _, vram = planes()
        front = Entry(0, 0, 10, 1, 0x12, 16)
        behind = Entry(1, 0, 10, 2, 0x34, 8)
        blank = [Entry(i, 16, 10, 0x20, 0, 16) for i in range(2, 18)]
        # 33 columns after the front OBJ. Only its left half is fetched.
        self.assertEqual(overflow_pixels([front, behind, *blank], vram, 10),
                         {8: (146, 0), 9: (146, 0)})
        self.assertEqual(overflow_pixels([replace(front, attr=0x52), behind, *blank], vram, 10),
                         {15: (145, 0)})
        # A completely clipped tile normally costs nothing. -256 still
        # fetches it, so the opaque pixels underneath become visible.
        clipped = Entry(18, -8, 10, 0, 0, 8)
        self.assertEqual(overflow_pixels([front, behind, *blank, clipped], vram, 10)[8], (146, 0))
        self.assertEqual(overflow_pixels([front, behind, *blank, replace(clipped, x=-256)], vram, 10)[0],
                         (145, 162))

    def test_range_over_rejects_the_33rd_object_before_fetching(self):
        _, vram = planes()
        blank = [Entry(i, 16, 10, 0, 0, 8) for i in range(32)]
        last = Entry(32, 0, 10, 1, 0x12, 8)
        self.assertEqual(overflow_pixels([*blank, last], vram, 10), {0: (145, 0)})

    def test_mode_one_and_foreground_priority(self):
        e = Entry(0, 0, 0, 0, 0x20, 8)
        self.assertEqual(mode1_winner(9, e, {1: False, 2: True}), "BG2H")
        self.assertEqual(mode1_winner(9, e, {1: True, 2: True}), "BG1H")
        self.assertEqual(mode1_winner(9, e, {1: False, 2: False}), "OBJ2")
        self.assertEqual(mode1_winner(9, e, {3: True}), "BG3H")
        self.assertEqual(mode1_winner(1, e, {3: True}), "OBJ2")
        self.assertEqual(mode1_winner(9, None, {}), "backdrop")
        self.assertRaises(ValueError, samples, bytes(544), bytes(65536), 0, 0)

    def test_cpu_and_device_clipping_control(self):
        from native_cx4_segments import SegmentProbe
        from native_sprite_assemblies import asm, probe
        games = [g for g in ("X1", "X2", "X3") if os.environ.get("XSHARP_TEST_ROM_"+g)]
        if not games:
            self.skipTest("Set one or more original image paths")
        for game in games:
            image = asm.load_game(game)
            for x, y, attr in ((112, 112, 0x23), (112, 112, 0xE3), (292, 112, 0x63),
                               (112, 247, 0x23), (0, 0, 0xE3), (112, 400, 0xE3)):
                with self.subTest(game=game, x=x, y=y, attr=attr):
                    actor = Submission(0xD98, 4, x, y, attr, 0, 0x80, 0xFA, 0xFB)
                    expected = project(game, image, [actor], (3, 4), 0)
                    cpu = probe(game, image, 0, actor.pose, address(game, image, actor), attr=attr,
                                x=x, y=y, tile=actor.bias, dy=actor.dy)
                    if game == "X1":
                        data = bytearray(cpu.byte(0x700+i) for i in range(544))
                        n = cpu.byte(0xE4)
                        if n % 4:
                            data[512+n//4] = cpu.byte(0xE6) >> (2*(4-n % 4))
                    else:
                        unit = SegmentProbe(image, None)
                        for at, val in cpu.writes:
                            if 0x6000 <= at & 0xFFFF < 0x6C00:
                                unit.data[at & 0xFFF] = val
                        unit.data[0x621], unit.data[0x623] = 3, 4
                        unit.run(0, limit=80000)
                        n = unit.hits[0x96]
                        data = unit.data[:544]
                    self.assertEqual(n, len(expected))
                    self.assertEqual(unpack(data)[:n], tuple(p.entry for p in expected))
                    if x == 292:
                        self.assertEqual(n, 0 if game == "X1" else 8)


if __name__ == "__main__":
    unittest.main()

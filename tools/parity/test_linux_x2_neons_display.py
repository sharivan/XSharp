"""P01. Native presentation provenance and optional paired Moth references."""
import importlib.util
import os
from pathlib import Path
import unittest

import linux_x2_neons_display as check


class Presentation(unittest.TestCase):
    def test_the_observer_preserves_the_last_input_and_final_display(self):
        text = check.script(Path("/tmp/private-x2"), check.MODES[0])
        self.assertIn("local LAST = 917", text)
        self.assertEqual(text.count(" frame=i\n emu.frameadvance()"), 1)
        self.assertIn('store("queues","WRAM",8192)', text)
        self.assertIn('store("OAM","OAM",544)', text)
        self.assertIn('store("CGRAM","CGRAM",512)', text)
        self.assertIn('store("VRAM","VRAM",65536)', text)
        self.assertNotIn("memory.write", text)
        self.assertEqual(check.MODES, ("normal", "paused-a"))
        other = check.script(Path("/tmp/private-x2"), check.MODES[0], check.BURNER)
        self.assertEqual(other, text.replace("local LAST = 917", "local LAST = 797"))
        slope = check.script(Path("/tmp/private-x2"), check.MODES[0], check.MOVIES["slope"])
        self.assertEqual(slope, text.replace("local LAST = 917", "local LAST = 568"))

    def test_held_fields_only_receive_the_brightness_and_main_screen_masks(self):
        writes = [(0x2100, 128), (0x2100, 9), (0x212C, 23), (0x212D, 0)]
        self.assertEqual(check.video_registers(writes, False), 9)
        with self.assertRaises(ValueError):
            check.video_registers(writes, True)
        for idx, pair in enumerate(((0x2100, 0), (0x2100, 16), (0x212C, 7), (0x212D, 1))):
            with self.assertRaises(ValueError):
                check.video_registers(writes[:idx]+[pair]+writes[idx+1:], False)

    def test_empty_queues_still_need_both_command_boundaries(self):
        low = bytearray(8192)
        low[0xE4] = 16
        rows = [(0xD36D, 0, 0, 16), (0xD29D, 0, 0, 16)]
        self.assertEqual(check.command(b"", low, rows), ())
        for invalid in (rows[:1], rows[1:], rows[::-1], [rows[0], (0xD42A, 0, 0, 16), rows[1]]):
            with self.assertRaises(ValueError):
                check.command(b"", low, invalid)
        for address, value in ((0xE4, 32), (0xE8, 33), (0x9CC, 1)):
            low[address] = value
            with self.assertRaises(ValueError):
                check.command(b"", low, rows)
            low[address] = 16 if address == 0xE4 else 0

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_NEONS_VIDEO") and importlib.util.find_spec("PIL"),
                         "Set XSHARP_TEST_X2_NEONS_VIDEO with the private Neons captures and install Pillow")
    def test_private_paired_displays(self):
        folder = check.private(Path(os.environ["XSHARP_TEST_X2_NEONS_VIDEO"]))
        self.assertEqual(check.analyze(folder), dict(
            displays=918, posts=892, players=727, commands=892, records=4727, parts=24984,
            uploads=891, max_objects=24, max_tiles=28,
            rgb24="cb6cc685b8c1a540836297f38c40ba288265e55718a321a183bdca4e2488eed2",
            oam="6016a37a6296494b9dc3ac9b18264b35820c4a7add3c30d85398b92790a3ef2f",
            views="35b24719e094b02103c9d161ecb1eb5c3913f0d619fed5b145a74167addf6d4f"))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_BURNER_VIDEO") and importlib.util.find_spec("PIL"),
                         "Set XSHARP_TEST_X2_BURNER_VIDEO with the private Burner captures and install Pillow")
    def test_burner_paired_displays(self):
        folder = check.private(Path(os.environ["XSHARP_TEST_X2_BURNER_VIDEO"]))
        self.assertEqual(check.analyze(folder, series=check.BURNER), dict(
            displays=798, posts=774, players=609, commands=774, records=3665, parts=21088,
            uploads=773, max_objects=23, max_tiles=27,
            rgb24="621167209d3c4323d0f395e5558264bd37a7cad732f1a967508e579a2ca28154",
            oam="85184a374bd55508853782ecdb8c5a9a2c77231aff83bde959fa454dbb8b8912",
            views="bea4f6ab171a4af71c0f72b1963101ee4414ab26d7b499a7304bc2340fe2f111"))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_NEONS_VIDEO") and importlib.util.find_spec("compression"),
                         "Set XSHARP_TEST_X2_NEONS_VIDEO and use Python with compression.zstd")
    def test_original_cpu_writes_the_shadow_and_both_vram_queues(self):
        self.compare_cpu(check.NEONS, "XSHARP_TEST_X2_NEONS_VIDEO",
                         {0x08BE34: 155, 0x08BE4A: 152, 0x08C411: 2, 0x08C9B2: 58, 0x00AD86: 9, 0x29D2DA: 1},
                         {0x2C: 14, 0x2D: 180, 0x2E: 90, 0x2F: 72, 0x7F: 18},
                         {(False, False): 396, (False, True): 264, (True, False): 23, (True, True): 43})

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_BURNER_VIDEO") and importlib.util.find_spec("compression"),
                         "Set XSHARP_TEST_X2_BURNER_VIDEO and use Python with compression.zstd")
    def test_burner_shadow_and_both_vram_queues(self):
        self.compare_cpu(check.BURNER, "XSHARP_TEST_X2_BURNER_VIDEO",
                         {0x08BE34: 84, 0x08BE4A: 82, 0x08C411: 7, 0x08C9B2: 51, 0x00AD86: 4, 0x29D2DA: 1},
                         {0x2B: 64, 0x2C: 26, 0x2D: 130, 0x2E: 94, 0x7F: 9},
                         {(False, False): 373, (False, True): 161, (True, False): 62, (True, True): 12})

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_SLOPE_VIDEO") and importlib.util.find_spec("PIL"),
                         "Set XSHARP_TEST_X2_SLOPE_VIDEO with the private Slope captures and install Pillow")
    def test_slope_paired_displays_include_the_clipped_health_meter(self):
        folder = check.private(Path(os.environ["XSHARP_TEST_X2_SLOPE_VIDEO"]))
        report = check.analyze(folder, series=check.SLOPE)
        clipped = report.pop("clipped")
        self.assertEqual(report, dict(
            displays=569, posts=568, players=568, commands=568, records=4186, parts=20809,
            uploads=567, max_objects=31, max_tiles=35,
            rgb24="87fcc7f798e773687940fe38412657330d130a62cc965c9d67c17753526ef0c0",
            oam="e4fe97bf6fe880594217a4930d8fad81f72e0cc9a07208ac3a7ef45ca08f70bc",
            views="ee035ab6d58581b9df519a5791b26c2e38a5e6ddc9055439f20e692ba693ab21"))
        # The 35th fetch on each affected line is the screen-right half
        # of slot zero, at x=16. It may contain transparent pixels.
        self.assertEqual(list(clipped), [*range(407, 415), *range(420, 428)])
        for t, first, count, changed in zip(clipped,
                [95, 93, 90, 88, *[87]*4, 90, *[89]*7],
                [1, *[3]*7, *[5]*8], [5, 18, *[21]*6, 34, *[35]*7], strict=True):
            rows, pixels = clipped[t]
            self.assertEqual(rows, {y: {(0, 16)} for y in range(first, first+count)})
            self.assertEqual(pixels, changed)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_SLOPE_VIDEO") and importlib.util.find_spec("compression"),
                         "Set XSHARP_TEST_X2_SLOPE_VIDEO and use Python with compression.zstd")
    def test_suspended_slope_shadow_and_both_vram_queues(self):
        self.compare_cpu(check.SLOPE, "XSHARP_TEST_X2_SLOPE_VIDEO",
                         {0x08BE34: 83, 0x08BE4A: 81, 0x08C411: 5, 0x08C9B2: 86, 0x00AD86: 3,
                          0x08BF8E: 4, 0x08BF9D: 4, 0x7E232B: 568},
                         {0x2B: 5, 0x2C: 12, 0x2D: 206, 0x2E: 56, 0x7F: 8},
                         {(False, False): 325, (False, True): 157, (True, False): 73, (True, True): 12},
                         expected_inline={0x80: 13536, 0x81: 28544})

    def compare_cpu(self, series, variable, expected, expected_banks, expected_grants, *, expected_inline=None):
        from collections import Counter
        from hashlib import sha256
        from struct import pack
        import native_x2_moth_full as route

        folder = check.private(Path(os.environ[variable]))
        path = folder / check.MODES[0]
        movie, image = path / "recording.bk2", path / "source.sfc"
        check.check_inputs(movie, image, path / "emulator/Firmware/SNES_cx4.rom", series)
        boot = route.game.boot
        if series == check.SLOPE:
            # This state is already in gameplay, suspended in the scheduler
            # load. There is no READY or teleport prefix to execute.
            slope = route.slope
            ref = slope.references()[slope.SLOPE]
            archive = slope.rx.read_verified_state(movie, ref["movie_sha256"])
            cpu, *start = slope.restore(image.read_bytes(), archive)
            start.append(slope.pads(movie, series.inputs))
            tracer = slope.SlopeTrace
        else:
            archive = boot.rx.read_state(movie, series.code)
            cpu, *start = route.start(image.read_bytes(), movie, series.code)
            tracer = route.Workers
        sites = Counter()
        submissions = sha256()

        class Trace(tracer):
            def append(self, pc):
                if pc in expected:
                    sites[pc] += 1
                # Match the managed list digest at the dispatcher and record
                # the selected owner at each real packing call, before DMA.
                if series == check.SLOPE:
                    if pc == 0xD36D:
                        counts = bytes(self.p.byte(0xE8+i) for i in range(6))
                        fixed = sum(bool(self.p.byte(s) and self.p.byte(s+14)) for s in slope.FIXED)
                        fixed += bool(self.p.byte(0x9E6))
                        submissions.update(counts[:3] + bytes([fixed]) + counts[3:])
                    elif pc == 0xD42A:
                        s = self.p.x
                        submissions.update(pack("<HBBBH", s, self.p.byte(s+22), self.p.byte(s+23) & 127,
                                                self.p.byte(s+17), self.p.word(s+8)))
                super().append(pc)

        cpu.trace = Trace(cpu, None)
        low = (path / "low.bin").read_bytes()
        vram = (path / "VRAM.bin").read_bytes()
        cgram = (path / "CGRAM.bin").read_bytes()
        # The timing control reconstructs high-memory bookkeeping alone.
        # Restore the two resident map layouts and their cells from the
        # movie's initial state for the CPU's $B439/$B441 packet payloads.

        def saved(offset, length):
            page = boot.rx.PAGE
            first, index = divmod(offset, page)
            last = (offset+length-1)//page
            pages = boot.rx.pages(archive, set(range(first, last+1)))
            return b"".join(pages[k] for k in range(first, last+1))[index:index+length]

        for i, value in enumerate(saved(boot.modes.WRAM + 0x2800, 0xC800)):
            cpu.put(0x7E2800+i, value)
        video = bytearray(saved(0x51A*boot.rx.PAGE+0x32C, 65536))
        colors = bytearray(saved(0x52A*boot.rx.PAGE+0x32C, 512))
        self.assertEqual(bytes(video), vram[:65536])
        self.assertEqual(bytes(colors), cgram[:512])
        banks, grants, inline = Counter(), Counter(), Counter()
        for row in route.game.advance(cpu, *start):
            t = row.phase.display
            state = row.low
            observed = low[t*8192:(t+1)*8192]
            self.assertEqual(state[0xA1:0xA8], observed[0xA1:0xA8], t)
            self.assertEqual(state[0x300:0x600], observed[0x300:0x600], t)
            self.assertTrue(video == vram[t*65536:(t+1)*65536], t)
            self.assertEqual(bytes(colors), cgram[t*512:(t+1)*512], t)
            # Stage the next grant. A blocked field preserves both queues.
            if t == series.inputs or state[0x9CE]:
                continue
            full, player = bool(state[0xA1]), bool(state[0xA2])
            grants[full, player] += 1
            if full:
                colors[:] = state[0x300:0x500]
            elif player:
                colors[0x120:0x180] = state[0x420:0x480]
            self.assertEqual(state[0xA4] % 8, 0)
            for pos in range(0x500, 0x500+state[0xA4], 8):
                self.assertEqual(state[pos], 128)
                dest = 2*int.from_bytes(state[pos+1:pos+3], "little")
                length = int.from_bytes(state[pos+3:pos+5], "little")
                source = int.from_bytes(state[pos+5:pos+8], "little")
                if dest == 0x5000:
                    self.assertEqual(series, check.BURNER)
                    self.assertEqual(length, 512)
                    self.assertIn(source, (0x2BF300, 0x2BF500))
                else:
                    self.assertTrue(0xC000 <= dest < dest+length <= len(video))
                banks[source >> 16] += 1
                video[dest:dest+length] = bytes(cpu.byte(source+i) for i in range(length))
            end = 0x7EF000 + int.from_bytes(state[0xA6:0xA8], "little")
            address = 0x7EF000
            while address < end:
                mode = cpu.byte(address)
                dest = 2*cpu.word(address+1)
                length = cpu.byte(address+3)
                self.assertIn(mode, (0x80, 0x81))
                self.assertTrue(0 < length <= 64 and length % 2 == 0)
                inline[mode] += length
                step = 64 if mode == 0x81 else 2
                for i in range(0, length, 2):
                    self.assertTrue(0xA000 <= dest < 0xC000)
                    video[dest:dest+2] = cpu.word(address+4+i).to_bytes(2, "little")
                    dest += step
                address += 4+length
            self.assertEqual(address, end)
        self.assertEqual(t, series.inputs)
        self.assertEqual(sites, expected)
        if series == check.SLOPE:
            self.assertEqual(submissions.hexdigest(),
                             "48aef94aa5c9b22daf8557899e2de133ef71bf6687aef5d1c72198f56a01a1cd")
        self.assertEqual(inline, expected_inline if expected_inline is not None else {0x80: 105*144, 0x81: 164*128})
        self.assertEqual(banks, expected_banks)
        self.assertEqual(grants, expected_grants)


if __name__ == "__main__":
    unittest.main()

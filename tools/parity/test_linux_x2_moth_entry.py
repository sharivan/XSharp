"""Check the entry-to-player boundary, producer order and negative controls for P01."""
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x2_moth_entry as entry


def receipt():
    return json.loads(entry.DEST.with_suffix(".json").read_bytes())


class MothEntry(unittest.TestCase):
    def test_initial_counter_needs_no_later_events(self):
        for n in range(6):
            origin = 225*1364 + n*262*1364 - 4*(n//2)
            for h in (0, 2, 108, 136, 1362):
                phase = entry.vblank_phase(1, origin+h)
                self.assertEqual((phase.odd, phase.origin), (bool(n % 2), origin))
        for counter in (0, 225*1364+1, 226*1364, 226*1364+entry.NTSC):
            with self.assertRaises(ValueError):
                entry.vblank_phase(1, counter)

    def test_unrelated_x3_calibrations_from_four_callbacks(self):
        import native_x3_catfish_interrupts as cat
        import native_x3_frost_interrupts as frost
        cases = json.loads(cat.DEST.with_suffix(".json").read_bytes())
        third = json.loads(frost.DEST.with_suffix(".json").read_bytes())
        for case in (cases["CB"], cases["CC"], third["frost"]):
            first = case["anchors"][0]
            cold = entry.vblank_phase(first["frame"], first["cycles"])
            self.assertEqual(cold, cat.calibration(case["anchors"]))
            self.assertTrue(all(cold.matches(r) for r in case["anchors"]))

    def test_routes_share_admission_until_the_first_player_dispatch(self):
        data = receipt()
        self.assertEqual(entry.DEST.with_suffix(".md").read_text(encoding="utf-8"), entry.render(data))
        for case in entry.CLIPS:
            row = data["cases"][case]
            self.assertEqual(row["starts"]-row["players"], 1+164)
            self.assertEqual(row["ready"]["checked"], 165*37)
            self.assertEqual(sum(row[k] for k in ("starts", "holds")), 495)
        self.assertEqual(data["firstClockChanges"]["00CEA4"], [190, 6360])
        self.assertEqual(data["firstClockChanges"]["00CEA8"], [189, 20642])
        self.assertEqual(data["cases"]["MB"]["firstSizes"][-2:], data["cases"]["MN"]["firstSizes"][-2:])

    def test_reject_admission_drift_and_lost_controller_case(self):
        for case, key, value in (("MN", "players", 306), ("MB", "holds", 25),
                                 ("MN", "ports", 13252), ("MB", "firstSizes", [544, 224, 64])):
            data = receipt()
            data["cases"][case][key] = value
            with self.subTest(case=case, key=key), self.assertRaises(ValueError):
                entry.verify(data)
        data = receipt()
        data["firstClockChanges"]["00CEA4"][0] -= 1
        with self.assertRaisesRegex(ValueError, "clock"):
            entry.verify(data)

    def test_dma_channel_configuration_is_consumed(self):
        def change(bus, value, pc=0):
            return dict(bus=bus, value=value, pc=pc, frame=25, cycles=300)
        setup = [change(0x064300+i, n) for i, n in enumerate([0, 4, 0, 0x60, 0, 0x20, 2])]
        start = change(0x06420B, 1, 0x7E2076)
        self.assertEqual(entry.transfer_rows([*setup, start])[25], [("oam", 544, 300)])
        for bad in ([*setup, start, start], [*setup, dict(start, value=2)],
                    [*setup, change(0x064301, 0x22), start], [*setup[1:], start]):
            with self.assertRaises(ValueError):
                entry.transfer_rows(bad)

    def test_pending_post_palette_priority_and_tile_header_cost(self):
        stamp = dict(cycles=1, post=0, a1=1, a2=1, a3=0, a4=8, a6=160, lengths="64/64/8/8")
        rti = {"cycles": 50000}
        parts = [("oam", 544, 50), ("full", 512, 5000), ("general", 224, 10000),
                 ("tiles", 64, 15000), ("tiles", 64, 18000), ("tiles", 8, 20000), ("tiles", 8, 23000)]
        entry.check_list(stamp, rti, parts)
        entry.check_list(dict(stamp, post=255), rti, [])
        for bad in (dict(stamp, post=255), dict(stamp, a6=144), dict(stamp, a4=9),
                    dict(stamp, a1=0), dict(stamp, lengths="160"), dict(stamp, a3=1)):
            with self.assertRaises(ValueError):
                entry.check_list(bad, rti, parts)
        for commands in (parts[:-1], parts+[parts[-1]], [*parts[:1], *parts[2:], parts[1]]):
            with self.assertRaises(ValueError):
                entry.check_list(stamp, rti, commands)

    def test_instrumentation_retains_both_paths_and_image_selection(self):
        for case in entry.CLIPS:
            primary = entry.script(Path("/tmp/moth-test"), case, "normal")
            more = entry.script(Path("/tmp/moth-test"), case+"W", "paused-a")
            self.assertIn("local LAST = 495", primary)
            self.assertIn("if screen(i) then client.screenshot", primary)
            self.assertIn("0x8ca56", more)
            self.assertNotIn("0x8ca56", primary)
            self.assertIn("movie.getreadonly()", more)
            for text in (primary, more):
                self.assertNotIn("memory.write", text)
                self.assertNotIn("joypad.set", text)
                self.assertNotIn("savestate.load", text)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Private USA X2 ROM")
    def test_branch_operand_and_real_writers(self):
        image = entry.asm.load_game("X2")
        for pc, a, x, op in ((0x83F9, 8, 16, "BNE $00:83DF"), (0x8105, 8, 8, "INC $09CB"),
                             (0xCE8C, 8, 8, "INC $09CC"), (0xCEA4, 8, 8, "JSL $089428"),
                             (0x8773, 8, 8, "STX $A4"), (0x08CA56, 8, 16, "STA $00A4"),
                             (0xB696, 16, 8, "STA $00A6")):
            row = entry.asm.decode(image, pc, a, x)
            self.assertEqual(row.mnemonic+" "+row.operand, op)


if __name__ == "__main__":
    unittest.main()

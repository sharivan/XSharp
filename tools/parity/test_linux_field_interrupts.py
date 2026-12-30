"""Check the P01 timing split and interrupt-frame safeguards without recording a movie."""
import csv
import json
import os
from pathlib import Path
import sys
import tempfile
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_field_interrupts as field
import native_x2_post as cpu


def prior():
    return json.loads((field.DEST/"p01-moth-interrupt.json").read_bytes())


class Report(unittest.TestCase):
    def test_public_report_pins_the_resumed_instruction_and_refresh_count(self):
        doc = field.DEST/"p01-moth-interrupt.md"
        data = prior()
        self.assertEqual(doc.read_text(encoding="utf-8"), field.render_x2(data))
        self.assertEqual((data["case"], data["evidence"]["callbacks"]), ("P01", 2114))
        before, first, second = data["intervals"]
        self.assertEqual([r["saved"] for r in (before, first, second)], [0x8103, 0xDD18, 0x817E])
        self.assertEqual([r["posted"] for r in (before, first, second)], [0, 255, 255])
        self.assertEqual((first["mainNet"], first["playerNet"], first["mainRefreshes"]), (304090, 27058, 230))
        self.assertEqual((first["sp"], first["p"], second["sp"], second["p"]), (0x12E, 4, 0x134, 0x35))

    def test_swapped_returns_and_one_extra_refresh_do_not_validate(self):
        for key, value in (("saved", 0x817E), ("mainRefreshes", 231), ("playerNet", 27056)):
            data = prior()
            data["intervals"][1][key] = value
            with self.assertRaises(ValueError):
                field.render_x2(data)

    def test_recorders_keep_the_real_movie_read_only_and_never_request_input(self):
        for case in field.MOVIES:
            for mode in field.MODES:
                text = field.script(Path("example"), case, mode)
                for required in ("movie.getreadonly()", "movie.startsfromsavestate()", "client.SetSoundOn(false)",
                                 "emu.getregisters()", "t(sp+2)", "event.unregisterbyid", "emu.totalexecutedcycles()"):
                    self.assertIn(required, text)
                for forbidden in ("joypad.set", "memory.write", "savestate.load", "emu.setregister", "@WINDOW@"):
                    self.assertNotIn(forbidden, text)

    def test_missing_interrupt_frame_and_nonmonotone_cycles_are_rejected(self):
        row = dict.fromkeys(field.COLUMNS, 0)
        row.update(frame=471, pc=0x7E2000, cycles=400, stacked=0xDD18, status=4, sp=0x12E,
                   lengths="64/64", a6=136, descriptors="-")
        with tempfile.TemporaryDirectory() as d, patch.object(field, "selected", return_value=[471]):
            path = Path(d)/"beam.csv"

            def write(*records):
                with path.open("w", newline="", encoding="ascii") as stream:
                    out = csv.DictWriter(stream, field.COLUMNS)
                    out.writeheader()
                    out.writerows(records)

            write(row)
            self.assertEqual(field.events(path, "P01"), [row])
            for invalid in (dict(stacked=-1), dict(v=264), dict(lengths="64"), dict(pc=0x1000),
                            dict(sp=0x2110), dict(status=256)):
                write(dict(row, **invalid))
                with self.assertRaises(ValueError):
                    field.events(path, "P01")
            write(row, row)
            with self.assertRaises(ValueError):
                field.events(path, "P01")


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires X2 USA")
class DirectionAndCharge(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = cpu.asm.load_game("X2")

    def test_both_costs_reproduce_the_two_independent_residuals(self):
        result = cpu.decomposition(self.image)
        self.assertEqual(result, prior()["cpu"])
        self.assertEqual((result["directionDelta"], result["paletteDelta"], result["total"]), (136, 5718, 5854))
        self.assertEqual((result["baseline"]["motion"], result["observed"]["motion"]), ([2, 8], [2, 20]))
        observed = result["observed"]
        self.assertEqual((observed["copies"], observed["ticks"], observed["selector"], observed["published"]),
                         (1, 2, 6, 0x100))

    def test_reversed_input_or_one_tick_earlier(self):
        left = cpu.control(self.image, 0, 1, 1, right=False)
        self.assertEqual((left["motion"], left["palette"]), ([0, 0], 5838))
        early = cpu.control(self.image, 0, 1, 2)
        self.assertEqual((early["direction"], early["ticks"], early["palette"]), (404, 1, 336))
        self.assertEqual((early["selector"], early["copies"], early["published"]), (4, 0, 0))


if __name__ == "__main__":
    unittest.main()

"""Tests for the Linux cold-start recorder. No emulator or private inputs required."""
from hashlib import sha256
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_movie_audit as audit
import linux_probe_series as series


class SeriesTests(unittest.TestCase):
    def test_x1_both_cores_preserve_movie_preference(self):
        self.assertEqual(audit.settings_for("X1")["PreferredCores"]["SNES"], "Snes9x")
        self.assertEqual(audit.settings_for("X1", core_override="BSNESv115+")["PreferredCores"]["SNES"],
                         "BSNESv115+")
        self.assertEqual(audit.CORES["X1"], "Snes9x")
        with self.assertRaises(ValueError):
            audit.selected_core("X2", "Snes9x")
        with self.assertRaises(ValueError):
            audit.selected_core("X1", "arbitrary")
        with TemporaryDirectory() as temp:
            f = Path(temp)
            movie = f/"recording.bk2"
            movie.touch()
            with self.assertRaisesRegex(ValueError, "recording core"):
                audit.capture(f, None, movie, None, None, "X1", "normal", 1, core_override="BSNESv115+")
            with self.assertRaisesRegex(ValueError, "Recording core"):
                audit.playback_checks(f, "normal", "X1", core_override="BSNESv115+")

    def test_seal_covers_both_substitutions(self):
        text = "local a=[[private]]\nlocal b=[[private]]\n"
        spec = series.Trial(sha256(text.encode()).hexdigest(), "source", 16)
        base = Path("captures")
        self.assertEqual(series.render("sample", text, base, spec),
                         "local a=[[captures/sample/]]\nlocal b=[[captures/source/stage-16.State]]\n")
        with self.assertRaisesRegex(ValueError, "recipe"):
            series.render("sample", text+"--", base, spec)
        with self.assertRaisesRegex(ValueError, "path"):
            series.render("sample", text, base/"end]]", spec)
        with self.assertRaisesRegex(ValueError, "path"):
            series.render("sample", text, base, series.Trial(spec.script))

    def test_private_capture_cannot_cover_a_checkout_or_alias_it(self):
        with TemporaryDirectory() as t:
            root = Path(t)
            (root/".git").mkdir()
            with self.assertRaises(ValueError):
                series.private(root/"outputs")

    def test_same_bytes_across_all_domains_and_uninterrupted_indices(self):
        with TemporaryDirectory() as t:
            d = Path(t)
            paths = {"x-normal": d/"first", "x-other": d/"second"}
            header = ",".join(["frame", "lag", *series.SIZES]) + "\n"
            row = "88,0" + ",{}".format("1"*64)*5 + "\n"
            for k in paths.values():
                k.mkdir()
                (k/"frames.csv").write_text(header+row)
            fields = ["frame", "lag"]
            controls, records = series.layers(paths, "x", ("normal", "other"), fields, [88])
            self.assertEqual(records[88]["APURAM"], "1"*64)
            folder = controls["other"]
            for bad in (row+row, row[:-4], row.replace("88,0", "89,0"), row.replace("1", "x", 1)):
                (folder/"frames.csv").write_text(header+bad)
                with self.assertRaises(ValueError):
                    series.records(folder, fields, [88])
            (folder/"frames.csv").write_text(header+row.replace("1", "2", 1))
            with self.assertRaisesRegex(ValueError, "Different memory"):
                series.layers(paths, "x", ("normal", "other"), fields, [88])

    def test_saved_bytes_must_match_the_core_hash(self):
        with TemporaryDirectory() as t:
            d = Path(t)
            row = {}
            for name, size in series.SIZES.items():
                data = bytes(size)
                row[name] = sha256(data).hexdigest().upper()
                if name != "APURAM":
                    (d/f"76-{name}.bin").write_bytes(data)
            self.assertEqual(len(series.memory(d, 76, row)), 4)
            (d/"76-CGRAM.bin").write_bytes(bytes(511)+b"1")
            with self.assertRaisesRegex(ValueError, "CGRAM"):
                series.memory(d, 76, row)

    def test_repeat_requires_same_inventory_and_independent_receipts(self):
        with TemporaryDirectory() as t:
            a, b = Path(t)/"a", Path(t)/"b"
            for p in (a, b):
                p.mkdir()
                for ext in ("csv", "png", "bin"):
                    (p/("one."+ext)).write_bytes(bytes([1]))
            self.assertEqual(series.paired({"m": a}, {"m": b}), dict(csv=1, png=1, bin=1, receipt=0))
            with self.assertRaises(ValueError):
                series.paired({"m": a}, {"m": a})
            (b/"one.png").write_bytes(bytes([2]))
            with self.assertRaisesRegex(ValueError, "observation"):
                series.paired({"m": a}, {"m": b})
            (b/"one.png").unlink()
            with self.assertRaisesRegex(ValueError, "inventory"):
                series.paired({"m": a}, {"m": b})

    def test_four_plane_map_wrap_flips_palette_and_transparency(self):
        v = bytearray(65536)
        self.assertEqual(series.descriptor(v, 1, 255, 255)[0], 0xA7FE)
        self.assertEqual(series.descriptor(v, 2, 256, 256)[0], 0xB800)
        self.assertEqual(series.descriptor(v, 1, 512, 256)[0], 0xA000)
        v[0x2000] = 128
        v[0x2011] = 128
        self.assertEqual(series.lookup(v, 0x0C00, 0, 0), 57)
        self.assertEqual(series.lookup(v, 0xCC00, 7, 7), 57)
        self.assertEqual(series.lookup(v, 0xCC00, 0, 0), 0)
        v[0xA800:0xA802] = (0x0C00).to_bytes(2, "little")
        grid = series.grid(v, 1, (255, 255))
        self.assertEqual(len(grid), 256*224)
        self.assertEqual(grid[:3], bytes([0, 57, 0]))
        with self.assertRaises(ValueError):
            series.grid(v, 3, (0, 0))


if __name__ == "__main__":
    unittest.main()

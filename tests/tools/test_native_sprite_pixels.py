import importlib.util
import json
import struct
import tempfile
import unittest
import zlib
from pathlib import Path
from types import SimpleNamespace

SOURCE = Path(__file__).resolve().parents[2] / "tools/Compare-NativeSpritePixels.py"
SPEC = importlib.util.spec_from_file_location("native_sprite_pixels", SOURCE)
MODULE = importlib.util.module_from_spec(SPEC)
SPEC.loader.exec_module(MODULE)


def write_png(path, width, height, color_type, scanlines, extras=()):
    def chunk(kind, data):
        return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data))
    path.write_bytes(b"\x89PNG\r\n\x1a\n" +
                     chunk(b"IHDR", struct.pack(">IIBBBBB", width, height, 8, color_type, 0, 0, 0)) +
                     b"".join(chunk(kind, data) for kind, data in extras) +
                     chunk(b"IDAT", zlib.compress(scanlines)) + chunk(b"IEND", b""))


class NativeSpritePixelsTests(unittest.TestCase):
    def test_known_rgb_rows_decode_all_five_png_filters(self):
        first = bytes([10, 20, 30, 40, 50, 60])
        residuals = [bytes([20, 30, 40, 60, 70, 80]), bytes([20, 30, 40, 40, 40, 40]),
                     bytes([10, 10, 10, 20, 20, 20]), bytes([15, 20, 25, 30, 30, 30]),
                     bytes([10, 10, 10, 20, 20, 20])]
        with tempfile.TemporaryDirectory() as directory:
            file = Path(directory) / "rgb.png"
            for filter_type, residual in enumerate(residuals):
                with self.subTest(filter=filter_type):
                    write_png(file, 2, 2, 2, b"\0" + first + bytes([filter_type]) + residual)
                    width, height, pixels = MODULE.read_png(file)
                    self.assertEqual((2, 2), (width, height))
                    self.assertEqual([(10, 20, 30, 255), (40, 50, 60, 255),
                                      (20, 30, 40, 255), (60, 70, 80, 255)], pixels)

    def test_indexed_transparency_is_preserved(self):
        with tempfile.TemporaryDirectory() as directory:
            file = Path(directory) / "indexed.png"
            write_png(file, 2, 1, 3, b"\0\0\1", [(b"PLTE", bytes([0, 0, 0, 248, 248, 248])),
                                                    (b"tRNS", bytes([0, 255]))])
            self.assertEqual([(0, 0, 0, 0), (248, 248, 248, 255)], MODULE.read_png(file)[2])

    def test_matching_uses_opaque_five_bit_color_without_comparing_background(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            sheet, metadata, trace = root / "sheet.png", root / "sheet.json", root / "trace.csv"
            write_png(sheet, 2, 1, 6, b"\0" + bytes([248, 0, 0, 255, 0, 0, 0, 0]))
            write_png(root / "ambient-frame-7.png", 2, 1, 2, b"\0" + bytes([255, 0, 0, 1, 200, 17]))
            metadata.write_text(json.dumps(dict(Frames=[dict(Left=0, Top=0, Width=2, Height=1, Origin=[0, 0])])))
            trace.write_text("frame,life,x,y,cx,cy,pose,drawRequest\n7,1,0,0,0,0,0,1\n")
            result = MODULE.compare(SimpleNamespace(metadata=metadata, trace=trace, sheet=sheet, capture_dir=root,
                                                     pattern="ambient-frame-*.png", lags=[0], y_offsets=[0],
                                                     fraction_bits=8, min_pixels=1))
            self.assertEqual(1, result["images"])
            self.assertEqual(1, len(result["matches"]))
            self.assertEqual(1, result["matches"][0]["pixels"])


if __name__ == "__main__":
    unittest.main()

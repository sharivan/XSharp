"""Bound all sixteen directory entries and exercise the publishing sites without a CX4 emulator."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_cx4_inputs as cx


class Layout(unittest.TestCase):
    def setUp(self):
        self.profile = cx.Profile(0x008000, 1, 0, 0, "")
        self.image = bytearray(32768)
        self.image[:14] = bytes.fromhex("04800200 800E801A01 FFFF800E02")

    def test_byte_orders_and_unreferenced_six_byte_record(self):
        data = cx.parse(self.image, self.profile)
        self.assertEqual(data["distinctPoints"], 2)
        self.assertEqual(data["uniqueBytes"], 26)
        self.assertEqual(data["unreferenced"], [dict(address="00:8014", length=6)])
        record, = data["entries"]
        self.assertEqual((record["source"], record["continuationMarkers"]), ("00:8004", 1))
        self.assertEqual(cx.locate(data, self.image, 2)["kind"], "recordCount")
        self.assertEqual(cx.locate(data, self.image, 10), dict(kind="firstLow", header=0, index=1))
        self.assertEqual(cx.locate(data, self.image, 31), dict(kind="point", offset=5, headers=[0]))
        with self.assertRaises(ValueError):
            cx.locate(data, self.image, 20)

    def test_invalid_source_truncation_aliases_and_first_continuation_fail(self):
        for pos, replacement in ((0, "0080"), (0, "FCFF"), (2, "00"), (3, "01"), (4, "FFFF"),
                                 (4, "0000"), (6, "800F"), (6, "8008"), (6, "FFFF")):
            changed = self.image.copy()
            raw = bytes.fromhex(replacement)
            changed[pos:pos+len(raw)] = raw
            with self.subTest(pos=pos, replacement=replacement), self.assertRaises(ValueError):
                cx.parse(changed, self.profile)
        for game in ("X1", "X2", "X3"):
            with self.assertRaises(ValueError):
                cx.catalogue(game, self.image)

    def test_rebased_hash_depends_only_on_selected_records_including_attributes(self):
        def key(image):
            return cx.parse(image, self.profile)["entries"][0]["normalizedSha256"]
        initial = key(self.image)
        self.image[20] = 21
        self.assertEqual(key(self.image), initial)
        for i in (8, 13, 14, 31):
            changed = self.image.copy()
            changed[i] ^= 1
            self.assertNotEqual(key(changed), initial)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2") and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Set X2 and X3 USA images")
class Cx4Inputs(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: cx.asm.load_game(g) for g in cx.PROFILES}
        cls.reports = {g: cx.catalogue(g, img) for g, img in cls.images.items()}

    def test_all_producers_publish_source_count_and_fallthrough_byte(self):
        cx.asm.verify(cx.documents(self.images, self.reports), cx.DEST)
        for game, result in self.reports.items():
            expected = ((5, 435, 293, 0, 3953, 30) if game == "X2" else (11, 806, 482, 9, 6966, 12))
            self.assertEqual((len(result["entries"]), sum(e["records"] for e in result["entries"]),
                              result["distinctPoints"], result["sharedPoints"], result["uniqueBytes"],
                              sum(g["length"] for g in result["unreferenced"])), expected)
            for gap in result["unreferenced"]:
                with self.assertRaises(ValueError):
                    cx.locate(result, self.images[game], cx.asm.offset(cx.snes(gap["address"])))

    def test_x3_shared_points_are_reported_for_both_users(self):
        img, report = self.images["X3"], self.reports["X3"]
        by_source = {}
        for row in report["entries"]:
            points, _ = cx.inspect_stream(img, cx.snes(row["source"]), row["records"])
            for address in points:
                by_source.setdefault(address, []).append(row["header"])
        common = {addr: users for addr, users in by_source.items() if len(users) > 1}
        self.assertEqual(len(common), 9)
        for address, owners in common.items():
            self.assertEqual(cx.locate(report, img, cx.asm.offset(address)+5),
                             dict(kind="point", offset=5, headers=owners))

    def test_count_is_live_wram_not_a_reread_of_directory_byte(self):
        for game, profile in cx.PROFILES.items():
            for src in cx.SOURCES[game]:
                for k, header in enumerate(src.headers):
                    with self.subTest(game=game, header=header):
                        cpu = cx.publish(self.images[game], src)
                        old = cpu.byte(0x1E2F+8*k)
                        cpu.put(0x1E2F+8*k, old-1)
                        calls = cx.consume(cpu, profile)
                        self.assertEqual(calls[k][5], self.reports[game]["entries"][header//4]["source"])
                        self.assertEqual(calls[k][6], old-1)
                        self.assertEqual(calls[k][7], (src.headers+(0xCD,))[k+1])


if __name__ == "__main__":
    unittest.main()

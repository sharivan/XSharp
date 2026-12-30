"""P04. A return address in an abandoned stack slot is insufficient to name the caller."""
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x3_catfish_interrupts as cat


def receipt():
    return json.loads(cat.DEST.with_suffix(".json").read_bytes())


def decision(data, display):
    return next(row for row in data["decisions"] if row["display"] == display)


class CatfishInterrupts(unittest.TestCase):
    def test_all_registered_boundaries_and_paired_evidence(self):
        evidence = receipt()
        self.assertEqual(cat.DEST.with_suffix(".md").read_text(encoding="utf-8"), cat.render(evidence))
        for key, total in (("samples", 1150), ("images", 91), ("callbacks", 13821)):
            self.assertEqual(sum(evidence[k]["proof"][key] for k in cat.CASES), total)
        rows = [r for k in cat.CASES for r in evidence[k]["decisions"]]
        self.assertEqual([r["display"] for r in rows if not r["post"]], [833])
        self.assertEqual([r["display"] for r in rows if r["pc"] == 0x038DF0], [878, 155, 161])
        self.assertEqual([r["display"] for r in rows if r.get("live") is False], [881, 239, 242])
        self.assertEqual(sum(r.get("live", False) for r in rows), 9)
        self.assertEqual([r["pc"] for r in rows if r.get("live") is False], list(cat.BETWEEN))

    def test_saved_registers_and_two_stack_limits(self):
        self.assertFalse(cat.inside_stack(0x12F, 0x132))
        self.assertFalse(cat.inside_stack(0x12F, 0x133))
        self.assertTrue(cat.inside_stack(0x12F, 0x134))
        self.assertTrue(cat.inside_stack(0x12D, 0x132))
        self.assertTrue(cat.inside_stack(0x12B, 0x13E))
        self.assertFalse(cat.inside_stack(0x12B, 0x13F))
        self.assertEqual([cat.widths(p) for p in (0, 0x30, 0xA1, 0x94)],
                         [(16, 16), (8, 8), (8, 16), (16, 8)])
        self.assertEqual(cat.word(bytes.fromhex("00 98 0D"), 1), 0x0D98)
        with self.assertRaises(ValueError):
            cat.word(b"xx", 1)

    def test_reject_stale_slot_even_when_the_register_happens_to_match(self):
        for case, display, field, value in (
                ("CB", 881, "x", 0xD18), ("CB", 881, "live", True),
                ("CC", 239, "sp", 0x12D), ("CC", 239, "live", True),
                ("CC", 242, "x", 0xB28), ("CC", 245, "x", 0xAE8),
                ("CC", 155, "x", 0), ("CB", 833, "post", 255)):
            data = receipt()[case]
            decision(data, display)[field] = value
            with self.subTest(display=display, field=field), self.assertRaises(ValueError):
                cat.verify(case, data)

    def test_reject_one_divergent_clock_or_lost_control(self):
        for key in ("accepted", "rti", "cost", "retries", "cycles", "offset", "status"):
            data = receipt()["CB"]
            decision(data, 538)[key] ^= 0x10 if key == "status" else 1
            with self.subTest(key=key), self.assertRaises(ValueError):
                cat.verify("CB", data)
        for corrupt in (lambda d: d["anchors"].pop(), lambda d: d["decisions"].pop(1),
                        lambda d: d["proof"]["domains"].pop(), lambda d: d["proof"]["warnings"].pop(),
                        lambda d: d["proof"].update(images=0), lambda d: d.update(memory="")):
            data = receipt()["CB"]
            corrupt(data)
            with self.assertRaises(ValueError):
                cat.verify("CB", data)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Private X3 USA image")
    def test_saved_pc_decodes_with_the_interrupted_widths(self):
        image = cat.asm.load_game("X3")
        for case in cat.CASES:
            data = receipt()[case]
            cat.verify(case, data, image)
            data["decisions"][0]["op"] = "RTI"
            with self.assertRaisesRegex(ValueError, "differs from ROM"):
                cat.verify(case, data, image)


if __name__ == "__main__":
    unittest.main()

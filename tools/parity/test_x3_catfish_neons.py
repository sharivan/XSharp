"""Neons worker control at both sides of BIT, in X3 USA."""
from copy import deepcopy
import json
import os
from pathlib import Path
import unittest

import native_x3_catfish_neons as nc


def receipt():
    return json.loads(nc.DEST.with_suffix(".json").read_bytes())


class Neons(unittest.TestCase):
    def test_last_push_of_pea_and_interrupt_at_threshold(self):
        sample = nc.cpu.carry.sample_edge
        self.assertEqual(sample("PEA", "w", -8, 32), (24, 32))
        self.assertEqual(sample("PEA", "w", -26, 14), (6, 14))
        self.assertIsNone(sample("PEA", "w", -28, 12))
        with self.assertRaises(ValueError):
            sample("PEA", "w", -6, 32)
        self.assertIsNone(sample("SEP", "m", -12, 10))
        self.assertEqual(sample("BIT", "w", 10, 42), (34, 42))

    def test_aggregate_and_controls(self):
        data = receipt()
        self.assertEqual(nc.render(data), nc.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for key in ("pending", "lowBytes", "callbacks", "transfers", "payload", "images", "inputs"):
            with self.assertRaises(ValueError):
                nc.verify(dict(data, **{key: data[key]+1}))
        broken = deepcopy(data)
        broken["controls"][4][3:] = [10, 15]
        with self.assertRaises(ValueError):
            nc.verify(broken)

    def test_adjacent_polls_retain_separate_returns(self):
        for i, field, value in ((5, "entry", 124), (5, "interrupt", ["00B7D8", -8, 26, 32]),
                                (8, "saved", "00818C"), (9, "status", 0x24), (9, "resumeToBit", 22),
                                (9, "sample", ["008189", -12, 10]), (14, "player", 0)):
            data = receipt()
            data["workers"][i][field] = value
            with self.assertRaises(ValueError):
                nc.verify(data)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Needs the accepted X3 USA revision")
class Poll(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = nc.cpu.fp.asm.load_game("X3")

    def test_rom_matrix(self):
        self.assertEqual(nc.controls(self.image), receipt()["controls"])

    def test_sign_change_at_the_first_branch_cycle(self):
        for old, new in ((0x80, 0), (0xFF, 1), (0x80, 0x7F)):
            self.assertEqual(nc.poll(self.image, 0x8189, old, new), (False, 48))
            self.assertEqual(nc.poll(self.image, 0x818C, old, new), (True, 286))
            self.assertEqual(nc.poll(self.image, 0x8189, new, old), (True, 318))
            self.assertEqual(nc.poll(self.image, 0x818C, new, old), (False, 16))

    def test_post_at_bank_pull(self):
        self.assertEqual(nc.poll(self.image, 0xB7DB, 0, 255), (True, 436))
        self.assertEqual(nc.poll(self.image, 0xB7DB, 255, 0), (False, 166))


@unittest.skipUnless(all(os.getenv(k) for k in ("XSHARP_TEST_X3_CATFISH_END", "XSHARP_TEST_X3_CAPTURES",
                                                  "XSHARP_TEST_ROM_X3")), "Needs the complete private pair")
class PrivateReplay(unittest.TestCase):
    def test_entire_pair(self):
        pair = Path(os.environ["XSHARP_TEST_X3_CATFISH_END"])
        root = Path(os.environ["XSHARP_TEST_X3_CAPTURES"])
        self.assertEqual(nc.evidence(pair, root), receipt())


if __name__ == "__main__":
    unittest.main()

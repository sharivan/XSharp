import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_dispatch as dispatch
from annotated_routines import REVISIONS, load_game, verify


class DispatchChecks(unittest.TestCase):
    def setUp(self):
        self.image = bytearray(0x8000)
        self.image[0:7] = bytes.fromhex("A5 0A 0A AA 7C 20 80")
        self.spec = dispatch.Dispatch(0x808020, (0x808004,), 3)
        self.image[32:40] = bytes.fromhex("28 80 28 80 2D 80 2E 80")
        self.image[40:51] = bytes.fromhex("22 60 80 00 60 60 22 60 80 80 60")

    def test_aliases_and_mirrors(self):
        slots = dispatch.decode(self.image, self.spec)
        self.assertEqual(slots[0].address, 0x808020)
        self.assertEqual(slots[1].address, 0x808022)
        self.assertEqual(slots[0].bridge, slots[1].bridge)
        self.assertEqual(slots[0].target, 0x008060)
        self.assertIsNone(slots[2].target)
        self.assertEqual(slots[3].target, 0x808060)
        self.assertEqual(dispatch.summarize(slots, {}), (4, 1, 1, 0))
        self.assertEqual(dispatch.summarize(slots, {0x60: {"owner"}}), (4, 1, 1, 1))

    def test_a_table_suffix_can_look_valid_without_a_caller(self):
        self.assertEqual(int.from_bytes(self.image[34:36], "little") - 0x8022, 6)
        with self.assertRaisesRegex(ValueError, "Wrong dispatch"):
            dispatch.decode(self.image, dispatch.Dispatch(0x808022, (0x808004,), 3))
        with self.assertRaisesRegex(ValueError, "Missing dispatch"):
            dispatch.decode(self.image, dispatch.Dispatch(0x808022, (), 3))

    def test_validates_each_instruction_and_both_return_forms(self):
        for at, bad in [(0, 0), (1, 11), (2, 0), (3, 0), (4, 0xFC), (5, 0x50),
                        (32, 0x27), (34, 0x25), (40, 0x20), (44, 0x6B), (45, 0), (48, 0)]:
            with self.subTest(at=at), self.assertRaises(ValueError):
                wrong = self.image.copy()
                wrong[at] = bad
                dispatch.decode(wrong, self.spec)

    def test_uses_the_correct_call_form_for_event_families(self):
        for kind in (0, 1, 2, 3, None):
            spec = dispatch.Dispatch(0x808020, (0x808004,), kind)
            self.image[4] = 0xFC if kind in (1, 2) else 0x7C
            self.assertEqual(len(dispatch.decode(self.image, spec)), 4)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in REVISIONS), "Local USA images required")
class SuppliedImages(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: load_game(g) for g in REVISIONS}

    def test_actual_table_dimensions_and_actor_bridges(self):
        expected = {
            "X1": ([23, 70, 35, 108, 30, 51], (108, 1, 107)),
            "X2": ([27, 70, 35, 110, 38, 11, 51], (110, 6, 104)),
            "X3": ([27, 70, 35, 110, 38, 11, 51], (110, 4, 103))
        }
        for g, (widths, actor_counts) in expected.items():
            tables = [dispatch.decode(self.images[g], d) for d in dispatch.DISPATCH[g]]
            self.assertEqual([len(rows) for rows in tables], widths)
            self.assertEqual(dispatch.summarize(tables[3], {})[:3], actor_counts)
            if g == "X3":
                targets = [row.target for row in tables[3]]
                self.assertEqual([targets[i] for i in (5, 0x19)], [0x0797CA] * 2)
                self.assertEqual([targets[i] for i in (0x12, 0x13, 0x1A)], [0x07B9C5] * 3)

    def test_every_live_target_starts_at_a_reviewed_instruction(self):
        totals = {"X1": 301, "X2": 301, "X3": 281}
        targets = {
            game: {dispatch.offset(slot.target)
                   for spec in dispatch.DISPATCH[game] for slot in dispatch.decode(image, spec)
                   if slot.target is not None}
            for game, image in self.images.items()
        }
        actual = dispatch.owners(self.images, targets)
        for game, expected in targets.items():
            with self.subTest(game=game):
                self.assertEqual(len(expected), totals[game])
                self.assertEqual(set(actual[game]), expected)
                self.assertTrue(all(actual[game].values()))

    def test_rebuild_including_every_link(self):
        verify(dispatch.reports(self.images), dispatch.DEST)


if __name__ == "__main__":
    unittest.main()

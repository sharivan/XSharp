"""Protect the capture recipe and separate part decoding from view conversion."""
from copy import deepcopy
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_pause_armor as armor


class PauseArmor(unittest.TestCase):
    def setUp(self):
        self.rows = [[i, *(i >> b & 1 for b in range(4)), i, i, i] for i in range(16)]

    def test_capture_assigns_the_same_mask_before_naming_each_lookup(self):
        for game, address in (("X1", 0x1F99), ("X2", 0x1FD0), ("X3", 0x1FD1)):
            script = armor.armor_probe(game)
            assignment = f'memory.write_u8({address},mask,"WRAM")'
            self.assertIn(assignment, script)
            armor.validate_capture_recipe(game)
            for altered in (script.replace(assignment, "") + assignment, script + assignment,
                            script.replace("..mask", "..(mask+1)"), script.replace("0,15", "0,7")):
                with patch.object(armor, "armor_probe", return_value=altered), self.assertRaises(ValueError):
                    armor.validate_capture_recipe(game)

    def test_import_and_both_session_paths_can_be_corrected_independently(self):
        rows = deepcopy(self.rows)
        rows[1][1], rows[2][6], rows[3][7] = 0, 4, 12
        d = armor.compare("X1", rows)
        fields = ("importedDifferences", "equipmentDifferences", "legacyDifferences")
        self.assertEqual([d[k] for k in fields], [[1], [2], [3]])
        for game in armor.WRAM:
            self.assertEqual([armor.compare(game, self.rows)[k] for k in fields], [[], [], []])

    def test_incomplete_reordered_and_out_of_range_measurements_fail(self):
        with self.assertRaises(ValueError):
            armor.report({"X1": self.rows}, {})
        for rows in (self.rows[:-1], self.rows[::-1], self.rows + self.rows[:1]):
            with self.assertRaises(ValueError):
                armor.compare("X2", rows)
        for index, value in ((1, 2), (2, True), (3, -1), (4, 1.0), (5, 16), (6, 256), (7, None)):
            rows = deepcopy(self.rows)
            rows[0][index] = value
            with self.subTest(index=index), self.assertRaises(ValueError):
                armor.compare("X3", rows)

    def test_versioned_measurements_and_linked_evidence(self):
        data = armor.recorded()
        docs = armor.documents(data)
        armor.asm.verify(docs, armor.DEST)
        self.assertEqual(set(data["inputs"]), set(armor.FILES))
        for name in armor.FILES:
            self.assertTrue((armor.asm.ROOT / name).is_file(), name)
        for game in armor.WRAM:
            self.assertEqual(data["games"][game]["importedDifferences"], [])
        for note in ("x1/x1-shared-80a1ca", "x2/x2-shared-00c4ec",
                     "x2/x2-shared-00a896", "x3/x3-shared-0384b1"):
            path = "../native-code/" + note + ".md"
            self.assertIn(path, docs["README.md"])
            self.assertTrue((armor.DEST / path).is_file(), path)


if __name__ == "__main__":
    unittest.main()

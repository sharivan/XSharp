import json
import unittest
from unittest.mock import patch

import regenerate_levels as tool


class SlideCannonEvents(unittest.TestCase):
    def setUp(self):
        package = tool.stage_events(tool.ROOT / "XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel")
        self.native = json.loads(package["events/native.json"])
        self.rows = json.loads(package["entities/entities.json"])
        self.owners = [r for r in self.rows if r["ClassName"] == "logic_slide_cannon_spawner"]
        self.assertEqual(8, len(self.owners))
        self.validate()

    def validate(self):
        tool.validate_marker_order(self.native, self.rows, "X1", 7)

    def test_column_uses_independent_named_owners_in_source_order(self):
        expected_y = [1348, 1492, 1572, 1700, 1876, 2164, 2292, 2452]
        for row, y in zip(self.owners, expected_y):
            props = row["Properties"]
            self.assertEqual((1564, y), tuple(int(props["origin"][k]) for k in "xy"))
            self.assertIs(props["FacesRight"], True)
            self.assertNotIn("subid", {key.lower() for key in props})

    def test_rejects_wrong_direction_and_missing_or_reordered_markers(self):
        for owner in self.owners:
            for props in (dict(FacesRight=False), dict(FacesRight=1), dict(subid=1)):
                with patch.dict(owner["Properties"], props), self.assertRaises(ValueError):
                    self.validate()
        a, b = (self.rows.index(e) for e in self.owners[:2])
        self.rows[a], self.rows[b] = self.rows[b], self.rows[a]
        with self.assertRaises(ValueError):
            self.validate()
        self.rows[a], self.rows[b] = self.rows[b], self.rows[a]
        self.rows.remove(self.owners[0])
        self.native.remove(next(e for e in self.native if e["type"] == 2 and e["id"] == 30))
        with self.assertRaises(ValueError):
            self.validate()


if __name__ == "__main__":
    unittest.main()

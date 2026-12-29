"""B51. X2 USA stage 03. Exercise both hook directions and visit orders."""

from copy import deepcopy
import os
import unittest

from annotated_routines import load_game
import native_x2_jelly_chain as jelly


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the private X2 USA image")
class JellyChain(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.routes = jelly.evidence(load_game("X2"))

    def test_both_facing_directions_and_damage_gate(self):
        for left, right in zip(self.routes[:4], self.routes[4:], strict=True):
            self.assertEqual(left["contacts"], right["contacts"])
            total_x, total_y = (2986, 3219) if right["index"] == 87 else (2012, 3188)
            by_age = {r["age"]: r for r in right["rows"]}
            for row in left["rows"]:
                if row["lookup"]:
                    mirror = by_age[row["age"]]
                    self.assertEqual(mirror["lookup"], row["lookup"])
                    self.assertEqual([a+b for a, b in zip(row["body"], mirror["body"], strict=True)],
                                     [total_x, total_x, total_y])
                    for field in ("tip", "late"):
                        self.assertEqual(mirror[field][0]+row[field][0], total_x)
                        self.assertEqual(mirror[field][2]+row[field][2], 0)
                    self.assertEqual(mirror["result"][0][2] ^ row["result"][0][2], 64)
        self.assertEqual(sum(len(r["contacts"]) for r in self.routes), 14)
        self.assertEqual(sum(len(r["controls"]) for r in self.routes), 6)

    def test_turn_without_motion_and_the_first_visit_after_contact(self):
        for route in self.routes:
            rows = {r["age"]: r for r in route["rows"]}
            turn, = (r for r in rows.values() if r["tip"][4] == 2 and r["late"][4] == 4)
            self.assertEqual(turn["tip"][0], turn["late"][0])
            self.assertEqual(turn["tip"][2], -turn["late"][2])
            last = route["contacts"][-1]
            self.assertEqual(turn["age"], (29 if route["charged"] else 19) if route["distance"] == 64 else last-1)
            self.assertEqual(rows[last+1]["release"], route["distance"] != 176)
            self.assertEqual(rows[last]["late"], rows[last+1]["tip"])

    def test_reject_altered_work(self):
        for index, age, field, part in ((0, 8, "after", 3), (1, 14, "scan", 2), (1, 14, "result", 6),
                                       (1, 16, "result", 1), (2, 19, "tip", 2), (3, 30, "result", 7),
                                       (3, 31, "after", 1), (6, 19, "result", 2), (7, 30, "lookup", 3)):
            route = deepcopy(self.routes[index])
            row, = (r for r in route["rows"] if r["age"] == age)
            vector = row[field][0] if field in ("scan", "lookup", "result") else row[field]
            vector[part] += 1
            with self.subTest(case=(index, age, field, part)), self.assertRaises(ValueError):
                jelly.verify(route)


if __name__ == "__main__":
    unittest.main()

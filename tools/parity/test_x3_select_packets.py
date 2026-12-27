"""Pin both cursor widths and the X3 caller against the project revisions."""
import copy
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_select_packets as q


class QueueContract(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = json.loads((q.DEST/"observed.json").read_bytes())

    def test_both_readers_and_the_planner_use_different_ends(self):
        for name, body in q.documents(self.data).items():
            self.assertEqual((q.DEST/name).read_text(encoding="utf-8"), body)
        plan = q.check_planner(self.data["planner"], self.data["entries"][0]["streams"])
        self.assertEqual(plan["rows"]["together"], [256, 26, [27, 28654, 6216, 26, 35910]])
        self.assertEqual(plan["rows"]["end2048"], [2048, 8, []])
        self.assertEqual(self.data["x2"]["together"][0]["ends"], [58, 102, 124, 164, 210, 0])
        self.assertEqual(self.data["x2"]["together"][0]["dma"], 0)
        self.assertEqual([r["dma"] for r in self.data["x2"]["split"]], [12, 14])
        for game, spin in (("X1", "80:BA5E"), ("X2", "7E:245D"), ("X3", "7E:24A3")):
            self.assertEqual(self.data["boundaries"][game], [[254, 254, 1], [255, 255, 1], [256, 0, 0]])
            w = self.data["queues"][game]["long"]
            self.assertEqual(w["together"], [256, 26, "return"])
            self.assertEqual(w["end2047"], [2047, 8, "return"])
            self.assertEqual(w["end2048"], [2048, 8, spin])

    def test_reject_bad_end_or_count(self):
        for key in ("end255", "splitB", "zero"):
            plan = copy.deepcopy(self.data["planner"])
            if key == "zero":
                plan["rows"][key][2] = [0]*5
            elif key == "end255":
                plan["rows"][key][0] = 256
            else:
                plan["rows"][key][2][0] -= 1
            with self.subTest(key=key), self.assertRaises(ValueError):
                q.check_planner(plan, self.data["entries"][0]["streams"])

    def test_source_lengths_and_termination(self):
        for entry, n, size, rows, gap in zip(self.data["entries"], (10, 9), (503, 661), (51, 44), (5, 12), strict=True):
            self.assertEqual(len(entry["streams"]), n)
            self.assertEqual(sum(s["length"] for s in entry["ranges"]), size)
            self.assertEqual(sum(len(s["records"]) for s in entry["streams"]), rows)
            self.assertEqual(entry["unassigned"], gap)
        self.assertEqual(self.data["x3"]["byWeaponCount"], [1, 8, 28, 56, 70, 56, 28, 8, 1])
        self.assertEqual(self.data["x3"]["grants"], 1024)

    @unittest.skipUnless(all(os.getenv("XSHARP_TEST_ROM_"+g) for g in q.READERS), "Requires all three USA images")
    def test_producers_grants_register_programming_and_wrap(self):
        images = {g: q.asm.load_game(g) for g in q.READERS}
        self.assertEqual(q.study(images, self.data["planner"]), self.data)
        for game, profile in q.PROFILES.items():
            im = images[game]
            _, start = q.pointers(im, profile.directory, profile.bound)
            with self.assertRaises(ValueError):
                q.parse(im, profile, 0, start, start+1)


if __name__ == "__main__":
    unittest.main()

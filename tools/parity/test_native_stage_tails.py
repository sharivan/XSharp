"""Check staging history independently of the editor's decompression length."""
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_stage_tails as tails


def record(game):
    return json.loads((tails.DEST/(game.lower()+".json")).read_text(encoding="utf-8"))


class StageHistory(unittest.TestCase):
    def test_histories_are_contiguous_and_bounded(self):
        data = {g: record(g) for g in tails.LIMITS}
        tails.asm.verify(tails.documents(data), tails.DEST)
        for g, info in data.items():
            _, first, end = tails.LIMITS[g]
            self.assertEqual(info["revision"], tails.asm.REVISIONS[g])
            self.assertLessEqual(info["maxObjectEnd"], first)
            self.assertEqual(len(info["runs"]), 3)
            self.assertEqual(len({r["finalHash"] for r in info["runs"]}), 3)
            for run in info["runs"]:
                last = tails.sha256(bytes((i+run["pattern"]) & 255 for i in range(first, end))).hexdigest()
                for job in run["jobs"]:
                    self.assertEqual(last, job["before"])
                    self.assertEqual(job["tailWrites"], sum(job["sites"].values()))
                    self.assertEqual(job["tailWrites"], max(0, min(job["written"], end)-first))
                    self.assertEqual(sum(x["count"] for x in job["owner"]), end-first)
                    self.assertTrue(job["dma"])
                    if not job["tailWrites"]:
                        self.assertEqual(job["after"], last)
                    last = job["after"]
                self.assertEqual(run["finalHash"], last)
                self.assertEqual(run["finalOwners"], run["jobs"][-1]["owner"])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set X2 USA")
    def test_x2_stage_select_survives_each_checkpoint(self):
        data = tails.measure("X2")
        self.assertEqual(data, record("X2"))
        first, *others = data["runs"]
        self.assertEqual(first["jobs"][0]["sites"], {"00:B2DA": 224})
        self.assertEqual(first["jobs"][0]["resource"], "37")
        self.assertEqual(first["finalOwners"], [dict(first="7F:6320", owner="37", count=224)])
        self.assertEqual(first["checkpoints"], list(range(6)))
        for n in range(6):
            self.assertEqual([r["resource"] for r in first["jobs"] if r["name"] == f"point-{n}"],
                             ["0F", "22", "1C", "0A"])
        for run in others:
            self.assertEqual(run["finalOwners"], [dict(first="7F:6320", owner="initial", count=224)])

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set X3 USA")
    def test_x3_reload_preserves_partial_overwrite(self):
        data = tails.measure("X3")
        self.assertEqual(data, record("X3"))
        first, second, prior = data["runs"]
        self.assertEqual(first["checkpoints"], list(range(7)))
        for n in range(7):
            self.assertEqual([r["resource"] for r in first["jobs"] if r["name"] == f"point-{n}"],
                             ["0F", "83", "1B"] + (["81"] if n == 3 else []))
        for run in first, second:
            self.assertEqual(run["finalOwners"], [dict(first="7F:7DA0", owner="initial", count=96)])
        self.assertEqual(prior["jobs"][0]["sites"], {"00:B7EB": 21, "00:B7AC": 75})
        self.assertEqual(prior["jobs"][1]["sites"], {"00:B7EB": 8, "00:B7AC": 24})
        self.assertEqual(prior["finalOwners"], [dict(first="7F:7DA0", owner="0D", count=32),
                                               dict(first="7F:7DC0", owner="27", count=64)])


if __name__ == "__main__":
    unittest.main()

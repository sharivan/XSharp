"""Validate the secondary arm report independently of private inputs."""
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_arm_secondary as report


def fixture():
    source, managed = {}, {}
    for k in report.CASES:
        source[k], managed[k] = [], []
        press, origin = (5, 220) if k == "tunnel" else (13, 420)
        for t in range(1, 47):
            r = dict.fromkeys(report.NATIVE, 0)
            r.update(t=t, visit=origin + t, raw=49152 if t == press else 32768,
                     mode=80 if press <= t <= press + 10 else 0, shotX=123, shotY=212,
                     emitted=int(t == press + 8))
            source[k].append(r)
            m = dict(r, weapon=r["emitted"], reservedX=123, reservedY=212)
            managed[k].append([m.get(c, 0) for c in report.MANAGED])
    return source, managed


def change(rows, visit, field, value):
    rows[visit - 1][report.MANAGED.index(field)] = value


class ArmSecondaryTests(unittest.TestCase):
    def test_launch_alignment_and_entry_differ_independently(self):
        a, b = fixture()
        q = b["tunnel"]
        change(q, 12, "emitted", 1)
        change(q, 12, "weapon", 1)
        change(q, 12, "shotY", 210)
        change(q, 13, "emitted", 0)
        change(q, 5, "remaining", 1)
        change(q, 4, "script", 42)
        out = report.analyze(a, b)
        self.assertEqual(out["tunnel"]["launchDelta"], {"t": -1, "x": 0, "y": -2})
        offsets = out["tunnel"]["firstDelta"]
        self.assertEqual(offsets["emitted"]["different"], 2)
        self.assertEqual(offsets["remaining"]["first"]["t"], 5)
        self.assertEqual(offsets["script"], dict(first=None, compared=11, different=0))
        self.assertEqual(out["open"]["launchDelta"], {"t": 0, "x": 0, "y": 0})

    def test_malformed_markers_and_missing_rows(self):
        for f in (lambda a, b: a["open"].pop(3),
                  lambda a, b: a["tunnel"][4].update(raw=0),
                  lambda a, b: change(b["tunnel"], 13, "weapon", 0),
                  lambda a, b: change(b["open"], 3, "mode", 256),
                  lambda a, b: b["open"].pop(),
                  lambda a, b: b.pop("tunnel")):
            a, b = fixture()
            f(a, b)
            with self.assertRaises(ValueError):
                report.analyze(a, b)
        a, b = fixture()
        change(b["open"], 22, "emitted", 1)
        change(b["open"], 22, "weapon", 1)
        with self.assertRaises(ValueError):
            report.analyze(a, b)

    def test_absent_managed_launch_remains_visible(self):
        a, b = fixture()
        change(b["tunnel"], 13, "emitted", 0)
        change(b["tunnel"], 13, "weapon", 0)
        hashes = {p: "0" * 64 for p in (*report.FILES, *report.visits.SUPPORT)}
        docs = report.documents(a, b, hashes)
        row = json.loads(docs["comparison.json"])["outcomes"]["tunnel"]
        self.assertIsNone(row["managedLaunch"])
        self.assertNotIn("launchDelta", row)
        self.assertEqual(len(docs["managed.csv"].splitlines()), 92)
        self.assertEqual(len(docs["native.csv"].splitlines()), 93)


if __name__ == "__main__":
    unittest.main()

"""P04. Validate the independent capsule recording, HDMA mirrors and paired replays."""
from copy import deepcopy
import json
import os
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

import linux_x2_moth_capsule as replay


def read():
    return json.loads(replay.RECEIPT.read_bytes())


class CaptureContract(unittest.TestCase):
    def test_independent_cpu_and_callback_totals(self):
        data = read()
        cpu = json.loads(replay.capsule.DEST.with_suffix(".json").read_bytes())
        m = data["measurements"]
        self.assertEqual(replay.render(data), replay.RECEIPT.with_suffix(".md").read_text(encoding="utf-8"))
        self.assertEqual(cpu["lowBytes"], data["proof"]["samples"] * 8192)
        self.assertEqual(cpu["holds"], m["blocked"])
        self.assertEqual(cpu["transfers"], m["transfers"])
        self.assertEqual(sum(cpu["controllers"].values()), m["extra"])
        self.assertEqual(sum(cpu["sites"].values()) + m["extra"], m["callbacks"])
        self.assertEqual(sum(v[0] for v in m["transfers"].values()), 2978)
        self.assertEqual(sum(v[1] for v in m["transfers"].values()), 1241344)
        edge = m["boundary"]
        self.assertEqual(cpu["increment"][1:3], [edge["fetch"][0], edge["writes"][1][3]])
        self.assertEqual(cpu["increment"][3], edge["writes"][1][3] + 8)
        self.assertEqual(cpu["release"][0][2:], [edge["vector"][3], edge["delay"]])
        self.assertNotEqual(cpu["release"][1][2:], [edge["vector"][3], edge["delay"]])

    def test_both_recording_modes_keep_muting_and_bank_mirrors(self):
        self.assertEqual(replay.live.reference(replay.CASE)["inputs"], 1468)
        self.assertEqual(len(set(replay.SITES)), 63)
        with TemporaryDirectory() as folder:
            for mode in replay.live.MODES:
                lua = replay.script(Path(folder), mode)
                for token in ("local LAST = 1468", "client.SetSoundOn(false)", "movie.getreadonly()",
                              "0x0902,0x09CE,0x09CC", "0x010000,0x020000,0x7E0000",
                              "local last=i==LAST and movie.length()==i",
                              "local STEP = " + str(mode == "paused-a").lower(),
                              " or ".join("i==" + str(i) for i in replay.SCREENS)):
                    self.assertIn(token, lua)
            with self.assertRaises(ValueError):
                replay.script(Path(folder), "unknown")

    def test_receipt_refuses_modified_gate_or_clock(self):
        for path in (("proof", "images"), ("proof", "samples"), ("measurements", "boundary", "delay"),
                     ("measurements", "blocked", 0), ("measurements", "ports"),
                     ("measurements", "boundary", "writes", 1, 0),
                     ("measurements", "transfers", "general", 1), ("measurements", "extra")):
            data = read()
            target = data
            for k in path[:-1]:
                target = target[k]
            target[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                replay.verify(data)

    def test_last_write_status_and_return_address(self):
        b = read()["measurements"]["boundary"]
        groups = {848: [dict(pc=0x08A5D1, frame=848, cycles=3194832112, v=247, h=133, d=2520, x=49, p=55)],
                  849: [dict(pc=0x7E2000, frame=849, cycles=3195159062, v=225, h=30, stacked=33027, status=54)]}
        ports = [dict(frame=0, pc=0x8103, cycles=2892112572, bus=0)]
        for w, status in zip(b["writes"], [4, 53], strict=True):
            ports.append(dict(frame=848, bus=w[0], pc=w[1], value=w[2], cycles=w[3], v=w[4], h=w[5], p=status))
        self.assertEqual(replay.boundary(groups, ports), b)
        for before, changes in ((True, {"p": 55}), (True, {"bus": 0x0902}), (True, {"value": 112}),
                                (False, {"stacked": 0x8100}), (False, {"cycles": 3195159048})):
            calls, writes = deepcopy((groups, ports))
            (writes[2] if before else calls[849][0]).update(changes)
            with self.subTest(changes=changes), self.assertRaises(ValueError):
                replay.boundary(calls, writes)


@unittest.skipUnless(os.getenv("XSHARP_TEST_X2_CAPSULE_PAIR") and os.getenv("XSHARP_TEST_SCENE_DIR"),
                     "Requires the private capsule replays and the independent low-WRAM series")
class PairedCapture(unittest.TestCase):
    def test_both_captures_and_selected_screens(self):
        data = replay.paired(Path(os.environ["XSHARP_TEST_X2_CAPSULE_PAIR"]),
                             Path(os.environ["XSHARP_TEST_SCENE_DIR"]))
        self.assertEqual(data, read())


if __name__ == "__main__":
    unittest.main()

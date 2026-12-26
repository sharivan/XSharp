"""Validate the stage 01 Linux evidence without the private media."""
from collections import Counter
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x3_checkpoint as cp


class CheckpointTests(unittest.TestCase):
    def test_two_homes_and_rows_follow_the_live_scene_table(self):
        w = bytearray(131072)
        for x, scene, expected in ((2552, 30, cp.CLOSED), (2808, 31, cp.OPEN)):
            for dx in (0, 16):
                u = x + dx
                page = 0xE800 + 5*32 + (u >> 8)
                w[page] = scene + int(dx > 0)
            for j, value in enumerate(expected):
                u = x + 16*(j//3)
                v = 1415 + 16*(j % 3)
                start = 0x2800 + 512*(scene+j//3) + ((v & 255) >> 4)*32 + ((u & 255) >> 4)*2
                w[start:start+2] = value.to_bytes(2, "little")
            self.assertEqual(cp.door_cells(w, x), expected)

    def test_doors_and_programs_have_different_strides(self):
        w = bytearray(131072)
        p, q = 0x1578, 0x1838
        w[p], w[p+1], w[p+10], w[p+23] = 1, 8, 17, 137
        w[p+26:p+28] = (2808).to_bytes(2, "little")
        w[q], w[q+1], w[q+10], w[q+11], w[q+19] = 129, 4, 51, 3, 12
        w[q+20:q+22] = bytes([153, 129])
        self.assertEqual(cp.object_rows(w), ([(p, 2808, 8, 9, 0)], [(3, 4, 0x8199, 12)]))
        w[p], w[q] = 0, 0
        self.assertEqual(cp.object_rows(w), ([], []))

    def test_full_and_bare_layer_changes_can_be_occluded(self):
        grid = {"bg1": bytes([28, 29, 29]), "bg2": bytes([65, 65, 0])}
        p = {"bg1": [1, 2, 2], "bg2": [3, 3, 0], "normal": [1, 4, 2], "noobj": [1, 2, 2]}
        q = {"bg1": [5, 6, 6], "bg2": [7, 7, 0], "normal": [5, 4, 6], "noobj": [5, 6, 6]}
        result = cp.compare_layers((p, grid), (q, grid))
        self.assertEqual(result["bg1"], dict(differing=3, throughNoObj=3, throughNormal=2,
                                             byIndex={"1C": 1, "1D": 2}))
        self.assertEqual(result["bg2"]["throughNoObj"], 0)
        self.assertEqual(result["bg2"]["throughNormal"], 0)
        other = dict(grid, bg1=bytes([28, 28, 29]))
        with self.assertRaises(ValueError):
            cp.compare_layers((p, grid), (q, other))

    def test_alignment_uses_relative_frame_and_all_planes(self):
        first = {p: bytes([i]) for i, p in enumerate(cp.PLANES)}
        second = dict(first, bg2=b"wrong")
        states = {"start": {1231: dict(x=11, sub=20)}, "respawn": {7952: dict(x=11, sub=21)}}
        images = {"start": {1231: first}, "respawn": {7952: second}}
        result = cp.compare_respawn(states, images)
        self.assertEqual(result["matchingRgba"], dict(normal=1, bg1=1, bg2=0, noobj=1))
        self.assertEqual(result["differingFields"], {"sub": 1})


class PublishedCheckpoint(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        root = cp.series.audit.ROOT/"docs/parity/cloud-reviews"
        cls.receipt = json.loads((root/"linux-x3-checkpoint.json").read_text("utf-8"))
        cls.guide = (root/"linux-x3-checkpoint.md").read_text("utf-8")

    def test_receipt_and_guide_come_from_the_same_study(self):
        r = self.receipt
        self.assertEqual(cp.guide(r), self.guide)
        self.assertEqual(r["romSha1"], cp.series.audit.REVISIONS["X3"])
        self.assertEqual(set(r["warnings"]), set(cp.TRIALS))
        self.assertEqual(len(cp.TRIALS), 19)
        self.assertEqual(r["routes"], {k: t.pilot_hash for k, t in cp.TRIALS.items() if t.pilot_hash})
        self.assertEqual([v["cpu"] for v in r["busBeforeAdvance"][-2:]], ["39C05A", "3DFF59"])
        self.assertEqual([v["listBefore"] for v in r["busBeforeAdvance"][-2:]], [1, 2])
        self.assertEqual(r["decodedLayerDots"], 1835008)
        self.assertEqual({g: v["samples"] for g, v in r["runs"].items()},
                         dict(start=45, walk=57, dash=35, respawn=45))
        for v in r["runs"].values():
            self.assertEqual(set(v["rgbaSequences"]), set(cp.PLANES))
        self.assertEqual(r["runs"]["start"]["rgbaSequences"], r["runs"]["respawn"]["rgbaSequences"])
        self.assertNotEqual(r["runs"]["start"]["frameTableSha256"], r["runs"]["respawn"]["frameTableSha256"])
        self.assertFalse(r["afterLife"]["differingFields"])

    def test_palette_upload_and_strict_checkpoint_gate(self):
        states = self.receipt["sampledStates"]
        d = {s["frame"]: s for s in states["dash"]}
        w = {s["frame"]: s for s in states["walk"]}
        self.assertEqual((d[6645]["x"], d[6645]["sub"], d[6645]["resources"][2], d[6645]["checkpoint"]),
                         (2944, 230, 2, 0))
        self.assertEqual((d[6646]["checkpoint"], w[6654]["checkpoint"]), (1, 1))
        for rows, i in ((d, 6645), (w, 6654)):
            self.assertNotEqual(rows[i]["wram"], rows[i]["cgram"])
            self.assertEqual(rows[i]["wram"], rows[i+1]["cgram"])
            self.assertEqual(rows[i]["paletteSha256"], cp.MATCHED)
        counts = Counter((c["bg1"]["throughNormal"], c["bg2"]["differing"], c["bg2"]["throughNormal"])
                         for c in self.receipt["fixedCameraComparisons"])
        self.assertEqual(counts, {(48, 55168, 0): 6, (0, 0, 0): 10})

    def test_door_release_precedes_flag_clear_and_restart_keeps_an_idle_slot(self):
        states = self.receipt["sampledStates"]
        w = {s["frame"]: s for s in states["walk"]}
        self.assertEqual(w[6579]["mapCells"][1], list(cp.OPEN))
        self.assertEqual(w[6580]["mapCells"], [list(cp.CLOSED)]*2)
        self.assertEqual([w[i]["doorFlag"] for i in range(6579, 6582)], [128, 128, 0])
        self.assertEqual([w[i]["mask"] for i in range(6579, 6582)], [1, 0, 0])
        self.assertEqual(w[6580]["doors"], [])
        self.assertEqual(states["respawn"][0]["doors"], [[0x1548, 2808, 2, 0, 0]])
        self.assertEqual(states["respawn"][0]["programs"], [[6, 2, 0, 0]])


if __name__ == "__main__":
    unittest.main()

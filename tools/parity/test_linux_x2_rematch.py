"""Recheck the published pad evidence without any private captures."""
from copy import deepcopy
import json
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import linux_x2_rematch as rematch


class PadContract(unittest.TestCase):
    def test_do_not_alias_duplicate_callbacks_or_absent_contacts(self):
        frames = {100: [{"site": "x"}, {"site": "y"}]}
        self.assertEqual(rematch.row_at(frames, 100, "y"), {"site": "y"})
        with self.assertRaises(ValueError):
            rematch.row_at(frames, 100, "z")
        frames[100].append(dict(site="x"))
        with self.assertRaises(ValueError):
            rematch.row_at(frames, 100, "x")

    def test_player_status_has_its_own_offsets(self):
        w = bytearray(131072)
        for p in (0x9D8, 0xD18):
            w[p+1:p+4] = bytes([2, 30, 4])
            w[p+5:p+7] = bytes([0xD0, 1])
            w[p+8:p+10] = bytes([0x40, 4])
            w[p+23], w[p+15] = 142, 128
        self.assertEqual(rematch.actor(w, 0x9D8), dict(phase=[30, 4], x=464, y=1088, image=14, marker=128))
        self.assertEqual(rematch.actor(w, 0xD18)["phase"], [2, 30])

    def test_reader_uses_the_previous_height_until_the_first_hold(self):
        self.assertEqual([rematch.heights(t) for t in range(4)], [
            (626, 8, 0, 0), (626, 8, 1264, 0), (626, 8, 1263, 1263), (1263, 0xFF11, 1262, 1262)])
        self.assertEqual([rematch.heights(t)[3] for t in range(2, 130)], list(range(1263, 1135, -1)))
        self.assertEqual(rematch.heights(129), (1137, 0xFF8F, 1136, 1136))
        for t in range(130, 177):
            self.assertEqual(rematch.heights(t), (1136, 0xFF90, 1136, 1136))
        for t in (-1, 177):
            with self.assertRaises(ValueError):
                rematch.heights(t)

    def test_input_at_the_second_pad_before_and_after_the_transfer(self):
        frames, sites = {}, {"0098F6": [1391, 1905, 2286]}
        point = (344, 890)
        inputs = [(352, 894), (344, 895), (367, 895), (368, 895)]
        outputs = [point, (344, 895), (367, 895), (368, 895)]
        for j, (site, tick) in enumerate(zip(rematch.CONTACTS, (182, 191, 215, 239, 239, 239))):
            k = 1905+tick
            slots = sites[site] = [0, k]
            self.assertEqual(slots[1]-1905, tick)
            x, y = inputs[min(j, 3)]
            frames.setdefault(k, []).append(dict(site=site, b09CC=1, tick=tick, b1FD9=0, b1FB4=4 if j>3 else 1,
                b1F36=128 if j==5 else 0, b00D2=4, w15DD=344, w15E0=890, w09DD=x, w09E0=y))
            x, y = outputs[min(j, 3)]
            frames[k+1] = [dict(site="state", b00D2=14 if tick==239 else 4, b1FB4=4 if tick==239 else 1,
                                b1F36=128 if tick==239 else 0, w09DD=x, w09E0=y)]
        for i, site in enumerate(("00DA55", "00DA6D")):
            frames[2176+i] = [dict(site=site, b1FB4=4, b1F36=128 if i==0 else 0, w1F40=0, b1FD9=0)]
        self.assertEqual(rematch.pad_sequence(frames, sites, 1)["clearCounters"], [2176, 2177])
        for k, j, key, v in ((2087, 0, "b1FD9", 4), (2144, 1, "b1FB4", 1), (2177, 0, "w1F40", 1136)):
            bad = deepcopy(frames)
            bad[k][j][key] = v
            with self.assertRaises(ValueError):
                rematch.pad_sequence(bad, sites, 1)
        frames[2144].reverse()
        with self.assertRaises(ValueError):
            rematch.pad_sequence(frames, sites, 1)

    def test_background_two_on_the_subscreen_and_a_missing_second_operand(self):
        p = [1, 0x1400, 0x1442]
        self.assertEqual(rematch.blend(0, 31, p, 2), 31)
        self.assertEqual(rematch.blend(1, 1, p, 0), 0x1400)
        self.assertEqual(rematch.blend(1, 1, p, 2), 0x1421)
        self.assertEqual(rematch.blend(1, 31, p, 2), 0x080F)


class PublishedRoute(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        root = rematch.series.audit.ROOT / "docs/parity/cloud-reviews"
        cls.record = json.loads((root/"linux-x2-rematch.json").read_text("utf-8"))
        cls.markdown = (root/"linux-x2-rematch.md").read_text("utf-8")

    def test_guide_game_and_both_routes(self):
        r = self.record
        self.assertEqual(rematch.guide(r), self.markdown)
        self.assertEqual(r["romSha1"], rematch.series.audit.REVISIONS["X2"])
        self.assertEqual(r["routes"], {k: v.pilot_hash for k, v in rematch.TRIALS.items()})
        self.assertEqual(r["observations"]["samples"], 40)
        self.assertEqual(r["observations"]["frameTableSha256"],
                         "FF0B409408DD013BBA253622C74CDF4849C697589A13C4B0A51EAFBAD6AFF8DF")
        self.assertEqual(r["observations"]["rgbaSequences"], {
            "normal": "50E82CFD4DF332F36962153B798D657DA5B7019C5BDA4287FA6569D8A2174DF8",
            "no-water": "A1E9803E225420FAA14C74DCC798418C486D84E4AE13A6AE102D725CC7BB495F",
        })
        self.assertEqual([[m["advance"] for m in p["steps"]] for p in r["pads"]],
                         [[1736, 1738, 1762, 1786], [2088, 2097, 2121, 2145]])
        self.assertEqual([p["clearCounters"] for p in r["pads"]], [[1817, 1818], [2176, 2177]])

    def test_loading_is_distinct_from_ready_and_first_store(self):
        r = self.record["room"]
        self.assertEqual((r["firstReaderCounter"], r["entryCounter"], r["heldClock"], r["heldAdvances"],
                          r["stores"]), (2257, 2286, 182, 30, 128))
        by_frame = {q["advance"]: q for q in self.record["snapshots"]}
        self.assertEqual([by_frame[i]["latch"] for i in (2285, 2286)], [0, 1])
        self.assertEqual(by_frame[2287]["player"]["phase"], [34, 0])
        self.assertEqual(by_frame[2317]["body"], dict(phase=[0, 4], x=464, y=1088, image=14, marker=128))
        self.assertEqual(by_frame[2317]["player"], dict(phase=[30, 2], x=304, y=1088, image=27, marker=130))
        self.assertEqual([by_frame[i]["writerPhase"] for i in (2445, 2446)], [4, 2])
        self.assertEqual(r["records"][1]["order"], ["02E389", "04D924", "04DA2D"])
        for q in r["records"]:
            self.assertEqual((q["reader"], int(q["vofs"], 16), q["private"], q["shared"]),
                             rematch.heights(q["tick"]))

    def test_changing_only_the_scroll_source_reproduces_the_error(self):
        m = {q["advance"]: q for q in self.record["images"] if "currentMisses" in q}
        self.assertEqual(len(m), 14)
        self.assertEqual(sum(x["previousMisses"] for x in m.values()), 0)
        self.assertEqual(sum(x["currentMisses"] for x in m.values()), 63555)
        self.assertEqual(sum(x["fullWater"] for x in m.values()), 13714)
        self.assertEqual([m[i]["mixedWithBg2"] for i in (2317, 2318)], [658, 0])
        self.assertEqual(m[2319]["currentMisses"], 56606)
        self.assertEqual([m[i]["firstChangedRow"] for i in range(2317, 2324)], [0]*3 + [None]*4)
        self.assertEqual([m[i]["firstChangedRow"] for i in range(2442, 2449)], [116,115,114,113,112,111,111])


if __name__ == "__main__":
    unittest.main()

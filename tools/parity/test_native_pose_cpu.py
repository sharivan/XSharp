"""Execute native pose queue entries, including X2's recorded frame cache."""
import csv
from hashlib import sha256
import io
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_pose_programs as pose
from native_probe import Probe


def cached(image, flags, cached, force, page, table, base):
    cpu = Probe(image, db=6, d=0x9D8, s=0x2FF)
    cpu.put(0x0CD8, 0x40 if force else 0)
    cpu.put(cpu.d+0xA4, cached)
    cpu.put(cpu.d+0x10, 255)
    cpu.put(cpu.d+0x17, flags)
    cpu.put(cpu.d+0x18, page)
    cpu.put(cpu.d+0x31, table, 2)
    cpu.put(0x7F81FE, base, 2)
    cpu.run(0x08949C, stop={0x0894B3})
    requests = []
    for entry in range(0x500, 0x500+cpu.byte(0xA4), 8):
        requests.append((cpu.byte(entry), cpu.word(entry+1),
                         cpu.byte(entry+7) << 16 | cpu.word(entry+5), cpu.word(entry+3)))
    return cpu, requests


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class PlayerCache(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = pose.asm.load_game("X2")

    def test_same_pose_suppresses_request_unless_bit_six_forces_the_call(self):
        for force in (False, True):
            for previous in (1, 0):
                for pending in (False, True):
                    flags = 128 if pending else 0
                    cpu, queue = cached(self.image, flags, previous, force, 0, 0x9609, 0)
                    called = force or previous != 0
                    self.assertEqual(0x08C9B8 in cpu.trace, called)
                    self.assertEqual(cpu.byte(cpu.d+0xA4), 0)
                    self.assertEqual(cpu.byte(cpu.d+0x17), 0 if called else flags)
                    self.assertEqual(bool(queue), called and pending)
                    self.assertEqual((cpu.d, cpu.db, cpu.m, cpu.ix), (0x9D8, 6, 8, 8))

    def test_empty_pose_clears_pending_only_on_call(self):
        d = pose.catalogue("X2", self.image)
        table, = [t for t in d["tables"] if t["address"] == "05:9609"]
        index = next(i for i, target in enumerate(table["targets"]) if not d["lists"][target])
        for force in [0, 1]:
            cpu, queue = cached(self.image, 128 | index, index, force, 255, 0x9609, 0xFFF0)
            self.assertEqual(cpu.byte(cpu.d+0x17), index if force else index | 128)
            self.assertEqual(cpu.byte(0xA4), 0)
            self.assertFalse(queue)

    def test_existing_gap_jumps_capture_in_order_without_elapsed_cycle_claims(self):
        root = pose.asm.ROOT/"XSharp.Tests/Fixtures/X2"
        meta = json.loads((root/"x2-player-graphics-source.json").read_text(encoding="utf-8-sig"))
        text = (root/"player-graphics-transfers-gap.csv").read_text(encoding="utf-8-sig")
        self.assertEqual(meta["fixture_sha256"], sha256(text.encode()).hexdigest().upper())
        self.assertEqual(meta["rom_sha1"].lower(), pose.asm.REVISIONS["X2"])
        rows = list(csv.DictReader(io.StringIO(text)))
        self.assertEqual(len(rows), meta["logic_updates"])
        cache = int(rows[0]["cached_frame"])
        emitted = count = total = 0
        for update, row in enumerate(rows, 1):
            # The receipt records logic callbacks. Video frame 2185 has no row.
            self.assertEqual(update + (update >= 2185), int(row["frame"]))
            self.assertEqual(cache, int(row["cached_frame"]), update)
            cpu, queue = cached(self.image, int(row["frame_flags_before"]), cache,
                                int(row["force"]), int(row["page"]), int(row["table"]),
                                int(row["loaded_base"]))
            cache = cpu.byte(cpu.d+0xA4)
            self.assertEqual(cpu.byte(cpu.d+0x17), int(row["frame_flags_after"]), update)
            self.assertEqual(cache, int(row["frame_flags_after"]) & 127, update)
            actual = ";".join(":".join(map(str, fields)) for fields in queue)
            self.assertEqual(row["transfers"], actual, update)
            emitted += bool(queue)
            count += len(queue)
            total += sum(r[-1] for r in queue)
        self.assertEqual((emitted, count, total),
                         (meta["requests"], meta["transfers"], meta["transfer_bytes"]))


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_"+g) for g in pose.PROFILES),
                     "Requires the three USA images")
class PoseWorkers(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: pose.asm.load_game(g) for g in pose.PROFILES}
        cls.reports = {g: pose.catalogue(g, image) for g, image in cls.images.items()}

    def test_backward_references_and_clean_entry_leave_data_bank_and_status_intact(self):
        for g, d in self.reports.items():
            for row in d["wrapped"]:
                t, = [v for v in d["tables"] if v["address"] == row["table"]]
                for dirty in (False, True):
                    cpu = pose.probe(self.images[g], d, t, int(row["pose"], 16), pending=dirty)
                    self.assertEqual(cpu.s, 0x2FF)
                    self.assertEqual(cpu.byte(pose.PROFILES[g].cursor) != 0, dirty)

    def test_source_word_wraps_independently_and_last_possible_request_ends_at_cursor_zero(self):
        for g, d in self.reports.items():
            t = next(t for t in d["tables"] if len(t["targets"]) > 80)
            i = next(i for i, addr in enumerate(t["targets"]) if d["lists"][addr])
            rows = d["lists"][t["targets"][i]]
            start = 256-8*len(rows)
            cpu = pose.probe(self.images[g], d, t, i, page=255, base=0xFFFF, cursor=start, budget=255)
            self.assertEqual(cpu.byte(pose.PROFILES[g].cursor), 0)
            self.assertEqual(cpu.byte(0x507+start), pose.snes(rows[0]["source"]) >> 16)
            with self.assertRaises(ValueError):
                pose.probe(self.images[g], d, t, i, cursor=start+1)

    def test_x3_bias_path_including_empty_selection(self):
        d = self.reports["X3"]
        t = next(t for t in d["tables"] if t["address"] == "05:CE45")
        for i in (0, 4, 67, 99):
            for pending in (True, False):
                cpu = pose.probe(self.images["X3"], d, t, i, extra=0x1000, page=0xFD, pending=pending)
                self.assertEqual(cpu.word(6), 0x1000)


if __name__ == "__main__":
    unittest.main()

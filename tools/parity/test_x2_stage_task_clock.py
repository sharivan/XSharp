"""Check the scheduler edge rules and optional private task comparisons."""
import csv
import hashlib
import os
import struct
from pathlib import Path
import tempfile
import unittest

import x2_stage_task_clock as task


FIELD = 262 * 1364
BLANK = 225 * 1364


def callback(display=1, pc=0x7E2000, tick=BLANK + 112, v=225, h=28):
    return [display, pc, tick, v, h] + [0] * (len(task.FIELDS.split(",")) - 5)


class TaskObservation(unittest.TestCase):
    def read(self, *rows, count=1):
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder, "events.csv")
            with path.open("w", newline="", encoding="ascii") as out:
                writer = csv.writer(out)
                writer.writerow(task.FIELDS.split(","))
                writer.writerows(rows)
            return list(task.read_events(path, count))

    def test_missing_reordered_or_duplicated_vector(self):
        self.assertEqual(len(self.read(callback(), callback(2, tick=FIELD+BLANK+112), count=2)), 2)
        for rows in ([callback()], [callback(), callback(1, tick=FIELD+BLANK+112)],
                     [callback(2), callback(1, tick=FIELD+BLANK+112)],
                     [callback(), callback(2, tick=3*FIELD-4+BLANK+112)]):
            with self.subTest(rows=rows), self.assertRaises(ValueError):
                self.read(*rows, count=2)

    def test_wrong_beam_record_size_site_or_clock(self):
        for row in (callback(h=29), callback(v=226), callback(pc=0x1234),
                    callback(tick=BLANK+113), callback()[:-1], callback()+[0]):
            with self.subTest(row=row), self.assertRaises(ValueError):
                self.read(row)
        with self.assertRaises(ValueError):
            self.read(callback(), callback(pc=0x8105))

    def test_even_long_dots_and_odd_short_line(self):
        for h, even, odd in [(1292, 323, 323), (1294, 323, 323), (1308, 326, 327),
                             (1312, 327, 328), (1352, 337, 338)]:
            for origin, dot in [(0, even), (FIELD, odd)]:
                rows = self.read(callback(tick=origin+BLANK+112),
                                 callback(1, 0x8105, origin+240*1364+h, 240, dot))
                self.assertEqual(rows[-1][4], dot)
        with self.assertRaises(ValueError):
            self.read(callback(tick=FIELD+BLANK+112), callback(1, 0x8105, FIELD+240*1364+1352, 240, 337))

    def test_a_field_can_resume_a_task_without_admitting_a_player(self):
        rows = self.read(callback(), callback(1, 0xDD18, BLANK+120, 225, 30),
                         callback(1, 0x812B, FIELD+10, 0, 2))
        self.assertNotIn(0xCEA4, {row[1] for row in rows})

    def test_observer_only_reads_state(self):
        text = task.script(Path("/private/test"), 2)
        self.assertEqual(len(set(task.SITES)), len(task.SITES))
        self.assertIn("event.on_bus_exec", text)
        self.assertIn("event.unregisterbyid", text)
        self.assertNotIn("lists.bin", text)
        text += task.script(Path("/private/test"), 2, lists=True)
        self.assertEqual(1, text.count("if pc==0xD36D then sample_scene(lists) end"))
        self.assertIn("(target or scene):write(", text)
        self.assertEqual(1, text.count("lists:close()"))
        for call in ("memory.write", "emu.setregister", "savestate.load", "joypad.set", "@SITES@", "@FIELDS@"):
            self.assertNotIn(call, text)

    def test_list_samples_follow_dispatches_instead_of_display_count(self):
        with tempfile.TemporaryDirectory() as folder:
            path = Path(folder) / "lists.bin"
            events = {0x7E2000: 3, 0xD36D: 2}
            for size in (0, 16383, 16385, 24576):
                path.write_bytes(bytes(size))
                with self.assertRaises(ValueError):
                    task.check_lists(path, events)
            path.write_bytes(bytes(16384))
            task.check_lists(path, events)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_X2_TASKS"), "Requires the X2 task observations")
class MothTaskClock(unittest.TestCase):
    def test_approach_through_the_dash_spark_after_the_second_shot(self):
        folder = Path(os.environ["XSHARP_TEST_X2_TASKS"], "Moth Stage (begin with neons)")
        memory = (folder / "scene-memory.bin").read_bytes()
        self.assertEqual(918 * 8192, len(memory))
        sites = (0xCE75, 0xCEA8, 0xCF26, 0xCF2F, 0xCF49, 0xDC50, 0xD25A, 0x812B)
        visits = range(492, 530)
        observed = [(n, pc, tick) for n, pc, tick, *_ in task.read_events(folder / "tasks.csv", 917)
                    if n in visits and pc in sites]
        self.assertEqual([(n, pc) for n in visits for pc in sites],
                         [(n, pc) for n, pc, _ in observed])
        clocks = b"".join(struct.pack("<Q", tick) for _, _, tick in observed)
        self.assertEqual("193ce263a13c1bf9e3628f9af5cc89479c614ffecec81b6e4e92a7371bc3e2eb",
                         hashlib.sha256(clocks).hexdigest())

        # Independent layout for WriteState in X2AirborneSearchTests.Approach.
        state = bytearray()
        changes = []
        for n in visits:
            b = memory[n*8192:(n+1)*8192]
            p = b[0x9D8:0xA98]
            slots = sum(bool(b[0x1818 + 32*i]) << i for i in range(40))
            if not changes or changes[-1][1] != slots:
                changes.append((n, slots))
            state.extend(p[2:4] + p[4:7] + b"\0" + p[7:10] + b"\0" + p[26:30] + p[0x5C:0x5E])
            state.extend(p[0x20:0x22] + p[17:18] + p[20:22])
            state.extend(p[a] for a in (19, 15, 23, 0xA4, 0x50, 0x57, 0x58, 0x35, 0x8F, 0xA5))
            state.extend(p[a] for a in (0x7D, 0x7E, 0x52, 0x55))
            for a in (0x1E5D, 0x1E60, 0x1E9D, 0x1EA0, 0x9D6):
                state.extend(b[a:a+2])
            state.extend(struct.pack("<BQ", b[0x9CC], slots))
        self.assertEqual([(492, 0xFF), (493, 0xCF), (500, 0x8F), (508, 0x8B), (512, 0x8F),
                          (516, 0x87), (517, 0x8F), (519, 0x87), (520, 0x07),
                          (525, 0x03), (529, 0x07)], changes)
        self.assertEqual(54 * len(visits), len(state))
        self.assertEqual("585c5887262b89ff787a6507d44ac938ad304a6299356f38c5e7c15725c206ba",
                         hashlib.sha256(state).hexdigest())


if __name__ == "__main__":
    unittest.main()

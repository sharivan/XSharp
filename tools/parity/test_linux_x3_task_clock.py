"""Offline controls for X3 beam reconstruction and direct vector observations."""
from pathlib import Path
from struct import pack_into
import unittest

from linux_x3_task_clock import Event, FIELD, collect, phases, review_samples, review_windows, script, wram


def edge(frame, pc, tick, v, h, **fields):
    values = dict.fromkeys(Event._fields, 0)
    values.update(frame=frame, pc=pc, tick=tick, v=v, h=h, **fields)
    return Event(**values)


class X3TaskClockTests(unittest.TestCase):
    def test_completed_and_pending_calls_do_not_own_a_suspended_record(self):
        from x3_task_work import suspended_emitter
        memory = bytearray(8192)
        pack_into("<HH", memory, 0x132, 0x8F22, 0x8DE2)
        for pc, slot in ((0x038F2C, 0xD98), (0x038F67, 0xB28), (0x038F6C, 0xAE8)):
            e = edge(1, 0x1FF3, 0, 225, 22, stackPC=pc, sp=0x12F, x=slot)
            self.assertIsNone(suspended_emitter(e, memory))

    def test_directory_index_live_in_x_is_not_a_slot_address(self):
        from x3_task_work import suspended_emitter
        memory = bytearray(8192)
        pack_into("<HHH", memory, 0x130, 0xD98, 0x8F0B, 0x8DE2)
        memory[0xDA2] = 0x26
        expected = dict(Slot=0xD98, Event=0x26, EmitReturn=0x8F0B, CallerReturn=0x8DE2)
        e = edge(1, 0x1FF3, 0, 225, 22, stackPC=0x038FB7, sp=0x12B, x=0x1B)
        self.assertEqual(expected, suspended_emitter(e, memory))
        pack_into("<H", memory, 0x130, 0xF0)
        for pc, sp in ((0x038FA5, 0x12B), (0x038FB0, 0x12B), (0x038FBE, 0x12D), (0x038FCB, 0x12B)):
            self.assertEqual(expected, suspended_emitter(e._replace(stackPC=pc, sp=sp, x=0xD98), memory))

    def test_full_scripts_retain_the_pinned_core_and_only_observe_private_windows(self):
        routes = [r for r in wram.references() if r["game"] == "x3" and review_samples(r)]
        ordinary = [r for r in wram.references() if r["game"] == "x3" and not review_samples(r)]
        self.assertEqual(3, len(routes))
        self.assertEqual(3, len(ordinary))
        self.assertTrue(all(not review_windows(r) for r in ordinary))
        self.assertEqual(11455, sum(r["inputs"] + 1 for r in routes + ordinary))
        self.assertEqual(38, sum(len(review_samples(r)) for r in routes))
        for ref in routes:
            frames = review_windows(ref)
            lua = script(Path("/private"), ref["inputs"], frames)
            self.assertIn("event.on_bus_exec_any", lua)
            self.assertIn("client.SetSoundOn(false)", lua)
            self.assertIn("client.speedmode(100)", lua)
            self.assertIn('movie.getheader()["Core"]=="BSNESv115+"', lua)
            self.assertIn(f"for frame = first + 1, {ref['inputs']} do", lua)
            self.assertNotIn("memory.write", lua)
            self.assertNotIn("joypad.set", lua)
        for frames in ([], [1, 1], [2, 1], [0], [10]):
            with self.assertRaisesRegex(ValueError, "window"):
                script(Path("/private"), 9, frames)

    def test_long_dots_short_line_and_an_unwatched_gap(self):
        # First event is H86 at line 225. V240 on the short field is
        # unsplit. On line 241, H1294 and H1312 still account for long dots.
        rows = [edge(8, 0x1FF3, 86, 225, 21),
                edge(8, 0x9987, 15 * 1364 + 1294, 240, 323),
                edge(8, 0x9C54, 16 * 1364 - 4 + 1294, 241, 323),
                edge(8, 0xDD59, 16 * 1364 - 4 + 1312, 241, 327),
                edge(11, 0x1FF3, 3 * FIELD - 8 + 80, 225, 20)]
        self.assertEqual({8: (0, True), 11: (3 * FIELD - 8, False)}, phases(rows))
        with self.assertRaisesRegex(ValueError, "Inconsistent"):
            phases(rows[:-1] + [rows[-1]._replace(tick=rows[-1].tick + 4)])
        with self.assertRaisesRegex(ValueError, "Ambiguous"):
            phases(rows[:1])

    def test_zero_pending_is_distinct_from_a_late_return_after_masking(self):
        visits = [edge(40, 0x9987, 1000, 235, 10, post=255),
                  edge(41, 0x1FF3, 352000, 226, 54, post=255, sp=0x130, stackPC=0x038DF0),
                  edge(41, 0x7E2000, 352032, 226, 62),
                  edge(41, 0x7E2042, 355000, 228, 90, sp=0x130, stackPC=0x038DF0)]
        result, = collect(visits, [40])
        self.assertEqual(0x038DF0, result[2].stackPC)
        with self.assertRaisesRegex(ValueError, "RTI"):
            list(collect(visits[:-1] + [visits[-1]._replace(stackPC=0x038DF3)], [40]))
        visits[1] = visits[1]._replace(post=0, stackPC=0x8131)
        visits[-1] = visits[-1]._replace(stackPC=0x8131)
        with self.assertRaisesRegex(ValueError, "dispatch"):
            list(collect(visits, [40]))
        visits.append(edge(41, 0x9987, 370000, 240, 1))
        result, = collect(visits, [40])
        self.assertEqual(0x8131, result[2].stackPC)

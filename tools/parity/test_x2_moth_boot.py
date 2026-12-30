"""P01. Check the Moth CPU handoff without using an observed intermediate state."""
from copy import deepcopy
from types import SimpleNamespace
import json
import os
from pathlib import Path
import unittest
from unittest.mock import patch

import native_x2_moth_boot as boot
from native_probe import Z


def receipt():
    return json.loads(boot.DEST.with_suffix(".json").read_bytes())


class BootstrapTests(unittest.TestCase):
    def test_receipt_and_each_boundary(self):
        data = receipt()
        self.assertEqual(boot.render(data), boot.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("ends",), ("lowBytes",), ("sites", "00811F"), ("returns", "83CA"),
                     ("stacks", "0131"), ("changes", 22), ("retries", 4, 1), ("nextVector", 3)):
            changed = deepcopy(data)
            dest = changed
            for key in path[:-1]:
                dest = dest[key]
            dest[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                boot.verify(changed)

    def test_keep_the_previous_acknowledgement_until_success(self):
        pc, vec, rti = 0x83EB, boot.moth.VECTOR, boot.moth.RTI
        events = [[site, 0, 1, 0] for site in (pc, vec, rti, pc, 0x83F0)]
        p = boot.Worker(b"", db=6, a=12)
        trace = boot.Stream(p, SimpleNamespace(events=events, seed=SimpleNamespace(sequence=11)))
        stop = boot.Boundary(trace, 0x83EE)
        self.assertNotIn(0x83EE, stop)
        trace.append(pc)
        self.assertEqual(p.byte(0x2140), 11)
        self.assertIn(0x83EE, stop)
        self.assertNotIn(pc, stop)
        trace.consume(vec)
        trace.consume(rti)
        trace.append(pc)
        self.assertEqual(p.byte(0x2140), 12)
        self.assertNotIn(0x83EE, stop)
        with self.assertRaises(ValueError):
            trace.append(pc)

    def test_check_high_distinguishes_the_last_byte_on_either_side_of_a_page(self):
        at = 0x7E0000 + 3*4096 - boot.modes.WRAM % 4096
        page = (boot.modes.WRAM+at-0x7E0000)//4096
        with patch.object(boot.rx, "pages", return_value={page-1: bytes(4095)+b"A", page: b"B"+bytes(4095)}) as call:
            boot.check_high(b"", {at-1: 65, at: 66})
            call.assert_called_once_with(b"", {page-1, page})
            for wrong in ({at: 65}, {at-1: 66}, {}, {0x7E1FFF: 0}, {0x800000: 0}):
                with self.subTest(wrong=wrong), self.assertRaises(ValueError):
                    boot.check_high(b"", wrong)

    def test_auto_read_accounts_for_the_last_refresh_within_the_current_line(self):
        # Display 22, relative to the next ordinary interrupt.
        phase = boot.moth.vblank_phase(24, 2236703446).at(22)
        vector = 108
        clocks, waits = boot.held(phase, vector-94)
        self.assertEqual((waits, clocks-94-52), (42, 5152))
        at = boot.beam(phase, vector+clocks-94-52)[2]
        self.assertEqual(at-phase.origin-vector, 5312)
        self.assertEqual((at-phase.origin)//1364, 3)
        self.assertEqual(at-phase.origin-vector-(clocks-94-52), 4*40)

    def test_no_payload_in_request_log(self):
        p = boot.Worker(b"", db=6)
        p._write(0x062140, 0, 16)
        p._write(0x062142, 0, 16)
        self.assertEqual(p.writes, [])
        p._write(0x7EFFFE, 1, 8)
        self.assertEqual(p.writes, [(0x7EFFFE, 1)])


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class BootstrapCpuTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = boot.moth.asm.load_game("X2")

    def test_suspension_sets_a_full_stack_and_keeps_the_task_y_byte(self):
        low = bytearray(boot.LOW)
        low[0x34:0x36] = (0x138).to_bytes(2, "little")
        for y in (0, 0x7F, 0x80, 255):
            low[0x13A] = y
            self.assertEqual(boot.waiting(self.image, low), (0x100, 255, y, 0x34, 0, 6, 0x2FF))

    def test_saved_zero_flag_controls_the_retry_even_if_the_echo_changes(self):
        for pc, good, retry in ((0x83EE, 0x83F0, 0x83EB), (0x83CA, 0x83CC, 0x83BB)):
            for flag in (0, Z):
                p = boot.Worker(self.image, db=6, ix=16, p=flag)
                p.run(pc, stop=(good, retry), limit=1)
                self.assertEqual(p.pc, good if flag else retry)


@unittest.skipUnless(os.getenv("XSHARP_TEST_MOTH_PAIRS") and os.getenv("XSHARP_TEST_SCENE_DIR"),
                     "Provide the two Moth capture pairs and scene data")
class BootstrapReplay(unittest.TestCase):
    def test_both_movies_before_importing_observations(self):
        folders = (Path(os.environ[key]) for key in ("XSHARP_TEST_MOTH_PAIRS", "XSHARP_TEST_SCENE_DIR"))
        self.assertEqual(boot.evidence(*folders), receipt())


if __name__ == "__main__":
    unittest.main()

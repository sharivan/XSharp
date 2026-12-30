"""P02. Controls for the suspended fetch, HDMA and pause unwind."""
from copy import deepcopy
import json
import os
from pathlib import Path
from types import SimpleNamespace
import unittest

import native_x3_frost_origin as origin
import linux_x3_frost_capture as capture


def receipt():
    return json.loads(origin.DEST.with_suffix(".json").read_bytes())


class OriginTests(unittest.TestCase):
    def test_each_summary_boundary(self):
        data = receipt()
        self.assertEqual(origin.render(data), origin.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("next", 1), ("checkpoints",), ("callbacks",), ("lowBytes",), ("sites", "7E2027"),
                     ("fields", 0, "vector"), ("fields", 1, "hdma"), ("fields", 2, "stops"),
                     ("fields", 2, "commands", 1, 1), ("fields", 2, "cleared"), ("fields", 3, "sizes", 1),
                     ("fields", 12, "player"), ("fields", 15, "dma"), ("fields", 17, "display")):
            wrong = deepcopy(data)
            destination = wrong
            for key in path[:-1]:
                destination = destination[key]
            destination[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                origin.verify(wrong)

    def test_fetch_is_in_the_trailing_step(self):
        page = bytearray(origin.rx.PAGE)
        for at, ret in ((0xEC8, 0x10EBB8), (0xF28, 0x11EB17)):
            page[at:at+8] = (origin.rx.HOST+ret).to_bytes(8, "little")
        self.assertEqual(origin.pending(page, 2)+94, 110)
        self.assertEqual(origin.pending(page, 4)+94, 108)
        with self.assertRaises(ValueError):
            origin.pending(page, 6)
        page[0xEC8:0xED0] = (origin.rx.HOST+0x10E977).to_bytes(8, "little")
        with self.assertRaises(ValueError):
            origin.pending(page, 2)

    def test_exact_alignment_charges_the_full_period(self):
        self.assertEqual(origin.halt(0, 16, 8), 32)
        self.assertEqual(origin.halt(0, 16, 6), 30)
        self.assertEqual(origin.halt(2, 16, 8), 24)
        self.assertEqual(origin.halt(0, 32, 8), 48)
        with self.assertRaises(ValueError):
            origin.halt(0, 8, 8)

    def test_six_runs_end_at_the_last_visible_request(self):
        runs = dict(zip(range(0x902, 0x914, 3), (24, 64, 16, 88, 32, 17), strict=True))
        p = SimpleNamespace(byte=runs.__getitem__)
        phase = origin.clk.Phase(1, 6686982128, True)
        events = list(origin.events(p, phase))
        self.assertEqual(len(events), 226)
        self.assertEqual([i-1 for i, (_, cost) in enumerate(events) if cost == 32], [0, 24, 88, 104, 192, 224])
        for current, start, expected in ((phase, 18308, 6102), (phase.at(2), 18306, 6216)):
            scan = origin.Scan(p, current, start, 128)
            self.assertEqual(scan.finish(), (0x8103, 14))
            self.assertEqual(scan.total, expected)
            # 6102 is exactly 113 idle loops. The first vector alone cannot distinguish the models.
            missing = origin.Scan(p, current, start, 0)
            self.assertEqual(missing.finish(), (0x8103, 14) if current.odd else (0x8106, 40))
            self.assertEqual(missing.total, 0)
        for invalid in (0, 128, 145):
            runs[0x911] = invalid
            with self.assertRaises(ValueError):
                list(origin.events(p, phase))

    def test_hdma_waits_for_one_cpu_cycle_and_can_interrupt_the_next_instruction(self):
        scan = origin.Scan(None, origin.clk.Phase(1, 0, False), 16, 0)
        scan.requests = [(16, 16)]
        scan.pay(6)
        self.assertEqual((scan.index, scan.pending, scan.total), (0, True, 0))
        scan.at += 6
        scan.pay(8)
        self.assertEqual((scan.index, scan.pending, scan.total), (1, False, 24))

    def test_callback_checks_the_full_register_set_and_stacked_flags(self):
        sample = dict(frame=1, pc=origin.fp.POST, cycles=110, v=225, h=27, a=256, x=255, y=6,
                      p=54, d=0, db=6, sp=763, stacked=0x8103, status=54)
        phase = origin.clk.Phase(1, 0, True)
        after = dict(sample, frame=2, cycles=phase.at(2).origin+108)
        display = SimpleNamespace(phase=phase, vector=0x8103, status=54, following=(0x8103, 108),
                                  rows=[(origin.fp.POST, 110, 256, 255, 6, 54, 0, 6, 763)])
        origin.compare([display], iter((sample, after)))
        for key in sample:
            changed = dict(sample)
            changed[key] += 1
            with self.subTest(key=key), self.assertRaises(ValueError):
                origin.compare([display], iter((changed, after)))
        with self.assertRaises(ValueError):
            origin.compare([display], iter((sample,)))

    def test_collection_keeps_the_x2_registers_separate(self):
        old = capture.entry.script(Path("/private"), "MN", "normal")
        lua = capture.script(Path("/private"), "paused-a")
        self.assertIn("local LAST = 5515", lua)
        self.assertIn("local STEP = true", lua)
        self.assertIn("client.SetSoundOn(false)", lua)
        self.assertIn("i==5515", lua)
        self.assertIn("0x420B,0x420C,0x4305,0x4306", lua)
        self.assertIn("0x420B,0x420C,0x4300", old)
        self.assertEqual(old, capture.entry.script(Path("/private"), "MN", "normal"))


@unittest.skipUnless(all(os.environ.get(k) for k in ("XSHARP_TEST_ROM_X3", "XSHARP_TEST_X3_FROST_PAIR",
                                                    "XSHARP_TEST_X3_CAPTURES")), "Requires private X3 runs")
class PairedPlayback(unittest.TestCase):
    def test_predict_before_importing_either_capture(self):
        folders = (Path(os.environ[k]) for k in ("XSHARP_TEST_X3_FROST_PAIR", "XSHARP_TEST_X3_CAPTURES"))
        self.assertEqual(origin.evidence(*folders), receipt())


if __name__ == "__main__":
    unittest.main()

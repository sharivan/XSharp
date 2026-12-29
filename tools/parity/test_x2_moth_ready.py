"""Scheduler, interrupt edge and input gate controls for the X2 USA Moth READY route."""
from copy import deepcopy
import json
import os
from pathlib import Path
import unittest

from native_probe import Probe
from native_x3_frost_post import Trace
import native_x2_moth_ready as ready


def receipt():
    return json.loads(ready.DEST.with_suffix(".json").read_bytes())


class ReadyTests(unittest.TestCase):
    def test_public_rows_and_regeneration(self):
        data = receipt()
        self.assertEqual(ready.render(data), ready.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for key, index in (("at189", 6), ("returns", "8103"), ("sites", "00811F"), ("totals", "bytes")):
            other = deepcopy(data)
            other[key][index] += 1
            with self.subTest(key=key), self.assertRaises(ValueError):
                ready.verify(other)
        data["selected"][1][3] += 2
        with self.assertRaises(ValueError):
            ready.verify(data)

    def test_one_half_dot_changes_the_stacked_instruction(self):
        self.assertEqual(ready.interrupt(-44), (0x8103, 136))
        self.assertEqual(ready.interrupt(-42), (0x8100, 106))
        self.assertEqual(ready.interrupt(-20), (0x8100, 128))
        self.assertEqual(ready.interrupt(-18), (0x8103, 108))
        for bad in (4.0, -21, 6, -ready.cpu.BUDGET-2):
            with self.assertRaises(ValueError):
                ready.interrupt(bad)

    def test_every_pair_phase_against_instruction_stepping(self):
        for n in (0, 1, 3, 97, 6050):
            for start in range(-48, 6, 2):
                pos = start-54*n
                t = pos
                while t+24 < 6 and t+48 < 6:
                    t += 54
                target = (0x8103, t+32+94) if t+24 >= 6 else (0x8100, t+54+94)
                self.assertEqual(ready.interrupt(pos), target)

    def test_missing_inputs_do_not_silently_shorten_the_prediction(self):
        phase = ready.moth.vblank_phase(24, 2236703446)
        with self.assertRaises(ValueError):
            list(ready.predict(b"", b"", phase, 0x8103, 118, [0]*165))


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class ReadyCpuTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = ready.moth.asm.load_game("X2")

    def test_each_enabled_action_has_an_independent_cost(self):
        p = Probe(self.image, db=6)
        p.run(0x82A7, stop=(0x82B4,))
        masks = [p.byte(0x7EFFC0+i) for i in range(6)]
        self.assertEqual(len(set(masks)), 6)
        self.assertNotIn(0, masks)
        for enabled in range(64):
            p = Probe(self.image, db=6)
            p.trace = Trace(p)
            for i, mask in enumerate(masks):
                if enabled & (1 << i):
                    p.put(0x7EFFC0+i, mask)
            p.run(ready.moth.READY, stop=(0x98FB,))
            self.assertEqual(p.pc, 0x98FB)
            self.assertEqual(p.trace.elapsed, 1996+34*enabled.bit_count())
            self.assertEqual((p.word(0xA0E), p.word(0xA12)), (0, 0))

    def test_inhibit_skips_mapper_and_pause_skips_random_update(self):
        for inhibit, pause, pc in ((1, 0, 0x98FB), (0, 1, 0x9948), (1, 1, 0x9948)):
            p = Probe(self.image, db=6)
            p.put(0x1F24, inhibit)
            p.put(0x1F37, pause)
            p.run(ready.moth.READY, stop=(0x98FB, 0x9948))
            self.assertEqual((p.pc, 0xE52E in p.trace), (pc, not inhibit))

    def test_stack_restore_keeps_old_zero_until_the_reload(self):
        low = bytearray(8192)
        low[0x30:0x32] = bytes((2, 1))
        low[0x34:0x36] = bytes((0x38, 1))
        low[0x13A] = 0x8A
        for pc, elapsed in ((0x8100, 48), (0x8103, 70)):
            p = ready.Scheduler(self.image, low)
            visits, cost = p.post(pc, 0x4000)
            self.assertEqual((cost, p.s, p.pc), (elapsed, 0x2FF, ready.moth.ADMIT))
            self.assertEqual([row[0] for row in visits], [0x7E2000, 0x7E2027, 0x7E2034, 0x7E2042])
            self.assertEqual((p.y, p.word(0xA8), p.word(0xAC)), (0x8A, 0x4000, 0x4000))
        low[0x9CE] = 255
        with self.assertRaises(ValueError):
            ready.Scheduler(self.image, low)


INPUTS = ("MOTH_TIMING", "MOTH_PAIRS", "SCENE_DIR")


@unittest.skipUnless(all(os.getenv("XSHARP_TEST_"+name) for name in INPUTS), "Optional private Moth controls")
class ReadyReplayTests(unittest.TestCase):
    def test_both_continuous_ready_paths(self):
        paths = [Path(os.environ["XSHARP_TEST_"+name]) for name in INPUTS]
        self.assertEqual(ready.evidence(*paths), receipt())


if __name__ == "__main__":
    unittest.main()

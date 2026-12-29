"""P04. Verify Begin timing independently of external transfer contents."""
from collections import Counter
import os
from pathlib import Path
from types import SimpleNamespace
import unittest

import annotated_routines as asm
from native_x3_begin_clock import (
    CHECKS, Clock, DECREMENT, END_PAD, FINAL, HEADER, ISSUE, PAD, POLL, READY,
    RTI, STEP, VECTOR, anchor, groups, samples, stamp, structure,
)
from native_x3_catfish_scenes import BEGIN, load_scene, word
from native_x3_catfish_scheduler import TaskProbe
from native_x3_frost_post import Trace, WAIT, intrinsic


CLOCKS = os.environ.get("XSHARP_TEST_X3_BEGIN_CLOCKS")
VECTORS = os.environ.get("XSHARP_TEST_X3_BEGIN_VECTORS")
ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")


def grouped(rows):
    t = 38
    counts = {}
    for pc, _, n, _ in rows:
        if pc == VECTOR:
            t += 1
            counts[t] = Counter()
        counts[t][pc] += n
    return counts


class Timing(unittest.TestCase):
    def test_aggregate_clock_with_no_private_inputs(self):
        # Ten blocks, nine priming visits and one first increment with
        # the compare already complete on arrival at the initial vector.
        issues, increments, ordinary = 13008, 12999, 12998
        work = (
            94 * issues - 6 * 10, 36 * increments, 124 * ordinary,
            52 * 161427 - 6 * ordinary, 186 * 9,
            32 * 10 + 52 * 148 - 6 * 10,
            670 * 14 + 52 * 308 - 6 * 14,
            3 * 3478 + 3582 + 3 * 386 * 218 + 315 * 250 + 4 * 112,
            16 + 120,
        )
        self.assertEqual(sum(work), 11999360)
        handlers = 36 * 2526 + 66 * (42 * 4 + 43 * 8 + 44 * 13 + 45 * 11)
        self.assertEqual(handlers, 195150)
        scheduler = 1812 + 5399 * 54 + 32
        self.assertEqual(sum(work) + handlers + scheduler + 36 * 262 * 40, 4054981648 - 4042116468)

    def test_interruption_does_not_split_a_wait(self):
        addresses = [(STEP, 1), (ISSUE, 1), (DECREMENT, 1), (POLL, 11), (VECTOR, 1), (RTI, 1),
                     (POLL, 2), (STEP, 1), (ISSUE, 1), (DECREMENT, 1), (POLL, 12), (FINAL, 3), (HEADER, 4)]
        addresses += [(READY, 10), (HEADER, 5), (ISSUE, 1), (DECREMENT, 1), (FINAL, 3), (HEADER, 5)] * 4
        blocks = structure([(pc, 0, n, 0) for pc, n in addresses])
        self.assertEqual((len(blocks), blocks[0].polls), (5, (13, 12)))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
    def test_loop_clock_at_each_observed_preemption(self):
        # Decode only the CPU's instructions. The timing calculation never
        # fetches data through the transfer pointer or reads device registers.
        image = asm.load_game("X3")
        cpu = SimpleNamespace(d=0, p=0)
        costs = {}
        pc = 0x8444
        while pc < FINAL:
            op = asm.decode(image, pc, 16 if pc in (ISSUE, 0x845B) else 8, 16)
            costs[pc] = intrinsic(cpu, op)
            pc = 0x844F if pc == 0x8448 else pc + len(op.raw)
        self.assertEqual((pc, costs[POLL], costs[0x8453], costs[ISSUE]), (FINAL, 30, 22, 36))
        self.assertEqual(sum(costs.values()) - 6, 300)
        cpu.p = 2
        self.assertEqual(intrinsic(cpu, asm.decode(image, 0x8453, 8, 16)), 16)
        self.assertEqual(intrinsic(cpu, asm.decode(image, READY, 16, 16)), 36)

    @unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"),
                         "Requires X3 USA, Catfish Begin and its private low-WRAM trace")
    def test_saved_cursor_crossing_and_tail_cost(self):
        scene = load_scene(ROOT, BEGIN)
        for t, index in ((38, 0xCB), (44, 0xCC), (50, 0xCD), (68, 0xCE)):
            row = scene.sample(t)
            self.assertEqual((word(row, 0x136), row[0x138], word(row, 0x139)), (0x8509, index, 0x84E6))
            self.assertGreaterEqual(0x88 + index + 1, 256)

        # Prepare the task frame as in the interlude control. The inhibited
        # NMIs restore it, so only the resumed scheduler enters this cost.
        p = TaskProbe(asm.load_game("X3"), scene.sample(37), y=1)
        p.run(p.admit(scene.pad(38), WAIT), stop=(0x009B9B,))
        p.trace = Trace(p)
        p.pc, p.p, p.x, p.y = 0x84BB, 0x35, 0, 0xC9
        self.assertEqual(p.calls.pop(), ("RTS", 0x13B))
        resume = p._pull(16) + 1
        self.assertEqual(resume, 0x998C)
        p.run(resume, stop=(WAIT,), limit=500)
        self.assertEqual((len(p.trace), p.trace.start[0x812E], p.trace.elapsed), (95, 1596, 1812))
        self.assertEqual((p.pc, p.s, p.byte(0x09CE)), (WAIT, 0x2FF, 0))

    @unittest.skipUnless(CLOCKS and VECTORS, "Requires the paired Begin CPU clock logs and the earlier vectors")
    def test_predict_all_vector_positions_from_the_uninterrupted_wait_counts(self):
        base = Path(CLOCKS)
        rows = groups(base / "xc3count/normal/counts.csv")
        events = list(samples(base / "xc3joy/normal/beam.csv"))
        self.assertEqual((len(rows), sum(r[2] for r in rows), len(events)), (52147, 202447, 1723))
        for mode in ("normal", "paused-a"):
            self.assertTrue(groups(base / "xc3count" / mode / "counts.csv") == rows)
            for route in ("xc3joy", "xc3count"):
                self.assertTrue(list(samples(base / route / mode / "beam.csv")) == events)
        vectors = list(samples(Path(VECTORS), 38, 75))
        self.assertEqual([e["frame"] for e in vectors], list(range(38, 76)))
        self.assertEqual([e for e in events if e["pc"] == VECTOR], vectors[1:-1])
        phase = anchor(*vectors[:2])
        self.assertEqual((phase.origin, phase.odd), (4042116360, False))
        blocks = structure(rows)
        self.assertEqual((len(blocks), [b.ready for b in blocks if b.ready]), (10, [387, 387, 387, 316]))
        clock = Clock(phase, vectors[1]["cycles"]).run(blocks)
        self.assertEqual(len(clock.events), len(rows))
        for i, (expected, observed) in enumerate(zip(clock.events, rows, strict=True)):
            self.assertEqual(expected, observed, i)
        for event in events:
            self.assertTrue(phase.matches(event))
        pads = [(e["pc"], e["cycles"]) for e in events if e["pc"] in (PAD, END_PAD)]
        self.assertEqual(clock.pads, pads)
        self.assertEqual(Counter(r[-1] for r in clock.handlers), {42: 4, 43: 8, 44: 13, 45: 11})
        for control, v in zip(clock.handlers, vectors[1:-1], strict=True):
            self.assertEqual(control[:5], (v["frame"], v["stacked"], bool(v["status"] & 2), v["x"], v["sp"]))

        counts = grouped(rows)
        totals = sum(counts.values(), Counter())
        self.assertEqual([totals[pc] for pc in CHECKS], [161427, 148, 308, 1477])
        self.assertEqual([totals[pc] for pc in (STEP, ISSUE, DECREMENT)], [12999, 13008, 13008])
        offsets = {POLL: 0, 0x8453: 30, STEP: 46}
        histogram = Counter()
        for before, after, handler in zip(vectors[1:-2], vectors[2:-1], clock.handlers[:-1], strict=True):
            t = before["frame"]
            if t in (44, 50, 68, 69, 70):
                continue
            self.assertEqual((before["x"] - after["x"], after["y"] - before["y"]), (382, 382), t)
            from_pc, to_pc = before["stacked"], after["stacked"]
            elapsed = after["cycles"] - before["cycles"]
            available = elapsed - 262 * 40 - (2526 + 66 * handler[-1])
            failed, remainder = divmod(available + offsets[from_pc] - offsets[to_pc] - 300 * 382, 52)
            self.assertEqual(remainder, 0, t)
            expected = failed + 382 + int(to_pc == 0x8453) - int(from_pc != POLL)
            self.assertEqual(counts[t][POLL], expected, t)
            histogram[failed] += 1
        self.assertEqual(histogram, {4361: 5, 4362: 8, 4363: 5, 4364: 8, 4365: 4})
        self.assertEqual(stamp(clock.phase, clock.elapsed), 4054679324)
        self.assertEqual(stamp(clock.phase, clock.elapsed + 1812), 4054681176)
        self.assertEqual(clock.scheduled(1812), (vectors[-1]["stacked"], vectors[-1]["cycles"]))


if __name__ == "__main__":
    unittest.main()

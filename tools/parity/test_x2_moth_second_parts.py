"""B95. Separate admission from component clipping at the second aligned X2 USA deployment."""
import os
from pathlib import Path
import sys
from types import SimpleNamespace
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_x2_moth_parts as parts
from test_x2_moth_clipping import HEIGHTS
from test_x2_pararoid_receivers import BODY, CENTER, JUNK, LIMB_A, LIMB_B, LOW, PARTS, TOP, Watch, point
from test_x2_pararoid_tube import begin, START, visit


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply X2 USA")
class Second(unittest.TestCase):
    def command(self, p):
        q = parts.game.cx.Ready(p.image)
        q._ram.update({k: v for k, v in p._ram.items() if 0x7E0000 <= k < 0x7E2000})
        calls = []

        def watch(pc):
            if pc == parts.SUBMIT:
                self.assertEqual((q.m, q.ix, q.db), (8, 16, 6))
                calls.append(q.x)

        q.trace = Watch(watch)
        q.run(0xD25A, stop=(0xD29D,), limit=12000)
        self.assertEqual(q.pc, 0xD29D)
        low = bytes(q.byte(i) for i in range(8192))
        slots = parts.ordered(low, parts.opening.requests(q))
        self.assertEqual(tuple(calls), slots)
        count, _ = parts.game.command_cost(q)
        command = SimpleNamespace(parts=count, count=len(slots))
        result = parts.Allocation(q.image, None).measure(q, command, slots)
        return tuple((slot, tried, done) for slot, tried, done in result if slot in PARTS or slot == BODY)

    def test_current_origin_and_history_slots_enter_before_every_component_passes(self):
        p = begin(load_game("X2"), 118)
        history = []
        first, accepted, complete = {}, {}, {}
        for n in range(START, 2487):
            visit(p, n)
            if n < 2384:
                continue
            history.append(point(p, JUNK))
            if n < 2386:
                continue
            self.assertEqual((p.word(0x1E5D), p.word(0x1E60)), (3840, 1792))
            self.assertEqual((p.word(LOW+10), p.word(LOW+51)), (0xA15, JUNK))
            for d in PARTS:
                shift = 0 if d in (CENTER, LOW) else 2 if d in (LIMB_A, LIMB_B) else 1
                self.assertEqual(point(p, d), history[-1-shift], (n, d))
                self.assertEqual(p.byte(d+14), 129 if n >= 2388+shift else 0, (n, d))
            detail = self.command(p)
            if n < 2388:
                self.assertEqual(detail, ())
                continue
            screen_y = p.word(LOW+8)-1792
            self.assertEqual(screen_y, 239-(n-2388)//2)
            expected = next((a, b) for h, a, b in reversed(HEIGHTS) if screen_y >= h)
            self.assertEqual(tuple(done for slot, _, done in detail if slot in (CENTER, LOW)), expected)
            self.assertEqual(tuple(slot for slot, _, _ in detail),
                             tuple(d for d in PARTS if p.byte(d+14)) + ((BODY,) if n >= 2389 else ()))
            for slot, tried, done in detail:
                self.assertEqual(tried, 2 if slot == BODY else parts.COUNTS[PARTS.index(slot)])
                first.setdefault(slot, n)
                if done:
                    accepted.setdefault(slot, n)
                if done == tried:
                    complete.setdefault(slot, n)
        # First request, first positive cursor delta and first complete count.
        self.assertEqual([(first[d], accepted[d], complete[d]) for d in PARTS+(BODY,)], [
            (2389, 2389, 2389), (2389, 2389, 2407), (2390, 2406, 2422), (2388, 2388, 2438),
            (2389, 2389, 2429), (2390, 2422, 2438), (2388, 2424, 2486), (2389, 2389, 2389),
        ])


if __name__ == "__main__":
    unittest.main()

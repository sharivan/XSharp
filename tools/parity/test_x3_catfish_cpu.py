"""P04. Heart Tank in X3 USA from a suspended read to the final display."""
from copy import deepcopy
import json
import os
from pathlib import Path
from types import SimpleNamespace
import unittest

import native_x3_catfish_cpu as cpu


def receipt():
    return json.loads(cpu.DEST.with_suffix(".json").read_bytes())


def suspended(mar):
    page = bytearray(cpu.rx.PAGE)
    first = mar == cpu.WAIT
    call = 0x35681 if first else 0x313B4 if mar == cpu.WAIT+1 else 0x313D4
    for pos, offset in ((0xEC8 if first else 0xED8, 0x10E977), (0xEF8 if first else 0xF08, call),
                        (0xF28, 0x11EB17)):
        page[pos:pos+8] = (cpu.rx.HOST+offset).to_bytes(8, "little")
    return page


class CatfishTests(unittest.TestCase):
    def test_remaining_slow_bus_time_at_each_fetch(self):
        for mar, debt, first in ((0x8103, 4, 122), (0x8104, 2, 116), (0x8105, 2, 108)):
            page = suspended(mar)
            self.assertEqual(cpu.access(mar+1, mar, debt, page), first)
            for pc, address, position in ((mar, mar, debt), (mar+1, mar, 0), (mar+1, mar, 6)):
                with self.assertRaises(ValueError):
                    cpu.access(pc, address, position, page)
            page[0xF28] ^= 1
            with self.assertRaises(ValueError):
                cpu.access(mar+1, mar, debt, page)
        with self.assertRaises(ValueError):
            cpu.access(0x8106, 0x8105, 4, suspended(0x8105))
        with self.assertRaises(ValueError):
            cpu.access(0x8106, 0x8105, 2, suspended(0x8104))

    def test_byte_shift_and_stale_bit_have_different_returns(self):
        edge = cpu.carry.sample_edge
        self.assertEqual(edge("ASL", "d", -10, 28), (20, 28))
        self.assertIsNone(edge("BIT", "w", -24, 8))
        self.assertEqual(edge("BMI", "r", 8, 24), (16, 24))
        self.assertIsNone(edge("BIT", "w", -20, 12))
        self.assertEqual(edge("BIT", "w", -18, 14), (6, 14))
        for op, mode, clocks in (("ASL", "d", 54), ("BIT", "w", 40), ("BIT", "d", 32)):
            with self.assertRaises(ValueError):
                cpu.carry.final_cycle(op, mode, clocks)

    def test_last_owner_does_not_identify_the_active_stack(self):
        vector = cpu.fp.POST
        events = [dict(pc=pc, frame=1, post=post) for pc, post in
                  ((0x8108, 255), (0x812E, 255), (0x8131, 0), (0xB816, 0))]
        events += [dict(pc=pc, frame=2, post=post) for pc, post in ((0x8108, 255), (0x812E, 255), (0x8131, 0))]
        events.append(dict(pc=vector, frame=2, current=96, stacked=0x8103))
        steps = [SimpleNamespace(display=SimpleNamespace(vector=pc)) for pc in (0x8106, 0x8103)]
        cpu.worker_posts(events, steps)
        events[-1]["stacked"] = 0xB77B
        with self.assertRaises(ValueError):
            cpu.worker_posts(events, steps)
        events[-1]["stacked"] = 0x8103
        events[1]["post"] = 0
        with self.assertRaises(ValueError):
            cpu.worker_posts(events, steps)

    def test_published_decisions_and_negative_controls(self):
        data = receipt()
        self.assertEqual(cpu.render(data), cpu.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for key in ("callbacks", "pending", "transfers", "lowBytes", "payload", "images", "origin"):
            with self.assertRaises(ValueError):
                cpu.verify(dict(data, **{key: data[key]+1}))
        for pos, key, value in ((0, "status", 0x26), (5, "sample", ["00B7BF", -22, 10]),
                                (-2, "saved", "00818C"), (-2, "resumeToBit", 0), (-1, "player", 0),
                                (1, "atH0", 255), (1, "atVector", 255), (0, "entry", 120)):
            changed = deepcopy(data)
            changed["workers"][pos][key] = value
            with self.assertRaises(ValueError):
                cpu.verify(changed)


@unittest.skipUnless(all(os.getenv(k) for k in ("XSHARP_TEST_X3_CATFISH_END", "XSHARP_TEST_X3_CAPTURES",
                                                  "XSHARP_TEST_ROM_X3")), "Needs the complete private pair")
class PrivateReplay(unittest.TestCase):
    def test_through_last_input(self):
        pair = Path(os.environ["XSHARP_TEST_X3_CATFISH_END"])
        root = Path(os.environ["XSHARP_TEST_X3_CAPTURES"])
        self.assertEqual(cpu.evidence(pair, root), receipt())


if __name__ == "__main__":
    unittest.main()

"""P02. Held sprite work and the request already acknowledged at the interrupt."""
from copy import deepcopy
import json
import os
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch

import native_x3_frost_carry as carry


def receipt():
    return json.loads(carry.DEST.with_suffix(".json").read_bytes())


class CarryTests(unittest.TestCase):
    def test_edge_is_tested_before_the_last_bus_cycle(self):
        for delta in (-2, 0, 2):
            end = 14+delta
            got = carry.sample_edge("STZ", "w", end-32, end)
            self.assertEqual(got, None if delta < 0 else (6+delta, end))
        self.assertEqual(carry.sample_edge("RTL", "i", 1436, 1480), (1472, 1480))
        self.assertEqual(carry.sample_edge("SEP", "m", -10, 12), (6, 12))
        self.assertIsNone(carry.sample_edge("TXA", "i", -4, 10))
        self.assertEqual(carry.sample_edge("TXA", "i", -2, 12), (6, 14))
        with self.assertRaises(ValueError):
            carry.sample_edge("WAI", "i", 0, 20)

    def test_reenabling_store_defers_the_pending_interrupt_until_rtl(self):
        from types import SimpleNamespace
        p = SimpleNamespace(a=0xB1, p=0xB5, executed={}, low=lambda: b"snapshot")
        scan = SimpleNamespace(at=carry.fp.FIELD+1406, phase=carry.clk.Phase(2, 0, False))
        tr = carry.Drive(p, scan)
        tr.masked = True
        op = SimpleNamespace(mnemonic="RTL", raw=bytes([0x6B]))
        p.executed[0x7E26F4, p.p & (carry.M | carry.X)] = op

        def advance(trace, pc):
            trace.scan.at += 30 if pc == 0x7E26F1 else 44

        with patch.object(carry.origin.Task, "append", advance):
            tr.append(0x7E26F1)
            self.assertFalse(tr.masked)
            self.assertIsNone(tr.accepted)
            tr.append(0x7E26F4)
            self.assertEqual(tr.accepted, (0x7E26F4, 1436, 1472, 1480))

    def test_an_earlier_fetch_can_belong_to_the_following_display(self):
        rows = [(0x7E26C8, 399), (0x7E26F4, 400), (0x7E2000, 520)]
        self.assertEqual(carry.split(rows, 400), (rows[:1], rows[1:]))
        self.assertEqual(carry.split(rows, 523), (rows, []))
        with self.assertRaises(ValueError):
            carry.split(rows[::-1], 400)

    def test_dma_size_needs_both_bytes_before_start(self):
        writer = carry.capture.entry.WRITTEN
        head = ",".join(writer)+"\n"

        def event(i, bus, val, pc, tick):
            return ",".join(str(v) for v in (i, bus, val, pc, tick, *([0]*(len(writer)-5))))+"\n"

        initial = head+event(0, 0, 0, 0x8107, 8)
        low, high = event(1, 0x64305, 32, 1, 20), event(1, 0x64306, 2, 1, 26)
        start = event(1, 0x6420B, 1, 0x7E2076, 32)
        with TemporaryDirectory() as folder:
            path = Path(folder)/"ports.csv"
            path.write_text(initial+low+high+start, encoding="ascii")
            self.assertEqual(list(carry.actual_transfers(path, 1)), [(1, 0x7E2076, 544, 32)])
            for rows in (low, high+start, low+start, low+high, low+high+low+start, start):
                path.write_text(initial+rows, encoding="ascii")
                with self.assertRaises(ValueError):
                    list(carry.actual_transfers(path, 1))

    def test_stable_receipt_and_negative_controls(self):
        data = receipt()
        self.assertEqual(carry.render(data), carry.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("callbacks",), ("next", 1), ("payload",), ("lowBytes",), ("sites", "009C54"),
                     ("strobeSites", "7E249A"), ("edges", 0, "interrupt", 3), ("edges", 0, "sample", 1),
                     ("edges", 1, "waits"), ("edges", 6, "returnTime"), ("edges", 9, "entry"),
                     ("edges", 14, "atVector"), ("edges", 14, "player"), ("edges", 14, "atH0"),
                     ("primary", 0, "commands", 0, 2), ("primary", 1, "calls", 2, 1),
                     ("primary", 2, "sizes", 2), ("primary", 3, "display")):
            changed = deepcopy(data)
            target = changed
            for key in path[:-1]:
                target = target[key]
            target[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                carry.verify(changed)


@unittest.skipUnless(all(os.getenv(name) for name in ("XSHARP_TEST_ROM_X3", "XSHARP_TEST_X3_FROST_PAIR",
                                                      "XSHARP_TEST_X3_CAPTURES")), "Needs two private Frost runs")
class CarryReplay(unittest.TestCase):
    def test_from_archived_opcode_through_all_fifteen_edges(self):
        pair = Path(os.environ["XSHARP_TEST_X3_FROST_PAIR"])
        source = Path(os.environ["XSHARP_TEST_X3_CAPTURES"])
        self.assertEqual(carry.evidence(pair, source), receipt())


if __name__ == "__main__":
    unittest.main()

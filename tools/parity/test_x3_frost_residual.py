"""Check disjoint P02 intervals and the two dash dust exits on X3 USA."""
import json
import os
from pathlib import Path
import unittest

import native_x3_frost_residual as part


def saved():
    return json.loads(part.DEST.with_suffix(".json").read_bytes())


class Receipts(unittest.TestCase):
    def test_existing_services_explain_the_walk_difference(self):
        data = saved()
        self.assertEqual(part.render(data), part.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        a, b, c, _, _ = data["visits"]
        self.assertEqual(a["spans"], b["spans"])
        self.assertEqual(a["spans"], c["spans"])
        self.assertEqual(a["credited"], c["credited"])
        self.assertEqual(b["dispatch"] - a["dispatch"], sum(b["credited"]) - sum(a["credited"]))
        self.assertEqual(b["dispatch"] - a["dispatch"], 9636)
        self.assertEqual(b["shoulders"] + sum(b["spans"]), 8824)

    def test_clock_shift_without_a_total_change_is_detected(self):
        for key in ("spans", "credited", "terrain", "parts"):
            data = saved()
            row = data["visits"][1][key]
            row[0] += 62
            row[1] -= 62
            with self.subTest(key=key), self.assertRaises(ValueError):
                part.verify(data)
        data = saved()
        data["visits"][1]["display"] = 734
        with self.assertRaises(ValueError):
            part.verify(data)

    def test_counts_and_both_dash_samples_are_binding(self):
        for key in ("dispatch", "instructions", "prepass", "shoulders", "dustCount", "dustClocks",
                    "clock", "playerRemainder", "action", "substate", "phase"):
            data = saved()
            data["visits"][-1][key] += 1
            with self.subTest(key=key), self.assertRaises(ValueError):
                part.verify(data)
        data = saved()
        data["visits"].pop(3)
        with self.assertRaises(ValueError):
            part.verify(data)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "X3 USA required")
class Dust(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = part.fp.asm.load_game("X3")

    def test_unsigned_threshold_before_clock_and_water(self):
        for value in (0, 1, 5, 6, 7, 0x7F, 0x80, 0xFF):
            for tick in (0, 1, 2, 3, 0x1B, 0x3B, 0xFC, 0xFF):
                pc, cost, read, status = part.dust(self.image, value, tick)
                self.assertEqual(read, value < 6)
                self.assertEqual(status & 0x30, 0x30)
                if value >= 6:
                    self.assertEqual((pc, cost, status & 1), (0x048A60, 302, 1))
                elif tick & 3:
                    self.assertEqual((pc, cost, status & 3), (0x048A60, 366, 0))
                else:
                    self.assertEqual((pc, cost, status & 3), (0x04B448, 296, 2))

    def test_bit_zero_veto_order_and_high_bits(self):
        for now in (0, 1, 2, 0xFE, 0xFF):
            for previous in (0, 1, 2, 0xFE, 0xFF):
                pc, cost, read, _ = part.dust(self.image, 5, 3, now, previous)
                self.assertEqual(pc, 0x048A60)
                self.assertEqual(cost, 178 if now & 1 else 240 if previous & 1 else 366)
                self.assertEqual(read, not ((now | previous) & 1))

    def test_wrong_direct_page_fails_before_execution(self):
        wrong = bytes(8192)
        with self.assertRaisesRegex(ValueError, "caller state"):
            part.isolated(self.image, wrong, (0x09D8, 6, 0, 0, 0, 0x36, 0x133))


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3") and os.getenv("XSHARP_TEST_X3_CAPTURES"),
                     "Private X3 replay and observations required")
class Dispatches(unittest.TestCase):
    def test_live_dispatches_match_the_isolated_probe_and_all_stops(self):
        image = part.fp.asm.load_game("X3")
        root = Path(os.environ["XSHARP_TEST_X3_CAPTURES"])
        rows = list(part.traces(image, root))
        self.assertEqual(part.report(image, rows), saved())
        i, events, before, after = rows[1]
        changed = bytearray(before)
        changed[events[0][2][-1]+1] ^= 1
        with self.assertRaisesRegex(ValueError, "scheduler return"):
            part.isolated(image, changed, events[0][2])
        for address in (0x048056, 0x048241, 0x0483E5, 0x04B8FF, 0x04B94A):
            corrupted = list(events)
            j = next(k for k, item in enumerate(corrupted) if item[0] == address)
            _, tick, regs = corrupted[j]
            corrupted[j] = (0x048054, tick, regs)
            with self.subTest(site=address), self.assertRaises(ValueError):
                part.split(image, i, corrupted, before, after)


if __name__ == "__main__":
    unittest.main()

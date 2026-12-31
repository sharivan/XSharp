"""P02 admission, gated variable work and first-return boundaries."""
from copy import deepcopy
import json
import os
from pathlib import Path
import unittest

import native_x3_frost_shoulders as window
from native_probe import C, V, Z


def receipt():
    return json.loads(window.DEST.with_suffix(".json").read_bytes())


class TimingTests(unittest.TestCase):
    def test_the_three_calls_and_the_fourteen_holds_are_disjoint(self):
        data = receipt()
        window.verify(data)
        self.assertEqual(window.render(data), window.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        self.assertIn(734, data["skipped"])
        self.assertNotIn(828, data["skipped"])
        self.assertEqual(sum(data["totals"]), 764940)
        self.assertEqual(sum(p["count"] for p in data["paths"] if p["costs"][2] == 310), 22)

    def test_counts_do_not_allow_an_extra_input_or_reassigned_clocks(self):
        for key, k, field in (("paths", 0, "count"), ("paths", 3, "costs"), ("switches", 0, "other"),
                              ("switches", 1, "nested"), ("switches", 0, "scan"), ("examples", 1, "active"),
                              ("examples", 3, "status"), ("examples", 4, "instructions")):
            data = receipt()
            record = data[key][k]
            if isinstance(record[field], list):
                record[field][0] += 1
                record[field][1] -= 1
            else:
                record[field] += 1
            with self.subTest(key=key, field=field), self.assertRaises(ValueError):
                window.verify(data)
        for key in ("skipped", "visits", "last", "schema", "totals", "romSha1"):
            data = receipt()
            data[key] = [] if isinstance(data[key], list) else 0
            with self.subTest(key=key), self.assertRaises(ValueError):
                window.verify(data)

    def test_unmeasured_charge_cannot_use_the_short_path(self):
        for weapon in (4, 16):
            with self.assertRaises(ValueError):
                window.charges([0, weapon, 0, 0, 0, 2])

    def test_a_second_scan_cannot_extend_the_cleanup_call(self):
        # Start at zero, visit the scan three times, then return through each distinct call.
        times = [0, 734, 890, 1110, 1376, 1718, 8020, 8246, 14502, 14596, 14860,
                 15070, 20172, 20194, 25816, 25990, 26210, 26520]
        sites = [window.SITES[0], 0x04B003, *([0x04B006]*3),
                 *(p for a, b in window.NESTED[1:] for p in (a, b)), *window.SITES[1:]]
        rows = []
        for position, (at, tick) in enumerate(zip(sites, times, strict=True)):
            selection = 0 if position == 0 else 16
            regs = [304, 0, 64, 58, 54, 8, selection, 0, 160, 32, 0, 0, 0, 64, 0, 0, 0, 0, 0]
            rows.append([at, tick, position, regs if at in window.SITES else None])
        self.assertEqual(window.summarize_visit(90, rows), receipt()["switches"][0])
        for bad in (rows[:-1], rows[:6]+rows[7:], rows[:2]+rows[3:4]+rows[2:]):
            with self.assertRaises(ValueError):
                window.summarize_visit(90, bad)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class CpuTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = window.fp.asm.load_game("X3")

    def run_player(self, values):
        rows = []

        class Record(window.fp.Trace):
            def append(self, pc):
                if pc in window.MARKS:
                    window.observe(self, pc, rows)
                super().append(pc)

        p = window.Probe(self.image, d=window.PLAYER, db=6, x=64, p=0x36, s=0x130)
        for j, v in {0x33: 14, **values}.items():
            p.put(j + window.PLAYER if j < 256 else j, v)
        p.trace = Record(p)
        p.run(window.SITES[0], stop=(window.SITES[-1],))
        window.observe(p.trace, p.pc, rows)
        return p, rows, window.summarize_visit(0, rows)

    def test_early_return_precedence_and_the_last_timer_tick(self):
        # Keep a button edge and all later vetoes live to distinguish the first branch.
        conditions = [(0xAB, 1, 178), (0xB6, 1, 192), (0x1F36, 1, 240), (0x6E, 1, 286),
                      (0x35, 1, 332), (0xAA, 1, 378), (0x7E, 0x41, 438), (0x1F45, 1, 486),
                      (2, 0x18, 548), (2, 0x42, 580)]
        for i, (at, value, cost) in enumerate(conditions):
            state = {k: v for k, v, _ in conditions[i:]}
            state.update({at: value, 0x36: 32, 0x3A: 32})
            p, rows, record = self.run_player(state)
            self.assertEqual(record["costs"], [cost, 220, 218])
            self.assertEqual((p.byte(p.d+0xAB), p.byte(p.d+0x33)), (0, 14))
            if at == 0xAB:
                self.assertEqual((rows[1][3][1], rows[1][3][4] & (C | V | Z)), (1, Z))
                self.assertNotIn(0x04AFC6, p.trace)
            self.assertNotIn(0x04AFEF, p.trace)

    def test_busy_stock_and_only_bit_zero_of_the_seventh_gate(self):
        for flag in (0, 1, 2, 64, 129, 254, 255):
            for active in (0, 1, 2, 128):
                p, rows, record = self.run_player({0x7E: flag, 0x35: active, 0x36: 0x30, 0x3A: 0xC0})
                expected = 332 if active else 438 if flag & 1 else 748
                self.assertEqual(record["costs"], [expected, 220, 218])
                self.assertEqual(0x04AFEF in p.trace, expected == 748)
                self.assertEqual(len(p.writes), 6)
                self.assertEqual((p.d, p.db, p.s, p.m, p.ix), (0x09D8, 6, 0x130, 8, 8))

    def test_post_selection_calls_use_the_live_weapon_and_action(self):
        for values, pair in [({2: 0x2C}, [158, 156]), ({0x33: 4}, [266, 218]),
                             ({0x33: 16, 0x35: 2}, [220, 264]), ({0x33: 16}, [220, 310]),
                             ({2: 4, 0x35: 2, 0x7E: 0x40}, [220, 218])]:
            p, rows, record = self.run_player(values)
            self.assertEqual(record["costs"][1:], pair)
            if pair == [220, 218]:
                self.assertEqual([r[3][4] for r in rows], [0x36, 0x34, 0x35, 0xB4])
                self.assertEqual([r[3][1] for r in rows], [0, 2, 14, 14])

    def test_bad_width_stack_order_and_duration_are_rejected(self):
        _, original, _ = self.run_player({0x35: 2})
        for j in range(4):
            rows = deepcopy(original)
            if j == 0:
                rows[1][3] = (0x131, *rows[1][3][1:])
            elif j == 1:
                rows[2][3] = (*rows[2][3][:4], 0x14, *rows[2][3][5:])
            elif j == 2:
                rows[1][1] += 1
            else:
                rows[1], rows[2] = rows[2], rows[1]
            with self.assertRaises(ValueError):
                window.summarize_visit(733, rows)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3") and os.getenv("XSHARP_TEST_X3_CAPTURES"),
                     "Requires X3 USA and the private Frost Shield movie and low-WRAM observations")
class PrivateReplay(unittest.TestCase):
    def test_compare_every_observation_from_the_initial_opcode(self):
        play = window.visits(window.fp.asm.load_game("X3"), Path(os.environ["XSHARP_TEST_X3_CAPTURES"]),
                             window.carry.LAST)
        self.assertEqual(window.report(play, window.carry.LAST), receipt())


if __name__ == "__main__":
    unittest.main()

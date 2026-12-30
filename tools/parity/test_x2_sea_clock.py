"""P04. Sea Canthller page charges, short-line status reads and the first missed player visit."""
from collections import Counter
from dataclasses import replace
import os
from pathlib import Path
import sys
from types import SimpleNamespace
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_field_seed as seed
from annotated_routines import load_game
import native_x2_sea_clock as clk
import native_x2_sea_replay as replay
from native_x3_poll_clock import Phase


class SeaClock(unittest.TestCase):
    def test_second_slot_and_locked_page(self):
        route = (2, 9, 2, 9, 2, 9, 2)
        self.assertEqual(clk.loads(3, 0, route), (7, 2))
        self.assertEqual(clk.loads(3, 2, route), (6, 2))
        self.assertEqual(clk.loads(3, 2, (3, 3, 0, 0)), (1, 0))
        self.assertEqual(clk.loads(3, 2, (3,)), (0, 2))

    def test_earlier_line_sync_and_resolution(self):
        phase = Phase(1, 5333279720, True).at(248)
        at = 80*clk.USABLE+1226
        self.assertEqual(clk.completion(phase, at, 9632+7*1280), (15, 95*clk.USABLE))
        self.assertEqual(clk.completion(phase, at, 9632+2*1280), (10, 90*clk.USABLE))
        with self.assertRaisesRegex(ValueError, "Ambiguous synchronization phase"):
            clk.completion(phase, at, 1270)

    def test_short_line_during_resumed_status_pair(self):
        phase = Phase(619, 5554131908, True)
        cmd = clk.reach.timing(phase, 12816, 10423)
        regular = clk.reach.timing(replace(phase, odd=False), 12816, 10423)
        self.assertEqual((cmd.page_reads, cmd.command_reads, cmd.lines), (1, 152, 9))
        self.assertEqual(regular.command_reads, 153)
        self.assertEqual(clk.EarlyStatus(SimpleNamespace(phase=phase, at=15*clk.USABLE+10)).ready,
                         16*clk.USABLE-4)

    def test_window_halts_and_termination(self):
        phase = Phase(1, 5333279720, True).at(248)
        scan = clk.SeaScan(None, phase, 0, 12)
        self.assertEqual(len(scan.requests), 226)
        self.assertEqual(Counter(cost for _, cost in scan.requests), {56: 1, 40: 223, 72: 1, 64: 1})
        self.assertEqual((scan.requests[112][1], scan.requests[-1][1]), (72, 64))


def controls(test, forks, rows, free):
    test.assertEqual(forks[0], tuple(rows[247:249]))
    for removed, (a, b) in enumerate(forks):
        test.assertEqual(a.low[0x9D8:0x9F6], rows[247].low[0x9D8:0x9F6])
        test.assertEqual((a.command.count, a.command.parts, a.command.ticks), (9, 64, 9958))
        test.assertEqual(a.command.entry, (338292, 336952, 335644, 334246, 332914, 331598, 330266, 328968)[removed])
        test.assertEqual(a.edge and a.edge[0],
                         (0x7E26D4, 0x7E26D4, 0x7E26D4, 0x817A, 0x8119, None, None, None)[removed])
        test.assertEqual(a.low[0x9CE], 255 if removed < 5 else 0)
        test.assertEqual(b.kind, "blocked" if removed < 5 else "poll")
        test.assertEqual(b.pc, (0xD2AA, 0xD2AA, 0xD2AA, 0x817C, 0x811A, 0x8100, 0x8100, 0x8103)[removed])
        t = rows[248 if removed < 5 else 249]
        test.assertEqual(b.low[0x9D8:0x9F6], t.low[0x9D8:0x9F6])
        test.assertEqual([tick for pc, tick, *_ in b.schedule if pc == 0xCEA4],
                         [] if removed < 5 else [(5421937686, 5421937690, 5421937728)[removed-5]])

    a, b = free
    test.assertEqual(a.low[0x9D8:0x9F6], rows[247].low[0x9D8:0x9F6])
    test.assertEqual(b.low[0x9D8:0x9F6], rows[249].low[0x9D8:0x9F6])
    test.assertEqual((a.command.count, a.command.parts, a.command.ticks), (9, 64, 9958))
    test.assertEqual((a.command.entry, a.command.cost.page_reads, a.command.cost.command_reads),
                     (328854, 6, 136))
    test.assertEqual((a.edge, a.low[0x9CE], b.kind, b.pc), (None, 0, "poll", 0x8103))
    test.assertEqual([tick for pc, tick, *_ in b.schedule if pc == 0xCEA4], [5421937694])


def evidence(test, p, initial, rows, folder):
    low, calls, _ = replay.live.receipt(folder)
    sites, counts = replay.check(p, rows, initial, low, calls)
    test.assertEqual((sum(sites.values()), sites[0x7E2000], sites[0xCEA4], sites[0x08A73E], sites[0xD42A]),
                     (20401, 660, 589, 224, 4407))
    test.assertEqual(counts, {0x7E26DF: 1028, 0x7E2700: 183185, 0x7E26C1: 5936, 0x7E26CD: 61057})
    test.assertEqual([r.phase.display for r in rows if r.kind == "blocked"],
                     [249, 259, 266, 272, 279, *range(511, 628, 2), 630, 633, 635, 638, 640, 642, 657])
    test.assertEqual(Counter(r.kind for r in rows), {"poll": 569, "retained": 20, "blocked": 71})
    for row in rows:
        test.assertEqual(sum(pc == 0xCEA4 for pc, *_ in row.schedule), int(row.kind != "blocked"))
    held = [(a, b) for a, b in zip(rows, rows[1:]) if b.kind == "blocked"]
    test.assertEqual(Counter((bool(b.command), a.edge[0] == 0x7E26D4) for a, b in held),
                     {(True, False): 45, (False, True): 21, (False, False): 5})
    test.assertEqual([(b.phase.display, b.pc) for a, b in held if not b.command and a.edge[0] != 0x7E26D4],
                     [(553, 0x8177), (623, 0x8177), (627, 0x8179), (633, 0x8179), (642, 0x817C)])
    test.assertEqual([b.phase.display for _, b in held
                      if b.command and all(pc != 0xD42A for pc, *_ in b.schedule)], [279, 607, 617])
    test.assertEqual([r for r in p.carries if r[0] in (279, 607, 617, 619)],
                     [[279, 10, 0, 10], [607, 12, 0, 12], [617, 12, 0, 12], [619, 8, 3, 11]])
    test.assertEqual(Counter((t.pc, t.misses) for t in p.unit.costs),
                     {(16, 6): 188, (16, 7): 86, (31, 6): 311, (31, 7): 73, (34, 6): 144, (34, 7): 226})
    test.assertEqual(p.unit.costs[0], clk.Cost(205, 16, 40*1324+696-4, 89, 7, 8, 48*1324-4))
    for pc, bounds in ((16, (89, 109)), (31, (726, 1976)), (34, (6256, 14623))):
        work = [c.work for c in p.unit.costs if c.pc == pc]
        test.assertEqual((min(work), max(work)), bounds)
    test.assertEqual(rows[618].command.cost.command_reads, 152)
    test.assertEqual([r.pad for r in rows[246:250]],
                     [(0, 0, 0), (256, 0, 256), (256, 256, 0), (256, 256, 0)])
    test.assertEqual([(n, k) for n, k, _, _ in p.windows], [(n, 226) for n in range(221, 661)])
    totals = [k for _, _, k, _ in p.windows]
    test.assertEqual((sum(totals), min(totals), max(totals)), (4996942, 11218, 11530))
    test.assertEqual(p.windows[27:29], [[248, 226, 11476, 11476], [249, 226, 11290, 0]])
    test.assertEqual([c for c in p.unit.costs if c.display == 248],
                     [clk.Cost(248, 34, 107146, 9632, 7, 15, 125780)])
    test.assertEqual((rows[247].command.cost.page_reads, rows[247].command.cost.command_reads), (4, 130))
    test.assertEqual(rows[247].low[0x9CB:0x9CF], bytes((206, 222, 0, 255)))
    test.assertEqual(rows[248].low[0x9CB:0x9CF], bytes((206, 222, 0, 0)))
    for n, y, down in ((247, 303073, 264), (248, 303370, 297), (249, 303370, 297), (250, 303700, 330)):
        w = rows[n-1].low
        test.assertEqual(int.from_bytes(w[0x9DF:0x9E2], "little"), y)
        test.assertEqual(-int.from_bytes(w[0x9F4:0x9F6], "little", signed=True), down)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2") and os.getenv("XSHARP_TEST_SEA_TIMING"),
                     "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_SEA_TIMING")
class SeaReplay(unittest.TestCase):
    def test_all_callbacks_and_single_command_controls(self):
        folder = Path(os.environ["XSHARP_TEST_SEA_TIMING"])
        forks, free = [], []

        def fork(p, row, pads):
            forks.extend(replay.cancel_work(p, row, pads, i) for i in range(8))
            free.extend(replay.cancel_work(p, row, pads, 0, waive_hdma=True))

        p, initial, rows = replay.predict(load_game("X2"), folder, fork=fork)
        evidence(self, p, initial, rows, folder)
        controls(self, forks, rows, free)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2") and os.getenv("XSHARP_TEST_SEA_TIMING"),
                     "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_SEA_TIMING")
class LinkedParts(unittest.TestCase):
    def test_child_age_follows_turns_not_display_count(self):
        import test_x2_sea_attacks as parts

        low, calls, _ = replay.live.receipt(Path(os.environ["XSHARP_TEST_SEA_TIMING"]))
        player = Counter(row[0] for row in calls if row[1] == 0xCEA4)

        def state(n):
            return low[8192*n:8192*(n+1)]

        def word(w, addr):
            return int.from_bytes(w[addr:addr+2], "little")

        for slot, fx, fy in ((parts.BUBBLE, 168, 61), (parts.VOLLEY, 0, 0)):
            for n in range(204, 220):
                w = state(n)
                self.assertEqual(w[0x40], 2 if n < 217 else 0)
                self.assertEqual(w[slot:slot+2], bytes((1, 0 if n <= 217 else 2)))
                self.assertEqual((w[slot+4], w[slot+7]), (fx, fy))
                self.assertEqual(word(w, slot+5), 128 if n <= 218 else 151)
                if n >= 218:
                    self.assertEqual(w[slot+19], 16-(n-218))
        for n in (508, 509):
            w = state(n)
            self.assertEqual((w[parts.ATTACK], w[parts.LIVE]), (0 if n == 508 else 4, 3))
            for j, x in enumerate((380, 386, 393)):
                slot = parts.SHOTS[j]
                self.assertEqual((w[slot], w[slot+1], w[slot+10], w[slot+11]),
                                 (1, 0 if n == 508 else 2, 0x13, j))
                self.assertEqual((word(w, slot+5), word(w, slot+8)), (x, 1181))
        p = parts.child(load_game("X2"), parts.BUBBLE, 6)
        p.run(parts.PART)
        p.put(parts.ATTACK, 4)
        age = -1
        for n in range(509, 661):
            if player[n]:
                self.assertEqual(player[n], 1)
                age += 1
                p.run(parts.PART)
            w = state(n)
            self.assertEqual(w[parts.ATTACK], 4)
            for index in (3, 15, 19):
                self.assertEqual(p.byte(parts.BUBBLE+index), w[parts.BUBBLE+index], (n, age, index))
            if n in (509, 570, 632, 660):
                self.assertEqual(age, {509: 0, 570: 31, 632: 63, 660: 85}[n])
        self.assertEqual([slot for slot in parts.SHOTS if w[slot] and w[slot+10] == 0x13], [0x1398])
        self.assertEqual(w[parts.LIVE], 1)



if __name__ == "__main__":
    unittest.main()

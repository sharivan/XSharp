"""Check the handoff independently of the ROMs, then verify live evidence when configured."""
from collections import Counter
from functools import lru_cache
import os
from pathlib import Path
import sys
from types import SimpleNamespace
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_review_queue as queue
from native_review_queue import asm, Probe


ROW = "| `00:8005` | Open | [JSR 00:8000](../native-code/x1/x1-sample.md) |"
SOURCE = "## X1\n" + ROW
DECISION = {"decision": "new", "contract": "Return.", "followUp": "Check both exits."}
# JSR $8005, RTS, filler, BNE $8008, RTS, JSR $8010, JMP $8020, filler, RTS.
IMAGE = bytes.fromhex("20 05 80 60 EA D0 01 60 20 10 80 4C 20 80 EA EA 60")


def review_fixture():
    review = asm.Review("X1")
    for name, starts in [("x1-sample", (0, 3)), ("x1-shared-008005", (5, 7, 8, 11, 16))]:
        items = {0x8000 + offset: asm.decode(IMAGE, 0x8000 + offset, 8, 16) for offset in starts}
        review.add(dict(id=name, pointers=[], fields=[]), items)
    return review


class ReviewTests(unittest.TestCase):
    def test_historical_queue_and_call_examples_are_pinned(self):
        rows = queue.handoff()
        self.assertEqual(Counter(g for g, _ in rows), {"X1": 12, "X2": 13, "X3": 16})
        self.assertEqual(Counter(s for s, _ in rows.values()), {"Open": 32, "Recheck existing listing": 9})
        self.assertEqual(sum(len(sites) for _, sites in rows.values()), 80)
        self.assertEqual(sum(r[0] for r in queue.ORIGINAL.values()), 961)

    def test_reject_duplicate_addresses_cross_game_links_and_invalid_rows(self):
        for bad in [ROW, SOURCE + "\n" + ROW, SOURCE.replace("/x1/", "/x2/"),
                    SOURCE.replace("JSR", "BNE"), SOURCE.replace("Open", "Completed"),
                    SOURCE.replace(" | [", " | [JSR 00:8000](../native-code/x1/x1-sample.md), [")]:
            with self.subTest(text=bad), self.assertRaises(ValueError):
                queue.assignments(bad)

    def test_flow_checks_both_relative_arms_but_stops_at_tail_jumps(self):
        review = review_fixture()
        expected = dict(localInstructions=4, calls=["JSR 00:8010"],
                        exits=["JMP 00:8020", "RTS 00:8007"], missing=[])
        self.assertEqual(queue.local_flow("X1", 0x8005, review), expected)
        del review.code[7]
        self.assertEqual(queue.local_flow("X1", 0x8005, review)["missing"], ["00:8007"])

    def test_entry_requires_owner_call_and_an_executed_instruction(self):
        review = review_fixture()
        calls = {"X1": review.direct_calls()}
        visits = {("X1", 0x8005): {"fixture.test_1"}}

        def check(rows=SOURCE, decision=DECISION, trace=visits):
            return queue.reconcile(queue.assignments(rows), {"X1 00:8005": decision},
                                   {"X1": review}, calls, trace)

        record, = check()
        self.assertEqual((record["entry"], record["fileOffset"], record["m"], record["x"]),
                         ("00:8005", "000005", 8, 16))
        self.assertEqual(record["tests"], ["fixture.test_1"])
        for args in [dict(trace={}), dict(decision=dict(DECISION, decision="reuse")),
                     dict(decision=dict(DECISION, review="x1-sample")),
                     dict(rows=SOURCE.replace("JSR", "JSL")),
                     dict(rows=SOURCE.replace("00:8000", "80:8000")),
                     dict(rows=SOURCE.replace("00:8000", "00:8001")),
                     dict(rows=SOURCE.replace("00:8005", "00:8006")),
                     dict(rows=SOURCE.replace("x1-sample", "x1-other"))]:
            with self.subTest(change=args), self.assertRaises(ValueError):
                check(**args)

    def test_repeated_trace_executes_a_warm_room_inside_the_credited_test(self):
        @lru_cache(maxsize=1)
        def entrance():
            p = Probe(IMAGE, db=0)
            p.run(0x8005, stop={0x8020})
            return p.pc

        @lru_cache(maxsize=1)
        def room():
            p = Probe(IMAGE, db=0)
            p.run(0x8000, stop={0x8005})
            return p.pc, entrance()

        @lru_cache(maxsize=1)
        def imported():
            return object()

        class Example(unittest.TestCase):
            def test_room(self):
                self.assertEqual((0x8005, 0x8020), room())
                self.assertEqual((0x8005, 0x8020), room())

        room.__module__ = "example"
        imported.__module__ = "other_library"
        module = SimpleNamespace(Example=Example, room=room, entrance=entrance, imported=imported)
        self.assertEqual((0x8005, 0x8020), room())
        foreign = imported()
        with patch.object(queue.importlib, "import_module", return_value=module):
            for _ in range(2):
                visits, tests = queue.trace_cases({"X1": IMAGE}, ["example"])
                self.assertEqual(1, tests)
                self.assertIn(("X1", 0x8000), visits)
                self.assertIn(("X1", 0x8005), visits)
                self.assertEqual(1, room.cache_info().hits)
                self.assertIs(foreign, imported())

    def test_probes_ignore_mocked_calls_unexecuted_stops_and_modified_roms(self):
        class Example(unittest.TestCase):
            def test_calls(self):
                p = Probe(IMAGE, db=0)
                p.run(0x8000, hooks={0x8005: lambda cpu: None})
                p.run(0x8005, stop={0x8005})
                Probe(IMAGE + b"\x00", db=0).run(0x8005, stop={0x8020})

        with patch.object(queue.importlib, "import_module", return_value=SimpleNamespace(Example=Example)):
            visits, tests = queue.trace_cases({"X1": IMAGE}, ["example"])
        self.assertEqual(tests, 1)
        self.assertEqual(set(visits), {("X1", 0x8000), ("X1", 0x8003)})

    def test_trace_reuses_only_pinned_immutable_decodes_by_cartridge_and_width(self):
        first = bytes.fromhex("A9 34 60 60")  # RTS at +2 or +3 depending on M.
        second = bytes.fromhex("A9 56 60 60")
        image = memoryview(first).tobytes()
        self.assertIsNot(image, first)

        class Reads(unittest.TestCase):
            def test_repeated(self):
                for source in (image, first, image):
                    for m, ix in ((8, 8), (16, 8), (8, 16)):
                        cpu = Probe(source, db=0, m=m, ix=ix)
                        cpu.run(0x8000)
                        self.assertEqual(cpu.a, 0x34 if m == 8 else 0x6034)
                        item = next(iter(cpu.executed.values()))
                        self.assertEqual((item.m, item.x), (m, ix))
                cpu = Probe(second, db=0)
                cpu.run(0x8000)
                self.assertEqual(cpu.a, 0x56)
                cpu.image = image[:-1] + b"\xEA"  # Only an unexecuted byte differs.
                cpu.run(0x8002)
                mutable = bytearray(first)
                cpu.image = mutable
                for value in (0x78, 0x9A):
                    mutable[1] = value
                    cpu.run(0x8000)
                    self.assertEqual(cpu.a, value)

            def test_modified(self):
                Probe(image[:-1] + b"\xEA", db=0).run(0x8002)

        module = SimpleNamespace(Reads=Reads)
        for _ in range(2):
            with (patch.object(queue.importlib, "import_module", return_value=module),
                  patch.object(asm, "decode", wraps=asm.decode) as decode):
                visits, tests = queue.trace_cases({"X1": first, "X2": second}, ["example"])
            self.assertEqual(tests, 2)
            self.assertEqual(visits, {(game, pc): {Reads("test_repeated").id()}
                                      for game, pcs in (("X1", (0x8000, 0x8002, 0x8003)),
                                                        ("X2", (0x8000, 0x8002))) for pc in pcs})
            decodes = [call.args[1:] for call in decode.call_args_list if call.args[0] == first]
            self.assertCountEqual(decodes, [(pc, m, ix) for m, ix in ((8, 8), (16, 8), (8, 16))
                                            for pc in (0x8000, 0x8003 if m == 16 else 0x8002)])

    def test_decode_cache_stays_in_one_case_and_keeps_custom_reads_and_comments(self):
        class Cases(unittest.TestCase):
            def test_one(self):
                Probe(IMAGE, db=0).run(0x8003)
                self.assertEqual(asm.decode(IMAGE, 0x8003, 8, 8, "note").comment, "note")
                override = asm.decode(IMAGE, 0x8003, 8, 8, reader=lambda *args: b"\x6B")
                self.assertEqual(override.mnemonic, "RTL")

            def test_two(self):
                Probe(IMAGE, db=0).run(0x8003)

        with (patch.object(queue.importlib, "import_module", return_value=SimpleNamespace(Cases=Cases)),
              patch.object(asm, "decode", wraps=asm.decode) as decode):
            visits, _ = queue.trace_cases({"X1": IMAGE}, ["example"])
        self.assertEqual(visits, {("X1", 0x8003): {Cases("test_one").id(), Cases("test_two").id()}})
        self.assertEqual(decode.call_count, 4)

    def test_shared_fixtures_cannot_supply_evidence_to_adjacent_tests(self):
        class First(unittest.TestCase):
            @classmethod
            def setUpClass(cls):
                Probe(IMAGE, db=0).run(0x8007)

            def test_first(self):
                Probe(IMAGE, db=0).run(0x8003)

            @classmethod
            def tearDownClass(cls):
                Probe(IMAGE, db=0).run(0x8007)

        class Next(unittest.TestCase):
            @classmethod
            def setUpClass(cls):
                Probe(IMAGE, db=0).run(0x8000, hooks={0x8005: lambda cpu: None})

            def test_second(self):
                Probe(IMAGE, db=0).run(0x8010)

        module = SimpleNamespace(First=First, Next=Next)
        with patch.object(queue.importlib, "import_module", return_value=module):
            visits, tests = queue.trace_cases({"X1": IMAGE}, ["example"])
        self.assertEqual(tests, 2)
        self.assertEqual(visits, {("X1", 0x8003): {First("test_first").id()},
                                  ("X1", 0x8010): {Next("test_second").id()}})

    def test_repeated_fetches_keep_distinct_outcomes_widths_and_test_names(self):
        class Repeats(unittest.TestCase):
            def test_branches(self):
                for m, ix, flags in [(8, 16, 0), (8, 16, 0), (8, 16, 2), (16, 8, 2)]:
                    cpu = Probe(IMAGE, db=0, m=m, ix=ix, p=flags)
                    cpu.run(0x8005, stop={0x8007, 0x8008})

            def test_other(self):
                Probe(IMAGE, db=0, m=8, ix=16).run(0x8005, stop={0x8007, 0x8008})

        execution = queue.native_execution.Execution({"X1": review_fixture()})
        module = SimpleNamespace(Repeats=Repeats)
        with (patch.object(queue.importlib, "import_module", return_value=module),
              patch.object(execution, "record", wraps=execution.record) as recorded):
            visits, tests = queue.trace_cases({"X1": IMAGE}, ["example"], execution)
        self.assertEqual(tests, 2)
        self.assertEqual(visits, {("X1", 0x8005): {Repeats(k).id() for k in ("test_branches", "test_other")}})
        self.assertEqual(execution.edges["X1"], {5: 3})
        self.assertEqual(execution.widths["X1"], {5: {(8, 16), (16, 8)}})
        self.assertEqual(recorded.call_count, 4)

    def test_wram_requires_matching_instructions_inside_a_verified_copy(self):
        image = bytearray(0x8000)
        image[asm.offset(0x00CCF2):asm.offset(0x00CCF2) + 3] = bytes.fromhex("EA EA 60")
        image[asm.offset(0x00CE40):asm.offset(0x00CE40) + 2] = bytes.fromhex("A9 00")
        image = bytes(image)

        class Copy(unittest.TestCase):
            def test_ram(self):
                cpu = Probe(image, db=0)
                cpu.put(0x7E2680, 0x6018EA, 3)  # Original NOP, substituted CLC, original RTS.
                cpu.run(0x7E2680)
                cpu.put(0x7E2900, 0x60)  # No verified source.
                cpu.run(0x7E2900)
                self.assertEqual(cpu.ram_code, {0x7E2900: b"\x60"})
                cpu.put(0x7E27CE, 0x00A9, 2)  # Last byte of the verified copy plus a fixture byte.
                cpu.run(0x7E27CE, stop={0x7E27D0})

        with patch.object(queue.importlib, "import_module", return_value=SimpleNamespace(Example=Copy)):
            visits, _ = queue.trace_cases({"X2": image}, ["example"])
        self.assertEqual(set(visits), {("X2", 0x7E2680), ("X2", 0x7E2682)})

    def test_incomplete_or_unsuccessful_suites_cannot_publish_receipts(self):
        class Skipped(unittest.TestCase):
            def test_skip(self):
                self.skipTest("No fixture")

        class Failed(unittest.TestCase):
            def test_fail(self):
                self.fail("Bad fixture")

        for mod in (SimpleNamespace(), SimpleNamespace(Group=Skipped), SimpleNamespace(Group=Failed)):
            with patch.object(queue.importlib, "import_module", return_value=mod), self.assertRaises(ValueError):
                queue.trace_cases({"X1": IMAGE}, ["example"])

    def test_historical_coverage_is_preserved_verbatim(self):
        original = "text\n" + queue.BEGIN + "\nold\n" + queue.END + "\nmanual ending\n"
        updated = original.replace("old", "new")
        generated = queue.BEGIN + "\nnew\n" + queue.END
        self.assertEqual(queue.replace_section(original, generated), updated)
        self.assertEqual(queue.replace_section(updated, generated), updated)
        for bad in (original * 2, original.replace(queue.END, ""), queue.END + queue.BEGIN):
            with self.assertRaises(ValueError):
                queue.replace_section(bad, generated)

    def test_inconsistent_byte_counts_and_unknown_movie_games_fail_closed(self):
        reviews = {g: asm.Review(g) for g in queue.ORIGINAL}
        calls = {g: {} for g in queue.ORIGINAL}
        audit = {g: dict(rom_bytes=32, xsharp_bytes=5, local_bytes=8) for g in queue.ORIGINAL}
        games = queue.summarize(audit, reviews, calls, [], [{"game": "x2"}])
        self.assertEqual(games["X2"]["registeredScenes"], 1)
        self.assertEqual(games["X2"]["entriesReached"], 0)
        with self.assertRaises(ValueError):
            queue.summarize(audit, reviews, calls, [], [{"game": "x4"}])
        audit["X3"]["local_bytes"] = 4
        with self.assertRaises(ValueError):
            queue.summarize(audit, reviews, calls, [], [])

    @unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in queue.ORIGINAL),
                         "Requires the three headerless USA images")
    def test_live_ledger_has_a_checked_caller_and_executed_entry_for_every_assignment(self):
        report = queue.build({g: asm.load_game(g) for g in queue.ORIGINAL})
        queue.verify(report)
        cases = report["assignments"]
        self.assertEqual(Counter(c["decision"] for c in cases), {"reuse": 8, "extend": 1, "new": 32})
        self.assertEqual([(c["game"], c["entry"]) for c in cases if c["decision"] == "extend"],
                         [("X2", "08:A4D0")])
        self.assertEqual([c["entry"] for c in cases if c["missing"] or not c["tests"] or not c["examples"]], [])
        for game, selectors, crossings, changes in (("X1", 50, 78, 11), ("X2", 62, 116, 18), ("X3", 60, 98, 12)):
            row = report["games"][game]
            self.assertEqual((row["palettePrograms"], row["paletteCrossings"], row["paletteDifferences"]),
                             (selectors, crossings, changes))
            self.assertEqual(row["auxiliaryMapBytes"], 2672 if game == "X1" else 0)
        for game, ranges, count in (("X1", 36, 2448), ("X2", 2, 80), ("X3", 2, 80)):
            row = report["games"][game]
            self.assertEqual((row["hdmaRanges"], row["hdmaBytes"]), (ranges, count))
        for game, row in report["games"].items():
            self.assertEqual((row["stage01ColumnVisits"], row["stage01ColumnContacts"],
                              row["stage01ColumnBytes"]), (559, 1016, 16) if game == "X1" else (0, 0, 0))
        actor_keys = ("actorInitializations", "actorSetPairs", "actorHeaders", "actorHeaderBytes",
                      "paletteCycleEvents", "paletteCycleSelectors", "paletteCycleBytes")
        for game, expected in (("X1", (441, 871, 78, 156, 28, 30, 3788)),
                               ("X2", (470, 1704, 64, 128, 123, 75, 5277)),
                               ("X3", (506, 993, 65, 325, 189, 104, 6776))):
            self.assertEqual(tuple(report["games"][game][k] for k in actor_keys), expected)
        door_keys = ("doorPlacements", "doorScenarios", "doorDmaRequests", "doorSourceBytes", "doorLayoutBytes")
        for game, expected in (("X1", (30, 36, 1278, 1287, 921)), ("X2", (30, 30, 1080, 1650, 1116)),
                               ("X3", (65, 74, 2640, 1685, 1136))):
            self.assertEqual(tuple(report["games"][game][key] for key in door_keys), expected)
        inventory = report["frontier"]
        self.assertTrue(inventory["followUps"])
        for item in inventory["followUps"]:
            self.assertTrue(item["tests"])
            self.assertTrue((asm.SOURCE / (item["review"] + ".json")).is_file())
        for game, g in inventory["games"].items():
            r = report["games"][game]
            observed = report["execution"]["games"][game]
            self.assertEqual(observed["instructions"], r["instructionStarts"])
            self.assertTrue(0 < observed["matchingWidths"] <= observed["reached"] <= observed["instructions"])
            self.assertTrue(0 < observed["bothDirections"] <= observed["observed"] <= observed["conditionals"])
            self.assertEqual(len(observed["partialBranches"]), observed["observed"] - observed["bothDirections"])
            for site in observed["partialBranches"]:
                self.assertIn(site["review"], observed["reviews"])
            self.assertEqual(len(g["directGaps"]), r["unresolvedTargets"])
            self.assertEqual(g["totals"], dict(instructions=r["instructionBytes"],
                             otherDocumented=r["documentedBytes"] - r["instructionBytes"],
                             localOnly=r["localBytes"] - r["documentedBytes"],
                             unaccounted=r["romBytes"] - r["localBytes"]))
            for b in g["banks"]:
                start = int(b["fileOffset"], 16)
                previous = start - 1
                count = 0
                for gap in b["unaccountedFileRanges"]:
                    lo, hi = (int(v, 16) for v in gap.split(".."))
                    self.assertTrue(previous < lo <= hi < start + 0x8000)
                    previous = hi
                    count += hi - lo + 1
                self.assertEqual(count, b["unaccounted"])


if __name__ == "__main__":
    unittest.main()

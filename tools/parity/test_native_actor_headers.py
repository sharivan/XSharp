"""First-visit actor header evidence, indirect resource joins and conflicting paths."""
from collections import Counter
from hashlib import sha256
import os
from pathlib import Path
import re
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_actor_headers as hdr
from native_actor_headers import asm, dispatch, placements, programs
from native_probe import C, N, V, Z


class DirectoryRules(unittest.TestCase):
    def test_last_record_wins_then_key_0a_attributes_are_overridden(self):
        data = dict(stages=[dict(selectors=["first", "second"])], loadSets=[
            dict(address="first", records=[
                dict(resource="01", destinationWord="1220", adjustment=16),
                dict(resource="01", destinationWord="0420", adjustment=24),
                dict(resource="0A", destinationWord="0C50", adjustment=16),
            ]),
            dict(address="second", records=[]),
        ])
        sets = hdr._contexts(data, 0)
        self.assertEqual(sets, [
            {0x7F8201: 0x42, 0x7F8301: 0x23, 0x7F820A: 0xC5, 0x7F830A: 4},
            {0x7F830A: 4},
        ])

    def test_only_the_pinned_profiles_match_the_extractor_base_addresses(self):
        source = (asm.ROOT / "EnemyExtractor/RomImage.cs").read_text(encoding="utf-8-sig")
        lines = re.findall(r'new RomProfile\("(x[123])", "([0-9a-fA-F]+)", (0x[0-9a-fA-F]+),', source)
        self.assertEqual([(g.upper(), digest.lower(), int(table, 16)) for g, digest, table in lines],
                         [(g, asm.REVISIONS[g], p.table | 0x800000) for g, p in hdr.PROFILES.items()])
        with self.assertRaisesRegex(ValueError, "revision"):
            hdr.describe("X1", bytes(100))
        for selector in (0, 0x6E):
            with self.assertRaisesRegex(ValueError, "selector"):
                hdr.recovery(bytes(100), selector)


@unittest.skipUnless(all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in hdr.PROFILES),
                     "Requires the three approved USA images")
class HeaderPaths(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: asm.load_game(g) for g in hdr.PROFILES}
        cls.reports = {g: hdr.describe(g, image) for g, image in cls.images.items()}

    def test_every_placed_type_three_event_has_exactly_one_first_outcome(self):
        totals = {"X1": (581, 441, 139, 441, 871), "X2": (550, 470, 63, 470, 1704),
                  "X3": (559, 506, 41, 501, 993)}
        stops = {"X1": {"80:8701": 1},
                 "X2": {"00:83B6": 13, "05:87D9": 2, "7E:2683": 1, "7E:2689": 1},
                 "X3": {"00:8410": 12}}
        for game, report in self.reports.items():
            with self.subTest(game=game):
                sections = placements.decode_directory(self.images[game], placements.DIRECTORIES[game])
                expected = [(k, row.index, row.selector) for k, (_, _, rows) in enumerate(sections)
                            for row in rows if row.kind == 3]
                observed = [(int(group["stage"], 16), i, int(code, 16))
                            for code, actor in report["actors"].items()
                            for group in actor["placements"] for i in group["events"]]
                self.assertEqual(sorted(observed), expected)
                counts = report["counts"]
                outcomes = counts["placements"]
                self.assertEqual((len(expected), outcomes["initialized"], outcomes["returned"],
                                  counts["placementMatches"], counts["placementSetPairs"]), totals[game])
                self.assertEqual({k: n for k, n in outcomes.items() if ":" in k}, stops[game])
                self.assertEqual(sum(outcomes.values()), len(expected))

    def test_proved_bytes_exclude_unexecuted_rows_and_distinguish_zero_subtypes(self):
        totals = {"X1": (108, 78, 51, 78, 102, 156), "X2": (110, 64, 47, 64, 94, 128),
                  "X3": (110, 66, 57, 65, 285, 325)}
        for game, report in self.reports.items():
            with self.subTest(game=game):
                p = hdr.PROFILES[game]
                counts = report["counts"]
                self.assertEqual((len(report["actors"]), counts["subtypeZero"]["initialized"],
                                  counts["fromPlacement"], counts["distinctHeaders"],
                                  counts["placementBytes"], counts["headerBytes"]), totals[game])
                provenance = {}
                for actor in report["actors"].values():
                    first = actor["subtypeZero"]
                    if "header" in first:
                        provenance.setdefault(first["header"], "subtypeZero")
                    for case in actor["placements"]:
                        if "header" in case:
                            provenance[case["header"]] = "placement"
                self.assertEqual(provenance.keys(), report["headers"].keys())
                expected = {asm.offset(p.table) + (int(code, 16) - 1) * p.width + k: kind
                            for code, kind in provenance.items() for k in range(p.width)}
                actual = {}
                for segment in report["ranges"]:
                    start, length = int(segment["fileOffset"], 16), segment["length"]
                    self.assertEqual(asm.offset(programs.snes(segment["address"])), start)
                    data = self.images[game][start:start + length]
                    self.assertEqual(sha256(data).hexdigest(), segment["sha256"])
                    for i in range(start, start + length):
                        self.assertNotIn(i, actual)
                        actual[i] = segment["kind"]
                self.assertEqual(actual, expected)

    def test_helper_widths_motion_clear_and_status_on_nonzero_slots(self):
        for game, p in hdr.PROFILES.items():
            image = self.images[game]
            d = p.slot
            for entry in (p.entry, hdr.EXPLICIT) if game == "X3" else (p.entry,):
                header = 0x13 if entry == hdr.EXPLICIT else 0x34
                fields = asm.read(image, p.table + (header - 1) * p.width, p.width)
                key = fields[1]
                for attr, nz in ((0, Z), (0x7F, 0), (0x83, N)):
                    with self.subTest(game=game, entry=hex(entry), attr=attr):
                        cpu = hdr.Reads(image, p, db=p.table >> 16, d=d, a=0xCC13,
                                        x=0xBB, y=0x24, p=C | V | N | Z)
                        for k in range(64):
                            cpu.put(d + k, 0xA5)
                        cpu.put(d + 10, 0x6734, 2)
                        cpu.put(0x7F8200 + key, 0x59)
                        cpu.put(0x7F8300 + key, attr)
                        cpu.run(entry)
                        self.assertEqual((cpu.pc, cpu.d, cpu.db, cpu.m, cpu.ix),
                                         (p.rtl, d, p.table >> 16, 8, 8))
                        self.assertEqual((cpu.a & 255, cpu.x, cpu.y), (attr, key, 0x24))
                        self.assertEqual(cpu.p & (C | N | V | Z), nz | (0 if game == "X3" else V))
                        self.assertEqual([cpu.byte(d + k) for k in (0, 1, 2, 0x11, 0x16, 0x18)],
                                         [0xA5, 2, 0xA5, attr, fields[0], 0x59])
                        self.assertEqual([cpu.word(d + k) for k in (0x1A, 0x1C, 0x1E)], [0, 0, 0])
                        if game == "X3":
                            self.assertEqual(cpu.word(0), (header - 1) * 5)
                            self.assertEqual(cpu.byte(d + 0x10), 0)
                            self.assertEqual(cpu.word(d + 0x30), 0xA5A5 if entry == hdr.EXPLICIT else 0)
                            self.assertEqual(bytes(cpu.byte(d + k) for k in (0x26, 0x27, 0x28)), fields[2:])
                        else:
                            self.assertEqual(cpu.word(d + 0x30), 0xA500)
                            self.assertEqual([cpu.byte(d + k) for k in (0x10, 0x26, 0x27, 0x28)],
                                             [0xA5, 0xA5, 0xA5, 3])

    def test_id_6a_inherits_its_parent_in_x1_but_reads_a_header_in_x2(self):
        report = self.reports["X1"]
        self.assertEqual(report["headers"]["69"]["address"], "86:A6B4")
        self.assertNotIn("6A", report["headers"])
        self.assertEqual(report["actors"]["6A"]["extractorAddress"], "86:A6B6")
        self.assertEqual(asm.read(self.images["X1"], 0x818050, 3), bytes.fromhex("BD B6 A6"))
        children = report["examples"]["child"]
        for row, index, x, y, attr in zip(children, (0, 4), (94, 162), (1064, 1384), ("69", "29"),
                                         strict=True):
            self.assertEqual((row["event"], row["x"], row["y"], row["phaseTwoVisits"],
                              row["childSlot"]), (index, x, y, 100, "0EA8"))
            self.assertEqual(row["fields"], {"+0A": "6A", "+11": attr, "+16": "2C", "+18": "00",
                                             "+26": "02", "+27": "02", "+28": "03"})
        other = self.reports["X2"]
        self.assertEqual(other["headers"]["6A"]["address"], "06:A41F")
        self.assertEqual(other["actors"]["6A"]["subtypeZero"],
                         dict(call="02:CC58", entry="00:DA22", header="6A"))

    def test_explicit_id_13_for_4b_skips_the_marker_and_then_overwrites_defaults(self):
        r = self.reports["X3"]
        self.assertEqual(r["overrides"], [dict(stage="01", actor="4B", events=[108, 110, 112], header="13")])
        self.assertNotIn("4B", r["headers"])
        self.assertEqual(r["actors"]["4B"]["extractorAddress"], "86:E400")
        self.assertEqual(r["headers"]["13"], dict(address="06:E2E8", fileOffset="0362E8", assembly="2C",
                                                  key="2B", contact=0, health=10, damageTable="0E"))
        marker, *active = r["examples"]["explicit"]
        self.assertEqual((marker["event"], marker["subtype"], marker["shared"]), (107, "80", "00"))
        self.assertEqual([item["subtype"] for item in active], ["01", "02", "04"])
        for item in active:
            self.assertEqual((item["stopBefore"], item["shared"]), ("05:C3AD", "FF"))
            self.assertEqual(item["fields"], {"+12": "06", "+26": "08", "+27": "08", "+28": "0F",
                                              "+30": "00", "+31": "AB"})

    def test_flag_recovery_wraps_its_offset_and_uses_backup_at_the_next_pool(self):
        image = self.images["X3"]
        for selector, key, address in ((0x34, "AC", "06:E38E"), (0x35, "67", "06:E293"),
                                       (0x4B, "2A", "06:E301"), (0x4C, "02", "06:E306")):
            cpu, read = hdr.recovery(image, selector, slot=0x12D8, flags=0x43, attribute=0xAD)
            self.assertEqual((read["key"], read["address"]), (key, address))
            self.assertEqual(cpu.byte(cpu.d + 0x11), 0x4F)
            self.assertIn(0x02DEC7, cpu.trace)
        self.assertEqual(self.reports["X3"]["headers"]["35"]["key"], "8A")
        cpu, read = hdr.recovery(image, 0x35, slot=0x1318, backup=0xB3, attribute=0x08)
        self.assertIsNone(read)
        self.assertEqual(cpu.byte(cpu.d + 0x11), 0xB3)
        self.assertNotIn(0x02DEC7, cpu.trace)

    def test_hangerter_task_06_delivers_a_different_key_from_the_wrapped_hit_path(self):
        image, report = self.images["X3"], self.reports["X3"]
        data = programs.catalogue("X3", image)
        contexts = hdr._contexts(data, 1)
        task = hdr._loaded("X3", image, data, 1, 6, contexts[6])
        self.assertIn(0x7F8349, task)
        self.assertNotIn(0x7F8302, task)
        rows = placements.decode_directory(image, placements.DIRECTORIES["X3"])[1][2]
        slots = dispatch.decode(image, dispatch.DISPATCH["X3"][3])
        cpu, result = hdr._first(image, "X3", slots, 0x4C, 1, rows[61], task.items())
        self.assertEqual(result, dict(header="4C", call="05:C5EB", entry="02:E15C"))
        self.assertEqual([cpu.byte(cpu.d + k) for k in (0x11, 0x18, 0x26, 0x27, 0x28)],
                         [task[0x7F8349], task[0x7F8249], 1, 5, 2])
        case, = report["actors"]["4C"]["placements"]
        self.assertEqual((case["sets"], case["restoreSets"]), (["06"], ["00", "02", "05", "0B"]))
        self.assertEqual(Counter(row["actor"] for row in report["disjoint"]), {"4C": 1, "4D": 5, "51": 1})

    def test_five_missing_x3_keys_reach_a_nonpublishing_priority_in_one_or_two_visits(self):
        missing = self.reports["X3"]["unmatched"]
        self.assertEqual([(r["stage"], r["actor"], r["events"][0], r["key"]) for r in missing],
                         [("05", "3A", 143, "00"), ("06", "2A", 108, "47"), ("06", "3C", 14, "62"),
                          ("09", "40", 38, "BF"), ("0A", "5A", 128, "AB")])
        for row in missing:
            self.assertEqual(row["visits"][0]["+18"], "59")
            self.assertEqual(row["visits"][-1]["+12"], "0C")
            self.assertEqual(row["submissionReturn"], "02:D68E")
        first, second = missing[-1]["visits"]
        self.assertEqual((first["+12"], first["+02"], second["+02"]), ("00", "02", "04"))
        self.assertEqual((second["+18"], second["+11"], second["+26"], second["+27"]),
                         ("00", "09", "06", "00"))


if __name__ == "__main__":
    unittest.main()

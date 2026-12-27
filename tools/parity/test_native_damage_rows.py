"""Verify actual selector provenance independently from the all-pairs response sweep."""
from copy import deepcopy
from dataclasses import replace
import csv
from io import StringIO
import json
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from audit_research_symbols import evidence_ranges, verify
import native_damage_rows as damage
from native_probe import Probe, X


def game_case(game):
    return unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_"+game), f"Requires the approved {game} USA image")


class Checks:
    @classmethod
    def setUpClass(cls):
        cls.spec = damage.PROFILES[cls.game]
        cls.image = asm.load_game(cls.game)
        cls.starts = damage.layout(cls.image, cls.spec)

    def forced(self, row, col, hp=32):
        data = damage.direct(self.image, self.spec, self.starts, row, col, hp=hp)
        return dict(zip(damage.HEADERS, data, strict=True))

    def test_only_actor_receipts_reach_the_auditor(self):
        name = self.game.lower()
        data, content = damage.report(self.image, self.spec, damage.recorded(self.spec))
        asm.verify({name+".json": json.dumps(data, indent=2)+"\n", name+".csv": content}, damage.DEST)
        origin = f"docs/parity/native-damage-rows/{name}.json"
        measured = list(evidence_ranges(data, origin))
        self.assertEqual(measured, [(self.game, r["address"], r["length"], r["sha256"]) for r in data["ranges"]])
        self.assertEqual(list(evidence_ranges(dict(data, romSha1="0"*40), origin)), [])
        actual = {i for _, a, n, digest in measured for i in verify(self.image, a, n, digest, origin)}
        forced = damage.offsets(data["controls"]["syntheticRanges"])
        self.assertEqual((len(data["witnesses"]), len(actual), len(forced)), self.counts)
        self.assertEqual(actual, damage.offsets(data["ranges"]))
        self.assertEqual(len(forced - actual), data["controls"]["controlOnlyBytes"])
        self.assertTrue(actual < forced)
        self.assertEqual(data["controls"]["routes"], self.routes)
        missing = set(range(asm.offset(self.spec.base)+2*self.spec.rows, asm.offset(self.spec.first)))
        self.assertFalse(missing & forced)
        rows = list(csv.DictReader(StringIO(content)))
        self.assertEqual(len(rows), self.spec.rows*self.spec.columns)
        ids = [int(r["actorWitness"]) for r in rows if r["actorWitness"]]
        self.assertEqual(sorted(ids), list(range(self.counts[0])))
        for line in rows:
            if not line["actorWitness"]:
                continue
            hit = data["witnesses"][int(line["actorWitness"])]
            self.assertEqual((line["row"], line["column"], line["address"].replace(":", ""), line["value"]),
                             (hit["row"], hit["column"], hit["response"], hit["value"]))

    def test_reject_foreign_images_unsupported_bounds_and_false_origins(self):
        with self.assertRaisesRegex(ValueError, "revision"):
            damage.layout(b"", self.spec)
        with self.assertRaisesRegex(ValueError, "profile"):
            damage.layout(self.image, replace(self.spec, columns=self.spec.columns+1))
        for row, col in ((0, -1), (-1, 0), (self.spec.rows, 0), (0, self.spec.columns), (True, 3)):
            with self.assertRaisesRegex(ValueError, "Selector"):
                self.forced(row, col)
        with self.assertRaisesRegex(ValueError, "pointer"):
            damage.cell_address(self.spec, (self.spec.end-self.spec.columns+1, *self.starts[1:]), 0, 0)
        previous = damage.recorded(self.spec)
        for key in ("shotStore", "bodyStore", "pointer", "slot", "value", "hitbox"):
            altered = deepcopy(previous)
            altered[0][key] = "FFFF"
            with self.assertRaisesRegex(ValueError, "witness"):
                damage.validate_witnesses(self.image, self.spec, altered)
        with self.assertRaisesRegex(ValueError, "witness"):
            damage.validate_witnesses(self.image, self.spec, previous[1:])

    def test_mask_before_subtraction_and_both_sides_of_the_zero_branch(self):
        row, col, hp = self.numeric
        for initial in (0, hp-1, hp, hp+1, 127):
            with self.subTest(hp=initial):
                line = self.forced(row, col, initial)
                self.assertEqual(line, self.forced(row, col, initial+128))
                self.assertEqual(int(line["value"], 16), hp)
                depleted = initial <= hp
                self.assertEqual(line["hpByte"], 128 + max(0, initial-hp))
                self.assertEqual((line["result"], line["weaponPhase"], line["weapon2"], line["weapon3"]),
                                 (255, 6, 85, 163) if depleted else (1, 8, 0, 0))


@game_case("X1")
class X1Rows(Checks, unittest.TestCase):
    game, counts, numeric = "X1", (56, 72, 610), (10, 14, 3)
    routes = dict(damage=447, reflect=79, zero=40, deplete=34)

    def test_ice_muzzle_and_receiver_aliases(self):
        self.assertEqual(self.starts[1], self.starts[2])
        self.assertEqual(len(set(self.starts)), 19)
        self.assertEqual(self.starts[19], 0x86F199)
        self.assertEqual(self.forced(1, 17)["route"], "zero")
        self.assertEqual(self.forced(2, 17, 0)["route"], "deplete")
        self.assertEqual(self.forced(0, 29)["weapon30"], 0)
        self.assertEqual(self.forced(12, 29)["weapon30"], 0)
        witnesses = damage.recorded(self.spec)
        muzzle = [w for w in witnesses if w["request"] == [0, 4]]
        self.assertEqual([(w["slot"], w["column"], w["shotStore"]) for w in muzzle],
                         [("1268", "1D", "819D54")]*8)
        ice = [w for w in witnesses if w["stage"] == "06" and w["column"] in ("0E", "17")]
        self.assertEqual([w["hpAfter"] for w in ice], [149, 148])

    def test_replacing_the_same_byte_even_through_a_mirror_breaks_provenance(self):
        with damage.Origins(self.image, self.spec).watch() as audit:
            p = Probe(self.image, db=0x86, d=0x0E68, a=12)
            p.run(0x81C547, stop=(0x81C549,))
            p.d, p.y, p.a, p.p = 0x0BA8, 0x1228, 0, p.p & ~X
            p.run(0x8194BC, stop=(0x8194BF,))
            p.d, p.x = 0x0E68, 0x1228

            def hit(q):
                audit.begin()
                q.run(0x849E10, stop=(0x849E43,))

            intact = deepcopy(p)
            intact.put(0x1233, 0xFF)
            intact.put(0x0E91, 0xFF)
            hit(intact)
            self.assertEqual([e[3] for e in audit.events[:4]], [0x8194BC, 0, 0x81C547, 0])
            for addr, value, size in ((0x7E0E90, 12, 1), (0x801232, 0, 1), (0x860E8F, 0xC00, 2)):
                q = deepcopy(p)
                q.put(addr, value, size)
                with self.assertRaisesRegex(ValueError, "provenance"):
                    hit(q)
            q = deepcopy(p)
            q._write(0x7E1231, 0, 16)
            with self.assertRaisesRegex(ValueError, "provenance"):
                hit(q)
            q = deepcopy(p)
            q.db = 6
            with self.assertRaisesRegex(ValueError, "Wrong actor"):
                hit(q)


@game_case("X2")
class X2Rows(Checks, unittest.TestCase):
    game, counts, numeric = "X2", (3, 5, 1127), (3, 1, 5)
    routes = dict(damage=744, reflect=361, zero=55, deplete=56)

    def test_overlapping_last_and_first_column_and_slidame_visits(self):
        self.assertEqual([n for n, addr in enumerate(self.starts) if addr == 0x06F4C8], [3, 4, 17, 18, 19])
        for pair in ((11, 37), (12, 0)):
            line = self.forced(*pair)
            self.assertEqual((line["address"], line["value"], line["handler"]), ("06:F5D1", "80", "08:DB7D"))
        self.assertEqual(self.forced(0, 4)["weapon30"], 0)
        self.assertEqual(self.forced(0, 7)["weapon38"], self.spec.actor)
        self.assertEqual([(w["visit"], w["column"], w["value"]) for w in damage.recorded(self.spec)],
                         [(1, "00", "03"), (1, "01", "05"), (2, "03", "08")])


@game_case("X3")
class X3Rows(Checks, unittest.TestCase):
    game, counts, numeric = "X3", (16, 34, 1400), (25, 0, 1)
    routes = dict(damage=889, reflect=279, zero=136, deplete=21, link=5)

    def test_five_links_adjacent_payload_and_nonlethal_attachment(self):
        for row, value in ((3, 2), (4, 4), (5, 4), (6, 6), (11, 4)):
            link = self.forced(row, 8)
            self.assertEqual((link["handler"], link["actor33"], link["weapon38"]),
                             ("04:D00E", self.spec.weapon, self.spec.actor))
            self.assertEqual((link["weaponPhase"], link["weapon2"], link["weapon3"]), (6, 255, value))
        wave = self.forced(3, 4, 19)
        self.assertEqual((wave["extraRead"], wave["actor33"], wave["actor30"]), ("06:E588", 4, 68))
        self.assertEqual(self.forced(3, 4, 18)["extraRead"], "")
        for col in (14, 23):
            other = self.forced(3, col)
            self.assertEqual((other["actorPhase"], other["actor30"], other["weapon38"]),
                             (10, 16, self.spec.actor))
        self.assertEqual(self.forced(10, 18)["weapon30"], 0)

    def test_guard_selects_another_row_before_the_second_visit(self):
        tiger = [w for w in damage.recorded(self.spec) if w["actor"] == "56"]
        self.assertEqual([(w["visit"], w["row"], w["column"], w["response"], w["hpAfter"]) for w in tiger],
                         [(1, "19", "00", "06E855", 159), (2, "0D", "01", "06E668", 32)])
        self.assertEqual(self.forced(25, 1)["value"], "01")
        self.assertEqual(self.forced(13, 1)["value"], "80")


if __name__ == "__main__":
    unittest.main()

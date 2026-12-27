"""Guards for shared managed comparison runs. No compiler or private inputs required."""
from dataclasses import replace
import json
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch

import native_managed_replay as replay


def family(name="ice", key="ice-1-0"):
    return replay.Family(name, name+".cs", "fixture "+name, "FullyQualifiedName~Research"+name, {key: [[1, 2], [2, 3]]})


class ManagedBatch(unittest.TestCase):
    def test_source_digest_only_normalizes_line_endings_in_text(self):
        with TemporaryDirectory() as out:
            source = Path(out)/"source.cs"
            source.write_bytes(b"first\nsecond\n")
            expected = replay.sha256(source.read_bytes()).hexdigest()
            source.write_bytes(b"first\r\nsecond\r\n")
            self.assertEqual(replay.asm.source_sha256(source), expected)
            for changed in (b"first\nsecond", b"first\nsecond \n", b"first\rsecond\n", b"other\nsecond\n"):
                source.write_bytes(changed)
                self.assertNotEqual(replay.asm.source_sha256(source), expected)
            raw = Path(out)/"rom.bin"
            raw.write_bytes(b"first\r\nsecond\r\n")
            self.assertEqual(replay.asm.source_sha256(raw), replay.sha256(raw.read_bytes()).hexdigest())

    def test_ostrich_input_names_match_the_portable_recording_keys(self):
        import native_ostrich_motion as motion
        import native_ostrich_runner as runner
        import native_ostrich_battle as battle
        for study in (motion, runner, battle):
            with self.subTest(study=study.__name__):
                _, hashes = replay.visits.recorded(study.DEST, study.CASES)
                self.assertEqual(set(hashes), {*study.FILES, *replay.visits.SUPPORT})

    def test_same_logical_result_cannot_be_written_by_two_suites(self):
        for key in ("ice-1-0", "Ice-1-0", "../ice", "result.json", "x/y"):
            with self.subTest(key=key), self.assertRaisesRegex(ValueError, "output"):
                replay.plan([family(), family("slide", key)])

    def test_filter_and_source_collisions_fail_before_a_build(self):
        case = family("slide", "snail-1-0")
        for item in (replace(case, source="Ice.cs"), replace(case, source="../A.cs"),
                     replace(case, selection="FullyQualifiedName~ResearchIceSlope"),
                     replace(case, selection="ClassName~x"), replace(case, selection="FullyQualifiedName~Research")):
            with self.subTest(item=item), self.assertRaises(ValueError):
                replay.plan([family(), item])
        with self.assertRaisesRegex(ValueError, "No managed"):
            replay.plan([])

    def test_recordings_have_disjoint_outputs_and_replay_against_themselves(self):
        import native_managed_profiles as profiles
        self.assertEqual(profiles.guide(), (profiles.DEST/"README.md").read_text(encoding="utf-8"))
        with self.assertRaises(ValueError):
            replay.select(None, {"families": {"unlisted": {}}})
        self.assertEqual(replay.select(None, {"families": {"floor_gun": {}}}), ["floor_gun"])
        self.assertEqual(replay.select(["surface_jump"], None), ["surface_jump"])
        groups = [replay.load(k) for k in replay.FAMILIES if k != "door_geometry"]
        _, _, keys = replay.plan(groups)
        self.assertIn("ice-1-0", keys)
        self.assertIn("snail-1-0", keys)
        self.assertEqual(len(keys), len(set(k.lower() for k in keys)))
        measured = {k: rows for f in groups for k, rows in f.recorded.items()}
        self.assertEqual(replay.compare(groups, measured)["changed"], 0)
        changes = profiles.read("secondary-changes")
        self.assertEqual(changes, [["tunnel", k, "shotY", 1428, 1430] for k in range(12, 47)])
        self.assertEqual(profiles.shot_changes(measured, profiles.changed_shots(measured, changes)), changes)
        self.assertEqual(measured["tunnel"][11][12], 1428)
        for invalid in (changes[::-1], changes+changes[:1], [["tunnel", 0, "shotY", 1428, 1430]],
                        [["open", 20, "shotY", 1428, 1430]], [["tunnel", 12, "shotY", 1428, True]]):
            with self.subTest(change=invalid[0]), self.assertRaises(ValueError):
                profiles.changed_shots(measured, invalid)

    def test_types_missing_keys_and_changed_lengths_are_separate(self):
        first = replay.first_change
        self.assertEqual(first([1], [True]), dict(path=(0,), recordedType="int", measuredType="bool"))
        self.assertEqual(first({"a": 0}, {"b": 0}), dict(path=(), missing=["a"], extra=["b"]))
        self.assertEqual(first([[1, 2]], [[1]]), dict(path=(0,), recordedLength=2, measuredLength=1))
        self.assertIsNone(first({"a": 1, "b": 2}, {"b": 2, "a": 1}))
        self.assertEqual(replay.digest({"a": 1, "b": 2}), replay.digest({"b": 2, "a": 1}))

    def test_first_change_keeps_zero_based_coordinates_and_later_edits_change_digest(self):
        case = family()
        result = replay.compare([case], {"ice-1-0": [[1, 4], [2, 3]]})
        row = result["families"]["ice"]
        self.assertEqual((result["changed"], row["changed"]), (1, 1))
        self.assertEqual(row["firstChanges"]["ice-1-0"], dict(path=(0, 1), recorded=2, measured=4))
        other = replay.compare([case], {"ice-1-0": [[1, 4], [2, 5]]})
        self.assertNotEqual(replay.digest(result), replay.digest(other))
        self.assertEqual(replay.digest(result), replay.digest(json.loads(json.dumps(result))))

    def test_missing_unexpected_or_empty_result_fails(self):
        for data in ({}, {"ice-1-0": []}, {"ice-1-0": [[1]], "extra": [[1]]}):
            with self.subTest(data=data), self.assertRaises(ValueError):
                replay.compare([family()], data)

    def test_only_opted_in_projects_change_the_source_set_and_the_build(self):
        project = "XSharp.Bosses.X1"
        paths = replay.input_patterns(enemy_definitions=True)
        more = replay.input_patterns(enemy_definitions=True, extra_definitions=(project,))
        self.assertEqual(more, paths+[project+"/Assets/Enemies/*.json"])
        for unknown in (("XSharp.Enemies.X4",), ("../assets",), (project+"*",), project):
            with self.assertRaisesRegex(ValueError, "optional definition"):
                replay.input_patterns(enemy_definitions=True, extra_definitions=unknown)
        ice = replace(family(), extra_definitions=(project,))
        slide = replace(family("slide", "snail-1-0"), extra_definitions=(project,))
        with patch.object(replay, "input_stamp", return_value={"files": 12}) as stamped:
            with patch.object(replay, "run_fixture", return_value={**ice.recorded, **slide.recorded}) as build:
                self.assertEqual(replay.measure([ice, slide])["changed"], 0)
            self.assertEqual(build.call_args.kwargs, {"enemy_definitions": True, "extra_definitions": (project,)})
            self.assertEqual([c.kwargs for c in stamped.call_args_list], [{"extra_definitions": (project,)}]*2)

    def test_switch_changes_have_their_own_zero_based_clock(self):
        import native_managed_profiles as profiles
        import native_charge_switch as charge
        base = replay.load("charge_switch").recorded
        delta = profiles.read("switch-changes")
        updated = profiles.apply_changes(charge, base, delta, first=0)
        self.assertEqual(profiles.changes(charge, base, updated), delta)
        self.assertEqual(len(delta), 80)
        self.assertEqual({v[2] for v in delta}, {"first", "second"})
        for source in (0, 2, 4):
            for count, level in ((140, 1), (200, 2)):
                name = f"chargeswitch-{source}-{count}"
                self.assertEqual(updated[name][1][7:9], [level, level] if source else [0, 0])
                self.assertEqual(base[name][1][7:9], [0, 0])
                if not source:
                    self.assertEqual(updated[f"chargeswitch-0-{count-1}"][1][7:9], [level, level])
        case, t, field, old, new = delta[0]
        for invalid in (delta[::-1], delta+delta[:1], [[case, -1, field, old, new]],
                        [[case, 8, field, old, new]], [[case, t, field, old, False]],
                        [[case, t, "t", t, 1]], [[case, t, field, 55, new]]):
            with self.subTest(change=invalid[0]), self.assertRaises(ValueError):
                profiles.apply_changes(charge, base, invalid, first=0)

    def test_one_build_reads_every_case_and_detects_source_changes(self):
        groups = [family(), family("slide", "snail-1-0")]

        def build(sources, selection, collect, *, enemy_definitions, extra_definitions):
            self.assertEqual(extra_definitions, ())
            self.assertEqual(set(sources), {"ice.cs", "slide.cs"})
            self.assertEqual(selection, "FullyQualifiedName~Researchice|FullyQualifiedName~Researchslide")
            self.assertTrue(enemy_definitions)
            with TemporaryDirectory() as tmp:
                for group in groups:
                    for key, result in group.recorded.items():
                        (Path(tmp)/(key+".json")).write_text(json.dumps(result), encoding="utf-8")
                return collect(Path(tmp))

        with patch.object(replay, "run_fixture", side_effect=build) as runner:
            with patch.object(replay, "input_stamp", return_value={"files": 10, "sha256": "sample"}):
                self.assertEqual(replay.measure(groups)["changed"], 0)
            runner.assert_called_once()
            with patch.object(replay, "input_stamp", side_effect=[{"files": 10}, {"files": 11}]):
                with self.assertRaisesRegex(ValueError, "changed during"):
                    replay.measure(groups)


if __name__ == "__main__":
    unittest.main()

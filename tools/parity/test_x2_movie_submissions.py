"""P01. Additional CPU evidence does not supersede the pinned movie comparison."""
import csv
from io import BytesIO
from pathlib import Path
import tempfile
import unittest

import x2_stage_task_clock as task
from linux_x2_neons_display import Series
from movie_scene_actors import SubmissionOrder
from movie_scene_actors_x2 import PURPLE
from x2_movie_submissions import CommandPairs, Dispatch


class CommandPairTests(unittest.TestCase):
    def test_cleared_counter_is_still_unknown_outside_the_cpu_report(self):
        paired = CommandPairs()
        paired.command(1, [0x1878, 0x1838])
        paired.command(2, [0x1838, 0x1878])
        general = SubmissionOrder("x2", paired.observe)
        memory = bytearray(8192)
        for frame in range(3):
            general.begin(frame, memory, None)
            general.add(frame, memory, 0x1838, {"draw": {"order": 1}}, (0, 0))
            general.add(frame, memory, 0x1878, {"draw": {"order": 2}}, (0, 0))
        self.assertEqual(3, general.counts["unavailable"])
        report = paired.report(general.counts)
        self.assertEqual(1, report["additionalEqual"])
        self.assertEqual(1, report["additionalDifferent"])
        self.assertEqual(2, report["firstDifference"]["frame"])
        self.assertEqual(1, report["stillUnavailable"])

    def test_missing_repeated_and_tied_images_do_not_pick_a_winner(self):
        paired = CommandPairs()
        paired.command(1, [1, 1, 2, 4])
        for a, b, order in [(1, 2, 1), (3, 4, 0), (2, 4, None)]:
            paired.observe(1, a, b, None, order)
        paired.observe(2, 2, 4, None, 1)
        self.assertEqual(4, paired.report({"unavailable": 4})["stillUnavailable"])

    def test_cross_check_does_not_count_existing_pairs_twice(self):
        paired = CommandPairs()
        paired.command(4, [4, 5])
        paired.observe(4, 5, 4, 0, 1)
        self.assertEqual(1, paired.report({"unavailable": 0})["confirmedNativeOrder"])
        with self.assertRaises(ValueError):
            paired.observe(4, 5, 4, 1, 1)
        with self.assertRaises(ValueError):
            paired.command(4, [4, 5])

    def test_incomplete_observation_is_rejected(self):
        with self.assertRaises(ValueError):
            CommandPairs().report({"unavailable": 1})


class CommandEvidenceTests(unittest.TestCase):
    HOOK = 0x10D8
    PEER = 0x1838

    @classmethod
    def launch(cls, charged):
        row = bytearray(8192)
        row[cls.HOOK:cls.HOOK+2] = bytes((1, 2))
        row[cls.HOOK+10] = 0x15 if charged else 0x0C
        row[cls.HOOK+14] = 129
        row[cls.HOOK+18] = 2 if charged else 0
        row[cls.HOOK+22] = 0x47
        row[cls.PEER] = 1
        queue = 0x780 if charged else 0x740
        row[0xEA if charged else 0xE9] = 2
        row[queue:queue+4] = cls.HOOK.to_bytes(2, 'little') * 2
        return row

    def result(self, slots, launch, *, initial=None, final=None, order=0):
        memory = (initial or bytes(8192)) + (final or launch)
        paired = CommandPairs()
        paired.command(1, slots)
        paired.corroborate(BytesIO(launch), memory, set())
        paired.observe(1, self.PEER, self.HOOK, None, order)
        return paired.report({"unavailable": 1})

    def test_both_tips_from_one_launch_are_in_front_of_the_same_peer(self):
        for charged in (False, True):
            launch = self.launch(charged)
            slots = [self.HOOK, self.HOOK, self.PEER]
            result = self.result(slots, launch)
            self.assertEqual(1, result["additionalEqual"])
            self.assertEqual(1, result["strikeLaunchPairs"])
            other = self.result(slots, launch, order=1)
            self.assertEqual(1, other["additionalDifferent"])
            self.assertEqual(0, other["firstDifference"]["native"])
            self.assertEqual(1, self.result(list(reversed(slots)), launch, order=1)["additionalEqual"])

    def test_no_resolution_for_straddled_duplicated_or_unconfirmed_tips(self):
        launch = self.launch(False)
        tip, peer = self.HOOK, self.PEER
        for slots in ([tip, peer, tip], [tip, tip, tip, peer], [tip, tip, peer, peer]):
            self.assertEqual(1, self.result(slots, launch)["stillUnavailable"])
        slots = [tip, tip, peer]
        for key, value in (("initial", launch), ("order", None)):
            self.assertEqual(1, self.result(slots, launch, **{key: value})["stillUnavailable"])
        for offset in (1, 10, 14, 18, 22):
            wrong = launch.copy()
            wrong[tip + offset] ^= 128
            self.assertEqual(1, self.result(slots, wrong)["stillUnavailable"])
        final = launch.copy()
        final[tip + 4] ^= 1
        self.assertEqual(1, self.result(slots, launch, final=final)["stillUnavailable"])
        launch[0xE9] = 1
        self.assertEqual(1, self.result(slots, launch)["stillUnavailable"])

    def test_pending_upload_is_only_evidence_for_an_unchanged_actor_pass(self):
        source = self.launch(False)
        for changed in (None, 0x9CC, self.PEER + 4, self.HOOK + 18, 0x1E60):
            held = source.copy()
            if changed is not None:
                held[changed] ^= 1
            paired = CommandPairs()
            paired.command(1, [self.HOOK, self.PEER])
            paired.corroborate(BytesIO(source), bytes(8192) + source + held, {2})
            paired.observe(2, self.PEER, self.HOOK, None, 0)
            self.assertNotIn(2, paired.commands)
            result = paired.report({"unavailable": 1})
            self.assertEqual(int(changed is None), result["additionalEqual"])
            self.assertEqual(int(changed is None), result["pendingCommandPairs"])
            self.assertEqual(int(changed is not None), result["stillUnavailable"])

    def test_carry_requires_a_block_between_submission_and_acknowledgement(self):
        def calls(pcs):
            return [dict(pc=pc, logic=252, post=255, stackPC=0x817E) for pc in pcs]

        source = calls([0xCEA4, 0xD36D, 0x7E2680, 0x7E26B4, 0x7E26C0, 0xD2AA])
        wait = calls([0x7E2000, 0x7E2027, 0x7E2034, 0x7E2042, 0x817E, 0x812B])
        next_post = calls([0x7E2000, 0x7E2027, 0x7E2034, 0x7E2042, 0x8105])
        next_post[0].update(stackPC=0x8103, post=0)
        check = Dispatch.pending_upload
        self.assertTrue(check(source, wait, next_post))
        for changed in ([], wait[:-1], wait + calls([0xCEA4]), wait[:4] + calls([0x8105]) + wait[4:]):
            self.assertFalse(check(source, changed, next_post))
        for key, value in (("stackPC", 0xDD18), ("post", 0), ("logic", 253)):
            bad = [dict(wait[0], **{key: value}), *wait[1:]]
            self.assertFalse(check(source, bad, next_post))
        self.assertFalse(check(source, wait, []))
        self.assertFalse(check(source, wait, [dict(next_post[0], post=255), *next_post[1:]]))
        self.assertFalse(check(source, wait, [dict(next_post[0], stackPC=0xDD18), *next_post[1:]]))
        self.assertFalse(check(source[:-1], wait, next_post))
        self.assertFalse(check(source + calls([0x812B]), wait, next_post))


class DispatchTests(unittest.TestCase):
    def test_split_command_and_empty_display_keep_their_own_input(self):
        # One visit wraps the counter. Its command arrives a display later.
        paired = CommandPairs()
        paired.command(2, [5, 6])
        paired.observe(2, 5, 6, None, 0)
        paired.observe(3, 5, 6, 0, 1)
        paired.observe(3, 5, 6, None, 1)
        self.assertEqual(1, paired.report({"unavailable": 2})["stillUnavailable"])
        clock = Dispatch([255, 0, 0, 0], {1}, {})
        for frame, value in enumerate([255, 0, 1, 2]):
            clock.state(frame, {"other": {"globals": {"logicCounter": value}}})
        clock.actor(self.satellite(2, 1))
        clock.actor(self.satellite(3, 0))
        detached = self.satellite(3, 2)
        detached["address"] = 6
        detached["fields"]["state"].update(status="different", managed=2)
        clock.actor(detached)
        report = clock.report(paired)
        self.assertEqual(1, report["equalSteps"])
        self.assertEqual(0, report["unavailableSteps"])
        self.assertEqual([(2, True), (3, False)],
                         [(d["frame"], d["command"]) for d in report["differentSteps"]])
        self.assertEqual([dict(counterDelta=1, ordinary=0, additional=1, satelliteSelector=1, sameFlight=1),
                          dict(counterDelta=2, ordinary=1, additional=0, satelliteSelector=1, sameFlight=0)],
                         report["orderDifferences"])

    @staticmethod
    def satellite(frame, variant):
        return dict(frame=frame, address=5, type=PURPLE, outcome="matched", fields=dict(
            initialized=dict(status="equal", native=True),
            drawRequested=dict(status="equal", native=True),
            variant=dict(status="equal", native=variant),
            routine=dict(status="equal", native=2),
            state=dict(status="equal", native=0),
            selector=dict(status="different", native=2, managed=6)))

    def test_no_clock_fallback_or_inferred_selector_for_a_reused_slot(self):
        paired = CommandPairs()
        clock = Dispatch([40, 41, 42, 43], {1, 2, 3}, {})
        for frame in range(4):
            clock.state(frame, {"other": {"timing": {"engineFrame": frame}}})
            paired.observe(frame, 5, 6, 0, 1)
            event = self.satellite(frame, 1)
            if frame == 0:
                event["outcome"] = "ambiguous"
            else:
                event["fields"][("variant", "initialized", "selector")[frame - 1]]["status"] = "unavailable"
            clock.actor(event)
        report = clock.report(paired)
        self.assertEqual(3, report["unavailableSteps"])
        self.assertEqual([], report["differentSteps"])
        self.assertEqual([dict(counterDelta=None, ordinary=4, additional=0, satelliteSelector=0, sameFlight=0)],
                         report["orderDifferences"])

    def test_optional_task_interrupt_requires_the_same_wram_and_callbacks(self):
        with tempfile.TemporaryDirectory() as name:
            base = Path(name)
            folder = base / "Example"
            folder.mkdir()
            series = Series("Example.bk2", 1, "E")
            memory = bytes(2 * 8192)
            (folder / "scene-memory.bin").write_bytes(memory)
            (base / "calls.csv").write_text("")
            tick = 225 * 1364 + 112
            with (folder / "tasks.csv").open("w", newline="") as stream:
                writer = csv.DictWriter(stream, fieldnames=task.FIELDS.split(","), restval=0)
                writer.writeheader()
                writer.writerow(dict(display=1, pc=0x7E2000, tick=tick, v=225, h=28,
                                     post=255, stackPC=0x817E))
            clock = Dispatch.read(base, series, memory, base)
            self.assertEqual({1: dict(tick=tick, post=255, stackPC=0x817E)}, clock.interrupts)
            with self.assertRaisesRegex(ValueError, "WRAM"):
                Dispatch.read(base, series, memory[:-1] + b"1", base)
            (base / "calls.csv").write_text(f"1,{0x8105},{tick + 32},0,0,0\n")
            with self.assertRaisesRegex(ValueError, "callbacks"):
                Dispatch.read(base, series, memory, base)

    def test_a_native_clock_step_requires_the_player_callback(self):
        clock = Dispatch([40, 41], set(), {})
        for frame in range(2):
            clock.state(frame, {"other": {}})
        with self.assertRaisesRegex(ValueError, "player"):
            clock.report(CommandPairs())


if __name__ == "__main__":
    unittest.main()

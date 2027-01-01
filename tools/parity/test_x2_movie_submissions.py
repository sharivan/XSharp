"""P01. Additional CPU evidence does not supersede the pinned movie comparison."""
import csv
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

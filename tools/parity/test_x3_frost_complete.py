"""Tests for a full P02 prediction, including the original terminal display."""
from copy import deepcopy
import json
import os
from pathlib import Path
from types import SimpleNamespace
import unittest
from unittest.mock import patch

import native_x3_frost_complete as complete


def receipt():
    return json.loads(complete.DEST.with_suffix(".json").read_bytes())


@unittest.skipUnless(all(os.getenv(name) for name in ("XSHARP_TEST_ROM_X3", "XSHARP_TEST_X3_FROST_END",
                                                      "XSHARP_TEST_X3_CAPTURES")), "Needs the complete private pair")
class PrivateReplay(unittest.TestCase):
    def test_every_input_from_the_embedded_mid_instruction_state(self):
        root = Path(os.environ["XSHARP_TEST_X3_CAPTURES"])
        pair = Path(os.environ["XSHARP_TEST_X3_FROST_END"])
        self.assertEqual(complete.evidence(pair, root), receipt())



class CompleteTests(unittest.TestCase):
    def test_terminal_callback_is_required_and_nothing_follows(self):
        origin = complete.origin
        phase = complete.carry.clk.Phase(1, 1000, False)
        sample = dict(frame=1, pc=complete.fp.POST, v=225, h=30, cycles=1120,
                      stacked=0x8103, status=0x35, **dict.fromkeys(origin.boot.REGS, 0))
        raw = tuple(sample[key] for key in ("pc", "cycles", *origin.boot.REGS))
        end = [SimpleNamespace(phase=phase, rows=[raw], vector=0x8103, status=0x35)]
        with patch.object(complete, "LAST", 1):
            complete.compare_final(end, [sample])
            for events in ([], [sample, sample], [dict(sample, status=0x34)], [dict(sample, stacked=0x8106)],
                           [dict(sample, x=1)], [dict(sample, cycles=1122)], [dict(sample, frame=2)]):
                with self.subTest(events=events), self.assertRaises(ValueError):
                    complete.compare_final(end, events)
        with self.assertRaises(ValueError):
            complete.compare_final(end, [sample])
        with self.assertRaises(ValueError):
            origin.compare(end, iter([sample]))

    def test_shifted_gate_with_the_same_count_is_rejected(self):
        # Minimal timeline before the independent HP table check. Move the gate
        # from the contact to the action without changing either count.
        def sample(flag, action):
            mem = bytearray(8192)
            mem[0x1F25:0x1F2C] = bytes([flag])*7
            mem[0x1F4F] = 127*flag
            mem[0x9DA] = action
            return mem

        bad = [sample(0, 0), sample(1, 0x18), sample(0, 0)]
        with self.assertRaisesRegex(ValueError, "one observation ahead"):
            complete.pickups(bad, {0, 1, 2})
        bad[0][0x1F29] = 1
        with self.assertRaisesRegex(ValueError, "Changed gate"):
            complete.pickups(bad, {0, 1, 2})
        with self.assertRaisesRegex(ValueError, "recovery visit"):
            complete.pickups([sample(1, 0), sample(0, 0x18), sample(0, 0)], {0, 2})

    def test_every_action_uses_previous_flags_and_all_five_endpoints_disagree(self):
        data = receipt()
        active = {i for row in data["items"] for i in range(row["contact"]+1, row["free"])}
        flags = {i-1 for i in active}
        self.assertEqual(len(active), len(flags))
        self.assertEqual((len(active), len(active & flags), len(active ^ flags)), (37, 32, 10))
        self.assertEqual(flags-active, {349, 763, 3962, 4035, 4363})
        self.assertEqual(active-flags, {358, 768, 3971, 4044, 4368})
        self.assertFalse(set(data["held"]) & (flags | active))

    def test_public_evidence_rechecks_and_rejects_changed_inputs(self):
        data = receipt()
        self.assertEqual(complete.render(data), complete.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("origin",), ("lowBytes",), ("last",), ("checkpoints",), ("callbacks",), ("payload",),
                     ("transfers",), ("writes",), ("sites", "009C54"), ("strobeSites", "7E20B9"),
                     ("held", -1), ("idle", "008103"), ("visits",), ("hpVisits",), ("commands",),
                     ("retries",), ("dmaClocks",), ("hdmaStops",), ("doubleCommands", 0),
                     ("edges", 15, "sample", 2), ("edges", 16, "interrupt", 2), ("edges", 17, "entry"),
                     ("edges", 18, "player"), ("edges", 19, "atVector"), ("edges", 20, "status"),
                     ("edges", 21, "returnTime"), ("edges", 16, "transferBytes"), ("edges", 0, "atH0"),
                     ("items", 0, "free"), ("items", 1, "blink", 0), ("items", 2, "awards", 1),
                     ("items", 3, "restore"), ("items", 4, "hp", 1), ("terminal", "times", "008131")):
            changed = deepcopy(data)
            target = changed
            for key in path[:-1]:
                target = target[key]
            target[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                complete.verify(changed)
        with self.assertRaises(ValueError):
            complete.verify(dict(data, next=["008106", 130]))


if __name__ == "__main__":
    unittest.main()

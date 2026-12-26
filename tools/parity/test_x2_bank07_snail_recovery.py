"""X2 USA Crystal Snail shell pursuit probes."""

from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from test_x2_bank07_snail_contact import BODY, SHELL, actor_pass, arm_mine, ready


def signed(word):
    return word - 65536 if word >= 32768 else word


def _state(p):
    return dict(action=p.byte(BODY + 2), phase=p.byte(BODY + 3), hp=p.byte(BODY + 39) & 127,
                hurt=p.byte(BODY + 56), right=int(bool(p.byte(BODY + 57) & 64)),
                separated=p.byte(BODY + 58) >> 7, timer=p.byte(BODY + 51),
                x256=p.word(BODY + 5) * 256 + p.byte(BODY + 4),
                y256=p.word(BODY + 8) * 256 + p.byte(BODY + 7),
                vx=signed(p.word(BODY + 26)), up=signed(p.word(BODY + 28)), flags=p.byte(BODY + 43))


def _turn(p, t, start):
    # Observe the body AFTER the projectile pass. The shell may have just
    # launched, hit the floor or displaced the player. No call is intercepted.
    original = p.byte
    row = dict(t=t)

    def watch(addr):
        if addr == BODY + 1 and p.trace[-1] == 0x07B3D3 and "clock" not in row:
            row["clock"] = p.byte(0x09CC)
            row.update(px=p.word(0x09DD), py=p.word(0x09E0), php=p.byte(0x09FF) & 127,
                       pulse=p.byte(0x1F1E), rush=p.byte(0x1F55), shell=p.byte(SHELL),
                       sx=p.word(SHELL + 5), sy=p.word(SHELL + 8), floor=int(bool(p.byte(SHELL + 43) & 4)),
                       kick=p.byte(SHELL + 2), pvx=signed(p.word(0x09F2)))
            row.update(_state(p))
        return original(addr)

    p.byte = watch
    try:
        actor_pass(p, start + t)
    finally:
        del p.byte
    if "clock" not in row:
        raise ValueError("The body did not dispatch")
    row.update({"after_" + k: v for k, v in _state(p).items()})
    row.update(spawn=int(0x07BFBB in p.trace), remove=int(0x07BFF9 in p.trace),
               impact=int(0x07C011 in p.trace), restart=int(0x07BD0F in p.trace),
               window=int(0x07BFE4 in p.trace), landed=int(0x07C090 in p.trace),
               shell_after=p.byte(SHELL), cue=p.byte(0x09A2) if p.byte(0x09D3) else 0,
               kick_request=int(0x02DD88 in p.trace), kick_launch=int(0x02DD30 in p.trace))
    return row


def _kick(p, speed):
    p.put(0x09DD, 5559, 2)
    p.put(0x09E0, 687, 2)
    p.put(0x09E9, 0)
    p.put(0x09F2, speed & 65535, 2)


def recovery_samples(image):
    """Return two zero-based traces, differing only in the player's speed on t219.

    The default camera and foreground are from the stage-six actor fixture.
    Both inputs give the player a left-facing approach from 18 px to the
    right of the resting shell. Player physics and input generation are external.
    """
    p = ready(image)
    arm_mine(p)
    shared = [_turn(p, t, 1) for t in range(219)]
    paths = {}
    for speed in (-512, -768):
        q = deepcopy(p)
        _kick(q, speed)
        rows = shared.copy()
        for t in range(219, 280):
            if t == 220:
                q.put(0x09F2, 0, 2)
            rows.append(_turn(q, t, 1))
            if q.byte(BODY + 2) == 6:
                break
        paths[speed] = rows
    return paths


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank07SnailRecovery(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_the_kick_moves_the_shell_behind_the_runner_before_the_wall_reset(self):
        paths = recovery_samples(self.image)
        control, kicked = paths[-512], paths[-768]
        self.assertEqual(control[:219], kicked[:219])
        self.assertEqual([20, 36, 52, 68, 84], [r["t"] for r in kicked if r["cue"] == 114 and r["action"] == 18])
        self.assertEqual([100], [r["t"] for r in kicked if r["spawn"]])
        self.assertEqual([145], [r["t"] for r in kicked if r["impact"]])
        self.assertEqual((4, 0, 27, 59, 5411, 256, 1024),
                         tuple(kicked[145][k] for k in ("after_action", "after_phase", "after_hp", "after_hurt")) +
                         (kicked[145]["after_x256"] >> 8, kicked[145]["after_vx"], kicked[145]["after_up"]))
        self.assertEqual((174, 5541, 686, 1, 22), tuple(kicked[173][k] for k in ("clock", "sx", "sy", "floor", "after_action")))
        self.assertEqual((5410, 4, 1024), (kicked[191]["after_x256"] >> 8, kicked[191]["after_phase"], kicked[191]["after_vx"]))
        self.assertEqual((0, 1, 1), (control[219]["kick_request"], kicked[219]["kick_request"], kicked[220]["kick_launch"]))
        self.assertEqual((5565, 5567), (kicked[219]["px"], kicked[220]["px"]))
        self.assertEqual([221], [r["t"] for r in control if r["remove"]])
        self.assertEqual((24, 0, 0, 1, 0), tuple(control[221][k] for k in
                         ("after_action", "after_phase", "after_right", "after_separated", "shell_after")))
        self.assertEqual((0, 6), (control[222]["after_separated"], control[265]["after_action"]))
        self.assertEqual([], [r["t"] for r in kicked if r["remove"]])
        self.assertEqual([221, 258], [r["t"] for r in kicked if r["restart"]])
        self.assertEqual((1, 1, 0), tuple(kicked[221][k] for k in ("window", "landed", "floor")))
        self.assertEqual((5537, 1, 5503, 1, 1024), (kicked[222]["sx"], kicked[222]["after_right"],
                                                  kicked[239]["sx"], kicked[239]["after_right"],
                                                  kicked[239]["after_vx"]))
        self.assertEqual((5597, 681, 5), (kicked[257]["after_x256"] >> 8, kicked[257]["after_y256"] >> 8,
                                         kicked[257]["after_flags"]))
        self.assertEqual((3, 5465, 644, 0, 5, 0, 0, 22, 0, 1, 1, 1), tuple(kicked[258][k] for k in
                         ("clock", "sx", "sy", "floor", "flags", "window", "landed",
                          "after_action", "after_phase", "after_right", "after_separated", "shell_after")))
        self.assertEqual((0, 2, -1024), (kicked[259]["after_right"], kicked[259]["after_phase"],
                                         kicked[276]["after_vx"]))

    def test_odd_frame_selects_the_jump_and_collects_before_the_next_rejoin_step(self):
        p = ready(self.image)
        arm_mine(p)
        r = [_turn(p, t, 0) for t in range(309)]
        self.assertEqual((20, 5541, 1), (r[173]["after_action"], r[173]["sx"], r[173]["floor"]))
        self.assertEqual((524, 2048, 1), (r[174]["after_vx"], r[174]["after_up"], r[174]["after_right"]))
        self.assertEqual([174, 183, 251], [row["t"] for row in r if row["action"] == row["after_action"] == 20
                                         and row["after_phase"] != row["phase"]])
        self.assertEqual((4, 9, 5549, -1280), (r[251]["flags"], r[251]["cue"], r[251]["after_x256"] >> 8,
                                                r[251]["after_up"]))
        self.assertEqual([264], [row["t"] for row in r if row["remove"]])
        self.assertEqual((24, 0, 0, 1), (r[264]["after_action"], r[264]["after_phase"],
                                         r[264]["after_separated"], r[265]["after_phase"]))
        self.assertEqual((6, 1), (r[308]["after_action"], p.byte(BODY + 58)))

    def test_run_uses_both_edges_but_wall_contact_overrides_even_a_near_grounded_shell(self):
        for delta in (-17, -16, 15, 16):
            for side in (0, 1, 2):
                for floor in (0, 4):
                    p = self.probe(BODY)
                    for slot, x in ((BODY, 5500), (SHELL, 5500 + delta)):
                        p.put(slot, 0x0201, 2)
                        p.put(slot + 5, x, 2)
                    p.put(0x1F56, SHELL, 2)
                    p.put(SHELL + 43, floor)
                    p.put(BODY + 2, 0x0416, 2)
                    p.put(BODY + 43, side | 4)
                    p.put(BODY + 26, 1024, 2)
                    p.run(0x07BCFF)
                    near = -16 <= delta < 16
                    collect = not side and near and floor != 0
                    self.assertEqual(not side, 0x07BFE4 in p.trace)
                    self.assertEqual(not side and near, 0x07C090 in p.trace)
                    self.assertEqual(0 if collect else 0x0201, p.word(SHELL))
                    self.assertEqual(5500 if side or near else 5504, p.word(BODY + 5))
                    self.assertEqual(24 if collect else 22 if side or near else 0x0416, p.word(BODY + 2))

    def test_jump_projection_uses_the_low_distance_byte_with_the_sign_of_the_word(self):
        for delta in (-257, -256, -201, -1, 0, 1, 201, 255, 256):
            p = self.probe(BODY)
            p.put(BODY + 22, 46)
            p.put(BODY + 5, 5500, 2)
            p.put(0x1F56, SHELL, 2)
            p.put(SHELL + 5, 5500 + delta, 2)
            p.run(0x07BC13)
            self.assertEqual(((delta & 255) * 4 - (1024 if delta < 0 else 0), 2048, 64 if delta >= 0 else 0),
                             (signed(p.word(BODY + 26)), p.word(BODY + 28), p.byte(BODY + 57)))
        for floor in (0, 4):
            for clock in (0, 1):
                p = self.probe(BODY)
                p.put(0x1F56, SHELL, 2)
                p.put(SHELL + 43, floor)
                p.put(0x09CC, clock)
                p.run(0x07BEAA)
                self.assertEqual(22 if floor and not clock else 20, p.word(BODY + 2))

    def test_vertical_limiter_runs_after_movement_and_preserves_fractions(self):
        p = self.probe(BODY)
        p.put(BODY + 8, 640, 2)
        p.put(BODY + 28, 0xFB10, 2)
        p.put(BODY + 30, 64)
        p.run(0x07BC6E)
        self.assertEqual((645, 0x30, 0xFBD0), (p.word(BODY + 8), p.byte(BODY + 7), p.word(BODY + 28)))
        # BMI uses N after CMP, including wraparound for out-of-room controls.
        for high, result in ((0xFA, 0xFB), (0xFB, 0xFB), (0xFC, 0xFC), (0, 0), (0x7B, 0x7B), (0x7C, 0xFB)):
            p.put(BODY + 29, high)
            p.run(0x07BD8E)
            self.assertEqual(result * 256 + 0xD0, p.word(BODY + 28))

    def test_saturation_preserves_a_stale_pointer_and_recovery_does_not_validate_ownership(self):
        # Directed stress only. No unowned projectile is dispatched.
        p = self.probe(BODY)
        prior = SHELL + 5 * 64
        p.put(0x1F56, prior, 2)
        p.put(BODY + 5, 5500, 2)
        for slot in range(SHELL, 0x1518, 64):
            p.put(slot, 0x0201, 2)
            p.put(slot + 2, 0x0402, 2)
            p.put(slot + 10, 11)
        p.put(prior + 43, 4)
        p.put(prior + 5, 5501, 2)
        p.run(0x07BF9D)
        self.assertNotIn(0x07BFBB, p.trace)
        self.assertEqual((prior, 11), (p.word(0x1F56), p.byte(prior + 10)))
        p.run(0x07BEAA)
        self.assertEqual(22, p.word(BODY + 2))
        p.put(BODY + 3, 4)
        p.run(0x07BCFF)
        self.assertIn(0x07BFF9, p.trace)
        self.assertEqual((0, 0, 11, prior), (p.word(prior), p.word(prior + 2), p.byte(prior + 10), p.word(0x1F56)))


if __name__ == "__main__":
    unittest.main()

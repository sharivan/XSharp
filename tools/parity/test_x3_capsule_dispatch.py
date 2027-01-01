"""P04. Classify the X3 armor scene only with independent evidence on both sides."""
import unittest

import movie_scene_globals as globals_
from test_movie_scene_controller_x3 import compare, player


def memory(phase):
    data = bytearray(8192)
    data[0x9D9:0x9DC] = bytes([2, 0x1E, 4])
    data[0xD18:0xD1C] = bytes([1, 2, 6, 1])
    data[0xD22] = 0x4D
    data[0xA46] = 128
    if phase == "Pending":
        data[0x9DA:0x9DC] = bytes([0x14, 1])
        data[0xA7B] = 0x9E
        data[0xD1A:0xD1C] = bytes([4, 0])
    elif phase == "Opening":
        data[0xD1A:0xD1C] = bytes([4, 4])
    else:
        data[0xD58:0xD5A] = bytes([1, 2])
        data[0xD62] = 0x5C
        data[0xA54] = 1
        if phase == "Releasing":
            data[0xA7B] = 128
            data[0xA46] = data[0xA54] = 0
            data[0xD59] = 4
    return data


def managed(phase, timer=0):
    actor = player()
    actor["controllerName"] = "DASH" if phase == "Pending" else "STAND"
    actor["x3Dispatch"]["capsule"] = dict(phase=phase, timer=timer)
    return actor


def timer(data, controller):
    actor = dict(state=dict(alive=True, invincible=True, player=controller), timers=dict(invincibility=-8))
    row = dict(player=actor, other=dict(timing={}))
    return globals_.measurements("x3", data, row).get("invincibilityTimer")


class CapsuleDispatch(unittest.TestCase):
    def test_grounded_wait_stays_with_the_capsule_until_the_idle_visit(self):
        expected = (("CAPSULE_WAIT",), "CAPSULE_WAIT")
        for phase in ("Opening", "Grounded", "Releasing"):
            actor = managed("Grounded" if phase == "Opening" else phase)
            self.assertEqual(expected, compare(0x1E, 4, actor, memory(phase)))
        self.assertEqual(compare(0x14, 1, player() | {"controllerName": "DASH"}),
                         compare(0x14, 1, managed("Pending"), memory("Pending")))

    def test_missing_independent_evidence_is_not_an_agreement(self):
        data = memory("Grounded")
        self.assertEqual((("CAPSULE_WAIT",), None), compare(0x1E, 4, player(), data))
        self.assertIsNone(timer(data, player()))
        for address, value in ((0xD58, 0), (0xD62, 1), (0xD22, 1), (0xA46, 1), (0xA54, 0)):
            change = data.copy()
            change[address] = value
            self.assertIsNone(compare(0x1E, 4, managed("Grounded"), change), address)
            self.assertIsNone(timer(change, managed("Grounded")), address)
        data[0xD98:0xDD8] = data[0xD18:0xD58]
        self.assertIsNone(compare(0x1E, 4, managed("Grounded"), data))

    def test_recoil_timer_is_independent_of_the_indefinite_lock(self):
        for phase in ("Pending", "Grounded"):
            data = memory(phase)
            data[0xA43] = 11
            self.assertEqual((11, 8), timer(data, managed(phase, 8)))
            self.assertEqual((11, 0), timer(data, managed(phase)))
            self.assertIsNone(timer(data, managed(phase, None)))
        self.assertIsNone(timer(memory("Releasing"), managed("Releasing")))

    def test_reject_invalid_capsule_observations(self):
        for phase, value in (("Grounded", False), ("Air", -1), ("Invalid", 0)):
            with self.assertRaises(ValueError):
                compare(0x1E, 4, managed(phase, value), memory("Grounded"))

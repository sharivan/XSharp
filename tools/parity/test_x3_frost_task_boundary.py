"""X3 USA. Carry live Frost Shield slots across two task-return boundaries.

Pad input and the interrupt site are controlled. The observed rows are
read after dispatch, never to select which instruction or input to run.
"""
import csv
import os
from pathlib import Path
import unittest

from test_x3_frost_scan import ARM, D, arm_ready, frost_player, tick
from test_x3_task_resume import Task, asm


def shot(p, s):
    return (p.byte(s + 10), p.byte(s + 11), (p.byte(s + 17) >> 6) & 1,
            p.word(s + 5) * 256 + p.byte(s + 4), p.word(s + 8) * 256 + p.byte(s + 7),
            p.word(s + 26), p.word(s + 28), p.byte(s + 2), p.byte(s + 23) & 127,
            p.byte(s + 48), int(bool(p.byte(s + 14))), p.byte(s + 1))


def actors(p):
    return bytes(p.byte(a) for start, length in ((D, 192), (ARM, 128))
                 for a in range(start, start + length))


def ordinary(image, resident):
    p = frost_player(image, 5, 1706, 1167, 1578, 1024)
    # Initial launcher fractions and free records from frost-launches.csv.
    for address, value in ((D + 4, 213), (D + 7, 171), (D + 17, 64), (D + 0x69, 64),
                           (ARM + 4, 220), (ARM + 7, 192), (ARM + 68, 208),
                           (0x1F64, int(resident)), (0x09CC, 255)):
        p.put(address, value)
    p.put(0x7EFFC0, 0x208040, 3)
    p.put(0x7EFFC3, 0x010408, 3)
    return p


def advance_pair(p, index):
    p.d = 0
    p.put(0xA8, 0x4000 if index == 0 else 0 if index < 10 else 0x4100, 2)
    p.run(0x00E49E)
    for address in (0xA4, *range(0xE8, 0xED), 0x09D3):
        p.put(address, 0)
    p.put(0x09CB, index)
    # Include $D973. Starting at $D98B strands the first request in $1F1E,
    # so $04:A424 rejects the second shot despite the free slot.
    p.run(0x00D96E, stop=(0x00DA08,), limit=16000)
    p.put(0x1E5D, p.word(D + 5) - 128, 2)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class FrostReturn(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def resume(self, scene, pc):
        p = Task(self.image, s=0x13D, p=5, x=1)
        p._ram.update(scene._ram)
        for address, word in ((0x30, 3), (0x36, 0x13F), (0xA0, 0), (0x9CE, 0xFFFF)):
            p.put(address, word, 2)
        p.put(0xD0, 0x040402, 3)
        for address in (*range(0xA1, 0xA8), 0x9D3, 0x9D4, *range(0xE8, 0xEF)):
            p.put(address, 0)
        p.put(0x4218, scene.word(0xA8), 2)
        if pc == 0x038DF0:
            p.finish_command()
        else:
            p.run(0x998C, stop=(pc,))
        self.assertEqual(actors(scene), actors(p))
        p.interrupt(pc)
        if pc != 0x8131:
            p.run(pc, stop=(0x8103,))
            self.assertNotIn(0xE49E, p.trace)
            self.assertEqual(actors(scene), actors(p))
            self.assertEqual(scene.word(0x9CB), p.word(0x9CB))
            pc = 0x8103
            p.interrupt(pc)
        p.run(pc, stop=(0xDA08,), limit=16000)
        self.assertEqual(p.trace.count(0xE49E), 1)
        self.assertEqual(p.word(0x9CB), scene.word(0x9CB) + 0x101)
        return p

    def test_two_ordinary_shots_then_command_return(self):
        p = ordinary(self.image, True)
        states = {}
        for i in range(161):
            advance_pair(p, i)
            self.assertEqual(p.byte(0x1F1E), 14 if i in (0, 10) else 0, i)
            self.assertEqual(p.byte(D + 0x35), 1 if i < 10 else 2, i)
            for slot in range(2 if i >= 10 else 1):
                states[slot, 573 + i] = shot(p, ARM + slot * 64)
        after = self.resume(p, 0x038DF0)
        control = self.resume(p, 0x8131)
        self.assertEqual(actors(control), actors(after))
        self.assertEqual(493632, shot(after, ARM + 64)[3])
        states[1, 734] = shot(p, ARM + 64)
        states[1, 735] = shot(after, ARM + 64)

        # The first recorded window ends at 719. Camera, enemy contacts
        # and subsequent retirement are outside this two-weapon probe.
        fields = "actor variant right x y vx vy phase image disabled visible routine".split()
        counts = [0, 0]
        with (asm.ROOT / "docs/parity/x23-movies/projectiles.csv").open() as source:
            for row in csv.DictReader(source):
                if row["start"] not in ("573", "583") or int(row["frame"]) > 735:
                    continue
                slot, frame = int(row["slot"]), int(row["frame"])
                self.assertEqual(int(row["held"]), int(frame == 734))
                self.assertEqual(tuple(int(row[k]) for k in fields), states[slot, frame], (slot, frame))
                counts[slot] += 1
        self.assertEqual([147, 153], counts)

    def test_nonresident_graphics_enable_contact_on_second_upload(self):
        for resident, expected in ((True, [4, 3, 2, 1, 0]), (False, [4, 3, 0, 0, 0])):
            p = ordinary(self.image, resident)
            for i, gate in enumerate(expected):
                advance_pair(p, i)
                self.assertEqual(p.byte(ARM + 48), gate, (resident, i))

    def test_charged_shield_survives_yield_and_ticks_once_after_reposting(self):
        p = arm_ready(self.image)
        for i in range(45, 150):
            tick(p, i)
        self.assertEqual(p.word(ARM + 58), 254)
        after = self.resume(p, 0x817F)
        control = self.resume(p, 0x8131)
        self.assertEqual(actors(control), actors(after))
        self.assertEqual(after.word(ARM + 58), 253)

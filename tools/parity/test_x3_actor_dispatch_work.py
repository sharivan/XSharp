"""X3 USA player transfer request, shield steering and effect parity branches."""
from itertools import product
import os
import unittest

from native_probe import Probe
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x3_task_resume import asm


def work(p, start, stop, hooks=None):
    p.trace = PlayerTrace(p)
    p.run(start, stop=(stop,), hooks=hooks, limit=50)
    return sum(cost(*op, after) for op, after in zip(p.trace.operations, p.trace[1:] + [p.pc]))


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3ActorDispatchWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_pose_caller_includes_the_jsl_but_excludes_the_upload(self):
        for table, pose, requested, clocks in (
            (0x20, 0x25, False, 174), (0x20, 0xA5, False, 174),
            (0x21, 0xA5, True, 144), (0x20, 0xA7, True, 230),
        ):
            p = Probe(self.image, d=0x09D8, db=6)
            p.put(p.d + 0x31, table)
            p.put(p.d + 0xB3, 0x20)
            p.put(p.d + 0x17, pose)
            p.put(p.d + 0xA4, 0x25)
            calls = []
            # test_x3_actor_display_work runs the body independently.
            actual = work(p, 0x048090, 0x0480A2, {0x04BCA2: lambda cpu: calls.append(cpu.d)})
            self.assertEqual(([p.d] if requested else [], clocks), (calls, actual))

    def test_steering_reloads_on_equality_only_and_gives_up_priority(self):
        for page, timer, pad in product((0xD00, 0xD18), (6, 7, 8, 255), (0, 4, 8, 12)):
            p = Probe(self.image, d=page, db=6)
            p.put(page + 0x3A, timer)
            p.put(page + 0x1C, 0x7F43, 2)
            p.put(0x0A0F, pad)
            clocks = work(p, 0x01A7BF, 0x01A7DE)
            if timer == 7:
                expected = {0: (284, 0x43), 4: (282, 0x7E43), 8: (272, 0x8043), 12: (272, 0x8043)}
                count, speed = expected[pad]
                after = count - (0 if page & 255 else 24), 0, speed
            else:
                after = 164 if page & 255 else 146, (timer+1) & 255, 0x43
            self.assertEqual(after, (clocks, p.byte(page + 0x3A), p.word(page + 0x1C)))

    def test_alternating_slots_charge_the_final_jump_or_return(self):
        for page, slot, counter in product((0x1818, 0x1900), (0, 32), (0, 1, 254, 255)):
            p = Probe(self.image, d=page, db=6)
            p.put(page + 0x0B, slot)
            p.put(page + 0x10, counter)
            clocks = work(p, 0x02FDE1, 0x02D636)
            pair = (160, 156) if slot else (162, 144)
            self.assertEqual(pair[counter & 1] - (0 if page & 255 else 12), clocks)
            self.assertEqual(0x02D636 if (counter & 1) != bool(slot) else 0x02FDF2, p.pc)


if __name__ == "__main__":
    unittest.main()

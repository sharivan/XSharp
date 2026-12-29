"""Offline controls for the X3 pause task's CPU and HDMA inputs."""
from types import SimpleNamespace
import unittest

from x3_pause_work import PauseTrace, bus_steps, channel_seven, dma_edge


class PauseWorkTests(unittest.TestCase):
    def test_zero_displacement_branch_still_depends_on_the_preceding_flags(self):
        for opcode, op, zero, expected in ((0xF0, "BEQ", 0, 16), (0xF0, "BEQ", 2, 22),
                                           (0xD0, "BNE", 0, 22), (0xD0, "BNE", 2, 16)):
            item = SimpleNamespace(mnemonic=op, raw=bytes([opcode, 0]))
            cpu = SimpleNamespace(p=0x30 | zero, d=0, executed={(0x7E25D9, 0x30): item}, pc=0x7E25DB)
            trace = PauseTrace(cpu)
            trace.append(0x7E25D9)
            cpu.p ^= 2
            self.assertEqual([(item, expected)], list(trace.work()))
            self.assertEqual((8, 8, 6) if expected == 22 else (8, 8), bus_steps(item, expected))
            trace.clear()
            self.assertFalse(trace.branch)

    def test_only_the_latched_direct_channel_seven_table_is_supported(self):
        ports = {0x420C: 128, 0x4370: 1, 0x4371: 38, 0x4372: 2, 0x4373: 9, 0x4374: 0}
        self.assertEqual(128, channel_seven(ports))
        for key in ports:
            with self.assertRaises(ValueError):
                channel_seven({**ports, key: ports[key] ^ 1})
            if key != 0x420C:
                with self.assertRaises(ValueError):
                    channel_seven({k: v for k, v in ports.items() if k != key})
        self.assertEqual(0, channel_seven({**ports, 0x420C: 0, 0x4370: 255}))
        self.assertEqual(0, channel_seven({}))

    def test_dma_halts_at_the_first_operand_of_the_following_store(self):
        for opcode in (0x9C, 0x64):
            self.assertEqual((108, 8), dma_edge(100, opcode))
        with self.assertRaises(ValueError):
            dma_edge(100, 0x8A)

    def test_absolute_jsr_fetches_both_operands_before_the_idle_cycle(self):
        call = SimpleNamespace(raw=bytes((0x20, 0x12, 0xDD)))
        expected = (8, 8, 8, 6, 8, 8)
        steps = bus_steps(call, 46)
        self.assertEqual(expected, steps)
        # The two layouts have equal CPU work. After a request at +16,
        # the following halt sees different clocks and different bus widths.
        early = (8, 8, 6, 8, 8, 8)
        self.assertEqual(sum(steps), sum(early))
        self.assertEqual((24, 6), (sum(steps[:3]), steps[3]))
        self.assertEqual((22, 8), (sum(early[:3]), early[3]))
        self.assertEqual((-44,), bus_steps(call, 44))
        self.assertEqual((-62,), bus_steps(SimpleNamespace(raw=bytes((0xFC, 0, 0))), 62))
        self.assertEqual((8, 8, 8, 8, 6, 8, 8, 8), bus_steps(SimpleNamespace(raw=bytes((0x22, 0, 0, 0))), 62))

    def test_unreviewed_bus_sequence_stays_indivisible(self):
        self.assertEqual((-30,), bus_steps(SimpleNamespace(raw=b"\x82"), 30))
        self.assertEqual((8, 8, 8, 8, 8, 6, 6), bus_steps(SimpleNamespace(raw=b"\x54"), 52))


if __name__ == "__main__":
    unittest.main()

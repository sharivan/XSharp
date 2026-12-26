"""First X3 stage-00 DMA request with and without a Start diversion.

Run from the native widths after XCE. Slot zero gets a grant on every
scheduler scan. Auxiliary contexts run serially with the same WRAM, real
stack switches and only their own slot visible before the worker scan.
The only NMI section executed is the $0500 queue service. The two command
interfaces to the sound system are hooks. CX4 register readback is a
fixture. No console timing, media output or power-on pattern is assumed.
"""
from collections import deque
from copy import copy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, I, Probe


FIRST, END = 0x7F7DA0, 0x7F7E00
LENGTHS = {0x0F: 2560, 0x24: 1152, 0x83: 736, 0x01: 9728, 0x13: 9728, 0x14: 2048, 0x1B: 32160}


class Count:
    """Keep the hard instruction bound without retaining millions of entries."""

    def clear(self):
        self.last = self.total = 0

    def append(self, pc):
        self.last = pc
        self.total += 1

    def __len__(self):
        return self.total


class Retired:
    """Stop after this slot's STZ, allowing nested slot $60 to retire first."""

    def __init__(self, task):
        self.task = task

    def __contains__(self, pc):
        return (pc == 0x811B and self.task.x == self.task.isolated and
                not self.task.byte(0x30 + self.task.x))


class Startup(Probe):
    def __init__(self, image, start):
        super().__init__(image, db=0, p=C | I)
        self.isolated = None
        self.start = start
        self.trace = Count()
        self.writes = deque(maxlen=32)
        self.jobs = []
        self.direct = []
        self.dma = []
        self.commands = []
        self.requests = []
        self.tasks = []
        self.buttons = []
        self.clears = 0
        self.final_cursor = []
        self.put(0x4210, 0)
        self.put(0x7F5E, 0)
        for a in range(0x6000, 0x6C00):
            self.put(a, 0)
        for a in range(FIRST, END):
            self.put(a, a ^ (0xFF if start else 0x5A))
        self.initial = self.tail()
        self.nmi = Probe(image, db=0, s=0x02FF)
        self.nmi._ram = self._ram

    def tail(self):
        return bytes(self.byte(a) for a in range(FIRST, END))

    def auxiliary(self, slot):
        # A Probe call checks each RTS/RTL against a single call stack. Let
        # the foreground task wait for these separately verified stacks.
        worker = copy(self)
        worker.isolated = slot
        worker.trace = Count()
        worker.writes = deque(maxlen=32)
        worker.executed, worker.branch_results, worker.ram_code = {}, {}, {}
        entry = self.word(slot + 0x32)
        if (slot, entry) not in ((16, 0xB1FC), (64, 0x8675), (64, 0x8687)):
            raise ValueError("Unexpected auxiliary task")
        self.tasks.append(entry)
        worker.run(0x813C, stop=Retired(worker), limit=150000)
        if (worker.pc, worker.s, worker.db, worker.d, worker.m, worker.ix, worker.x) != (
                0x811B, self.word(slot + 0x36), 6, 0, 8, 8, slot):
            raise ValueError("Unexpected retirement state")

    def drain(self):
        n = self.byte(0xA4)
        if not n:
            return
        q = self.nmi
        q.run(0x7E2239, stop=(0x7E227F,), limit=4000)
        regs = {}
        count = 0
        for addr, value in q.writes:
            if addr == 0x2180 or FIRST <= addr < END:
                raise ValueError("Unexpected NMI store")
            regs[addr] = value
            if addr == 0x420B:
                if (value, regs[0x4300], regs[0x4301]) != (1, 1, 24):
                    raise ValueError("Expected channel zero to VMDATA")
                source = regs[0x4302] | regs[0x4303] << 8 | regs[0x4304] << 16
                length = regs[0x4305] | regs[0x4306] << 8
                target = regs[0x2116] | regs[0x2117] << 8
                if not length:
                    raise ValueError("Unexpected full bank request")
                self.dma.append((source, length, target))
                count += 1
        if q.pc != 0x7E227F or n != count * 8 or self.byte(0xA4) or self.tail() != self.initial:
            raise ValueError("Incomplete transfer queue or changed staging tail")

    def byte(self, addr):
        # Probe advances pc before reading. The operand at 810D checks a
        # regular slot. The separately scanned last slot remains unmasked.
        if self.pc == 0x810F and addr == 0x30 + self.x:
            if self.isolated is not None and self.x != self.isolated:
                return 0
            if self.isolated is None and self.x in (16, 64) and super().byte(addr) == 1:
                self.auxiliary(self.x)
        if addr == 0xAD and self.pc in (0x88C6, 0x8F6F) and self.start:
            self.buttons.append(self.trace.last)
            return 16
        if addr & 0xFFFF == 0x09CE and self.pc == 0x8106:
            self.drain()
            return 1
        return super().byte(addr)

    def _write(self, addr, value, bits):
        # Only these fixtures are readable after writes. The register and RAM
        # tests run on the CPU. Assume the two diagnostic replies are good.
        if addr >> 16 not in (0x7E, 0x7F):
            reg = addr & 65535
            if 0x6000 <= reg < 0x6C00 or 0x7F40 <= reg <= 0x7FAF:
                self.put(addr, value, bits // 8)
            if reg == 0x7F4F and self.byte(0x7F4D) == 14:
                self.commands.append(value & 255)
                if value & 255 == 0x5C:
                    for i in range(48):
                        self.put(0x6000 + i, self.byte(0x06A66F + i))
                if value & 255 == 0x89:
                    self.put(0x7F80, 0x054336, 3)
            if reg <= 0x2180 < reg + bits // 8:
                raise ValueError("Unexpected WMDATA store")
            if reg <= 0x420B < reg + bits // 8 and value >> (8 * (0x420B - reg)) & 255:
                raise ValueError("Unexpected DMA outside the queue service")
        if self.trace.last == 0x00B481:
            self.direct.append((self.y, value))
        if self.trace.last == 0x0081A6 and addr & 65535 == 0x92:
            if value != 0xB730 or self.word(0xF9) != 0:
                raise ValueError("Unexpected last-slot worker or staging base")
            self.jobs.append([self.byte(0x98), 0])
        if 0x7F0000 <= addr < 0x7F8000:
            if (self.trace.last not in (0x00B7AC, 0x00B7EB) or bits != 8 or
                    addr != 0x7F0000 + self.jobs[-1][1] or addr >= FIRST):
                raise ValueError("Unexpected write to the staging region")
            self.jobs[-1][1] += 1
        if addr == 0xF9 and self.jobs and self.jobs[-1][0] == 0x1B:
            self.final_cursor.append((self.trace.last, value))
        if self.trace.last == 0x0090F6:
            if addr != 0x7EA5FE - 2 * self.clears or bits != 16 or value:
                raise ValueError("Unexpected clear boundary")
            self.clears += 1
        super()._write(addr, value, bits)

    def skip_command(self, p):
        self.requests.append(p.trace.last)

    def first_request(self):
        self.run(0x008003, stop=(0x009ACD, 0x00A2AA), limit=2400000,
                 hooks={0x0083D5: self.skip_command, 0x0084CA: self.skip_command})
        self.drain()


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3BootTailTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def check_startup(self, start, resources):
        p = Startup(self.image, start)
        p.first_request()
        self.assertEqual((p.pc, p.m, p.ix, p.db, p.d), (0x9ACD if start else 0xA2AA, 8, 8, 6, 0))
        self.assertEqual((p.byte(0x1FAE), p.byte(0x1FB5)), (0, 0 if start else 5))
        self.assertEqual(p.buttons, [0x88C4, 0x8F6D] if start else [])
        self.assertEqual(p.requests, [0x823F, 0x8250, 0x8257, 0x831F])
        self.assertEqual(p.commands, [0x5C, 0x89])
        self.assertEqual(p.tasks, [0xB1FC, 0x8675, 0x8687] if start else [])
        if not start:
            self.assertEqual(p.direct, [(32, 0xF505), (44, 0xF523), (32, 0xF505), (32, 0xF505),
                                        (102, 0xF5D1), (4, 0xF4B1)])
        self.assertEqual(p.jobs, [[resource, LENGTHS[resource]] for resource in resources])
        self.assertEqual(len(p.dma), 64 if start else 6)
        self.assertEqual(p.dma[-1], (0x7F0000, 0x7E00, 0x1100))
        self.assertFalse(any(a < END and a + n > FIRST for a, n, _ in p.dma[:-1]))
        self.assertEqual(p.final_cursor, [(0xB812, 0x7DA0), (0xB4B2, 0)])
        self.assertEqual((p.word(0xF9), p.tail()), (0, p.initial))
        self.assertEqual(len(p.initial), 96)
        self.assertEqual(len(set(p.initial)), 96)
        self.assertEqual(p.clears, 16128 if start else 0)
        reached = {i.bus for i in p.executed.values()}
        self.assertIn(0x9ACA if start else 0xA295, reached)
        self.assertNotIn(0xA295 if start else 0x9ACA, reached)
        self.assertNotIn(0xB448, reached)
        self.assertNotIn(0x078367, reached)
        self.assertNotIn(0x00D90A, reached)
        self.assertNotIn(0x05F86E, reached)
        self.assertIn(0x05F887, reached)
        self.assertIn(0x05F89B, reached)

    def test_first_request_without_input_is_checkpoint_five(self):
        self.check_startup(False, [0x0F, 0x24, 0x0F, 0x0F, 0x83, 0x1B])

    def test_start_diversion_reaches_the_stage_entry_request(self):
        self.check_startup(True, [0x0F, 0x24, 0x0F, 0x01, 0x13, 0x14, 0x0F, 0x13, 0x0F, 0x1B])


    def test_palette_pause_grants_and_the_saved_y_when_interrupted(self):
        # Run this phase separately with immediate yield returns. $00:83BD
        # reads $A8 and $A9 after each granted delay. Use a held high bit.
        for when, steps, grants, saved in ((0, 6, 190, None), (1, 0, 3, None),
                                         (31, 0, 93, None), (32, 1, 126, 5),
                                         (33, 1, 126, 5), (36, 4, 134, 2), (38, 6, 140, 0)):
            p = Probe(self.image, db=6, s=0x013F)
            for i in range(256):
                p.put(0x300 + i, i)
            values = []

            def grant(q):
                values.append(q.a & 255 if q.trace[-1] in (0x8344, 0x8352, 0x8374, 0x8382) else 1)
                if when == len(values):
                    q.put(0xA8, 0x10)

            p.run(0x00832C, stop=(0x00885C,), hooks={0x00816E: grant, 0x008162: grant}, limit=6000)
            self.assertEqual((p.pc, p.db, p.d, p.m, p.ix), (0x00885C, 6, 0, 8, 8))
            self.assertEqual((sum(values), p.trace.count(0x008357)), (grants, steps))
            self.assertEqual((p.byte(0x1FAE), p.byte(0xB4), p.byte(0xCA), p.byte(0x09D3)),
                             (0, 128, 0, 2 if when else 0))
            self.assertEqual(p.s, 0x013F if saved is None else 0x013E)
            if saved is not None:
                self.assertEqual(p.byte(0x013F), saved)
            if steps:
                self.assertEqual(p.byte(0xA1), 32)
                source = (128, 160, 192, 160, 128, 96)[steps - 1]
                self.assertEqual([p.byte(0x0340 + i) for i in range(32)], list(range(source, source + 32)))
            if not when:
                self.assertEqual(values, [2] * 31 + [28, 5, 2, 4, 2, 5, 1, 50] + [1] * 31)


    def test_header_mirror_is_replaced_before_defaults_or_binding_validation(self):
        header = asm.read(self.image, 0x00FFC0, 32)
        for bad, union, setting, stop in ((None, 0, 0xF7, 0x82B4), (None, 0x11, 0xF8, 0x82B4),
                                          (0, 0, 0xF7, 0x82FA), (31, 0, 0xF7, 0x82FA),
                                          (None, 0x10, 0xF7, 0x82FA), (None, 0, 0xF6, 0x82FA)):
            p = Probe(self.image, db=6)
            for i, value in enumerate(header):
                p.put(0x7EFFA0 + i, value ^ int(i == bad))
            p.put(0x7EFFC8, union)
            p.put(0x7EFFCA, setting)
            p.run(0x8281, stop=(0x82B4, 0x82FA))
            self.assertEqual((p.pc, p.y, p.x), (stop, 255 if bad is None else 0, 255))
            self.assertEqual(p.writes, [(0x7EFFA0 + i, header[i]) for i in reversed(range(32))])

    def test_diagnostic_selection_and_error_folding_without_peripheral_execution(self):
        for option in (0, 128):
            p = Probe(self.image, db=6)
            p.put(0xAF, option)
            for i in range(9):
                p.put(0x1F53 + i, 255)
            p.run(0x05F84E)
            self.assertEqual((p.byte(0xD0), p.byte(0xDA)), (2, 1) if option else (4, 0))
            self.assertEqual([p.byte(0x1F53 + i) for i in range(9)], [0] * 9)
            p.run(0x05F89B)
            self.assertEqual(p.byte(0xD6), 255 if option else 1)
        for i in range(9):
            p = Probe(self.image, db=6)
            p.put(0x1F53 + i, 1)
            p.run(0x05F89B)
            self.assertEqual((p.byte(0xD6), p.x), (255 if i < 8 else 1, 255))

        # A fixed zero device response passes the first pattern, then fails
        # the $11 check. Stop at the join before the result display.
        p = Probe(self.image, db=6)
        p.put(0x7F80, 0, 3)
        p.run(0x05F8F4, stop=(0x05F92E,))
        self.assertEqual((p.byte(0x1F54), p.x, p.y), (1, 0, 15))
        self.assertEqual([v for a, v in p.writes if a == 0x067F80], [0, 17])

        # The isolated register check skips the leading triplet. Its $7F52
        # comparison is separate. Break one data byte and that control.
        p = Probe(self.image, db=6)
        for i in range(3, 30, 3):
            p.put(p.word(0x06A64F + i), p.byte(0x06A651 + i))
        p.put(0x7F52, 1)
        p.put(0x7F6E, 0)
        p.run(0x05F8B7, stop=(0x05F8E6,))
        self.assertEqual((p.byte(0x1F53), p.x, p.y, p.m, p.ix), (2, 65535, 30, 8, 16))


if __name__ == "__main__":
    unittest.main()

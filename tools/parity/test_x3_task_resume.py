"""X3 USA task zero and display handoff with synthetic CPU contexts.

The optional probe executes only the reviewed code. The test specifies the
interrupt site and port responses. No device, media, capture or elapsed
instruction timestamps are inputs. Costs below exclude refresh and DMA work.
"""
import os
import unittest

import annotated_routines as asm
from native_probe import I, M, X, Z, Probe


class IndexedReads(list):
    """Collect absolute indexed page crossings with the live pre-instruction registers."""

    def __init__(self, cpu):
        super().__init__()
        self.cpu = cpu
        self.crossings = set()

    def clear(self):
        super().clear()
        self.crossings.clear()

    def append(self, pc):
        p = self.cpu
        item = p.executed[pc, p.p & (M | X)]
        _, mode = asm.OPCODES[item.raw[0]]
        if mode in ("wx", "wy") and item.raw[1] + (p.x if mode == "wx" else p.y) > 255:
            self.crossings.add(len(self))
        super().append(pc)


class Task(Probe):
    """Keep the caller's real return stack while interrupting a bounded run."""

    def __init__(self, image, **registers):
        super().__init__(image, db=6, **registers)
        self.calls = []
        self.trace = IndexedReads(self)
        for source, destination, length in ((0x088000, 0x7E2000, 0x622), (0x00D7B5, 0x7E26E5, 16)):
            for index, value in enumerate(asm.read(image, source, length)):
                self.put(destination + index, value)
        for port in (0x4210, 0x4212, 0x4218, 0x4219, 0x421A, 0x421B, 0x7F5E):
            self.put(port, 0)
        self.put(0xC3, 0xB1)
        self.put(0x30, 3)
        self.put(0x36, 0x13F, 2)
        self.put(0x9FF, 0x90)
        self.put(0x9CB, 0xFF)
        self.put(0x9CF, 0xFF)

    def _call_stack(self):
        return self.calls

    def finish_command(self):
        self.s = 0x131
        self.calls = [('RTS', 0x13B), ('RTS', 0x139), ('RTL', 0x136), ('RTL', 0x131)]
        for i, b in enumerate(bytes.fromhex("EF8D0324345CDD005C9C8B99")):
            self.put(0x132 + i, b)
        self.run(0x7E26E5, stop=(0x038DF0,))

    def interrupt(self, pc):
        # Synthetic native-mode stacking and RTI bracket the original handler.
        self._push(pc, 24)
        self._push(self.p, 8)
        self.p |= I
        self.run(0x7E2000, stop=(0x7E2042,))
        self._status(self._pull(8))
        assert pc == self._pull(24)


def cost(item, taken, crossed=False):
    """Bus counts for this slow-bank path, aligned D and explicit indexed page carry."""
    op, mode = asm.OPCODES[item.raw[0]]
    m, x = item.m // 8, item.x // 8
    width = x if op in ('LDX', 'LDY', 'CPX', 'CPY', 'STX', 'STY') else m
    pushes = {'PHB': 1, 'PHD': 2, 'PHP': 1, 'PHA': m, 'PHX': x, 'PHY': x}
    pulls = {'PLB': 1, 'PLD': 2, 'PLP': 1, 'PLA': m, 'PLX': x, 'PLY': x}
    if op in pushes:
        return 14 + 8 * pushes[op]
    if op in pulls:
        return 20 + 8 * pulls[op]
    fixed = {'RTS': 42, 'RTL': 44, 'JSR': 46, 'JSL': 62, 'BRL': 30, 'JMP': 46 if mode == 'J' else 24,
             'REP': 22, 'SEP': 22, 'XBA': 20}
    if op in fixed:
        return fixed[op]
    if mode == 'r':
        return 22 if op == 'BRA' or taken else 16
    if mode in ('m', 'x'):
        return 8 * (1 + width)
    if mode in ('i', 'a'):
        return 14
    if mode not in ('d', 'w', 'dx', 'dy', 'wx', 'wy', 'l', 'lx', 's', 'di', 'iy', 'ily'):
        raise ValueError((mode, op))
    modify = op in ('ASL', 'LSR', 'DEC', 'INC', 'TRB', 'TSB', 'ROR', 'ROL')
    indexed = mode in ('dx', 'dy', 's') or mode in ('wx', 'wy', 'iy') and (x == 2 or op.startswith('ST') or modify or crossed)
    operand = int.from_bytes(item.raw[1:], 'little')
    data = 6 if 0x2000 <= operand < 0x6000 else 8
    pointer = 16 if mode in ('di', 'iy') else 24 if mode == 'ily' else 0
    return len(item.raw) * 8 + pointer + 6 * indexed + data * width + (6 + data * width if modify else 0)


def work(p):
    instructions = {}
    for (pc, _), item in p.executed.items():
        # SEP has the same cost on later queue and row segments even
        # though the accumulator or index widths at entry differ.
        if pc in instructions and pc not in (0x7E2465, 0x00BA6E):
            raise AssertionError(f"Widths changed at {pc:06X}")
        instructions[pc] = item
    clocks, dma = 0, []
    crossings = getattr(p.trace, "crossings", ())
    for index, (pc, following) in enumerate(zip(p.trace, p.trace[1:] + [p.pc])):
        item = instructions[pc]
        # BEQ with displacement zero at $25D9 still has a taken-branch cycle.
        taken = p.branch_results.get(pc) == 2 or pc + len(item.raw) != following
        clocks += cost(item, taken, index in crossings)
        if item.mnemonic == "STA" and int.from_bytes(item.raw[1:], "little") == 0x420B:
            dma.append(clocks + 8)  # Next opcode fetch precedes the halt.
    return clocks, dma


def requests(p):
    counts = []
    length = 0
    for address, byte in p.writes:
        if address == 0x64305:
            length = byte
        elif address == 0x64306:
            length |= byte << 8
        elif address == 0x6420B:
            counts.append(length)
    return counts


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class TaskReturnTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_successful_command_zero_poll_and_restored_stack(self):
        p = Task(self.image, s=0x131, p=5, x=1)
        p.put(0x9CE, 255)
        p.finish_command()
        self.assertEqual((186, []), work(p))
        self.assertEqual([(0x64200, 0xB1)], p.writes)
        self.assertEqual((0x134, 0xB1, 1, 0, 0xB5), (p.s, p.a, p.x, p.y, p.p))
        p.interrupt(0x038DF0)
        self.assertEqual((2380, []), work(p))
        self.assertEqual((0x038DF0, 0xB5), (p.word(0x132) + (p.byte(0x134) << 16), p.byte(0x131)))
        p.run(0x038DF0, stop=(0x998C,))
        self.assertEqual((860, []), work(p))
        self.assertEqual((0x13D, 0x038DF3), (p.s, p.word(0x132) + (p.byte(0x134) << 16)))
        p.run(0x998C, stop=(0x8103,))
        self.assertEqual((1812, []), work(p))
        self.assertEqual((0, 0xFF, 0), (p.byte(0x9CE), p.byte(0x9CB), p.byte(0x9CF)))

    def test_acknowledgement_repolls_a_stale_load_and_keeps_both_input_histories(self):
        for pc in (0x8162, 0x817F, 0x812E, 0x8131, 0x8133, 0x8106):
            with self.subTest(pc=hex(pc)):
                p = Task(self.image, s=0x13D, p=5, x=0x5A, y=0x9C)
                p.put(0x9CE, 255)
                for address, value in ((0xA8, 0x4100), (0xAE, 0x1000), (0x4218, 0x4180), (0x421A, 0x3000),
                                       (0x9D9, 2), (0x9DC, 0xE730), (0x9F2, 376), (0x9E3, 0x0408),
                                       (0xB5, 0x0177), (0x10DA, 0x0402)):
                    p.put(address, value, 2)
                p.run(0x998C, stop=(pc,))
                self.assertEqual({0x8162: 46, 0x817F: 316, 0x812E: 1596, 0x8131: 1628,
                                  0x8133: 1658, 0x8106: 1844}[pc], work(p)[0])
                saved = p.a, p.x, p.y, p.p, p.s
                p.interrupt(pc)
                self.assertEqual(saved, (p.a, p.x, p.y, p.p, p.s))
                self.assertEqual((255, 0, 0x80, 0x2000), tuple(p.word(a) for a in (0x9CE, 0x9CF, 0xAC, 0xB2)))
                held = pc in (0x8162, 0x817F, 0x812E)
                self.assertEqual([] if held else [544], requests(p))
                if held:
                    p.run(pc, stop=(0x8103,))
                    self.assertEqual((0, 255, 0x0102, 0x138, 0x998E, 0x2FF),
                                     (p.byte(0x9CE), p.byte(0x9CB), p.word(0x30), p.word(0x34), p.word(0x13C), p.s))
                    pc = 0x8103
                    p.interrupt(pc)
                    self.assertEqual([544], requests(p))
                    self.assertEqual((0, 0), (p.word(0xAC), p.word(0xB2)))
                elif pc == 0x8106:
                    self.assertTrue(p.p & Z)
                p.run(pc, stop=(0x9987,))
                self.assertEqual(1, p.trace.count(0x8103))
                self.assertEqual(2 if pc == 0x8106 else 1, p.trace.count(0x8106))
                if held:
                    self.assertEqual((562, []), work(p))
                self.assertEqual((3, 0, 255, int(held)), (p.word(0x30), p.byte(0x9CB), p.byte(0x9CE), p.byte(0x9CF)))
                self.assertEqual((0x5A, 0x9C, 0x35, 0x13D), (p.x, p.y, p.p, p.s))
                self.assertEqual((2, 0xE730, 376, 0x0408, 0x0177, 0x0402),
                                 tuple(p.word(a) for a in (0x9D9, 0x9DC, 0x9F2, 0x9E3, 0xB5, 0x10DA)))

    def test_normal_handler_takes_independent_upload_queues(self):
        for edits, cycles, edges, counts in (
            ({}, 7392, [1436], [544]),
            ({0x9D1: 2}, 7306, [1350], [544]),
            ({0x1F6B: 1}, 7426, [1470], [544]),
            ({0xA1: 1, 0xA2: 1}, 7676, [1436, 1748], [544, 512]),
            ({0xA2: 1}, 7668, [1436, 1810], [544, 96]),
            ({0x1F75: 1}, 7648, [1436], [544]),
            ({0x1F66: 1}, 7386, [1436], [544]),
            ({0x1F67: 1}, 7888, [1436, 6112], [544, 2304]),
            ({0xA3: 63}, 8902, [1436, 5526, 5722, 5918, 6138, 6358, 6578],
             [544, 4096, 4096, 4096, 1024, 768, 768]),
            ({0xA4: 16, 0x503: 8, 0x50B: 10, 0xA5: 18, 0x603: 4, 0x60B: 6,
              0xA6: 136, 0x7EF003: 64, 0x7EF047: 64}, 11776,
             [1436, 5822, 6370, 7174, 7788, 8796, 9608], [544, 8, 10, 4, 6, 64, 64]),
        ):
            with self.subTest(edits=edits):
                p = Task(self.image, s=0x138)
                for address, value in edits.items():
                    p.put(address, value)
                p.interrupt(0x8131)
                self.assertEqual((cycles, edges), work(p))
                self.assertEqual(counts, requests(p))
                self.assertEqual((0,) * 6, tuple(p.byte(a) for a in (0xA1, 0xA2, 0xA3, 0xA4, 0xA5, 0xA6)))

    def test_every_inline_payload_advances_x_past_the_page_end(self):
        for count, length, total in ((1, 2, 8140), (1, 64, 8140), (2, 2, 8754), (8, 2, 12438)):
            with self.subTest(rows=count, length=length):
                p = Task(self.image, s=0x138)
                p.put(0xA5, count * (4 + length))
                for i in range(count):
                    p.put(0x603 + i * (4 + length), length)
                p.interrupt(0x8131)
                sites = [p.trace[i] for i in sorted(p.trace.crossings)]
                self.assertEqual([0x7E22C0] * count, sites)
                self.assertEqual((total, [1436] + [5926 + 614 * i for i in range(count)]), work(p))
                self.assertEqual([544] + [length] * count, requests(p))

    def test_status_and_pad_branches_without_device_playback(self):
        for edits, delta in (({0x9D3: 2, 0x2142: 1}, 86), ({0x9D3: 2, 0x2142: 0}, 386),
                             ({0x9D3: 2, 0x2142: 0, 0x9A2: 0xF0}, 478),
                             ({0x9D3: 2, 0x2142: 0, 0x9A2: 0xFE}, 510),
                             ({0x1F63: 1}, -296), ({0x4218: 1, 0x421A: 1}, 36)):
            with self.subTest(edits=edits):
                p = Task(self.image, s=0x138)
                for address, value in edits.items():
                    p.put(address, value)
                p.interrupt(0x8131)
                self.assertEqual((7392 + delta, [1436]), work(p))

    def test_camera_strip_work_and_payloads_are_independent_of_the_cursor(self):
        for x, y, previous_x, previous_y, cycles, sizes in (
            (0, 0, 0, 0, 1654, []),
            (0, 0, 8, 0, 29526, [64, 64]),
            (8, 0, 0, 0, 29570, [64, 64]),
            (8, 16, 0, 16, 30640, [64, 64]),
            (0, 8, 0, 0, 35508, [64, 64, 8, 8]),
            (0, 0, 0, 8, 35464, [64, 64, 8, 8]),
            (224, 0, 224, 8, 35542, [8, 8, 64, 64]),
            (240, 0, 240, 8, 37614, [4, 4, 64, 64, 4, 4]),
            (255, 255, 0, 0, 66644, [64, 64, 4, 4, 64, 64, 4, 4]),
        ):
            for camera, entry, directory in ((0x1E58, 0xB87B, 0x9C5), (0x1E98, 0xB889, 0x9C8)):
                with self.subTest(x=x, y=y, camera=hex(camera)):
                    p = Probe(self.image, db=6, m=16, d=camera)
                    p.put(directory, 0x188000, 3)
                    for i, value in ((5, x), (8, y), (34, previous_x), (36, previous_y)):
                        p.put(camera + i, value, 2)
                    p.run(entry, limit=2500)
                    self.assertEqual((cycles - (22 if entry == 0xB889 else 0), []), work(p))
                    cursor = 0
                    for size in sizes:
                        self.assertEqual(size, p.byte(0x7EF003 + cursor))
                        cursor += size + 4
                    self.assertEqual(cursor, p.word(0xA6))


if __name__ == "__main__":
    unittest.main()

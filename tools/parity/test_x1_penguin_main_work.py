"""Static X1 Rev 1 path costs and independent low-WRAM checks for the main task."""
import gzip
import hashlib
import json
import os
from pathlib import Path
import unittest

import annotated_routines as asm
import audit_x1_arrival_decode as decode


ROM = os.getenv('XSHARP_TEST_ROM_X1_REV1')
CAPTURES = os.getenv('XSHARP_TEST_X1_CAPTURES')


def instruction_cost(item, taken, unaligned):
    """Nominal master clocks for the addressing modes in the reviewed paths."""
    op, mode = asm.OPCODES[item.raw[0]]
    m, x = item.m // 8, item.x // 8
    width = x if op in ('LDX', 'LDY', 'CPX', 'CPY', 'STX', 'STY') else m
    # FastROM and internal cycles are six clocks. Stack and low WRAM
    # accesses add two. Count data bytes independently of opcode bytes.
    pushes = {'PHB': 1, 'PHD': 2, 'PEA': 2, 'PHP': 1, 'PHA': m, 'PHX': x, 'PHY': x}
    pulls = {'PLB': 1, 'PLD': 2, 'PLP': 1, 'PLA': m, 'PLX': x, 'PLY': x}
    if op in pushes:
        return 6 * (2 + (op == 'PEA')) + 8 * pushes[op]
    if op in pulls:
        return 18 + 8 * pulls[op]
    fixed = {'RTS': 40, 'RTL': 42, 'JSR': 52 if mode == 'J' else 40, 'JSL': 54,
             'JML': 24, 'JMP': 36 if mode == 'J' else 18, 'REP': 18, 'SEP': 18, 'XBA': 18}
    if op in fixed:
        return fixed[op]
    if mode == 'r':
        return 18 if op == 'BRA' or taken else 12
    if mode in ('m', 'x'):
        return 6 * (1 + width)
    if mode in ('i', 'a'):
        return 12
    cycles = {'d': 3, 'w': 4, 'dx': 4, 'dy': 4, 'wx': 4, 'wy': 4, 'l': 5,
              'lx': 5, 'di': 5, 'iy': 5, 'ix': 6, 'il': 6, 'ily': 6}[mode]
    direct = mode.startswith('d') or mode in ('ix', 'il', 'ily', 'iy')
    modify = op in ('ASL', 'LSR', 'DEC', 'INC', 'TRB', 'TSB', 'ROR', 'ROL')
    indexed = mode in ('wx', 'wy', 'iy') and (x == 2 or op.startswith('ST') or modify)
    cycles += (direct and unaligned) + indexed + width - 1 + (1 + width if modify else 0)
    operand = int.from_bytes(item.raw[1:], 'little')
    slow = width * (2 if modify else 1) if direct or operand < 0x2000 or operand >> 16 in (0x7E, 0x7F) else 0
    if mode in ('di', 'iy', 'ix', 'il', 'ily'):
        slow += 2
    return cycles * 6 + slow * 2


def path_cost(rom):
    # Both bounds are instruction addresses. Count statically selected
    # operations only. No execution, emulated memory, or measured wait
    # outcomes enter the estimate.
    def cost(first, last, *, m=8, x=8, aligned=False, skip=(), take=()):
        pc, elapsed = first, 0
        while pc <= last:
            ins = asm.decode(rom, pc, m, x)
            if pc & 0xFFFF not in skip:
                elapsed += instruction_cost(ins, (pc & 0xFFFF) in take, not aligned)
            if pc == last:
                return elapsed
            if ins.mnemonic in ('SEP', 'REP'):
                width = 8 if ins.mnemonic == 'SEP' else 16
                if ins.raw[1] & 32:
                    m = width
                if ins.raw[1] & 16:
                    x = width
            pc += len(ins.raw)
        raise AssertionError(f'Invalid block ending at {last:06X}')

    return cost


def controller_costs(rom):
    cost = path_cost(rom)
    dispatch = cost(0x80D4F6, 0x80D4F6) + cost(0x80D530, 0x80D544) + cost(0x80FABF, 0x80FAC3)
    root = (cost(0x83DD67, 0x83DD82, skip=(0xDD7C,), take=(0xDD7A, 0xDD82)) +
            cost(0x83DD98, 0x83DDA1) +
            cost(0x83DF5E, 0x83DF7E, skip=(0xDF78, 0xDF7A, 0xDF7C), take=(0xDF76,)))
    reload = cost(0x848EEA, 0x848EFF, take=(0x8EFF,)) + cost(0x848F38, 0x848F51, m=16)
    tick = cost(0x848EEA, 0x848EF0, take=(0x8EF0,)) + cost(0x848F4F, 0x848F51)
    contact = cost(0x849B03, 0x849B23, take=(0x9B23,)) + cost(0x849B3E, 0x849B42, x=16)
    # Both boxes exist. D changes to zero at $9C4D. Reject on horizontal
    # separation before testing Y and restore the caller's registers.
    box = (cost(0x849C0E, 0x849C11, x=16, take=(0x9C11,)) +
           cost(0x849C16, 0x849C19, x=16, take=(0x9C19,)) +
           cost(0x849C1E, 0x849C4D, x=16) +
           cost(0x849C4E, 0x849CBA, x=16, aligned=True,
                skip=(0x9C71, 0x9C78, 0x9C7B, 0x9C8B, 0x9CA0, 0x9CA2, 0x9CA5),
                take=(0x9C6F, 0x9C76, 0x9C89, 0x9C9E, 0x9CBA)) +
           cost(0x849D01, 0x849D06, m=16, x=16))
    # Eight weapon slots. Remove the taken-branch increment on loop exit
    # and on each additional active slot.
    scan = (cost(0x849B43, 0x849B55) + 8 * cost(0x849B58, 0x849B5D, x=16, take=(0x9B5D,)) +
            8 * cost(0x849B6D, 0x849B77, x=16, take=(0x9B77,)) - 6 +
            cost(0x849B79, 0x849B7D, m=16, x=16))
    active = cost(0x849B5F, 0x849B68, x=16, take=(0x9B68,)) - 6 + box
    submit = (cost(0x8280B4, 0x8280D2, take=(0x80D2,)) +
              cost(0x8280D9, 0x8280E7, m=16, skip=(0x80E5,), take=(0x80E3,)) +
              cost(0x828135, 0x828149))
    common = dispatch + root + reload + contact + box + scan + cost(0x82806E, 0x82808E) + submit

    # Far pursuit, one target lookup. Use the four-iteration sector path.
    chase = (cost(0x83DDDF, 0x83DDFE, take=(0xDDFE,)) + cost(0x83DE59, 0x83DE5B, m=16) +
             cost(0x83DF35, 0x83DF5D) + cost(0x82820A, 0x82823D))
    aim = (cost(0x84A081, 0x84A09A) +
           cost(0x84A09F, 0x84A0F2, m=16, aligned=True, skip=range(0xA0C6, 0xA0D2), take=(0xA0C4,)) +
           4 * cost(0x84A0F4, 0x84A103, m=16, aligned=True, take=(0xA103,)) - 6 +
           cost(0x84A105, 0x84A10C, m=16, aligned=True))
    wait = cost(0x83DEA6, 0x83DEA8, take=(0xDEA8,)) + cost(0x83DED5, 0x83DED5)

    deceleration = (cost(0x83DE5C, 0x83DE5E) + cost(0x83DE69, 0x83DE6D) +
                    cost(0x83DE7F, 0x83DE8D, skip=(0xDE83, 0xDE85, 0xDE87, 0xDE89), take=(0xDE81, 0xDE8D)) +
                    cost(0x83DEA5, 0x83DEA5) + cost(0x828174, 0x828193) + cost(0x82820B, 0x82823D, m=16))
    coast = cost(0x83DED6, 0x83DEDC, take=(0xDEDC,)) + cost(0x83DEF2, 0x83DEF2) + cost(0x82820A, 0x82823D)

    # Idle Flammingle. Check both the moving head and the fixed base.
    body = (cost(0x81C034, 0x81C039) + cost(0x81C06D, 0x81C09E, take=(0xC09E,)) +
            cost(0x81C0B0, 0x81C0BD, take=(0xC0BD,)) + cost(0x81C0CD, 0x81C0D1))
    idle = (cost(0x81C0DA, 0x81C0DC, take=(0xC0DC,)) +
            cost(0x81C0EB, 0x81C0FA, skip=(0xC0F6,), take=(0xC0F4,)) +
            cost(0x81C103, 0x81C109, x=16, take=(0xC109,)) +
            cost(0x81C114, 0x81C116, x=16) + cost(0x81C134, 0x81C138, x=16))
    bird = dispatch + body + idle + tick + submit + 2 * (contact + box + scan)

    effect = cost(0x80D351, 0x80D359) + cost(0x80F44B, 0x80F44F) + submit + tick
    burst = effect + cost(0x81EE97, 0x81EE99, take=(0xEE99,)) + cost(0x81EEB2, 0x81EEC2)
    dust = (effect + cost(0x82F905, 0x82F907, take=(0xF907,)) +
            cost(0x82F935, 0x82F937, take=(0xF937,)) + cost(0x82F93D, 0x82F945) +
            cost(0x8281B2, 0x8281CD) + cost(0x82820B, 0x82823D, m=16))
    return common, chase + aim, wait, deceleration, coast, active, bird, burst, dust


class PenguinMainTests(unittest.TestCase):
    @unittest.skipUnless(ROM, 'Provide X1 USA Rev 1')
    def test_controller_costs(self):
        rom = decode.read_rom(Path(ROM).read_bytes())
        self.assertEqual((6834, 3650, 98, 1308, 810, 2026, 10468, 1430, 2382), controller_costs(rom))

    @unittest.skipUnless(ROM, 'Provide X1 USA Rev 1')
    def test_object_parts(self):
        rom = decode.read_rom(Path(ROM).read_bytes())

        def pointer(address):
            return int.from_bytes(asm.read(rom, address, 3), 'little')

        def counts(group, length):
            table = pointer(0x8D8000 + 3 * group)
            return [asm.read(rom, pointer(table + 3 * image), 1)[0] for image in range(length)]

        self.assertEqual([16, 15, 14, 14, 15] * 2, counts(0x59, 10))
        self.assertEqual([1, 1, 1, 14, 15, 15, 14, 15, 15, 14, 14, 14,
                          13, 13, 13, 13, 13, 13, 13, 13, 13, 14, 13], counts(0x09, 23))
        self.assertEqual([6, 6, 4, 4, 6, 6, 6], counts(0x9E, 7))

    def check_wait(self, folder, raw, at, stack, interrupted, vector, before, after):
        meta = json.loads((folder / 'metadata.json').read_bytes())
        self.assertEqual(decode.SHA1, meta['rom_sha1'])
        self.assertEqual('BSNESv115+', meta['core'])
        self.assertEqual(meta['scene_sha256'], hashlib.sha256(raw).hexdigest().upper())
        rows = memoryview(raw)
        start = decode.STRIDE * at
        a, b = rows[start - decode.STRIDE:start], rows[start:start + decode.STRIDE]
        self.assertEqual((0xFF, 0, 3, 0, 0, 0), tuple(a[k] for k in (0xB9D, 0xA0, 0x30, 0x40, 0x90, 0xF4)))
        self.assertEqual((0, 2), (b[0xB9D], b[0x30]))
        self.assertEqual(a[0xB9C], b[0xB9C])
        self.assertEqual((a[0xB9E] + 1) & 255, b[0xB9E])
        self.assertEqual(a[0xBA8:0x1D08], b[0xBA8:0x1D08])
        self.assertEqual((before, after), (a[0xE3], b[0xE3]))
        self.assertEqual([0xD717, 0xD637, 0xD58D, 0x9AA5], [decode.word(a, stack + d) for d in (0, 2, 4, 8)])
        self.assertEqual(vector, int.from_bytes(b[interrupted:interrupted + 3], 'little'))

    def test_post_capsule_stack(self):
        folder = asm.ROOT / 'docs/parity/penguin-stage-post-capsule/native'
        raw = gzip.decompress((folder / 'scene.bin.gz').read_bytes())
        self.check_wait(folder, raw, 197, 0x132, 0x12F, 0x80D788, 70, 77)

    @unittest.skipUnless(CAPTURES, 'Provide the local X1 BizHawk capture directory')
    def test_non_stop_stack(self):
        folder = Path(CAPTURES) / 'Penguin Stage (non stop ostrich)'
        self.check_wait(folder, (folder / 'scene.bin').read_bytes(), 198, 0x131, 0x134, 0x80D5CA, 74, 80)


if __name__ == '__main__':
    unittest.main()

"""Nominal X1 costs from reviewed USA 1.0 paths, independent of the movie and ROM."""
from functools import lru_cache
import re
import unittest

import annotated_routines as asm
from test_x1_penguin_main_work import instruction_cost


@lru_cache(maxsize=1)
def notes():
    # Read only the instruction columns in reviewed blocks. This keeps
    # the width and addressing mode fixed without a private ROM.
    blocks = {}
    for name in ('actor-0e', 'pool-f793-28', 'pool-f6a5-14', 'service-80b5e6', 'service-80b58d',
                 'pool-f6a5-00', 'actor-57', 'actor-04', 'pool-f793-23', 'actor-54',
                 'terrain-slopes', 'actor-batton-bone', 'service-8088cd', 'terrain-motion',
                 'water-surface', 'shared-849495'):
        path = asm.DEST / 'x1' / f'x1-{name}.md'
        for line in path.read_text(encoding='utf8').splitlines():
            match = re.fullmatch(r'([0-9A-F]{2}:[0-9A-F]{4})\s+(8|16)\s+(8|16)\s+([A-Z]{3})(?:\s+(\S+))?',
                                 line.split(';', 1)[0].strip())
            if match:
                pc, m, x, op, operand = match.groups()
                blocks[asm.address(pc.replace(':', ''))] = int(m), int(x), op, operand or ''
    return blocks


@lru_cache(maxsize=None)
def reviewed(pc):
    m, x, op, operand = notes()[pc]
    # Compare the printed shape, including the number of hex digits,
    # to the project's existing disassembler. Branch data is immaterial
    # to instruction_cost, as each path supplies its own branch choices.
    shape = re.sub('[0-9A-F]', '0', operand)
    for opcode, (name, mode) in enumerate(asm.OPCODES):
        if name != op:
            continue
        item = asm.decode(bytes((opcode, 0, 0, 0)), pc, m, x, reader=lambda data, at, n: data[:n])
        if re.sub('[0-9A-F]', '0', item.operand) == shape:
            value = re.search(r'\$([0-9A-F]+)', operand)
            number = int(value[1], 16) if value and mode != 'r' else 0
            return item._replace(raw=bytes((opcode,)) + number.to_bytes(len(item.raw)-1, 'little'))
    raise AssertionError(f'Unreviewed addressing mode at {pc:06X}')


def cost(first, last, *, take=(), skip=(), aligned=False):
    pc = first
    total = 0
    while pc <= last:
        item = reviewed(pc)
        if pc & 0xFFFF not in skip:
            total += instruction_cost(item, (pc & 0xFFFF) in take, not aligned)
        if pc == last:
            return total
        pc += len(item.raw)
    raise ValueError(f'Invalid last instruction {last:06X}')


def scroll(first, last, **choices):
    return cost(0x800000 + first, 0x800000 + last, aligned=True, **choices)


def terrain(first, last, **choices):
    return cost(0x840000 + first, 0x840000 + last, aligned=True, **choices)


def player(first, last, **choices):
    return cost(0x810000 + first, 0x810000 + last, **choices)


def actor(first, last, **choices):
    return cost(0x870000 + first, 0x870000 + last, **choices)


class SnowPathTests(unittest.TestCase):
    def test_layer_builders_and_upload_setup(self):
        # Charge the call less the skipped branch. The common address
        # calculation is shared by both builders. A wrap repeats the setup.
        c = scroll
        common = 40 - 6 + c(0xB9CB, 0xBA08)
        column = (common + c(0xB636, 0xB636, take=(0xB636,)) + c(0xB645, 0xB653) +
                  c(0xB676, 0xB67D) + c(0xB686, 0xB6DD) + c(0xB6DF, 0xB70B) +
                  16 * c(0xB70D, 0xB761) + 6 + 15 * c(0xB763, 0xB765, take=(0xB765,)) +
                  c(0xB78E, 0xB79C))
        wrap = c(0xB767, 0xB78B) + c(0xB6DF, 0xB70B) - 6
        row = (common + c(0xB656, 0xB662) + c(0xB67E, 0xB685) + c(0xB79D, 0xB7D7) +
               2 * c(0xB7D9, 0xB829) + 18 * c(0xB82B, 0xB877, take=(0xB877,)) - 2 * 6 +
               c(0xB879, 0xB888, take=(0xB888,)) + c(0xB897, 0xB8C8) +
               c(0xB879, 0xB87B, take=(0xB87B,)) + c(0xB8CB, 0xB8D6))
        split = c(0xB7D9, 0xB829) + c(0xB879, 0xB895) + c(0xB89B, 0xB8C8) - 6
        self.assertEqual((24560, 900, 30040, 1818), (column, wrap, row, split))
        near_column = column + c(0xB636, 0xB642) - c(0xB636, 0xB636, take=(0xB636,)) - c(0xB645, 0xB653)
        far_row = row + c(0xB656, 0xB656, take=(0xB656,)) + c(0xB665, 0xB673) - c(0xB656, 0xB662)
        self.assertEqual((24524, 30076), (near_column, far_row))
        first = cost(0x848FDE, 0x849059, take=(0x9059,)) + cost(0x849072, 0x849083) - 6
        self.assertEqual((1528, 972), (first, cost(0x849011, 0x849070)))

    def test_terrain_visits(self):
        t = terrain
        entry = cost(0x8491BE, 0x8491CB) + t(0x91CC, 0x91DD)
        sample = t(0x90B3, 0x9110, skip=(0x90D3,), take=(0x90D1,)) + t(0x916A, 0x91AC)
        restore = t(0x9308, 0x930A, take=(0x930A,)) + t(0x9314, 0x9314)
        miss = t(0x977A, 0x977C)
        side = (t(0x9315, 0x933B, take=(0x933B,)) + sample + miss +
                t(0x9349, 0x9354) + restore)
        horizontal = (t(0x92AC, 0x9307, take=(0x92C0,), skip=(0x92C2, 0x92C4, 0x92CF, 0x92D0)) +
                      3 * side)
        stationary = t(0x92AC, 0x92B7, take=(0x92B7,)) + t(0x9305, 0x9307)
        down = t(0x91ED, 0x91F3, take=(0x91F3,))
        floor = (down + t(0x9242, 0x9275, take=(0x924A, 0x9251, 0x926B, 0x9275),
                          skip=(0x924C, 0x9253, 0x926D, 0x926F)) + t(0x92A9, 0x92AB) +
                 t(0x95C4, 0x9615) + sample + t(0x977D, 0x977F) + t(0x978B, 0x97B3, take=(0x97B3,)) +
                 t(0x97C8, 0x97CC) + t(0x994C, 0x994F, take=(0x994F,)) + t(0x9957, 0x9957) + restore)
        fall = (down + t(0x9242, 0x92AB, take=(0x924A, 0x9251, 0x926B, 0x9284, 0x929B),
                         skip=(0x924C, 0x9253, 0x926D, 0x926F, 0x9286, 0x9288, 0x929D, 0x929F)) +
                3 * (t(0x95C4, 0x9603, take=(0x9603,)) + sample + miss + t(0x9616, 0x961B) + restore))
        rise = (t(0x91ED, 0x9241, take=(0x9207, 0x921A, 0x9231),
                  skip=(0x9209, 0x920B, 0x921C, 0x921E, 0x9233, 0x9235)) +
                3 * (t(0x9473, 0x9493, take=(0x9493,)) + t(0x94A3, 0x94A8) + restore + sample +
                     t(0x9529, 0x952C, take=(0x952C,)) + t(0x953F, 0x9541)))
        self.assertEqual((462, 9106, 220, 4296, 10010, 8782), (entry, horizontal, stationary, floor, fall, rise))

    def test_rightward_pellet_admission(self):
        p = player
        entry = (p(0x93A8, 0x93D4, take=(0x93BA, 0x93D4), skip=(0x93BC, 0x93BE)) + p(0x93E0, 0x942A) +
                 p(0x94A5, 0x94AB, take=(0x94AB,)) +
                 p(0x94B4, 0x94D0, take=(0x94C7, 0x94D0), skip=(0x94C9, 0x94CB)) + p(0x952F, 0x9535) +
                 p(0x9D3D, 0x9D46, take=(0x9D46,)) + p(0x9D58, 0x9D58))
        command = (p(0x9FFA, 0xA009, take=(0xA009,)) + p(0xA013, 0xA02C, take=(0xA019,), skip=(0xA01B,)) +
                   cost(0x8088CD, 0x8088EB))
        allocate = cost(0x82833B, 0x828346, take=(0x8346,))
        occupied = cost(0x828343, 0x828351, take=(0x8351,))
        select = cost(0x848F07, 0x848F51)
        initialize = (p(0xA22E, 0xA25E, take=(0xA238,), skip=(0xA23A,)) +
                      p(0xA54C, 0xA5AB, take=(0xA558, 0xA58E), skip=(0xA55A, 0xA590, 0xA593)) + select)
        ordinary = (p(0xA25F, 0xA261, take=(0xA261,)) + p(0xA276, 0xA293) +
                    cost(0x828195, 0x8281B0) + cost(0x82820B, 0x82823D) +
                    cost(0x848EEA, 0x848EF0, take=(0x8EF0,)) + cost(0x848F4F, 0x848F51))
        self.assertEqual((4800, 142), (entry + command + allocate + select + initialize - ordinary, occupied))

    def test_controller_paths(self):
        # Reuse the horizontal miss measured by the Rev 1 controller audit.
        # Subtract the enclosing active weapon path to isolate $84:9C0E.
        box = 2026 - cost(0x849B5F, 0x849B68, take=(0x9B68,)) + 6
        self.assertEqual(44, cost(0x849B5F, 0x849B62, take=(0x9B62,)) - 6)
        dispatch = cost(0x80D50C, 0x80D50C) + cost(0x80D546, 0x80D55A) + 54 + 40
        tick = cost(0x848EEA, 0x848EF0, take=(0x8EF0,)) + cost(0x848F4F, 0x848F51)
        reload = cost(0x848EEA, 0x848EFF, take=(0x8EFF,)) + cost(0x848F38, 0x848F51)
        wrap = cost(0x848EEA, 0x848F05) + cost(0x848F38, 0x848F51)
        self.assertEqual((498, 594), (reload - tick, wrap - tick))
        contact = cost(0x849B03, 0x849B23, take=(0x9B23,)) + cost(0x849B3E, 0x849B42)
        scan = (cost(0x849B43, 0x849B55) + 8 * cost(0x849B58, 0x849B5D, take=(0x9B5D,)) +
                8 * cost(0x849B6D, 0x849B77, take=(0x9B77,)) - 6 + cost(0x849B79, 0x849B7D))
        submit = (cost(0x8280B4, 0x8280D2, take=(0x80D2,)) +
                  cost(0x8280D9, 0x8280E7, take=(0x80E3,), skip=(0x80E5,)) + cost(0x828135, 0x828149))
        common = dispatch + contact + box + scan + submit + cost(0x82806E, 0x82808E)
        a = actor
        shooter = (common + a(0xDE93, 0xDEA0, take=(0xDEA0,)) +
                   a(0xDEC8, 0xDEF2, take=(0xDEF2,)) + a(0xDEF8, 0xDEF8))
        idle = a(0xDF31, 0xDF43, take=(0xDF35, 0xDF43), skip=(0xDF37,)) + a(0xDFAF, 0xDFAF)
        wind = a(0xDFB0, 0xDFB2, take=(0xDFB2,)) + a(0xDFC8, 0xDFCC) + tick
        # The $23 projectile checks player contact without a weapon scan.
        projectile = (dispatch + contact + box + tick + submit + a(0x8968, 0x896D) +
                      a(0x89A2, 0x89B8, take=(0x89B8,)) + a(0x89BE, 0x89BE) + cost(0x82820A, 0x82823D))
        self.assertEqual((6304, 6462, 4786), (shooter + idle, shooter + wind, projectile))
        ball = (common + tick + a(0xE037, 0xE03D) + a(0xE097, 0xE09B, take=(0xE09B,)) +
                a(0xE0E3, 0xE0FE, take=(0xE0FE,)) + a(0xE10D, 0xE111, take=(0xE111,)) + a(0xE117, 0xE117))
        roll = (a(0xE167, 0xE17F, take=(0xE16E, 0xE17F), skip=(0xE170, 0xE173)) +
                a(0xE185, 0xE193, take=(0xE193,)) + a(0xE1C0, 0xE1C4) +
                cost(0x828174, 0x828193) + cost(0x82820B, 0x82823D))
        flight = (a(0xE11F, 0xE13D, take=(0xE128, 0xE13D), skip=(0xE12A, 0xE12D)) +
                  a(0xE164, 0xE166) + cost(0x8281E8, 0x8281F9) + cost(0x82820B, 0x82823D))
        self.assertEqual((7714, 7390), (ball + roll, ball + flight))

        # Hidden Flammingle skips both player contacts and both scans.
        # The idle range test still reaches the descriptor comparison.
        no_contact = cost(0x849B03, 0x849B0B, take=(0x9B0B,)) + cost(0x849B3E, 0x849B42)
        no_scan = cost(0x849B43, 0x849B53, take=(0x9B53,)) + cost(0x849B79, 0x849B7D)
        reject = cost(0x8280B4, 0x8280C3, take=(0x80C3,)) + cost(0x8280D4, 0x8280D8)
        p = player
        bird = (dispatch + p(0xC02A, 0xC02F) + p(0xC063, 0xC094, take=(0xC094,)) +
                p(0xC0A6, 0xC0B3, take=(0xC0B3,)) + p(0xC0C3, 0xC0C7) +
                p(0xC0D0, 0xC0D2, take=(0xC0D2,)) + p(0xC0E1, 0xC0F0) +
                p(0xC0F9, 0xC0FB, take=(0xC0FB,)) + p(0xC10E, 0xC11D, take=(0xC11D,)) +
                p(0xC125, 0xC12E) + tick + reject + 2 * (no_contact + no_scan) + box)
        self.assertEqual(5268, bird)

        # Igloo counts occupied enemy slots, including itself. No other
        # slot has the transient Tombot ID on this path.
        occupied = cost(0x84A1DD, 0x84A1E6, take=(0xA1E6,)) - 6
        census = (cost(0x84A1D0, 0x84A1D5) + 15 * cost(0x84A1D8, 0x84A1DB, take=(0xA1DB,)) +
                  15 * cost(0x84A1F7, 0x84A200, take=(0xA200,)) - 6 + cost(0x84A202, 0x84A204) +
                  cost(0x84A1E8, 0x84A1F3, take=(0xA1F3,)) - 6)
        igloo = (dispatch + a(0xE354, 0xE365, take=(0xE365,)) +
                 a(0xE37B, 0xE385) + a(0xE38C, 0xE38C) + reject + no_scan)
        active = (igloo + census + a(0xE3E3, 0xE3E7, take=(0xE3E7,)) +
                  a(0xE3F9, 0xE414, take=(0xE414,)) + a(0xE443, 0xE445))
        passive = igloo + a(0xE446, 0xE44A, take=(0xE44A,)) + a(0xE45F, 0xE461)
        initial = igloo + a(0xE3C8, 0xE3CC, take=(0xE3CC,)) + a(0xE3E0, 0xE3E2)
        self.assertEqual((4276, 106, 1510, 1510), (active, occupied, passive, initial))


if __name__ == '__main__':
    unittest.main()

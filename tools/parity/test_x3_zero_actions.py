"""B446/B449. CPU controls for group $4A and the playable pilot in the Intro."""
import json
import os
from pathlib import Path
from struct import pack
import sys
import unittest

import annotated_routines as asm
from native_probe import Probe
from test_x3_bank01_pickups import foreground
from test_x3_saber_motion import PLAYER, inputs
from test_x3_zero_cells import signature


RECEIPT = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/b446-zero-actions.json"
SHOT = 0x4000


def selector_receipts(image):
    # Exercise every $4A entry beyond its longest initial countdown.
    p = Probe(image, d=PLAYER, db=6)
    p.put(PLAYER + 0xB6, 2)
    p.run(0x04A63C)
    result = []
    for index in range(0x88):
        p.a = index
        p.run(0x04B8F4)
        if 0x04B967 not in p.trace or p.byte(PLAYER + 0xAD) != index:
            raise AssertionError(("Missing selector", index))
        rows = bytearray()
        for tick in range(320):
            addr = p.word(PLAYER + 20)
            cell = p.byte(PLAYER + 23) & 127
            if not 0xCC74 <= addr < 0xD0E8 or cell >= 112:
                raise AssertionError(("Pose out of range", index, tick, addr, cell))
            rows.extend((cell, p.byte(PLAYER + 19), p.byte(PLAYER + 15), addr & 255, addr >> 8))
            p.run(0x04B8FB)
        result.append(signature(rows))
    return result


def start(image, right, x=2656, y=1191, camera_y=1048):
    p = foreground(image, 0, 0)
    for a in (0x1E5D, 0x1E7A, 0x1E66, 0x1E68, 0x1E6E, 0x1E70):
        p.put(a, x - 128, 2)
    for a in (0x1E60, 0x1E7C, 0x1E6A, 0x1E6C, 0x1E78, 0x1E7E):
        p.put(a, camera_y, 2)
    # Active record after the handoff, regular $06:B40E collision box,
    # grounded and centered on the test pavement. All movement is live.
    for a, value in ((PLAYER, 0x0201), (0x09DD, x), (0x09E0, y), (0x09FA, x), (0x09FC, y),
                     (0x09F8, 0xB40E), (0x0A37, 0xFA80), (0x7EFFC0, 0x8040), (0x0A09, 0xD6A8)):
        p.put(a, value, 2)
    for a, value in ((0x09DA, 0), (0x09DB, 0), (0x1FB2, 0x11), (0x0A8E, 2), (0x0A8F, 0),
                     (0x09FF, 28), (0x0A03, 4), (0x09F6, 64), (0xD2, 4), (0x7EFFC2, 0x20),
                     (0x09E9, 0x62 if right else 0x22), (0x0A7A, 0x20), (0x0A41, 0x40 if right else 0),
                     (0x09E8, 255), (0x09EE, 0x4A), (0x09E6, 0x81), (0x0A3F, 3)):
        p.put(a, value)
    for n in range(1, 4):
        visit(p, n, 0)
    return p


def visit(p, n, held):
    inputs(p, n, held)
    p.run(0x009C40, stop=(0x009C54,), limit=23000)
    if p.pc != 0x009C54 or p.byte(PLAYER + 22) != 0x4A:
        raise AssertionError(("Active pilot dispatch", n, p.pc, p.byte(PLAYER + 22)))
    return pack("<HHB?B", p.word(PLAYER + 5), p.word(PLAYER + 8), p.byte(PLAYER + 23) & 127,
                p.byte(PLAYER + 17) & 64, p.byte(PLAYER + 39) & 127)


def damage(image, right, armor):
    p = start(image, right)
    p.put(0x1FD1, 4 if armor else 0)
    # Mac's pink projectile, nine pixels behind the shooting player.
    for offset, data in ((0, 1), (10, 0x1C), (5, 2656 + (-9 if right else 9)), (8, 1189),
                         (0x1A, 0x100 if right else 0xFF00)):
        p.put(0x1318 + offset, data, 2)
    rows = bytearray()
    for t in range(42):
        row = visit(p, t + 4, SHOT if t == 0 else 0)
        if (0x04D062 in p.trace) != (t == 1):
            raise AssertionError(("Contact visit", t))
        if t == 2 and p.byte(PLAYER + 0xAD) != (0x83 if armor else 0x7A):
            raise AssertionError("Recoil selector")
        rows.extend(row)
    return signature(rows)


def collect(image):
    return dict(selectors=selector_receipts(image),
                damage=[damage(image, right, armor) for armor in (False, True) for right in (False, True)])


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires the supplied X3 USA revision")
class ZeroActions(unittest.TestCase):
    def test_selector_and_gameplay_receipts(self):
        self.assertEqual(json.loads(RECEIPT.read_text()), collect(asm.load_game("X3")))


if __name__ == "__main__":
    if sys.argv[1:] == ["--write"]:
        RECEIPT.write_text(json.dumps(collect(asm.load_game("X3")), indent=2) + "\n")
    else:
        unittest.main()

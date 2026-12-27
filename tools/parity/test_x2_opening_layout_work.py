"""Count X2 $B83A work from the executed instructions, independently of the managed loop formulas."""

from collections import Counter
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe


# Intrinsic clocks for just the forms used here. ROM, stack and WRAM bus
# accesses cost eight clocks. Internal cycles cost six. D is page-aligned.
_FIXED = {"JSR": 46, "RTS": 42, "PHP": 22, "PLP": 28, "XBA": 20, "REP": 22, "SEP": 22}


def clocks(item, following, stage):
    name = item.mnemonic
    mode = asm.OPCODES[item.raw[0]][1]
    if name in _FIXED:
        return _FIXED[name]
    if mode == "r":
        return 16 + (6 if following != item.bus + 2 else 0)
    if name == "PHY":
        return 14 + item.x
    if name in ("PLY", "PLA"):
        return 20 + (item.x if name == "PLY" else item.m)
    if mode in ("a", "i"):
        return 14
    fetch = 8 * len(item.raw)
    if mode in ("m", "x"):
        return fetch
    width = item.x if name == "LDX" else item.m
    if mode == "d" and name in ("DEC", "INC"):
        return fetch + 2 * width + 6
    if mode in ("d", "w", "l", "lx"):
        return fetch + width
    if mode == "ily":  # [$dp],Y reads three pointer bytes.
        return fetch + 24 + width
    if mode == "wx" and name == "LDA":
        # The narrow-index readers use X = 3 * stage on both directories.
        # A wide X already incurs the idle cycle regardless of page.
        idle = item.x == 16 or item.raw[1] + 3 * stage >= 256
        return fetch + width + 6 * int(idle)
    raise AssertionError(f"Unexpected {name}/{mode} at {item.bus:06X}")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class OpeningLayoutWorkTests(unittest.TestCase):
    def test_uninterrupted_layout_work_for_both_opening_stage_selectors(self):
        image = asm.load_game("X2")
        # Both physical layers, including definitions which are never placed.
        for stage, totals, expected in (
            (0, (310, 18, 57, 82, 164), 3_367_228),
            (5, (656, 26, 77, 84, 108), 4_593_688),
        ):
            with self.subTest(stage=stage):
                cpu = Probe(image, db=6)
                cpu.put(0x1FAD, stage)
                cpu.run(0xB83A, limit=200000)
                self.assertEqual((cpu.pc, cpu.d, cpu.db, cpu.m, cpu.ix), (0xB8CC, 0, 6, 8, 8))
                visits = Counter(cpu.trace)
                self.assertEqual((visits[0xB8CD], visits[0xB978], visits[0x815F]), (2, 2, 0))
                self.assertEqual((visits[0xB8F6], visits[0xB8F0], visits[0xB929],
                                  visits[0xB997], visits[0xB9A9]), totals)
                self.assertEqual(visits[0xB934], totals[2] * 8 * 8)

                # No instruction here is executed with two different widths.
                items = {pc: op for (pc, _), op in cpu.executed.items()}
                self.assertEqual(len(items), len(cpu.executed))
                work = sum(clocks(items[pc], after, stage)
                           for pc, after in zip(cpu.trace, cpu.trace[1:] + [cpu.pc]))
                self.assertEqual(work, expected)


if __name__ == "__main__":
    unittest.main()

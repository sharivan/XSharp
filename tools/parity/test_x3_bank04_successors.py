"""X3 USA hurt-state branches and a bank-04 lookalike of the corridor event.

Only the bank-3A event is admitted from a stage. Direct bank-04 entries are
artificial controls. A failing return is inspected before the instruction and
checked again against the normal stack validator, never repaired or skipped.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x3_bank01_pickups import foreground
from test_x3_bank03_successors import setup_jobs
from test_x3_foreground_band import column
from test_x3_player_actions import D, player


SLOT = 0x1D18
ROW = 0x7EFBDD


def hurt_entry(image, weapon, guard, second, *, body=0, barrier=0):
    """Enter action $0E, substate zero with independent stock and suit inputs."""
    p = player(image, 0x0E)
    p.d = D
    p.run(0x04A63C)
    p.a = 0x16
    p.run(0x04B8F4)
    for at, value in ((0x33, weapon), (0x7E, guard), (0x8E, 2), (0x8F, second),
                      (0xB7, 2), (0xAC, 0x80), (0x67, 3), (0x69, 0x40)):
        p.put(D + at, value)
    p.put(0x1FD1, 2 | body)
    p.put(0x1FFF, barrier)
    p.run(0x04823F, limit=5000)
    return p


def corridor(image):
    """One forced admission of stage $0A row 95. No player route implied."""
    p = foreground(image, 10, 10)
    setup_jobs(p)
    p.run(0x00DD75, limit=50000)
    column(p, 4992 - 256, 1664 - 112)
    if (p.word(SLOT), p.word(SLOT + 10), p.word(SLOT + 12), p.byte(ROW)) != (1, 0x21, 0xFBDD, 1):
        raise AssertionError("Expected stage $0A event 95 in the first slot")
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the local X3 USA image")
class X3Bank04Successors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_hurt_uses_the_selected_weapon_and_two_independent_stock_tests(self):
        for weapon in (0, 0x10, 0x12, 0x14):
            for guard in (0x80, 0x81):
                for second in (0, 1, 2):
                    with self.subTest(weapon=weapon, guard=guard, second=second):
                        p = hurt_entry(self.image, weapon, guard, second)
                        hyper = weapon == 0x12
                        self.assertEqual((p.d, p.db, p.m, p.ix), (D, 6, 8, 8))
                        self.assertEqual((p.word(D + 2), p.byte(D + 0x33)), (0x020E, weapon))
                        self.assertEqual(0x04862B in p.trace, not hyper and bool(guard & 1))
                        self.assertEqual(0x04862F in p.trace, hyper)
                        self.assertEqual(0x048635 in p.trace, hyper and not second)
                        self.assertEqual(p.byte(D + 0x8E), 0 if hyper or guard & 1 else 2)
                        self.assertEqual(p.byte(D + 0x8F), second)
                        self.assertEqual(p.byte(D + 0xB7), 0 if hyper and not second else 2)
                        self.assertEqual(p.byte(D + 0x7E), 0x80)
                        self.assertEqual((p.word(D + 0x2F), p.byte(D + 0xAD)), (0x0808, 0x7A))

    def test_hurt_end_marker_barrier_then_floor_or_fall(self):
        # Synthetic marker, not an elapsed count or a wall-contact route.
        for body, barrier, expected in ((0, 0, 0), (4, 0x80, 0xC0), (4, 0xA0, 0xE0), (4, 0xC0, 0x40)):
            for floor in (0, 4):
                p = hurt_entry(self.image, 0x12, 1, 2, body=body, barrier=barrier)
                self.assertEqual(p.word(D + 0x1C), 256 if body else 512)
                self.assertEqual(p.byte(D + 0xAD), 0x83 if body else 0x7A)
                p.put(D + 15, 0x80)
                p.put(D + 0x5E, floor)
                p.run(0x04823F, limit=5000)
                self.assertLess(p.trace.index(0x0487FA), p.trace.index(0x048696))
                self.assertEqual((p.byte(0x1FFF), p.byte(D + 0x6B)), (expected, 60))
                self.assertEqual(p.word(D + 0x8E), 0x0200)
                self.assertEqual(0x0486A7 in p.trace, not floor)
                if floor:
                    self.assertIn(0x04A6EA, p.trace)
                    self.assertEqual(p.word(D + 2), 0)
                else:
                    self.assertLess(p.trace.index(0x04A75B), p.trace.index(0x0486B0))
                    self.assertEqual((p.word(D + 2), p.byte(D + 0x2F), p.byte(D + 0xAD)),
                                     (0x0208, 8, 0x55))

    def test_bank04_has_no_encoded_far_target_for_this_head_in_revision_zero(self):
        self.assertEqual(asm.read(self.image, 0x00FFDB, 1), b"\x00")
        bank = asm.read(self.image, 0x048000, 0x8000)
        self.assertEqual(bank[0x7F28], 0x60)  # RTS, no fallthrough
        for target in (0xFF29, 0xFF36, 0xFF43, 0xFF47):
            addr = target.to_bytes(2, "little")
            for opcode in (0x20, 0x4C):
                self.assertEqual(bank.find(bytes([opcode]) + addr), -1)
            for high in (0x04, 0x84):
                # This is a raw search, not a proof against computed dispatch.
                self.assertEqual(self.image.find(addr + bytes([high])), -1)
        incoming = []
        branches = {0x10, 0x30, 0x50, 0x70, 0x80, 0x82, 0x90, 0xB0, 0xD0, 0xF0}
        for i, op in enumerate(bank):
            if op not in branches:
                continue
            end = i + (3 if op == 0x82 else 2)
            if end > len(bank):
                continue
            delta = int.from_bytes(bank[i + 1:end], "little", signed=True)
            dest = (0x8000 + end + delta) & 65535
            if dest in (0xFF29, 0xFF36, 0xFF43, 0xFF47):
                incoming.append((0x8000 + i, dest))
        self.assertEqual(incoming, [(0xFF3D, 0xFF43)])
        local = asm.read(self.image, 0x04FF29, 118)
        live = asm.read(self.image, 0x3AFA48, len(local))
        self.assertEqual([i for i, pair in enumerate(zip(local, live)) if pair[0] != pair[1]],
                         [5, 6, 7, 8, 9, 10, 11, 12, 27, 28, 36, 37, 41, 42, 87, 97, 110])
        self.assertEqual(int.from_bytes(local[27:30], "little"), 0x04D5B4)
        self.assertEqual(int.from_bytes(live[27:30], "little"), 0x04D3E8)

    def test_artificial_bank04_entry_plp_consumes_the_low_return_byte(self):
        for sp, old_p in ((0x01FF, 0x30), (0x0178, 0xF1)):
            p = Probe(self.image, db=6, d=SLOT, p=old_p, s=sp)
            p.put(0x1FD8, 0xFF)
            p.put(0x1E88, 0x80)
            p.put(sp + 1, old_p)  # even a pre-pushed status cannot repair nested JSL
            invalid = deepcopy(p)
            p.run(0x04FF29, stop=(0x04D5BA,))
            self.assertEqual(p.pc, 0x04D5BA)
            self.assertNotIn(0x04D5A2, p.trace)
            self.assertEqual((p.byte(sp), p.byte(sp - 1), p.byte(sp - 2)), (4, 0xFF, 0x46))
            self.assertEqual((p.p, p.s, p.m, p.ix), (0x46, sp - 2, 16, 16))
            self.assertEqual((p.byte(0x1E88), p.byte(sp + 1)), (0x82, old_p))
            with self.assertRaisesRegex(ValueError, r"Unmatched RTL or stack at 04:D5BA"):
                invalid.run(0x04FF29)
            self.assertNotIn(0x04FF47, invalid.trace)

            good = Probe(self.image, db=6, d=SLOT, p=old_p, s=sp, a=5, x=3, y=7)
            good.run(0x04D5A2)
            self.assertEqual((good.s, good.p, good.byte(0x1E88)), (sp, old_p, 2))
            self.assertEqual((good.byte(0x1E8A), good.byte(0x1E93), good.byte(0x1E8F)), (5, 3, 7))

    def test_alternative_states_and_detached_suffix_have_no_established_caller(self):
        q = corridor(self.image)
        p = deepcopy(q)
        p.d = SLOT
        p.put(0x1FD8, 7)
        p.run(0x04FF29)
        self.assertEqual((p.word(SLOT), p.byte(ROW)), (0, 0x87))
        for y in (0, 3):
            p = deepcopy(q)
            p.d, p.y = SLOT, y
            patches = []

            def record(r):
                patches.append((r.x, r.a & 255, r.word(0x2C), r.word(0x2E)))

            # Deliberately start after the bad JSL. No claim that the map
            # service accepts either selector from this artificial entry.
            p.run(0x04FF47, hooks={0x02C411: record})
            self.assertEqual((p.word(SLOT), p.byte(ROW)), (0 if y else 0x0201, 1))
            self.assertEqual(patches, [] if y else [(0, 32, 368, 480), (1, 64, 1008, 2016)])
        for x, state in ((0x12FF, 4), (0x1300, 2), (0x15FF, 2), (0x1600, 4)):
            p = deepcopy(q)
            p.d = SLOT
            p.put(SLOT + 1, 2)
            p.put(0x1E5D, x, 2)
            p.run(0x04FF29)
            self.assertEqual(p.byte(SLOT + 1), state)
            if state == 4:
                p.run(0x04FF29)
                self.assertEqual((p.word(SLOT), p.byte(ROW)), (0, 1))

    def test_live_corridor_marker_persists_only_on_rejection(self):
        q = corridor(self.image)
        for flag in (0x0E, 0xFD, 0x0B, 7):
            p = deepcopy(q)
            p.put(0x1FD8, flag)
            p.run(0x00DB5D, limit=18000)
            self.assertIn(0x3AFA48, p.trace)
            self.assertNotIn(0x04D3E8, p.trace)
            self.assertEqual((p.word(SLOT), p.byte(ROW)), (0, 0x87))
            p.run(0x00DD75, limit=50000)
            self.assertEqual(p.byte(ROW), 0x87)
        # Artificial second owner. The first retires, then the second
        # becomes unique in that same pass and requests both patches.
        q.put(0x1FD8, 0xFF)
        q.put(0x1E08, 1)
        q.put(0x1E12, 0x21)
        q.run(0x00DB5D, limit=18000)
        self.assertEqual((q.word(SLOT), q.word(0x1E08), q.byte(ROW)), (0, 0x0201, 1))
        self.assertEqual([q.trace.count(pc) for pc in (0x04D3E8, 0x02D928, 0x02C411)], [2, 1, 2])
        self.assertLess(q.trace.index(0x02D928), q.trace.index(0x02C411))
        q.run(0x00DD75, limit=50000)
        self.assertEqual(q.byte(ROW), 0)

    def test_live_corridor_applies_all_cells_before_visibility_limits_dma(self):
        q = corridor(self.image)
        reference = None
        for x, y, checks, records in (
            (0x13BF, 0, 0, 0), (0x13C0, 0, 0, 4), (0x13C1, 0, 14, 0),
            (0x13D0, 0, 14, 4), (0x13E0, 0, 28, 4), (0x13E1, 0, 42, 0),
            (0x1420, 0, 42, 0), (0x1420, 1552, 42, 6), (0x1420, 1808, 42, 6),
        ):
            with self.subTest(x=x, y=y):
                p = deepcopy(q)
                p.put(0x1FD8, 15)
                p.put(0x1E5D, x, 2)
                p.put(0x1E60, y, 2)
                p.run(0x00DB5D, limit=18000)
                self.assertLess(p.trace.index(0x00F7A2), p.trace.index(0x3AFA48))
                self.assertEqual([p.trace.count(pc) for pc in (0x04D3E8, 0x04FF29, 0x02C411)], [1, 0, 2])
                self.assertEqual((p.word(SLOT), p.byte(ROW), p.word(0xA6)), (0x0201, 1, 32 * records))
                self.assertEqual([p.trace.count(pc) for pc in (0x02C4C4, 0x02C539, 0x02C556)], [42, 42, checks])
                cells = [(a, v) for a, v in p.writes if 0x7E2800 <= a < 0x7EE800]
                self.assertEqual((len(cells), len(set(a for a, _ in cells))), (84, 84))
                self.assertEqual(sum(v != q.byte(a) for a, v in cells), 50)
                if reference is None:
                    reference = cells
                self.assertEqual(cells, reference)
                # Verify channel setup only. Probe does not write VRAM.
                p.d = 0
                p.run(0x7E244E, limit=3800)
                self.assertEqual(p.word(0xA6), 0)
                self.assertEqual([(a & 65535, v) for a, v in p.writes
                                  if a & 65535 in (0x4305, 0x4306, 0x420B)],
                                 [(0x4305, 28), (0x4306, 0), (0x420B, 1)] * records)


if __name__ == "__main__":
    unittest.main()

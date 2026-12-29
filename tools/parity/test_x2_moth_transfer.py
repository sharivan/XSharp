"""Exercise Moth timing on synthetic loop lengths, branch edges and capture corruption."""
import json
import os
from pathlib import Path
import sys
from tempfile import TemporaryDirectory
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_moth_transfer as transfer
import native_x3_poll_clock as clock


def receipt():
    return json.loads(transfer.DEST.with_suffix(".json").read_bytes())


def fresh(odd=False):
    return transfer.Transfer(dict(cycles=225*1364+clock.NTSC*int(odd)))


class TransferTests(unittest.TestCase):
    def test_public_summary_conserves_interrupts_and_refresh(self):
        data = receipt()
        self.assertEqual(transfer.render(data), transfer.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for key in ("work", "elapsed", "written", "callbacks", "groups", "through", "modes"):
            obj = receipt()
            obj[key] += 1
            with self.subTest(key=key), self.assertRaises(ValueError):
                transfer.verify(obj)
        for obj, key in (("returns", "83DF"), ("polls", "83EB"), ("controllers", "42")):
            bad = receipt()
            bad[obj][key] -= 1
            with self.assertRaises(ValueError):
                transfer.verify(bad)

    def test_data_loop_uses_the_bank_carry_and_preceding_ack(self):
        for cursor, increment in ((0, 0), (0x7FFE, 0), (0x7FFF, 56)):
            p = fresh()
            p.step(20, 6, 0x83DF)
            start = p.ticks
            end = p.data(1, cursor, iter([3]), False)
            self.assertEqual(end, (cursor+1) % 0x8000)
            self.assertEqual(p.ticks-start, 124+increment+2*52+46+94+30)
            self.assertEqual(sum(x[2] for x in p.events if x[0] == 0x83EB), 3)
            self.assertEqual(sum(x[2] for x in p.events if x[0] == 0x83E5), int(increment != 0))
        p = fresh()
        p.step(20, 6, 0x83DF)
        start = p.ticks
        p.data(1, 0, iter([]), True)
        self.assertEqual(p.ticks-start, 164+58+30)
        with self.assertRaises(ValueError):
            p.data(1, 0, iter([]), False)

    def test_refresh_and_short_line_before_and_after_a_vector(self):
        for odd in (False, True):
            p = fresh(odd)
            phase = p.phase
            for u in (0, 528, 532, 534, 538, 545, 1324, 16*1324-6, 16*1324-4, 16*1324, 21*1324+318):
                p.ticks = u
                self.assertEqual(p.stamp(), clock.beam(phase, u)[-1])
            p.ticks = 0
            p.step(20, 6, 0x83DF)
            offset = p.ticks
            self.assertEqual(p.stamp(), clock.beam(phase, offset)[-1])
            self.assertEqual(p.boundary, transfer.BUDGET-4*int(odd))
            self.assertEqual(p.interrupts[0][1], phase.origin+114)

    def test_sample_precedes_the_last_cycle(self):
        p = fresh()
        p.ticks = -20
        p.step(30, 6, 0x83EE)
        self.assertFalse(p.interrupts)
        p.step(22, 6, 0x83EB)
        self.assertEqual(p.interrupts[0][0], 0x83EB)
        q = fresh()
        q.ticks = -18
        q.step(30, 6, 0x83EE)
        self.assertEqual(q.interrupts[0][0], 0x83EE)
        self.assertEqual(q.interrupts[0][1], q.initial["cycles"]+106)

    def test_cpu_sites_drop_times_and_interrupt_placement(self):
        # Small structural sample. Moving a vector between attempts cannot alter the input.
        base = [(0x83EB, 2), (transfer.VECTOR, 1), (transfer.RTI, 1), (0x83EB, 3), (0x83F0, 1),
                (0x83F8, 1), (0x83FB, 2), (0x8404, 1), (0x8447, 4), (0x844C, 1)]
        block = [(0x83D0, 1), (0x83F8, 1), (0x83FB, 1), (0x8404, 1)]
        mode = [(0x837B, 1), (0x83C5, 3)]
        rows = base+mode+block+block+mode+block+[(transfer.ADMIT, 1)]
        a = transfer.structure([(pc, j*500, n, j*490) for j, (pc, n) in enumerate(rows)])
        b = transfer.structure([(pc, 0, n, 0) for pc, n in rows if pc not in (transfer.RTI, transfer.VECTOR)])
        self.assertEqual(a, b)
        self.assertEqual(a[0][0x83EB], [5])
        with self.assertRaises(ValueError):
            transfer.structure([(pc, 0, n, 0) for pc, n in rows[:-1]])

    def test_counter_reader_and_passive_script(self):
        with TemporaryDirectory() as tmp:
            path = Path(tmp)/"counts.csv"
            prefix = "pc,cycles,count,first\n"
            valid = f"{transfer.VECTOR},114,1,114\n"
            path.write_text(prefix+valid)
            self.assertEqual(transfer.observations(path), [[transfer.VECTOR, 114, 1, 114]])
            for row in (valid, "0,124,1,124\n", "33771,208,0,129\n", "33771,202,1,192\n"):
                path.write_text(prefix+valid+row)
                with self.assertRaises(ValueError):
                    transfer.observations(path)
            for key, mode in transfer.ROUTES.items():
                lua = transfer.script(Path(tmp), key, mode)
                self.assertIn("local LAST = 24", lua)
                self.assertIn("movie.getreadonly()", lua)
                self.assertNotIn("joypad.set", lua)
                self.assertNotIn("memory.write", lua)
                self.assertNotIn("memory.", transfer.CLOCKS)
                self.assertNotIn("getregisters", transfer.CLOCKS)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Private X2 USA image")
    def test_branch_and_poll_widths(self):
        asm = transfer.moth.asm
        image = asm.load_game("X2")
        for pc, a, x, op in ((0x83C5, 16, 16, "CMP $2140"), (0x83CA, 8, 16, "BNE $00:83BB"),
                             (0x83EE, 8, 16, "BNE $00:83EB"), (0x83F3, 16, 16, "STA $2140"),
                             (0x83F8, 8, 16, "DEX"), (0x83FB, 8, 16, "CMP $2140"),
                             (0x844C, 8, 16, "BVS $00:83D0"), (0x8103, 8, 8, "BEQ $00:8100"),
                             (0x812B, 8, 8, "STZ $09CE")):
            inst = asm.decode(image, pc, a, x)
            self.assertEqual((inst.mnemonic+" "+inst.operand).strip(), op)
            self.assertEqual(asm.offset(pc), pc-0x8000)


if __name__ == "__main__":
    unittest.main()

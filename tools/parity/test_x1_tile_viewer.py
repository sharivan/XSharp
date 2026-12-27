"""Private-CPU controls of the otherwise unreferenced X1 display loop at 80:CF65."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe

UP, DOWN, LEFT, RIGHT, A, FACE_X, L, R = (1 << n for n in range(11, 3, -1))
WAIT = 0x80CF53
RETURN = 0x80CFEB


class Viewer(Probe):
    """Supply one real NMI body at each wait. No scheduler, DMA timing or PPU."""
    def __init__(self, image, sequence, hold=0):
        super().__init__(image, db=0x86)
        self.events = iter(sequence)
        self.hold = hold
        self.grants = []
        self.delay = 0
        self.services = []
        self.put(0x0BA0, 0xFF)
        for slot, value in enumerate((9, 1, 2, 3, 0x48, 5)):
            self.put(0x1F74+slot, value)
        for i in range(256):
            self.put(0x300+i, i)
            self.put(0x400+i, 255-i)

    def byte(self, addr):
        if self.trace and self.trace[-1] == WAIT and addr & 0xFFFF == 0x0B9D:
            if self.delay < self.hold:
                self.delay += 1
                return super().byte(addr)
            self.delay = 0
            self.service(next(self.events))
        return super().byte(addr)

    def service(self, pad):
        nmi = Probe(self.image, db=self.db, m=self.m, ix=self.ix, d=self.d, s=self.s-4)
        nmi._ram = self._ram
        nmi.put(0x4210, 0x80)
        nmi.put(0x4212, 0)
        nmi.put(0x4218, pad, 2)
        nmi.put(0x421A, 0, 2)
        cursor = nmi.byte(0xA4)
        queued = tuple(nmi.byte(0x600+i) for i in range(cursor))
        mask = nmi.byte(0x0BA5)
        nmi.run(0x808168, stop=(0x8081E2,), limit=5000)
        self.services.append(nmi)
        self.grants.append((mask, nmi.word(0xA7), nmi.word(0xAB), cursor, nmi.byte(0xA4), queued))

    def play(self):
        self.run(0x80CF65, limit=130000)
        return self



B, Y = 0x8000, 0x4000


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class ViewerTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.game = asm.load_game("X1")

    def play(self, *commands, leave=R, hold=0):
        pads = [0] * 7
        for cmd in commands:
            pads.extend((cmd, 0, 0, 0, 0, 0))
        pads.extend((leave, 0))
        p = Viewer(self.game, pads, hold=hold).play()
        self.assertEqual(len(pads), len(p.grants))
        self.assertEqual((hold + 1) * len(pads), p.trace.count(WAIT))
        self.assertEqual((RETURN, 0x1FF, 0x86, 8, 8), (p.trace[-1], p.s, p.db, p.m, p.ix))
        self.assertEqual((0, 0, 0, 0, 0, ()), p.grants[-1])
        restored = [(addr & 0xFFFF, v) for addr, v in p.writes if 0x2105 <= (addr & 0xFFFF) <= 0x210C]
        self.assertEqual([(0x2105, 9), (0x2107, 1), (0x2108, 2), (0x2109, 3),
                          (0x210B, 0x48), (0x210C, 5)], restored[-6:])
        return p

    def test_double_subtraction_boundary_and_high_accumulator(self):
        for a in (0, 1, 2, 5, 6, 7, 255, 256, 271, 272, 273, 0x7FFF, 0x8000, 65279, 65280, 65535):
            with self.subTest(a=a):
                p = Probe(self.game, db=0x86)
                p.a, p.x, p.y = a, 0x54, 0x32
                p.put(0, 0xC0DE, 2)
                p.run(0x80CF3E, limit=2500)
                n = p.word(0)
                self.assertLessEqual(n*(n-1), a)
                self.assertGreater(n*(n+1), a)
                left = a - n*(n-1)
                self.assertEqual((left % n - n) & 0xFFFF, p.a)
                self.assertEqual(n + int(left >= n), p.trace.count(0x80CF47))
                self.assertEqual((16, 8, 0x54, 0x32), (p.m, p.ix, p.x, p.y))
                self.assertEqual(N, p.p & (N|V|C|Z))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
    def test_equal_adjacent_arithmetic_in_x2_with_a_nonzero_direct_page(self):
        second = asm.load_game("X2")
        self.assertEqual(asm.read(self.game, 0x80CF3E, 18), asm.read(second, 0x00CCDF, 18))
        for source in (0, 1, 2, 5, 100, 255, 256, 65279, 65280, 65535):
            with self.subTest(source=source):
                p = Probe(second, db=6, d=0xC20, a=source, x=0xC078, y=0xA79F, m=16, ix=16)
                p.put(0, 0xABCD, 2)
                p.put(0xC20, 0xA5A5, 2)
                p.run(0x00CCDF, limit=2500)
                n = p.word(0xC20)
                self.assertLessEqual(n*(n-1), source)
                self.assertGreater(n*(n+1), source)
                self.assertEqual((0xC20, 6, 0xABCD), (p.d, p.db, p.word(0)))
                self.assertEqual((16, 16, 0xC078, 0xA79F), (p.m, p.ix, p.x, p.y))
                self.assertEqual(N, p.p & (C|Z|V|N))

    def test_latched_wait_and_individual_queue_headers(self):
        p = self.play(leave=L, hold=2)
        self.assertEqual([0, 0, 134, 144, 144, 144, 144, 0, 0],
                         [r[3] for r in p.grants])
        self.assertEqual([0]*9, [r[4] for r in p.grants])
        self.assertEqual([1]*8 + [0], [r[0] for r in p.grants])
        self.assertEqual((L, L), p.grants[-2][1:3])
        self.check_grid(p.grants[3:7], 0, 0x3FF, 0)

    def check_grid(self, grants, start, mask, attrs):
        self.assertEqual(4, len(grants))
        for i, row in enumerate(grants):
            q = bytes(row[-1])
            self.assertEqual(144, len(q))
            for j in range(4):
                k = 4*i+j
                packet = q[36*j:36*(j+1)]
                self.assertEqual(0x80, packet[0])
                self.assertEqual(0x0D28 + 32*k, int.from_bytes(packet[1:3], "little"))
                self.assertEqual(32, packet[3])
                words = [int.from_bytes(packet[a:a+2], "little") for a in range(4, 36, 2)]
                self.assertEqual([attrs | ((start + 16*k + offset) & mask)
                                  for offset in range(16)], words)


    def test_priority_step_mask_and_no_repeat_across_refresh(self):
        for command, expected in ((UP | DOWN | LEFT | R, 16), (Y | UP, 64),
                                  (B | Y | UP, 256), (DOWN, 0x3F0),
                                  (Y | DOWN, 0x3C0), (B | DOWN, 0x300)):
            with self.subTest(command=command):
                p = self.play(command)
                self.assertEqual((expected, 0), (p.word(0x1F6F), p.byte(0x1F71)))
                self.assertEqual(f"{expected:03X}".encode(), bytes(p.grants[8][-1][-20:-14:2]))
                self.check_grid(p.grants[9:13], expected, 0x3FF, 0)

        p = Viewer(self.game, [0]*7 + [UP]*7 + [R, 0]).play()
        self.assertEqual((UP, 0), p.grants[13][1:3])
        self.assertEqual((16, 2), (p.word(0x1F6F), p.trace.count(0x80CFE6)))
        p = Viewer(self.game, [0]*7 + [B | 1, B, B | UP] + [0]*5 + [R, 0]).play()
        self.assertEqual((0, 0), p.grants[7][1:3])
        self.assertEqual((B | UP, UP), p.grants[9][1:3])
        self.assertEqual((256, 2), (p.word(0x1F6F), p.trace.count(0x80CFE6)))
        self.assertNotIn(0x80D004, p.trace)

    def test_flip_survives_entry_and_horizontal_bit_survives_status_writer(self):
        p = Viewer(self.game, [0]*7 + [R, 0])
        p.put(0x1F72, 0xC0)
        p.play()
        self.check_grid(p.grants[3:7], 0, 0x3FF, 0xC000)
        self.assertEqual(b"0 V H", bytes(p.grants[2][-1][-10::2]))
        p = self.play(LEFT, A, A, A, A, RIGHT)
        for n, flags in enumerate((b"7    ", b"7   H", b"7 V  ", b"7 V H", b"7    ", b"0    ")):
            offset = 8 + n*6
            self.assertEqual(flags, bytes(p.grants[offset][-1][-10::2]))
            attrs = ((0x1C if n < 5 else 0) | (n % 4 * 0x40 if n < 5 else 0)) << 8
            self.check_grid(p.grants[offset+1:offset+5], 0, 0x3FF, attrs)

    def test_layer_cycle_restarts_index_and_swaps_each_palette_byte_twice(self):
        p = self.play(UP, FACE_X, FACE_X, DOWN, FACE_X, FACE_X)
        self.assertEqual([1, 1, 2, 4, 4, 2, 1], [p.grants[2+6*n][0] for n in range(7)])
        self.check_grid(p.grants[15:19], 0, 0x3FF, 0)
        self.check_grid(p.grants[27:31], 0x1F0, 0x1FF, 0)
        self.assertEqual((0, 0, 0), (p.word(0x1F6F), p.byte(0x1F73), p.byte(0xA1)))
        self.assertEqual([0x66, 0x48, 0x48], [v for a, v in p.writes if a & 0xFFFF == 0x210B])
        self.assert_swaps(p)
        p = self.play(FACE_X, FACE_X, FACE_X, DOWN, leave=L)
        self.assertEqual([0x66, 0x48], [v for a, v in p.writes if a & 0xFFFF == 0x210B])
        self.assertEqual((3, 1), (p.byte(0x1F73), p.byte(0xA1)))
        self.check_grid(p.grants[27:31], 0x1F0, 0x1FF, 0)
        self.assert_swaps(p)

    def assert_swaps(self, p):
        self.assertEqual(2, p.trace.count(0x80D0D3))
        self.assertEqual(512, p.trace.count(0x80D0D5))
        for i in range(256):
            self.assertEqual((i, 255-i), (p.byte(0x0300+i), p.byte(0x0400+i)))
        order = [(a & 0xFFFF, v) for a, v in p.writes if 0x300 <= a & 0xFFFF < 0x500]
        expected = []
        for phase in (0, 255):
            for i in range(256):
                expected.extend([(0x300+i, 255 - (i ^ phase)), (0x400+i, i ^ phase)])
        self.assertEqual(expected, order)

    def test_no_op_slot_is_callable_independently(self):
        p = Probe(self.game, db=0x86)
        p.a, p.x, p.y = 0xD522, 0x28, 0xFF
        p.run(0x80D004)
        self.assertEqual(([0x80D004], [], 0xD522, 0x28, 0xFF), (p.trace, p.writes, p.a, p.x, p.y))


if __name__ == "__main__":
    unittest.main()

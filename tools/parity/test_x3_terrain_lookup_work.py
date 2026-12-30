"""Time the X3 USA collision lookup at both entries and both index widths."""
from itertools import product
import os
import unittest

from native_probe import M, X, Probe
from test_x2_airborne_buster_work import PlayerTrace, cost
from test_x3_task_resume import asm


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3TerrainLookupWork(unittest.TestCase):
    def test_offsets_wrap_separately_before_the_shared_room_lookup(self):
        image = asm.load_game("X3")
        edges = (-128, -1, 0, 127)
        for entry, flags, dx, dy in product((0x04BE53, 0x04BE62), (0, X, M, M | X), edges, edges):
            with self.subTest(entry=hex(entry), flags=flags, dx=dx, dy=dy):
                # The indexed entry can only receive an eight-bit base
                # with a short X. Long and direct cases use the player.
                actor = 0xA0 if entry == 0x04BE62 and flags & X else 0x09D8
                page = actor if entry == 0x04BE53 else 0
                p = Probe(image, d=page, db=6)
                p.p = flags
                p.x = actor & (255 if flags & X else 65535)
                saved = p.x
                p.put(actor + 5, 0xFFFF, 2)
                p.put(actor + 8, 0x0010, 2)
                p.put(actor + 0x29, dx & 255)
                p.put(actor + 0x2A, dy & 255)
                p.put(0x09C2, 0x7E8000, 3)
                p.trace = PlayerTrace(p)
                p.run(entry, limit=200)
                self.assertEqual((saved, page), (p.x, p.d))
                self.assertEqual(((0xFFFF + dx) & 65535, (0x0010 + dy) & 65535), (p.word(0), p.word(2)))
                self.assertEqual(1, p.trace.count(0x04BF2F))
                self.assertEqual(0x04BEBF, p.trace[-1])
                actual = sum(cost(*op, dest) for op, dest in zip(p.trace.operations, p.trace[1:] + [p.pc]))
                base = 2268 if entry == 0x04BE53 else 2180
                self.assertEqual(base + (0 if flags & X else 16) + 32 * ((dx < 0) + (dy < 0)), actual)


if __name__ == "__main__":
    unittest.main()

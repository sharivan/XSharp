"""Hash the $33 record and its dialogue dependencies after every visit.

The companion managed test uses the same 28 unsigned little-endian
words. The player and camera here are inputs to the actor clock. This
does not cover the preceding playable section, NMI or final output.
"""
import hashlib
import os
from pathlib import Path
import struct
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
import test_x1_zero_stage09 as source


CASES = (
    (0, 'start', 334, 'F27638D729845391762C5051B1E01C644AC4500F40356CDE4A21AD3F164A4C34'),
    (0, 'advance', 416, '574CE99BE08ECA0525097D3D6585830E8A6DA3A99034B770813F4C9ADBE91F8F'),
    (0, 'page', 728, 'CF9E0F064E0697CCC59C0EE3D31715F53748FB4282CA6E8A50F12A60C6A99A95'),
    (3, 'start', 338, 'C8EDB78448F002B2FD6637DBAA794C5A0BEC0991C719948F4E16E30D9D19E71C'),
    (3, 'advance', 418, 'D533239C74214E739B35E2912B6D6BBD7EBCEF42CD3644E6F0532B55A1122FF1'),
    (3, 'page', 724, '923CA9312500B36A428AF5E7A21EE5798A4889A123D702C81561F31CE398A4C5'),
)
ROW = struct.Struct('<28H')


@unittest.skipUnless(os.environ.get('XSHARP_TEST_ROM_X1'), 'Requires X1 USA')
class FortressZeroVisits(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        rom = source.asm.load_game('X1')
        cls.routes = {point: source.setup(rom, point) for point in (0, 3)}

    def test_actor_pose_position_and_window_samples_per_visit(self):
        original = source._advance
        for point, mode, count, expected in CASES:
            digest = hashlib.sha256()

            def observe(p, t, slot=source.ALLY, **kwargs):
                original(p, t, slot, **kwargs)
                if slot != source.ALLY:
                    return

                def b(offset):
                    return p.byte(slot + offset)

                def w(offset):
                    return p.word(slot + offset)

                # Group $53 is drawn unmirrored during the conversation.
                # Only the ordinary departure sets bit six on the turn.
                if b(1) == 2 and b(2) == 14:
                    self.assertEqual(b(0x33) & 0x40, 0x40 if point == 0 and b(3) == 8 else 0)

                digest.update(ROW.pack(
                    t, b(0), b(1), b(2), b(3), w(5), b(4), w(8), b(7), w(26), w(28),
                    b(14), b(15), b(19), w(20), b(22), b(23), b(43), b(52), b(59),
                    p.byte(0x1F3C), p.byte(0x1F3D), p.byte(0x1F2C), p.byte(0x1F23),
                    p.byte(0x1F7C), p.word(0xBAA), p.byte(0xC16), p.word(0xBAD)))

            with self.subTest(point=point, mode=mode), patch.object(source, '_advance', observe):
                rows, _ = source.run_scene(self.routes[point], point, mode)
                self.assertEqual(len(rows), count)
                self.assertEqual(digest.hexdigest().upper(), expected)


if __name__ == '__main__':
    unittest.main()

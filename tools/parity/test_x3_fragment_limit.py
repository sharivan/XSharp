"""X3 USA shatter helper reuse, first motion and the retained Y threshold."""
import os
import unittest

from native_probe import Probe
from test_x3_task_resume import asm


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3FragmentLimit(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_reader_and_trail_store_the_owner_only_after_admission(self):
        for routine, family, count in ((0x01C4F2, 0x32, 2), (0x01BD65, 0x10, 1)):
            for parent in (0x10D8, 0x1118, 0x12D8):
                for free in (0, 1, 2):
                    with self.subTest(routine=routine, parent=parent, free=free):
                        p = Probe(self.image, d=parent, db=6)
                        pages = list(range(0x1818, 0x1D18, 32))
                        for page in pages:
                            p.put(page, 1)
                            p.put(page+12, 0x1234, 2)
                        for page in pages[6:6+free]:
                            p.put(page, 0)
                        p.run(routine)
                        for i, page in enumerate(pages):
                            active = 6 <= i < 6 + min(count, free)
                            if active:
                                self.assertEqual((0x88, family, parent),
                                                 (p.byte(page), p.byte(page+10), p.word(page+12)))
                            else:
                                self.assertEqual(0x1234, p.word(page+12))

    def test_allocator_preserves_the_limit_and_motion_consumes_it_only_below_the_actor(self):
        # $01:A93A emits selector 4. $01:B890 emits selectors 8 and 7.
        # Use the same animation fixture with the independent $2B entry.
        for family, sheet, selector in ((0x37, 16, 4), (0x37, 13, 8), (0x37, 13, 7), (0x2B, 16, 4)):
            for limit in (0, 255, 256, 257):
                with self.subTest(family=family, selector=selector, limit=limit):
                    child, parent = 0x1818, 0x1118
                    p = Probe(self.image, d=child, db=6)
                    p.put(child, 0x188, 2)
                    p.put(child+4, 64)
                    p.put(child+7, 192)
                    p.put(child+12, limit, 2)
                    p.run(0x02D928)
                    self.assertEqual((0, limit), (p.word(child), p.word(child+12)))
                    p.d, p.a = parent, selector
                    p.put(parent+5, 256, 2)
                    p.put(parent+8, 256, 2)
                    p.put(parent+17, 0x46)
                    p.put(parent+22, sheet)
                    p.put(0x1E5D, 128, 2)
                    p.put(0x1E60, 128, 2)
                    p.put(0x0C, 0xCAFE, 2)
                    p.run(0x02D9A8 if family == 0x37 else 0x02D9C0)
                    self.assertEqual((child, family, 0, limit),
                                     (p.word(2), p.byte(child+10), p.word(12), p.word(child+12)))
                    p.d = child
                    routine = 0x02FD23 if family == 0x37 else 0x02FD2B
                    p.run(routine)
                    self.assertEqual((limit, 256, 192, 768),
                                     (p.word(child+12), p.word(child+8), p.byte(child+7), p.word(child+28)))
                    for index in range(2):
                        p.run(routine)
                        y = p.word(child+8)*256 + p.byte(child+7)
                        speed = p.word(child+28)
                        if limit == 255:
                            self.assertEqual(((33136, 32336), (848, 32288))[index], (y, speed))
                            self.assertEqual(0, p.word(child+12))
                        else:
                            self.assertEqual(((65008, 720), (64336, 672))[index], (y, speed))
                            self.assertEqual(limit, p.word(child+12))


if __name__ == "__main__":
    unittest.main()

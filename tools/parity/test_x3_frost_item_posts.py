"""P02. Check five uninterrupted X3 HP item transactions against private low WRAM."""
from hashlib import sha256
import os
from pathlib import Path
import unittest

import annotated_routines as asm
import native_object_programs as programs
from native_x3_frost_post import FrostPost


# Start, pad controls, relative interrupts on BEQ instead of LDA, late weapon order.
WINDOWS = (
    (349, (0x180,) * 7 + (0x80,) * 2 + (0x200,) * 2, (1, 2, 3, 6, 9), False),
    (763, (0x4180,) * 7, (0, 4, 5), False),
    (3962, (0x180,) * 11, (0, 1, 3, 4, 5, 7, 8, 9), True),
    (4035, (0x8180,) * 2 + (0x180,) + (0x100,) * 8, (2, 3, 6, 7, 10), True),
    (4363, (0x4200,) * 7, (1, 3, 4, 5, 6), False),
)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3") and os.environ.get("XSHARP_TEST_X3_CAPTURES"),
                     "Requires X3 USA and private scene observations")
class ItemPosts(unittest.TestCase):
    def test_charge_clock_and_hp_windows(self):
        image = asm.load_game("X3")
        path = Path(os.environ["XSHARP_TEST_X3_CAPTURES"]) / "Frost Shield" / "scene-memory.bin"
        data = path.read_bytes()
        self.assertEqual(sha256(data).hexdigest(), "685901fc2dd07054a381fdee2260039c13ee5246defdca05a6296598fa93ac5c")

        def sample(t):
            return data[t * 8192:(t + 1) * 8192]

        # Key $05 is used on the first free pass at 3972. Stage 05 task
        # five supplies the pair read at $02:E19B and $02:E1A1.
        setup, _ = programs.probe_set("X3", image, programs.catalogue("X3", image), 5, 5)
        expected_held = {i for i in range(len(data) // 8192) if sample(i)[0x09DA] == 0x18}
        held = set()
        awards = []
        for start, pads, beq, late in WINDOWS:
            p = FrostPost(image, sample(start - 1))
            for address, value in setup.writes:
                if address in (0x7F8205, 0x7F8305):
                    p.put(address, value)
            for delta, pad in enumerate(pads):
                t = start + delta
                old_charge = p.word(0x0A2F)
                old_delay = p.byte(0x0A32)
                old_level = p.byte(0x0A33)
                p.normal(pad, 0x8106 if delta in beq else 0x8103)
                marks = p.trace.start
                p.finish()
                actual = p.low()
                if actual != sample(t):
                    diff = next(i for i, b in enumerate(sample(t)) if b != actual[i])
                    self.fail(f"First low-WRAM difference on {t} at ${diff:04X}")
                release = delta == len(pads) - 2
                free = delta == len(pads) - 1
                self.assertEqual(p.byte(0x1F35), int(late), t)
                self.assertEqual(0x04D0E8 in marks, delta == 0, t)
                self.assertEqual(0x04D130 in marks, release, t)
                self.assertEqual(0x049364 in marks, bool(delta and not free), t)
                if 0x01D8D2 in marks:
                    awards.append(t)
                if 0x049364 in marks:
                    held.add(t)
                    self.assertLess(marks[0x04AF13], marks[0x048213])
                    self.assertLess(marks[0x049364], marks[0x01D820])
                    self.assertEqual(p.word(0x0A2F), old_charge, t)
                    if old_level:
                        self.assertEqual(p.byte(0x0A32), old_delay - 1 or 2, t)
                if not free:
                    # A gated visit still walks the alternate dispatch path.
                    if late:
                        site = 0x00D9E7 if release else 0x00D9E2
                        self.assertGreater(marks[site], marks[0x01D820])
                    else:
                        site = 0x00D99C if delta else 0x00D9A1
                        self.assertLess(marks[site], marks[0x01D820])
                    self.assertEqual(p.byte(0x151A), 6)
                    self.assertEqual(p.byte(0x1522), 2)
                    self.assertEqual(p.byte(0x1F4F), 0 if release else 0x7F)
        self.assertEqual(awards, [353, 357, 767, 3966, 3970, 4039, 4043, 4367])
        self.assertEqual(held, expected_held)
        self.assertEqual(len(held), 37)


if __name__ == "__main__":
    unittest.main()

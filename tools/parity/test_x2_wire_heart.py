"""B90 and P04. Check the X2 weather owner at the Basic Movements Heart Tank gate."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from native_probe import Probe
import native_x2_wire_seed as wire


def refresh(rows, initial):
    """Reconstruct visits from consecutive samples. The type-one gate precedes the item scan."""
    timer, reloads, skipped, values = initial, [], [], [initial]
    owner = wire.OWNER
    for i, (a, b) in enumerate(zip(rows, rows[1:]), 1):
        if (a[owner], a[owner+10], a[0x1F29]) not in ((1, 25, 0), (1, 25, 1)) or b[0x09DA] == 0x58:
            raise ValueError(f"Unexpected owner or player mode on {i}")
        if a[0x09CB] != b[0x09CB]:
            if a[0x1F29]:
                skipped.append(i)
            elif a[owner+16] != b[owner+16] or timer == 1:
                timer = 600
                reloads.append(i)
            else:
                timer -= 1
        values.append(timer)
    return values, reloads, skipped


def isolate(image, a, b, timer, *, gate=None, status=None):
    """Keep one short slot. Stop before consumption of the weather queue on an ordinary pass."""
    p = Probe(image, db=6)
    for addr, value in enumerate(a):
        p.put(addr, value)
    for d in range(0x1818, 0x1D18, 32):
        if d != wire.OWNER:
            p.put(d, 0)
    for addr in (0x09DD, 0x09DE, 0x09E0, 0x09E1, 0x09DA, 0x09CC):
        p.put(addr, b[addr])
    # The sampled interval is a steady calm region. Supply an empty tail and a zero head.
    for addr in range(0x7FCD90, 0x7FCDB0):
        p.put(addr, 0)
    p.put(wire.TIMER, timer, 2)
    if gate is not None:
        p.put(0x1F29, gate)
    if status is not None:
        p.put(wire.OWNER, status)
    p.run(0x00CF2F, stop=(0x00CF3C, 0x07F7C1), limit=1200)
    return (p.pc, p.trace.count(0x07F771), p.trace.count(0x07FD27), p.word(wire.TIMER))


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2") and os.getenv("XSHARP_TEST_SCENE_DIR"),
                     "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_SCENE_DIR")
class WireHeart(unittest.TestCase):
    def test_owner_clock_and_one_byte_controls(self):
        root = Path(os.environ["XSHARP_TEST_SCENE_DIR"])
        image = wire.moth.asm.load_game("X2")
        samples = wire.slope.frames(root, wire.reference(wire.BASIC))
        cpu, *_ = wire.begin(image, root, wire.BASIC)
        values, reloads, skipped = refresh(samples, cpu.word(wire.TIMER))
        self.assertEqual(values[0], 579)
        self.assertEqual(skipped, list(range(3706, 3795)))
        self.assertEqual(reloads, [579, 1179, 1779, 1890, 1954, 2126, 2215, 2388, 2556, 2714, 2799,
                                   3401, 4090, 4690, 5290, 5890, 6490])
        self.assertEqual(values[3705:3796], [296]*90+[295])
        self.assertEqual(values[-1], 248)

        def attempt(t, **options):
            return isolate(image, samples[t-1], samples[t], values[t-1], **options)

        for t in (3401, 3704, 3705, *skipped, 3795, 4001, 4090, 4690, 5290, 5890, 6490):
            self.assertEqual(attempt(t), (0x00CF3C if t in skipped else 0x07F7C1,
                                          int(t not in skipped), int(t in reloads), values[t]), t)
        self.assertEqual(attempt(3706, gate=0), (0x07F7C1, 1, 0, 295))
        self.assertEqual(attempt(3706, status=129), (0x07F7C1, 1, 0, 295))
        self.assertEqual(attempt(3795, gate=1), (0x00CF3C, 0, 0, 296))


if __name__ == "__main__":
    unittest.main()

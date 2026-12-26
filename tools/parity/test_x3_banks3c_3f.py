"""X3 USA room defeat worker, scheduler and Hell Crusher case.

These probes execute the pinned CPU instructions on synthetic slot and display
state. CPU command writes stay in probe memory. No media is rendered.
"""
from collections import deque
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe


class InstructionCount:
    """Keep the instruction limit without retaining millions of individual PC samples."""

    def __init__(self):
        self.clear()

    def clear(self):
        self.total = 0
        self.admissions = 0

    def append(self, pc):
        self.total += 1
        if pc == 0x008108:
            self.admissions += 1

    def __len__(self):
        return self.total


class VictoryTask(Probe):
    """Always admit the next scheduler scan, retaining only selected task writes."""

    def __init__(self, image, skip):
        super().__init__(image, db=6, d=0x0D18)
        self.trace = InstructionCount()
        self.writes = deque(maxlen=32)
        self.changes = []
        self.delays = []
        self.put(0x1F72, skip)
        self.put(0x56, self.word(0x06806B), 2)  # Initial stack top from the boot directory.
        for i in range(0, 512, 2):
            self.put(0x300 + i, (i * 149 + 2215) & 0x7FFF, 2)

    def byte(self, addr):
        if addr & 0xFFFF == 0x09CE and self.pc == 0x008106:
            return 1  # Only the gate read at $00:8103. No interrupt or PPU is simulated.
        return super().byte(addr)

    def _write(self, addr, value, bits):
        super()._write(addr, value, bits)
        if addr & 0xFFFF == 0x58:
            self.changes.append((self.trace.admissions, self.byte(0x58), self.word(0x300), self.word(0x480)))
        if addr & 0xFFFF == 0x50 and bits == 16 and value & 255 == 2:
            self.delays.append(value >> 8)


# Confirmed independently by the complete scheduler probe. Slot zero's actor
# update precedes slot $20. The consumer reads each result on its next visit.
PALETTE_PHASES = ((1, 0), (63, 1), (155, 2), (247, 3), (369, 4), (489, 5), (521, 255))


def room_defeat_schedule(image, changes=PALETTE_PHASES):
    """Return periodic requests (defeat visit, radius), hide and completion for a synthetic owner."""
    p = Probe(image, db=6, d=0x0D18)
    for addr, value in ((0x0D18, 0x0201), (0x0D22, 0x30), (0x0D1D, 0x0BC0),
                        (0x0D20, 0x0C70), (0x1FAE, 7), (0x1E5D, 0x0B00),
                        (0x1E60, 0x0C00), (0xC1, 0x13)):
        p.put(addr, value, 2)
    p.put(0x0D29, 0x27)
    p.put(0x0D50, 6)
    p.run(0x3CA217)
    bursts, hide, task = [], None, None
    phases = dict(changes)
    for visit in range(1, 700):
        if task and visit - task in phases:
            p.put(0x58, phases[visit - task])
        p.put(0x09CC, visit & 255)
        p.put(0x09D3, 0)
        p.run(0x3CA5BD, stop=(0x3CA629,), limit=5000)
        if 0x3FE21B in p.trace:
            task = visit
            if (task, p.word(0x52), p.byte(0x0D4E)) != (93, 0x96F6, 1):
                raise AssertionError("Unexpected worker posting")
        if 0x3FE38F in p.trace:
            masks = [value for address, value in p.writes if address == 0x060004]
            if len(masks) < 1 or masks[0] not in (15, 31, 47, 63):
                raise AssertionError(f"Missing or unexpected burst mask {masks}")
            bursts.append((visit, (masks[0] + 1) // 2))
        if 0x3CA9CA in p.trace:
            if hide is None:
                hide = visit
            if (p.word(0x1EA2), p.word(0x1EA4), p.byte(0xC1) & 2) != (0xFA00, 0xFF80, 0):
                raise AssertionError("Missing hidden-background state")
        if p.pc == 0x3CA629:
            return bursts, hide, visit
    raise AssertionError("No completion within 699 scheduled visits")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3Banks3CAnd3FTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def probe(self, **kw):
        return Probe(self.image, db=6, **kw)

    @staticmethod
    def fill(p, start, end, stride):
        for slot in range(start, end, stride):
            p.put(slot + 1, 1)

    def test_room_defeat_schedule_matches_posted_worker_phases(self):
        p = VictoryTask(self.image, skip=0)
        original = [p.word(i) for i in range(0x300, 0x500, 2)]
        p.run(0x3FE214, stop=(0x3FE393,))
        self.assertEqual((p.word(0x50), p.word(0x52), p.word(0x56)), (0x101, 0x96F6, 0x01BF))
        self.assertEqual((p.d, p.byte(0x0D1B), p.byte(0x0D4E)), (0x0D18, 2, 1))
        p.d = 0
        p.run(0x0080FB, stop=(0x00815A,), limit=1500000)
        self.assertEqual((p.pc, p.s, p.d, p.db, p.m, p.ix), (0x815A, 0x1BF, 0, 6, 8, 8))
        self.assertEqual(p.trace.admissions, 521)
        ramp, flash = [2] * 31, [8, 2] * 3
        self.assertEqual(p.delays, (ramp + flash) * 2 + ramp + [60] + ramp + [120] + [1] * 32)
        transitions = tuple((t, phase) for t, phase, _, _ in p.changes)
        self.assertEqual(transitions, PALETTE_PHASES)
        first, second = original[0], original[192]
        self.assertEqual([(a, b) for _, _, a, b in p.changes], [
            (first, second), (first | 0x7C00, second | 0x7C00), (first | 0x7FE0, second | 0x7C00),
            (0x7FFF, 0), (0x7FFF, 0x7FFF), (0x7FFF, 0x7FFF), (first, second)])
        self.assertEqual([p.word(i) for i in range(0x300, 0x500, 2)], original)
        self.assertEqual((p.word(0x5A), p.byte(0xA1)), (0xFBDF, 1))
        p.run(0x00815A, stop=(0x00811B,))
        self.assertEqual(p.byte(0x50), 0)

        bursts, hide, done = room_defeat_schedule(self.image, transitions)
        self.assertEqual((len(bursts), hide, done), (43, 582, 674))
        self.assertEqual(bursts, [(t, 8) for t in range(94, 158, 16)] +
                         [(t, 16) for t in range(158, 256, 14)] +
                         [(t, 24) for t in range(256, 340, 12)] +
                         [(t, 32) for t in range(340, 581, 10)])

    def test_room_palette_early_exit_posts_three_and_four_on_the_same_admission(self):
        p = VictoryTask(self.image, skip=1)
        middle = [p.word(i) for i in range(0x400, 0x500, 2)]
        p.run(0x3FE214, stop=(0x3FE393,))
        p.d = 0
        p.run(0x0080FB, stop=(0x00815A,), limit=800000)
        self.assertEqual((p.pc, p.s, p.trace.admissions), (0x815A, 0x01BF, 247))
        self.assertEqual([(t, phase) for t, phase, _, _ in p.changes],
                         [(1, 0), (63, 1), (155, 2), (247, 3), (247, 4)])
        self.assertEqual(p.delays, ([2] * 31 + [8, 2] * 3) * 2 + [2] * 31)
        self.assertEqual([p.word(i) for i in range(0x300, 0x400, 2)], [0x7FFF] * 128)
        self.assertEqual([p.word(i) for i in range(0x400, 0x500, 2)], middle)
        p.run(0x00815A, stop=(0x00811B,))
        self.assertEqual((p.byte(0x50), p.byte(0x58)), (0, 4))

    def test_room_optional_moving_effect_precedes_the_periodic_request(self):
        seed = 0x8A95
        for stage in (0, 7):
            for phase in range(5):
                for clock in range(4):
                    for free in (0, 1, 2):
                        p = self.probe(d=0x0D18, x=3, y=9)
                        self.fill(p, 0x1818 + 32 * free, 0x1D18, 32)
                        for at, value in ((0x1FAE, stage), (0x58, phase), (0x1F72, 1),
                                          (0x09CC, clock), (0x0D4E, 1), (0x0D29, 0x77)):
                            p.put(at, value)
                        p.put(0x0D1D, 512, 2)
                        p.put(0x0D20, 768, 2)
                        p.put(0x09D6, seed, 2)
                        p.run(0x3FE22A, limit=1800)
                        optional = bool(stage and phase < 3)
                        moving = bool(optional and clock == 0 and free)
                        self.assertEqual(0x3FE2FC in p.trace, optional)
                        self.assertEqual(p.trace.count(0x02D859), 1 + int(optional and not clock))
                        self.assertEqual(p.trace.count(0x04BE35), 5 if moving else 3)
                        self.assertEqual(p.word(0x09D6), 0x53C1 if moving else 0x97A8)
                        self.assertEqual((p.m, p.ix, p.d, p.db, p.y), (8, 8, 0x0D18, 6, 9))
                        self.assertEqual((p.byte(0x09A2), p.byte(0x09D3)), (0x26, 2))
                        self.assertEqual(p.byte(0x0D4E), (16, 14, 12, 10, 10)[phase])
                        if moving:
                            self.assertEqual((p.word(0x1822), p.byte(0x1824)), (0x8009, 0x40))
                            self.assertEqual((p.word(0x181D), p.word(0x1820)), (522, 768))
                            self.assertLess(p.trace.index(0x3FE344), p.trace.index(0x07FE09))
                        radius = (8, 16, 24, 32, 32)[phase] if stage else 64
                        mask = 2 * radius - 1
                        ax, ay = (0x6E, 0xC1) if moving else (0x11, 0xA8)
                        xy = 513 - radius + (ax & mask), 769 - radius + (ay & mask)
                        self.assertEqual((p.word(0), p.word(2), p.word(4)), (*xy, 0x0508))
                        if free > int(moving):
                            slot = 0x1818 + 32 * int(moving)
                            self.assertEqual((p.word(slot + 10), p.byte(slot + 22)), (0x0502, 8))
                            self.assertEqual((p.word(slot + 5), p.word(slot + 8)), xy)
                        else:
                            self.assertNotIn(0x04D6B9, p.trace)

    def test_room_countdown_zero_wrap_and_exact_status_five_bypass_both_effects(self):
        for count in (0, 1, 2, 128):
            p = self.probe(d=0x0D18)
            p.put(0x58, 2)
            p.put(0x1FAE, 7)
            p.put(0x1F72, 1)
            p.put(0x09CC, 1)
            p.put(0x09D6, 0xF0AA, 2)
            p.put(0x0D4E, count)
            p.run(0x3FE22A)
            self.assertEqual(p.byte(0x0D4E), 12 if count == 1 else (count - 1) & 255)
            self.assertEqual(p.trace.count(0x04BE35), 3 if count == 1 else 0)
            self.assertEqual(p.byte(0x09A2), 0x23 if count == 1 else 0)
            self.assertEqual(p.byte(0x1818), int(count == 1))
        p = self.probe(d=0x0D18)
        p.put(0x58, 5)
        p.put(0x1FAE, 7)
        p.put(0x0D4E, 1)
        p.run(0x3FE22A)
        self.assertNotIn(0x3FE2FC, p.trace)
        self.assertNotIn(0x3FE34A, p.trace)
        self.assertEqual((p.byte(0x0D1B), p.byte(0x0D4C), p.byte(0x0D4E), p.byte(0x09A2)), (4, 1, 1, 0x29))

    def test_room_moving_effect_sign_magnitude_and_zero_velocity_asymmetry(self):
        for facing, lifetime in ((0, 33), (0x40, 32)):
            p = self.probe(d=0x0D18)
            p.put(0x0D1D, 129, 2)
            p.put(0x0D20, 120, 2)
            p.put(0x0D29, 0x13 | facing)
            p.put(0x09D6, 0x8A95, 2)
            p.run(0x3FE2FC)
            self.assertEqual((p.word(0x181D), p.word(0x1820), p.byte(0x1824)), (139, 120, facing))
            self.assertEqual(p.word(0x09D6), 0xDD11)
            for tick in range(1, lifetime + 1):
                p.run(0x00DB07)
                self.assertIn(0x01F4DE, p.trace)
                self.assertEqual(p.byte(0x1818), int(tick < lifetime))
                self.assertEqual(p.word(0x1820), 120 - 2 * tick)
                distance = tick * 192 - 3 * tick * (tick - 1)
                self.assertEqual((p.word(0x181D) << 8) | p.byte(0x181C),
                                 (139 << 8) + (-distance if facing else distance))
                if tick == 32:
                    self.assertEqual(p.word(0x1832), 0xFFFA if facing else 0)
            self.assertIn(0x01F568, p.trace)
        p = self.probe(d=0x0D18)
        p.put(0x09D6, 0xF0AA, 2)
        p.put(0x0D1D, 1, 2)
        p.put(0x0D20, 2, 2)
        p.run(0x3FE2FC)
        self.assertEqual((p.word(0x181D), p.word(0x1820)), (0xFFF4, 0xFFFB))
        self.assertEqual(p.p & (N | V | Z | C), N)

    def test_room_phase_two_mask_excludes_the_central_sixteen_offsets(self):
        xs, ys = set(), set()
        for seed in range(128):
            p = self.probe(d=0x0D18)
            p.put(0x1F72, 1)
            p.put(0x1FAE, 7)
            p.put(0x58, 2)
            p.put(0x0D4E, 1)
            p.put(0x09D6, seed, 2)
            p.put(0x0D1D, 100, 2)
            p.put(0x0D20, 120, 2)
            p.run(0x3FE34A)
            self.assertEqual((p.byte(0x0D4E), p.word(0x1822)), (12, 0x0502))
            xs.add(p.word(0x181D) - 100)
            ys.add(p.word(0x1820) - 120)
        offsets = set(range(-23, -7)) | set(range(9, 25))
        self.assertEqual((xs, ys), (offsets, offsets))


if __name__ == "__main__":
    unittest.main()

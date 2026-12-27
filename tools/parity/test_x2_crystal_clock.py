"""X2 USA charged Crystal Hunter. From a stationary pad release to the last alternating gate.

Stage 12 uses the foreground, selector, task boundaries and queue stubs in
test_x2_crab_rematch. The shorter route starts at a prepared primary slot.
Neither timing is a count of rendered frames or NMI deliveries.
"""

from hashlib import sha256
import json
import os
from struct import unpack
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game
from native_probe import M, X
from test_x2_bank01_special import SHOT, projectile
from test_x2_boss_victory import clear_queues
from test_x2_crab_rematch import play, select, start, world


RELEASE = 191
OPPORTUNITIES = 664
SECONDARY = 0x0B48
SENTINEL = 0x0CC8


def _row(p, t, admitted, advances):
    phase = p.byte(SHOT + 1)
    timer = p.byte(SHOT + 0x3C)
    return [t, int(admitted), advances, int(bool(p.byte(SHOT))),
            timer if phase == 2 else 0, timer if phase == 4 else 0,
            p.byte(0x1F32), int(phase == 12), int(not p.byte(0x0A46)), int(not p.byte(0x1F2B))]


def _pools(p, *, both=False):
    p.d = 0
    p.p |= M | X
    clear_queues(p)
    p.put(0x1F38, 0)
    p.run(0xCEAB, stop={0xCF10 if both else 0xCECA}, limit=23000)


def _buffers(p):
    return tuple(bytes(p.byte(base + i) for i in range(448)) for base in (0x7FC640, 0x7FC840))


def _warp_row(p, i, first, second):
    # Compare the final word of each buffer separately from the first 223.
    prefix = sha256(first[:-2] + second[:-2]).digest()
    return [i, p.byte(SHOT + 0x3C) if p.byte(SHOT + 1) == 2 else 0, p.byte(SHOT + 0x39),
            p.word(SHOT + 0x37), p.word(SHOT + 0x3A), int.from_bytes(first[-2:], "little"),
            int.from_bytes(second[-2:], "little"), *unpack("<8i", prefix)]


def warp_rows(image, camera, *, capture=None):
    p = projectile(image, 0x10)
    p.put(0x1E60, camera, 2)
    _pools(p)
    rows = []
    for i in range(1, 181):
        _pools(p)
        first, second = _buffers(p)
        if capture is not None:
            capture(i, p, first, second)
        rows.append(_warp_row(p, i, first, second))
    return rows


def clock_rows(image):
    """Only $98D6 and the paired pool passes. Compare against the pad route below."""
    p = projectile(image, 0x10)
    rows = []
    advances = 0
    for t in range(OPPORTUNITIES):
        p.d = 0
        p.p |= M | X
        p.run(0x98D6, stop={0x98EE, 0x9947})
        admitted = p.pc == 0x98EE
        if admitted:
            advances += 1
            _pools(p)
        rows.append(_row(p, t, admitted, advances))
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class CrystalClock(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_stage_twelve_pad_release_reaches_the_complete_slowdown_and_cleanup(self):
        p = select(self.image)
        p.put(0x1FD0, 2)  # Supply arms before loading CP0. No shot, timer or status injection.
        start(p)
        rows, buffers = [], []
        advances = 0
        for t in range(RELEASE + OPPORTUNITIES):
            prev = p.word(0x09D6), p.byte(0x09CC)
            play(p, 0x10 if t == 40 else 0x4000 if 50 <= t <= 190 else 0)
            if t == 40:
                self.assertEqual((p.byte(0x0A0B), p.word(0x1FBA)), (2, 0x5C00))
            if t == 50:
                self.assertEqual((p.byte(SHOT + 10), p.word(0x1FBA)), (7, 0x5B00))
            if t == 96:
                self.assertEqual(p.word(SHOT), 0)
            if t in (70, 130, 190):
                self.assertEqual((p.byte(0x0A2F), p.byte(0x0A30)), (t - 50, {70: 4, 130: 6, 190: 8}[t]))
                self.assertEqual((p.byte(SECONDARY), p.byte(SECONDARY + 10)), (255, 1))
            if t < RELEASE:
                continue
            r = t - RELEASE
            if r == 0:
                self.assertEqual(world(p), (128, 943, 0, 768))
                self.assertEqual((p.byte(SHOT + 10), p.word(SHOT), p.word(0x1FBA)), (16, 0x0681, 0x5900))
                self.assertEqual((p.word(SECONDARY), p.byte(0x0A30), p.byte(0x09CC)), (0, 0, 192))
                self.assertLess(p.trace.index(0x019CEE), p.trace.index(0x2AC193))
            step = 0xCE73 in p.trace
            self.assertEqual(step, not (181 <= r <= 661 and r & 1))
            if step:
                advances += 1
                self.assertIn(0x08CB42, p.trace)
                self.assertEqual(p.byte(0x09CC), (prev[1] + 1) & 255)
                # The primary sees the old lock, the secondary and camera see its replacement.
                primary = 0xD0C2 if 2 <= r <= 180 else 0xD0A0
                secondary = 0xD124 if 1 <= r <= 179 else 0xD107
                self.assertEqual([i for i in p.trace if i in (0xD0A0, 0xD0C2, 0xCEBD, 0xD107, 0xD124)],
                                 [primary, 0xCEBD, secondary])
                self.assertEqual(0xCE7E in p.trace, not (2 <= r <= 180))
                self.assertEqual(0xCF26 in p.trace, not (1 <= r <= 179))
                if r in (1, 180):
                    write = 0x019D20 if r == 1 else 0x019EC2
                    self.assertLess(p.trace.index(primary), p.trace.index(write))
                    self.assertLess(p.trace.index(write), p.trace.index(0xCEBD))
            else:
                self.assertIn(0x98EB, p.trace)
                self.assertNotIn(0x08CB42, p.trace)
                self.assertEqual((p.word(0x09D6), p.byte(0x09CC)), prev)
            self.assertEqual([p.byte(a) for a in range(0x1F25, 0x1F2C)], [int(1 <= r <= 179)] * 7)
            # This ownership counter is the capture's playerLock. It outlives the movement hold.
            self.assertEqual(p.byte(0x0A55), int(1 <= r <= 661))
            if 1 <= r <= 180:
                self.assertEqual(p.word(0x1E60), 768)
                buffers.append(_warp_row(p, r, *_buffers(p)))
            rows.append(_row(p, r, step, advances))
        self.assertEqual(buffers, warp_rows(self.image, 768))
        self.assertEqual(rows, clock_rows(self.image))
        self.assertEqual(rows[0], [0, 1, 1, 1, 0, 0, 0, 0, 1, 1])
        self.assertEqual(rows[1], [1, 1, 2, 1, 179, 0, 0, 0, 0, 0])
        self.assertEqual(rows[180], [180, 1, 181, 1, 0, 240, 128, 0, 1, 1])
        self.assertEqual(rows[181], [181, 0, 181, 1, 0, 240, 129, 0, 1, 1])
        self.assertEqual(rows[660], [660, 1, 421, 1, 0, 0, 224, 1, 1, 1])
        self.assertEqual(rows[661], [661, 0, 421, 1, 0, 0, 225, 1, 1, 1])
        self.assertEqual(rows[662], [662, 1, 422, 0, 0, 0, 0, 0, 1, 1])
        self.assertEqual((p.byte(0x09CC), p.word(SHOT), rows[-1][2]), (102, 0, 423))

    def test_prepared_anchor_reproduces_the_historical_capture_in_both_buffers(self):
        receipt = json.loads((ROOT / "docs/parity/x2-crystal-hunter/native-warp.json").read_text())
        self.assertEqual((receipt["core"], len(receipt["rows"])), ("BSNESv115+", 180))

        def check(i, p, first, second):
            row = receipt["rows"][i - 1]
            self.assertEqual((row["slot"], row["cameraY"]), (SHOT, 784))
            for name, words in (("first", first), ("second", second)):
                self.assertEqual(sha256(words).hexdigest().upper(), row[name + "Sha256"])
            self.assertEqual([p.byte(0x0952 + x) for x in range(10)], row["hdma"])
            self.assertEqual([p.byte(0x08D1 + x) for x in range(7)], row["header"])
            self.assertEqual([p.byte(0x1F25 + x) for x in range(7)], row["freeze"])
            values = (p.byte(SHOT + 1), p.byte(SHOT + 60), p.byte(0x0A55), p.byte(0x1F32),
                      p.byte(SHOT + 57), p.word(SHOT + 55), p.word(SHOT + 58))
            self.assertEqual(values, tuple(row[key] for key in
                             ("routine", "timer", "playerLock", "gate", "parity", "pulseClock", "spreadClock")))

        warp_rows(self.image, 784, capture=check)

    def test_backward_move_keeps_the_high_byte_at_the_stage_twelve_anchor(self):
        def check(i, p, first, second):
            if i == 65:
                self.assertEqual(unpack("<3H", first[-6:]), (759, 768, 768))
            if i == 66:
                self.assertEqual(p.trace.count(0x019DD0), 220)
                self.assertEqual(p.trace.count(0x019DB8), 448)
                self.assertEqual([v for addr, v in p.writes if addr == 0x7FC9FE], [0, 247])
                self.assertEqual([v for addr, v in p.writes if addr == 0x7FC9FF], [3])
                self.assertEqual(unpack("<2H", second[-4:]), (759, 1015))
                self.assertEqual((p.byte(0x08D1), p.word(0x0953)), (1, 0xC840))

        warp_rows(self.image, 768, capture=check)

    def test_same_pass_gate_changes_select_both_variants_of_the_twelve_slot_scan(self):
        # Synthetic occupied $0B48 records. ID 1, phase 1, no HP requests
        # teardown at $2A:C193 when dispatched. Duplicate positive records
        # distinguish display-only from hidden, with $0CC8 just outside.
        for late in (0, 1):
            with self.subTest(late=late):
                p = projectile(self.image, 0x10)
                p.put(0x1F35, late)
                _pools(p, both=True)
                for a in (0x0B48, 0x0B68, 0x0B88, 0x0CA8, SENTINEL):
                    p.put(a, 1 if a in (0x0B68, 0x0B88) else 255)
                    p.put(a + 1, 1)
                    p.put(a + 10, 1)
                    p.put(a + 14, 128 if a == 0x0B68 else 0)
                    p.put(a + 18, 2)
                reread = 0xCF03 if late else 0xCEBD
                watched = (0xD0A0, 0xD0C2, 0xCEBD, 0xCF03, 0xD107, 0xD124, 0x2AC193, 0xD859)
                _pools(p, both=True)
                self.assertEqual([i for i in p.trace if i in watched],
                                 [0xD0A0, reread, 0xD124, 0x2AC193, 0xD859, 0x2AC193])
                self.assertEqual((p.word(0x0B48), p.word(0x0CA8), p.word(SENTINEL)), (0, 0, 511))
                self.assertEqual((p.word(0x0B68), p.word(0x0B88)), (257, 257))
                self.assertEqual((p.byte(0x0B76), p.byte(0x0B96), p.word(0x0780)), (129, 0, 0x0B68))
                self.assertEqual(p.trace.count(0xD12C), 12)

                p.put(SHOT + 0x3C, 1)  # Prepared last build. The long route runs every build.
                _pools(p, both=True)
                self.assertEqual([i for i in p.trace if i in watched],
                                 [0xD0C2, reread, 0xD107, 0x2AC193, 0x2AC193])
                self.assertEqual((p.word(0x0B68), p.word(0x0B88), p.word(SENTINEL)), (0, 0, 511))
                self.assertEqual(p.trace.count(0xD10F), 12)


if __name__ == "__main__":
    unittest.main()

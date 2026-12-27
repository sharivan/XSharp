"""X3 USA. Drill Waying shaft growth, ordered hits and projectile release.

Use the original foreground and one real marker at a time. Start directly
in the ordinary projectile then enemy sweeps with a fixed camera. There
is no active player or hazard logic outside those two sweeps. The weapon
records and the slot reservation used to reverse the order are supplied.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from test_x3_bank01_pickups import foreground


BASE = 0x0D18
FIRST, SECOND, SHAFT = 0x1318, 0x1358, 0x1398
SLOTS = range(FIRST, 0x1518, 64)


def locations(image):
    stream = placements.decode_directory(image, placements.DIRECTORIES["X3"])
    for stage, (_, _, records) in enumerate(stream[:15]):
        base = None
        for event in records:
            if event.kind != 3 or event.selector != 43:
                continue
            if base is None:
                base = foreground(image, stage, stage)
            p = deepcopy(base)
            for addr, value in ((BASE, 1), (BASE + 5, event.x), (BASE + 8, event.y),
                                (BASE + 10, event.selector), (0x1E5D, event.x - 128), (0x1E60, event.y - 112)):
                p.put(addr, value, 2)
            if event.parameter:
                raise ValueError("Unexpected Drill Waying subtype")
            yield stage, event, p


def step(p, tick):
    for a in (0xA4, 0xE8, 0xEA, 0xEC):
        p.put(a, 0, 2)
    p.put(0x09CB, tick)
    p.put(0x09CC, tick)
    p.d = 0
    p.run(0x00D9B1, stop=(0x00D9D8,), limit=16000)


def arm(p, hub, column, slot):
    """Pre-position two independent, overlapping eligible weapon records."""
    for off, value in ((0, 0x0201), (5, p.word(hub + 5)), (8, p.word(hub + 8)), (26, 0x0600), (32, 0xB7FB)):
        p.put(slot + off, value, 2)
    p.put(slot + 10, column)
    p.put(slot + 17, 0x44)


def start(p, earlier):
    """Temporarily occupy the first slot for a higher-address hub."""
    if earlier:
        p.put(FIRST, 0x0200, 2)
        for s in (SECOND, SHAFT):
            p.put(s + 4, 64)
            p.put(s + 7, 192)
    step(p, 0)
    if earlier:
        p.put(FIRST, 0, 2)
    step(p, 1)
    step(p, 2)
    hub, bit = (SECOND, FIRST) if earlier else (FIRST, SECOND)
    if (p.word(BASE + 62), p.word(hub + 62), p.word(bit + 62), p.word(SHAFT + 62)) != (hub, bit, hub, hub):
        raise ValueError("Unexpected links")
    if (p.byte(hub + 39), p.byte(hub + 40), p.word(SHAFT + 32)) != (15, 2, 0xD31F):
        raise ValueError("Unexpected hub health, damage row or shaft pointer")
    return hub, bit


def release_rows(image):
    """Rows relative to the lethal sweep, for comparison with the managed slot fixture.

    Use stage 7 marker 10 at (1520,2224). A bit at the lower address is
    initialized one sweep later. Shift both hits by lag (0 or 1) to sample
    the spin on either side of that boundary. Compare integer Y relative to
    the initial hub center while the bit is present. A released slot has no
    comparable position. Extra keys describe native-only observations.
    """
    stage, event, base = next(locations(image))
    if (stage, event.index, event.x, event.y) != (7, 10, 1520, 2224):
        raise ValueError("Unexpected first Drill Waying placement")
    for earlier in (False, True):
        for lag in (0, 1):
            p = deepcopy(base)
            hub, bit = start(p, earlier)
            home = p.word(hub + 8)
            for tick in range(3, 103 + lag):
                k = tick - 4 - lag
                if k == -1:
                    arm(p, hub, 0, 0x10D8)
                    arm(p, hub, 2, 0x1118)
                step(p, tick)
                if k < -1:
                    continue
                trace = p.trace
                held = bool(p.word(bit))
                yield dict(earlier=int(earlier), lag=lag, t=k, hp=p.byte(hub + 39) & 127,
                           bitY=p.word(bit + 8) - home if held else None,
                           bodyHeld=int(bool(p.word(BASE))), hubHeld=int(bool(p.word(hub))),
                           bitHeld=int(held), shaftHeld=int(bool(p.word(SHAFT))),
                           free=sum(p.word(s) == 0 for s in SLOTS),
                           first=p.word(0x10D8), second=p.word(0x1118),
                           status=p.byte(BASE + 59), bitState=p.word(bit + 1),
                           redraw=trace.count(0x08C757), released=trace.count(0x02D933),
                           order=tuple(pc for pc in trace if pc in (0x08C392, 0x08C73C, 0x08C461, 0x08C47F)))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA image")
class X3DrillShaft(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_all_thirteen_markers_stop_on_the_original_foreground(self):
        rows = []
        for stage, marker, p in locations(self.image):
            hub, bit = start(p, False)
            self.assertEqual((p.word(hub + 8), p.word(SHAFT + 8)), (marker.y - 5, marker.y - 64))
            started, contact, locked = [], [], []
            reloads = []
            for tick in range(3, 56):
                step(p, tick)
                if 0x08C58C in p.trace:
                    started.append(tick)
                if 0x08C69C in p.trace:
                    contact.append((tick, marker.y - p.word(bit + 8)))
                if 0x08C5C0 in p.trace:
                    self.assertLess(p.trace.index(0x08C530), p.trace.index(0x08C5C0))
                    self.assertLess(p.trace.index(0x08C534), p.trace.index(0x08C5C0))
                    self.assertLess(p.trace.index(0x08C538), p.trace.index(0x08C5C0))
                    reloads.append(tick)
                if 0x08C5D0 in p.trace:
                    locked.append(tick)
                if locked and tick > locked[0]:
                    self.assertIn(0x08C595, p.trace)
                    self.assertNotIn(0x08C5A8, p.trace)
                descriptor = max(0, len(reloads) - 1)
                self.assertEqual(p.word(SHAFT + 32), 0xD31F + 10 * descriptor)
                self.assertEqual(p.byte(SHAFT + 57), len(reloads) - bool(locked))
            self.assertEqual(started, [28])
            (hit, distance), = contact
            self.assertEqual(distance, 45 + 4 * (hit - 33))
            self.assertEqual(reloads, list(range(31, hit + 8, 4)))
            self.assertEqual(locked, [hit + 8])
            self.assertEqual((p.word(SHAFT + 2), p.byte(SHAFT + 53)), (0x0204, 2))
            rows.append((stage, marker.index, hit, p.byte(SHAFT + 57)))
        self.assertEqual(rows, [
            (7, 10, 33, 2), (7, 28, 37, 3), (7, 62, 41, 4), (7, 64, 45, 5), (7, 83, 33, 2),
            (8, 21, 41, 4), (8, 23, 41, 4), (8, 28, 41, 4),
            (9, 50, 41, 4), (9, 51, 41, 4), (9, 53, 41, 4),
            (10, 88, 41, 4), (10, 91, 45, 5),
        ])

    def test_empty_collision_control_reads_two_words_beyond_the_nine_descriptors(self):
        _, _, p = next(locations(self.image))
        # Supply zero WRAM as collision attributes. The tile map and ROM are unchanged.
        p.put(0x09C2, 0x7F6000, 3)
        seen = []
        for tick in range(78):
            step(p, tick)
            self.assertNotIn(0x08C69C, p.trace)
            if 0x08C5C0 in p.trace:
                seen.append((tick, p.byte(SHAFT + 57), p.word(SHAFT + 32)))
            if tick == 75:
                self.assertIn(0x08C5B8, p.trace)
                self.assertNotIn(0x08C5C0, p.trace)
                self.assertEqual((p.byte(SHAFT + 57), p.word(SHAFT + 32)), (11, 0x0409))
        self.assertEqual(seen, [(31 + 4 * i, i + 1, 0xD31F + 10 * i) for i in range(9)]
                         + [(67, 10, 0), (71, 11, 0x0409)])

    def test_two_weapon_rows_and_held_bit_in_both_slot_orders(self):
        count = 0
        for row in release_rows(self.image):
            count += 1
            earlier, lag, t = row["earlier"], row["lag"], row["t"]
            self.assertEqual(row["hp"], 12 if t < 0 else 0)
            if t <= 0:
                self.assertEqual((row["first"], row["second"]), (0x0801, 0x0201 if t == -1 else 0x0601))
            if t == 0:
                expected = ((0x08C47F,) if lag else ()) + (0x08C392,) if earlier else (0x08C392, 0x08C73C, 0x08C461)
                self.assertEqual(row["order"], expected)
            elif t == 1:
                self.assertEqual(row["order"], (0x08C73C, 0x08C461) if earlier else ())
            if earlier <= t < 97:
                self.assertEqual(row["bitState"], 4)
            if 0 <= t < 97:
                self.assertEqual(row["bitY"], -2 * lag)
            self.assertEqual(row["bodyHeld"], int(t < 96))
            self.assertEqual(row["hubHeld"], int(t < 97))
            self.assertEqual(row["bitHeld"], int(t < 97))
            self.assertEqual(row["shaftHeld"], int(t < 98))
            self.assertEqual(row["free"], 5 if t < 97 else 7 if t == 97 else 8)
            self.assertEqual(row["released"], 2 if t == 97 else int(t == 98))
            if 1 <= t < 96:
                left = 97 - t
                self.assertEqual(row["status"], int(left % (2 if left >= 32 else 4 if left >= 16 else 8) == 0))
            if t >= 96:
                self.assertEqual(row["status"], 2)
            if t in (1, 2, 3):
                self.assertEqual(row["redraw"], 3 if t == 2 else 0)
        self.assertEqual(count, 400)

    def test_spin_control_and_natural_expiry_use_a_different_retirement_role(self):
        _, _, base = next(locations(self.image))
        for earlier in (False, True):
            p = deepcopy(base)
            hub, bit = start(p, earlier)
            spin, exit_paths = [], []
            for t in range(3, 93):
                step(p, t)
                if 0x08C47F in p.trace:
                    spin.append(t)
                if 0x08C523 in p.trace:
                    exit_paths.append((t, p.word(bit + 1)))
                if 0x08C362 in p.trace:
                    exit_paths.append((t, p.word(bit)))
            self.assertEqual(spin, list(range(4 + earlier, 28 + earlier, 3)))
            self.assertEqual(exit_paths, [(88 + earlier, 0x0404), (89 + earlier, 0)])
            self.assertEqual((p.byte(hub + 39), p.byte(BASE + 59)), (15, 0))


if __name__ == "__main__":
    unittest.main()

"""X2 USA Maverick Hunter assignment and arrival probes."""

from copy import deepcopy
from functools import lru_cache
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_layouts import GAMES, pointer_rows
import native_map_programs as maps
from native_placements import DIRECTORIES, decode_directory
from native_probe import M, X, Probe
from test_x2_bank01_buster import SHOT
from test_x2_bank01_pickups import foreground


BODY = 0x0D18
SMALL = 0x1818
# Stage, original $36 index, Agile loader selector, released camera limits, map recipe pointer.
ROWS = (
    (1, 116, 16, (3328, 3840, 512, 512), 0xE168),
    (2, 69, 9, (2304, 2816, 1024, 1024), 0xE1CA),
    (4, 54, 6, (1024, 2560, 1024, 1024), 0xE273),
    (5, 96, 9, (3584, 5632, 1536, 1536), 0xE331),
    (6, 44, 9, (1536, 2304, 512, 512), 0xE869),
    (7, 28, 5, (0, 1280, 4608, 4608), 0xE543),
    (8, 95, 3, (2560, 3840, 512, 512), 0xE8EF),
)
# Intercept command services. Do not emulate an audio device or read any payload.
COMMANDS = {pc: lambda cpu: None for pc in (0x849D, 0x8457, 0x8465, 0x84FB)}


@lru_cache(maxsize=8)
def _room(image, stage):
    p = foreground(image, stage)
    actor = next(e for e in decode_directory(image, DIRECTORIES["X2"])[stage][2]
                 if (e.kind, e.selector) == (3, 0x36))
    row = pointer_rows(image, GAMES["X2"])[stage]
    p.put(0x09C5, row[3], 3)
    p.put(0x1FEC, row[3] >> 16)
    x, y = (int.from_bytes(read(image, base + 4 * stage, 2), "little") for base in (0x06CF71, 0x06CF73))
    for a, value in ((BODY + 5, actor.x), (BODY + 8, actor.y), (0x1E5D, x), (0x1E60, y),
                     (0x09DD, x + 48), (0x09E0, y + 176)):
        p.put(a, value, 2)
    p.put(0x09FF, 16)
    p.put(BODY, 1)
    p.put(BODY + 10, 0x36)
    return p


def room(image, stage, selector=0, *, seen=False, previous=3):
    """Admit the original placement. Supply an assignment and a previous resource selector."""
    p = deepcopy(_room(image, stage))
    p.put(0x1FD6 + selector, stage | (32 if seen else 0))
    p.put(0x1F18, previous)
    return p


def tick(p, t):
    """One regular enemy scan. Consume player requests before it, with no free movement between."""
    p.d = 0
    p.p |= M | X
    if p.byte(0x0A7B) & 128:
        p.run(0x089428, limit=10000)
    p.put(0x09CC, t & 255)
    for a in (0xA4, 0xE9, 0xEA, 0x09D3, 0x1F38):
        p.put(a, 0)
    p.run(0xD1C1, hooks=COMMANDS, limit=30000)


def close(p):
    """Run the terminal dialogue step and retire its slot, omitting elapsed reader time."""
    p.d = SMALL
    p.p |= M | X
    p.put(SMALL + 26, 40, 2)
    p.run(0x02E642, limit=2000)
    p.run(0x02E6B6, limit=2000)
    if p.byte(SMALL) or p.byte(0x1F3F) & 128:
        raise ValueError("Dialogue still pending")


def active(image, stage=1, *, previous=3):
    p = room(image, stage, previous=previous)
    for t in range(220):
        if t == 1:
            p.put(0x40, 0)
        tick(p, t)
        if p.byte(0x1F3F) & 128:
            close(p)
        if p.byte(BODY + 1) == 2:
            return p
    raise ValueError("No combat release")


def fire(p, *, hp=1, dx=0, raised=0):
    """Prepare the first action with a Buster centered three pixels below the integer origin."""
    p.put(BODY + 8, p.word(BODY + 8) - raised, 2)
    x, y = p.word(BODY + 5) + dx, p.word(BODY + 8) + 3
    p.put(BODY + 39, hp)
    p.put(0x09DD, x - 25, 2)
    p.put(0x09E0, y + 6, 2)
    for a, value in ((0x09E9, 64), (0x0A0D, 1), (0x0A0F, 64), (0x09D9, 2), (0x0A03, 4),
                     (0x1E58, 1), (0x1F44, 2), (SHOT, 1), (SHOT + 10, 0), (SHOT + 60, 2)):
        p.put(a, value)
    p.d = 0
    p.p |= M | X
    p.run(0xCEAB, stop={0xCEE4}, limit=5000)
    if (p.word(SHOT + 5), p.word(SHOT + 8), p.byte(SHOT + 48)) != (x, y, 0):
        raise ValueError("Unexpected shot position or gate")



def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank04Hunters(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_every_original_hunter_location_and_four_admission_outcomes(self):
        directories = decode_directory(self.image, DIRECTORIES["X2"])
        found = [(stage, e.index) for stage, row in enumerate(directories)
                 for e in row[2] if (e.kind, e.selector) == (3, 0x36)]
        self.assertEqual(found, [(stage, i) for stage, i, *_ in ROWS])
        for stage, _, base, *_ in ROWS:
            for selector, child in enumerate((None, 0x56, 0x5A, None)):
                p = room(self.image, stage)
                # Include defeated bits and duplicate assignments to check priority and masking.
                for i in range(3):
                    p.put(0x1FD6 + i, (stage | 0xC0) if i >= selector else 0)
                tick(p, 0)
                if selector == 3:
                    self.assertEqual((p.byte(BODY), p.byte(0x40), p.byte(0x1F18)), (0, 0, 3))
                    self.assertLess(p.trace.index(0x08DCDD), p.trace.index(0x00DB5C))
                    continue
                self.assertEqual((p.byte(BODY + 55), p.byte(0x1F18), p.word(0x40), p.word(0x42)),
                                 (3, base + selector, 0x0101, 0xAD38))
                tick(p, 1)
                self.assertNotIn(0x04BE69, p.trace)
                self.assertEqual(p.byte(BODY + 2), 2)
                p.put(0x40, 0)
                p.d = BODY
                p.run(0x04B793)
                if child:
                    self.assertEqual((p.word(BODY + 56), p.word(BODY + 74), p.byte(BODY + 1)),
                                     (BODY + 64, child, 8))
                    p.run(0x04B793)
                    self.assertEqual(p.byte(BODY + 1), 8)
                    p.put(BODY + 64, 0)
                    p.run(0x04B793)
                    self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 2), p.byte(BODY + 51)), (4, 10, 1))
                    p.run(0x04B793, hooks=COMMANDS)
                    self.assertEqual((p.byte(SMALL + 6), p.byte(0x1F3F)), (44 + selector, 129))
                else:
                    self.assertEqual((p.word(BODY + 56), p.byte(BODY + 1), p.byte(BODY + 2)), (0, 0, 4))

    def test_pending_resource_and_slot_pressure_are_distinct_retries(self):
        p = room(self.image, 1)
        tick(p, 0)
        p.put(0x40, 0)
        p.put(0x1FD6, 0)
        p.d = BODY
        p.run(0x04B793, stop={0x04B7F6})
        self.assertEqual((p.x, p.ix), (254, 8))
        p.put(0x1FD8, 1)
        for d in range(BODY + 64, SHOT, 64):
            p.put(d, 1)
        p.run(0x04B793)
        self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 2), p.word(BODY + 56)), (0, 2, 0))
        p.put(SHOT - 64, 0)
        p.run(0x04B793)
        self.assertEqual((p.byte(BODY + 1), p.word(BODY + 56), p.word(SHOT - 54)), (8, SHOT - 64, 0x5A))
        self.assertEqual((p.byte(0x1F18), p.ix), (16, 8))

    def test_agile_loader_with_immediate_decode_and_queue_drain_per_poll(self):
        p = room(self.image, 1)
        tick(p, 0)
        p.d = 0
        p.p &= ~(M | X)
        p.run(0x8085, stop={0x809F})
        p.p |= M | X
        original, polls = p.byte, []

        def post(addr):
            if addr == 0x0609CE and p.trace[-1] == 0x8100:
                polls.append((original(0x40), original(0x98), original(0xA4), original(0x1F38)))
                p.put(0x09CE, 1)
                p.put(0xA4, 0)
                p.put(0x1F38, 0)
            return original(addr)

        p.byte = post
        try:
            p.run(0x80F8, stop={0xADC6}, limit=185000)
        finally:
            p.byte = original
        self.assertEqual(polls, [(1, 0, 0, 0), (2, 73, 0, 0)] + [(2, 73, 8, 32)] * 7 +
                         [(2, 90, 0, 0), (2, 90, 16, 17)])
        self.assertEqual((p.trace.count(0xB25E), p.trace.count(0xAE17), p.byte(0x40), p.db), (2, 2, 0, 6))
        tick(p, 1)
        self.assertEqual((p.byte(BODY + 2), p.byte(0x7F8349)), (4, 0x29))

    def test_landing_mute_window_dialogue_and_unsigned_health_fill(self):
        for stage, _, base, *_ in ROWS:
            p = room(self.image, stage)
            extra = int(stage in (5, 7))
            land, fill = 38 + extra, 145 + extra
            changes = {}
            for t in range(fill + 67):
                if t == 1:
                    p.put(0x40, 0)
                tick(p, t)
                changes.setdefault(p.byte(BODY + 2), t)
                if t == 2:
                    x, y = p.word(0x1E5D), p.word(0x1E60)
                    self.assertEqual((p.word(BODY + 5), p.word(BODY + 8), p.byte(BODY + 51),
                                      p.byte(0x1F18), p.word(0x1F1F)), (x + 208, y, 20, base, BODY))
                    self.assertEqual([p.word(BODY + k + 10) for k in (64, 128)], [0x0236, 0x0136])
                    self.assertEqual([p.word(0x7FD000 + i) for i in range(0, 256, 2)], [y] * 128)
                if 3 <= t <= land:
                    self.assertEqual(p.trace.count(0x08CD5E), int(t > 22))
                    self.assertIn(0x00D919, p.trace)
                if t == land:
                    self.assertEqual((p.word(BODY + 8) - p.word(0x1E60), p.byte(BODY + 7)),
                                     (177, 192) if extra else (161, 128))
                    self.assertEqual((p.word(0x7FD000 + p.byte(BODY + 16)), p.byte(BODY + 51)), (65535, 32))
                if t == land + 32:
                    self.assertEqual((p.byte(0x1FD6), p.byte(SMALL + 6), p.byte(0x1F3F)), (stage | 32, 26, 129))
                    close(p)
                if t >= fill:
                    hp = min(32, (t - fill) // 2)
                    self.assertEqual(p.byte(BODY + 39), hp | (128 if hp else 0))
            self.assertEqual(changes, {2: 0, 4: 1, 6: 2, 8: land, 10: land + 32, 12: land + 33,
                                       14: fill - 28, 16: fill, 0: fill + 66})
            self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 3), p.byte(0x0A7B)), (2, 0, 128))

    def test_seen_bit_message_busy_and_allocation_failure_at_the_first_dialogue(self):
        for seen, free in ((True, True), (False, True), (False, False)):
            p = room(self.image, 1, seen=seen)
            for t in range(71):
                if t == 1:
                    p.put(0x40, 0)
                if not free and t == 70:
                    for d in range(SMALL, 0x1D18, 32):
                        p.put(d, 0x0100, 2)
                tick(p, t)
            self.assertEqual((0x02E7B4 in p.trace, p.byte(BODY + 2), p.byte(0x1FD6)),
                             (not seen, 12 if seen else 10, 33))
            self.assertEqual(p.byte(0x1F3F), 0 if seen else 129 if free else 1)
            tick(p, 71)
            self.assertEqual(p.byte(BODY + 2), 10 if free and not seen else 12)

    def test_buster_miss_survival_and_lethal_tail_split_before_body_contact(self):
        initial = active(self.image)
        for hp, dx, result, row, timer in ((1, -78, 1, 7, 0), (32, 0, 159, 5, 60), (1, 0, 128, 7, 0)):
            p = deepcopy(initial)
            fire(p, hp=hp, dx=dx)
            tick(p, 0)
            lethal = result == 128
            calls = [0x04B91B, 0x04B923, 0x08D79A, 0x08DA9B, 0x08DB28, 0x08D752, 0x08CD5E, 0xD859]
            contact = [] if dx else [0x08DA9B]
            tail = [0x08DB28, 0x08CD5E] if lethal else [0x08D752, 0x08CD5E, 0xD859]
            self.assertEqual([pc for pc in p.trace if pc in calls], calls[:3] + contact + tail)
            self.assertEqual((p.byte(BODY + 39), p.byte(BODY + 40), p.byte(BODY + 53)), (result, row, timer))
            self.assertEqual((p.byte(BODY + 1), p.byte(BODY + 2), p.byte(0x1F1D)),
                             (4, 0, 4) if lethal else (2, 6, 0))
            self.assertEqual(p.byte(0x1FD6), 33)

    def test_lethal_normal_and_raised_trajectories_rejoin_at_the_dialogue(self):
        for stage, previous, raised, first, left in ((1, 3, 0, 61, 86), (5, 7, 40, 65, 92)):
            p = active(self.image, stage, previous=previous)
            fire(p, raised=raised)
            for t in range(left + 36):
                if t == left + 34:
                    p.put(0x40, 0)
                tick(p, t)
                self.assertEqual(p.byte(0x1FD6), stage | (32 if not t else 192))
                self.assertEqual(p.byte(0x1F36), 0)
                if t == 1:
                    self.assertEqual((p.byte(BODY + 51), p.byte(0x0A7B), p.word(0x1F25)), (60, 152, 0x101))
                if t == 2:
                    self.assertEqual((p.byte(0x09DA), p.byte(0x0A46)), (24, 1))
                if t == 60:
                    self.assertEqual((p.byte(BODY + 2), p.byte(BODY + 51)), (2, 1))
                if t == 61:
                    self.assertEqual((p.byte(0x0A7B), p.word(0x1F25), p.byte(BODY + 2)), (158, 0, 4 if raised else 6))
                    self.assertLess(p.trace.index(0x08DC9C), p.trace.index(0x08DCDD))
                if t == 62:
                    self.assertEqual((p.byte(0x09DA), p.byte(0x09DB)), (30, 4))
                if first >= t > 61:
                    self.assertLess(p.trace.index(0xD919), p.trace.index(0x08CD5E))
                if t == first:
                    self.assertEqual((p.byte(BODY + 2), p.byte(SMALL + 6), p.byte(0x1F3F)), (6, 27, 129))
                    self.assertEqual(p.trace.index(0x02E7B4) < p.trace.index(0x04BCBA), bool(raised))
                    close(p)
                if t == first + 1:
                    self.assertEqual((p.byte(BODY + 2), p.word(BODY + 28), p.byte(BODY + 16)), (8, 2048, 0))
                    self.assertEqual([p.word(BODY + k + 10) for k in (64, 128)], [0x0236, 0x0136])
                if t == left - 1:
                    self.assertEqual((p.byte(BODY + 14), p.byte(BODY + 2)), (0, 8))
                    self.assertIn(0x00DA02, p.trace)
                if t == left:
                    self.assertEqual((p.byte(BODY + 2), p.byte(BODY + 51)), (10, 32))
                    self.assertEqual(p.word(0x7FD000 + p.byte(BODY + 16)), 65535)
                    self.assertNotIn(0x00DA02, p.trace)
                    self.assertNotIn(0x04BA91, p.trace)
                if t == left + 32:
                    self.assertEqual((p.byte(BODY + 2), p.byte(SMALL + 6), p.byte(0x1F3F)), (12, 47, 129))
                    close(p)
                if t == left + 33:
                    self.assertEqual((p.byte(BODY + 2), p.byte(0x1F18), p.byte(0x40)), (14, previous, 1))
                if t == left + 34:
                    self.assertEqual((p.byte(BODY + 1), p.byte(0x1F1D), p.byte(0x0A7B)), (6, 0, 128))
                    self.assertIn(0x2AA800, p.trace)
            self.assertEqual((p.byte(BODY), p.byte(0x1F21), p.byte(0x09DA), p.byte(0x09DB)), (0, 4, 0, 2))

    def test_negative_message_sign_and_resource_pending_delay_independent_phases(self):
        p = room(self.image, 1)
        p.d = BODY
        p.put(BODY + 1, 4)
        p.put(0x1F3F, 129)
        for step in (6, 12):
            p.put(BODY + 2, step)
            p.run(0x04B793, hooks=COMMANDS)
            self.assertEqual((p.byte(BODY + 2), p.byte(0x40)), (step, 0))
            self.assertEqual(0x08C673 in p.trace, step == 6)
        p.put(0x1F3F, 1)
        p.put(BODY + 55, 7)
        p.run(0x04B793, hooks=COMMANDS)
        self.assertEqual((p.byte(BODY + 2), p.byte(0x40), p.byte(0x1F18)), (14, 1, 7))
        p.run(0x04B793, hooks=COMMANDS)
        self.assertEqual(p.byte(BODY + 1), 4)
        self.assertNotIn(0x08DD02, p.trace)
        self.assertNotIn(0x2AA800, p.trace)

    def test_seven_exit_lock_sets_and_all_fifty_seven_ordered_map_writes(self):
        counts = []
        for stage, _, _, target, recipe in ROWS:
            p = room(self.image, stage)
            p.put(0x1F1D, 4)
            p.put(0x0A08, 1)
            p.put(BODY + 1, 4)
            p.put(BODY + 2, 14)
            p.d = BODY
            p.run(0x04B793, hooks=COMMANDS, limit=15000)
            self.assertEqual((p.byte(BODY + 1), p.byte(0x1F1D), p.byte(0x0A08)), (6, 0, 0))
            self.assertEqual(tuple(p.word(a) for a in (0x1E6E, 0x1E70, 0x1E78, 0x1E7E)), target)
            self.assertEqual((p.word(0x20), p.db, p.m, p.ix, p.d), (recipe, 6, 8, 8, BODY))
            self.assertLess(p.trace.index(0x08DD02), p.trace.index(0x2AA800))
            layer, _, strips = maps.program(self.image, 0x040000 | recipe)
            self.assertEqual(layer, 1)
            _, grid = maps.fixture(self.image, "X2", stage, layer)
            writes = maps.project(self.image, "X2", layer, strips, grid, (0, 0))
            self.assertEqual([(a, v) for a, v in p.writes if 0x7E2800 <= a < 0x7EA600], writes)
            counts.append(p.trace.count(0x2AA8C4))
        self.assertEqual(counts, [6, 6, 9, 12, 9, 6, 9])
        p = self.probe(BODY)
        p.run(0x04BDFE)
        self.assertNotIn(0x2AA800, p.trace)


if __name__ == "__main__":
    unittest.main()

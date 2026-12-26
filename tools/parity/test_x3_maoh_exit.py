"""X3 USA. Fixed slot and stage-zero victory after Maoh the Giant.

The primary test continues the lethal-hit fixture with a standing player and
empty effect slots. Use separate actor and text contexts on one WRAM image.
A grant at the scheduler starts the next text admission after the actor pass.
This does not time NMI, PPU output or a complete stage.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x3_background_defeat import background_timeline, prepare_body
from test_x3_boss_defeat import BODY, advance, player_visit
from test_x3_boot_tail import Retired


FIXED, WINDOW = 0x0CC8, 0x1818
RETIRE = 894


def last_maoh_visit(image, *, previous=0):
    """Boundary control. Enter just the final body countdown with one left."""
    p = prepare_body(image, 0x50)
    for a, v in ((FIXED, previous), (BODY + 1, 4), (BODY + 59, 4), (BODY + 57, 1)):
        p.put(a, v)
    advance(p, RETIRE)
    if 0x02EB11 not in p.trace:
        raise ValueError("Expected fixed slot decrement")
    return p


def begin(p, *, full=False, checkpoint=0):
    """Supply a held player at floor height, a fixed camera and drained lists."""
    p.d = 0
    p.s = p.word(0x068067)
    p.run(0x008016, stop=(0x008047,), limit=6000)
    for a in range(WINDOW, 0x1D18, 32):
        # The earlier body fixture counted requests without running these slots.
        # Use zeroed records or occupied headers at the intervention point.
        for i in range(0, 32, 2):
            p.put(a + i, 0, 2)
        if full:
            p.put(a, 1)
    for a, v in ((0x0066, p.word(0x06806D)), (0x00A4, 0), (0x10D8, 0), (0x09D6, 0x8A95),
                 (0x09E0, 375), (0x09DA, 0x041E), (0x1E66, 6784), (0x1E68, 6784),
                 (0x1E6C, 256), (0x1E6A, 256), (0x1E6E, 6784), (0x1E70, 6784),
                 (0x1E78, 256), (0x1E7E, 256), (0x0A37, 0xFA80)):
        p.put(a, v, 2)
    for a, v in ((0x50, 0), (0x1F38, 0), (0x1FB5, checkpoint), (0x1FB3, 0),
                 (0x0A03, 4), (0x09F6, 64), (0x1F18, 6)):
        p.put(a, v)
    return p


def next_owner(p, step, *, with_player=True):
    """Drain the two copied NMI queues and run the fixed slot before any player."""
    p.d = 0
    for a in (0x09D3, *range(0xE8, 0xEE)):
        p.put(a, 0)
    if p.word(0xA4):
        p.run(0x7E2239, stop=(0x7E22CC,), limit=2000)
    if p.word(0xA4) or p.byte(0x1F38):
        raise ValueError("Undrained transfer list")
    p.put(0x09CC, RETIRE + step)
    p.run(0x00D976, stop=(0x00D98F if with_player else 0x00D983,), limit=6000)


class MaohText(Probe):
    """Grant each scan. The first admission follows the pass posting slot $30."""

    isolated = 0x30

    def __init__(self, owner, delay, between=None):
        super().__init__(owner.image, db=6)
        self._ram = owner._ram
        self.admissions = 0
        self.delay = delay
        self.between = between

    def byte(self, addr):
        if self.pc == 0x008106 and addr & 0xFFFF == 0x09CE:
            if self.admissions and self.between:
                self.between()
            elif not self.between:
                self.put(0x09CC, self.admissions)
                self.put(0xA5, 0)
            self.put(0x0A0E, 0x80 if self.admissions >= self.delay else 0, 2)
            self.admissions += 1
            return 1
        return super().byte(addr)


def maoh_exit(p, *, full=False, delay=0):
    """Continue a supplied t=894 snapshot. Return relative visits, t=895 is step 1.

    Give the text task a held mapped bit 7 after 'delay' grants. The exhausted
    control occupies every effect slot and omits their updates. At step 24 the
    first slot becomes available again, testing the absence of a retry.
    """
    owner_sites = (0x03AF0E, 0x03AF7D, 0x03AFA8, 0x03BAEE, 0x03A9C0,
                   0x03A9D6, 0x03A9FA, 0x03AFB3, 0x0481E1)
    window_sites = (0x02F9FA, 0x02FA12, 0x02FA2E, 0x02FB10, 0x02FB21, 0x02FB52, 0x02FB9D)
    result = dict(owner=[], window=[], actions=[], images=[], fall=[], rise=[], requests=[], counts=[])
    step = 0

    def visit():
        nonlocal step
        step += 1
        if full and step == 24:
            p.put(WINDOW, 0, 2)
        next_owner(p, step)
        result["owner"].extend((step, pc) for pc in owner_sites if pc in p.trace)
        if 0x03AFB3 in p.trace:
            if not p.trace.index(0x03AFB6) < p.trace.index(0x048000) < p.trace.index(0x0481E1):
                raise ValueError("Expected victory request on the publication visit")
            if 0x049D12 in p.trace or p.word(0x09DA) != 0x1A or p.byte(0xD2) != 4:
                raise ValueError("Expected a pending victory before the stage check")
        elif 0x0481E1 in p.trace or p.word(0x09DA) != 0x041E:
            raise ValueError("Player left the hold early")
        action = p.byte(FIXED + 2)
        if not result["actions"] or action != result["actions"][-1][1]:
            result["actions"].append((step, action, p.byte(FIXED + 60)))
        if step <= 23 or action in (10, 12, 14):
            result["images"].append((step, p.byte(FIXED + 23) & 127,
                                     p.byte(FIXED + 19), p.byte(FIXED + 15)))
        if 0x03AF73 in p.trace:
            result["fall"].append((step, p.word(FIXED + 8), p.byte(FIXED + 43) & 4))
        if 0x03A9EE in p.trace:
            result["rise"].append((step, p.word(FIXED + 8), p.byte(FIXED + 14)))
        if 0x02FCC8 in p.trace:
            result["requests"].append((step, p.byte(8), 0x02FCCE in p.trace, p.byte(0x1F3F)))
        if not full:
            p.d = 0
            p.run(0x00DA16, stop=(0x00DA23,), limit=6000)
            result["window"].extend((step, pc) for pc in window_sites if pc in p.trace)
        counts = p.byte(0x1F45), p.byte(0x1F4F)
        if not result["counts"] or counts != result["counts"][-1][1:]:
            result["counts"].append((step, *counts))

    while not p.byte(0x1F36) and not p.byte(0x60) and step < 150:
        visit()
    if p.byte(0x60):
        result["post"] = (step, p.byte(0x1F46), p.word(0x60), p.word(0x62), p.word(WINDOW + 26))
        q = MaohText(p, delay, visit)
        q.run(0x0080FB, stop=Retired(q), limit=180000)
        result["retired"] = (step, q.admissions, q.pc, q.s, q.d, q.db, q.m, q.ix, q.byte(0x60),
                             q.trace.count(0x00E921), q.trace.count(0x00E78C), q.word(0x68) + q.y)
    for _ in range(150):
        if p.byte(0x1F36):
            break
        visit()
    else:
        raise ValueError("Fixed owner failed to release")
    p.d = 0
    p.run(0x009C5D)
    result["victory"] = (step, p.byte(FIXED), p.byte(0x1F36), p.byte(0xD2), p.word(0xD6),
                         player_visit(p), 0x049D12 in p.trace)
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3MaohExitTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def check_exit(self, r, resume):
        self.assertEqual(r["actions"], [(1, 2, 7), (15, 4, 0), (23, 6, 60), (resume, 8, 60),
                                        (resume + 60, 10, 0), (resume + 68, 12, 0), (resume + 84, 14, 0)])
        self.assertEqual(r["owner"], [(1, 0x03AF0E), (15, 0x03AF7D), (23, 0x03AFA8), (resume, 0x03BAEE),
                                      (resume + 60, 0x03A9C0), (resume + 68, 0x03A9D6),
                                      (resume + 84, 0x03A9FA), (resume + 85, 0x03AFB3),
                                      (resume + 85, 0x0481E1)])
        self.assertEqual(r["fall"], [(t, y, 4 if t == 15 else 0) for t, y in
                                    enumerate((309, 319, 330, 341, 351, 362, 375), 9)])
        self.assertEqual(r["images"][14:23], [(15, 61, 2, 0), (16, 61, 1, 0), (17, 66, 1, 0), (18, 65, 1, 0),
                                               (19, 64, 1, 0), (20, 63, 1, 0), (21, 62, 1, 0),
                                               (22, 0, 255, 128), (23, 0, 8, 0)])
        self.assertEqual([row[1:] for row in r["images"][23:32]],
                         [(i, 1, 0) for i in range(62, 67)] + [(61, 2, 0), (61, 1, 0),
                                                                (61, 255, 128), (60, 255, 128)])
        # Height on landing is 375 + 20/256. At Y=215 the submission
        # clears +$0E. The next visit still integrates before testing it.
        self.assertEqual(r["rise"], [(resume + 68 + i, (375 * 256 + 20 - 2726 * i) // 256,
                                       129 if i < 15 else 0) for i in range(1, 17)])
        self.assertEqual(r["victory"], (resume + 85, 0, 1, 8, 480, 0x041A, True))

    def test_body_then_fixed_owner_text_stack_and_player_share_the_latch(self):
        states = []
        lethal = background_timeline(self.image, 0x50, inspect=states.append)
        self.assertEqual(lethal["end"], (RETIRE, 255, 255, 0, 0))
        p, = states
        self.assertEqual((p.word(FIXED), p.byte(FIXED + 2), p.byte(FIXED + 10), p.word(0x09DA)),
                         (0x06FF, 0, 1, 0x041E))
        r = maoh_exit(begin(p))
        self.check_exit(r, 390)
        self.assertEqual(r["requests"], [(23, 60, True, 128)])
        self.assertEqual(r["window"], [(23, 0x02F9FA), (24, 0x02FA12), (25, 0x02FA2E), (122, 0x02FB10),
                                       (356, 0x02FB21), (389, 0x02FB52), (390, 0x02FB9D)])
        self.assertEqual(r["post"], (122, 60, 0x0101, 0xE624, 0x2060))
        self.assertEqual(r["retired"], (355, 234, 0x811B, 0x01FF, 0, 6, 8, 8, 0, 190, 4, 0xE5C0))
        self.assertEqual(r["counts"], [(1, 127, 127), (23, 127, 128), (25, 128, 128)])
        self.assertEqual(RETIRE + r["victory"][0], 1369)

    def test_full_effect_pool_advances_once_and_does_not_retry_after_release(self):
        p = begin(last_maoh_visit(self.image), full=True)
        r = maoh_exit(p, full=True)
        self.check_exit(r, 24)
        self.assertEqual(r["requests"], [(23, 60, False, 0)])
        self.assertEqual((p.word(WINDOW), p.byte(0x60), p.byte(0x1F3F)), (0, 0, 0))
        self.assertNotIn("post", r)
        self.assertEqual(RETIRE + r["victory"][0], 1003)

    def test_fixed_activation_depends_on_old_byte_even_in_the_gated_pass(self):
        for before, after, gated, first in ((0, 255, 0, True), (0, 255, 1, True), (1, 0, 0, False),
                                             (2, 1, 0, True), (2, 1, 1, False)):
            with self.subTest(previous=before, gated=gated):
                p = last_maoh_visit(self.image, previous=before)
                self.assertEqual((p.byte(FIXED), p.byte(FIXED + 1), p.byte(FIXED + 10)), (after, 6, 1))
                p.put(0x1F27, gated)
                p.d = 0
                p.run(0x00D976, stop=(0x00D983,), limit=3000)
                self.assertEqual((0x03AEF9 in p.trace, p.byte(FIXED + 2)), (first, 2 if first else 0))
                self.assertEqual(0x00DA4E in p.trace, bool(gated))

    def test_center_boundary_switches_side_and_mirrors_direction_into_player(self):
        base = begin(last_maoh_visit(self.image))
        for dx in (32, 127, 128, 224):
            p = deepcopy(base)
            p.put(0x09DD, 6784 + dx, 2)
            p.put(0x0A41, 0xA2)
            right = dx >= 128
            for step in range(1, 24):
                next_owner(p, step, with_player=False)
                self.assertEqual(p.word(FIXED + 5), 6784 + dx + (-48 if right else 48))
                self.assertEqual(p.byte(FIXED + 17) & 64, 64 if right else 0)
                self.assertEqual(0x04C0F7 in p.trace, 9 <= step <= 15)
                if step == 1:
                    self.assertEqual((p.byte(FIXED + 22), p.word(FIXED + 49), p.word(FIXED + 32)),
                                     (0x4A, 0xD6A8, 0xB40E))
                    self.assertEqual((p.word(FIXED + 8), p.word(FIXED + 28)), (224, 0xF55A))
                if step == 15:
                    self.assertEqual((p.word(FIXED + 8), p.byte(FIXED + 7)), (375, 20))
            self.assertEqual((p.byte(0x0A41), p.byte(FIXED + 67), p.byte(FIXED + 60)),
                             (0xA2 if right else 0xE2, 0x50, 60))

    def test_failed_request_with_preexisting_busy_latch_and_talking_gate(self):
        p = begin(last_maoh_visit(self.image), full=True)
        for i in range(1, 23):
            next_owner(p, i, with_player=False)
        p.put(0x1F3F, 0x81)
        next_owner(p, 23, with_player=False)
        self.assertEqual((p.byte(FIXED + 2), p.byte(0x1F3F)), (6, 0x80))
        self.assertNotIn(0x02FCCE, p.trace)
        for selector, pause, marker, tick in ((0, 0, 0, False), (1, 0, 0, True), (2, 0, 0, False),
                                              (1, 1, 0, False), (1, 1, 128, True), (0, 0, 128, True)):
            q = deepcopy(p)
            q.put(0x1F50, selector | pause << 8, 2)
            q.put(FIXED + 15, marker)
            next_owner(q, 24, with_player=False)
            self.assertEqual((q.byte(FIXED + 2), q.byte(FIXED + 19), 0x04B94A in q.trace),
                             (6, 8 - int(tick), tick))
        p.put(0x1F3F, 0x7F)
        next_owner(p, 24, with_player=False)
        self.assertEqual(p.byte(FIXED + 2), 8)

    def test_window_release_counters_with_zero_and_nonzero_checkpoints(self):
        for checkpoint in (0, 1, 2):
            p = Probe(self.image, db=6, d=WINDOW)
            p.put(0x1FB5, checkpoint)
            p.put(0x1F3F, 0x80)
            p.put(0x1F45, 128)
            p.put(0x1F4F, 128)
            p.put(WINDOW, 0x0101, 2)
            p.put(WINDOW + 2, 4)
            p.put(WINDOW + 26, 64, 2)
            p.run(0x02F9E3)
            self.assertEqual((p.byte(WINDOW + 2), p.word(WINDOW + 26), p.byte(0x1F3F)), (6, 63, 0))
            value = 127 if checkpoint else 128
            self.assertEqual((p.byte(0x1F45), p.byte(0x1F4F)), (value, value))
            self.assertEqual(0x02FB92 in p.trace, bool(checkpoint))

    def test_text_poll_uses_current_held_bit_and_not_the_new_press(self):
        # Isolate task $30 on its own stack. The real scheduler still
        # performs every delay decrement, stack save and return.
        for delay in (240, 1000):
            p = Probe(self.image, db=6, a=0x3C)
            p.put(0x66, p.word(0x06806D), 2)
            p.put(0x0A12, 0x80)
            p.run(0x00E97B)
            q = MaohText(p, delay)
            if delay == 240:
                q.run(0x0080FB, stop=Retired(q), limit=180000)
                self.assertEqual((q.admissions, q.trace.count(0x00E78C), q.word(0x1F50), q.byte(0x60)),
                                 (424, 4, 0x0100, 0))
            else:
                q.run(0x0080FB, stop=(0x00E7A9,), limit=100000)
                self.assertEqual((q.admissions, q.word(0x1F50), q.byte(0x60), q.byte(0x0A0E)),
                                 (193, 0x0101, 3, 0))
                self.assertIn(0x00E792, q.trace)
                self.assertNotIn(0x00E7B4, q.trace)


if __name__ == "__main__":
    unittest.main()

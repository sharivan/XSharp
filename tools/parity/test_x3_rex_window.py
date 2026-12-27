"""Stage 0A X3 USA. REX-2000 and fixed scene $0C in the early actor scan.

The short controls use the original approach and fixed landing, then isolate
the two window attempts, visibility, parent poll and scripted release.
--complete keeps the one-pixel camera input and advances whole actor passes.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_bank01_pickups import foreground
from test_x3_bank03_successors import FIXED, setup_jobs, drain, geometry, MaohText, Retired
from test_x3_rex_events import marker, sweep, BODY, TIMERS


COMPLETE = __name__ == "__main__" and "--complete" in sys.argv
if COMPLETE:
    sys.argv.remove("--complete")


def delivered(image):
    """Reuse the original event 45 and sweep through its t108 handoff."""
    p = foreground(image, 10, 10)
    setup_jobs(p)
    p._ram.update(marker(image)._ram)
    p.put(0x4210, 0x82)
    for t in range(109):
        sweep(p, t)
    if (p.word(FIXED), p.word(FIXED + 12), p.word(BODY), p.byte(0x0A7B)) != (0x0CFF, BODY, 0x0201, 158):
        raise ValueError("Unexpected scene handoff")
    # Supply scroll bounds and initial player setup. Keep the actual request.
    for a, v in ((0x09D6, 0x8A95), (0x09FA, 2576), (0x09FC, 671), (0x0A37, 0xFA80),
                 (0x1E6E, 2304), (0x1E70, 2656), (0x1E66, 2304), (0x1E68, 2656),
                 (0x1E60, 512), (0x1E6A, 512), (0x1E6C, 512), (0x1E78, 512), (0x1E7E, 512)):
        p.put(a, v, 2)
    p.put(0x1F18, 9)
    p.put(0x09F6, 64)
    p.put(0x1FB2, 1)
    p.d = 0x09D8
    p.run(0x04A63C)
    p.a = 0x50
    p.run(0x04B8F4)
    p.d = 0
    p.put(0x09DA, 0x041E, 2)
    return p


def visit(p, t, *, owner=False):
    p.put(0x09CB, t & 255)
    drain(p, t)
    p.put(0x1E7A, p.word(0x1E5D), 2)
    p.put(0x1E5D, min(2656, 2432 + t), 2)
    if owner:
        p.run(0x00DA4E if p.byte(0x1F27) else 0x00DA3B, limit=11000)
    else:
        p.run(0x00D957, limit=26000)


def to_landing(initial):
    p = deepcopy(initial)
    for t in range(109, 133):
        visit(p, t)
    if (p.byte(FIXED + 2), p.byte(FIXED + 15), p.word(FIXED + 60)) != (4, 128, 1800):
        raise ValueError("Expected the landing marker")
    return p


def reserve(p):
    for addr in range(0x1818, 0x1D18, 32):
        p.put(addr, 1)


def dormant(landed):
    """No effect passes here. Deny the first child and force prior visibility clear."""
    p = deepcopy(landed)
    reserve(p)
    for t in range(133, 138):
        if t == 137:
            p.put(FIXED + 14, 0)
        visit(p, t, owner=True)
    if (p.byte(FIXED + 2), p.word(FIXED + 5), p.word(FIXED + 60), p.byte(0x1F27)) != (12, 3000, 1852, 0):
        raise ValueError("Unexpected transition to the link poll")
    return p


def time_to_release(initial):
    """Replay all actor passes to the last fixed poll before the one-to-zero write.

    Supply one pixel of camera motion up to the original right bound and the
    same mapped confirm input as the other stage text tests. Do not suppress
    projectile slots or activate movement on behalf of the player.
    """
    p = deepcopy(initial)
    t = 108
    jobs, changes, counts = [], [], []
    previous = None

    def advance():
        nonlocal t, previous
        t += 1
        visit(p, t)
        state = (p.byte(FIXED + 2), p.byte(0x1F3F), p.byte(0x1F27))
        if state != previous:
            changes.append((t, *state))
            previous = state
        if 0x3CB4B9 in p.trace:
            counts.append((t, p.byte(0x1F58), p.trace.count(0x3CB4B9)))
        if 109 <= t <= 581 and 0x3CCA25 in p.trace:
            raise ValueError("A restricted scan advanced the ordinary body")
        if t == 582 and not p.trace.index(0x03B176) < p.trace.index(0x3CCA25) < p.trace.index(0x3CB496):
            raise ValueError("Expected the body and timer scans after release")

    while t < 2433:
        advance()
        if p.byte(0x60):
            start = t
            job = MaohText(p, 0, advance)
            job.run(0x0080FB, stop=Retired(job), limit=500000)
            jobs.append((start, t, job.admissions))
    return p, jobs, changes, counts


def poll_results(p, end=2697):
    """Trace only the link and countdown decisions after the last positive poll."""
    rows, exits = {}, []
    for t in range(2434, end + 1):
        visit(p, t)
        if t in (2434, 2435, 2573, 2574, 2695, 2696, 2697):
            rows[t] = (p.word(FIXED + 60), p.byte(FIXED + 2), p.byte(0x1F5F), p.byte(0x1F58), p.word(BODY),
                       tuple(p.byte(a) for a in (BODY + 64, *TIMERS)), p.word(TIMERS[0] + 52),
                       p.word(0x09DA), p.byte(0x0A7B), p.word(0x0A88))
        for pc in (0x03B193, 0x03B1A5, 0x3CB47D, 0x3CB4CD, 0x3CB463, 0x3CB4B9, 0x3CCB74):
            count = p.trace.count(pc)
            if count:
                exits.append((t, pc, count))
    return rows, exits


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class RexWindow(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.initial = delivered(cls.image)
        cls.landed = to_landing(cls.initial)

    def test_the_landing_changes_just_the_low_timer_byte_and_freezes_positive_enemies(self):
        p = deepcopy(self.initial)
        for t in range(109, 134):
            visit(p, t)
            self.assertIn(0x00DCE2, p.trace)
            self.assertNotIn(0x3CCA25, p.trace)
            self.assertEqual([p.word(a + 52) for a in TIMERS], [192] * 3)
            self.assertEqual((p.byte(0x1F27), p.byte(0x1F58)), (1, 9))
            self.assertEqual(p.byte(FIXED + 2), 2 if t < 125 else 4 if t < 133 else 6)
            self.assertEqual(p.word(FIXED + 60), 1800 if t < 133 else 1852)
            self.assertEqual(0x03B133 in p.trace, t == 133)
            if t == 109:
                self.assertLess(p.trace.index(0x03B0FB), p.trace.index(0x048000))
                self.assertLess(p.trace.index(0x048000), p.trace.index(0x00DCE2))
                self.assertEqual(p.trace.count(0x01804A), 1)
                self.assertEqual((geometry(p, FIXED), p.word(FIXED + 28)), ((2733, 512), 0xF55A))
                self.assertEqual((p.word(0x1F4F), p.word(0x1F45), p.word(0x09DA)), (1, 1, 0x041E))
        self.assertEqual((geometry(p, FIXED), p.byte(FIXED + 43), p.byte(FIXED + 67)), ((2733, 679), 4, 80))
        self.assertEqual((p.byte(0x1F3F), p.byte(0x1F4F), p.byte(0x1F45)), (128, 2, 1))

    def test_word_carries_cross_two_neighbor_bytes_only_at_initialization(self):
        p = deepcopy(self.initial)
        p.put(0x1F45, 0xABFF, 2)
        p.put(0x1F4F, 0xCDFF, 2)
        visit(p, 109, owner=True)
        self.assertEqual((p.word(0x1F45), p.word(0x1F4F)), (0xAC00, 0xCE00))
        self.assertEqual((p.pc, p.d, p.m, p.ix, p.db), (0x00DA4D, FIXED, 8, 8, 6))

    def test_an_unavailable_first_window_advances_next_pass_and_never_retries(self):
        for blocked in (False, True):
            p = deepcopy(self.landed)
            free = next(a for a in range(0x1818, 0x1D18, 32) if p.word(a) == 0)
            if blocked:
                reserve(p)
            visit(p, 133, owner=True)
            self.assertIn(0x02FCB1, p.trace)
            self.assertEqual(0x02FCCE in p.trace, not blocked)
            self.assertEqual((p.byte(0x1F3F), p.byte(FIXED + 2)), (0 if blocked else 128, 6))
            if not blocked:
                self.assertEqual((p.byte(free + 10), p.byte(free + 6)), (42, 72))
            else:
                p.put(free, 0)
            visit(p, 134, owner=True)
            self.assertEqual(p.byte(FIXED + 2), 8 if blocked else 6)
            self.assertNotIn(0x02FCB1, p.trace)
            if not blocked:
                p.put(0x1F3F, 0)
                visit(p, 135, owner=True)
            visit(p, 135 if blocked else 136, owner=True)
            self.assertEqual((p.byte(FIXED + 2), p.word(FIXED + 26), p.word(FIXED + 5), p.byte(FIXED + 4)),
                             (10, 376, 2734, 120))
            self.assertEqual([pc for pc in p.trace if pc in (0x02D636, 0x03B15A)],
                             [0x02D636, 0x03B15A, 0x02D636])

    def test_visibility_consumption_and_byte_decrements_leave_fraction_and_neighbors(self):
        p = dormant(self.landed)
        self.assertIn(0x03B165, p.trace)
        self.assertIn(0x04D1EF, p.trace)
        self.assertNotIn(0x03B185, p.trace)
        self.assertEqual((p.byte(FIXED + 4), p.byte(0x0A7B), p.byte(0x1F4F), p.byte(0x1F45)), (104, 128, 0, 0))
        visit(p, 138, owner=True)
        self.assertEqual(p.word(FIXED + 60), 1851)

    def test_the_timer_and_link_are_independent_and_can_signal_on_the_same_call(self):
        seed = dormant(self.landed)
        for count in (0, 1, 2):
            for active in (0, 1):
                p = deepcopy(seed)
                p.put(BODY, active)
                p.put(FIXED + 60, count, 2)
                p.put(0x1F5F, 0xAB)
                p.put(0x1F45, 0xABFF, 2)
                visit(p, 138, owner=True)
                self.assertEqual(0x03B193 in p.trace, count == 1)
                self.assertEqual(0x03B1A5 in p.trace, not active)
                self.assertEqual(p.word(FIXED + 60), max(0, count - 1))
                if active:
                    self.assertEqual((p.byte(FIXED + 2), p.byte(0x1F5F), p.word(0x1F45)),
                                     (12, 2 if count == 1 else 0xAB, 0xABFF))
                else:
                    self.assertEqual((p.byte(FIXED + 2), p.byte(0x1F5F), p.word(0x1F45)), (14, 66, 0xAC00))
                    self.assertEqual((p.byte(0x0A7B), p.word(0x0A88), p.byte(0x1F1D)), (230, 2952, 1))
                    self.assertLess(p.trace.index(0x04D4BF), p.trace.index(0x04D24B))

    def test_request_repeats_until_the_action_is_66_and_can_be_inhibited(self):
        seed = dormant(self.landed)
        for action, mask in ((0x0820, 0), (0x0820, 16), (0x0666, 0)):
            p = deepcopy(seed)
            p.put(BODY, 0)
            p.put(0x0A7B, 0)
            p.put(0x0A7D, mask)
            p.put(0x09DA, action, 2)
            visit(p, 138, owner=True)
            visit(p, 139, owner=True)
            self.assertEqual((p.byte(FIXED + 2), 0x04D24B in p.trace), (14, action != 0x0666))
            self.assertEqual((p.byte(0x1F1D), p.byte(0x1F4F)),
                             (0, 0) if mask else (1, 1) if action == 0x0666 else (2, 2))
            self.assertEqual((p.byte(0x0A7B), p.word(0x0A88)), (0, 0) if mask else (230, 2952))
            self.assertNotIn(0x02FCB1, p.trace)

    def test_exact_action_and_step_open_the_second_window_then_a_prior_zero_hides_the_rise(self):
        seed = dormant(self.landed)
        for blocked in (False, True):
            p = deepcopy(seed)
            p.put(BODY, 0)
            p.put(0x09DA, 0x0866, 2)
            if not blocked:
                p.put(0x1CF8, 0, 2)
            visit(p, 138, owner=True)
            visit(p, 139, owner=True)
            self.assertIn(0x02FCB1, p.trace)
            self.assertEqual(0x02FCCE in p.trace, not blocked)
            self.assertEqual((p.byte(FIXED + 2), p.byte(0x1F3F)), (16, 0 if blocked else 128))
            if not blocked:
                self.assertEqual((p.byte(0x1D02), p.byte(0x1CFE)), (42, 73))
            # Artificial release without advancing a child, camera X=2572.
            p.put(0x1F3F, 0)
            for t in range(140, 152):
                visit(p, t, owner=True)
                self.assertNotIn(0x02FCB1, p.trace)
                self.assertEqual(0x03B1FD in p.trace, t == 141)
                self.assertEqual(0x03A9FA in p.trace, t == 150)
                self.assertEqual(0x03B20F in p.trace, t == 151)
                self.assertEqual(p.word(FIXED + 8), 679 if t < 150 else 668)
            self.assertIn(0x04D169, p.trace)
            self.assertEqual((p.word(FIXED), p.byte(0x1F45), p.byte(0x1F1D), p.byte(0x0A7B)),
                             (0x0C00, 0, 0, 128))
            self.assertEqual(p.byte(0x1F4F), 0 if blocked else 1)

    def test_one_remaining_visit_retires_the_three_writers_before_their_next_decrement(self):
        # Synthetic last-count control. Use the actual fixed handoff and
        # original companion slots, then align only the two timer families.
        seed = dormant(self.landed)
        seed.put(0x1F58, 3)
        for slot in TIMERS:
            seed.put(slot + 52, 140, 2)
            seed.put(slot + 54, 3)
        for a in range(0x1818, 0x1D18, 32):
            seed.put(a, 0)
        for count in (0, 1):
            p = deepcopy(seed)
            p.put(FIXED + 60, count, 2)
            visit(p, 138)
            ordered = (0x03B193, 0x3CCB47, 0x3CB47D, 0x3CB4CD, 0x3CB496)
            self.assertEqual([pc for pc in p.trace if pc in ordered],
                             [0x03B193, 0x3CCB47, 0x3CB47D] + [0x3CB4CD] * 3 if count else
                             [0x3CCB47] + [0x3CB496] * 3)
            self.assertEqual([p.word(slot) for slot in (BODY + 64, *TIMERS)], [0x0401 if count else 0x0201] * 4)
            self.assertEqual([p.word(slot + 52) for slot in TIMERS], [140 if count else 139] * 3)
            visit(p, 139)
            self.assertEqual(p.trace.count(0x3CB463), 4 if count else 0)
            self.assertEqual([p.word(slot) for slot in (BODY + 64, *TIMERS)], [0 if count else 0x0201] * 4)
            self.assertEqual((p.word(BODY), p.byte(0x1F58), p.byte(0x1F5F)), (0x0201, 3, 2 if count else 1))

    if COMPLETE:
        def test_full_actor_passes_reach_expiry_before_the_next_three_timer_publications(self):
            p, jobs, changes, counts = time_to_release(self.initial)
            self.assertEqual(jobs, [(224, 386, 163)])
            self.assertEqual(changes, [(109, 2, 0, 1), (125, 4, 0, 1), (133, 6, 128, 1), (436, 6, 0, 1),
                                       (437, 8, 0, 1), (438, 10, 0, 1), (582, 12, 0, 0)])
            self.assertEqual(counts, [(773 + 300 * i, 8 - i, 3) for i in range(6)])
            self.assertEqual((p.word(FIXED + 60), p.byte(0x1F5F), p.byte(0x1F58)), (1, 1, 3))
            self.assertEqual([p.word(slot + 52) for slot in TIMERS], [140] * 3)

            # Only the control starts the next poll at zero instead of one.
            suppressed = deepcopy(p)
            suppressed.put(FIXED + 60, 0, 2)
            actual, events = poll_results(p)
            self.assertEqual(events, [(2434, 0x03B193, 1), (2434, 0x3CB47D, 1), (2434, 0x3CB4CD, 3),
                                      (2435, 0x3CB463, 4)])
            for t, row in actual.items():
                self.assertEqual(row, (0, 12, 2, 3, 0x0201, (int(t == 2434),) * 4, 140,
                                       0x020E if t <= 2435 else 0x0200, 0, 0))

            control, events = poll_results(suppressed)
            self.assertEqual(events, [(2573, 0x3CB4B9, 3), (2574, 0x3CCB74, 1), (2696, 0x03B1A5, 1),
                                      (2696, 0x3CB47D, 1), (2696, 0x3CB4CD, 3), (2697, 0x3CB463, 4)])
            self.assertEqual(control[2434], (0, 12, 1, 3, 0x0201, (1,) * 4, 139, 0x020E, 0, 0))
            self.assertEqual(control[2435], (0, 12, 1, 3, 0x0201, (1,) * 4, 138, 0x020E, 0, 0))
            self.assertEqual(control[2573], (0, 12, 1, 2, 0x0201, (1,) * 4, 300, 0x0200, 0, 0))
            self.assertEqual(control[2574], (0, 12, 1, 2, 0x0401, (1,) * 4, 299, 0x0200, 158, 0))
            self.assertEqual(control[2695], (0, 12, 0, 2, 0, (1,) * 4, 178, 0x041E, 128, 0))
            self.assertEqual(control[2696], (0, 14, 2, 2, 0, (1,) * 4, 178, 0x0466, 0, 2952))
            self.assertEqual(control[2697], (0, 14, 2, 2, 0, (0,) * 4, 178, 0x0666, 0, 2952))


if __name__ == "__main__":
    unittest.main()

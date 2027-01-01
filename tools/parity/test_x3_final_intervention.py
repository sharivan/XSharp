"""X3 USA stage 0D placement 19 and the two mode $12 continuations.

Ordinary tests start the branch at a supplied near-end timer and isolate the
later waits. Run with --complete for the longer actor and scheduler comparison.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import Probe
from test_x3_bank03_successors import FIXED, MaohText, Retired, at_trigger, drain, effect_pass, geometry, setup_jobs


BODY = 0x0D18
PLAYER = 0x09D8
END = 0x03B867


def actor_pass(p, tick):
    drain(p, tick)
    p.put(0x09CB, tick & 255)
    p.run(0x00D957, stop=(END,), limit=35000)


def fixed_pass(p, *, stop=()):
    """One fixed-slot dispatch only. No body, player or scheduler visits."""
    p.d = FIXED
    p._status(p.p | 0x30)
    p.run(0x03A822, stop=stop, limit=7000)


def staged_body(image, alternate=False):
    """Real column admission and constructor, then a synthetic countdown.

    Low bit 0 suppresses the CPU command at $00:84CA. Supply player X=2779
    already at the requested destination, the pre-publication position of
    the actor and the final visit of its second 90-count timer. Keep the
    fixed slot empty. Resource caches for palette and tile fields are blank.
    """
    p = at_trigger(image, 19, (2560, 1536), (2779, 1695), alternate=65 if alternate else 1)
    for tick in range(3):
        actor_pass(p, tick)
    if (p.word(BODY + 10), p.byte(BODY + 1), p.word(BODY + 32), p.byte(0x1F53), p.word(FIXED)) != (
            100, 1, 0xCF0D, 3, 0):
        raise ValueError("Expected actor $64, its contact record and no fixed owner")
    p.put(0x09DA, 0x0866, 2)
    p.put(BODY + 2, 12)
    p.put(BODY + 52, 1)
    p.put(BODY + 5, 2702, 2)
    p.put(BODY + 8, 1651, 2)
    return p


def record(p, start=0, *, stop_at_window=False, stop_at_pair=False):
    """Stop before $03:B867 in both continuations, or at a comparison boundary.

    The CPU clock counts actor passes, including those between text grants.
    Hold mapped bit 7 only for the text worker. Stop snapshots do not resume
    a partially executed actor pass.
    """
    tick = start - 1
    states, marks, requests, windows, jobs, bursts, pairs = [], [], [], [], [], [], []
    openings, releases = [], []
    previous = None
    sites = (0x03C14D, 0x3FEE05, 0x03B570, 0x03B595, 0x03B5DB, 0x03B5EA, 0x03B5F9,
             0x03B64D, 0x03B660, 0x03B68B, 0x03B6B9, 0x03B6C8, 0x03B6D8, 0x03B6F3,
             0x03B715, 0x03B729, 0x03A9D6, 0x03A9FA, 0x03B747, 0x03B768,
             0x03B77E, 0x03B78A, 0x03B7AE, 0x03B7CA, 0x03B7F3, 0x03B7FF, 0x03B80B,
             0x03B833, 0x03B842, 0x03B852, 0x03B863, 0x3FEE2E, 0x3FEE43, 0x3FEE6F,
             0x3FEE91, 0x3FEECD)
    first_signal = False

    def advance():
        nonlocal tick, previous, first_signal
        tick += 1
        if tick >= 4000:
            raise ValueError("Expected a terminal substate")
        actor_pass(p, tick)
        seen = set(p.trace)
        state = (p.byte(BODY + 2), p.word(FIXED), p.byte(FIXED + 2), p.word(0x09DA), p.byte(0x1F53))
        if state != previous:
            states.append((tick, *state, *geometry(p, PLAYER), *geometry(p, BODY), *geometry(p, FIXED)))
            previous = state
        if 0x3FEECD in seen:
            if first_signal:
                seen.remove(0x3FEECD)
            first_signal = True
        marks.extend((tick, pc) for pc in sorted(seen.intersection(sites), key=p.trace.index))
        if 0x03B5D3 in seen:
            bursts.append((tick, p.trace.count(0x03B5D3), p.trace.count(0x04D6FB),
                           p.trace.count(0x04D6AE), p.byte(0x1F5D)))
        if 0x03B7C2 in seen:
            pairs.append((tick, *geometry(p, FIXED), *geometry(p, BODY), 0x03B7CA in seen))
        requests.extend((tick, addr & 65535, value) for addr, value in p.writes
                        if addr & 65535 in (0x0A7B, 0x1F53) or (addr & 65535 == 0x1F5F and value & 32))
        if 0x03AFBA in seen:
            window, = (s for s in range(0x1818, 0x1D18, 32) if p.byte(s) and p.byte(s + 10) == 42)
            windows.append((tick, p.byte(window + 6), p.byte(0x1F3F)))
            openings.append((tuple(p.byte(window + off) for off in (4, 5, 7, 8)),
                             p.byte(0x1F38), p.byte(window + 2)))
        if 0x02FB52 in seen:
            releases.append((tick, p.byte(0x1F3F)))

    while True:
        advance()
        if p.pc == END or (stop_at_window and p.byte(FIXED) and p.byte(0x1F3F) & 128):
            break
        if stop_at_pair and p.byte(BODY + 2) == 12 and p.byte(BODY + 52) == 1:
            break
        if p.byte(0x60):
            posted = tick
            job = MaohText(p, 0, advance)
            job.run(0x0080FB, stop=Retired(job), limit=500000)
            jobs.append((posted, tick, job.admissions))
    return dict(states=states, marks=marks, requests=requests, windows=windows, jobs=jobs,
                openings=openings, releases=releases, bursts=bursts, pairs=pairs, last=tick)


def walk_to_pair(image):
    """Trigger at X=2032, use the resulting player request for the full approach.

    With supplied camera bounds and command suppression, do not patch an
    intermediate player or body state. Stop at the game pass just before
    $3F:EE05. The two continuations start from copies of that same boundary.
    """
    p = at_trigger(image, 19, (1904, 1536), (2032, 1695), alternate=1)
    p.put(0x1E68, 2560, 2)
    p.put(0x1E70, 2560, 2)
    result = record(p, stop_at_pair=True)
    if (p.byte(BODY + 2), p.byte(BODY + 52), p.byte(0x60), p.word(FIXED)) != (12, 1, 0, 0):
        raise ValueError("Missing publication boundary")
    return p, result


def fork_pair(p, tick, alternate):
    """Exercise the two values of $1FB2 bit 6 starting at the last timer visit."""
    branch = deepcopy(p)
    if alternate:
        branch.put(0x1FB2, branch.byte(0x1FB2) | 64)
    result = record(branch, tick)
    if branch.pc != END:
        raise ValueError("Missing common checkpoint continuation")
    return result


def after_dialogue(image, alternate):
    """Isolate the two waits. Supply integer floor Y and a zero Y fraction."""
    p = Probe(image, db=6)
    setup_jobs(p)
    for a, value in ((FIXED, 0x12FF), (FIXED + 2, 0x26 if alternate else 0x0C),
                     (FIXED + 5, 2683 if alternate else 2611), (FIXED + 8, 1687),
                     (FIXED + 12, BODY), (FIXED + 32, 0xB54D if alternate else 0xB40E),
                     (0x09DA, 0x0866), (0x1E5D, 2560), (0x1E60, 1536),
                     (0x09DD, 2779), (0x09E0, 1695)):
        p.put(a, value, 2)
    for a, value in ((FIXED + 4, 192 if alternate else 200), (FIXED + 14, 0x81),
                     (FIXED + 67, 0x50), (FIXED + 24, 0x30),
                     (FIXED + 22, 0xBA if alternate else 0x4A), (0x1FB2, 65 if alternate else 1)):
        p.put(a, value)
    p.d = FIXED
    p.a = 3 if alternate else 0x87
    p.run(0x04B967)
    return p


def owner_only(p, alternate):
    """Continue a supplied closed window with two extra blocked visits.

    Tick zero leaves the window state. On tick three set the ordinary signal
    or clear the alternate signal. The player and the actor do not advance.
    """
    rows, calls = [], []
    for tick in range(245):
        drain(p, tick)
        if tick <= 3:
            p.put(0x1F53, int((tick == 3) != alternate))
        fixed_pass(p, stop=(END,))
        rows.append((p.byte(FIXED + 2), p.byte(FIXED + 60), *geometry(p, FIXED),
                     p.byte(FIXED + 4), p.byte(0x0A7B), p.byte(0x1F5F)))
        calls.extend((tick, pc) for pc in (0x03B715, 0x03B729, 0x03B768, 0x03B85B, 0x03B863)
                     if pc in p.trace)
        if p.pc == END:
            return rows, calls
    raise ValueError("Expected common transfer")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class InterventionTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_stage_threshold_and_command_separation(self):
        p = at_trigger(self.image, 19, (1904, 1536), (2031, 1695))
        effect_pass(p)
        self.assertIn(0x03C14C, p.trace)
        self.assertEqual((p.byte(BODY), p.byte(0x1818)), (0, 1))
        p.put(0x09DD, 2032, 2)
        effect_pass(p)
        self.assertIn(0x03C14D, p.trace)
        self.assertEqual((p.byte(BODY), *geometry(p, BODY), p.word(BODY + 10)), (1, 1968, 1600, 100))
        self.assertEqual((p.word(0x0A88), p.byte(0x0A7B), p.byte(0x1818)), (2779, 0xE6, 0))
        for selector, command in ((0, 0x31), (64, 0x22)):
            # No low-bit suppression. Stop at the command, before port reads.
            p = Probe(self.image, db=6, d=FIXED)
            p.put(FIXED, 0x12FF, 2)
            p.put(FIXED + 3, 7)
            p.put(0x1FB2, selector)
            p.put(0x0A41, 0x83)
            fixed_pass(p, stop=(0x0084BC,))
            self.assertEqual((p.pc, p.a & 255, p.byte(0x0A41)), (0x0084BC, command, 0xB3))
            self.assertEqual((p.word(FIXED + 2), p.byte(FIXED + 60)), (2, 60))

    def test_trigger_retires_even_when_the_body_pool_is_full(self):
        p = at_trigger(self.image, 19, (1904, 1536), (2032, 1695))
        for a in range(BODY, 0x10D8, 64):
            p.put(a, 1)
        effect_pass(p)
        self.assertEqual(p.trace.count(0x02D8AC), 15)
        self.assertNotIn(0x03C15C, p.trace)
        self.assertEqual((p.word(0x0A88), p.byte(0x0A7B)), (2779, 0xE6))
        self.assertEqual((p.byte(0x1818), p.byte(0x7EFA61)), (0, 0))
        p.put(BODY, 0)
        effect_pass(p)
        self.assertNotIn(0x02D8A7, p.trace)
        self.assertEqual(p.word(BODY), 0)

    def test_ordinary_swing_releases_the_body_then_posts_window_zero(self):
        p = staged_body(self.image)
        result = record(p, stop_at_window=True)
        self.assertEqual(result["bursts"], [(61, 16, 16, 16, 1), (62, 16, 16, 16, 1)])
        self.assertEqual(result["marks"], [
            (0, 0x3FEE05), (1, 0x03B570), (61, 0x03B595), (62, 0x03B5DB), (62, 0x03B5EA),
            (106, 0x03B660), (115, 0x03B64D), (115, 0x3FEE2E),
            *[(t, 0x03B64D) for t in range(116, 121)], (143, 0x03B68B), (184, 0x03B6B9), (184, 0x03B6C8)])
        self.assertEqual([(row[0], row[1], row[3], row[5]) for row in result["states"]], [
            (0, 14, 0, 3), (1, 14, 2, 3), (61, 14, 4, 3), (62, 14, 6, 3),
            (99, 14, 8, 3), (115, 16, 8, 1), (143, 16, 10, 1), (184, 16, 12, 0)])
        self.assertEqual(result["requests"], [(t, 0x1F53, 1) for t in range(115, 121)] + [(184, 0x1F53, 0)])
        self.assertEqual(result["windows"], [(184, 0, 128)])
        self.assertEqual((p.word(FIXED + 12), p.byte(FIXED + 67), p.word(FIXED + 32)), (BODY, 80, 0xB40E))
        self.assertEqual((*geometry(p, FIXED), p.byte(FIXED + 4)), (2611, 1687, 200))

    def test_alternate_overlap_on_eighth_moving_visit_starts_tracking(self):
        p = staged_body(self.image, alternate=True)
        result = record(p, stop_at_window=True)
        self.assertEqual(result["bursts"], [(61, 16, 16, 16, 1), (62, 16, 16, 16, 1)])
        self.assertEqual(result["marks"], [
            (0, 0x3FEE05), (1, 0x03B570), (61, 0x03B595), (62, 0x03B5DB), (62, 0x03B5F9),
            (99, 0x03B77E), (128, 0x03B78A), (156, 0x03B7AE), (164, 0x03B7CA),
            (164, 0x3FEE43), (180, 0x03B7F3), (223, 0x03B7FF), (223, 0x03B80B)])
        self.assertEqual([(row[0], row[1], row[3], row[5]) for row in result["states"]], [
            (0, 18, 0, 3), (1, 18, 2, 3), (61, 18, 4, 3), (62, 18, 26, 3), (99, 18, 28, 3),
            (128, 18, 30, 3), (156, 18, 32, 3), (164, 20, 34, 1), (180, 20, 36, 1), (223, 20, 38, 0)])
        points = ((2673, 1682), (2674, 1677), (2676, 1673), (2677, 1668),
                  (2679, 1664), (2680, 1660), (2682, 1657), (2683, 1653))
        self.assertEqual(result["pairs"], [(t, x, y, 2702, 1651, t == 164)
                                           for t, (x, y) in enumerate(points, 157)])
        self.assertEqual(result["requests"], [(164, 0x1F53, 1), (223, 0x1F53, 0)])
        self.assertEqual(result["windows"], [(223, 1, 128)])
        self.assertEqual((geometry(p, BODY), geometry(p, FIXED)), ((2683, 1679), (2683, 1687)))
        self.assertEqual((p.word(FIXED + 12), p.word(FIXED + 32)), (BODY, 0xB54D))
        self.assertIn(0x03B80E, p.trace)

    def test_closed_window_waits_for_opposite_signals(self):
        p = after_dialogue(self.image, False)
        rows, calls = owner_only(p, False)
        self.assertEqual([row[:2] for row in rows[:4]], [(14, 0)] * 3 + [(16, 30)])
        self.assertEqual(rows[33][:3], (18, 30, 2611))
        self.assertEqual(rows[63][:6], (18, 0, 2655, 1687, 216, 0xE6))
        self.assertEqual(rows[75][:5], (20, 0, 2672, 1687, 120))
        self.assertEqual(rows[83][:4], (22, 0, 2672, 1687))
        self.assertEqual(rows[102], (24, 0, 2672, 1484, 120, 0xB4, 32))
        # No player visit consumes $66/$08 in this control, hence repeated requests.
        self.assertEqual(calls, [(63, 0x03B715), (75, 0x03B729)] + [(t, 0x03B768) for t in range(84, 104)])
        self.assertEqual((len(rows), p.pc), (104, END))
        p = after_dialogue(self.image, True)
        rows, calls = owner_only(p, True)
        self.assertEqual([row[:2] for row in rows[:4]], [(40, 0)] * 3 + [(42, 240)])
        self.assertEqual(rows[242][0:2], (42, 1))
        self.assertEqual(rows[243], (44, 0, 2683, 1687, 192, 0xB4, 32))
        self.assertEqual(calls, [(243, 0x03B85B), (244, 0x03B863)])
        self.assertEqual((len(rows), p.pc), (245, END))

    def test_alternate_real_descriptors_and_touching_edges(self):
        p = Probe(self.image, db=6, d=FIXED)
        self.assertEqual([p.byte(0x06B54D + i) for i in range(4)], [0, 250, 8, 30])
        self.assertEqual([p.byte(0x06CF0D + i) for i in range(4)], [0, 0, 11, 12])
        for a, v in ((FIXED + 12, BODY), (FIXED + 32, 0xB54D), (BODY + 32, 0xCF0D),
                     (BODY + 5, 2702), (BODY + 8, 1651)):
            p.put(a, v, 2)
        p.put(FIXED + 17, 64)
        p.put(BODY + 17, 64)
        for x, y in ((2682, 1657), (2683, 1653), (2721, 1699), (2722, 1699),
                     (2702, 1700), (2702, 1615), (2702, 1614)):
            p.put(FIXED + 5, x, 2)
            p.put(FIXED + 8, y, 2)
            # Zero velocity and zero acceleration here isolate the comparison.
            p.run(0x03B7BA, stop=(0x03B7CA, 0x03B7E1))
            hit = abs(2702 - x) <= 19 and abs(1651 - (y - 6)) <= 42
            self.assertEqual((geometry(p, FIXED), p.m, p.ix), ((x, y), 8, 8))
            self.assertEqual(p.pc, 0x03B7CA if hit else 0x03B7E1)

    def test_window_signal_three_and_nonzero_marker(self):
        p = Probe(self.image, db=6, d=FIXED)
        p.put(FIXED, 0x12FF, 2)
        for visible, talking, marker in ((3, 0, 0), (3, 1, 0), (1, 0, 0), (1, 0, 128), (0, 1, 1)):
            p.put(FIXED + 2, 0x26)
            p.put(FIXED + 15, marker)
            p.put(0x1F3F, 128)
            p.put(0x1F50, visible)
            p.put(0x1F51, talking)
            fixed_pass(p, stop=(0x04B94A, 0x02D636))
            animate = bool(marker) or (visible == 3 and talking == 0)
            self.assertEqual((p.pc, p.byte(FIXED + 2)), (0x04B94A if animate else 0x02D636, 0x26))
        p.put(0x1F3F, 127)
        fixed_pass(p, stop=(0x04B94A, 0x02D636))
        self.assertEqual((p.pc, p.byte(FIXED + 2)), (0x02D636, 0x28))

    def test_horizontal_strict_comparison_after_motion_and_wrap(self):
        for offset in (0, 1, 0x7FFF, 0x8000, 0x8001, 0xFFFF):
            p = Probe(self.image, db=6, d=FIXED)
            p.put(FIXED + 5, (2672 + offset - 1) & 65535, 2)
            p.put(FIXED + 26, 256, 2)
            p.put(0x0A41, 235)
            p.put(0x09E9, 198)
            p.run(0x03B700, stop=(0x03B726, 0x03B729))
            self.assertEqual((p.m, p.ix, p.word(FIXED + 5)), (16, 8, (2672 + offset) & 65535))
            self.assertEqual(p.pc, 0x03B729 if 1 <= offset <= 0x8000 else 0x03B726)
            self.assertEqual((p.byte(0x0A41), p.byte(0x09E9)), (171, 134))
            self.assertNotIn(0x04D24B, p.trace)

    def test_player_request_needs_action_and_step(self):
        for action, step in ((0, 0), (0x66, 6), (0x65, 8), (0x66, 8)):
            p = Probe(self.image, db=6, d=FIXED)
            p.put(0x09DA, action)
            p.put(0x09DB, step)
            p.put(0x1F5F, 128)
            p.put(0x0A7B, 0x74)
            p.put(0x0A7D, 0xC0)
            p.run(0x03B747, stop=(END,))
            expected = (160, 0xB4, 0x40) if (action, step) == (0x66, 8) else (128, 0x74, 0xC0)
            self.assertEqual((p.byte(0x1F5F), p.byte(0x0A7B), p.byte(0x0A7D)), expected)
            self.assertEqual(p.pc, END)


def check_complete(approach, ordinary, alternate):
    """These epochs count CPU actor passes in the controlled foreground setup."""
    check = unittest.TestCase()
    check.assertEqual((approach["last"], ordinary["last"], alternate["last"]), (1343, 2783, 2618))
    check.assertEqual(approach["marks"], [(0, 0x03C14D)])
    check.assertEqual(approach["requests"], [(0, 0x0A7B, 230), (1, 0x0A7B, 0), (1, 0x1F53, 3)])
    upper = (128, 48, 96, 32)
    # $02:F9F5 leaves the font request pending when pose tiles are queued.
    check.assertEqual(approach["openings"], [(upper, 33, 0), (upper, 0, 2)])
    check.assertEqual(ordinary["openings"], [(upper, 25, 0)])
    check.assertEqual(alternate["openings"], [(upper, 0, 2)])
    check.assertEqual(approach["releases"], [(711, 0), (1253, 0)])
    check.assertEqual(ordinary["releases"], [(2260, 0)])
    check.assertEqual(alternate["releases"], [(2375, 0)])
    check.assertEqual(approach["windows"], [(511, 80, 128), (990, 24, 128)])
    check.assertEqual(approach["jobs"], [(611, 677, 67), (1089, 1219, 131)])
    check.assertEqual(approach["states"][-1], (1254, 12, 0, 0, 0x0866, 3, 2778, 1695, 2702, 1651, 0, 0))
    for branch in (ordinary, alternate):
        check.assertEqual(branch["marks"][:4], [
            (1344, 0x3FEE05), (1345, 0x03B570), (1405, 0x03B595), (1406, 0x03B5DB)])
        check.assertEqual(branch["bursts"], [(1405, 16, 16, 16, 1), (1406, 16, 16, 16, 1)])
    check.assertEqual(ordinary["windows"], [(1528, 0, 128)])
    check.assertEqual(ordinary["jobs"], [(1628, 2226, 599)])
    check.assertEqual(ordinary["marks"][-10:], [
        (2261, 0x3FEE6F), (2441, 0x3FEE91), (2682, 0x3FEECD), (2683, 0x03B6D8),
        (2713, 0x03B6F3), (2743, 0x03B715), (2755, 0x03B729), (2763, 0x03A9D6),
        (2782, 0x03A9FA), (2783, 0x03B747)])
    check.assertEqual([row for row in ordinary["requests"] if row[1] == 0x0A7B],
                      [(2743, 0x0A7B, 230), (2743, 0x0A7B, 0)])
    check.assertEqual(ordinary["states"][-1],
                      (2782, 24, 0x12FF, 24, 0x0666, 1, 2722, 1695, 2702, 1651, 2672, 1485))
    check.assertEqual(alternate["windows"], [(1567, 1, 128)])
    check.assertEqual(alternate["jobs"], [(1666, 2341, 676)])
    check.assertEqual(alternate["pairs"][-1], (1508, 2683, 1653, 2702, 1651, True))
    check.assertEqual(alternate["marks"][-6:], [
        (2376, 0x03B833), (2376, 0x3FEE6F), (2377, 0x03B842), (2556, 0x3FEE91),
        (2617, 0x03B852), (2618, 0x03B863)])
    check.assertEqual(alternate["requests"], [
        (1508, 0x1F53, 1), (1567, 0x1F53, 0), (2617, 0x1F5F, 32),
        (2617, 0x0A7B, 180), (2617, 0x0A7B, 0), (2617, 0x1F5F, 32)])
    check.assertEqual(alternate["states"][-1],
                      (2617, 24, 0x12FF, 44, 0x0234, 0, 2778, 1695, 2683, 1679, 2683, 1687))


def complete_scene(image):
    p, approach = walk_to_pair(image)
    first = approach["last"] + 1
    ordinary = fork_pair(p, first, False)
    alternate = fork_pair(p, first, True)
    check_complete(approach, ordinary, alternate)
    return approach, ordinary, alternate


if __name__ == "__main__":
    if sys.argv[1:] == ["--complete"]:
        _, first, second = complete_scene(load_game("X3"))
        print(f"Verified checkpoint entry at {first['last']} and {second['last']} after the same approach.")
    else:
        unittest.main()

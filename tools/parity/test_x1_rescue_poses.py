"""X1 $30 and $32. Follow the player before the captor, ally and window.

Use the positions from test_x1_intro_successors and the stack grant from
test_x1_sigma_window. Only the player, named actors and worker run. Counts
are CPU opportunities in these fixtures. No text or media is exported.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import M, X
from test_x1_bank81_successors import P, player_probe
from test_x1_bank82_successors import motion, select
from test_x1_bank83_riders import ACTOR, actor, visit
import test_x1_intro_successors as intro
from test_x1_sigma_window import Work, LIMITS, _check


def _player(p):
    select(p, P)
    top = p.s
    p.run(0x818136, stop=(0x818167, *LIMITS), limit=6000)
    _check((p.pc, p.s) == (0x818167, top) and 0x81829C in p.trace, "Missing action dispatch")
    return frozenset(p.trace)


def _settle(image, p, gear):
    # Supply the terminal recoil image and saved floor contact at action
    # $2E step 2. No previous capture, damage or terrain sweep is implied.
    q = player_probe(image, 0x2E, 2)
    for i in (1, 2, 3, 0x11, 0x1E, 0x20, 0x21, 0x31, 0x32, 0x50, 0x5C, 0x5D, 0x5F, 0x60, 0x6F):
        p.put(P + i, q.byte(P + i))
    for i, mask in enumerate(asm.read(image, 0x86EE20, 6)):
        p.put(0x7EFFC0 + i, mask)
    for i, v in ((0, 1), (15, 128), (0x2B, 4), (0x5E, 4), (0x30, 0x2E), (0x6E, 0x2E)):
        p.put(P + i, v)
    p.put(0x1F99, gear)
    _check(0x8195AA in _player(p) and p.word(P + 2) == 0x42E, "Missing group selection")


def _pose(p):
    return (p.byte(P + 22), p.word(P + 20), p.byte(P + 19), p.byte(P + 15), p.byte(P + 23) & 127)


def grip(image, owner, *, gear=0):
    """One controlled approach per actor. Return both sides of each actor visit."""
    p = player_probe(image)
    _settle(image, p, gear)
    if owner == 0x32:
        actor(p, ACTOR, owner, 544 * 256, 336 * 256)
        visit(p, 0)
        select(p, ACTOR)
        p.run(0x83D48C, stop=LIMITS)
        _check(p.byte(ACTOR + 3) == 6 and p.word(ACTOR + 20) == 0xC768, "Misaligned grip")
        entry, count, call = 0x83D4C8, 26, 0x83D4FE
    elif owner == 0x67:
        select(p, ACTOR)
        p.put(ACTOR + 10, owner)
        p.run(0x82827D)
        p.put(ACTOR + 2, 0x16)
        p.put(ACTOR + 5, 0xAF0, 2)
        p.put(ACTOR + 8, 0x480, 2)
        p.put(P + 5, 0xAD0, 2)
        p.put(P + 4, 9)
        p.put(P + 7, 11)
        entry, count, call = 0x83E866, 182, 0x83ED88
    else:
        raise ValueError("Unsupported grip actor")
    rows = []
    for t in range(1, count + 1):
        sites = _player(p)
        action, pose = p.word(P + 2), _pose(p)
        select(p, ACTOR)
        p.run(entry, stop=(0x83E86B, *LIMITS), limit=6000)
        _check(p.pc not in LIMITS and p.s == 0x1FF, f"Grip owner exit at {t}")
        _check((call in p.trace) == (0x84A061 in p.trace), "Unexpected issuer")
        rows.append(dict(t=t, before=action, pose=pose, setup=0x818F49 in sites, tick=0x848EEA in sites,
                         request=call in p.trace, action=p.word(P + 2), pos=motion(p, P)[:2],
                         lock=p.byte(P + 0x30), mirror=p.byte(P + 0x6E), marker=p.byte(ACTOR + 15),
                         window=0x83F74A in p.trace, release=0x84A026 in p.trace))
    return rows


def farewell(image, *, save=()):
    """Start the second approach. t labels follow the earlier encounter probes."""
    p = intro.board(image)
    _settle(image, p, 0)
    # The Rev 1 fixture supplies a starting center and an earlier weapon hit
    # supplies bit 7. The USA 1.0 code here produces bits 6 and 0 itself.
    ally = intro.ALLY
    start = next(r for r in intro.fixture("rescue") if r[0] == 1626)
    p.put(ally + 2, 2, 2)
    p.put(ally + 59, 0x80)
    p.put(ally + 4, start[15], 3)
    p.put(0x1E4D, 7203, 2)
    w = Work(image, 0x30, p)
    w.p &= ~(M | X)
    w.run(0x808061, stop=(0x808077,))
    p.s = p.word(0x36)
    p.put(0x30, 3)
    _check((p.s, p.word(0x66)) == (0x13F, 0x1FF), "Unexpected task stacks")
    rows, forks = {}, {}
    for t in range(1627, 2604):
        if t in save:
            forks[t] = deepcopy(p)
        p.put(0xA0, 0)
        p.put(0xA4, 0)
        p.put(0xA7, 0x1000 if t >= 2200 else 0, 2)
        select(p, 0)
        p.run(0x80E559)
        cue = p.byte(0x1F3C)
        sites = _player(p)
        action, pose = p.word(P + 2), _pose(p)
        # The last ascent visit is supplied independently. No carrier
        # movement, projectile feedback or renderer is inferred earlier.
        if t == 2200:
            intro.carrier(p)
        elif t > 2200 and p.byte(ACTOR + 1) == 2:
            select(p, ACTOR)
            p.run(0x88970E)
        intro.ally_visit(p, t)
        ally_sites = frozenset(p.trace)
        posted = False
        if p.byte(intro.SMALL):
            visit(p, t, intro.SMALL, intro.WINDOW)
            posted = 0x83F5E5 in p.trace
        active = p.byte(0x60) in (1, 2)
        if active:
            w.grant()
        rows[t] = dict(before=action, pose=pose, setup=0x848F07 in sites, tick=0x848EEA in sites,
                       selector=0x81917C in sites, action=p.word(P + 2), cue=cue, nextCue=p.byte(0x1F3C),
                       lock=p.byte(P + 0x30), mirror=p.byte(P + 0x6E), ally=p.word(ally + 2),
                       signal=p.byte(ally + 59), marker=p.byte(ally + 15), active=active, posted=posted,
                       ready=0x88A611 in ally_sites, call=0x88A58A in ally_sites and 0x84A070 in ally_sites)
    return rows, forks


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class RescuePoses(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_ally_signal_worker_publication_and_player_consumption(self):
        self.rows, self.forks = farewell(self.image, save=(1957, 2292, 2293, 2300, 2383))
        with self.subTest(case="terminal charge"):
            self._second_charge_changes_action_without_changing_the_lock_or_current_pose()
        with self.subTest(case="delayed cue"):
            self._grants_publish_after_the_player_and_only_first_selection_skips_tick()
        with self.subTest(case="synthetic cue"):
            self._initial_nonzero_differs_from_later_exact_cues()

    def test_both_grips_reselect_on_the_next_player_visit_without_ticking(self):
        for owner, gear, group, first in ((0x32, 0, 0x66, 14), (0x67, 1, 0xA4, 136)):
            rows = grip(self.image, owner, gear=gear)
            self.assertEqual([r["t"] for r in rows if r["request"]], list(range(first, first + 12)))
            self.assertEqual([r["t"] for r in rows if r["setup"]], list(range(first + 1, first + 13)))
            r = rows[first - 1]
            self.assertEqual((r["before"], r["action"], r["pose"]), (0x42E, 0x30, (group, 0xCFA0, 8, 128, 0)))
            for r in rows[first:]:
                self.assertEqual((r["before"], r["pose"], r["tick"]), (0x130, (group, 0xCFC8, 8, 128, 4), False))
                self.assertEqual((r["lock"], r["mirror"]), (48, 48))
            if owner == 0x32:
                self.assertEqual([r["marker"] for r in rows[13:]], [64] * 6 + [66] * 6 + [194])
                self.assertEqual((rows[13]["pos"], rows[19]["pos"]), ((127744, 88320), (128768, 86784)))
                self.assertTrue(rows[-1]["window"])
                self.assertEqual(rows[-1]["action"], 0x130)
            else:
                self.assertEqual([r["t"] for r in rows if r["release"]], [182])
                self.assertEqual((rows[-1]["action"], rows[-1]["pos"]), (0x3C, (696585, 297227)))

    def _second_charge_changes_action_without_changing_the_lock_or_current_pose(self):
        rows = self.rows
        self.assertEqual([t for t, r in rows.items() if r["ready"]], [1734])
        self.assertEqual([rows[t]["signal"] for t in (1733, 1734, 1934, 1935, 1957)],
                         [0x80, 0xC0, 0xC0, 0xC1, 0xC0])
        self.assertEqual([t for t, r in rows.items() if r["call"]], [1957])
        self.assertEqual((rows[1956]["marker"], rows[1957]["ally"]), (128, 6))
        r = rows[1957]
        self.assertEqual((r["before"], r["action"], r["lock"], r["mirror"]), (0x42E, 0x32, 0x2E, 0x32))
        self.assertEqual(r["pose"], (0x66, 0xCFA0, 8, 128, 0))
        self.assertEqual([t for t, r in rows.items() if r["selector"]], list(range(1958, 2604)))
        self.assertTrue(all(rows[t]["pose"] == r["pose"] for t in range(1958, 2292)))
        # Remove only bit 6 before the last visit. The alternate terminal
        # branch selects ally $0A and leaves the player at $2E.
        p = deepcopy(self.forks[1957])
        p.put(intro.ALLY + 59, 0x81)
        _player(p)
        intro.ally_visit(p, 1957)
        self.assertNotIn(0x84A070, p.trace)
        self.assertEqual((p.word(P + 2), p.word(intro.ALLY + 2)), (0x42E, 10))

    def _grants_publish_after_the_player_and_only_first_selection_skips_tick(self):
        rows = self.rows
        self.assertEqual([t for t, r in rows.items() if r["posted"]], [2290])
        self.assertEqual([t for t, r in rows.items() if r["active"]], list(range(2290, 2603)))
        self.assertEqual([(t, r["nextCue"]) for t, r in rows.items() if r["nextCue"] != r["cue"]],
                         [(2291, 1), (2292, 2), (2299, 3), (2331, 4), (2382, 5), (2602, 0)])
        self.assertEqual([t for t, r in rows.items() if r["setup"]], [2292, 2293, 2300, 2383])
        self.assertEqual([t for t, r in rows.items() if r["tick"]], list(range(2293, 2604)))
        for t, cue, step, cursor, timer, marker, frame in (
            (2292, 1, 2, 0xCFA5, 8, 0, 0), (2293, 2, 4, 0xCFA5, 7, 0, 0),
            (2300, 3, 6, 0xCFCD, 7, 0, 2), (2332, 4, 6, 0xCFD0, 7, 128, 3),
            (2383, 5, 8, 0xCFD5, 7, 0, 3), (2399, 5, 8, 0xCFDB, 7, 128, 0),
            (2603, 0, 8, 0xCFDB, 3, 128, 0)):
            r = rows[t]
            self.assertEqual((r["cue"], r["before"], r["pose"]),
                             (cue, 0x32 + 256 * step, (0x66, cursor, timer, marker, frame)), t)

    def _initial_nonzero_differs_from_later_exact_cues(self):
        for t, cue, step, setup, tick in (
                (2292, 0, 0, False, False), (2292, 2, 2, True, False), (2292, 255, 2, True, False),
                (2293, 0x82, 2, False, True), (2300, 4, 4, False, True), (2383, 0, 6, False, True)):
            p = deepcopy(self.forks[t])
            p.put(0x1F3C, cue)
            sites = _player(p)
            self.assertEqual((p.byte(P + 3), 0x848F07 in sites, 0x848EEA in sites), (step, setup, tick))


if __name__ == "__main__":
    unittest.main()

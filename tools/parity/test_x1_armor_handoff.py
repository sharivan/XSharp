"""X1 Intro Vile from the recorded release to two conditioned transitions.

The probes run the CPU action and terrain paths. A visible original shot is
checked up to the contact boundary. A separate scenario takes stun as given.
No device response, complete input route or rendering is inferred.
"""
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import Probe
from test_x1_bank81_actors import P, PRESENT, SHOT
from test_x1_bank81_successors import position
from test_x1_bank83_riders import ACTOR, BOUNDARIES, actor, fixture, level, motion, select, visit


SECOND = SHOT + 64


def _check(ok, reason):
    if not ok:
        raise ValueError(reason)


def _setup(image, row, player_x, hp):
    p = level(image, 0)
    actor(p, ACTOR, 0x32, *row[4:6])
    p.put(0x1E4D, 7296, 2)
    p.put(0x1E50, 256, 2)
    p.put(P + 5, player_x, 2)
    p.put(P + 8, 431, 2)
    p.put(P + 0x27, hp)
    # Disable the actor body pass and supply no player weapon slots.
    p.put(0x0C32, 1)
    visit(p, 0)
    _check((p.byte(ACTOR + 1), p.byte(ACTOR + 22)) == (2, 0x52), "Bad actor initialization")
    p.put(ACTOR + 2, row[2])
    p.put(ACTOR + 3, row[3])
    p.put(ACTOR + 0x1A, row[6] & 65535, 2)
    p.put(ACTOR + 0x1C, row[7] & 65535, 2)
    p.put(ACTOR + 0x27, row[11])
    p.put(ACTOR + 0x2B, 4 * row[10])
    p.put(0x0BA6, row[28], 2)
    return p


def _step(p, tick):
    visit(p, tick)
    _check(p.pc == 0x80FAC5, "Actor did not return to the bridge")
    return [tick, p.byte(ACTOR + 2), p.byte(ACTOR + 3), *motion(p, ACTOR), p.word(0x0BA6)]


def jump_trace(image, player_x):
    """Recorded release position, seed and incoming velocity with test HP/target."""
    if player_x not in (7451, 7529):
        raise ValueError("Expected a separation of 39 pixels")
    p = _setup(image, fixture("encounter-opening")[0], player_x, 16)
    result = []
    for tick in range(1, 49):
        select(p, 0)
        p.run(0x849086)
        result.append(_step(p, tick))
        if tick == 46:
            _check(0x83D10F in p.trace and p.byte(ACTOR + 16) == 128, "Missing jump flag")
        if tick == 47:
            _check(all(pc in p.trace for pc in (0x83D1F9, 0x83D1FD, 0x83D200, 0x83D20C)),
                   "Missing signed reversal")
            _check(p.byte(ACTOR + 16) == 0, "Jump flag survived entry")
    return result


def _impact(image, rows, shift):
    # Keep the recorded launch seed and target, varying the starting X only.
    # The shot remains visible and the standing rectangle is supplied throughout.
    p = Probe(image, db=0x86, d=SHOT)
    p.put(0x1E4D, 7296, 2)
    p.put(0x1E50, 256, 2)
    p.put(P + 32, 0xA552, 2)
    p.put(P + 0x27, 2)
    p.put(0x0BA6, rows[692][28], 2)
    actor(p, SHOT, 0x16, rows[692][19] - 256 * shift, rows[692][20])
    p.run(0x849086)
    for tick in range(693, 782):
        row = rows[tick]
        p.put(P + 4, row[13], 3)
        p.put(P + 7, row[14], 3)
        p.put(SHOT + 14, 1)
        p.run(0x81B3D9, stop=(PRESENT, *BOUNDARIES))
        _check(motion(p, SHOT) == (row[19] - shift * 256, *row[20:23]), "Shot velocity changed")
        if p.pc == 0x849D07:
            _check(0x849C0E in p.trace, "Expected the standing rectangle test")
            return tick
        _check(p.pc == (0x81B443 if tick == 693 else PRESENT), "Unexpected shot exit")
    raise ValueError("No overlap by the recorded first contact")


def _player(p, row):
    """Standing player descriptor and selector inputs, with leftward recoil."""
    p.put(P, 1)
    p.put(P + 4, row[13], 3)
    p.put(P + 7, row[14], 3)
    for off, value in ((1, 2), (17, 0x22), (30, 64), (47, 8), (0x50, 255),
                       (0x69, 64), (0x6F, 0x22)):
        p.put(P + off, value)
    for off, value in ((32, 0xA552), (0x31, 0xA597), (0x5C, 376), (0x5F, 0xFA80)):
        p.put(P + off, value, 2)


def capture_trace(image, shift):
    """Return the overlap visit and actor/player states through readiness plus one."""
    if shift not in (0, 40, 38):
        raise ValueError("Unreviewed launch offset")
    rows = {r[0]: r for r in fixture("encounter-opening")}
    hit = _impact(image, rows, shift)
    first = rows[739]
    p = _setup(image, first, first[13] // 256, 2)
    _player(p, first)
    p.put(SHOT, 1)  # Keep the first slot occupied. It cannot be reused for the second shot.
    p.put(SECOND + 4, 40)
    p.put(SECOND + 7, 88)
    result = []
    for tick in range(740, hit + 33):
        select(p, 0)
        p.run(0x849086)
        if tick > hit:
            # Latch contacts and dispatch the player. The later terrain pass
            # supplies next visit's +$2B, including landing and floor retention.
            select(p, P)
            p.run(0x81813C, stop=(*BOUNDARIES, 0x818167), limit=4000)
            _check(p.pc == 0x818167, "Unexpected player exit")
            _check((0x818ED9 in p.trace) == (tick == hit + 31), "Bad readiness edge")
        if p.byte(SECOND) and not p.byte(SECOND + 1):
            select(p, SECOND)
            p.run(0x81B3D9, stop=BOUNDARIES)
            _check(p.pc == 0x81B443 and p.byte(SECOND + 10) == 0x16, "Unexpected second shot")
        state = _step(p, tick)
        fired = int(0x83D725 in p.trace)
        if tick == 792:
            _check(fired and 0x83D755 not in p.trace, "The firing exit should bypass the ready test")
        if tick == 793:
            _check(0x83D755 in p.trace, "Decision skipped its capture check")
        if tick == hit:
            # Separate postcondition under accepted stun. There is no resumed
            # execution across the device boundary in the independent shot test.
            select(p, SHOT)
            p.run(0x84A04D)
        if tick > hit:
            select(p, 0)
            p.put(0x1F1C, 128)
            p.run(0x819D5D, stop=BOUNDARIES, limit=4000)
            _check(p.pc == 0x819D6F, "Unexpected player terrain exit")
            p.put(0x1F1C, 0)
        result.append([*state, *position(p), p.byte(0x0C26) >> 7, fired])
    return dict(shift=shift, hit=hit, rows=result)


class ArmorHandoff(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_verified_floor_interval_for_managed_terrain_probes(self):
        p = level(self.image, 0)
        select(p, ACTOR)
        for y in range(304, 464, 16):
            for x in range(7296, 7584, 16):
                p.put(ACTOR + 5, x, 2)
                p.put(ACTOR + 8, y, 2)
                p.run(0x8490A0)
                expected = 0 if y < 448 else 0x35 if x % 128 < 96 else 0x34
                self.assertEqual(expected, p.a & 255, (x, y))

    def test_jump_negates_retained_dash_speed_after_the_punch_in_both_directions(self):
        for x, sign in ((7451, -1), (7529, 1)):
            rows = jump_trace(self.image, x)
            changes = [tuple(r[:3]) for i, r in enumerate(rows) if i == 0 or r[1:3] != rows[i-1][1:3]]
            self.assertEqual([(1, 14, 0), (2, 14, 1), (4, 8, 0), (5, 8, 2), (20, 8, 4),
                              (45, 4, 0), (46, 10, 0), (47, 10, 1)], changes)
            self.assertEqual([1917684 + 2048 * sign, 106022, 1024 * sign, -1408, 3707], rows[45][3:])
            self.assertEqual([1917684 + 1024 * sign, 104723, -1024 * sign, 1299, 11174], rows[46][3:])
            self.assertEqual([1917684, 103488, -1024 * sign, 1235, 33320], rows[47][3:])

    def test_recorded_impact_and_stun_match_through_capture_entry(self):
        run = capture_trace(self.image, 0)
        self.assertEqual(781, run["hit"])
        original = {r[0]: r for r in fixture("encounter-opening")}
        for state in run["rows"]:
            r = original[state[0]]
            self.assertEqual([r[0], *r[2:8], r[28], *r[13:15], r[17] >> 7, int(r[0] == 792)], state)
        self.assertEqual([812, 26, 0], run["rows"][-2][:3])

    def test_readiness_on_the_shot_visit_and_on_the_next_visit(self):
        for shift, hit in ((40, 761), (38, 762)):
            run = capture_trace(self.image, shift)
            self.assertEqual(hit, run["hit"])
            rows = {r[0]: r for r in run["rows"]}
            self.assertEqual([4, 0], rows[792][1:3])
            self.assertEqual([int(hit == 761), 1], rows[792][-2:])
            self.assertEqual([26, 0], rows[793][1:3])
            self.assertEqual([1, 0], rows[793][-2:])
            self.assertEqual((21799, 63258), (rows[792][7], rows[793][7]))


if __name__ == "__main__":
    unittest.main()

"""B37/B38. Four wall kicks on the moving left bank at X2/09 event 40.

Run with --replay. The ordinary input branch makes no writes to the
player or terrain. Two separate one-visit controls change only integer
Y immediately before contact. Positive Y in the comparison moves down.
"""
from hashlib import sha256
import os
from pathlib import Path
from struct import pack
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from test_x2_slidame_approach import CASES, JUMP, LEFT, P, _start, _state, _visit, fork, markers
from test_x2_slidame_closure import ACTIONS as BASE_ACTIONS, FIELDS, player, positions, positions_at_cpu
from test_x2_slidame_contact import Watch


CASE = CASES[2]
RELEASES = (25, 46, 58, 70)
ACTIONS = {**BASE_ACTIONS, 16: "WALL_JUMP"}


def aim(age, late=False):
    if age <= 0:
        return 0
    release = age == 45 if late else age in RELEASES
    return LEFT if release else LEFT | JUMP


def flight(age, late):
    # Five stationary kick visits. The side still advances one pixel
    # every other visit. The impulse is selected on the sixth visit.
    start, takeoff_y = (46, -7074) if late else (26, -13730)
    step = age - start
    x = (age // 2) * 256 + 56
    if step < 5:
        return x, takeoff_y, -256, 512 if late else 0, "WALL_JUMP"
    # Seven steps away from the wall, a transition to ordinary ascent
    # without displacement, then leftward control against the same bank.
    travel = step - 5 - (step >= 13)
    y = takeoff_y + travel * (-1363 + 32 * (travel + 1))
    launch = ((start + 5) // 2) * 256 + 56
    x = launch + 376 * (travel if travel <= 7 else 14 - travel)
    if late and age >= 63:
        x = 7960 + (age - 62) * 136
    return x, y, 376 if step <= 13 else -376, -1363 + 64 * travel, "WALL_JUMP" if step < 13 else "JUMP"


def repeated(age):
    # The second and third kick hit the upper field on their first
    # displacement. The next visit holds the speed and position, then
    # three gravity ticks lead into a new slide.
    x, y, phase = (8096, -23686, age - 53) if age < 65 else (9648, -23833, age - 65)
    if phase <= 1:
        return x, y, 376, -1299, "WALL_JUMP" if phase == 0 else "FALL"
    if phase <= 4:
        n = phase - 1
        return x - 376*n + 256*(n == 3), y + 32*n*(n+1), -376, 64*n, "WALL_SLIDE" if n == 3 else "FALL"
    x += -616 + 256 * ((phase - 5) // 2)
    if phase == 11:
        return x, y + 384, 376, -1363, "WALL_JUMP"
    return x, y + 384, -256, 0, "WALL_SLIDE" if phase == 5 else "WALL_JUMP"


def motion(age, late=False):
    if age <= (44 if late else 25):
        return player(CASE, "side", CASE.first + age)
    if late:
        if age == 45:
            delta = 5688, -7074, -256, 512, "WALL_SLIDE"
        elif age <= 74:
            delta = flight(age, True)
        elif age == 75:
            delta = 9472, -20804, -376, 64, "WALL_SLIDE"
        else:
            delta = (age // 2) * 256, -20804, -256, 0, "WALL_SLIDE"
    elif age <= 42:
        delta = flight(age, False)
    elif age == 43:
        delta = 5024, -23731, -376, -659, "JUMP"
    elif age == 44:
        delta = 5792, -23731, -376, -659, "FALL"
    elif age == 45:
        delta = 5672, -23667, -376, 64, "WALL_SLIDE"
    elif age <= 52:
        x = (age // 2) * 256 + 40
        delta = (x, -23667, 376 if age == 52 else -256, -1363 if age == 52 else 0,
                 "WALL_SLIDE" if age == 46 else "WALL_JUMP")
    elif age <= 76:
        delta = repeated(age)
    else:
        delta = 10688, -23724, 376, -1299, "WALL_JUMP" if age == 77 else "DYING"
    dx, dy, vx, vy, action = delta
    return 219136 + dx, 757632 + dy, vx, vy, action, 16 if age < (80 if late else 77) else 0


def point(p):
    return p.byte(P + 4) + 256 * p.word(P + 5), p.byte(P + 7) + 256 * p.word(P + 8)


# X/Y before the first field, after the first, second and fourth
# corrections, then the final player contact byte. Coordinates are in 1/256 pixel.
ROWS = {
    43: ((224160, 733133), (223136, 733901), (224160, 733901), (224160, 733901), 0xCA),
    53: ((226208, 732666), (227232, 733946), (227232, 733946), (227232, 733946), 0x0A),
    77: ((229312, 732884), (230336, 733908), (230336, 733908), (229824, 733908), 0x8B),
}
EARLY = {
    43: ((224160, 733901), (224160, 733901), (224672, 733901), (224672, 733901), 0xC2),
    53: ((226208, 733946), (226208, 733946), (226208, 733946), (226208, 733946), 0),
}


REPLAY = __name__ == "__main__" and sys.argv[1:] == ["--replay"]


@unittest.skipUnless(REPLAY and os.environ.get("XSHARP_TEST_ROM_X2"), "Requires --replay and the approved X2 image")
class SlidameOrder(unittest.TestCase):
    def check_contacts(self, p, age, early):
        before, upper, lower, final, contact = (EARLY if early else ROWS)[age]
        entries = []
        touched = []

        def observe(pc):
            if pc == 0x01D782 and p.d == FIELDS[0]:
                touched.append(point(p))
                if early:
                    p.put(P + 8, 2866, 2)
            if pc in (0x01D822, 0x08D651):
                self.assertEqual((p.m, p.ix), (8, 8))
                entries.append((p.d, pc, point(p)))
            if pc in (0x08CE4C, 0x08CD8D):
                self.assertEqual((p.m, p.ix), (16, 16))
                entries.append((p.d, pc, point(p)))

        with patch.object(p, "trace", Watch(observe)) as trace:
            _visit(p, CASE, CASE.first + age, aim(age))
        self.assertEqual(touched, [ROWS[age][0]])
        expected = []
        for slot, start, end in ((3, before, upper), (4, upper, lower), (8, lower, lower), (9, lower, final)):
            expected.extend(((FIELDS[slot], 0x01D822, start), (FIELDS[slot], 0x08D651, end)))
        expected.extend(((0, 0x08CE4C, final), (0, 0x08CD8D, final)))
        self.assertEqual(entries, expected, (age, early))
        self.assertEqual((point(p), p.byte(P + 44)), (final, contact))
        if age == 77:
            self.assertLess(trace.index(0x01ADEF), trace.index(0x08CD8D))
        return trace

    def check_visit(self, p, age, late):
        if not late and age in ROWS:
            if age in EARLY:
                self.check_contacts(fork(p), age, True)
            trace = self.check_contacts(p, age, False)
        else:
            _visit(p, CASE, CASE.first + age, aim(age, late))
            trace = p.trace
        key = late, age
        x, y, fx, fy, state, up, hp = _state(p)
        vx = (p.word(P + 26) ^ 32768) - 32768
        current = 256*x + fx, 256*y + fy, vx, -up, ACTIONS[state & 255], hp & 127
        self.assertEqual(current, motion(age, late), key)
        last = 80 if late else 77
        self.assertEqual(positions_at_cpu(p), positions(CASE, CASE.first + min(age, last)), key)
        self.assertEqual(0x08BA47 in trace, age == 46 if late else age - 1 in RELEASES, key)
        self.assertEqual(0x01ADEF in trace, age == last, key)

    def test_packaged_stage_trajectory_digests_before_lethal_contact(self):
        # MovingBanksPushBeforeTheCeilingOnRepeatedWallKicks checks the
        # lethal position separately, after the engine has cleared velocity.
        for late, count, expected in (
            (False, 77, "b64722459d3206c49529dba5664028a576da035f1c10eec08c825a73bb8b0524"),
            (True, 80, "ae6dbda8e9b689afeb3401611c6c4a0bb27f33b49883ec7cd3a3470d94899edc"),
        ):
            samples = b"".join(pack("<4i", *motion(i, late)[:4]) for i in range(count))
            self.assertEqual(sha256(samples).hexdigest(), expected)

    def test_repeated_and_delayed_kicks_during_closure(self):
        image = load_game("X2")
        p, _ = _start(image, markers(image), CASE)
        for age in range(-CASE.first, 25):
            self.check_visit(p, age, False)
        for late in (False, True):
            q = fork(p)
            for age in range(25, 81):
                self.check_visit(q, age, late)


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if REPLAY else None)

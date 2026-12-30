"""Chill Penguin on X1 USA. Select actions using the actual opening volley.

Only the boss slot advances. The test supplies the room camera, fractions,
resource keys, player and RNG. It omits the child, player and projectile
updates. Use --compare-managed to check the isolated .NET vertical step.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import test_x1_boss_victory as boss
from native_probe import C, M, X, Probe
from test_x1_bank81_actors import B, P, position, put_fields, state
from test_x1_bank81_effects import signed
from test_x1_bank83_riders import level


# Values are action offsets. Each seed advances once in $81:C00F.
DRAWS = {2: 0x010E, 4: 0x0100, 6: 0x0107}
BOXES = {0xC437: (0, 2, 10, 15), 0xC43B: (-8, 8, 17, 9),
         0xC43F: (10, -7, 9, 12), 0xC443: (-2, -12, 9, 12)}
# Pose numbers in the boss scripts. The shared group has child selectors too.
INDEX = (0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 2, 2, 0, 3, 3, 0, 0, 0, 0, 0)
COMPARE = "--compare-managed" in sys.argv


def _opening(image, stage):
    marker, source = (91, 0x859CE0) if stage == 8 else (25, 0x85A12C)
    row = boss.placements.decode_directory(image, boss.placements.DIRECTORIES["X1"])[stage][2][marker]
    if (row.address, row.kind, row.selector, row.parameter) != (source, 3, 2, 0):
        raise ValueError("Unexpected Penguin placement")
    p = level(image, stage)
    left, top = row.x - 208, row.y - 8
    for address, value in ((0x1E4D, left), (0x1E50, top), (0x1E60, left), (0x1E5E, left),
                           (0x1E68, top), (0x1E6E, top), (0xBAD, left + 32), (0xBB0, row.y), (0xBC8, 0xA552)):
        p.put(address, value, 2)
    put_fields(p, B, {0: 1, 4: 0x30, 7: 0x62, 10: row.selector})
    put_fields(p, B, {5: row.x, 8: row.y}, 2)
    p.put(0x7F8261, 73)
    p.put(0x7F8361, 0xA7)
    shots = []
    for age in range(1, 535):
        boss._scan(p, age, on_command=lambda q: None)
        if p.pc not in (0x80D50F, 0x80D538) or 0x81C00F in p.trace:
            raise ValueError(f"Unexpected opening stop or early draw at {age}")
        if 0x81B72F in p.trace:
            shots.append(age)
    if shots != [245, 300, 355, 410] or state(p) != (4, 0, 4) or p.byte(B + 52) != 1:
        raise ValueError("Expected four successful requests followed by the final ice wait")
    return p


def _trajectory(seed, action, count, *, inputs=None):
    p = deepcopy(seed)
    p.put(0xBA6, DRAWS[action], 2)
    boss._scan(p, 535, on_command=lambda q: None)
    if state(p) != (4, action, 0) or 0x81C022 not in p.trace:
        raise ValueError("Missing first choice")
    for t in range(1, count + 1):
        if inputs:
            inputs(p, t)
        boss._scan(p, 535 + t, on_command=lambda q: None)
        if (p.pc, p.d, p.db, p.s) != (0x80D50F, B, 0x86, 0x1FF):
            raise ValueError(f"Unexpected actor exit at {action}/{t}")
        if (0x81C022 in p.trace) != (t == count):
            raise ValueError(f"Unexpected next draw at {action}/{t}")
        yield t, p


def _speed(p):
    return signed(p.word(B + 26)), signed(p.word(B + 28))


def _reads(p, start, *, stop=()):
    events = []
    previous = p.byte

    def read(address):
        value = previous(address)
        if 0x86C437 <= address <= 0x86C4BF:
            events.append((p.trace[-1], p.db, p.m, p.ix, p.x, address, value))
        return value

    p.byte = read
    try:
        p.run(start, stop=stop)
    finally:
        del p.byte
    return events


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class PenguinActions(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_every_action_row_and_column_with_a_real_generator_step(self):
        thresholds = ((1, 3, 10, 12), (2, 3, 5, 12), (4, 6, 7, 9), (7, 11, 13, 14), (4, 11, 13, 15))
        for row, cuts in enumerate(thresholds):
            for column in range(16):
                p = Probe(self.image, d=B, db=0x86)
                p.put(B + 2, 2 * row)
                p.put(B + 3, 10)
                low = (column - 3) % 16
                p.put(0xBA6, 0x100 + low, 2)
                reads = _reads(p, 0x81C00F)
                action = 2 * sum(column >= n for n in cuts)
                i = row * 16 + column
                self.assertEqual(reads, [(0x81C022, 0x86, 8, 8, i, 0x86C45B + i, action)])
                self.assertEqual((p.word(0xBA6), p.word(B + 2), p.pc, p.p & (M | X)),
                                 (0x303 + low, action, 0x81C029, M | X))

    def test_script_selected_body_indexes_and_four_effective_contact_records(self):
        seen = set()
        for selector in (0, 1, 2, 4, 5, 7, 8, 9):
            p = Probe(self.image, d=B, db=0x86, a=selector)
            p.put(B + 22, 0x67)
            p.put(P + 32, 0xA552, 2)
            for who in (B, P):
                p.put(who + 5, 500, 2)
                p.put(who + 8, 400, 2)
            p.run(0x848F07)
            visited = set()
            while p.word(B + 20) not in visited:
                visited.add(p.word(B + 20))
                pose = p.byte(B + 23) & 127
                seen.add(pose)
                index = INDEX[pose]
                address = 0xC437 + 4 * index
                self.assertEqual(_reads(p, 0x81B641, stop=(0x81B658,)),
                                 [(0x81B646, 0x86, 8, 8, pose, 0x86C4AB + pose, index)])
                self.assertEqual(p.word(B + 32), address)
                self.assertEqual(p.writes, [(B + 32, address & 255), (B + 33, address >> 8)])
                p.p &= ~X
                p.x = P
                actual = _reads(p, 0x849C0E)
                fields = ((0x849C4E, 8, 2), (0x849C59, 8, 3), (0x849C80, 16, 0),
                          (0x849C80, 16, 1), (0x849CCE, 16, 1), (0x849CCE, 16, 2))
                self.assertEqual(actual, [(pc, 0x86, m, 16, address, 0x860000 + address + k,
                                           BOXES[address][k] & 255) for pc, m, k in fields])
                self.assertTrue(p.p & C)
                p.p |= X
                p.x &= 255
                p.y &= 255
                for _ in range(p.byte(B + 19)):
                    p.run(0x848EEA)
        self.assertEqual(seen, set(range(21)))

    def test_same_integer_origin_and_anchor_reread(self):
        for dx, facing, delta in ((-1, 64, -10), (0, 64, -10), (1, 0, 10)):
            p = Probe(self.image, db=0x86, d=B)
            p.put(0x1E60, 1536, 2)
            p.put(B + 5, 1664 + dx, 2)
            put_fields(p, B, {4: 48, 8: 180, 17: 0xA3, 22: 0x67})
            p.run(0x81B78C)
            vx = 8 * (delta - dx)
            self.assertEqual((_speed(p), p.byte(B + 17), p.byte(B + 3)), ((vx, 2014), 0xA3 | facing, 2))
            for t in range(2, 63):
                p.run(0x81B78C)
            self.assertEqual((_speed(p), p.byte(B + 3)), ((vx, 30), 2))
            # Move only the requested camera bound between the last two samples.
            p.put(0x1E60, 1542, 2)
            p.run(0x81B78C)
            self.assertEqual((p.word(B + 5), p.byte(B + 4), _speed(p), p.byte(B + 3)),
                             (1670 + delta, 48, (0, 0), 4))
            self.assertIn(0x81B811, p.trace)

    def test_slide_recovery_one_skips_then_wraps(self):
        p = Probe(self.image, db=0x86, d=B)
        put_fields(p, B, {2: 4, 3: 6, 22: 0x67, 52: 1})
        p.put(0xBA6, 0x0100, 2)
        p.run(0x848F07)
        p.run(0x81B884)
        self.assertEqual((p.byte(B + 52), p.word(B + 2), p.word(0xBA6)), (0, 0x0604, 0x0100))
        self.assertNotIn(0x81C00F, p.trace)
        p.run(0x81B884)
        self.assertEqual((p.byte(B + 52), p.word(B + 2), p.word(0xBA6)), (255, 0, 0x0303))
        self.assertIn(0x81C00F, p.trace)

    def test_jump_equal_to_limit_and_one_subpixel_faster(self):
        p = level(self.image, 8)
        p.d = B
        for vy in (-1728, -1729):
            put_fields(p, B, {2: 6, 3: 6, 22: 0x67, 30: 64, 47: 255})
            put_fields(p, B, {5: 7808, 8: 360, 28: vy & 0xFFFF, 32: 0xC42D, 34: 7808, 36: 360}, 2)
            p.put(B + 7, 0)
            p.a = 7
            p.run(0x848F07)
            p.run(0x81B931)
            self.assertEqual((position(p, B)[1], _speed(p)[1]), (360 * 256 + 64 - vy, -1792))
            self.assertEqual((0x81B9B6 in p.trace, p.byte(B + 30)), (vy == -1729, 64 if vy == -1728 else 0))

    def test_both_rooms_from_entry_through_the_next_three_choices(self):
        for stage in (8, 10):
            seed = _opening(self.image, stage)
            self.assertEqual((seed.word(B + 12), seed.byte(B + 22), seed.word(B + 8)),
                             (0x1628, 0x67, 428 if stage == 8 else 1452))
            for action, check in ((2, self._lever), (4, self._slide), (6, self._jump)):
                with self.subTest(stage=stage, action=action):
                    check(seed, stage == 10)

    def _lever(self, seed, centered):
        left = seed.word(0x1E60)
        x = 128 if centered else 208
        target = 118 if centered else 138
        vx = (target - x) * 8
        y0 = position(seed, B)[1]

        def inputs(p, t):
            if centered and t == 1:
                p.put(B + 5, left + x, 2)  # Keep the nonzero fraction on the exact center word.

        for t, p in _trajectory(seed, 2, 190, inputs=inputs):
            ascent = min(32, max(0, t - 31))
            descent = min(31, max(0, t - 117))
            y = y0 - ascent * 2014 + 32 * ascent * (ascent + 1) + 32 * descent * (descent + 1)
            if t >= 148:
                y = (y0 & ~255) | (y & 255)
            self.assertEqual(position(p, B), ((left + x) * 256 + 48 + vx * ascent, y), t)
            self.assertEqual(_speed(p), (vx, 2014 - 64 * ascent) if t < 63 else (0, -64 * descent), t)
            self.assertEqual(p.byte(B + 17) & 64, 64 if centered else 0, t)
            self.assertEqual(0x81B83F in p.trace, t == 87)
            self.assertEqual(p.byte(0x1628 + 27), int(t >= 87))
            self.assertEqual(p.word(B + 32), 0xC443 if 32 <= t < 63 else 0xC437, t)
            self.assertEqual(p.byte(B + 47), 255 if t < 148 else 0)
            if t < 190:
                self.assertEqual(p.byte(B + 3), 2 * (1 + sum(t >= u for u in (63, 117, 148, 160))), t)
            if t >= 87:
                timer = max(0, 117 - t) if t < 160 else 190 - t
                self.assertEqual(p.byte(B + 52), timer, t)

    def _slide(self, seed, centered):
        left = seed.word(0x1E60)
        x = (128 if centered else 208) * 256 + 48
        y = position(seed, B)[1]
        vx = 1536 if centered else -1536
        bounces = []

        def inputs(p, t):
            if centered and t == 1:
                p.put(B + 5, left + 128, 2)
                p.put(P + 5, left + 128, 2)
                p.put(P + 4, 0)  # Player is fractionally left but both integer words match.

        for t, p in _trajectory(seed, 4, 148, inputs=inputs):
            if 52 <= t <= 147:
                vx += 16 if vx < 0 else -16
                x += vx
                correction = min(225, max(30, x // 256)) - x // 256
                if correction:
                    x += correction * 256
                    vx = -vx
                    bounces.append((t, x, vx))
                self.assertEqual(0x81B905 in p.trace, bool(correction), t)
            self.assertEqual(position(p, B), (left * 256 + x, y), t)
            self.assertEqual(_speed(p), (vx, 0), t)
            self.assertEqual(p.word(B + 32), 0xC43B if 51 <= t < 147 else 0xC437, t)
            self.assertEqual((p.byte(B + 40), p.byte(B + 56), p.byte(B + 57)),
                             (0, 0, 1) if t < 147 else (9, 1, 0), t)
            if t in (147, 148):
                self.assertEqual(p.byte(B + 52), 177 - t)
        self.assertEqual(bounces, [(70, 57680, -1232)] if centered else [(89, 7808, 928)])

    def _jump(self, seed, centered):
        left = seed.word(0x1E60)
        x, vx = (128 * 256 + 48, 140) if centered else (208 * 256 + 48, -704)
        y0 = position(seed, B)[1]
        y, vy = y0, 2174
        actual = {}

        def inputs(p, t):
            if centered and t == 1:
                p.put(B + 5, left + 128, 2)
                p.put(P + 5, left + 163, 2)
            if t == 2:
                p.put(P + 5, left + 96, 2)  # Aim must already be locked.

        for t, p in _trajectory(seed, 6, 142, inputs=inputs):
            if 33 <= t <= 100:
                x += vx
                x += max(0, 30 - x // 256) * 256
                if t <= 94:
                    vy -= 64
                y -= vy
                vy = max(-1792, vy)
                if t == 100:
                    y = (y0 & ~255) | (y & 255)
                if t < 100:
                    actual[t] = (-_speed(p)[1], position(p, B)[1] - y0)
            self.assertEqual(position(p, B), (left * 256 + x, y), t)
            self.assertEqual(_speed(p), (vx, vy), t)
            self.assertEqual(p.byte(B + 30), 64 if t < 94 else 0, t)
            self.assertEqual(p.word(B + 32), 0xC443 if 32 <= t < 66 else 0xC437, t)
            if t < 142:
                self.assertEqual(p.byte(B + 3), 2 * (1 + sum(t >= u for u in (32, 66, 100, 112))), t)
        self.assertEqual([actual[t] for t in (66, 67, 93, 94, 99)],
                         [(2, -35836), (66, -35770), (1730, -11590), (1792, -9796), (1792, -836)])
        if COMPARE and not centered:
            _compare(self, actual)


def _compare(test, actual):
    """Isolate VerticalPhysics.Step through the last airborne Y. No geometry or actor host."""
    from native_stream_comparison import run_managed

    sources = tuple("XSharpShared/Math/Fixed/" + name + ".cs"
                    for name in ("FixedDouble", "FixedSingle", "FixedStringFormat", "RoundMode"))
    program = r"""
using XSharp.Math.Fixed;
using XSharp.Physics;
using System.Text.Json;

foreach (bool normalize in new[] { true, false })
{
    var speed = FixedSingle.FromSubpixels(-2174);
    int travel = 0;
    for (int t = 33; t <= 99; t++)
    {
        var step = VerticalPhysics.Step(speed, FixedSingle.FromSubpixels(64), 7, false, false, normalize);
        speed = step.Velocity;
        travel += speed.RawValue >> 8;
        Console.WriteLine(JsonSerializer.Serialize(new[] { normalize ? 1 : 0, t, speed.RawValue >> 8, travel }));
    }
}
"""
    rows = run_managed({}, (*sources, "XSharp.Physics/VerticalPhysics.cs"), program)
    test.assertEqual([(r[0], r[1]) for r in rows], [(k, t) for k in (1, 0) for t in range(33, 100)])
    for normalize, t, speed, travel in rows:
        dv = 2 if normalize and 67 <= t <= 93 else 0
        dy = 2 * min(28, max(0, t - 66)) if normalize else 2 * int(t >= 94)
        test.assertEqual((actual[t][0] - speed, actual[t][1] - travel), (dv, dy), (normalize, t))


if __name__ == "__main__":
    unittest.main(argv=[a for a in sys.argv if a != "--compare-managed"])

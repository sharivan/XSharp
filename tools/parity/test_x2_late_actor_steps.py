"""X2 USA opening convoy retirement, recoil recovery and player wait actions."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import C, N, Z, Probe
import test_x2_bank08_player as terrain
from test_x2_bank08_spikes import prepare


D = 0x09D8
SCENARIOS = [(armor, wall) for wall in range(5) for armor in (0, 1)]


def speed(value):
    return (value ^ 32768) - 32768


def player(image, x, y, armor, wall):
    p = Probe(image, db=6)
    cells = [(k, 192, 0x3B) for k in range(0, 256, 16)]
    if wall:
        cells.extend((112, k, 0x3B) for k in range(128, 192, 16))
    terrain.X2Bank08Player.terrain(p, cells)
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0x6620, 0)
    prepare(p, x, y, x, y, armor, False)
    for off, value in ((0, 1), (1, 2), (0x11, 64), (0x1E, 64), (0x2B, 4 if y == 175 else 0),
                       (0x50, 0xFF), (0x67, 3), (0x69, 64), (0x6F, 0x49)):
        p.put(D+off, value)
    for a, v in ((D+0x5C, 0x178), (D+0x5F, 0xFA80), (0x09D6, 35201), (0x1E68, 256), (0x1E6C, 256)):
        p.put(a, v, 2)
    p.put(0x1F18, 9)
    return p


def point(p):
    return 256*p.word(D+5)+p.byte(D+4), 256*p.word(D+8)+p.byte(D+7)


def hurt_samples(image, armor, wall, *, y=175, visits=32):
    """Hit request before visit 1. Post-CF10 contact feeds the next player pass."""
    p = player(image, 137 if wall >= 3 else 136, y, armor, wall)
    p.put(D+0x26, 2)
    p.run(0x08DBE4)
    if (p.byte(0x0A7B), p.byte(0x09FF)) != (0x8E, 0x80 | (14 + armor)):
        raise AssertionError("Required a surviving two-point hit")
    rows, requested = [], []
    write = p._write

    def observe(address, value, bits):
        if p.trace[-1] == 0x00CF12 and address & 65535 == 0x1F2E:
            requested.append(point(p))
        write(address, value, bits)

    p._write = observe
    for t in range(1, visits+1):
        for a in (0x09D3, 0xA4, *range(0xE8, 0xEE)):
            p.put(a, 0)
        p.put(0x09CC, t)
        left = int(wall >= 2 and t >= (6 if wall == 4 else 2))
        p.put(D+0x37, left*2)
        old = p.byte(D+0x2B) | p.byte(D+0x2C)
        p.run(0x00CE73, limit=19000)
        if p.byte(D+0x5E) != old:
            raise AssertionError("Player did not retain the previous contact pair")
        if t == 1:
            order = (0x089428, 0x0899D6, 0x08BE74, 0x089A16, 0x00CF10)
            if tuple(pc for pc in p.trace if pc in order) != order or 0x089A1A in p.trace:
                raise AssertionError("Unexpected order for the first hurt action")
        if 0x089A55 in p.trace:
            order = (0x089A4A, 0x089A55, 0x089A58, 0x089A5F, 0x089A6D, 0x00CF10)
            if tuple(pc for pc in p.trace if pc in order) != order:
                raise AssertionError("Expected a wall request before final motion and terrain")
        if len(requested) != t:
            raise AssertionError("Expected one terrain pass after the player")
        x, observed_y = point(p)
        rows.append(dict(t=t, x=x, y=observed_y, requestedX=requested[-1][0], requestedY=requested[-1][1],
                         vx=speed(p.word(D+26)), vy=-speed(p.word(D+28)), hurt=int(p.byte(D+2) == 14),
                         timer=p.byte(D+0x6B), action=p.byte(D+2), step=p.byte(D+3), left=left,
                         contact=old, nextContact=p.byte(D+0x2B) | p.byte(D+0x2C),
                         marker=p.byte(D+0x0F),
                         remaining=p.byte(D+0x13), wallExit=int(0x089A55 in p.trace),
                         scriptExit=int(0x089A2B in p.trace), gravity=int(0x089A6D in p.trace),
                         floorReset=int(0x089A67 in p.trace), effect=int(0x08C232 in p.trace),
                         inhibit=p.byte(D+0x30), combined=p.byte(D+0x8A), hp=p.byte(D+39) & 127))
    p._write = write
    return rows



def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2LateActorSteps(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_idle_uses_previous_facing_then_stops_at_wall_contact(self):
        # $08:9706 reads the previous facing. The next active $02 or
        # $04 step supplies contact for the following walk handler.
        for right in (0, 1):
            for turn in (0, 1):
                for resume in (0, 3):
                    x = 105 if right else 134
                    p = player(self.image, x, 175, 0, True)
                    face = 0x40 * (right ^ turn)
                    side = 2 - right
                    for k, v in ((0x11, face | 0x22), (0x69, face), (0x4F, resume),
                                 (0x37, side), (0x2B, 4 | side)):
                        p.put(D + k, v)
                    walk = (4 if resume else 2) if turn else 0
                    pose = 3 if resume else 0x51
                    speed = ((1 if right else -1) * (376 if resume else 256)) & 65535
                    for tick in range(4):
                        for a in (0x09D3, 0xA4, *range(0xE8, 0xEE)):
                            p.put(a, 0)
                        p.run(0xCE73, limit=17000)
                        with self.subTest(right=right, turn=turn, resume=resume, tick=tick):
                            if not tick:
                                self.assertIn(0x08D60C, p.trace)
                            moving = turn and tick in (1, 2)
                            fraction = (speed & 255) if turn and tick else 0
                            self.assertEqual((p.byte(D + 2), p.byte(D + 0x17) & 127, p.byte(D + 0x2B),
                                              p.word(D + 0x1A), point(p)),
                                             (walk if tick < 2 else 0, pose if moving else 0,
                                              4 | side if tick == 1 and turn else 4,
                                              speed if moving else 0, (x * 256 + fraction, 175 * 256)))

    def test_group_fall_waits_per_member_and_submits_once_after_crossing(self):
        # Controlled equivalent of the post-decision visit 750 in
        # test_x2_bank02_actors. The clock below starts at the next item pass.
        for member in range(5):
            d = 0x1518 + 48 * member
            p = self.probe(d)
            for a, value in ((0, 1), (10, 9), (11, member)):
                p.put(d + a, value)
            for a, value in ((d + 5, 6327), (d + 8, 973), (0x1E5D, 6112), (0x1E60, 800),
                             (0x09DD, 6190), (0x09E0, 951)):
                p.put(a, value, 2)
            p.run(0x07F22A)
            delay = 2 * (member + 1)
            self.assertEqual((p.byte(d+1), p.byte(d+45)), (2, delay))
            p.put(d + 1, 4)
            p.put(d + 39, 8)
            p.put(d + 40, 16)
            p.run(0x07F423)
            self.assertEqual((p.word(d+1), p.byte(d+38), p.word(d+30)), (0xA04, delay, 64))
            for visit in range(1, delay + 21):
                p.put(0x09CC, (750 + visit) & 255)
                p.run(0x07F22A)
                moves = max(0, visit - delay)
                self.assertEqual(p.trace.count(0x07F4BC), int(moves > 0))
                self.assertEqual((p.word(d+5), p.word(d+8)*256 + p.byte(d+7)),
                                 (6327, 973*256 + 32*moves*(moves+1)))
                self.assertEqual((p.byte(d+38), p.word(d+28)),
                                 (max(0, delay-visit), -64*moves & 65535 if moves < 20 else 256))
                self.assertEqual((p.word(d+1), p.byte(d+39), p.byte(d+40)),
                                 (0xA04, 8, 16) if moves < 20 else (0xA06, 0, 4))
            # The same pass can program a new speed after both cursors were cleared.
            path = (0x07F4D2, 0x07F4D9, 0x07F4F4, 0x08C673, 0x00D859)
            self.assertEqual(tuple(pc for pc in p.trace if pc in path), path)
            self.assertEqual((p.byte(d), p.word(d+8), p.byte(d+7)), (1, 1025, 128))
            p.run(0x07F22A)
            self.assertIn(0x07F4D5, p.trace)
            self.assertNotIn(0x00D859, p.trace)
            self.assertEqual((span(p, d, 4), p.word(d+8), p.word(d+28)), (bytes(4), 1025, 256))

    def test_fall_checks_unsigned_integer_after_fractional_integration(self):
        d = 0x1518
        for y, frac, crossed in ((1023, 191, False), (1023, 192, True), (65535, 190, True),
                                 (65535, 192, False)):
            p = self.probe(d)
            for off, value in ((1, 4), (7, frac), (30, 64), (39, 8), (40, 16)):
                p.put(d + off, value)
            p.put(d + 8, y, 2)
            p.run(0x07F4B4)
            self.assertEqual(p.word(d+8) * 256 + p.byte(d+7), (y*256 + frac+64) & 0xFFFFFF)
            self.assertEqual((p.byte(d+1), p.word(d+39), p.p & C, p.m, p.ix),
                             (6, 0, C, 8, 8) if crossed else (4, 0x1008, 0, 8, 8))

    def test_hurt_resume_depends_on_script_contact_and_live_horizontal_input(self):
        for armor, wall in SCENARIOS:
            with self.subTest(armor=armor, wall=wall):
                expected = (31, 22)[armor] if wall < 2 else 6 if wall == 2 else 8
                rows = hurt_samples(self.image, armor, wall)
                self.assertEqual({r["hp"] for r in rows}, {14 + armor})
                self.assertEqual([r["t"] for r in rows if r["hurt"]], list(range(1, expected)))
                self.assertEqual([r["t"] for r in rows if r["wallExit"]], [expected] if wall >= 2 else [])
                self.assertEqual([r["t"] for r in rows if r["scriptExit"]], [expected] if wall < 2 else [])
                self.assertEqual([r["t"] for r in rows if r["effect"]], [] if armor else [5])
                first = rows[0]
                self.assertEqual((first["x"], first["y"], first["vx"], first["vy"], first["step"]),
                                 ((137 if wall >= 3 else 136) * 256, 175 * 256, -138, -256 if armor else -512, 2))
                for r, s in zip(rows, rows[1:]):
                    self.assertEqual(r["nextContact"], s["contact"])
                if wall:
                    self.assertEqual(next(r["t"] for r in rows if r["contact"] & 2), 8 if wall >= 3 else 6)
                before, end, after = rows[expected-2:expected+1]
                self.assertEqual((before["timer"], end["timer"], after["timer"]), (0, 60, 59))
                self.assertEqual((end["action"], end["step"], end["gravity"]),
                                 (0, 0, 0) if wall < 2 else (18, 0, 1))
                if wall < 2:
                    self.assertTrue(before["marker"] & 128)
                    self.assertEqual(next(r["t"] for r in rows if r["floorReset"]), 10 if armor else 18)
                    self.assertEqual((before["x"], before["y"], before["vy"]),
                                     (end["x"], end["y"], 64))
                    self.assertEqual((end["vx"], end["vy"]), (-138, 64))
                else:
                    self.assertEqual((end["contact"], end["left"], end["marker"]), (2, 1, 0))
                    self.assertEqual(end["requestedY"] - before["y"], before["vy"] + 64)
                    self.assertEqual(end["y"] - end["requestedY"], 512 if armor and wall == 2 else 0)

    def test_air_exit_and_inhibit_visible_through_last_decrement(self):
        for armor in (0, 1):
            end = (31, 22)[armor]
            rows = hurt_samples(self.image, armor, 0, y=96, visits=end+61)
            before, exit_row, after = rows[end-2:end+1]
            self.assertEqual((exit_row["t"], exit_row["action"], exit_row["step"], exit_row["gravity"]),
                             (end, 8, 2, 0))
            self.assertEqual((before["marker"], exit_row["marker"], exit_row["timer"], after["timer"]),
                             (128, 0, 60, 59))
            self.assertEqual((before["x"], before["y"], before["vx"], before["vy"]),
                             (exit_row["x"], exit_row["y"], -138, 1024 if armor else 1344))
            self.assertEqual([r["timer"] for r in rows[end-1:]], list(range(60, -1, -1)) + [0])
            self.assertEqual([(r["inhibit"], r["combined"]) for r in rows[-3:]], [(8, 8), (0, 8), (0, 0)])

    def test_hurt_signed_difference_uses_n_and_completion_preempts_wall(self):
        for raw in (0xFA7F, 0xFA80, 0xFA81, 0x7A80, 0x7A81):
            p = self.probe(D)
            p.put(D + 28, raw, 2)
            p.run(0x089A1A, stop={0x089A25})
            flags = (C if raw <= 0xFA80 else 0) | (Z if raw == 0xFA80 else 0)
            if (0xFA80 - raw) & 0x8000:
                flags |= N
            self.assertEqual((p.m, p.ix, p.p & (C | N | Z)), (16, 8, flags))
            self.assertEqual(p.word(D+28), raw if flags & N else 0xFA80)
        for contact in (2, 6):
            p = self.probe(D)
            for off, value in ((2, 14), (3, 2), (15, 128), (0x37, 2), (0x5E, contact)):
                p.put(D+off, value)
            p.run(0x08962F)
            self.assertNotIn(0x089A55, p.trace)
            self.assertNotIn(0x089A6D, p.trace)
            self.assertEqual((p.word(D+2), p.byte(D+0x6B)), (0x208 if contact == 2 else 0, 60))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3 for X3 USA")
    def test_x3_hurt_body_and_wall_timing(self):
        import test_x3_player_actions as x3

        image = load_game("X3")

        def collect(is_x3, body, wall_visit):
            if is_x3:
                p = x3.player(image, 14)
                p.put(0x1FD1, 4 if body else 0)
                p.put(0x1FFF, (0, 128, 160)[body])
            else:
                p = player(self.image, 136, 175, body, False)
                p.put(D+2, 14, 2)
            p.d = D
            p.put(D+0x69, 64)
            rows = []
            for t in range(1, 33):
                p.put(D+0x37, 2 if wall_visit else 0)
                p.put(D+0x5E, 2 if wall_visit == t else 0 if wall_visit else 4)
                p.run(0x04823F if is_x3 else 0x08962F, limit=3700)
                effect = (0x0486F4 if is_x3 else 0x089A88) in p.trace
                rows.append((p.word(D+2), p.byte(D+0x6B), p.byte(D+15), p.byte(D+19),
                             speed(p.word(D+26)), speed(p.word(D+28)), effect))
                if p.byte(D+2) != 14:
                    break
            return rows

        for wall_visit in (0, 2, 6, 8, 22, 31):
            for armor in (0, 1):
                with self.subTest(contact=wall_visit, armor=armor):
                    rows = collect(False, armor, wall_visit)
                    self.assertEqual(rows, collect(True, armor, wall_visit))
                    if armor:
                        self.assertEqual(rows, collect(True, 2, wall_visit))
                    final = (31, 22)[armor]
                    if 0 < wall_visit < final:
                        self.assertEqual((len(rows), rows[-1][:2]), (wall_visit, (18, 60)))
                    else:
                        self.assertEqual((len(rows), rows[-1][:2]), (final, (0x208 if wall_visit else 0, 60)))

    def test_wait_request_falls_then_restarts_one_visit_after_losing_support(self):
        p = player(self.image, 136, 168, 0, 0)
        p.run(0x08DCDD)
        self.assertEqual((p.byte(0x0A7B), p.byte(0x0A46)), (0x9E, 128))
        seen = {}
        for t in range(1, 15):
            if t == 11:
                # Replace the synthetic support cell, retaining the previous contact.
                terrain.X2Bank08Player.terrain(p, [(128, 192, 0)])
            for a in (0x09D3, 0xA4, *range(0xE8, 0xEE)):
                p.put(a, 0)
            p.put(0x09CC, t)
            p.run(0xCE73, limit=19000)
            self.assertEqual((p.byte(D+2), p.byte(0x0A7B)), (0x1E, 0))
            seen[t] = (p.byte(D+3), p.byte(D+0x5E), p.byte(D+0x2B), p.byte(D+19),
                       p.word(D+8), p.byte(D+7), speed(p.word(D+28)))
            self.assertEqual(0x08A79B in p.trace, t == 12)
            self.assertEqual(0x08A78F in p.trace, 7 <= t <= 12)
        self.assertEqual(seen[1], (2, 0, 0, 4, 168, 0, 0))
        self.assertEqual(seen[5], (2, 0, 4, 4, 175, 128, -256))
        self.assertEqual(seen[6], (4, 4, 4, 80, 175, 128, -256))
        self.assertEqual(seen[11], (4, 4, 0, 75, 175, 128, -256))
        self.assertEqual(seen[12], (0, 0, 0, 74, 175, 128, -256))
        self.assertEqual(seen[13], (2, 0, 0, 4, 175, 128, 0))
        self.assertEqual(seen[14], (2, 0, 0, 4, 175, 192, -64))

    def test_wait_ground_alias_and_airborne_post_motion_cap(self):
        for action, expected in ((0x1E, 0), (0x46, 4)):
            p = self.probe(D)
            p.put(D+2, action)
            p.put(D+0x5E, 4)
            p.run(0x08962F)
            self.assertEqual((p.byte(D+3), p.byte(D+19)), (4, 80))
            p.put(D+0x5E, 0)
            p.run(0x08962F)
            self.assertIn(0x08A78F, p.trace)
            self.assertEqual((p.byte(D+3), p.byte(D+19)), (expected, 79))

        p = self.probe(D)
        p.put(D + 2, 0x21E, 2)
        p.put(D + 28, 0xFA80, 2)
        p.put(D + 30, 64)
        p.put(D + 0x5F, 0xFA80, 2)
        p.run(0x08962F)
        self.assertEqual((p.word(D+8), p.byte(D+7), p.word(D+28)), (5, 192, 0xFA80))
        self.assertLess(p.trace.index(0x00D919), p.trace.index(0x08A78A))


if __name__ == "__main__":
    unittest.main()

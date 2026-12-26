"""X2 USA Flame Stag entry and head probes."""

import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_placements import DIRECTORIES, decode_directory
from native_probe import C, M, X, Probe
from test_x2_bank01_pickups import foreground


BODY = 0x0D18
HEAD = BODY + 64
WEAPON = 0x10D8
# Placement index, player X and Y, camera left and minimum Y.
ROOMS = {4: (103, 3384, 671, 3328, 480), 12: (23, 1352, 1455, 1280, 1264)}
COMMANDS = {0x849D: lambda p: None, 0x8457: lambda p: None}


def room(image, stage):
    p = foreground(image, stage)
    index, x, y, left, top = ROOMS[stage]
    actor = decode_directory(image, DIRECTORIES["X2"])[stage][2][index]
    if (actor.kind, actor.selector, actor.parameter) != (3, 0x38, 0):
        raise ValueError("Unexpected placement")
    p.put(BODY, 1)
    p.put(BODY + 10, actor.selector)
    p.put(BODY + 11, actor.parameter)
    for a, value in ((0x1E5D, left), (0x1E60, top), (0x1E78, top), (0x09DD, x),
                     (0x09E0, y), (BODY + 5, actor.x), (BODY + 8, actor.y)):
        p.put(a, value, 2)
    p.put(0x1E59, 4)
    p.put(0x09FF, 16)
    p.put(0x1F39, 1)
    return p


def visit(p, t):
    """Hold camera and player, drain output queues and retain the native order of pools."""
    p.d = 0
    p.p |= M | X
    p.put(0x09CC, t & 255)
    for a in (0xE9, 0xEA, 0x09D3, 0x1F38, 0xA4):
        p.put(a, 0)
    p.run(0xCEAB, stop={0xCF3C}, hooks=COMMANDS, limit=30000)


def _row(p):
    return dict(x256=p.word(BODY + 5) * 256 + p.byte(BODY + 4),
                y256=p.word(BODY + 8) * 256 + p.byte(BODY + 7),
                right=bool(p.byte(BODY + 17) & 64), flags=p.byte(BODY + 15), pose=p.byte(BODY + 23) & 127,
                headX=p.word(HEAD + 5), headY=p.word(HEAD + 8),
                headRight=bool(p.byte(HEAD + 17) & 64), headFlip=bool(p.byte(HEAD + 17) & 128),
                script=p.byte(HEAD + 53), headPose=p.byte(HEAD + 23) & 127,
                powered=bool(p.byte(0x7FCD91)))


def entry(image, stage):
    """Admit on visit zero. Clear the loader for visit one, leaving the two real actor slots."""
    p = room(image, stage)
    visit(p, 0)
    p.put(0x40, 0)
    for t in range(1, 256):
        visit(p, t)
        if 0x04C98C not in p.trace:
            raise ValueError("Head update missing")
        yield t, p
        if p.byte(BODY + 1) == 2:
            return
    raise ValueError("Combat not reached")


def entry_head_samples(image, stage=4):
    """Every head update from spawn through the first player release, inclusive."""
    return {t: _row(p) for t, p in entry(image, stage)}


def head_anchor_samples(image, x=100, y=160):
    """Isolate the 38 table rows with a body in each orientation and a new head."""
    rows = {}
    for right in (False, True):
        for index in range(38):
            p = Probe(image, db=6, d=HEAD, p=C)
            p.put(BODY + 5, x, 2)
            p.put(BODY + 8, y, 2)
            p.put(BODY + 15, index | 192)
            p.put(BODY + 17, 64 if right else 0)
            p.put(HEAD, 1)
            p.put(HEAD + 10, 0x0238, 2)
            p.put(HEAD + 51, BODY, 2)
            p.run(0x04BE8F, limit=2500)
            rows[right, index] = _row(p)
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank04Stag(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_admission_priority_and_resource_poll(self):
        for stage in (4, 12):
            for busy in (0, 2):
                for cleared in (0, 64):
                    p = self.probe(BODY)
                    p.put(BODY, 1)
                    p.put(BODY + 10, 0x38)
                    p.put(0x09FF, 16)
                    p.put(0x1FAD, stage)
                    p.put(0x09DA, busy)
                    p.put(0x1FC9, cleared)
                    p.run(0x04BE8F, hooks=COMMANDS)
                    if stage == 12 and busy:
                        self.assertEqual((p.byte(BODY), p.byte(BODY + 2), p.byte(0x0A7B)), (1, 0, 0))
                        self.assertNotIn(0x08E2DF, p.trace)
                    elif stage == 4 and cleared:
                        self.assertEqual((p.byte(BODY), p.byte(0x1FC9), p.byte(0x1F36)), (0, 255, 1))
                        self.assertNotIn(0x08DCDD, p.trace)
                    else:
                        self.assertEqual((p.byte(BODY + 2), p.byte(0x0A7B)), (2, 158))
                        self.assertEqual((p.byte(0x1F18), p.word(0x40), p.word(0x42)),
                                         (5, 0x0101, 0xAD38) if stage == 4 else (0, 0, 0))
                        self.assertNotIn(0x04BEE4, p.trace)
                        p.put(0x40, 1)
                        p.run(0x04BE8F, hooks=COMMANDS)
                        self.assertNotIn(0x00DA22, p.trace)
                        self.assertEqual(p.byte(BODY + 2), 2)

    def test_real_stage_four_loader_delivers_key_5d_to_both_roles(self):
        p = room(self.image, 4)
        visit(p, 0)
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
            p.run(0x80F8, stop={0xADC6}, limit=270000)
        finally:
            p.byte = original
        self.assertEqual(polls, [(1, 0, 0, 0)] + [(2, 94, 0, 0)] * 2 + [(2, 93, 0, 0)] +
                         [(2, 93, 8, 32)] * 7 + [(2, 93, 8, 27)])
        self.assertEqual((p.trace.count(0xB25E), p.trace.count(0xAE17), p.byte(0x40), p.db), (2, 2, 0, 6))
        self.assertEqual((p.byte(0x7F825D), p.byte(0x7F835D)), (0, 0x29))
        visit(p, 1)
        self.assertEqual((p.byte(BODY + 17), p.byte(BODY + 54), p.byte(HEAD + 17)), (0x69, 8, 0x6B))

    def test_double_origin_write_retains_fractions_and_full_pool_reaches_the_weapon_slot(self):
        for saturated in (False, True):
            p = room(self.image, 4)
            p.d = BODY
            for k, v in ((4, 143), (7, 199), (62, 65), (63, 1)):
                p.put(BODY + k, v)
            p.run(0x04BE8F, hooks=COMMANDS)
            p.put(0x40, 0)
            if saturated:
                for d in range(HEAD, WEAPON, 64):
                    p.put(d, 1)
            p.put(WEAPON, 0x0201, 2)
            p.put(WEAPON + 10, 0x0123, 2)
            p.put(WEAPON + 51, 0xABCD, 2)
            p.run(0x04BE8F, hooks=COMMANDS, limit=4000)
            writes = [value for addr, value in p.writes if addr - BODY in (5, 6, 8, 9)]
            self.assertEqual(bytes(writes), b"".join(v.to_bytes(2, "little") for v in (3536, 256, 3384, 543)))
            self.assertEqual((p.byte(BODY + 4), p.byte(BODY + 7), p.word(BODY + 62)), (143, 199, 0x0100))
            self.assertEqual((p.word(BODY + 32), p.word(0x1F1F), p.m, p.ix), (0xD04E, BODY, 8, 8))
            self.assertEqual(0x00DAFA in p.trace, saturated)
            self.assertEqual((p.word(WEAPON), p.word(WEAPON + 10), p.word(WEAPON + 51)),
                             (0x0202, 0x0238, BODY) if saturated else (0x0201, 0x0123, 0xABCD))
            if not saturated:
                self.assertEqual((p.byte(HEAD), p.word(HEAD + 10), p.word(HEAD + 51)), (1, 0x0238, BODY))

    def test_all_anchor_rows_both_facings_and_zero_boundary_on_x(self):
        for x, y in ((100, 160), (0, 0), (65535, 65535)):
            deltas = [0, 0]
            for (right, index), row in head_anchor_samples(self.image, x=x, y=y).items():
                script, sx, sy, flip = read(self.image, 0x06D0CC + 4 * index, 4)
                dx = ((sx + 128) % 256 - 128) * (-1 if right else 1)
                dy = (sy + 128) % 256 - 128
                carry, out_x = divmod(x + (dx & 65535), 65536)
                self.assertEqual((row["headX"], row["headY"]), (out_x, (y + dy + carry) & 65535))
                self.assertEqual((row["script"], row["headRight"], row["headFlip"]),
                                 (script, right ^ bool(flip & 64), bool(flip & 128)))
                deltas[right] += carry
            self.assertEqual(deltas, {100: [22, 11], 0: [0, 0], 65535: [33, 33]}[x])

    def test_same_head_anchor_can_change_y_when_x_crosses_the_carry_boundary(self):
        for x, carry in ((13, 0), (14, 1), (15, 1)):
            for incoming in (0, C):
                p = self.probe(HEAD, p=incoming, ix=16, x=BODY)
                p.put(BODY + 5, x, 2)
                p.put(BODY + 8, 160, 2)
                p.put(BODY + 15, 14)
                p.run(0x04C98C, stop={0x04C9B6})
                self.assertEqual((p.word(HEAD + 5), p.p & C, p.m, p.ix), ((x - 14) & 65535, carry, 16, 16))
                self.assertEqual((p.byte(0x070000), p.word(0x06FFFF) >> 8), (242, 242))
                p.run(0x04C9B6, stop={0x04C9C7})
                self.assertEqual((p.a, p.p & C), (65536 - 22, carry))
                p.run(0x04C9C7, stop={0x04C9CC})
                self.assertEqual(p.word(HEAD + 8), 138 + carry)

    def test_stage_four_and_rematch_through_unlock_with_every_head_position(self):
        for stage, wall, wall_x, wall_y, wall_frac, land, land_x, land_frac, release, carried in (
            (4, 26, 3557, 624, 64, 58, 3480, 128, 237, 203),
            (12, 22, 1493, 1384, 192, 59, 1394, 0, 238, 208),
        ):
            extra, changes, ticks = [], {}, []
            for t, p in entry(self.image, stage):
                row = _row(p)
                changes.setdefault((p.byte(BODY + 1), p.byte(BODY + 3)), t)
                self.assertEqual(row["powered"], stage == 12)
                self.assertLess(p.trace.index(0x04BF82), p.trace.index(0x04C98C))
                self.assertEqual((p.word(HEAD + 51), p.byte(HEAD + 16), p.byte(HEAD + 18)), (BODY, 93, 8))
                self.assertEqual(p.byte(HEAD + 17) & 14, 12 if stage == 12 else 2)
                if t == 1:
                    _, x, y, left, top = ROOMS[stage]
                    self.assertEqual((row["x256"], row["y256"], row["flags"], row["pose"]),
                                     (x * 256, (y - 128) * 256, 142, 35))
                    self.assertEqual((row["headX"], row["headY"], row["script"], row["headPose"]),
                                     (x + 14, y - 150, 5, 14))
                if t == wall:
                    self.assertEqual((row["x256"], row["y256"], row["flags"]),
                                     (wall_x * 256, wall_y * 256 + wall_frac, 15))
                    self.assertEqual((row["headX"], row["headY"]), (wall_x - 4, wall_y - 36))
                if t == wall + 15:
                    self.assertEqual((row["right"], p.word(BODY + 26), p.word(BODY + 28)), (False, 0xFB80, 0))
                    self.assertEqual((p.word(BODY + 5), p.word(BODY + 8)), (wall_x, wall_y))
                if t == land:
                    self.assertEqual((row["x256"], row["y256"]), (land_x * 256 + land_frac, (y - 8) * 256 + land_frac))
                if 0x04C05C in p.trace:
                    self.assertNotIn(0x04C087, p.trace)
                    ticks.append(t)
                self.assertEqual(p.byte(BODY + 39), (128 | len(ticks)) if ticks else 0)
                if t == release:
                    self.assertEqual((p.word(BODY + 2), p.byte(0x0A7B)), (4, 128))
                self.assertEqual((p.word(0x1E5D), p.word(0x1E60)), (left, top))
                _, _, sy, _ = read(self.image, 0x06D0CC + 4 * (row["flags"] & 63), 4)
                expected = (row["y256"] >> 8) + ((sy + 128) % 256 - 128)
                self.assertEqual(row["headY"] - expected, int(row["headX"] < (row["x256"] >> 8)))
                if row["headY"] != expected:
                    extra.append(t)
            self.assertEqual((extra[0], len(extra)), (wall, carried))
            self.assertEqual(ticks, list(range(release - 64, release, 2)))
            self.assertEqual(changes, {(0, 2): 1, (0, 4): wall, (0, 6): land, (0, 8): land + 31,
                                       (0, 10): land + 55, (2, 0): release})

    def test_head_tick_continues_when_hidden_and_two_retirement_paths_return_different_widths(self):
        for mode, hp, alive, ix in ((0, 0, True, 8), (2, 1, True, 8), (2, 128, False, 16), (4, 12, False, 8)):
            p = self.probe(HEAD)
            p.put(BODY + 1, mode)
            p.put(BODY + 39, hp)
            p.put(BODY + 5, 100, 2)
            p.put(BODY + 8, 160, 2)
            p.put(HEAD, 1)
            p.put(HEAD + 10, 0x0238, 2)
            p.put(HEAD + 51, BODY, 2)
            p.put(0x7FCD90, 1)
            p.run(0x04BE8F)
            self.assertEqual((bool(p.byte(HEAD)), p.ix, 0x04CA07 in p.trace), (alive, ix, not alive))
            self.assertNotIn(0x00D859, p.trace)
            if not alive:
                continue
            self.assertEqual((p.byte(HEAD + 53), p.byte(HEAD + 23) & 127), (1, 3))
            p.put(0x7FCD90, 0)
            p.put(0x7FCD91, 4)
            p.run(0x04BE8F)
            self.assertEqual((p.byte(HEAD + 23) & 127, p.byte(HEAD + 17) & 14), (4, 12))
            self.assertIn(0x00D859, p.trace)
            self.assertNotIn(0x08C690, p.trace)
            p.put(BODY + 15, 21)
            p.run(0x04BE8F)
            self.assertLess(p.trace.index(0x08C690), p.trace.index(0x08C673))
            self.assertEqual((p.byte(HEAD + 53), p.byte(HEAD + 17) & 192), (21, 192))

    def test_corner_prefers_landing_after_integration_and_before_return(self):
        p = room(self.image, 4)
        visit(p, 0)
        p.put(0x40, 0)
        visit(p, 1)
        p.put(BODY + 28, -1536, 2)
        p.d = BODY
        pending = []

        def corner(cpu):
            pending.append((cpu.word(BODY + 5), cpu.word(BODY + 8), cpu.byte(BODY + 7), cpu.word(BODY + 28)))
            cpu.put(BODY + 43, 5)

        p.run(0x04BE8F, hooks={0x08CD5E: corner}, limit=3000)
        self.assertEqual(pending, [(3391, 549, 64, 0xF9C0)])
        self.assertEqual((p.byte(BODY + 3), p.word(BODY + 28), p.byte(BODY + 19)), (6, 0xFA00, 1))
        self.assertLess(p.trace.index(0x04BFE0), p.trace.index(0x04BFF6))
        self.assertNotIn(0x04BFF2, p.trace)


if __name__ == "__main__":
    unittest.main()

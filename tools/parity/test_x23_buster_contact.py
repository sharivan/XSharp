"""B180. Timed release, physical impact and immediate scanner reentry in X2/X3 USA."""
from copy import deepcopy
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_probe import M, X, Probe
import native_x2_burner_contact as solar
import test_x2_boss_victory as x2
from test_x2_bank08_charge_switch import arm, empty_queues
import test_x3_boss_defeat as x3
import test_x3_crablaster_drill as crab
from test_x3_b167_fang import read_cells
from test_x3_frost_scan import tick


REPLAY = __name__ == "__main__" and sys.argv[1:] == ["--replay"]
P, D, W = 0x09D8, 0x0D18, 0x10D8
TIERS = ((0, 0, 1), (2, 1, 1), (8, 3, 2))
TIMERS = (0, 0x34, 0x37, 0x39, 0x35, 0x35, 0x38, 0x35, 0x35)
ROWS = {
    "X2": (22, 9, 8, 14, 6, 7, 13, 15),
    "X3": (19, 18, 23, 24, 25, 21, 22, 20),
}
CELLS = {
    "X2": (0xF6DB, 0xF560, 0xF53A, 0xF61D, 0xF4EE, 0xF514, 0xF5F7, 0xF643),
    "X3": (0xE771, 0xE74B, 0xE809, 0xE82F, 0xE855, 0xE7BD, 0xE7E3, 0xE797),
}


def player(image, game, armor):
    p = arm(image, 0)
    p.put(0x1FD0, armor if game == "X2" else 0)
    p.put(0x1FD1, armor if game == "X3" else 16)
    if game == "X3":
        p.put(P+32, 0xB404, 2)
        p.put(0x1FD2, 16)
    return p


def boss2(image, stage):
    """Take the existing marker fixture just before the post-action call."""
    site = x2.BODIES[stage][-1]
    run = Probe.run
    stops = []

    def before(self, start, **kwargs):
        if self.d == D and start == site:
            stops.append(site)
            return
        return run(self, start, **kwargs)

    with patch.object(Probe, "run", before):
        p = x2.receiver(image, stage, hp=24)
    if stops != [site]:
        raise AssertionError("Missed the X2 contact boundary")
    return p


def launch(p, game, request, pose):
    p.d = P
    p.put(P+89, request)
    for off in (55, 59):
        p.put(P+off, 0 if request else 64)
    p.a = pose
    p.run(0x08B711 if game == "X2" else 0x04A407, limit=7000)
    if (0x08B86A if game == "X2" else 0x04A50A) not in p.trace or p.word(W) != 1:
        raise AssertionError("No new weapon at $10D8")


def for_boss(p, game, request):
    # Remove the fixture pellet. Run the launcher and the original weapon pass
    # with the receiver held at its pre-scan boundary until a descriptor exists.
    for a in range(W, W+64):
        p.put(a, 0)
    p.p |= M | X
    if game == "X3":
        p.put(P+5, p.word(D+5)-14, 2)
        p.put(P+8, p.word(D+8)+4, 2)
    for off, value in ((17, 64), (105, 64), (103, 3), (53, 0), (125, 0)):
        p.put(P+off, value)
    launch(p, game, request, 2 if game == "X2" else 0)
    for age in range(2):
        empty_queues(p)
        p.d = 0
        p.p |= M | X
        p.run(0x00D0A0 if game == "X2" else 0x00DB9F, limit=7000)
        if p.word(W+32):
            return age, p.word(W+32)
    raise AssertionError("Missing buster descriptor")


def impact(p, site, lookup, base):
    """Observe the actual indexed damage load before the receiver changes rows."""
    reads = []
    read = p.byte

    def watch(address):
        value = read(address)
        if p.trace and p.trace[-1] == lookup:
            row = read(D+40)
            if (p.db, p.m, p.ix, p.d, p.x, address) != (6, 8, 16, D, W, base+p.y):
                raise AssertionError("Unexpected lookup context")
            index = read(base+2*row) + 256*read(base+2*row+1) + read(W+10)
            if index != p.y:
                raise AssertionError("Unexpected row offset or column")
            reads.append((row, address, value))
        return value

    with patch.object(p, "byte", watch):
        p.run(site, limit=7000)
    return reads


def enemy(image, game):
    if game == "X2":
        return solar.approach(solar.stage(image, False), 32), solar.BODY
    p = crab.initial(image)
    for t in range(-42, 0):
        crab.frame(p, t)
    for a, v in ((0x1FD1, 0), (P+17, 64), (P+105, 64), (P+51, 0), (P+103, 3),
                 (P+2, 0), (P+3, 2)):
        p.put(a, v)
    return p, crab.BODY


@unittest.skipUnless(REPLAY, "Supply X2 and X3 USA and run with --replay")
class BusterContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: load_game(g) for g in ("X2", "X3")}

    def test_charge_boundaries_and_stored_order(self):
        for game, image in self.images.items():
            entry = 0x08BBD1 if game == "X2" else 0x04AB61
            for armor in (0, 2):
                p = player(image, game, armor)
                for n in range(201):
                    empty_queues(p)
                    p.put(0x09CC, n)
                    p.run(entry, limit=4500)
                    if n not in (19, 20, 79, 80, 139, 140, 199, 200):
                        continue
                    with self.subTest(game=game, armor=armor, count=n):
                        q = deepcopy(p)
                        q.put(P+55, 0)
                        q.run(entry, limit=4500)
                        stock = (2 if n == 200 else 1) if armor and n >= 140 else 0
                        phase = 2 if n < 20 else 4 if n < 80 else 6 + 2*stock
                        request = {4: 2, 6: 8}.get(phase, 0)
                        self.assertEqual((p.byte(P+87), p.byte(P+88)), (n, phase))
                        self.assertEqual(tuple(q.byte(P+i) for i in (0x59, 0x8E, 0x8F, 2)),
                                         (request, stock, stock, 0x4A if stock else 0))
                        if not stock:
                            continue
                        # Supply the slot returned by a successful allocation to
                        # each stock helper separately. No fusion or AI runs.
                        sites = (0x08B05F, 0x08B078) if game == "X2" else (0x049C86, 0x049CA6)
                        for index, site in enumerate(sites):
                            r = deepcopy(q)
                            r.a, r.x = 0, W
                            r.p &= ~X
                            if index:
                                r.put(P+0x8E, 0)
                            r.run(site)
                            orb = index == (1 if game == "X2" else 0)
                            self.assertEqual((r.byte(W), r.byte(W+10), r.byte(P+0x8E+index)),
                                             (1, 29 if orb else 2*stock-1, 0))

    def test_post_action_hp_timer_and_rescan(self):
        for game, image in self.images.items():
            second = game == "X2"
            scanner, lookup, base = ((0x08D79A, 0x08DAD4, 0x06F3A4) if second else
                                     (0x04CB74, 0x04CF0E, 0x06E4A5))
            shapes = ((0, 0xB5DA), (0, 0xB5DE), (1, 0xB688)) if second else (
                (0, 0xB7FB), (1, 0xB7FF), (1, 0xB867))
            for i, actor in enumerate(x2.BODIES if second else x3.CASES):
                seed = boss2(image, actor) if second else x3.prepare(image, actor, hp=24)
                site = x2.BODIES[actor][-1] if second else x3.CASES[actor][1]
                row, cell = ROWS[game][i], 0x060000 + CELLS[game][i]
                timer = D + (TIMERS[actor] if second else 0x37)
                reload = 90 if second and actor == 5 else 60
                final = reload - int(second and actor != 1)
                post = (5 if actor in (1, 5) else row) if second else 1
                for j, (request, column, damage) in enumerate(TIERS):
                    with self.subTest(game=game, actor=actor, request=request):
                        p = deepcopy(seed)
                        self.assertEqual(for_boss(p, game, request), shapes[j])
                        self.assertEqual((p.byte(W+10), p.byte(W+48), p.byte(D+39)), (column, 0, 24))
                        self.assertEqual(tuple(p.word(W+k)-seed.word(W+k) for k in (5, 8)),
                                         (-6, 4) if second else (0, 0))
                        p.d, p.p, p.a = D, seed.p, seed.a
                        self.assertEqual(impact(p, site, lookup, base), [(row, cell+column, damage)])
                        self.assertIn(reload, [v for a, v in p.writes if a & 65535 == timer])
                        self.assertEqual(tuple(p.byte(a) for a in (D+39, D+40, timer, W+1, W+48)),
                                         (152-damage, post, final, 8, 1))
                        p.d = D
                        p.p |= M | X
                        p.run(scanner, limit=5000)
                        self.assertEqual((p.trace.count(lookup), p.byte(D+39)), (0, 24-damage))
                special = (1 if actor == 1 else 2) if second else 2
                self.assertEqual(seed.byte(cell+29), special)

    def test_common_enemy_through_weapon_retirement(self):
        for game, image in self.images.items():
            seed, body = enemy(image, game)
            second = game == "X2"
            hp, row, base = (8, 3, 0x06F4C8) if second else (12, 2, 0x06E55D)
            self.assertEqual(seed.word(body+39), hp + 256*row)
            for i, (request, column, _) in enumerate(TIERS):
                with self.subTest(game=game, column=column):
                    p = deepcopy(seed)
                    p.d = P
                    p.p |= M | X
                    if second:
                        solar.counterfire(p, image, 0, request)
                        p.put(P+105, 0)
                        p.put(P+2, 8)
                        p.put(P+3, 1)
                    launch(p, game, request, 0)
                    self.assertEqual(p.byte(W+10), column)
                    results = []
                    for t in range(32):
                        records = (solar.step(p, t+4).hits if second else
                                   read_cells(p, lambda: tick(p, t)))
                        for h in records:
                            results.append((t, h.receiver, h.weapon, h.row, h.address if second else h.cell,
                                            h.response, p.byte(body+39), p.byte(W+1), p.byte(W+48)))
                        if not p.byte(W):
                            break
                    damage = ((3, 5, 8) if second else (3, 5, 9))[i]
                    age = ((1, 0, 1) if second else (0, 1, 1))[i]
                    last = ((2, 11, 30) if second else (1, 12, 8))[i]
                    self.assertEqual((p.byte(W), t), (0, last))
                    end = (6, 0) if damage == hp else (8, 1)
                    self.assertEqual(results, [(age, body, W, row, base+column, damage,
                                                128+hp-damage, *end)])


if __name__ == "__main__":
    if REPLAY:
        sys.argv[1:] = []
    unittest.main()

"""Optional B167 Storm Tornado contacts on X1 USA v1.0."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_x1_storm_contacts as n
from managed_x1_storm_contacts import commands


MANAGED = __name__ == "__main__" and sys.argv[1:] == ["--managed"]
REPLAY = MANAGED or (__name__ == "__main__" and sys.argv[1:] == ["--replay"])

REAR, FRONT = n.Case(-88,32,False), n.Case(98,32,False)
TOP, GUARD = n.Case(-30,80,True), n.Case(42,80,True)
BOTTOM, BOTH = n.Case(-30,-80,True), n.Case(-50,15,True)
PAIR, REVERSE = n.Case(-88,32,False,(0,4)), n.Case(-88,32,False,(4,0))
CASES = REAR, FRONT, TOP, GUARD, BOTTOM, BOTH, PAIR, REVERSE


def accepted(rows, target=0):
    return [age for age, r in enumerate(rows) if r.borers[target].accepted]


def contacts(rows, part=9, target=0):
    return [age for age, r in enumerate(rows) if any(h.row == part for h in r.borers[target].hits)]


@unittest.skipUnless(REPLAY, "Use --replay or --managed with X1 USA v1.0")
class StormContacts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.seed = n.prepare(load_game("X1"))
        cls.rows = {c: tuple(n.play(cls.seed, c, limit=27 if len(c.targets)==2 else 135)) for c in CASES}

    def test_body_row_drill_row_and_tentative_health(self):
        for c, rows in self.rows.items():
            damage = 2 if c.charged else 1
            expected = ((20,0),(20,20)) if c.charged else ((11,0),)
            health, timers = [60]*len(c.targets), [0]*len(c.targets)
            for t, r in enumerate(rows):
                self.assertEqual(r.drawings, len(r.weapons) if t and not t%2 else 0)
                if r.weapons:
                    self.assertEqual(tuple((w.column,w.subtype) for w in r.weapons), expected)
                    self.assertEqual([w.inhibit for w in r.weapons], [0 if t else 2]*len(expected))
                claims = set()
                for i, b in enumerate(r.borers):
                    self.assertEqual([(s[0],s[1]) for s in b.probes], [(9,0xCE79),(0,0xCE83+4*b.pose)])
                    self.assertEqual(b.probes[0][2], health[i])
                    self.assertLessEqual(len(b.hits), 1)
                    body = bool(b.hits and b.hits[0].row == 9)
                    self.assertEqual((b.accepted,b.restored), (body and not timers[i],body and bool(timers[i])))
                    for h in b.hits:
                        self.assertNotIn(h.weapon, claims)
                        claims.add(h.weapon)
                        self.assertEqual((h.hp,h.inhibit), (health[i],1))
                        if body:
                            self.assertEqual((h.address,h.response,h.routine,h.tentative),
                                             (0x86F081 if c.charged else 0x86F078, damage, 8, 128+health[i]-damage))
                            if b.accepted:
                                health[i] -= damage
                                timers[i] = 6
                        else:
                            self.assertEqual((h.address,h.response,h.routine,h.tentative),
                                             (0x86EFCD if c.charged else 0x86EFC4, 128, 4, health[i]))
                    timers[i] = max(0,timers[i]-1)
                    self.assertEqual((b.hp,b.recovery), (health[i],timers[i]))
                    self.assertEqual(b.probes[1][2], health[i]+128*int(b.accepted))

    def test_return_to_overlap_and_reflecting_drill(self):
        rear, front = self.rows[REAR], self.rows[FRONT]
        self.assertEqual((len(rear),len(front)), (96,98))
        self.assertEqual(contacts(rear), [*range(16,21),*range(24,92)])
        self.assertEqual(accepted(rear), [16,*range(24,91,6)])
        self.assertEqual(contacts(front,0), list(range(1,24)))
        self.assertEqual(contacts(front), list(range(24,74)))
        self.assertEqual(accepted(front), list(range(24,73,6)))
        self.assertEqual([r.borers[0].hp for r in (rear[-1], front[-1])], [47,51])
        self.assertEqual([r.weapons[0].x for r in rear[:66]], [344]*66)
        self.assertEqual([r.weapons[0].x for r in rear[66:-1]], list(range(352,577,8)))
        self.assertEqual([r.weapons[0].descriptor for r in rear[16:25]], [0xBF1C]*8+[0xBF20])
        self.assertEqual([(s.borers[0].x, s.borers[0].hp) for s in rear[20:25]],
                         [(421,59),(422,59),(423,59),(424,59),(426,58)])
        self.assertEqual((rear[17].drawings, rear[17].borers[0].hits[0].tentative,
                          rear[17].borers[0].probes[1][2:]), (0,186,(59,1,0)))

    def test_each_charged_half_and_same_pass_priority(self):
        for c, first, last, final, slot in (
            (TOP,2,32,48,n.WEAPON), (GUARD,2,46,44,n.WEAPON),
            (BOTTOM,4,34,48,n.LOWER), (BOTH,1,14,54,n.WEAPON),
        ):
            rows = self.rows[c]
            self.assertEqual((len(rows), rows[-1].borers[0].hp), (56, final))
            self.assertEqual(contacts(rows), list(range(first,last+1)))
            self.assertEqual(accepted(rows), list(range(first,last+1,6)))
            self.assertEqual({h.weapon for r in rows for h in r.borers[0].hits}, {slot})
            self.assertEqual([s.weapons[1].y-s.weapons[0].y for s in rows[:-1]], [192]*55)
        self.assertEqual(contacts(self.rows[GUARD],0), [1,47,48,49])
        self.assertEqual([self.rows[BOTH][i].drawings for i in accepted(self.rows[BOTH])], [0,0,0])
        p = n.before_receivers(self.seed, BOTH, 13)
        observed = n.receiver(deepcopy(p), n.BODY)
        self.assertEqual(observed, self.rows[BOTH][13].borers[0])
        p.put(n.WEAPON+48, 1)
        alternate = n.receiver(p, n.BODY)
        self.assertEqual([(h.weapon,h.response) for h in alternate.hits], [(n.LOWER,2)])
        self.assertEqual((alternate.hp,alternate.recovery), (54,5))

    def test_two_receivers_rollback_and_lethal_continuation(self):
        for c, second in ((PAIR,21),(REVERSE,18)):
            rows = self.rows[c]
            self.assertEqual(accepted(rows), [16,24])
            self.assertEqual(accepted(rows,1), [second])
            self.assertTrue(rows[17].borers[0].restored)
            self.assertEqual(rows[17].borers[1].probes[0][3], 1)
            self.assertEqual(contacts(rows,target=1), list(range(second,23)))
        prefix = n.before_receivers(self.seed, PAIR, 16)
        for hp in (60, 2, 1):
            p = deepcopy(prefix)
            p.put(n.BODY+39, hp)
            first, second = n.receiver(p, n.BODY), n.receiver(p, n.SECOND)
            expected = (128,6,0) if hp == 1 else (127+hp,8,1)
            self.assertEqual([(h.tentative,h.routine,h.inhibit) for h in first.hits], [expected])
            self.assertEqual((first.hp,second.hp), (hp-1,59 if hp==1 else 60))
            self.assertEqual([h.weapon for h in second.hits], [n.WEAPON] if hp==1 else [])

    def test_receiver_and_weapon_gates_and_response_flags(self):
        p = n.scan_start(n.before_receivers(self.seed, PAIR, 16))
        self.assertEqual((p.byte(n.BODY+14), p.byte(n.WEAPON+14)), (129,129))
        hit, miss = 0x849EE4, 0x849B7D
        normal = hit,1,187,8,1,1,0
        self.assertEqual(n.isolated(p), normal)
        self.assertEqual(n.isolated(p,n.WEAPON+14), normal)
        self.assertEqual(n.isolated(p,n.BODY+14), (miss,0,60,2,0,0,2))
        self.assertEqual(n.isolated(p,n.BODY+48,1), (miss,0,60,2,0,0,2))
        self.assertEqual(n.isolated(p,n.WEAPON+48,1), (miss,0,60,2,1,0,2))
        self.assertEqual(n.isolated(p,n.BODY+39,1), (hit,1,128,6,0,255,128))
        self.assertEqual(n.isolated(p,n.WEAPON+10,17), (hit,1,188,8,1,0,2))
        self.assertEqual(n.isolated(p,n.BODY+40,0), (hit,1,60,4,1,0,0x42))

    @unittest.skipUnless(MANAGED, "Use --managed with b278f85d and the local Storm Tornado program")
    def test_managed(self):
        cases = {(c.dx,c.dy,int(c.charged),c.targets[0],len(c.targets)): c for c in CASES}
        inputs = [(*key[:3], len(self.rows[c]), 0, *c.targets) for key,c in cases.items()]
        inputs += [(-30,80,1,33,1,0), (-30,-80,1,35,1,0), (-88,32,0,17,2,0,4)]
        data = {(c,i): [] for c in CASES for i in range(len(c.targets))}
        edges, lethal = [], []
        for line in commands(os.environ["XSHARP_TEST_CLOCK_BUILD"], os.environ["XSHARP_TEST_STORM_BANK"], inputs):
            tag, *values = line.split()
            fields = tuple(map(int, values))
            if tag == "STATE":
                c = cases[fields[:5]]
                data[c,fields[6]].append((fields[5],*fields[7:]))
            elif tag == "EDGE":
                edges.append(fields)
            elif tag == "LETHAL":
                lethal.append(fields)
            else:
                self.fail(line)
        for (c,i), values in data.items():
            rows = self.rows[c]
            self.assertEqual(len(values), len(rows))
            changes, shifted, missed = [], [], []
            old = 60
            for t, (record, visit) in enumerate(zip(values, rows, strict=True)):
                (age, x, y, hp, timer, live, can, body, drill, scanned, final, visible,
                 sx, sy, shape, closed) = record
                self.assertEqual(t, age)
                b = visit.borers[i]
                if hp != old:
                    changes.append(t)
                    self.assertEqual(old-hp, 2 if c.charged else 1)
                    old = hp
                if (x+288,y+2304) != (b.x,b.y):
                    shifted.append(t)
                if bool(scanned) != bool(b.hits):
                    missed.append(t)
                    if i == 0:
                        self.assertEqual((can, bool(closed), bool(b.hits)), (0,True,True))
                self.assertEqual(scanned, int(bool(can)))
                self.assertEqual(can, live & (body | drill))
                self.assertEqual(visible.bit_count(), visit.drawings)
                if visit.weapons:
                    w = visit.weapons[0]
                    self.assertEqual((sx+288,sy+2304), (w.x,w.y))
                    if t:
                        self.assertEqual((0xBFD4 if c.charged else 0xBF14)+4*shape, w.descriptor)
                if not i:
                    if t and timer:
                        self.assertEqual(timer, b.recovery+1)
                    self.assertEqual(hp-b.hp, 2 if (c==TOP and t>=32 or c==BOTTOM and t>=34) else 0)
            if not i:
                self.assertEqual(shifted, [])
                expected = accepted(rows)
                self.assertEqual(changes, expected[:-1] if c in (TOP,BOTTOM) else expected)
                self.assertEqual(missed, {REAR:[20,91], FRONT:[73], TOP:[32], BOTTOM:[34],
                                         GUARD:[1,49], BOTH:[14], PAIR:[20], REVERSE:[17]}[c])
            else:
                self.assertEqual(changes, [17,25])
                self.assertEqual(shifted[0], 18)
        for c in (PAIR, REVERSE):
            first, second = data[c,0], data[c,1]
            # Before and after the first actor's callback at age 17, the
            # same shot can still claim the later receiver.
            self.assertEqual((first[17][5],first[17][10],second[17][5],second[17][10]), (1,1,1,0))
            self.assertEqual((first[17][6],second[17][6]), (1 if c==PAIR else 0,1))
            self.assertEqual(first[17][-1], 1)
        self.assertEqual(data[BOTH,0][13][5:11], (3,3,3,0,1,2))
        self.assertEqual(data[BOTH,0][2][5:11], (3,3,3,0,1,3))
        self.assertEqual(edges, [(-30,80,1,32,0,1,0,50,50,1,48), (-30,-80,1,34,1,2,0,50,50,1,48)])
        self.assertEqual(lethal, [(0,0,180,1,0,1),(1,60,0,0,0,0)])


if __name__ == "__main__":
    if REPLAY:
        sys.argv[1:] = []
    unittest.main()

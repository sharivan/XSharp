"""B167 and G03. Camera-spawned Mad Pecker, two approaches and eight weapon releases."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from managed_x1_pecker_contacts import commands
import native_x1_pecker_contacts as n


MANAGED = __name__ == "__main__" and sys.argv[1:] == ["--managed"]
REPLAY = MANAGED or (__name__ == "__main__" and sys.argv[1:] == ["--replay"])
# Column -> (sweeps, accepted visits, raw response before the health floor).
CPU = {
    7: (10,(9,),3), 16: (8,(7,),3),
    10: (11,(4,6,8),1), 19: (17,(14,16),1),
    11: (7,(1,2,3,4,5,6),1), 20: (3,(1,2),4),
    12: (14,(6,),2), 21: (14,(13,),6),
}


def expected(case):
    count,times,amount = CPU[case.column]
    if case.pose==9:
        count,times = {
            7:(4,(3,)), 16:(3,(2,)), 10:(11,(2,4)),
            19:(17,tuple(range(8 if case.dx<0 else 6,17,2))),
            12:(10,(2,)), 21:(2,(1,)),
        }.get(case.column,(count,times))
    return count,times,amount


def accepted_slot(case):
    if case.column==20:
        return 1
    if case.column==16 and case.pose==9 and case.dx<0:
        return 3
    return 0


def expected_mask(case):
    if case.column==16:
        return 24 if case.pose==9 and case.dx<0 else 25
    return 1<<accepted_slot(case)


def open_mask(case,t,closed):
    if case.dx<0:
        if case.column==7 or (case.column==19 and case.pose==0 and t==14):
            return 0
        if case.column==16 and case.pose==9:
            return 0
    elif case.pose==9:
        if case.column==19 and t==6:
            return 0
        if case.column==16:
            return closed&24
    return closed


@unittest.skipUnless(REPLAY, "Use --replay or --managed with X1 USA v1.0")
class PeckerContacts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        source = n.seed(load_game("X1"))
        cls.terrain = tuple(n.materials(source))
        cls.rows = dict(n.attacks(source))

    def test_row_three(self):
        self.assertEqual(len(self.terrain),156)
        sweeps = shots = contacts = 0
        for case, visits in self.rows.items():
            length,times,amount = expected(case)
            self.assertEqual(len(visits),length,case)
            hp = 6
            for t,v in enumerate(visits):
                sweeps += 1
                shots += len(v.shots)
                b = v.enemy
                self.assertEqual((b.x,b.y,b.action,b.timer),
                                 (3368+(14 if case.dx<0 else -14),629,0,18-t),(case,t))
                if t in times:
                    slot = accepted_slot(case)
                    after = max(0,hp-amount)
                    self.assertEqual(b.hits,(n.Contact(slot,3,case.column,0x86EFD7+case.column,
                                     amount,hp,128|after,8 if after else 6,int(bool(after))),),(case,t))
                    self.assertEqual(next(s.inhibit for s in v.shots if s.slot==slot),0)
                    hp = after
                    contacts += 1
                else:
                    self.assertEqual(b.hits,(),(case,t))
                self.assertEqual((b.health,b.mode),(hp+128*(t in times),4 if hp else 8),(case,t))
        self.assertEqual((sweeps,shots,contacts),(282,382,73))

    @unittest.skipUnless(MANAGED,"Requires the b278f85d test build and private stage weapon banks")
    def test_standard_row_and_inclusive_edges(self):
        stock = {7:2,16:8,10:1,19:1,11:1,20:1,12:6,21:3}
        cases = [(c,len(v),standard,inclusive,False) for c,v in self.rows.items()
                 for standard in (False,True) for inclusive in (False,True)]
        cases.extend((c,len(v),standard,False,True) for c,v in self.rows.items()
                     if c.column==16 for standard in (False,True))
        birds,shots = {},{}
        for line in commands(os.environ["XSHARP_TEST_CLOCK_BUILD"],os.environ["XSHARP_TEST_X1_BANKS"],
                             self.terrain,cases):
            name,*fields = line.split()
            i,t,*row = map(int,fields)
            if name=="SHOT":
                shots.setdefault((i,t),[]).append(row)
            else:
                self.assertEqual(name,"BIRD")
                self.assertNotIn((i,t),birds)
                birds[i,t] = row
        mismatches,changes = {},{}
        counts = [0,0]
        for i,(case,length,standard,inclusive,sequence) in enumerate(cases):
            key = standard,inclusive,sequence
            visits = self.rows[case]
            hp = 6
            for t,v in enumerate(visits):
                tag = case,standard,inclusive,sequence,t
                col = case.column
                observed = shots.pop((i,t),[])
                self.assertEqual([s[:6] for s in observed],
                                 [[s.slot,s.subtype,s.x-3268,s.y-529,s.fx,s.fy] for s in v.shots],tag)
                base = stock[col]
                amount = CPU[col][2] if standard else base
                for s in observed:
                    self.assertEqual(s[6:8],[col,base],tag)
                    self.assertIn(s[8],(0,amount),tag)
                    self.assertEqual(s[9],s[8],tag)
                x,y,mode,action,timer,actual,live,can,closed,hit,remaining,extra = birds.pop((i,t))
                b = v.enemy
                self.assertEqual([x,y,mode,action,timer],[b.x-3268,b.y-529,4,b.action,b.timer],tag)
                self.assertEqual(live,sum(1<<s[0] for s in observed if s[8]),tag)
                self.assertEqual(closed&live,expected_mask(case) if b.hits else 0,tag)
                self.assertEqual(can,open_mask(case,t,closed&live),tag)
                first_closed = (closed&live)&-(closed&live)
                first_open = can&-can
                self.assertEqual(bool(first_closed),bool(b.hits),tag)
                if first_closed:
                    self.assertEqual(first_closed,1<<b.hits[0].slot,tag)
                chosen = first_closed if inclusive else first_open
                change = inclusive and first_closed!=first_open
                self.assertEqual((hit,extra),(int(bool(chosen) and not change),chosen if change else 0),tag)
                counts[0] += 1
                counts[1] += len(observed)
                if sequence:
                    candidates = can
                    while candidates and hp:
                        slot = candidates&-candidates
                        hp = max(0,hp-amount)
                        live &= ~slot
                        candidates ^= slot
                elif chosen:
                    hp = max(0,hp-amount)
                    live &= ~chosen
                self.assertEqual((actual,remaining),(hp,live),tag)
                if hp!=(b.health&127):
                    mismatches.setdefault(key,{}).setdefault(case,t)
                if hp==0:
                    break
            if (hp==0)!=(visits[-1].enemy.mode==8):
                changes.setdefault(key,set()).add(case)
        self.assertEqual((birds,shots),({},{}))
        wrong = {c:expected(c)[1][0] for c in self.rows if c.column in (7,16,20,12,21)}
        boundary = {c:expected(c)[1][0] for c in self.rows
                    if c.dx<0 and c.column==7 or c==n.Attack(-30,2,True,9) or
                    c in (n.Attack(-30,8,True,0),n.Attack(30,8,True,9))}
        torpedoes = {c:t for c,t in wrong.items() if c.column==16}
        self.assertEqual(mismatches,{
            (False,False,False):wrong|boundary, (False,True,False):wrong,
            (True,False,False):boundary, (False,False,True):torpedoes, (True,False,True):torpedoes,
        })
        flips = {c for c in self.rows if c.column in (16,20,12,21)}
        extra = {n.Attack(30,8,True,9)}
        hits = set(torpedoes)-{n.Attack(-30,2,True,9)}
        self.assertEqual(changes,{
            (False,False,False):(flips-set(torpedoes))|hits|extra, (False,True,False):flips,
            (True,False,False):extra, (False,False,True):hits, (True,False,True):hits,
        })
        self.assertEqual(counts,[1116,1700])


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if REPLAY else None)

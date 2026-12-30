"""B167 and G03. Opt-in Electric Spark contacts, ordered drill and body scans."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from managed_x1_spark_contacts import commands
import native_x1_spark_contacts as n


MANAGED = __name__ == "__main__" and sys.argv[1:] == ["--managed"]
REPLAY = MANAGED or (__name__ == "__main__" and sys.argv[1:] == ["--replay"])
BODY, FRONT, NEAR = (n.Case(dx,0,False) for dx in (-48,105,78))
CLOSE, REAR, FAR, PAIR = (n.Case(dx,0,True) for dx in (36,-48,105,78))
AB, BA, AC, CA = (n.Case(-48,0,True,order) for order in ((0,-64),(-64,0),(0,-96),(-96,0)))
LENGTHS = {BODY:9, FRONT:37, NEAR:34, CLOSE:36, REAR:37, FAR:45, PAIR:41, AB:37, BA:37, AC:37, CA:37}


def hits(b):
    return [(n.POOL.index(h.weapon),h.row) for h in b.hits]


def accepted(visits):
    return tuple(tuple(t for t,v in enumerate(visits) if v.borers[j].accepted)
                 for j in range(len(visits[0].borers)))


@unittest.skipUnless(REPLAY, "Use --replay or --managed with X1 USA v1.0")
class SparkContacts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        seed = n.prepare(load_game("X1"))
        cls.rows = {case:tuple(n.run(seed,case)) for case in LENGTHS}

    def test_slot_gates_and_responses(self):
        count = 0
        for case, visits in self.rows.items():
            self.assertEqual(len(visits),LENGTHS[case])
            hp = [60]*len(case.targets)
            for t,v in enumerate(visits):
                self.assertEqual((v.owners,v.charged),(len(v.shots),len(v.shots) if case.charged else 0))
                available = {n.POOL[s.index] for s in v.shots if not s.inhibit}
                for s in v.shots:
                    expected = 0xBF34
                    if case.charged:
                        expected = 0 if s.inhibit == 2 else 0xC000+4*(s.flags&15)
                    self.assertEqual(s.descriptor,expected,(case,t,s))
                for j,b in enumerate(v.borers):
                    for h in b.hits:
                        count += 1
                        self.assertIn(h.weapon,available)
                        available.remove(h.weapon)
                        self.assertEqual((h.hp,h.inhibit),(hp[j],1))
                        if h.row == 9:
                            damage = 2 if case.charged else 1
                            self.assertEqual((h.address,h.response,h.routine,h.tentative),
                                             (0x86F082 if case.charged else 0x86F079,damage,8,128+hp[j]-damage))
                            if b.accepted:
                                hp[j] -= damage
                            else:
                                self.assertTrue(b.restored)
                        else:
                            self.assertEqual((h.row,h.address,h.response,h.routine,h.tentative),
                                             (0,0x86EFCE if case.charged else 0x86EFC5,128,4,hp[j]))
                    self.assertEqual(b.hp,hp[j])
            self.assertFalse(visits[-1].shots)
        self.assertEqual(count,238)

    def test_body_expires_and_reflected_primary_stays_blocked_until_it_splits(self):
        self.assertEqual(accepted(self.rows[BODY]),((1,),))
        self.assertEqual([(s.routine,s.inhibit) for v in self.rows[BODY] for s in v.shots],
                         [(2,2),(2,0)]+[(8,1)]*5+[(10,1)])
        for case, first, later in ((FRONT,4,[(14,2)]),(NEAR,1,[(9,1),(11,2)])):
            visits = self.rows[case]
            self.assertEqual([(t,k) for t,v in enumerate(visits) for k,row in hits(v.borers[0]) if row==0],
                             [(first,0),*later])
            self.assertEqual([(v.shots[0].phase,v.shots[0].routine,v.shots[0].inhibit)
                              for v in visits[first+1:first+8]],[(2,2,1)]*6+[(2,10,1)])
            self.assertEqual([(s.index,s.phase,s.inhibit) for s in visits[first+7].shots[1:]],
                             [(1,4,2),(2,4,2)])
            self.assertEqual([(s.y,s.fy) for s in visits[first+9].shots],[(2483,10),(2462,246)])
        self.assertEqual(self.rows[NEAR][11].shots[0].inhibit,1)

    def test_charged_restore_order_and_separation(self):
        for c,visits in self.rows.items():
            if not c.charged:
                continue
            self.assertEqual([(s.index,s.phase,s.inhibit) for s in visits[10].shots],[(0,2,0),(1,2,2)])
            self.assertEqual([s.inhibit for s in visits[11].shots],[0,0])
            self.assertEqual([s.x for s in visits[11].shots],[visits[0].shots[0].x]*2)
            sign = 1 if c.dx<0 else -1
            self.assertEqual([s.x-visits[0].shots[0].x for s in visits[12].shots],[8*sign,-8*sign])
        self.assertEqual([accepted(self.rows[c]) for c in (CLOSE,REAR,FAR,PAIR)],
                         [((1,7,13),),((1,12,18),),((15,21),),((12,18),)])
        self.assertEqual(hits(self.rows[PAIR][11].borers[0]),[(0,0)])
        self.assertEqual(hits(self.rows[CLOSE][13].borers[0]),[(0,9),(1,0)])
        self.assertEqual(accepted(self.rows[AB]),((1,12,18),(7,13)))
        self.assertEqual(accepted(self.rows[BA]),((1,7,13),(19,)))
        self.assertEqual(accepted(self.rows[AC]),((1,12,18),(13,19)))
        self.assertEqual(accepted(self.rows[CA]),((13,19),(14,20)))
        a,b = self.rows[AB][2].borers
        self.assertEqual((a.hits[0].tentative,a.hp,a.recovery,a.restored),(184,58,4,True))
        self.assertEqual((b.probes[0][3],b.hits,b.hp),(1,(),60))

    @unittest.skipUnless(MANAGED,"Use --managed with the pinned local build and weapon bank")
    def test_compiled_trajectories_and_contact_boundaries(self):
        states,shots = {},{}
        cases = tuple(LENGTHS)
        for line in commands(os.environ["XSHARP_TEST_CLOCK_BUILD"],os.environ["XSHARP_TEST_SPARK_BANK"],
                             [(c,max(count,42)) for c,count in LENGTHS.items()]):
            tag,*fields = line.split()
            if tag in ("STATE","SPARK"):
                i,t,k,*values = map(int,fields)
                (states if tag=="STATE" else shots)[cases[i],t,k] = tuple(values)
        for c,visits in self.rows.items():
            for t,v in enumerate(visits):
                for j,b in enumerate(v.borers):
                    x,y = states[c,t,j][:2]
                    self.assertEqual((x+288,y+2304),(b.x,b.y))
                if c.charged:
                    self.assertEqual([j for j in range(8) if (c,t,j) in shots],[s.index for s in v.shots])
                    for s in v.shots:
                        self.assertEqual(shots[c,t,s.index],
                                         (s.subtype,s.x-288,s.y-2304,s.phase,s.routine,s.visible,s.flags,s.fx,s.fy))
        for c,first in ((FRONT,4),(NEAR,1)):
            self.assertEqual([t for t in range(42) if states[c,t,0][-1]],list(range(first,10)))
            self.assertEqual([min(t for case,t,i in shots if case==c and i==k) for k in (1,2)],[16,16])
            self.assertEqual([(shots[c,18,j][2]+2304,shots[c,18,j][-1]) for j in (1,2)],
                             [(2483,10),(2462,246)])
        self.assertEqual(states[BODY,1,0][2:4],(59,6))
        self.assertEqual(states[REAR,12,0][2:11],(58,0,3,0,0,0,0,3,1))
        self.assertEqual(states[PAIR,11,0][4:],(3,3,0,3,1,0,3,3))
        self.assertEqual(states[CLOSE,13,0][4:],(3,3,3,2,1,2,3,0))
        self.assertEqual(states[AB,2,0][2:10],(58,5,1,1,1,0,1,1))
        self.assertEqual(states[AB,2,1][2:10],(58,6,1,1,1,1,1,0))
        for c,expected in ((CLOSE,((1,7,13),)),(REAR,((1,13,19),)),(FAR,((16,22),)),(PAIR,((13,19),)),
                           (AB,((1,13,19),(2,8,14))),(BA,((1,7,13),(2,19))),
                           (AC,((1,13,19),(13,19))),(CA,((13,19),(14,20)))):
            self.assertEqual(tuple(tuple(t for t in range(1,LENGTHS[c])
                                         if states[c,t,j][2]<states[c,t-1,j][2])
                                   for j in range(len(c.targets))),expected)


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if REPLAY else None)

"""B167 and G03. Opt-in Homing Torpedo acquisition with live multipart receivers."""
from dataclasses import astuple
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from managed_x1_torpedo_contacts import commands
import native_x1_torpedo_contacts as n


MANAGED = __name__ == "__main__" and sys.argv[1:] == ["--managed"]
REPLAY = MANAGED or (__name__ == "__main__" and sys.argv[1:] == ["--replay"])
REAR, SPREAD = (n.Case(-88,-24,c) for c in (False,True))
EDGE = n.Case(-110,-18,False)
BODY, BODY5 = (n.Case(-48,0,c) for c in (False,True))
FRONT, DRILL5 = (n.Case(105,0,c) for c in (False,True))
GRAZE, MISS = n.Case(104,-24,True), n.Case(-88,-16,False)
AB, BA = (n.Case(-88,-24,False,order) for order in ((0,-64),(-64,0)))
# First count uses the untouched final drill row. Second count changes only the launch category.
LENGTHS = {REAR:(41,29), SPREAD:(20,20), EDGE:(51,34), BODY:(2,2), BODY5:(1,1),
           FRONT:(6,6), DRILL5:(72,41), GRAZE:(11,11), MISS:(55,28), AB:(24,21), BA:(24,21)}


def hits(visits):
    return [(t,j,n.POOL.index(h.weapon),h.row) for t,v in enumerate(visits)
            for j,b in enumerate(v.borers) for h in b.hits]


@unittest.skipUnless(REPLAY, "Use --replay or --managed with X1 USA v1.0")
class TorpedoContacts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        seed = n.prepare(load_game("X1"))
        cls.rows = {(case,keep):tuple(n.run(seed,case,75,keep_body=keep))
                    for case in LENGTHS for keep in (False,True)}

    def test_eligibility_scan_and_held_lock(self):
        for keep in (False,True):
            totals = [0]*7
            for case,counts in LENGTHS.items():
                visits = self.rows[case,keep]
                self.assertEqual(len(visits),counts[keep])
                launch = visits[0]
                self.assertEqual([s.spread for s in launch.shots], [0,2,254,1,255] if case.charged else [0])
                self.assertEqual(launch.scans,15*len(launch.shots))
                self.assertEqual(launch.categories,
                                 tuple((s.index,n.BODY+64*j,9 if keep else 0)
                                       for s in launch.shots for j in range(len(case.targets))))
                for t,v in enumerate(visits):
                    self.assertEqual(v.owners,len(v.shots))
                    self.assertEqual(v.scans*len(case.targets),15*len(v.categories))
                    self.assertEqual(v.measured,len(v.categories) if keep else 0)
                    if keep and t:
                        self.assertEqual(v.scans,0)
                    for s in v.shots:
                        if keep:
                            self.assertEqual(s.target,n.BODY+64 if case==AB else n.BODY)
                            self.assertEqual(s.distance,launch.shots[0].distance)
                        else:
                            self.assertEqual((s.target,s.distance),(0,65535))
                    partial = (1,len(v.shots),len(v.borers),v.scans,v.measured,len(v.categories),
                               sum(len(b.hits) for b in v.borers))
                    totals = [a+b for a,b in zip(totals,partial)]
            self.assertEqual(totals,[214,303,256,405,29,29,16] if keep else [307,395,355,3825,0,289,14])
        self.assertEqual([self.rows[c,True][0].shots[0].distance for c in (REAR,AB,BA)],[76,28,28])

    def test_unlocked_and_isolated_body_category(self):
        actual,control = self.rows[REAR,False],self.rows[REAR,True]
        self.assertEqual(hits(actual),[(39,0,0,0)])
        self.assertEqual(hits(control),[(27,0,0,9)])
        for t in range(7):
            self.assertEqual(astuple(actual[t].shots[0])[:-2],astuple(control[t].shots[0])[:-2])
        self.assertEqual(astuple(actual[7].shots[0])[2:10],(356,2449,128,0,512,0,8,8))
        self.assertEqual(astuple(control[7].shots[0])[2:10],(356,2449,124,14,508,14,9,10))
        self.assertEqual([self.rows[REAR,k][-1].borers[0].hp for k in (False,True)],[60,59])
        self.assertEqual(hits(self.rows[MISS,False]),[])
        self.assertEqual(hits(self.rows[MISS,True]),[(26,0,0,9)])
        self.assertEqual(hits(self.rows[EDGE,False]),[(49,0,0,0)])
        self.assertEqual(hits(self.rows[EDGE,True]),[(32,0,0,9)])
        for c,j in ((AB,1),(BA,0)):
            self.assertEqual(hits(self.rows[c,False]),[(22,j,0,0)])
            self.assertEqual(hits(self.rows[c,True]),[(19,j,0,9)])

    def test_charged_members_and_responses(self):
        for k in (False,True):
            self.assertEqual(hits(self.rows[BODY,k]),[(0,0,0,9)])
            self.assertEqual(hits(self.rows[BODY5,k]),[(0,0,0,9)])
            self.assertEqual(hits(self.rows[FRONT,k]),[(4,0,0,0)])
            self.assertEqual(hits(self.rows[SPREAD,k]),[(19,0,3,9)])
            self.assertEqual(hits(self.rows[GRAZE,k]),[(6,0,2,0),(7,0,4,0),(9,0,0,0)])
            drill = [(4,0,0,0),(5,0,3,0),(6,0,4,0)]
            self.assertEqual(hits(self.rows[DRILL5,k]),drill+([(40,0,2,9)] if k else []))
        self.assertEqual([astuple(self.rows[SPREAD,k][15].shots[0])[2:10] for k in (False,True)],
                         [(394,2449,0,0,1280,0,8,8),(393,2449,254,15,1278,15,9,9)])
        for (c,k),visits in self.rows.items():
            for v in visits:
                for b in v.borers:
                    for h in b.hits:
                        self.assertEqual((h.hp,h.inhibit),(60,1))
                        if h.row==9:
                            self.assertEqual((h.address,h.response,h.routine,b.hp),
                                             (0x86F07D,2,8,58) if c.charged else (0x86F074,1,8,59))
                        else:
                            self.assertEqual((h.row,h.address,h.response,h.routine,b.hp),
                                             (0,0x86EFC9 if c.charged else 0x86EFC0,128,4,60))

    @unittest.skipUnless(MANAGED,"Use --managed with the pinned local build and weapon bank")
    def test_compiled_acquisition_and_explicit_no_lock(self):
        # Compare stock Acquire to the isolated CPU body row, and the no-lock control to untouched CPU.
        cases = [(case,max(lengths)+1,off) for case,lengths in LENGTHS.items() for off in (False,True)]
        states,shots = {},{}
        for line in commands(os.environ["XSHARP_TEST_CLOCK_BUILD"],os.environ["XSHARP_TEST_TORPEDO_BANK"],cases):
            tag,*fields = line.split()
            if tag in ("STATE","TORPEDO"):
                i,t,j,*p = map(int,fields)
                case,_,no_lock = cases[i]
                (states if tag=="STATE" else shots)[case,not no_lock,t,j] = tuple(p)
        slot_diff,hp_diff = set(),set()
        for (c,k),visits in self.rows.items():
            for t,v in enumerate(visits):
                for j,b in enumerate(v.borers):
                    x,y,hp = states[c,k,t,j][:3]
                    self.assertEqual((x+288,y+2304),(b.x,b.y))
                    if hp!=b.hp:
                        self.assertEqual((hp,b.hp),(60,58 if c.charged else 59))
                        hp_diff.add((c,k,t,j))
                native = {s.index:s for s in v.shots}
                for i in range(5):
                    s = native.get(i)
                    m = shots.get((c,k,t,i))
                    if s is None or m is None:
                        if (s is None)!=(m is None):
                            slot_diff.add((c,k,t,i,m is not None))
                        continue
                    self.assertEqual((m[0],m[1]+288,m[2]+2304,*m[3:]),astuple(s)[1:-1],(c,k,t,i))
        self.assertEqual(hp_diff,{(EDGE,True,32,0),(DRILL5,True,40,0),(AB,True,19,1),(BA,True,19,0)})
        expected = {(EDGE,True,33,0,True),(AB,True,20,0,True),(BA,True,20,0,True)}
        for k in (False,True):
            expected.update({(DRILL5,k,5,3,False),(DRILL5,k,5,4,False),(DRILL5,k,6,4,False),
                             (GRAZE,k,7,2,True),(GRAZE,k,7,4,False)})
            self.assertEqual(states[DRILL5,k,4,0][4:],(31,25,0,25,1,6,25,25))
            self.assertEqual(states[GRAZE,k,6,0][4:],(21,16,0,16,1,5,20,16))
        self.assertEqual(slot_diff,expected)
        for c,t,j in ((EDGE,32,0),(DRILL5,40,0),(AB,19,1),(BA,19,0)):
            row = states[c,True,t,j]
            self.assertEqual((row[5],row[10]),(0,4 if c==DRILL5 else 1))
            self.assertEqual(states[c,True,t+1,j][2],58 if c.charged else 59)
        self.assertEqual((states[REAR,True,27,0][2],states[REAR,False,39,0][2]),(59,60))


if __name__ == "__main__":
    if REPLAY:
        sys.argv[1:] = []
    unittest.main()

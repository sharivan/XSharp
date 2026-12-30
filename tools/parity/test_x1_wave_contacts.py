"""B167. Opt-in X1 Fire Wave, repeat gate, charged source and child contacts."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from managed_x1_wave_contacts import commands
import native_x1_wave_contacts as n


MANAGED = __name__ == "__main__" and sys.argv[1:] == ["--managed"]
REPLAY = MANAGED or (__name__ == "__main__" and sys.argv[1:] == ["--replay"])
SINGLE, HELD, FRONT, WET = n.Attack(-48,1), n.Attack(-64,26), n.Attack(104,1), n.Attack(-64,26,True)
DOUBLE, EDGE, REUSE, KILL = (n.Attack(dx) for dx in (128,88,-60,-40))
WINDOWS = {SINGLE:11, HELD:36, FRONT:11, WET:31, DOUBLE:76, EDGE:58, REUSE:110, KILL:88}


def hits(r):
    return [(n.POOL.index(h.weapon), h.row) for h in r.borer.hits]


def debits(rows):
    return [(t,hits(r)[0][0]) for t,r in enumerate(rows) if r.borer.accepted]


@unittest.skipUnless(REPLAY, "Use --replay or --managed with X1 USA v1.0")
class WaveContacts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        seed = n.prepare(load_game("X1"))
        cls.rows = {case: tuple(n.run(seed,case,nvisits)) for case,nvisits in WINDOWS.items()}

    def test_response_slot_and_damage(self):
        for case, rows in self.rows.items():
            hp = 60
            for r in rows:
                self.assertEqual((r.owners,r.charged), (len(r.shots),len(r.shots) if case.charged else 0))
                self.assertEqual(set(h.weapon for h in r.borer.hits),
                                 {n.POOL[i] for i,row in hits(r)})
                self.assertEqual(len(r.borer.hits), len(set(h.weapon for h in r.borer.hits)))
                for h in r.borer.hits:
                    s = next(w for w in r.shots if n.POOL[w.index] == h.weapon)
                    self.assertEqual((s.inhibit,h.hp), (0,hp))
                    if h.row == 9:
                        amount = 4 if case.charged else 3
                        self.assertEqual((h.address,h.response,h.tentative),
                                         (0x86F080 if case.charged else 0x86F077, amount, 128+hp-amount))
                        self.assertEqual((h.routine,h.inhibit), (6,0) if hp==amount else (8,1))
                        if r.borer.accepted:
                            hp -= amount
                        else:
                            self.assertTrue(r.borer.restored)
                    else:
                        self.assertEqual((h.row,h.address,h.response,h.routine,h.inhibit,h.tentative),
                                         (0,0x86EFCC if case.charged else 0x86EFC3,128,4,1,hp))
                self.assertEqual(r.borer.hp,hp)

    def test_single_slot_recontact_and_held_replacement(self):
        solo = self.rows[SINGLE]
        self.assertEqual([t for t,r in enumerate(solo) if hits(r)], [2,4,6,8])
        self.assertEqual(debits(solo), [(2,0),(8,0)])
        self.assertEqual([r.shots[0].inhibit for r in solo[:-1]], [2,1,0,1,0,1,0,1,0,1])
        self.assertEqual([t for t,r in enumerate(self.rows[FRONT]) if hits(r)==[(0,0)]], [4,6,8])
        for c in (SINGLE, FRONT, HELD, WET):
            rows = self.rows[c]
            expected = list(range(3,c.hold,2))
            self.assertEqual([i for i,r in enumerate(rows) if r.pulse], expected)
            self.assertEqual([i for i,r in enumerate(rows) if r.admitted], [0,*expected])
            self.assertEqual([(r.admitted,r.debit) for r in rows if r.debit], [(11,16)]*(1+len(expected)))
            self.assertEqual(rows[-1].owners, 0)
        self.assertEqual(debits(self.rows[HELD]), [(4,0),(11,1),(17,0)])
        self.assertEqual([max(r.owners for r in self.rows[c]) for c in (HELD,WET)], [5,2])
        self.assertFalse(any(hits(r) for r in self.rows[WET]))
        self.assertTrue(all(s.inhibit in (2,3) for r in self.rows[WET] for s in r.shots))

    def test_charged_seeds_order_and_unmodified_kill(self):
        for c in (DOUBLE, EDGE, REUSE, KILL):
            rows = self.rows[c]
            self.assertEqual([(r.admitted,r.debit) for r in rows if r.admitted], [(20,768)])
            self.assertEqual([i for i,r in enumerate(rows) if r.seeds], list(range(11,len(rows),10)))
            for i,r in enumerate(rows):
                if r.seeds:
                    (slot,x,y), = r.seeds
                    parent = rows[i-1].shots[0]
                    flame = next(s for s in r.shots if s.index==slot)
                    self.assertEqual((x,y), (parent.x,parent.y))
                    self.assertEqual((flame.x,flame.y,flame.subtype,flame.inhibit), (x,y,128,8))
                if i >= 10:
                    self.assertEqual((r.shots[0].phase,r.shots[0].shown&128), (6,0))
        double = self.rows[DOUBLE]
        self.assertEqual([i for i,r in enumerate(double) if len(hits(r))==2], list(range(33,54,2)))
        self.assertEqual(hits(double[33]), [(3,9),(2,0)])
        self.assertEqual(hits(double[39]), [(2,9),(1,0)])
        self.assertEqual(debits(double), [(33,3),(39,2),(45,2),(51,3),(57,4),(63,4)])
        self.assertEqual(debits(self.rows[EDGE]), [(t,1) for t in range(17,48,6)]+[(53,3)])
        self.assertEqual(debits(self.rows[REUSE]), [(53,5),(63,1),(73,2),(83,3),(89,3),(95,4),(101,4),(107,5)])
        kill = self.rows[KILL]
        self.assertEqual(debits(kill), [(2,0),(8,0)]+list(zip(range(15,88,6),(1,1,2,2,3,3,4,4,1,1,1,1,2),strict=True)))
        self.assertEqual((kill[86].borer.hp,kill[87].borer.hp), (4,0))

    @unittest.skipUnless(MANAGED, "Use --managed with b278f85d and the local Fire Wave program")
    def test_managed(self):
        keys = {(c.dx,c.hold,int(c.wet)): c for c in WINDOWS}
        states, waves = {}, {}
        for text in commands(os.environ["XSHARP_TEST_CLOCK_BUILD"], os.environ["XSHARP_TEST_WAVE_BANK"], WINDOWS.items()):
            kind, *fields = text.split()
            values = tuple(map(int, fields))
            case = keys[values[:3]]
            if kind == "WAVE":
                waves[case,*values[3:5]] = values[5:]
            else:
                self.assertEqual(kind,"STATE")
                states[case,values[3]] = values[4:]
        self.assertEqual((len(states),len(waves)), (421,1446))
        for c,rows in self.rows.items():
            for t,r in enumerate(rows):
                x,y,hp,timer,live,can,body,drill,scan,final,closed,repeat,count,broken = states[c,t]
                self.assertEqual((x+288,y+2304,repeat,count), (r.borer.x,r.borer.y,r.pulse,r.repeat))
                self.assertEqual(can, live & (body | drill))
                self.assertEqual(scan, int(bool(can)))
                self.assertEqual(hp, r.borer.hp+(4 if c==EDGE and t>=53 else 0))
                self.assertEqual(broken, 180 if c==KILL and t==87 else 0)
                self.assertEqual(live, sum(1<<s.index for s in r.shots if not s.inhibit))
                for s in r.shots:
                    sub,px,py,phase,gate,shown,shape,fx,fy = waves[c,t,s.index]
                    self.assertEqual((sub,px+288,py+2304,phase,gate,bool(shown),fx,fy),
                                     (s.subtype,s.x,s.y,s.phase,s.inhibit,bool(s.shown&128),s.fx,s.fy))
        self.assertEqual(states[DOUBLE,25][4:10], (6,6,0,7,1,0))
        self.assertEqual(hits(self.rows[DOUBLE][25]), [(1,0)])
        self.assertEqual(states[EDGE,53][4:11], (60,0,0,0,0,60,8))
        edge = self.rows[EDGE][53]
        self.assertEqual(edge.borer.x-next(s.x for s in edge.shots if s.index==3), 27+11)


if __name__ == "__main__":
    if REPLAY:
        sys.argv[1:] = []
    unittest.main()

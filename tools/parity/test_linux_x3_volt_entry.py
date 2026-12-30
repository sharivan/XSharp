"""B186. Door walk, fill and admitted cue checks for the US Doppler II branch."""
from collections import defaultdict
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import linux_x3_volt_entry as live
import native_x3_volt_entry as sim
from native_probe import Probe
from test_x3_player_actions import player


class DoorContract(unittest.TestCase):
    def test_complete_display_windows_only(self):
        self.assertEqual((len(live.SITES),len(set(live.SITES))),(38,38))
        self.assertEqual(len(sim.ENDS),373)
        self.assertEqual(sim.ENDS[:2],(1603,1604))
        self.assertEqual(sim.ENDS[-32:-30],(1992,1993))
        for n in (1199,2024):
            with self.assertRaises(ValueError):
                live.block(b"",n)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3")
class DoorCPU(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X3")

    def test_supported_and_unsupported_dispatch(self):
        for ground in (0,3,4,5):
            p = player(self.image,0x66,x=4406,y=367,stage=11)
            p.d = 0x09D8
            for a,v in ((0x1E5D,4352),(0x1E60,256),(0x0A88,4600),(0x09EC,0xCEF8),
                        (0x09F2,376),(0x0A34,376)):
                p.put(a,v,2)
            for a,v in ((0x09DB,6),(0x09DC,80),(0x09EB,2),(0x09EF,10),(0x09F6,64),(0x0A36,ground)):
                p.put(a,v)
            for i in range(1 if ground&4 else 3):
                p.run(0x04823F,stop=(0x048244,),limit=4000)
                if i == 0:
                    self.assertIn(0x04A23D if ground&4 else 0x04A239,p.trace)
                    self.assertNotIn(0x04B8F4,p.trace)
                elif i == 1:
                    self.assertIn(0x04A1DA,p.trace)
                    self.assertIn(0x04B8F4,p.trace)
                else:
                    self.assertIn(0x04A15C,p.trace)
                pos = (p.word(0x09DD)*256+p.byte(0x09DC),p.word(0x09E0)*256+p.byte(0x09DF))
                self.assertEqual(pos,(1128392 if ground&4 else 1128016,94016 if i==2 else 93952))
                self.assertEqual((p.byte(0x09DB),p.byte(0x09EF)&127,p.byte(0x09EB),p.word(0x09F2)),
                                 (6 if ground&4 else 2 if i else 0,27 if i else 10,4 if i else 1,0 if i else 376))

    def test_meter_update_and_completion_have_separate_requests(self):
        for health in (0,1,31,32):
            for dirty in (0,128):
                p = Probe(self.image,d=0x0D18,db=6)
                for a,v in ((0x0D51,2),(0x0D3F,health|dirty),(0x0D1A,4),(0x0D1B,4),(0x0D22,0x4A)):
                    p.put(a,v)
                calls = []
                for visit in range(2):
                    p.run(0x3CB774,hooks={
                        0x0084BC:lambda q:calls.append((0x0084BC,q.a&255)),
                        0x01802B:lambda q:calls.append((0x01802B,q.a&255)),
                    })
                    if visit == 0:
                        self.assertEqual((p.byte(0x0D51),calls),(1,[]))
                full = health == 32
                self.assertEqual(calls,[(0x0084BC,0x1A)] if full else [(0x01802B,0x15)])
                self.assertEqual(p.byte(0x0D3F),health|dirty if full else 129+health)
                self.assertEqual(p.byte(0x0D51),30 if full else 2)
                self.assertEqual(p.word(0x1E78),0 if full else 456)


@unittest.skipUnless(os.getenv("XSHARP_TEST_VOLT_ENTRY"), "Set XSHARP_TEST_VOLT_ENTRY")
class PairedEntry(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.base = Path(os.environ["XSHARP_TEST_VOLT_ENTRY"])
        cls.low,cls.rows,cls.warnings = live.paired(cls.base)
        cls.by_frame = defaultdict(list)
        cls.by_pc = defaultdict(list)
        for r in cls.rows:
            cls.by_frame[r[0]].append(r)
            cls.by_pc[r[1]].append(r)

    def test_edge_and_release(self):
        self.assertEqual((len(self.low),len(self.rows)),(6750208,2512))
        self.assertEqual([(r[0],r[2],r[4]&255) for r in self.by_pc[0x04D261]],[(1636,584309634,0xE6)])
        for n,step,frame,timer,contact,floor,y in (
                (1656,6,10,2,4,0,93952),(1657,0,10,1,0,0,93952),(1658,2,27,4,0,0,93952),
                (1659,2,27,4,0,0,94016),(1710,2,27,4,0,4,176007),(1711,4,27,4,4,4,176007)):
            w = live.block(self.low,n)
            self.assertEqual(tuple(w[a] for a in (0x09DA,0x09DB,0x09EF,0x09EB,0x0A36,0x0A03)),
                             (0x66,step,frame,timer,contact,floor),n)
            self.assertEqual((int.from_bytes(w[0x09DC:0x09DF],"little"),
                              int.from_bytes(w[0x09DF:0x09E2],"little")),(1128016,y))
        self.assertEqual([r[0] for r in self.by_pc[0x04A239]],[1657])
        self.assertEqual([r[4]&255 for r in self.by_frame[1658] if r[1]==0x04B8F4],[0x57])
        self.assertEqual([r[0] for r in self.by_pc[0x04A15C]],list(range(1659,1711)))
        self.assertEqual([r[0] for r in self.by_pc[0x3CB729]],[1845])
        self.assertEqual([r[0] for r in self.by_pc[0x3CB763]],[1878])

    def test_requests_and_two_observed_holds(self):
        fill = list(range(1880,1943,2))
        self.assertEqual([(r[0],r[4]&255,r[12]) for r in self.by_pc[0x3CB799]],
                         [(n,0x15,129+i) for i,n in enumerate(fill)])
        self.assertEqual([r[0] for r in self.by_pc[0x01802B] if r[4]&255==0x15],fill)
        self.assertEqual([live.block(self.low,n)[0x0D3F] for n in fill],list(range(1,33)))
        for pc in (0x0084BC,0x0084CA,0x0084E1):
            self.assertEqual([(r[0],r[4]&255,r[13]) for r in self.by_pc[pc]],[(1554,0x27,0),(1944,0x1A,0)])
        self.assertEqual([r[0] for r in self.by_pc[0x3CB7B0]],[1944])
        self.assertEqual([n for n in range(1554,2024) if live.block(self.low,n)[0x09CE]==255],
                         [*range(1554,1603),*range(1944,1992)])
        self.assertEqual([live.block(self.low,n)[0x0A7B] for n in (1944,1992,1993)],[128,128,0])

    def test_predict_every_completed_visit_from_1553(self):
        p = sim.seed((self.base/"normal/source.sfc").read_bytes(),live.block(self.low,1553))
        first = 1554
        sites = requests = checked = 0
        for end in sim.ENDS:
            if end == 1657:
                self.assertEqual(sim.controls(p), {
                    (0,0):(False,0,0,1128016,10), (1,2):(False,3,0,1128016,10),
                    (4,0):(True,4,6,1128392,10), (0,4):(True,4,6,1128392,10),
                })
            trace,calls = sim.step(p,end>=1994)
            obs = [r for n in range(first,end+1) for r in self.by_frame[n]]
            self.assertEqual(trace.events,[(r[1],r[3],r[4]&255,*r[7:]) for r in obs if r[1] in sim.CALLS],end)
            self.assertEqual(calls,[(r[1],r[4]&255) for r in obs if r[1] in (0x01802B,0x0084BC)],end)
            sites += len(trace.events)
            requests += len(calls)
            low = live.block(self.low,end)
            for a,b in sim.RECORDS:
                self.assertEqual(bytes(p.byte(i) for i in range(a,b)),low[a:b],(end,hex(a)))
                checked += b-a
            first = end+1
        self.assertEqual((sites,requests,checked),(1923,36,238720))


if __name__ == "__main__":
    unittest.main()

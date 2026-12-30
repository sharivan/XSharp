"""B188. Observe projectile $1A/4 across both lower releases in Doppler II."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
import native_kurageil_ports as ports
from test_x2_slidame_contact import fork
from test_x3_bank01_03_hud import foreground
from test_x3_b167_fang import read_cells
from test_x3_volt_upper import CORE, J, choose, visit

W, RETURN = 0x10D8, 0x7FCD96
RELEASE = {4: (4516,548), 5: (4702,548)}
COMPARE = (171,172,173,218,219,264,265,303,304,305)


def point(p, base):
    return tuple(p.byte(base+i)+256*p.word(base+i+1) for i in (4,7))


def expected(role, t):
    """Post-motion position in 1/256 px. The floor contact corrects Y on visit 218."""
    x,y = RELEASE[role]
    travel = min(t-172,max(264-t,0))
    dock = max(0,t-264)
    sign = 1 if role == 4 else -1
    return x*256 + sign*(travel*614+dock*192), y*256 + travel*818 + dock*64 + 256*(t>=218)


def trial(seed, role, t, dx=0, dy=0):
    """Supply one initialized normal pellet. Its own pass moves it to the chosen point."""
    p = fork(seed)
    if p.word(W):
        raise ValueError("Expected a free weapon slot")
    x,y = RELEASE[role] if t == 171 else (p.word(J+5),p.word(J+8))
    sign = 1 if role == 4 else -1
    for i in range(64):
        p.put(W+i, 0)
    for off,value in ((0,0x0201),(5,x+dx-6*sign),(8,y+dy),(26,0x600*sign & 65535),(32,0xB7FB)):
        p.put(W+off, value, 2)
    p.put(W+17, 0x44 if sign == 1 else 4)
    cells = read_cells(p, lambda: visit(p,t))
    return p,cells


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Set XSHARP_TEST_ROM_X3")
class NativeClaw(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        image = load_game("X3")
        seed = ports.ready(image)
        fg = foreground(image, 11)
        seed._ram.update({a:v for a,v in fg._ram.items()
                          if 0x7E2800 <= a or 0x7E09C2 <= a < 0x7E09C8})
        cls.before = {}
        cls.pose = {}
        cls.actual = {}
        for role in RELEASE:
            p = choose(seed, role)
            for t in range(98,306):
                if t in COMPARE:
                    cls.before[role,t] = fork(p)
                tr = visit(p,t)
                cls.pose[role,t] = tr.submissions
                cls.actual[role,t] = (point(p,J), p.word(J), p.byte(J+3),
                                      p.word(J+54), p.byte(J+53), p.byte(RETURN), 0x08CDEE in tr)

    def test_two_lower_releases_and_uninterrupted_round_trips(self):
        for role,(x,y) in RELEASE.items():
            d = CORE+role*64
            before = self.before[role,171]
            self.assertEqual((before.word(d+5),before.word(d+8),before.byte(d+15),before.word(J)),
                             (4576 if role==4 else 4640,564,1,0))
            after = self.before[role,172]
            self.assertIn(0x3CBB80,after.trace)
            self.assertIn(0x3CBD57,after.trace)
            self.assertEqual((after.word(J),after.word(J+10),after.word(J+62),point(after,J)),
                             (1,0x041A,d,(x*256,y*256)))
            init = self.before[role,173]
            self.assertIn(0x08CC13,init.trace)
            self.assertEqual(tuple(init.byte(J+i) for i in (38,39,40)),(6,6,13))
            self.assertEqual(init.word(J+32),0xD42B)
            for t in range(172,305):
                self.assertEqual(self.actual[role,t],
                                 (expected(role,t),0x0241 if t<304 else 0x0441,
                                  0 if t<218 or t==304 else 2 if t<264 else 4,
                                  min(t-172,max(264-t,0)),304-t if t>=264 else 0,
                                  int(t==304),t>=173), (role,t))
            self.assertEqual(self.actual[role,305][1],0)

    def test_active_attachment_and_detached_submissions_before_motion(self):
        for role,(x,y) in RELEASE.items():
            d = CORE+role*64
            for t in range(98,305):
                submits = self.pose[role,t]
                attached = [s for s in submits if CORE < s[0] <= CORE+5*64]
                image = (5 if t<114 else 6+(t-114)//4 if t<174 else
                         21 if t<204 else min(26,22+(t-204)//4))
                self.assertEqual(attached, [(d,0xA1,image,4576 if role==4 else 4640,
                                             564,0x39 if role==4 else 0x79)],(role,t))
                detached = [s for s in submits if s[0]==J]
                if t<173:
                    self.assertEqual(detached,[])
                    continue
                cx,cy = expected(role,t-1)
                frame = 27+(173-t)%16 if t<=264 else 27
                self.assertEqual(detached,[(J,0xA1,frame,cx//256,cy//256,
                                             0x79 if role==4 else 0x39)],(role,t))
                self.assertLess(submits.index(detached[0]),submits.index(attached[0]))

    def test_normal_pellet_is_reflected_even_on_the_last_docking_visit(self):
        for role in RELEASE:
            for t in COMPARE:
                with self.subTest(role=role,t=t):
                    p,cells = trial(self.before[role,t], role,t)
                    probe = 173<=t<=304
                    self.assertEqual(0x08CDEE in p.trace, probe)
                    self.assertEqual([(c.receiver,c.weapon,c.row,c.column,c.cell,c.response)for c in cells],
                                     [(J,W,13,0,0x06E667,128)] if probe else [])
                    self.assertEqual((p.byte(W+1),p.byte(W+48)),(4,1) if probe else (2,0))
                    self.assertEqual(p.byte(RETURN),int(t>=304))
                    self.assertEqual(point(p,J),self.actual[role,t][0])
                    if probe:
                        self.assertEqual((p.byte(J+39),p.byte(J+48)),(6,0))
                        if t == 304:
                            self.assertLess(p.trace.index(0x08CE64),p.trace.index(0x08CDEE))
                        visit(p,t+1)
                        self.assertEqual((p.byte(W+1),p.byte(W+48),p.word(W+26),p.word(W+28)),
                                         (2,2,0xFA00 if role==4 else 0x0600,0x0300))

    def test_projectile_submission_position_precedes_its_collision_center(self):
        for role in RELEASE:
            for t in (173,219):
                base = self.before[role,t]
                x,y = expected(role,t)
                for sign in (-1,1):
                    for delta in (14,15):
                        p,cells = trial(base,role,t,x//256-base.word(J+5)+sign*delta,
                                        y//256-base.word(J+8))
                        self.assertEqual(abs(p.word(J+5)-p.word(W+5)),delta)
                        self.assertEqual([c.response for c in cells],[128] if delta==14 else [],
                                         (role,t,sign,delta))


if __name__ == "__main__":
    unittest.main()

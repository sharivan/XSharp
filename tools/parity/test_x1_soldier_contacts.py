"""B167. Armor Soldier's short row-5 window after an enabled hit."""
from pathlib import Path
import os
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from managed_x1_soldier_contacts import commands
import native_x1_soldier_contacts as n


MANAGED = __name__ == "__main__" and sys.argv[1:] == ["--managed"]
REPLAY = MANAGED or (__name__ == "__main__" and sys.argv[1:] == ["--replay"])
# Release visit and column -> debits, row 3 response and visit count.
EXPECT = {
    (102,11): ((24,30,36,42),1,43),
    (102,12): ((17,),2,25),
    (102,21): ((17,23),6,None),
    (102,10): ((),1,11),
    (102,19): ((41,),1,43),
    (1,12): ((4,),2,12),
    (1,11): ((1,2,3),1,4),
}


def deliveries(age,c):
    if age==102 and c.column==11:
        return range(24,43)
    if age==102 and c.column==21:
        return range(17,25 if c.dx<0 else 27)
    return EXPECT[age,c.column][0]


def cases():
    for dx in (-40,40):
        for age,selections in ((102,((10,False),(12,False),(12,True),(8,False),(8,True))),
                               (1,((12,False),(10,False)))):
            for selection,charged in selections:
                yield age,n.Attack(dx,selection,charged,0)


@unittest.skipUnless(REPLAY,"Use --replay or --managed with X1 USA v1.0")
class SoldierContacts(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        source = n.stage(load_game("X1"))
        cls.terrain = tuple(n.terrain(source))
        cls.rows = {}
        prefixes = {}
        for age,c in cases():
            key = c.dx,age,c.selection if c.charged else 0
            if key not in prefixes:
                prefixes[key] = n.prefix(source,key[0],key[2],age)
            cls.rows[age,c] = tuple(n.run(prefixes[key],c,43))
        cls.histories = {k:v for k,(_,v) in prefixes.items()}

    def test_suit_occupancy(self):
        self.assertEqual(len(self.terrain),252)
        self.assertEqual(sum(len(hist) for hist in self.histories.values()),614)
        for dx in (-40,40):
            route = self.histories[dx,102,0]
            self.assertEqual(route,self.histories[dx,102,12])
            self.assertEqual(route,self.histories[dx,102,8])
            self.assertEqual(route[:1],self.histories[dx,1,0])
            direction = 1 if dx<0 else -1
            for t,z in enumerate(route):
                p,v = z.pilot,z.vehicle
                self.assertEqual((z.before,z.contacts,z.after),((),(),()))
                self.assertEqual((p.health,p.row,p.occupied,p.shape),
                                 (3,3,False,0xCF31) if t<101 else (16,3,True,0xCF3B))
                self.assertEqual((p.phase,p.action,p.timer),
                                 (2,0 if t<61 else 2 if t<101 else 4,61-t if 1<=t<=60 else 0))
                self.assertEqual((v.active,v.x,v.y),(int(t<101),2192 if dx<0 else 2129,
                                 1376 if t<2 else 1374),(dx,t))
                if t:
                    self.assertEqual(v.health,16)
                self.assertEqual(p.x,2160+direction*min(39,max(0,t-61)))
            self.assertEqual([route[t].pilot.y for t in (0,1,61,62,99,100,101)],
                             [1392,1389,1389,1384,1384,1389,1381])

    def test_response_and_recoil(self):
        visits = observations = contacts = zeros = 0
        for (age,c),rows in self.rows.items():
            debits,damage,count = EXPECT[age,c.column]
            self.assertEqual(len(rows),count or (36 if c.dx<0 else 37))
            armored = age==102
            hp = 16 if armored else 3
            previous = -20
            for t,z in enumerate(rows):
                visits += 1
                observations += len(z.before)
                tag = age,c,t
                p = z.pilot
                self.assertEqual(p.occupied,armored,tag)
                if t in deliveries(age,c):
                    enabled = t in debits
                    self.assertEqual(enabled,not armored or t-previous>=6,tag)
                    amount = damage if enabled else 0
                    slot = 4 if c.column==19 else 0
                    self.assertEqual(next(s.inhibit for s in z.before if s.slot==slot),0,tag)
                    after = max(0,hp-amount)
                    base = 0x86EFD7 if enabled else 0x86EF9B
                    self.assertEqual(z.contacts,(n.Contact(slot,3 if enabled else 5,c.column,
                                     base+c.column,amount,hp,after|128,8 if after else 6,int(bool(after))),),tag)
                    self.assertEqual(len(z.direction),1,tag)
                    speed,sx,bx,side = z.direction[0]
                    sign = 1 if c.dx<0 else -1
                    velocity = {11:2048,12:768,19:0,21:2048}[c.column]
                    self.assertEqual((speed,side),((sign*velocity)&65535,64 if c.dx>0 else 0),tag)
                    if c.column==21 and t==23:
                        self.assertEqual((sx,bx),(2232,2224) if c.dx<0 else (2088,2094),tag)
                    contacts += 1
                    hp = after
                    if enabled:
                        previous = t
                        if armored:
                            self.assertEqual(p.recoil,(amount*(256 if c.dx<0 else -256))&65535,tag)
                    else:
                        zeros += 1
                else:
                    self.assertEqual(z.contacts,(),tag)
                self.assertEqual(p.health,hp+128*bool(z.contacts),tag)
                delay = max(0,5-(t-previous)) if armored else 0
                self.assertEqual((p.delay,p.row),(delay,5 if delay else 3),tag)
            if not armored and c.selection==12:
                self.assertEqual(rows[5].pilot.action,2)
                self.assertEqual(rows[-1].pilot.health,1)
            if c.column==21:
                end = rows[-1].pilot
                self.assertEqual((end.x,end.y,end.health),(2224,1374,4) if c.dx<0 else (2039,1377,4))
        self.assertEqual((visits,observations,contacts,zeros),(349,532,68,44))

    @unittest.skipUnless(MANAGED,"Requires b278f85d with the Armor Soldier and Ride Armor metadata")
    def test_compiled_contacts(self):
        runs = [(age,c,len(rows),mode) for (age,c),rows in self.rows.items()
                for mode in ((0,1,3,7) if c.selection==12 else (0,3,7))]
        actors,shots = {},{}
        for line in commands(os.environ["XSHARP_TEST_CLOCK_BUILD"],os.environ["XSHARP_TEST_X1_BANKS"],
                             self.terrain,runs):
            name,*data = line.split()
            i,t,*v = map(int,data)
            if name=="SHOT":
                shots.setdefault((i,t),[]).append(v)
            else:
                self.assertEqual(name,"ACTOR")
                self.assertNotIn((i,t),actors)
                actors[i,t] = v
        frames = projectiles = 0
        for i,(age,c,count,mode) in enumerate(runs):
            standard,inclusive,snap = (bool(mode&bit) for bit in (1,2,4))
            ctrl = self.histories[c.dx,age,c.selection if c.charged else 0]+self.rows[age,c]
            hp = 3
            changes = []
            heading = 1 if c.dx<0 else -1
            for t,z in enumerate(ctrl):
                tag = (age,c,mode,t)
                observed = shots.pop((i,t),[])
                frames += 1
                projectiles += len(observed)
                x,y,fx,fy,action,old,actual,mounted,landed,timer,recoil,delay,inv,live,can,closed,post,vehicle,vx,vy = actors.pop((i,t))
                p = z.pilot
                native = [[s.slot,s.subtype,s.x,s.y,s.fx,s.fy] for s in z.before]
                if age==102 and c.column==12 and mode==3 and t-age>=17:
                    if t-age==23:
                        native.clear()  # earlier retirement after earlier contact
                    elif t-age<23:
                        native[0][2] -= heading*3  # inclusive edge accepted one update earlier
                self.assertEqual([s[:6] for s in observed],native,tag)
                self.assertEqual(live,sum(1<<s[0] for s in observed if s[8]),tag)
                base = {10:1,11:1,12:6,19:1,21:3}[c.column]
                amount = EXPECT[age,c.column][1] if standard else base
                for s in observed:
                    self.assertEqual(s[6:8],[c.column,base],tag)
                    self.assertIn(s[8],(0,amount),tag)
                if t==1:
                    self.assertEqual((x,y),(2160,1387 if snap else 1392),tag)
                if age==102:
                    aboard = 101 if snap else 100
                    self.assertEqual(bool(mounted),t>=aboard,tag)
                    self.assertEqual(bool(vehicle),1<=t<aboard,tag)
                    if 1<=t<aboard:
                        self.assertEqual((vx,vy),(2192 if c.dx<0 else 2129,1376 if t<4 else 1374),tag)
                    if t==aboard:
                        self.assertEqual((x,y,fy,old),(2160+heading*(39 if snap else 38),1379,
                                         0 if snap else 64,16),tag)
                        hp = 16
                    if t==age:
                        self.assertEqual((x,y),(2160+heading*(39 if snap else 38),1373 if snap else 1379),tag)
                self.assertEqual(hp,old,tag)
                a = t-age
                overlaps = a in deliveries(age,c)
                early = age==102 and c.column==12 and not snap
                if early:
                    overlaps = a==16 or a==17 and not inclusive
                if c.column==21:
                    overlaps = 17<=a<=(22 if not standard else 24 if snap else 23)
                candidate = (16 if c.column==19 else 1) if overlaps else 0
                self.assertEqual((closed,can),(candidate,0 if early and a==16 else candidate),tag)
                chosen = closed if inclusive else can
                self.assertEqual(post,live&~chosen,tag)
                elapsed = a-changes[-1] if changes else 99
                self.assertEqual(bool(inv),bool(mounted and elapsed<6),tag)
                if chosen and not inv:
                    hp = max(0,hp-amount)
                    changes.append(a)
                    elapsed = 0
                self.assertEqual(hp,actual,tag)
                self.assertEqual(delay,max(0,6-elapsed) if mounted else 0,tag)
                if c.column==21 and a in (17,23):
                    self.assertEqual(observed[0][9],(heading*2048)&65535,tag)
                    if standard:
                        self.assertEqual(recoil,heading*(1536 if a==17 else -1536),tag)
                        self.assertEqual(p.recoil,(heading*1536)&65535,tag)
                        if snap and a==23:
                            self.assertEqual(x,2229 if c.dx<0 else 2090,tag)
                if hp==0:
                    break
            expected = EXPECT[age,c.column][0]
            if age==102 and c.column==12 and mode==3:
                expected = (16,)
            if c.column==21 and not standard:
                expected = (17,)
            self.assertEqual(tuple(changes),expected,(age,c,mode))
        self.assertEqual((actors,shots),({},{}))
        self.assertEqual((frames,projectiles),(4662,1762))


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if REPLAY else None)

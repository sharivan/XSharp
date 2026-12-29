"""B167. Camera-claimed Armor Soldier, boarding and post-hit response rows."""
from copy import deepcopy
from dataclasses import dataclass
from unittest.mock import patch

from native_x1_pecker_contacts import (
    Attack, BODY, PLAYER, POOL, STOPS, LOOKUP, RESULT, Contact, Shot, Trace,
    WEAPON, asm, camera, launch, level, placements, position, select, shot_input,
)
from test_x1_boss_victory import _queue_reset


V = 0x0E18
MARKER = 29
EX, EY = 2160, 1392
EXTRA_STOPS = (*STOPS,0x84A4AB)


@dataclass(frozen=True, slots=True)
class Vehicle:
    active: int
    x: int
    y: int
    phase: int
    action: int
    health: int


@dataclass(frozen=True, slots=True)
class Pilot:
    x: int
    y: int
    fx: int
    fy: int
    phase: int
    action: int
    entered: int
    occupied: bool
    health: int
    row: int
    feet: int
    recoil: int
    timer: int
    delay: int
    shape: int


@dataclass(frozen=True, slots=True)
class Record:
    vehicle: Vehicle
    pilot: Pilot
    before: tuple
    contacts: tuple
    after: tuple
    direction: tuple


def stage(image):
    events = placements.decode_directory(image,placements.DIRECTORIES["X1"])[10][2]
    e = events[MARKER]
    if (e.kind,e.selector,e.parameter,e.x,e.y)!=(3,0x2F,0,EX,EY):
        raise AssertionError("Unexpected Armor Soldier placement")
    p = level(image,10)
    p.put(0x0BA6,0x0D37,2)
    p.run(0x80DB70,limit=4000)
    p.run(0x80DB87,limit=30000)
    # Stage 0A event 01 sends command 14. Event 03 sends command 13.
    for addr,source,destination in ((0x86ED18,0x1E6E,0x1E5C),(0x86ED1C,0x1E68,0x1E5A)):
        if (p.word(addr),p.word(addr+2))!=(source,1280):
            raise AssertionError("Unexpected Y lock")
        p.put(destination,p.word(addr+2),2)
    return p,events


def claim(source,dx):
    base,events = source
    p = deepcopy(base)
    left = (EX//32)*32-(225 if dx<0 else 0)
    for a,v in ((0x1E4D,left),(0x1E6A,left+(-32 if dx<0 else 32)),(0x1E50,1280),(0x1E6C,1280),
                (PLAYER+5,EX+dx),(PLAYER+8,EY),(PLAYER+32,0xA552)):
        p.put(a,v,2)
    p.put(PLAYER+17,64 if dx<0 else 0)
    p.run(0x80DC4C,limit=5000)
    if camera.claims(p,events)!=[(MARKER,BODY)]:
        raise AssertionError("Unexpected camera claim")
    p.put(0x1E4D,EX-128,2)
    return p


def vehicle(p,t):
    _queue_reset(p,t)
    p.put(0x1FA3,p.word(0x1E4D),2)
    p.put(0x1FA5,p.word(0x1E50),2)
    active = bool(p.byte(V))
    select(p,0)
    p.run(0x80D21C,stop=(*EXTRA_STOPS,0x80D22C),limit=12000)
    if p.pc!=0x80D22C or (0x838000 in p.trace)!=active:
        raise AssertionError(f"Unexpected vehicle boundary {p.pc:06X}")


def shots(p):
    return tuple(Shot(i,p.byte(s+11),*position(p,s),p.byte(s+4),p.byte(s+7),p.byte(s+48))
                 for i,s in enumerate(POOL) if p.byte(s))


def receive(p):
    select(p,0)
    p.run(0x80D3F3,stop=EXTRA_STOPS,limit=30000)
    if p.pc in EXTRA_STOPS:
        raise AssertionError(f"Unexpected weapon boundary {p.pc:06X}")
    before = shots(p)
    pending,hits,directions = [],[],[]
    select(p,0)

    def observe(pc):
        if pc==LOOKUP:
            row,column = p.byte(BODY+40),p.byte(p.x+10)
            if ((p.d,p.m,p.ix,p.db)!=(BODY,8,16,0x86) or p.x not in POOL or
                p.y!=p.word(0x86EF37+2*row)+column):
                raise AssertionError("Unexpected response access")
            addr = 0x86EF37+p.y
            pending.extend((POOL.index(p.x),row,column,addr,p.byte(addr),p.byte(BODY+39)))
        elif pc==RESULT:
            if pending[0]!=POOL.index(p.x):
                raise AssertionError("Projectile changed during the response")
            hits.append(Contact(*pending,p.byte(BODY+39),p.byte(p.x+1),p.byte(p.x+48)))
            pending.clear()
        elif pc==0x849EC0:
            if not hits or p.x!=POOL[hits[-1].slot]:
                raise AssertionError("Unexpected direction source")
            speed = p.word(p.x+26)
            sx,bx,side = p.word(p.x+5),p.word(BODY+5),p.byte(0x1F1B)
            if side!=64*(bool(speed&32768) if speed else sx>=bx):
                raise AssertionError("Unexpected direction choice")
            directions.append((speed,sx,bx,side))

    with patch.object(p,"trace",Trace(observe)):
        p.run(0x80D500,stop=(*EXTRA_STOPS,0x80D50F),limit=45000)
        if p.pc!=0x80D50F or pending or 0x83C5AB not in p.trace:
            raise AssertionError(f"Unexpected soldier boundary {p.pc:06X}")
    v = Vehicle(p.byte(V),*position(p,V),p.byte(V+1),p.byte(V+2),p.byte(V+39))
    b = Pilot(*position(p,BODY),p.byte(BODY+4),p.byte(BODY+7),p.byte(BODY+1),
              p.byte(BODY+2),p.byte(BODY+3),bool(p.byte(BODY+16)&64),
              p.byte(BODY+39),p.byte(BODY+40),p.byte(BODY+43)&4,p.word(BODY+54),
              p.byte(BODY+52),p.byte(BODY+53),p.word(BODY+32))
    return Record(v,b,before,tuple(hits),shots(p),tuple(directions))


def equip(p,selection):
    p.put(0x1F99,2)
    p.put(0x1F85+selection,0xDC00,2)
    p.put(PLAYER+51,selection)
    p.put(PLAYER+103,asm.read(p.image,0x86BAB8+selection//2,1)[0])


def prefix(source,dx,selection=0,age=102):
    base,events = source
    if selection:
        base = deepcopy(base)
        equip(base,selection)
        for t in range(179-age):
            _queue_reset(base,t)
            shot_input(base,True,False)
    p = claim((base,events),dx)
    rows = []
    for t in range(age):
        vehicle(p,t)
        if selection:
            shot_input(p,True,False)
        rows.append(receive(p))
    if selection and tuple(p.byte(PLAYER+i) for i in (87,88,89,91))!=(1,4,0,1):
        raise AssertionError("Held charge expired")
    return p,tuple(rows)


def run(start,case,count):
    base,history = start
    p = deepcopy(base)
    if not case.charged:
        equip(p,case.selection)
    for t in range(count):
        vehicle(p,len(history)+t)
        if t==0:
            p = launch(p,case)
        else:
            shot_input(p,False,False)
        row = receive(p)
        yield row
        if row.pilot.phase==4 or not row.after:
            return


def terrain(source):
    p = deepcopy(source[0])
    select(p,WEAPON)
    for y in range(80,92):
        for x in range(125,146):
            p.put(WEAPON+5,x*16,2)
            p.put(WEAPON+8,y*16,2)
            p.run(0x8490A0)
            yield x,y,p.a&255

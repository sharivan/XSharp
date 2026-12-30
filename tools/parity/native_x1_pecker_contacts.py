"""B167. X1 camera event 34 and the four stage weapons against a standard receiver."""
from copy import deepcopy
from dataclasses import dataclass
from unittest.mock import patch

import annotated_routines as asm
import native_camera_preload as camera
import native_placements as placements
from native_x1_storm_contacts import (
    BODY, PLAYER, WEAPON, STOPS, LOOKUP, RESULT, Trace, _queue_reset, position, select, weapons,
)
from native_x1_torpedo_contacts import FLIGHT, POOL, multiplier
from test_x1_bank83_riders import level


@dataclass(frozen=True, slots=True)
class Attack:
    dx: int
    selection: int
    charged: bool
    pose: int

    @property
    def column(self):
        return 6+self.selection//2+9*self.charged


@dataclass(frozen=True, slots=True)
class Shot:
    slot: int
    subtype: int
    x: int
    y: int
    fx: int
    fy: int
    inhibit: int


@dataclass(frozen=True, slots=True)
class Contact:
    slot: int
    row: int
    column: int
    address: int
    response: int
    before: int
    after: int
    routine: int
    inhibit: int


@dataclass(frozen=True, slots=True)
class Bird:
    x: int
    y: int
    mode: int
    action: int
    timer: int
    health: int
    hits: tuple


@dataclass(frozen=True, slots=True)
class Visit:
    shots: tuple
    enemy: Bird


def seed(image):
    events = placements.decode_directory(image,placements.DIRECTORIES["X1"])[2][2]
    marker = events[34]
    if (marker.index,marker.kind,marker.selector,marker.parameter,marker.x,marker.y)!=(34,3,30,0,3368,629):
        raise AssertionError("Unexpected Mad Pecker event")
    p = level(image,2)
    p.run(0x80DB70,limit=4000)
    p.run(0x80DB87,limit=30000)
    return p,events


def receive(p):
    select(p,BODY)
    p.put(0x1FA3,p.word(0x1E4D),2)
    p.put(0x1FA5,p.word(0x1E50),2)
    pending,hits = [],[]

    def observe(pc):
        if pc==LOOKUP:
            row,column = p.byte(BODY+40),p.byte(p.x+10)
            if ((p.d,p.m,p.ix,p.db)!=(BODY,8,16,0x86) or p.x not in POOL or
                p.y!=p.word(0x86EF37+2*row)+column):
                raise AssertionError("Unexpected table index")
            addr = 0x86EF37+p.y
            pending.extend((POOL.index(p.x),row,column,addr,p.byte(addr),p.byte(BODY+39)))
        elif pc==RESULT:
            if pending[0]!=POOL.index(p.x):
                raise AssertionError("Slot changed during response")
            hits.append(Contact(*pending,p.byte(BODY+39),p.byte(p.x+1),p.byte(p.x+48)))
            pending.clear()

    with patch.object(p,"trace",Trace(observe)):
        p.run(0x80D546,stop=STOPS,limit=45000)
        if p.pc!=0x80FA61 or pending or 0x82A7E2 not in p.trace:
            raise AssertionError(f"Unexpected Mad Pecker boundary {p.pc:06X}")
    return Bird(*position(p,BODY),p.byte(BODY+1),p.byte(BODY+2),p.byte(BODY+51),
                p.byte(BODY+39),tuple(hits))


def claim(start, dx):
    base,events = start
    e = events[34]
    p = deepcopy(base)
    # Select the entering column from either side. Leave the camera still after this scan.
    left = 3135 if dx<0 else 3360
    for a,v in ((0x1E4D,left),(0x1E50,512),(0x1E6A,left+(-32 if dx<0 else 32)),(0x1E6C,512),
                (PLAYER+5,e.x+dx),(PLAYER+8,e.y),(PLAYER+32,0xA552)):
        p.put(a,v,2)
    p.put(PLAYER+17,64 if dx<0 else 0)
    p.run(0x80DC4C,limit=5000)
    if camera.claims(p,events)!=[(34,BODY)]:
        raise AssertionError("Camera did not allocate just event 34")
    _queue_reset(p,0)
    b = receive(p)
    if (b.x,b.y,b.mode,b.health,p.byte(BODY+40),p.word(BODY+32))!=(3368+(14 if dx<0 else -14),629,2,6,3,0xCB46):
        raise AssertionError("Unexpected first Mad Pecker visit")
    return p


def shot_input(p, held, edge):
    select(p,PLAYER)
    p.put(0xBDE,0x4000 if held else 0,2)
    p.put(0xBE2,0x4000 if edge else 0,2)
    p.run(0x818151,stop=(*STOPS,0x818154))
    if p.pc!=0x818154 or 0x819FF7 in p.trace:
        raise AssertionError("Unexpected repeat pulse")
    p.run(0x8197C8,stop=STOPS,limit=4000)
    if p.pc in STOPS or p.s!=0x1FF:
        raise AssertionError(f"Unexpected charge boundary {p.pc:06X}")


def equip(source,selection,charged):
    base,events = source
    p = deepcopy(base)
    p.put(0x1F85+selection,0xDC00,2)
    p.put(0x1F99,2)
    p.put(PLAYER+51,selection)
    p.put(PLAYER+103,asm.read(p.image,0x86BAB8+selection//2,1)[0])
    # Enter with Shot held, no rising edge. Advance only the repeat and charge clocks.
    if charged:
        gates = {1:(180,2,0),31:(149,4,3),101:(79,4,2),179:(1,4,1)}
        for age in range(1,180):
            _queue_reset(p,age)
            shot_input(p,True,False)
            if p.byte(PLAYER+89) or p.word(0xBE2):
                raise AssertionError("Premature release or injected press")
            if age in gates and tuple(p.byte(PLAYER+i) for i in (87,88,91))!=gates[age]:
                raise AssertionError("Unexpected charge phase")
    return p,events


def launch(start,c):
    p = deepcopy(start)
    shot_input(p,not c.charged,not c.charged)
    if p.byte(PLAYER+89)!=(4 if c.charged else 0):
        raise AssertionError("Unexpected release request")
    select(p,PLAYER)
    if c.pose==0:
        p.a = 0
        p.run(0x8193A8,stop=STOPS,limit=5000)
        end = 0x81942A
    elif c.pose==9:
        end = 0x818434
        p.run(0x818425,stop=(*STOPS,end),limit=5000)
    else:
        raise ValueError(c.pose)
    if (p.pc,p.byte(WEAPON+10),p.byte(PLAYER+53))!=(end,c.column,1) or 0x8193A8 not in p.trace:
        raise AssertionError("Weapon release refused")
    if c.selection==2:
        multiplier(p)
    return p


def attacks(source):
    for selection in (2,8,10,12):
        for charged in (False,True):
            prefix = equip(source,selection,charged)
            for dx in (-30,30):
                bird = claim(prefix,dx)
                for pose in (0,9):
                    case = Attack(dx,selection,charged,pose)
                    yield case,tuple(run(bird,case))


def run(start, c, count=17):
    p = launch(start,c)
    for t in range(count):
        _queue_reset(p,t+1)
        weapons(p,sweep=True,stop=(*FLIGHT,0x84A4AB))
        if p.pc in (*STOPS,0x84A4AB):
            raise AssertionError(f"Unexpected projectile boundary {p.pc:06X}")
        shots = tuple(Shot(i,p.byte(s+11),*position(p,s),p.byte(s+4),p.byte(s+7),p.byte(s+48))
                      for i,s in enumerate(POOL) if p.byte(s))
        b = receive(p)
        yield Visit(shots,b)
        if not shots or b.mode==8 or b.hits and c.selection==2:
            return


def materials(start):
    # Sample a separate probe. Coordinates and attack state of the paired runs are untouched.
    p = deepcopy(start[0])
    select(p,WEAPON)
    for y in range(36,48):
        for x in range(204,217):
            p.put(WEAPON+5,x*16,2)
            p.put(WEAPON+8,y*16,2)
            p.run(0x8490A0)
            yield x,y,p.a&255

"""B167 and G03. Target eligibility across consecutive Mole Borer and torpedo sweeps."""
from copy import deepcopy
from dataclasses import dataclass
from unittest.mock import patch

import annotated_routines as asm
from native_x1_storm_contacts import (
    BODY, LOWER, PLAYER, STOPS, WEAPON, Case, Trace, _queue_reset, position, prepare, receiver, select, weapons,
)
from test_x1_bank83_weapons import signed

POOL = tuple(WEAPON+64*i for i in range(8))
# $80:CF02 is the first measured product read. Only weapon sweeps have the multiplier fixture.
FLIGHT = tuple(edge for edge in STOPS if edge != 0x80CF02)


@dataclass(frozen=True, slots=True)
class Torpedo:
    index: int
    spread: int
    x: int
    y: int
    fx: int
    fy: int
    vx: int
    vy: int
    heading: int
    thrust: int
    selector: int
    target: int
    distance: int


@dataclass(frozen=True, slots=True)
class Visit:
    owners: int
    shots: tuple
    borers: tuple
    scans: int
    categories: tuple
    measured: int


def multiplier(p):
    # Model the unsigned product at the read. The CPU computes scores and angles.
    read = p.byte

    def byte(address):
        if address == 0x864216:
            (first, left), (last, right) = p.writes[-2:]
            if (first,last) != (0x864202,0x864203):
                raise AssertionError("Unexpected multiplier access")
            p.put(0x4216,left*right,2)
        return read(address)
    p.byte = byte


def setup(seed, case, *, keep_body=False):
    p = deepcopy(seed)
    x,y = position(p,BODY)
    for i,dx in enumerate(case.targets):
        d = BODY+64*i
        p.put(d,1)
        p.put(d+10,44)
        p.put(d+5,x+dx,2)
        p.put(d+8,y,2)
    for a,v in ((PLAYER+5,x+case.dx),(PLAYER+8,y+case.dy),(PLAYER+32,0xA552),(0x1F87,0xDC00)):
        p.put(a,v,2)
    p.put(PLAYER+17,64 if case.dx<0 else 0)
    p.put(PLAYER+51,2)
    p.put(PLAYER+103,asm.read(p.image,0x86BAB9,1)[0])
    p.put(PLAYER+89,4 if case.charged else 0)
    _queue_reset(p,0)
    for i in range(len(case.targets)):
        d = BODY+64*i
        receiver(p,d,slots=POOL)
        if tuple(p.byte(d+j) for j in (0,14,39,40,48)) != (1,129,60,0,0):
            raise AssertionError("Unexpected first Mole Borer visit")
    select(p,PLAYER)
    p.a = 0
    p.run(0x8193A8, stop=STOPS,limit=4500)
    check = p.pc,p.byte(WEAPON+10),p.byte(LOWER),p.word(0x1F87),p.byte(PLAYER+53)
    if check != (0x81942A,16 if case.charged else 7,0,0xD900 if case.charged else 0xDB80,1):
        raise AssertionError(check)
    if keep_body:
        for i in range(len(case.targets)):
            p.put(BODY+64*i+40,9)  # Isolated positive control for the launch scan only.
    multiplier(p)
    return p


def step(p, case, t):
    _queue_reset(p,t+1)
    categories = []

    def observe(pc):
        if pc == 0x839064:
            if p.m!=8 or p.ix!=16 or p.d not in POOL:
                raise AssertionError("Changed target scan entry")
            categories.append((POOL.index(p.d),p.x,p.byte(p.x+40)))

    with patch.object(p,"trace",Trace(observe)):
        weapons(p,sweep=True,stop=FLIGHT)
        if p.pc in FLIGHT:
            raise AssertionError(f"Unexpected weapon boundary {p.pc:06X}")
        scans = p.trace.count(0x839053)
        measured = p.trace.count(0x839087)
    shots = []
    for i,s in enumerate(POOL):
        if not p.byte(s):
            continue
        check = p.byte(s+1),p.byte(s+10),p.word(s+32),p.byte(s+48)
        if check != (2,16 if case.charged else 7,0xBFA4 if case.charged else 0xBED0,0):
            raise AssertionError(check)
        shots.append(Torpedo(i,p.byte(s+11),*position(p,s),p.byte(s+4),p.byte(s+7),
                             signed(p.word(s+26)),-signed(p.word(s+28)),p.byte(s+55),p.byte(s+59),
                             p.byte(s+61),p.word(s+12),p.word(s+57)))
    actors = []
    for i in range(len(case.targets)):
        d = BODY+64*i
        actors.append(receiver(p,d,slots=POOL))
        if p.byte(d+40)!=0:
            raise AssertionError("Mole Borer did not finish on the drill row")
    return Visit(p.byte(PLAYER+53),tuple(shots),tuple(actors),scans,tuple(categories),measured)


def run(seed, case, count, *, keep_body=False):
    p = setup(seed,case,keep_body=keep_body)
    for t in range(count):
        visit = step(p,case,t)
        yield visit
        if not visit.shots:
            return
        if case.charged and any(h.row==9 for b in visit.borers for h in b.hits):
            # Follow the first body impact to the external effect entry, then stop.
            _queue_reset(p,t+2)
            weapons(p,sweep=True,stop=(*FLIGHT,0x84A4AB))
            if p.pc != 0x84A4AB:
                raise AssertionError(f"Unexpected effect boundary {p.pc:06X}")
            return

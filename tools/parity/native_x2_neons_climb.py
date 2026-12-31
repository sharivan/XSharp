"""P01. Neons, the upper slopes, charged dash jump and fourth wall kick."""
import argparse
from base64 import b64encode
from hashlib import sha256
import json
from pathlib import Path
from types import SimpleNamespace

from native_probe import Probe
from managed_clock_control import run_control
from managed_field_symbols import documents
import native_x2_neons_wall as wall
import native_x2_neons_life as life
from native_x2_neons_life import (REVISION, asm, dash, ex, digest, word, require, route,
    verify, raw_pos, preload, signed, foreground, material, Trace)
from native_x2_neons_dash import P, dispatch, initialize, span


DEST=dash.DEST.parent/"p01-neons-climb"
FIRST,LAST=604,686
POINTS=frozenset((*wall.MARKS,0xce75,0xcf2f,0x08ba47,0x08ba57,0x08ba25,0x08c30a,0x08c30c))


class Upper(route.Workers):
    def append(self,pc):
        p=self.p
        t=p.display
        if ex.FIRST<=t<=LAST and pc in ex.EXTRA:
            self.visits.append(route.game.ready.state(p,pc,self.elapsed))
        if t==LAST and pc==life.HEART and p.d==life.K:
            p.local.heart=dict(site=pc,reg=(p.a,p.x,p.y,p.db,p.p,p.s),before=life.record(p),
                               low=bytes(p.byte(i)for i in range(8192)))
        if FIRST<=t<=LAST and pc in POINTS:
            stamps=p.local.wall.setdefault(t,{})
            if pc not in stamps:
                stamps[pc]=self.elapsed
            if pc==0xCEA4:
                def mask(base,count,stride):
                    return sum(bool(p.word(base+i*stride))<<i for i in range(count))
                p.local.entry[t]=[p.byte(0x09cc),p.word(0x09d6),mask(0x1818,40,32),mask(0x10D8,9,64)]
            if pc in (0xCEA4,0xCEA8,0xCEBD,0xCF10,0xCF1A,0xCF1E,0xCF26,0xCF2F):
                p.local.bodies[t,pc]=span(p,P)
            if pc==0xCEA8:
                p.local.small[t]=bytes(p.byte(0x1818+i)for i in range(40*32))
        super().append(pc)


def follow(image,base):
    movie=base/"MN"/"normal"/"recording.bk2"
    require(route.full.live.digest(movie).upper()==route.full.live.reference("MN")["movie_sha256"].upper(),
            "Wrong private recording")
    p,phase,pc,offset,pads=route.start(image,movie,"MN")
    p.local=SimpleNamespace(wall={},entry={},bodies={},small={})
    p.trace=Upper(p,None)
    rows=list(route.game.advance(p,phase,pc,offset,pads[:LAST-route.FIRST+1]))
    return p.local,rows


SOURCES=wall.SOURCES+("XSharp.Gameplay.X2/X2MainActorWorkPlanner.cs","XSharpShared/Engine/Collision/SnesSlopeSurface.cs")
PROGRAM=(wall.PROGRAM.split('    object Measure(')[0].replace("x-704","x-736").replace("y-624","y-528")
    .replace("(uint)k>=12","(uint)k>=20").replace("table[12*h+k]","table[20*h+k]"))+r'''
    object Measure(X2PlayerDispatchState source)
    {
        try
        {
            var part=new XSharp.Engine.Players.X2BusterChargeControl();
            part.Restore(state);
            var result=X2PlayerDispatchWorkPlanner.MeasureCharging(source,input,Tile,part,new(),true);
            if(part.Snapshot!=c) throw new InvalidDataException($"Charge prediction on {t}");
            var r=result.Player;
            int[] fields=[r.Mode,r.Substate,r.Motion.XRaw,r.Motion.YRaw,
                unchecked((ushort)r.Motion.VelocityX),unchecked((ushort)r.Motion.VelocityY),
                r.Timers.StepTime,r.Timers.WalkGrace,r.Wall.SlideDelay77,r.Wall.Probe81,
                r.Wall.DashWindow56,unchecked((ushort)r.Wall.SlideVelocity61),r.Motion.AirSpeed,
                r.Motion.GravityY,r.DashBoost55,r.Flags11,r.FallFlags87,r.Contacts2B,r.SideTile2D,r.Slope2E,
                r.Descriptor20];
            int[] pose=[r.Animation.ScriptAddress,r.Animation.Remaining,r.Animation.FrameFlags,
                        r.Animation.Flags,r.Timers.DashTime,r.Timers.DustCount];
            return new {cost=result.IntrinsicMasterCycles,fields,pose,result.WallKick,result.DustSlot,
                result.SparkSlot,result.WallDust,result.SmallSlots};
        }
        catch(NotSupportedException e){return new {e.Message};}
    }
    var late=X2LatePlayerWorkPlanner.Measure(W(0x22),W(0x24),W(5),W(8),unchecked((short)W(28)),
        v[0x11],v[0x2f],v[0x64],W(0x20),Tile);
    Console.WriteLine(JsonSerializer.Serialize(new {t,after,live=Measure(player),late,
        flat=t>=617&&t<=620?Measure(player with {Slope2E=59}):null}));
}
'''


def managed(image,build,w,low):
    q=foreground(image,1)
    grid=bytes(material(q,736+16*i,528+16*j)for j in range(14)for i in range(20))
    raw=[*documents(build,SOURCES,revision=REVISION),b64encode(grid).decode()]
    for t in range(FIRST,LAST+1):
        before=w.bodies[t,0xCEA4]
        terrain=w.bodies[t,0xCF10]
        logic,seed,small,weapons=w.entry[t]
        raw.append(" ".join(map(str,(t,b64encode(low[t-1]).decode(),word(before,0x36),word(before,0x3a),
            logic,small,seed,weapons,b64encode(terrain).decode()))))
    return [json.loads(s) for s in run_control(build,PROGRAM,raw,x2_gameplay=True)]




def run(q,low,held,slope=None):
    q._ram.update(enumerate(low,0x7e0000))
    q.s,q.a,q.x,q.y,q.db=0x136,0,0,0,6
    q._status(0x36)
    if slope is not None:q.put(P+46,slope)
    cost=dispatch(q,held)
    return cost,span(q,P),q.trace


def pose(v):
    return [word(v,20),v[19],v[23],v[15],v[0x52],v[0x75]]


def cases(q,mem,pad):
    out=[]
    for value in (0,1,2,3,5,9,59):
        c,b,m=run(q,mem,pad,value)
        out.append([value,c,m.count(0x08D71C),m.start.get(0x08BE9B),m.start.get(0x08BEA3),m.start.get(0x089812),
                    signed(word(b,26)),raw_pos(b,5),b[0x65],b[0x66]])
    return out


def difference(a,b):
    return [i for i,(x,y)in enumerate(zip(a,b,strict=True))if x!=y]


def small_mask(b):
    return sum(bool(word(b,i*32))<<i for i in range(40))


SURFACE=(0,1,2,3,4,5,6,7,8,9,10,11,12,0x3b)


def speed(image,surface,velocity,right):
    p=Probe(image,db=6,d=P)
    p.put(P+0x11,64*right)
    p.put(P+0x69,64*right)
    p.put(P+0x2e,surface)
    p.put(P+0x1a,velocity&65535,2)
    p.trace=Trace(p)
    p.run(0x08be9b,limit=100)
    return [surface,velocity,right,p.x,signed(p.word(P+0x1a)),p.trace.elapsed]


def controls(image):
    return [speed(image,s,v,r)for s in SURFACE for v,r in ((376,1),(-376,0),(0,1),(0,0),(376,0),(-376,1))]


def award(q,w,early):
    v=w.heart
    require(early==v["low"][P:P+192],"Unexpected modification before item")
    original=q._write
    writes=[]
    def observe(address,value,bits):
        original(address,value,bits)
        k=q._address(address)-0x7E0000-P
        if 0<=k<192:
            writes.append([q.trace[-1],k,bits,value&((1<<bits)-1)])
    q._write=observe
    try:
        cost,_,_=life.run(q,v)
    finally:
        q._write=original
    require(cost==13426 and q.byte(0x1f2b)==1 and span(q,P)==w.bodies[LAST,0xcf10],"Heart handoff")
    return writes


def compare_state(result,cost,b,small):
    require(result["cost"]==cost and result["fields"]==wall.fields(b),"Movement fields or cost")
    require(result["pose"]==pose(b),"Animation or timers")
    require(result["SmallSlots"]==small_mask(small),"Outstanding small slots")


def late_call(q,closed):
    q.put(0x1f2b,int(closed))
    q.run(0xcf10,stop=(0xcf2f if closed else 0xcf26,),limit=6000)
    return q.trace.elapsed,span(q,P),q.trace


def compare_late(w,t,r,q,early):
    tl=w.wall[t]
    if t==LAST:
        writes=award(q,w,early)
    else:
        require(early==w.bodies[t,0xcf10],"Changed player between calls")
    total,post,trace=late_call(q,False)
    late=trace.start[0xcf1e]-trace.start[0xcf1a]
    require(r["late"]==dict(X=word(post,5),Y=word(post,8),Contacts2B=post[43],IntrinsicMasterCycles=late),
            f"Late work {t}")
    if t==LAST:
        require(0xcf26 not in tl and 0xcf1a not in tl,"Heart gate")
        q._ram.update(enumerate(w.bodies[t,0xcf10],0x7e0000+P))
        cost,closed,skip=late_call(q,True)
        require(cost==tl[0xcf2f]-tl[0xcf10]and 0xcf1a not in skip and 0xcf26 not in skip,"Latch projection")
        require(closed==w.bodies[t,0xcf2f],"Latch state")
        return 0,closed,dict(cost=cost,open_late=late,open_total=total,writes=writes,diff=difference(closed,post))
    require(total==tl[0xcf26]-tl[0xcf10] and late==tl[0xcf1e]-tl[0xcf1a],"Late costs")
    require(post==w.bodies[t,0xcf1e]==w.bodies[t,0xcf26],"Late state")
    return late,post,None


def verify_requests(r,w,t):
    b=w.small[t]
    pending=r["SmallSlots"]^w.entry[t][2]
    requests=[]
    for field in ("DustSlot","SparkSlot","WallKick","WallDust"):
        event=r[field]
        if event is None:continue
        k=event["Slot"]if isinstance(event,dict)else event
        actor=b[k*32:k*32+32]
        require(actor[0]and pending&(1<<k),"Unexpected effect allocation")
        pending^=1<<k
        requests.append([t,field,k,actor[10],actor[11],word(actor,5),word(actor,8),actor[17]])
        if isinstance(event,dict):
            require([event["X"],event["Y"],event["Flags11"]]==requests[-1][5:],"Effect geometry")
    require(not pending,"Unattributed slot")
    return requests


def summarize(image,w,rows,proof,predictions):
    low={r.phase.display:r.low for r in rows}
    require(proof==life.read()["observations"]and life.dispatch(rows)==life.read()["dispatch"],"Changed task series")
    q=initialize(image,low[524])
    preload(q)
    states=sha256()
    slots=sha256()
    tests={}
    requests=[]
    details=[]
    for t,r in zip(range(FIRST,LAST+1),predictions,strict=True):
        require(r["t"]==t,"Wrong prediction order")
        a=low[t-1]
        held=word(w.bodies[t,0xcea4],54)
        tl=w.wall[t]
        if 616<=t<=621:tests[str(t)]=cases(q,a,held)
        if 617<=t<=620:
            cost,b,_=run(q,a,held,59)
            compare_state(r["flat"],cost,b,w.small[t])
        cost,b,m=run(q,a,held)
        require(cost==tl[0xCEA8]-tl[0xCEA4]and b==w.bodies[t,0xCEA8],f"Early visit {t}")
        require(all(m.start[k]==tl[k]-tl[0xCEA4]for k in wall.MARKS[:9]),"Changed early checkpoints")
        require(r["after"]==[b[k]for k in (0x57,0x58,0x5b,0x5a,0x82,0x8e,0x8f)],f"Charge fields {t}")
        result=r["live"]
        if 617<=t<=620:
            error="Unreviewed X2 landing or wall contact."if t==617 else "X2 slope-specific walk speed is outside this path."
            require(result==dict(Message=error),"Unexpected movement guard")
            observed=None
        else:
            compare_state(result,cost,b,w.small[t])
            requests.extend(verify_requests(result,w,t))
            observed=result["cost"]
        states.update(b)
        slots.update(w.small[t])
        late,post,edge=compare_late(w,t,r,q,b)
        states.update(post)
        require(post==low[t][P:P+192],f"Full player result {t}")
        details.append([t,cost,observed,late,tl[0x89605]-tl[0x89602],b[2],b[3],raw_pos(b,5),raw_pos(b,8),
                        signed(word(b,26)),signed(word(b,28)),b[43],b[45],b[46],b[47],
                        raw_pos(post,5),raw_pos(post,8),post[43],post[45],post[46],b[0x52],b[0x75],*r["after"][:5]])
    return dict(rom=asm.REVISIONS["X2"],revision=REVISION,observations=proof,controls=controls(image),
                states=states.hexdigest(),small=slots.hexdigest(),managed=digest(predictions),visits=details,
                requests=requests,slopes=tests,gate=edge)


def study(image,base,root,tasks,build):
    w,rows=follow(image,base)
    proof=verify(root,base,tasks,rows)
    return summarize(image,w,rows,proof,managed(image,build,w,{r.phase.display:r.low for r in rows}))


def check(data):
    require(data["rom"]==asm.REVISIONS["X2"] and data["revision"]==REVISION,"Wrong revision")
    require(data["observations"]==[498,18368,31396,1247],"Wrong callback sequence")
    for t,r in zip(range(FIRST,LAST+1),data["visits"],strict=True):
        require(len(r)==27 and r[0]==t,"Wrong visit")
        require((r[2]is None if 617<=t<=620 else r[2]==r[1]) and bool(r[3])==(t!=LAST),"Upper route coverage")
    require(len(data["controls"])==84 and len(data["requests"])==8,"Missing controls")
    require(digest(data)=="1acd2b0533aeb52e46f36bffa76dc4c4a5b08110cc31662c3fa459310b766099",
            "Changed receipt")


def render(data):
    check(data)
    root="https://github.com/sharivan/XSharp/blob/"+REVISION+"/"
    game=root+"XSharp.Gameplay.X2/"
    rows=[]
    for t,total,managed,late,charge,state,step,x,y,vx,vy,old,side,slope,reach,newx,newy,hit,_,tile,*_ in data["visits"]:
        if t not in (604,612,616,617,618,619,620,621,623,632,633,643,644,645,660,663,664,685,686):
            continue
        work=f"{total:,}" if managed is not None else f"**{total:,}**"
        rows.append(f"| {t} | {state:02X}/{step:02X} | {x:,} | {y:,} | {vx:,} | {vy:,} | "
                    f"{slope:02X}→{tile:02X} | {hit:02X} | {newx:,} | {newy:,} | {work} | {late:,} |")
    visits="\n".join(rows)
    rows=[]
    for slope,cost,calls,entry,lookup,end,vx,x,class1,class2 in data["slopes"]["617"]:
        rows.append(f"| {slope:02X} | {class1} | {vx} | {end-entry} | {cost:,} | {cost-27218:+,} |")
    table="\n".join(rows)
    return f"""# P01 · X2 USA · Neons, ramp landing to heart contact

**The four missing player calls are 617–620.** The player lands
on material 02, then walks at 376 subpixels per call. Substituting
material $3B gives the same velocity and coordinates here, but adds
**260 intrinsic master clocks per call**. There are two surface
classifications and each takes 130 more clocks on $3B.

[Receipt](p01-neons-climb.json) ·
[Generator](../../../tools/parity/native_x2_neons_climb.py) ·
[Tests](../../../tools/parity/test_x2_neons_climb.py) ·
[Previous three wall kicks](p01-neons-wall.md)

## Scope at `{REVISION[:9]}`

* [MeasureCharging]({game}X2PlayerDispatchWorkPlanner.Charge.cs)
  agrees on **79 of 83** visits beginning on 604, including the
  dash, launch, fourth wall kick and the player call on 686. The
  checks compare clocks, 21 movement fields, four animation fields,
  two timers and the small slot mask. The 79 accepted calls cost
  1,418,604 of 1,497,726 clocks. The charge controller independently
  agrees on seven fields across all 83 calls.
* [Movement]({game}X2PlayerDispatchWorkPlanner.cs) restricts the
  landing branch to flat support. It rejects material 02 on 617,
  then rejects slope-specific walk speeds on 618–620. The four
  flat substitutions are separate controls on both the CPU and
  the helper. All agree with each other at the substituted costs.
  Both the entry and walking lookups must price the real material.
* [Late terrain]({game}X2LatePlayerWorkPlanner.cs) agrees on all
  **82 actual calls**, totaling 1,624,100 clocks. The gate on 686
  skips the remaining call. These checks import the initial state
  at each dispatch. The [integrated entrance test]({root}XSharp.Tests/X2AirborneSearchTests.Approach.cs)
  remains a separate measure.

## Call sequence

Coordinates in this table use 1/256 pixel. VY is positive upward.
The early call runs `00:CEA4 JSL $089428` through the return at
`00:CEA8`. The late column covers `00:CF1A JSL $08C314` through
the return at `00:CF1E`. Slope is +$2E before and after the late
pass. Contact is the resulting +$2B. Bold times mark the four
rejections. Headerless file offsets for bank $00 are the low 15
bits. For bank $08 add $40000 and for bank $06 add $30000.

| Display | Action/step | Early X | Early Y | VX | VY | Slope | Contact | Final X | Final Y | Early | Late |
| --- | --- | ---: | ---: | ---: | ---: | --- | --- | ---: | ---: | ---: | ---: |
{visits}

## Why the flat projection is 260 clocks longer

On 616 the first call ends at Y681 plus 136 subpixels, still in
free fall. The late pass snaps to Y678 with fraction 136 and
sets bit 2 of +$2B. The player enters the next call with VY −640.

1. `08:9428 PHP / PHD` saves status and D. `SEP #$30 / PEA
   $09D8 / PLD` selects A8, I8 and the unaligned player page.
   DBR is $06. `08:9430 JSL $08D71C` computes the directional
   surface class. `STA $65` saves it. `LDA $2B / ORA $2C / STA
   $5E` combines tile and actor contacts.
2. `08:98DC LDA $5E / BIT #$04` sees support. `JSR $BA31`
   clears the dash latch and floor reach and selects landing
   action $0A. `08:9989` sets +$4E to 4. After the landing
   request, `DEC $4E` leaves 3. Right is held, so $99C2 calls
   $B9BF and $99C5 immediately jumps to $97B1. The new walk
   action runs **within 617**. `08:97C1 JSR $BE74` has restored
   VX 376 and VY zero before the second classification.
3. `08:9803 JSR $B96A` stores the requested direction at +$69.
   `08:980F JSR $BE9B` calls $D71C again. This time it uses the
   newly loaded VX. `ASL / TAX / REP #$20 / LDA $AF11,X` reads
   a word. `BIT $68` takes V from bit 6 of +$69. V set keeps
   the positive speed. Otherwise the routine negates the word.
   `STA $1A / SEP #$20 / RTS` returns to $9812. The entry class
   at +$65 is copied to +$66 by $9497.

The [player state disassembly](../native-code/x2/x2-player-states.md)
decodes the tables and both sign tests. For the positive VX on
this route, material 02 takes the first `CPX #$03 / BPL` exit at
$D703. The raw class zero passes through `06:B08F` to class 1.
Material $3B reaches class 4 after all four thresholds. Both read
376 from different entries of `06:AF11`. The start of the walk
lookup shifts from clock 20,574 to 20,704. Its own cost then
rises from 770 to 900.

| Injected +2E | Class +65 and +66 | VX | $BE9B through RTS | First call on 617 | Difference |
| --- | ---: | ---: | ---: | ---: | ---: |
{table}

On 616 and 621 only the entry classifier runs. The same material
change costs 130. The 84 synthetic calls also test a stationary
player and opposite signs. On material 02 with positive previous
velocity, turning left in the isolated helper gives −376.
Entering with negative velocity and continuing left gives −456.
A zero VX takes the facing bit of +$11 for classification. Keep
the requested sign at +$69 separate.

## Dash and wall requests

* On 621 the dash starts at speed 885, timer 31. The late
  [floor resolver](../native-code/x2/x2-terrain-slopes.md) keeps
  the fractional Y byte through the ascent. The ground switches
  to $3B on 632.
* On 633 `08:BC79 INC $57 / LDA $57 / CMP #$50` reaches 80.
  `STA $5B / STA $5A` writes 2 and $58 advances to 6. The
  `08:9602 JSR $BBD1` interval costs 6,758. The other calls
  cost 1,140 (42), 6,642 (20) or 6,640 (20).
* Dust requests occupy slots 2, 4, 5, 6, 7 and 3 on 623, 627,
  631, 635, 639 and 643. Slot 3 was used by a spark on 624.
  Its integer position at allocation can still be stale. These
  checks compare the slot choices. They do not assign that old
  position to the displayed spark.
* On 644 `08:9CC3 JSL $08D5B5` checks clearance. `JSR $C3BF`
  restores descriptor $A153. `08:BA1B` loads air speed $0375.
  The first call leaves the position unchanged at VX 0 and
  VY 1,363. Movement on 645 adds 885 to X and subtracts 1,299
  from Y.
* The wall contact on 660 corrects X988 to 985 while retaining
  fraction 177. Action $10 starts on 663. On 664 the kick
  request places ID $10 in slot 2 at (999,631), +$11 = $64.

## The 686 gate

A separate call to the [heart handler](p01-neons-life.md) from
the item entry reproduces six writes to the player. `01:E4A3`
sets +$0E to 1. `08:DC7B..DC90` writes 8, 2, 1, $98 and $0B at
+$6A, +$A6, +$6E, +$A3 and +$A5 respectively. Four bytes change.
The heart's $1F2B latch takes both branches at $CF18 and $CF24.
The interval **$CF10 → $CF2F costs 188**, split into 102 before
$CF1E and 86 after.

Clearing the latch in a copy reaches $CF26 in 24,060 clocks.
This includes a 23,884-clock terrain call also accepted by the
late helper. The only player differences in that copy are +$29
and +$2A. The two paths end at different addresses. Never add
this hypothetical terrain call to the recorded display.

## Reproduction

The full replay checks the same 498 low-WRAM samples, 18,368
callbacks and 1,247 additional beam stamps as the item report.
It rechecks the complete 192-byte player at the two boundaries
on each visit and compares the early checkpoints. The receipt
includes hashes over the 83 small pools after the early calls.
This is CPU evidence for X2 USA. The placement and timing of
rendered pixels and host audio are outside the test.

`visits` gives display, early CPU, early managed, late CPU and
charge clocks, action, substate, early X/Y and VX/VY, early
+$2B/2D/2E/2F, final X/Y and +$2B/2D/2E, dash timer, dust count,
charge count, phase, level, timer and index. `slopes` records
material, early clocks, $D71C call count, $BE9B/$BEA3/$9812
offsets when present, VX, raw X and +$65/66. `controls` gives
material, entering VX, right flag, table byte index, new VX
and lookup clocks.

```sh
cd tools/parity
python -B native_x2_neons_climb.py --verify
python -B -m unittest test_x2_neons_climb
python -B native_x2_neons_climb.py --verify --rom
python -B native_x2_neons_climb.py --verify --private "$PAIRED" \\
  --reference-dir "$LOW_SERIES" --tasks "$TASK_SERIES" --build "$TRUSTED_GAMEPLAY_BUILD"
```

Use the approved `XSHARP_TEST_ROM_X2`, private recording directories
and a trusted Release build with portable symbols. The check verifies
{len(SOURCES)} source documents. Use `--write` with all private arguments for
regeneration. Keep media, state and raw traces private.
"""


def read():
    return json.loads(DEST.with_suffix(".json").read_text(encoding="utf-8"))


def main():
    cli = argparse.ArgumentParser(description=__doc__)
    action = cli.add_mutually_exclusive_group(required=True)
    action.add_argument("--verify",action="store_true")
    action.add_argument("--write",action="store_true")
    cli.add_argument("--rom",action="store_true",help="Repeat the independent CPU cases")
    cli.add_argument("--private",type=Path,help="Paired Moth controls parent directory")
    cli.add_argument("--reference-dir",type=Path,help="Independent low WRAM series parent directory")
    cli.add_argument("--tasks",type=Path,help="Independent stage task capture parent")
    cli.add_argument("--build",type=Path,help="Trusted managed build with symbols")
    args = cli.parse_args()
    paths = args.private,args.reference_dir,args.tasks,args.build
    if (args.write or any(paths)) and not all(paths):
        cli.error("Use --private, --reference-dir, --tasks and --build together for full replay or --write")
    if args.private:
        data = study(asm.load_game("X2"),*(p.resolve(strict=True) for p in paths))
    else:
        data = read()
        if args.rom:
            require(controls(asm.load_game("X2"))==data["controls"], "Changed CPU controls")
    body = render(data)
    for ext,text in ((".md",body),(".json",json.dumps(data,sort_keys=True,indent=2)+"\n")):
        path = DEST.with_suffix(ext)
        if args.write:
            path.write_text(text,encoding="utf-8")
        else:
            require(path.read_text(encoding="utf-8")==text, "Stale "+path.name)
    print(f"X2 Neons upper route 604–686 verified. CPU {bool(args.rom or args.private)}, full replay {bool(args.private)}.")


if __name__ == "__main__":
    main()

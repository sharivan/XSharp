"""P01. Native continuation for the Neons air dash exit."""
import argparse
import csv
from base64 import b64encode
from dataclasses import replace
from hashlib import sha256
import json
from pathlib import Path
from struct import pack

from linux_movie_audit import playback_checks
from managed_clock_control import run_control
from managed_field_symbols import documents
import native_x2_neons_impact as impact
from native_x2_neons_impact import asm, dash, route, compare, digest, word, require
from native_x2_neons_reploid import material, foreground
from test_x2_slidame_contact import fork


REVISION="78be450ea58391343df487a277d8339b13e9d38e"
DEST=dash.DEST.parent/"p01-neons-exit"
FIRST,LAST=492,530
POINTS=(0xCE75,0xCEA8,0xCF26,0xCF2F,0xCF49,0xDC50,0xD25A,0x812B)
EXTRA=frozenset((0xCF26,0xCF2F,0xDC50))
STOPS=(0xCE75,0xCEA4,0xCEA8,0xCEBD,0xCECA,0xCED7,0xCEE4,0xCEF1,0xCF10,0xCF26,
       0xCF29,0xCF2C,0xCF2F,0xCF3C,0xCF49,0xDC50,0xD25A)
P=0x9D8


class ExitWindow(route.Workers):
    def append(self,pc):
        p=self.p
        if FIRST<=p.display<=LAST:
            if pc in EXTRA:
                self.visits.append(route.game.ready.state(p,pc,self.elapsed))
            if p.display>=524:
                if pc in STOPS or pc in (0x08947B,0x08947E):
                    p.boundaries.setdefault(p.display,[]).append((pc,self.elapsed))
                if 0xF000<=pc<=0xFFFF and 0xD18<=p.d<0x1D18:
                    if p.byte(pc)==0x22:
                        p.handlers[p.display,p.d,pc]=[self.elapsed,p.byte(p.d+10)]
                    if (p.display,p.d,pc-4) in p.handlers:
                        h=p.handlers[p.display,p.d,pc-4]
                        h.append(self.elapsed-h[0]+42)
        super().append(pc)


def native(image,base,root):
    movie=base/"MN"/"normal"/"recording.bk2"
    require(route.full.live.digest(movie).upper()==route.full.live.reference("MN")["movie_sha256"].upper(),
            "Wrong private recording")
    p,phase,pc,offset,pads=route.start(image,movie,"MN")
    p.boundaries={}
    p.handlers={}
    p.trace=ExitWindow(p,None)
    rows=list(route.game.advance(p,phase,pc,offset,pads[:LAST-route.FIRST+1]))
    filtered=[replace(r,schedule=tuple(e for e in r.schedule if e[0]not in EXTRA)) for r in rows]
    observations=compare(base,root,filtered)
    return p,rows,observations


def state(b):
    a=b[P:P+192]
    slots=sum(bool(b[0x1818+32*i])<<i for i in range(40))
    packed=a[2:7]+bytes(1)+a[7:10]+bytes(1)+a[26:30]+a[0x5C:0x5E]+a[32:34]+a[17:18]+a[20:22]
    packed+=bytes(a[k]for k in (19,15,23,0xA4,0x50,0x57,0x58,0x35,0x8F,0xA5,0x7D,0x7E,0x52,0x55))
    packed+=b"".join(b[k:k+2]for k in (0x1E5D,0x1E60,0x1E9D,0x1EA0,0x9D6))
    return packed+pack("<BQ",b[0x9CC],slots)


def digests(rows):
    result={}
    clocks=sha256()
    states=sha256()
    for r in rows:
        t=r.phase.display
        if t<FIRST:continue
        measured=[(pc,stamp)for pc,stamp,*_ in r.schedule if pc in POINTS]
        require(tuple(pc for pc,_ in measured)==POINTS, f"Wrong order on {t}")
        clocks.update(pack("<8Q",*(stamp for _,stamp in measured)))
        snapshot=state(r.low)
        require(len(snapshot)==54,"Wrong state record")
        states.update(snapshot)
        if t>=524:
            result[str(t)]=[clocks.hexdigest(),states.hexdigest()]
    return result


def observed(tasks,root,rows):
    name=Path(route.full.live.MOVIES["MN"][1]).stem
    run=tasks/name
    playback_checks(run,"normal","X2")
    memory=(run/"scene-memory.bin").read_bytes()
    prior=(root/name/"scene-memory.bin").read_bytes()
    require(len(memory)==918*8192 and memory==prior,"Different full memory sequence")
    require(route.full.live.digest(run/"recording.bk2").upper()==route.full.live.reference("MN")["movie_sha256"].upper(),
            "Unexpected task movie")
    events=[]
    with (run/"tasks.csv").open(encoding="ascii",newline="")as f:
        records=csv.reader(f)
        header=next(records)
        require(header[:5]==["display","pc","tick","v","h"],"Task header")
        ticks=0
        nmis=[]
        for count,record in enumerate(records,1):
            require(len(record)==len(header),"Incomplete callback")
            t,pc,stamp,v,h=map(int,record[:5])
            require(1<=t<=917 and stamp>ticks and stamp%2==0,"Task order")
            if pc==0x7e2000:nmis.append(t)
            if FIRST<=t<=LAST and pc in POINTS:
                events.append((t,pc,stamp,v,h))
            ticks=stamp
    require(nmis==list(range(1,918)),"Missing vector")
    projected=[(r.phase,pc,stamp)for r in rows if r.phase.display>=FIRST for pc,stamp,*_ in r.schedule if pc in POINTS]
    for (phase,pc,stamp),(t,site,clock,v,h) in zip(projected,events,strict=True):
        require((phase.display,pc,stamp)==(t,site,clock) and phase.matches(dict(frame=t,cycles=clock,v=v,h=h)),
                f"New callback mismatch {t}/{pc:04X}")
    return [len(events),count,sha256(memory).hexdigest()]


def snapshot(p):
    return [*dash.player(p),p.word(P+0x5c),p.byte(P+0x55),p.word(P+20),p.byte(P+19),p.byte(P+15),p.byte(P+23)]


def split(tr):
    return [tr.start[pc]for pc in (0x8947B,0x8960B,0x8947E)]


def moves(image,low):
    result={}
    for t in range(524,531):
        start=dash.initialize(image,low[t-1])
        def run(key,held=0x4180,*,timer=None,release=False):
            p=fork(start)
            if timer is not None:p.put(P+0x52,timer)
            if release:p.put(P+0x7e,p.byte(P+0x7e)&~64)
            clocks=dash.dispatch(p,held)
            tr=p.trace
            data=[clocks,*split(tr),*snapshot(p)]
            result[key]=data
        run(str(t))
        if t==525:
            run('525_timer1',timer=1)
            run('525_timer15',timer=15)
            run('525_release',0x4100)
            run('525_left',0x4280)
            run('525_none',0x4080)
            run('525_tap',0x4100,release=True)
        elif t==526:
            run('526_release',0x4100)
            run('526_left',0x4280)
            run('526_none',0x4080)
            run('526_free',0x4000)
    return result


def controls(image):
    output=[]
    for right in (True,False):
        base=dash.synthetic(image,right=right,parts=2)
        held=0x4180 if right else 0x4280
        for case,pad,manual,timer in (("last",held,True,0),("one",held,True,1),("release",held^128,True,0),
                ("reverse",held^0x300,True,0),("tap",held^128,False,0),("neutral",0x4080,True,0)):
            p=fork(base)
            p.put(P+0x52,timer)
            if not manual:p.put(P+0x7e,p.byte(P+0x7e)&~64)
            x=snapshot(p)[2]
            y=snapshot(p)[3]
            rows=[]
            for i in range(9 if case=="neutral" else 2 if case=="last" else 1):
                cost=dash.dispatch(p,pad)
                a=snapshot(p)
                rows.append([cost,a[0],a[1],a[2]-x,a[3]-y,a[4],a[5],a[7],a[12],a[11]])
            output.append([case,right,rows])
    return output


SOURCES=dash.SOURCES+tuple("XSharp.Gameplay.X2/"+n+".cs" for n in ("X2LatePlayerWorkPlanner",
    "X2NormalStageTasks.Effects","X2SmallObjectWorkPlanner","NativeWallSlideDust","X2ActorAnimationWork",
    "X2ReploidWork","X2ReploidWork.Entrance","X2MainActorWorkPlanner","X2ContactBox","X2PlayerAnimationClock"))
PROGRAM=dash.PROGRAM.split('while(Console.ReadLine()')[0]+r'''
var bank=Convert.FromBase64String(Console.ReadLine());
var tile=Convert.FromBase64String(Console.ReadLine());
byte Material(ushort x,ushort y)
{
    int c=(x-736)>>4,r=(y-736)>>4;
    if((uint)c>=10 || (uint)r>=8)throw new InvalidDataException($"Tile {x} {y}");
    return tile[10*r+c];
}
while(Console.ReadLine()is string line)
{
    string[] fields=line.Split(' ');
    int t=int.Parse(fields[0]);
    byte[] bytes=Convert.FromBase64String(fields[1]);
    var loader=X2NormalGameplayClock.FromInitialState(new(),new(),new(),bytes,[0x40,0x80,0x20,8,4,1]);
    var player=loader.Player;
    var input=new X2PlayerDispatchInput(ushort.Parse(fields[2]),ushort.Parse(fields[3]),
        byte.Parse(fields[4]),ulong.Parse(fields[5]),WeaponSlots:ushort.Parse(fields[6]));
    var post=Convert.FromBase64String(fields[7]);
    ushort U(int q)=>BitConverter.ToUInt16(bytes,q);
    ushort V(int q)=>BitConverter.ToUInt16(post,q);
    object Call(X2PlayerDispatchState origin)
    {
        int visits=0;
        try
        {
            var m=X2PlayerDispatchWorkPlanner.MeasureNormal(origin,input,(x,y)=>{visits++;return Material(x,y);});
            var z=m.Player;
            int[] state=[z.Mode,z.Substate,z.Motion.XRaw,z.Motion.YRaw,z.Motion.VelocityX,z.Motion.VelocityY,
                         z.Descriptor20,z.Timers.DashTime,z.Arm.Active7E,z.Shot.Active35,z.Arm.Charged7D,z.FallFlags87,
                         z.Timers.StepTime,z.Motion.AirSpeed,z.DashBoost55,z.Animation.ScriptAddress,
                         z.Animation.Remaining,z.Animation.Flags,z.Animation.FrameFlags];
            return new {visits,m.IntrinsicMasterCycles,state};
        }
        catch(NotSupportedException e){return new {visits,e.Message};}
    }
    var live=Call(player);
    object timer=t==525?Call(player with {Timers=player.Timers with {DashTime=1}}):null;
    var late=X2LatePlayerWorkPlanner.Measure(U(0x9dd),U(0x9e0),V(5),V(8),unchecked((short)V(28)),
        post[17],post[47],post[100],V(32),Material);
    int spark=0;
    if(bytes[0x1858]!=0 && bytes[0x1862]==11)
    {
        int e=0x1858;
        var pose=new X2WallDustOriginalState(bytes[e+19],bytes[e+15],bytes[e+23],U(e+20));
        spark=X2MainActorWorkPlanner.LongHandler(X2SmallObjectWorkPlanner.DashSpark(pose,U(e+5)-int.Parse(fields[8]),
            U(e+8)-int.Parse(fields[9]),post[2]==0x54));
    }
    int k=0xd98;
    var prepared=X2ReploidWork.PrepareHop(bytes[k+3],U(k+5),U(k+8),(bytes[k+17]&64)!=0,
        (bytes[k+14]&1)!=0,U(0x1e5d),U(0x1e60),new(bytes[k+19],bytes[k+15],bytes[k+23],U(k+20)),
        bank,player,[],out byte next,out bool right);
    var survivor=new int[]{prepared.HandlerMasterCycles,next,prepared.Animation.Remaining,prepared.Animation.Flags};
    int[] newcomer=null;
    if(t==528)
        newcomer=[X2ReploidWork.Initialize(bank).HandlerMasterCycles,0];
    if(t==529)
    {
        ulong active=input.SmallSlots;
        int b=0xd58;
        var nextBody=X2ReploidWork.RequestSupport(U(b+5),U(b+8),U(0x1e5d),U(0x1e60),
            new(bytes[b+19],bytes[b+15],bytes[b+23],U(b+20)),bank,ref active,out var child);
        newcomer=[nextBody.HandlerMasterCycles,0x1818+32*child.Value.Slot];
    }
    Console.WriteLine(JsonSerializer.Serialize(new {t,live,timer,late,spark,survivor,newcomer}));
}
'''


def managed(image,build,low):
    q=foreground(image,1)
    table=bytes(material(q,736+16*c,736+16*r)for r in range(8)for c in range(10))
    raw=[*documents(build,SOURCES,revision=REVISION),b64encode(asm.read(image,0x2f8000,32768)).decode(),
         b64encode(table).decode()]
    for t in range(524,LAST+1):
        b=low[t-1]
        m=low[t]
        occupied=sum(bool(b[0x1818+32*i])<<i for i in range(40))
        weapons=sum(bool(b[0x10d8+64*i])<<i for i in range(9))
        raw.append(" ".join(map(str,(t,b64encode(b).decode(),word(m,P+54),word(m,P+58),m[0x9CC],
            occupied,weapons,b64encode(m[P:P+192]).decode(),word(m,0x1e5d),word(m,0x1e60)))))
    return [json.loads(v)for v in run_control(build,PROGRAM,raw,x2_gameplay=True)]


def second_shot(build,low,admitted):
    raw=[*documents(build,impact.SOURCES,revision=REVISION)]
    for t in range(483,LAST+1):
        m=low[t-1]
        raw.append(f'{t} {word(m,0x1E5D)} {word(m,0x1E60)} {int(t in admitted)}')
    records=[json.loads(v)for v in run_control(build,impact.PROGRAM,raw,x2_gameplay=True)]
    for r,t in zip(records,range(483,LAST+1),strict=True):
        require(r["t"]==t,"Wrong weapon control")
        for i,k in enumerate(("Core","A","B")):
            require(r[k]==impact.slot(low[t],0x10D8+64*i),"Weapon state mismatch")
    return records[-1]["contact"]


def summarize(image,rows,observations,observed_tasks,boundaries,handlers,managed_rows,contact):
    low={r.phase.display:r.low for r in rows}
    controls_by_key=moves(image,low)
    detail={}
    for field,record,t in zip(rows[-7:],managed_rows,range(524,LAST+1),strict=True):
        require(t==field.phase.display==record["t"],"Import order")
        timeline=dict(boundaries[t])
        native=[timeline[b]-timeline[a]for a,b in zip(STOPS,STOPS[1:])]
        body=controls_by_key[str(t)]
        require(body[0]==native[1] and body[1:4:2]==[timeline[a]-timeline[0xCEA4]for a in
                (0x08947B,0x08947E)],"Independent player stamps")
        require(min(native)>0,"Unordered segment")
        stamps=[stamp for pc,stamp,*_ in field.schedule if pc in POINTS]
        actors={f"{k:04X}":[pc,*a[1:]] for (display,k,pc),a in handlers.items()if display==t}
        require(len(actors)==sum(display==t for display,k,pc in handlers) and all(len(a)==3 for a in actors.values()),
                "Actor dispatch ambiguity")
        live=record["live"]
        if t in (525,526):
            require(live==dict(visits=0,Message=dash.GUIDE[t-524]),"Changed player guard")
        else:
            require(live==dict(visits=1,IntrinsicMasterCycles=native[1],state=body[4:]),f"Early player {t}")
        if t==525:
            alt=controls_by_key["525_timer1"]
            require(record["timer"]==dict(visits=1,IntrinsicMasterCycles=alt[0],state=alt[4:]),"Timer isolation")
        m=low[t]
        require(record["late"]==dict(IntrinsicMasterCycles=native[8]-176,X=word(m,P+5),Y=word(m,P+8),
                Contacts2B=m[P+43]),f"Late player {t}")
        require((record["spark"]==actors["1858"][-1]if t<526 else not record["spark"]),"Spark")
        k=0x0D98
        require(not low[t-1][k+14] and record["survivor"]==[actors["0D98"][-1],m[k+3],m[k+19],m[k+15]],
                f"Surviving body {t}")
        if t in (528,529):
            require(record["newcomer"]==[actors["0D58"][-1]-166*(t==529),word(m,0xD58+54)],"Incoming body")
        detail[str(t)]=dict(clocks=stamps,work=native,actors=actors,late=record["late"]["IntrinsicMasterCycles"],
                    mask=sum((m[0x1818+i*32]!=0)<<i for i in range(40)),camera=[word(m,0x1e5d),word(m,0x1e60)])
    return dict(revision=REVISION,rom=asm.REVISIONS["X2"],paired=observations,tasks=observed_tasks,
                dispatch=digests(rows),visits=detail,managed=digest(managed_rows),contact=contact,
                moves=controls_by_key,controls=controls(image))


def study(image,base,root,tasks,build):
    p,rows,observations=native(image,base,root)
    measured=observed(tasks,root,rows)
    low={r.phase.display:r.low for r in rows}
    admitted={r.phase.display for r in rows if any(s[0]==0xCE75 for s in r.schedule)}
    return summarize(image,rows,observations,measured,p.boundaries,p.handlers,managed(image,build,low),
                     second_shot(build,low,admitted))


def check(data):
    require(data["rom"]==asm.REVISIONS["X2"] and data["revision"]==REVISION,"Wrong revision")
    require(data["paired"]==[342,10991,31396] and data["tasks"][:2]==[312,22813],"Missing observations")
    require(data["dispatch"]["524"]==[
        "166b7f7756c797cfef395d5b29a8fd363ed39b487c71d67ab54910df2d0bbe0a",
        "b71588c2e092f6a5cef35fb28cd9ef96b2feb63f4548db434f77ecdc91c98554"],"Historical anchor")
    for t in range(524,LAST+1):
        r=data["visits"][str(t)]
        clocks=r["clocks"]
        require(len(clocks)==8 and all(x<y for x,y in zip(clocks,clocks[1:])),"Timestamp sequence")
        require(r["mask"]==(3 if 525<=t<=528 else 7),"Small-slot mask")
        require(r["work"][1]==data["moves"][str(t)][0] and r["work"][8]==176+r["late"],"Player timing")
    require(digest(data)=="b33e494c78d2354dc770a5f2b8cd8cde4fd0ba54d9ce16929f4e358821a64346","Changed receipt")


def render(data):
    check(data)
    root="https://github.com/sharivan/XSharp/blob/"+REVISION+"/"
    game=root+"XSharp.Gameplay.X2/"
    marks="\n".join(f"| {t} | `{a}` | `{b}` |"for t,(a,b)in sorted(data["dispatch"].items()))
    visits=[]
    for t,r in sorted(data["visits"].items()):
        c=r["work"]
        visits.append(f"| {t} | {c[1]:,} | {c[2]:,} | {sum(c[3:8]):,} | {c[8]:,} | {sum(c[9:12]):,} | "
                      f"{sum(c[12:14]):,} | {c[15]:,} | {r['mask']:02X} |")
    table="\n".join(visits)
    return f"""# P01 · X2 USA · Neons, the final dash step and first recovery

**Move first on display 525, then enter `56/00` without ticking the
pose.** The timer changes from $00 to $FF. Retaining a normal dash
visit in its place produces the same X, but advances the animation
and adds **280 master clocks**. Steering on 526 enters `08/00`
without moving. Horizontal speed returns to +885 on 527.

[Visit data](p01-neons-exit.json) ·
[Generator](../../../tools/parity/native_x2_neons_exit.py) ·
[Tests](../../../tools/parity/test_x2_neons_exit.py)

## Handoff for the stage test

The [integrated test]({root}XSharp.Tests/X2AirborneSearchTests.Approach.cs)
at `{REVISION[:9]}` stops at 524. Each subsequent display through
530 has one ordinary admission. The [native prefix](p01-neons-air-dash.md)
continues through 529. This report adds the complete task boundaries
through 530 and isolates recovery against the newer build.

| Display | Player | Weapons | Other scans before late player | Late player with wrapper | Camera and tracking | Scans after tracking | Event scan to HUD | Final small mask |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{table}

These columns are intrinsic CPU master clocks. Also charge 596 from
`CE75` to `CEA4` and 2,364 from `CF49` to `DC50` each time. The
late-player column includes 176 around `CF1A JSL $08C314`.
The [late planner]({game}X2LatePlayerWorkPlanner.cs) matches all
seven handler costs, X/Y and contact bytes with stage collision
data. It charges 23,960 on 525 and 13,674 on the stationary 526.
The event scan expands to 4,402 on 527. $0D58 is occupied at the
end of 527. Its first body call occurs on 528.

The following SHA-256 values use the [existing packing order]({root}tools/parity/test_x2_stage_task_clock.py).
Each line covers **492 through the named display inclusive**.
For 525 set continuation to 34. For 530 use 39. Compare eight
little-endian 64-bit pre-instruction stamps per admission, in order
`CE75 CEA8 CF26 CF2F CF49 DC50 D25A 812B`, all bank $00.
The independent state stream uses 54 bytes per admission. Both
prefixes through 524 reproduce the published values. The later
digests are native targets for the implementation.

| Through | Clock digest | State digest |
| ---: | --- | --- |
{marks}

## Exit and recovery in the ROM

At `$00:CEA4` (file `004EA4`) the long player call enters
`$08:9428` (file `041428`). The following body runs with D $09D8,
DBR $06 and byte accumulator and indices except where marked.
Offsets refer to player memory. Speeds use 1/256 pixel. Positive
native VY points upward.

| SNES | File | Decoded control and effect |
| --- | --- | --- |
| `08:9D68` | `041D68` | `JSR $C2ED / BNE $9D70`. Taken while the dash continues. Otherwise `JMP $BA79`. |
| `08:C2ED` | `0442ED` | `BIT $7E / BVS $C2FC` selects the physical check. `BIT $69` tests facing. Reject the opposite direction in +$37, then test $80 in +$36. With bit 6 of +$7E clear, test the matching direction instead. |
| `08:9D70` | `041D70` | `JSR $C610` calls `$00:D9E3`. Advance X even with timer zero. `DEC $52 / BMI $9D6D` exits on the new negative byte, bypassing `BIT $0F`, the spark branch and pose advance. |
| `08:BA79` | `043A79` | `BIT #$04` on +$5E is clear. `LDA #$56 / JMP $C664` stores mode 56 and zeroes +$03. Preserve the current motion and descriptor. |
| `08:9DD2` | `041DD2` | `LDX $03 / BNE $9DF7` falls through on first entry. Increment substate. `REP #$20` sets descriptor +$20 to $A153 and clears both velocity words. `SEP #$20` restores A8. Set gravity $0040 and +$4E to eight, then initialize selector $17 plus +$6F. |
| `08:9E06` | `041E06` | `DEC $4E / BNE $9E13`. A held direction passes `LDA $37 / BIT #$03`, clears +$4F and sets bit 2 of +$87 before `JMP $BA25` enters mode 08. With neither direction, `JSR $C61A` applies gravity until expiry. |

### Timing controls

* The [dispatch planner]({game}X2PlayerDispatchWorkPlanner.cs)
  rejects timer zero on 525 and mode 56 on 526 before any tile
  lookup. Fresh native-state imports on 524 and 527–530 match
  all 19 fields and early clocks. The 525 timer-one control also
  matches, at 11,244 clocks. The real 525 costs 10,964.
* On 525 the CPU reaches $9D70 at +8,364 clocks and $9D73 at
  +8,888 from $CEA4. X becomes 203,985 while Y remains 201,882.
  Script $A61D retains countdown two. Releasing Dash exits at
  10,368 or pressing Left at 10,460, with X still 203,100 and timer
  zero. Holding Dash without direction keeps the last step.
  Clearing bit 6 and retaining only Right plus Fire takes 10,896.
* The first recovery costs 15,980 with Right and 16,096 with a
  new Left press. Both leave timer seven and velocity zero.
  The no-direction case costs 17,380 and lands in `56/01` with
  raw Y 201,946 and VY −64. Independent left and right controls
  show seven such gravity steps, then a stationary exit on visit
  eight. The normal dash recovery at $9D85 has a different path.
  The CPU keeps air speed +885 in +$5C and boost $10 in +$55.
* The [small effect]({game}X2SmallObjectWorkPlanner.cs) at $1858
  retires on 525 for 424 plus 104 dispatch clocks. $0D58 claims
  that slot on 529. A fresh `RequestSupport` predicts 5,036.
  The body starts at X928 in the [neutral field window](p01-burner-reploid.md)
  and consumes **5,202**. Its new support still runs that display.
  The invisible $0D98 survivor matches `PrepareHop` through 530.
* On 530 the [contact helper]({game}X2ContactBox.cs) now reaches
  the same impact exception with and without forcing submission.
  The [earlier result](p01-neons-invisible-satellite.md) at
  `654638a98` predates that change. Contact is still (934,814).
  The CPU spends 18,278 clocks in $0D58 and 1,886 in its support.
  The low-level projectile check explicitly supplies the hit.
  Automatic contact handling and complete managed stage timing
  beyond 524 remain open.

## Reproduction and scope

A fresh private [task observation]({root}tools/parity/x2_stage_task_clock.py)
used muted BizHawk 2.11, BSNESv115+ with CX4 and a separate Xvfb
display. The log reported one Waterbox memory-block hash warning
and two X11 BadMatch warnings. All 918 low-WRAM samples of 8 KiB
match the previous series. All **312** selected stamps and beam
coordinates from the new 22,813 callbacks agree with the native
replay. The existing paired runs provide 31,396 callbacks in total.
Through 530 the shared comparison covers 10,991 callbacks, DMA
requests and 342 low-memory samples. This verifies CPU timing and
selected state in X2 USA. These checks do not measure pixels or audio.

The JSON `work` intervals run between successive bank $00 addresses
`CE75 CEA4 CEA8 CEBD CECA CED7 CEE4 CEF1 CF10 CF26 CF29 CF2C CF2F
CF3C CF49 DC50 D25A`. Actor entries give dispatch PC, ID and clocks
including the trampoline. `moves` begins with total and offsets at
`08:947B`, `08:960B` and `08:947E`, followed by mode, substate, raw
X/Y, VX/VY, descriptor, dash timer, +$7E, +$35, +$7D, +$87, +$4E,
air speed, boost, pose pointer, countdown, flags and frame flags.
Synthetic controls use separate clear terrain and two occupied parts.

```sh
cd tools/parity
python -B native_x2_neons_exit.py --verify
python -B -m unittest test_x2_neons_exit
python -B native_x2_neons_exit.py --verify --rom
python -B native_x2_neons_exit.py --verify --private "$PAIRED" \\
  --reference-dir "$LOW_SERIES" --tasks "$TASK_SERIES" --build "$TRUSTED_BUILD"
```

Supply `XSHARP_TEST_ROM_X2` for CPU checks. Use the paired Moth
captures, low memory and task observer parent directories and
a trusted Release build with gameplay and shared portable symbols.
Regenerate with `--write` and all private arguments. Keep the
recording, ROM, raw event and memory files outside the repository.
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
    print(f"X2 Neons air dash exit 524–530 verified. CPU {bool(args.rom or args.private)}, full replay {bool(args.private)}.")


if __name__ == "__main__":
    main()

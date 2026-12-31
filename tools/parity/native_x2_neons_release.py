"""P01. Impact, fall and simultaneous retirement of the surviving Reploids."""
import argparse
from base64 import b64encode
import csv
from dataclasses import replace
from hashlib import sha256
import json
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import documents, source_bytes
from native_x2_burner_guard import D, S, SITES, ENDS, MARKS, preload, Trace
from native_x2_burner_reploid import motion, pose, SOURCES, RCONTROL, material, foreground, raw_pos
import native_x2_neons_exit as ex
from native_x2_neons_reploid import marker, project
from native_x2_neons_exit import REVISION, asm, dash, route, compare, digest, word, require, fork


DEST=dash.DEST.parent/"p01-neons-release"
M,N=D+64,D+128
A,B=0x1118,0x1158
START,END=528,574
EDGES=frozenset(MARKS)|frozenset((0x01C2F6,0x01C319,0x01BE9A,0x01C2A5,0x01C2A9,0x01BF7E,0x01BF8C,
    0x01BF96,0x01BFAE,0x01C270,0x01C294,0x01C2AC,0x00D813,0x00D822,0x00D831,0x00D879,0x00D87E,0x00DB5C))


def records(p,k):
    return b"".join(bytes(p.byte(a+i)for i in range(64)) for a in (k,A,B,0x1858))


class Capture(route.Workers):
    def append(self,pc):
        p=self.p
        t=p.display
        if ex.FIRST<=t<=p.last and pc in ex.EXTRA:
            self.visits.append(route.game.ready.state(p,pc,self.elapsed))
        if START<=t<=p.last and p.d in (D,M,N,S):
            key=t,p.d
            if pc in SITES and p.byte(p.d+10)==SITES[pc]:
                require(key not in p.visits and p.m==p.ix==8 and p.db==6,"Unexpected actor dispatch")
                p.visits[key]=dict(site=pc,reg=(p.a,p.x,p.y,p.db,p.p,p.s),low=bytes(p.byte(i)for i in range(8192)),
                                   start=self.elapsed,marks=[])
            if key in p.visits and (pc in EDGES or pc in ENDS):
                v=p.visits[key]
                v["marks"].append([pc,self.elapsed-v["start"]])
                if pc in ENDS:
                    require(pc==v["site"]+4,"Wrong trampoline")
                    v["clocks"]=self.elapsed-v["start"]+42
                    v["after"]=records(p,p.d)
        super().append(pc)


def follow(image,base,last=END):
    movie=base/"MN"/"normal"/"recording.bk2"
    require(route.full.live.digest(movie).upper()==route.full.live.reference("MN")["movie_sha256"].upper(),
            "Wrong private recording")
    p,phase,pc,offset,pads=route.start(image,movie,"MN")
    p.last=last
    p.visits={}
    p.trace=Capture(p,None)
    original=p._write
    writes=[]
    def observe(address,value,bits):
        original(address,value,bits)
        if 376<=p.display<=528 and M-1<=address&65535<M+64:
            start=p._address(address)-0x7E0000-M
            if any(start<=i<start+bits//8 for i in (0,1,7,8,9,12,13,28,29)):
                writes.append([p.display,p.trace[-1],start,bits,value&((1<<bits)-1),p.byte(M+7)])
    p._write=observe
    rows=list(route.game.advance(p,phase,pc,offset,pads[:last-route.FIRST+1]))
    p._write=original
    return p.visits,rows,writes


def verify(root,base,tasks,rows):
    filtered=[replace(r,schedule=tuple(e for e in r.schedule if e[0]not in ex.EXTRA))for r in rows]
    proof=compare(base,root,filtered)
    name=Path(route.full.live.MOVIES["MN"][1]).stem
    ex.observed(tasks,root,[r for r in rows if r.phase.display<=ex.LAST])
    observed=[]
    with (tasks/name/"tasks.csv").open(encoding="ascii",newline="")as f:
        for row in csv.DictReader(f):
            t,site,stamp,v,h=(int(row[a])for a in ("display","pc","tick","v","h"))
            if ex.LAST<t<=rows[-1].phase.display and site in ex.POINTS:
                observed.append((t,site,stamp,v,h))
    projected=[(r.phase,pc,clock) for r in rows if r.phase.display>ex.LAST
               for pc,clock,*_ in r.schedule if pc in ex.POINTS]
    for (phase,pc,clock),(t,site,stamp,v,h) in zip(projected,observed,strict=True):
        require((phase.display,pc,clock)==(t,site,stamp) and phase.matches(dict(frame=t,cycles=stamp,v=v,h=h)),
                f"Different task {t}/{site:04X}")
    return [*proof,len(observed)]


class Replay(Trace):
    def clear(self):
        super().clear()
        self.marks=[]

    def append(self,pc):
        if pc in EDGES or pc in ENDS:
            self.marks.append([pc,self.elapsed])
        super().append(pc)


def run(p,k,v):
    p._ram.update(enumerate(v["low"],0x7e0000))
    p.a,p.x,p.y,p.db,status,p.s=v["reg"]
    p.d=k
    p._status(status)
    p.trace=Replay(p)
    p.run(v["site"],limit=8000)
    return p.trace.elapsed,records(p,k),p.trace.marks


MSOURCES=SOURCES+("XSharp.Gameplay.X2/X2AirborneBusterTask.cs","XSharp.Gameplay.X2/X2TriggerPlacementBuffer.cs",
    "XSharpShared/Math/Fixed/FixedSingle.cs")
PROGRAM=RCONTROL.split('var m = new HangedReploidMotion')[0]+r'''
byte Read(ushort x,ushort y)
{
    int i=(x-880)>>4,j=(y-800)>>4;
    if((uint)i>=8 || (uint)j>=12)throw new InvalidDataException($"Tile {x} {y}");
    return table[8*j+i];
}
CollisionData Tile(Vector v)=>(CollisionData)Read((ushort)v.X.Floor(),(ushort)v.Y.Floor());
HangedReploidMotion fractional=null,integer=null;
while(Console.ReadLine() is string line)
{
    string[] fields=line.Split(' ');
    int t=int.Parse(fields[0]);
    byte[] mem=Convert.FromBase64String(fields[1]);
    ushort U(int i)=>BitConverter.ToUInt16(mem,i);
    int Raw(int i)=>U(i)*256+mem[i-1];
    short I(int i)=>unchecked((short)U(i));
    X2PlayerAnimationState Animation(int n)=>new(mem[n+19],mem[n+15],mem[n+23],U(n+20));
    var player=default(X2PlayerDispatchState) with {Motion=new(Raw(0x9dd),Raw(0x9e0),0,0,0,0,0),
        Descriptor20=U(0x9f8),Flags11=mem[0x9e9],DamageGate8A=mem[0xa62]};
    int k=0xd58;
    ushort x=U(k+5),y=U(k+8),cx=U(0x1e5d),cy=U(0x1e60);
    bool visible=(mem[k+14]&1)!=0;
    var pose=Animation(k);
    byte state=mem[k+2],step=mem[k+3];
    if(t==528)
    {
        var placement=new X2PendingEnemy(1,mem[k+10],mem[k+11],x,y,U(k+12));
        integer=new HangedReploidMotion((placement.X,placement.Y));
        fractional=new HangedReploidMotion((FixedSingle.FromSubpixels(Raw(k+5)),FixedSingle.FromSubpixels(Raw(k+8))));
    }
    int[] Advance(HangedReploidMotion m)
    {
        if(t==574)return null;
        if(t!=528)
        {
            void Check(Vector origin)
            {
                if(t!=530 || origin.X.Floor()!=929 || origin.Y.Floor()!=848)
                    throw new InvalidDataException("Hanging visit");
                m.QueueHit(HangedReploidHitZone.Support);
            }
            if(m.Advance(player.Motion.XRaw>>8,Tile,checkHangingShots:Check)!=0)
                throw new InvalidDataException("Unexpected cue");
        }
        return [m.Origin.X.RawValue>>8,m.Origin.Y.RawValue>>8,m.State,m.Step,
            unchecked((ushort)(m.Velocity.X.RawValue>>8)),unchecked((ushort)(-(m.Velocity.Y.RawValue>>8))),m.Health,
            m.Animation.ScriptAddress,m.Animation.Remaining,m.Animation.Frame,m.Animation.Flags,
            m.Facing==Direction.RIGHT?64:0,m.Hop,m.Wait];
    }
    int[] body=Advance(fractional),rounded=Advance(integer);
    X2ArmFlightActor Shot(int n)=>new((ushort)n,mem[n+11],0x10d8,Raw(n+5),Raw(n+8),I(n+26),I(n+28),
        mem[n+18],mem[n+19],mem[n+23],mem[n+17],0,(mem[n+14]&1)!=0);
    object Work(int mask,bool project)
    {
        try
        {
            var shots=new List<X2ArmFlightActor>();
            if((mask&1)!=0 && mem[0x1118]!=0)shots.Add(Shot(0x1118));
            if((mask&2)!=0 && mem[0x1158]!=0)shots.Add(Shot(0x1158));
            var weapons=shots.ToArray();
            ulong occupied=0;
            for(int slot=0;slot<40;slot++)if(mem[0x1818+32*slot]!=0)occupied|=1UL<<slot;
            ushort link=U(k+54);
            var support=new X2ReploidSupport((link-0x1818)/32,928,828,U(link+5),U(link+8),mem[link+31],Animation(link));
            int yRaw=Raw(k+8);
            short vy=I(k+28);
            bool alerted=false;
            X2ReploidWork job;
            if(t==574)return new {clocks=X2ReploidWork.Retire(U(k+12)!=0)};
            if(t==528)job=X2ReploidWork.Initialize(bank);
            else if(t==529)job=X2ReploidWork.RequestSupport(x,y,cx,cy,pose,bank,ref occupied,out _);
            else if(state==2)
                job=X2ReploidWork.Hanging(929,y,cx,cy,visible,pose,bank,player,ref support,ref alerted,weapons);
            else if(step==0)
                job=X2ReploidWork.Unlink(x,y,cx,cy,visible,pose,bank,player,support,ref occupied,weapons);
            else if(step==2)
                job=X2ReploidWork.Fall(x,yRaw,project?(short)-1472:vy,cx,cy,visible,pose,bank,player,Read,
                    out yRaw,out vy,out _,weapons);
            else
                job=X2ReploidWork.Landing(x,y,false,visible,cx,project?(ushort)640:cy,pose,bank,player,weapons);
            var a=job.Animation;
            int[] after=[a.ScriptAddress,a.Remaining,a.FrameFlags,a.Flags,job.Sprite.HasValue?1:0,
                step==2?yRaw:-1,step==2?unchecked((ushort)vy):-1];
            return new {clocks=job.HandlerMasterCycles,after};
        }
        catch(NotSupportedException e){return new {e.Message};}
    }
    Console.WriteLine(JsonSerializer.Serialize(new {t,body,rounded,live=Work(3,false),empty=Work(0,false),
        first=t==530?Work(1,false):null,other=t is 556 or 557 or 573?Work(3,true):null}));
}
'''


def managed(image,build,visits):
    q=foreground(image,1)
    table=bytes(material(q,880+16*i,800+16*j)for j in range(12)for i in range(8))
    ids=[sha256(source_bytes("XSharp.Enemies.X2/Assets/Enemies/HangedReploid"+ext,revision=REVISION)).hexdigest().upper()
        for ext in (".json",".animations.json")]
    raw=[*documents(build,MSOURCES,revision=REVISION),*ids,b64encode(table).decode(),
         b64encode(asm.read(image,0x2F8000,32768)).decode()]
    for t in range(START,END+1):
        raw.append(f'{t} {b64encode(visits[t,M]["low"]).decode()}')
    return [json.loads(row) for row in run_control(build,PROGRAM,raw,x2_gameplay=True,x2_enemies=True)]


def controls(image):
    start=marker(image)
    for i,v in ((3,2),(7,128),(15,0),(19,4),(23,129)):
        start.put(N+i,v)
    for i,v in ((5,929),(8,923),(20,0xADA9)):
        start.put(N+i,v,2)
    paths=[]
    for speed in (1408,1472,1536):
        p=fork(start)
        p.put(N+28,-speed&65535,2)
        rows=[]
        for i in range(2):
            cost=project(p,690,665,818,790)
            rows.append([cost,p.byte(N+3),p.word(N+8)*256+p.byte(N+7),p.word(N+28),
                         p.byte(N+43),p.word(N+20),p.byte(N+19),p.byte(N+14)])
        paths.append([speed,rows])
    return paths


def changed(v,*words):
    low=bytearray(v["low"])
    for address,value in words:
        low[address:address+2]=(value&0xFFFF).to_bytes(2,"little")
    return dict(v,low=low)


def checked(q,v,k):
    clocks,post,marks=run(q,k,v)
    require((clocks,post,marks)==(v["clocks"],v["after"],v["marks"]),"Independent body execution")
    return clocks,post,marks


def signed(v):
    return (v^32768)-32768


def projected(q,k,v,t):
    if t==530:
        return run(q,k,changed(v,(B,0)))
    if t in (556,557):
        return run(q,k,changed(v,(k+28,-1472)))
    if t==573:
        return run(q,k,changed(v,(0x1e60,640)))


def compare_work(record,post,cost,t):
    body=post[:64]
    if "Message"in record:
        return None
    if t!=574:
        require(record["after"]==[*pose(body),*([raw_pos(body,8),word(body,28)] if 532<=t<=557 else [-1,-1])],f"Different projection at {t}")
    return cost-record["clocks"]


def markers(marks):
    stop={pc:clk for pc,clk in marks}
    floor=(stop.get(0x01BF96,stop.get(0x1BF41,0))-stop[0x01BF8C])if 0x01BF8C in stop else 0
    search=stop.get(0x01C2A9,0)-stop.get(0x01C2A5,0)
    span=stop.get(0x01C319,0)-stop.get(0x01C2F6,0)
    return [span+42 if span else 0,floor,search]


def digest_rows(rows):
    stream=ex.digests(rows)
    require(stream["530"]==ex.read()["dispatch"]["530"],"Changed exit continuation")
    return {k:v for k,v in stream.items()if int(k) in (531,549,554,555,556,557,562,573,574)}


def summarize(image,visits,rows,writes,proof,predictions):
    low={r.phase.display:r.low for r in rows}
    q=dash.initialize(image,low[START-1])
    preload(q)
    direct=sha256()
    detail=[]
    tests={}
    timing=[]
    for t,r in zip(range(START,END+1),predictions,strict=True):
        require(t==r["t"],"Wrong order")
        v=visits[t,M]
        cost,post,trace=checked(q,v,M)
        direct.update(post)
        timing.append([t,M,trace])
        b=post[:64]
        a=v["low"]
        if t<574:
            expected=motion(b)
            integer=expected.copy()
            integer[1]-=128
            require(r["body"]==expected and r["rounded"]==integer,f"Motion at {t}")
        else:
            require(r["body"] is r["rounded"] is None,"Timing-only removal")
        bare,without,_=run(q,M,changed(v,(A,0),(B,0)))
        delta=compare_work(r["live"],post,cost,t)
        empty=compare_work(r["empty"],without,bare,t)
        expected=0 if t in (528,574)else 166
        require(delta==(None if t in (530,556,557,573)else expected),f"Live call {t}")
        require(empty==(None if t in (556,557,573)else expected),f"Empty call {t}")
        if delta is None:
            alternate,n,_=projected(q,M,v,t)
            work=r["first"if t==530 else "other"]
            require(compare_work(work,n,alternate,t)==166,"Unexpected controlled delta")
            tests[str(t)]=[r["live"]["Message"],alternate,work["clocks"],raw_pos(n,8),signed(word(n,28)),
                           n[1],n[3],n[39],word(n,54)]
        detail.append([t,cost,r["live"].get("clocks"),bare,*markers(trace),b[1],b[3],a[M+14],b[14],raw_pos(b,8),
                       signed(word(b,28)),b[43],b[39],word(b,54),post[192],word(a,0x1E60)])
    other=[]
    for t in (573,574):
        cost,post,trace=checked(q,visits[t,N],N)
        direct.update(post)
        timing.append([t,N,trace])
        other.append([t,cost,post[1],word(post,8),word(visits[t,N]["low"],0x1e60),*markers(trace)])
    return dict(rom=asm.REVISIONS["X2"],revision=REVISION,observations=proof,dispatch=digest_rows(rows),
                direct=direct.hexdigest(),markers=digest(timing),managed=digest(predictions),
                controls=controls(image),visits=detail,other=other,exceptions=tests,writes=writes)


def study(image,base,root,tasks,build):
    visits,rows,writes=follow(image,base)
    proof=verify(root,base,tasks,rows)
    return summarize(image,visits,rows,writes,proof,managed(image,build,visits))


def check(data):
    require(data["rom"]==asm.REVISIONS["X2"] and data["revision"]==REVISION,"Wrong revision")
    require(data["observations"]==[386,14925,31396,352],"Wrong callback sequence")
    require(len(data["writes"])==27,"Missing slot stores")
    for t,row in zip(range(START,END+1),data["visits"],strict=True):
        require(len(row)==18 and row[0]==t,"Wrong visit")
        if t in (530,556,557,573):
            require(row[2]is None,"Unexpected implementation boundary")
        else:
            require(row[1]-row[2]==(166 if 529<=t<=573 else 0),"Field timing")
        require(row[4]==(452 if 529<=t<=573 else 0),"Gravity helper")
    require(digest(data)=="98a5f29a84637beda7cc7950441761a88b4ddb0fe79ba123380be1556e4514e3",
            "Changed receipt")


def render(data):
    check(data)
    root="https://github.com/sharivan/XSharp/blob/"+REVISION+"/"
    game=root+"XSharp.Gameplay.X2/"
    selected=[]
    for t,total,cost,bare,field,phase,scan,routine,step,before,after,y,vy,contact,hp,link,small,cam in data["visits"]:
        if t in (528,529,530,531,532,548,549,554,555,556,557,572,573,574):
            work=f"{cost:,}" if cost is not None else "—"
            selected.append(f"| {t} | {routine:02X}/{step:02X} | {y:,} | {vy:,} | {before:02X}→{after:02X} | "
                    f"{scan:,} | {total:,} | {bare:,} | {work} |")
    table="\n".join(selected)
    return f"""# P01 · X2 USA · Neons, support impact to paired retirement

**Reuse the half-pixel left in $0D58.** At display 527 the new
Reploid receives integer coordinates (928,848). Its actual Y is
848.5. Starting at the integer placement subtracts 128 subpixels
from Y on **all 46 live calls** through 573. The other 13 compared
fields still agree. Feeding the retained fraction to the same
motion class restores agreement on all 14.

[Visits and task digests](p01-neons-release.json) ·
[Generator](../../../tools/parity/native_x2_neons_release.py) ·
[Tests](../../../tools/parity/test_x2_neons_release.py)

## Where the fraction came from

The [placement record]({game}X2TriggerPlacementBuffer.cs) at
`{REVISION[:9]}` carries slot, ID, subtype, integer X/Y and event
address. Capture the reusable slot's fractional bytes separately.
Only the Y fraction is nonzero in this case. This comparison
isolates two initializations of [HangedReploidMotion]({root}XSharp.Enemies.X2/Enemies/Functional/HangedReploidMotion.cs).
It does not establish which initialization an integrated game would
choose beyond the [current stage test]({root}XSharp.Tests/X2AirborneSearchTests.Approach.cs).

All 27 CPU writes touching $0D58 offsets 00, 01, 07–09, 0C–0D
or 1C–1D between 376 and 528 are in the receipt. All bank $00
and $01 addresses here have the same numeric offset in the
headerless image as their low 16 bits.

| Display | Bus site | Instructions and observed effect |
| --- | --- | --- |
| 376 | `00:DD69..DD92` | First placement. $0D58 gets integer Y864 and event pointer $FA11. |
| 439–442 | `00:D98D..D9DF` | A16 subtracts gravity +$1E from upward speed at +$1C. `SEC / LDA $07 / SBC $1C / STA $07` writes words $6040, $60C0, $6180 and $6280. A8 applies sign and borrow to +$09. Last Y is 866.5. |
| 442, 444 | `01:BF52`, `00:DB5C` | `STA $01` schedules death. Later `REP #$20 / STZ $00` clears the two header bytes. +$07 is still $80. |
| 527 | `00:DD63..DD92` | A8, I16. `LDY #$0001` starts two reads from `($18),Y`. `STA $0008,X` and `STA $0009,X` store $50 and $03 with X=$0D58. `INC $0000,X` allocates. A16 writes event pointer $FA43 from $14. |
| 528 | `00:DA24`, `00:DA4A` | The first body visit sets routine 02. `STZ $1C` clears the old VY word $FF00. The fraction remains $80. |

## Body timing

D points to $0D58 with DBR $06, A8 and I8 on each `00:FCB3`
dispatch. The table uses intrinsic master clocks including the
trampoline. Search is nested inside the body. Empty clears just
the $1118 and $1158 header words on a fresh CPU copy for each
call. Managed uses the live satellites. A dash in that column
means the helper explicitly rejected the state. Motion is in
1/256 pixel, positive VY upward.

| Display | Routine / step | Raw Y | VY | Draw byte | Search | Body | Empty | Managed |
| --- | --- | ---: | ---: | --- | ---: | ---: | ---: | ---: |
{table}

The 47 body calls cost **770,970**. Summing the independently
cleared controls removes 133,122 clocks. This difference measures
the branches taken within those calls. It cannot predict a route
where the first impact never occurred.

### Contact, release and visibility

The [invisible satellite](p01-neons-invisible-satellite.md) hits
the support on 530. The call with both projectiles costs 18,278.
Removing only $1158 leaves one miss, so later receiver tests also
run. That call costs **28,536**, an increase of 10,258.
Removing both leaves 16,148. The [contact planner]({game}X2ContactBox.cs)
accepts the one-miss version at 28,370. The real hit still requires
an impact handler. The motion comparison supplies the support hit
through `QueueHit` at the post-sway origin (929,848).

The body keeps $1858 linked and HP byte $80 on 530. One small
pass later, `01:BF7E JSR $C2AC` clears the support and pointer.
`STA $27` restores HP 8. `STA $03` schedules step 02. There is
no fall movement until 532. Two occupied weapon slots add 6,230
clocks per body on 531–548. One adds 3,142 on 549–554. The draw
byte enters 554 as 01 and exits as 00. The short 356-clock search
first occurs on 555. Both velocity guards below fail while the
weapon is still occupied but the body is already hidden.

### The two velocity guards

The [fall helper]({game}X2ReploidWork.Entrance.cs#L121-L149)
accepts incoming VY down to −1,472. It rejects **556 and 557**.
The actual CPU checks the floor with `01:BF8C JSL $08:CD5E`
(file $044D5E for the target), then `LDA $2B / BIT #$04`.
Only a clear probe reaches `01:BF96 JSL $00:D98D`.

* On 556, input Y923.5 and VY −1,536 lead to Y929.75 and
  VY −1,600. No floor contact yet. Clamping only this input to
  −1,472 changes Y to 929.5 at the same 17,186 clocks.
* On 557, the floor probe at Y929 succeeds. `01:BF9B REP #$20`
  clears both speed words. A8 selects animation 03 and step 04.
  The result is Y927.75. Changing only the incoming velocity to
  −1,472 on this visit leaves position and cost unchanged, since
  the floor branch bypasses gravity.

Three standalone CPU cases start at Y923.5 with upward speeds
−1,408, −1,472 and −1,536. After the next probe, each lands at
integer Y927 and retains its own fraction ($40, $80 or $C0).
Using integer Y alone would miss both the slot inheritance and
this distinction.

### Both lifetimes expire on the same visit

The pre-scroll camera has Y640 on 572 and Y636 on 573.
Both bodies have integer Y927. At `00:D82E CMP #$0160` the
unsigned Y difference plus 64 increases from 351 to 355. The
return carry now selects `01:BE3B`, skips submission and schedules
routine 04. $0D58 consumes 3,796 clocks and the [other survivor](p01-neons-reploid.md)
at $0D98 consumes 3,630. The difference is the [field lookup](p01-burner-reploid.md).
Moving only camera Y back to 640 keeps $0D58 active at 3,940.
The managed helper accepts that control at 3,774 and rejects
the actual vertical exit. On 574 both take `01:C294 JML $00:DB4B`
and release their placement links for 742 clocks apiece.

Of the 47 timing calls on $0D58, two match directly, 41 differ
by exactly 166 clocks and four reach the exceptions above. All
four one-variable controls match after the same field adjustment.
The [preceding handoff](p01-neons-exit.md) describes the eight
timestamps and 54-byte state packing. The receipt supplies
cumulative SHA-256 targets from 492 through selected later
admissions, ending at 574. These remain native targets.

## Reproduction and limits

The replay verifies 386 low-WRAM samples, DMA requests and 14,925
shared callbacks against the paired 31,396-callback reference.
It then checks all 352 additional task stamps and beam positions
on 531–574 against the muted BSNESv115+ capture. The [capture
notes](p01-neons-exit.md#reproduction-and-scope) include the host
warnings. Direct calls repeat 49 dispatches, ordered execution
markers and 12,544 selected bytes from the two actors, both
satellites and support area. The state comparison checks raw X/Y,
action, step, VX/VY, HP, script address, countdown, frame, animation
flags, facing, hop and wait. The timing check imports each prior
state independently. This evidence covers X2 USA CPU behavior.

In `visits`, columns give display, native, managed and empty clocks,
field helper, fall interval, weapon search, routine, step, input
and output draw bytes, raw Y, signed VY, contact flags, HP byte,
link, support occupancy and camera Y. The fall interval ends on
entry to $BF96, or $BF41 after landing. Store rows contain display,
PC, slot offset, width, value and resulting Y fraction.

```sh
cd tools/parity
python -B native_x2_neons_release.py --verify
python -B -m unittest test_x2_neons_release
python -B native_x2_neons_release.py --verify --rom
python -B native_x2_neons_release.py --verify --private "$PAIRED" \\
  --reference-dir "$LOW_SERIES" --tasks "$TASK_SERIES" --build "$TRUSTED_ENEMY_BUILD"
```

Use the approved `XSHARP_TEST_ROM_X2`, private recording directories
and a trusted Release build with portable symbols. The check verifies
{len(MSOURCES)} source documents and two embedded resources. Use `--write`
with the full private arguments to regenerate the report. Keep the
source files, media and raw traces private.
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
    print(f"X2 Neons support release 528–574 verified. CPU {bool(args.rom or args.private)}, full replay {bool(args.private)}.")


if __name__ == "__main__":
    main()

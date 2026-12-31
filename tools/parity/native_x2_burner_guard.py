"""P01. Measure Disk Boy, the released shield and the frozen body in the Burner recording."""
import argparse
from base64 import b64encode
from hashlib import sha256
import json
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import documents, source_bytes
from native_x2_burner_crystal import W, P, S, D, asm, word, digest, dash, route, compare, require, Trace, Probe, inputs, REVISION
from native_x2_moth_gameplay import preload
from native_x2_neons_reploid import RCONTROL


DEST = dash.DEST.parent/"p01-burner-guard"
BEGIN = 368
END = 506
SITES = {0xFCB3:0x11,0xFDC7:0x49,0xFDCC:0x4A}
ENDS = {k+4:v for k,v in SITES.items()}
MARKS = (0x058C53,0x058C57,0x058C79,0x058C85,0x058C8C,0x058C90,0x058C94,0x058C9C,
       0x058D65,0x058D69,0x058D74,0x058D7D,0x058D87,0x058D8F,0x058E5D,0x058E61,
       0x058EBA,0x058EBD,0x058ECC,0x058ECF,0x058ED3,0x058EDF,0x058EE3,0x058EE7,0x058EEB,0x058EEF,
       0x058EF3,0x058EFF,0x058F69,0x058FD8,0x08D752,0x08D79A,0x00D859,0x00DB4B,0x00DB67,
       0x01BF3C,0x01BF41,0x01BF5E,0x01BE2D,0x01BE31,0x01BE37,0x01BE3B,0x01C003,0x01C02D)


class Window(route.Workers):
    def append(self,pc):
        p=self.p
        t=p.display
        if BEGIN<=t<=END and p.d in (D,D+64,D+128,S,D+256):
            key=t,p.d
            if pc in SITES and p.byte(p.d+10)==SITES[pc]:
                require(key not in p.visits,"Duplicate encounter")
                low=bytes(p.byte(k) for k in range(8192))
                p.visits[key]=dict(site=pc,reg=(p.a,p.x,p.y,p.db,p.p,p.s),low=low,start=self.elapsed,marks=[])
            if key in p.visits and (pc in MARKS or pc in ENDS):
                v=p.visits[key]
                v["marks"].append([pc,self.elapsed-v["start"]])
                if pc in ENDS:
                    require(pc==v["site"]+4,"Wrong trampoline")
                    v["clocks"]=self.elapsed-v["start"]+42
                    v["actors"]=b"".join(bytes(p.byte(k+i)for i in range(64)) for k in (D,S,W,p.d))
        super().append(pc)


def follow(image,movie):
    p,phase,pc,offset,pads=route.start(image,movie,"MB")
    p.visits={}
    p.trace=Window(p,None)
    rows=list(route.game.advance(p,phase,pc,offset,pads[:END-route.FIRST+1]))
    return p,rows


class ActorTrace(Trace):
    def clear(self):
        super().clear()
        self.points=[]
    def append(self,pc):
        if pc in MARKS or pc in ENDS:
            self.points.append([pc,self.elapsed])
        super().append(pc)


def actors(q,k):
    return b"".join(bytes(q.byte(a+i) for i in range(64))for a in (D,S,W,k))


def replay(q,k,v):
    q._ram.update(enumerate(v['low'],0x7E0000))
    q.a,q.x,q.y,q.db,status,q.s=v['reg']
    q.d=k
    q._status(status)
    q.trace=ActorTrace(q)
    q.run(v["site"],limit=8000)
    return q.trace.elapsed,actors(q,k),q.trace.points


def link(image,*,active=1,kind=0x49,mode=6,enabled=1,retiring=False):
    q=Probe(image,db=6,d=S)
    q.trace=Trace(q)
    for i,value in ((0,active),(1,mode),(10,kind),(0x37,enabled)):
        q.put(D+i,value)
    for i,value in ((0,1),(1,4 if retiring else 2),(2,2),(3,2),(10,0x4a),(14,1),(17,47),(19,1),(7,192),
                    (22,0x7d),(23,0x90),(30,24),(39,128)):
        q.put(S+i,value)
    for i,value in ((5,708),(8,836),(20,0xf32a),(28,768),(32,0xd5e6),(55,D)):
        q.put(S+i,value,2)
    q.put(0x1e5d,568,2)
    q.put(0x1e60,760,2)
    q.run(0xFDCC,limit=1000)
    return [q.trace.elapsed,q.byte(S),q.byte(S+1),q.byte(S+2),q.byte(S+3),q.byte(S+14),q.byte(S+19),
            q.word(S+20),q.word(S+8)*256+q.byte(S+7),q.word(S+28),q.byte(D+0x36)]


def frozen(image,*,y=896,cameraX=568,cameraY=760,step=6):
    q=Probe(image,db=6,d=D)
    q.trace=Trace(q)
    for i,value in ((0,1),(1,6),(2,0),(3,step),(10,0x49),(14,129),(17,33),(19,127),
                    (22,0x7d),(23,0x82),(39,143),(0x33,14),(0x35,41),(0x37,1)):
        q.put(D+i,value)
    for i,value in ((5,720),(8,y),(20,0xf325),(32,0xd5d7)):
        q.put(D+i,value,2)
    q.put(0x1e5d,cameraX,2)
    q.put(0x1e60,cameraY,2)
    q.run(0xFDC7,limit=1000)
    return [q.trace.elapsed,q.byte(D),q.byte(D+1),q.byte(D+3),q.byte(D+14),q.byte(D+17),q.byte(D+19),
            q.word(D+20),q.byte(D+23),q.byte(D+0x35)]


def controls(image):
    return dict(owner={n:link(image,**kw)for n,kw in (
                 ("frozen",{}),("absent",dict(active=0)),("other",dict(kind=0x48)),("retired",dict(mode=4)),
                 ("disabled",dict(mode=2,enabled=0)),("resume",dict(mode=2)),("cleanup",dict(retiring=True)))},
                capture={n:frozen(image,**kw)for n,kw in (
                 ("normal",{}),("zero",dict(step=0)),("top",dict(cameraY=912)),("above",dict(cameraY=913)),
                 ("bottom",dict(cameraY=657)),("below",dict(cameraY=656)),("left",dict(cameraX=753)))})


SOURCES = ("XSharp.Enemies.Common/EnemyDefinition.cs","XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs")+tuple(
    "XSharp.Enemies.X2/Enemies/Functional/"+n+".cs" for n in ("DiskBoy08","DiskBoyMotion","DiskBoyShield","DiskBoyShieldMotion"))+tuple(
    "XSharp.Gameplay.X2/"+n+".cs" for n in ("X2ActorAnimationWork","X2PlayerAnimationClock","X2DiskBoyGuardWork","X2ContactBox",
    "X2MainActorWorkPlanner","X2PlayerDispatchWorkPlanner"))
PROGRAM=RCONTROL.split('var table=')[0].replace("HangedReploid","DiskBoy08")+r'''
var bank=Convert.FromBase64String(Console.ReadLine());
DiskBoyMotion m=null;
DiskBoyShieldMotion shield=null;
X2DiskBoyGuardWork body=default,guard=default;
X2PlayerAnimationState dpose=default,spose=default;
int[] Work(X2DiskBoyGuardWork h)=>[h.HandlerMasterCycles,h.Animation.ScriptAddress,h.Animation.Remaining,
                                 h.Animation.FrameFlags,h.Animation.Flags,h.Sprite.HasValue?1:0];
int[] Animation(X2PlayerAnimationState p,int cost)=>[cost,p.ScriptAddress,p.Remaining,p.FrameFlags,p.Flags];
while(Console.ReadLine() is string line)
{
    int[] a=Array.ConvertAll(line.Split(' '),int.Parse);
    int t=a[0],px=a[1]>>8;
    ushort cx=(ushort)a[6],cy=(ushort)a[7];
    int[] frozen=null;
    if(t>=420)
    {
        int cost=0;
        var pose=X2ActorAnimationWork.Set(bank,0x7D,4,ref cost);
        frozen=Work(X2DiskBoyGuardWork.Submit(166+62+cost,pose,720,896,false,cx,cy));
        if(t>420)
        {
            Console.WriteLine(JsonSerializer.Serialize(new {t,frozen}));
            continue;
        }
    }
    var player=default(X2PlayerDispatchState) with
    {
        Motion=new(a[1],a[2],0,0,0,0,0), Descriptor20=(ushort)a[3], Flags11=(byte)a[4],DamageGate8A=(byte)a[5]
    };
    int timer=m?.Timer??0;
    byte cue=0;
    if(t==383)
    {
        m=new DiskBoyMotion((720,896),px);
        shield=new DiskBoyShieldMotion(default,m.Facing);
        body=X2DiskBoyGuardWork.Initialize(bank,7,out int slot);
        if(slot!=3)throw new InvalidDataException("Shield slot");
        guard=X2DiskBoyGuardWork.InitializeShield(bank);
    }
    else
    {
        if(t<=419)
        {
            byte effect=m.Advance(px,(byte)a[8],(byte)a[9],()=>throw new InvalidDataException("Unexpected draw"),
                                  _=>throw new InvalidDataException("Unexpected tile"));
            if(effect!=0)throw new InvalidDataException("Unexpected body event");
        }
        if(t==402)shield.QueueLethalHit();
        cue=shield.Advance(new(m.Origin,m.Facing,m.Animation.Flags,m.ShieldCondition,m.ShieldVisible,t<420));
        if(shield.OwnerConditionWrite is byte state)m.ShieldCondition=state;
        if(t<=402)
        {
            body=X2DiskBoyGuardWork.Guard(720,896,false,body.Sprite.HasValue,cx,cy,(byte)timer,body.Animation,bank,player,[]);
            guard=X2DiskBoyGuardWork.Follow(720,896,false,guard.Sprite.HasValue,cx,cy,guard.Animation,player,[]);
        }
    }
    int[] d=[m.State,m.Step,m.Timer,m.ShieldCondition,m.ShieldVisible?1:0,m.Origin.X.RawValue>>8,m.Origin.Y.RawValue>>8,
        m.Facing==Direction.RIGHT?64:0,m.Animation.ScriptAddress,m.Animation.Remaining,m.Animation.Frame,m.Animation.Flags];
    int[] s=[shield.State,shield.Step,shield.Health,shield.Origin.X.RawValue>>8,shield.Origin.Y.RawValue>>8,
        -(shield.Velocity.Y.RawValue>>8),shield.Facing==Direction.RIGHT?64:0,shield.Animation.ScriptAddress,
        shield.Animation.Remaining,shield.Animation.Frame,shield.Animation.Flags];
    int[] dw=null,sw=null;
    if(t>=403 && t<420)
    {
        int dc=0,sc=0;
        if(t==403)
        {
            dpose=X2ActorAnimationWork.Set(bank,0x7D,4,ref dc);
            spose=X2ActorAnimationWork.Set(bank,0x7D,6,ref sc);
        }
        else
        {
            spose=X2ActorAnimationWork.Advance(spose,bank,ref sc);
            if((dpose.Flags & 128)==0)
            {
                dpose=X2ActorAnimationWork.Advance(dpose,bank,ref dc);
                if((dpose.Flags & 128)!=0)
                    dpose=X2ActorAnimationWork.Set(bank,0x7D,5,ref dc);
            }
        }
        dw=Animation(dpose,dc);
        sw=Animation(spose,sc);
    }
    Console.WriteLine(JsonSerializer.Serialize(new {t,d,s,cue,dw,sw,frozen,shield.Finished,shield.Visible,body=t<=402?Work(body):null,
                                                 guard=t<=402?Work(guard):null}));
}
'''


def managed(build,image,visits):
    ids=[sha256(source_bytes("XSharp.Enemies.X2/Assets/Enemies/DiskBoy08"+ext,revision=REVISION)).hexdigest().upper()
         for ext in (".json",".animations.json")]
    raw=[*documents(build,SOURCES,revision=REVISION),*ids,b64encode(asm.read(image,0x2F8000,32768)).decode()]
    for t in range(383,506):
        mem=visits[t,D]['low']
        raw.append(" ".join(map(str,(t,word(mem,P+5)*256+mem[P+4],word(mem,P+8)*256+mem[P+7],
                  word(mem,P+32),mem[P+17],mem[P+0x8a],word(mem,0x1e5d),word(mem,0x1e60),mem[0x1f1e],mem[0xa07]))))
    return [json.loads(r) for r in run_control(build,PROGRAM,raw,x2_enemies=True,x2_gameplay=True)]


def motion(v):
    return [v[17]&64,word(v,20),v[19],v[23]&127,v[15]]


def pose(v):
    return [word(v,20),v[19],v[23],v[15]]


def position(v,k):
    return 256*word(v,k)+v[k-1]


def compare_motion(r,d,s):
    t = r["t"]
    if t<=419:
        require(r["d"]==[d[2],d[3],d[53],d[54],d[55],position(d,5),position(d,8),*motion(d)],
                f"Disk Boy motion {t}")
    require(r["s"]==[s[2],s[3],s[39]&127,position(s,5),position(s,8),word(s,28),*motion(s)],
            f"Shield motion {t}")
    require((r["Finished"],r["Visible"],r["cue"])==(t==420,384<=t<420,62 if t==402 else 0),
            f"Shield control {t}")


def replay_visits(image,visits,low):
    q = dash.initialize(image,low[BEGIN-1])
    preload(q)
    state = sha256()
    markers,work = [],{}
    for (t,k),v in visits.items():
        if v["site"] not in (0xFDC7,0xFDCC):
            continue
        require(v["reg"][3]==6 and v["reg"][4]&48==48, f"Handler widths {t}")
        cost,b,marks = replay(q,k,v)
        require(cost==v["clocks"] and b==v["actors"] and marks==v["marks"], f"Actor call {t} {k:04X}")
        state.update(b[:192])
        markers.append([t,k,marks])
        bare = cost
        if t in (401,402,419):
            mem = bytearray(v["low"])
            mem[W:W+2] = bytes(2)
            bare,_,_ = replay(q,k,dict(v,low=mem))
        pc = dict(marks)
        touch = 0x058C8C if k==D else 0x058EDF
        player = pc[touch+4]-pc[touch] if touch in pc else 0
        weapon = pc[touch+8]-pc[touch+4] if touch in pc else 0
        work[t,k] = [cost,bare,player,weapon]
    require(set(work)=={(t,k) for k,last in ((D,505),(S,421)) for t in range(383,last+1)},
            "Missing or unexpected owner or shield visit")
    return state.hexdigest(),digest(markers),work


def summarize(image,visits,low,observations,records):
    state,marks,work = replay_visits(image,visits,low)
    require([r["t"] for r in records]==list(range(383,506)), "Managed order")
    rows = []
    for r in records:
        t = r["t"]
        d = low[t][D:D+64]
        s = low[t][S:S+64]
        if t<=420:
            compare_motion(r,d,s)
        dw = work[t,D]
        sw = work.get((t,S),[0]*4)
        da,sa = 0,0
        if t<=402:
            require(r["body"]==[dw[1],*pose(d),int(bool(d[14]&128))],f"Body projection {t}")
            require(r["guard"]==[sw[1],*pose(s),int(bool(s[14]&128))],f"Shield projection {t}")
        elif t<=419:
            require(r["dw"][1:]==pose(d) and r["sw"][1:]==pose(s), f"Animation {t}")
            da,sa = r["dw"][0],r["sw"][0]
        else:
            require(r["frozen"]==[dw[0],*pose(d),int(bool(d[14]&128))], f"Frozen projection {t}")
        lead = [t,*dw,*sw,da,sa,d[1],d[2],d[3],d[53],d[54],d[14],d[39],*pose(d)]
        tail = [s[1],s[2],s[3],s[14],s[39],position(s,5),position(s,8),word(s,28),*pose(s)] if t<=421 else []
        rows.append(lead+tail)
    require(not visits[383,D]["low"][S] and visits[383,S]["low"][S]==1 and word(low[383],S+55)==D,
            "Same-pool shield reservation")
    require(visits[420,S]["low"][D+1]==6 and visits[420,S]["low"][S+14]==1,
            "Owner validation after capture")
    require(word(visits[503,D]["low"],0x1E60)==655 and word(low[503],D+8)==896,
            "Body draw window")
    require(low[382][D+10]==0x49 and not low[506][D], "Body occupancy window")
    require(visits[402,D]["actors"][54]==1 and visits[402,S]["actors"][54]==0, "Condition order")
    return dict(rom=asm.REVISIONS["X2"],revision=REVISION,observations=observations,state=state,
                marks=marks,managed=digest(records),controls=controls(image),rows=rows)


def study(image,base,root,build):
    movie,_ = inputs(base)
    p,rows = follow(image,movie)
    observations = compare(base,root,rows)
    low = {r.phase.display:r.low for r in rows}
    return summarize(image,p.visits,low,observations,managed(build,image,p.visits))


def check(data):
    require(data["rom"]==asm.REVISIONS["X2"] and data["revision"]==REVISION,"Wrong revisions")
    require(data["observations"]==[318,9284,24357], "Incomplete Burner reference")
    for t,r in zip(range(383,506),data["rows"],strict=True):
        require(r[0]==t and len(r)==(34 if t<=421 else 22), f"Actor measurement {t}")
        require(r[14]==(0 if t==383 else max(41,443-t)) and r[15]==int(t<402), f"Guard state {t}")
        require(r[1]-r[2]=={401:2382,402:2382,419:8412}.get(t,0), f"Body contact {t}")
        require(r[5]-r[6]=={401:2382,402:9164}.get(t,0), f"Shield contact {t}")
        if 403<=t<=419:
            n = t-403
            require(r[27:30]==[708*256,896*256-1152*n+12*n*(n+1),1152-24*n],f"Shield rise {t}")
            require(r[5]==(2872 if t==403 else 2970)+r[10],f"Shield timing {t}")
            core = 7018 if t==403 else 7008 if t<409 else 7126 if t==409 else 6894
            require(r[2]==core+r[9],f"Reaction timing {t}")
        if t>=420:
            require(r[1]==(2384 if t<503 else 2000) and r[11:14]==[6,0,6] and
                    r[16:22]==[129 if t<503 else 0,143,0xF30E,1,140,0],f"Frozen body {t}")
        if t>=422:
            require(r[5:9]==[0]*4, f"Retired shield {t}")
    require(digest(data)=="616431009af7bd0639339cfdc371a0c0276de533081826f362df9627925233f9",
            "Changed guard evidence")


def render(data):
    check(data)
    repo = "https://github.com/sharivan/XSharp/blob/"+REVISION+"/"
    engine = repo+"XSharp.Enemies.X2/Enemies/Functional/"
    clock = repo+"XSharp.Gameplay.X2/"
    samples = []
    for r in data["rows"]:
        if r[0] not in (383,384,385,400,401,402,403,404,406,408,409,410,417,419,420,421,502,503,505):
            continue
        child = f"`{r[22]:02X}/{r[23]:02X}/{r[24]:02X}`" if r[5] else "—"
        samples.append(f"| {r[0]} | {r[0]-188} | {r[1]:,} | {r[5]:,} | `{r[11]:02X}/{r[12]:02X}/{r[13]:02X}` "
                       f"| {child} | {r[14]} | `{r[15]:02X}` | `{r[16]:02X}` |")
    table = "\n".join(samples)
    return f"""# P01 · X2 USA · Disk Boy and shield in the Burner recording

**Budget two separate enemy visits after capture.** At display
420 the shield rejects its owner in 702 master clocks. Its slot
remains occupied until another 414 clocks on 421. The captured
body keeps running routine `06` for **86 visits**, even when no
longer drawn. The body loses visibility on 503. The
[ordinary crystal](p01-burner-crystal.md) loses it on 505 and
removes the body before the enemy scan on 506.

This extends [the player timing](p01-burner-player.md). All costs
below include the long-call trampoline and RTS. Supply one value
per occupied slot to the [actor planner]({clock}X2MainActorWorkPlanner.cs#L20-L33).
It charges the outer scan separately. The two receivers contribute
476,824 and 206,160 intrinsic master clocks respectively.

## Order of the two hits

The Reploid leaves slot `0D18` on 382. Disk Boy ID `49` takes that
address. During 383 its initialization finds the first three slots
occupied and reserves `0DD8` for ID `4A`. The shield already runs
in the same scan with owner word `0D18` at `+37`. Both first take
the hidden contact paths on 384. The guard wait starts at 60 and
immediately decrements to 59.

The following pairs repeat each complete receiver with only the
`10D8` weapon header cleared. The scan cost includes the JSL to
`$08:D79A`. The empty visible scan costs 2,186.

| Display | Receiver | With shot | Without | Weapon scan | Extra work after the scan |
|---:|---|---:|---:|---:|---:|
| 401 | Body | 9,336 | 6,954 | 4,568 | 0 |
| 401 | Shield | 9,624 | 7,242 | 4,568 | 0 |
| 402 | Body | 9,336 | 6,954 | 4,568 | 0 |
| 402 | Shield | 16,406 | 7,242 | 10,334 | 1,016 |
| 419 | Body | 15,306 | 6,894 | 10,528 | 70 |
| 419 | Shield in flight | 3,202 | 3,202 | 0 | 0 |

- **402.** The body decrements `+35` to 41 and returns with `+36=01`.
  The negative response at `$05:8EE7` lets the shield issue request
  `3E` at `$05:8EEB` (810 clocks with byte indexes). `STZ $0036,X`
  at `$05:8EF3` clears the owner's condition later in the same scan.
  The remaining 206 clocks include the branch difference and state writes.
- **403–409.** The body pauses the timer and selects pose 4. Advancing
  it takes 806 clocks per call on 404–409. Only on 409 does it also
  select pose 5 and enter step 6. The shield starts at (708,896)
  on 403. For each of the next 16 visits subtract 24 from upward
  velocity, then subtract that velocity from raw Y. The last point is
  Y 836.75, velocity +768 in native units. The animation loop on 417
  costs 914, including 108 for the signed jump.
- **419.** The body has 15 HP remaining. The positive result after
  `$05:8C90` clears attribute bits `0E` via `TRB $11`. This path
  takes 92 clocks after the scan instead of 22. The shield has
  already left the contact routine and continues upward.

## Independent timing controls

The [annotated actor disassembly](../native-code/x2/x2-actor-disk-boy08.md)
contains the full state tables. Entry is A8, X8, DB `06` with D
pointing to the receiver. The table gives headerless LoROM offsets.

| Bus | File | Instruction or transition | Measured consequence |
|---|---|---|---|
| `00:FDC7` | `007DC7` | `JSL $058C1F` | Body dispatcher. Initial work is 4,560. |
| `00:FDCC` | `007DCC` | `JSL $058E83` | Shield dispatcher. Initial work is 1,966. |
| `05:8D65` | `028D65` | `LDA $36` | The guard timer stops when condition becomes zero. |
| `05:8E57` | `028E57` | `LDA $33 / TSB $11` | Mode 6 restores attributes, resets pose 4 and skips both contacts. |
| `05:8F3D` | `028F3D` | `JSL $08C673 / JSL $00D98D` | During ascent, 2,970 plus 232, 806 or 914 for animation. |
| `05:8FD8` | `028FD8` | `REP #$10 / LDX $37` | Inspect owner using X16. `SEC` marks a rejected owner. |
| `05:8ED3` | `028ED3` | `LDA #$04 / STA $01` | Schedule removal and return without motion. |
| `05:8FB6` | `028FB6` | `JML $00DB5C` | Clear this child on its next pass. |

The invalid-owner probes give 536 clocks for vacancy, 606 for wrong
ID, 676 for owner routine 4 and 702 for routine 6. A valid owner
with `+37=0` takes 798 and retains the child in routine 2. Allowing
the shield to move instead of rejecting the frozen owner would cost
3,776 and raise it by another 744 subpixels on 420.

The frozen body reselects script `F30E`, countdown one, every time.
The measured prefix inside the trampoline is 166 clocks. Add 62 for
the pose JSL and 1,178 for the assignment, then use the existing
[submission helper]({clock}X2DiskBoyGuardWork.cs#L95-L103).
The 83 visible visits each cost 2,384. The three vertical misses cost
2,000 each. At 503 the body has Y 896 against camera Y 655, while
the crystal is at integer Y 890. Direct boundary probes admit relative
Y −16 and 239. They reject −17 and 240. A horizontal miss costs 1,836.

## Per-display evidence

Call 1 is display 189. State columns give lifecycle, action and step
in hex. Timer and condition are body `+35` and `+36`. Draw is body
`+0E` after its handler. The shield goes through a final clear on 421.

| Display | Call | Body | Shield | Body state | Shield state | Timer | Condition | Draw |
|---:|---:|---:|---:|---|---|---:|---|---|
{table}

## XSharp and limits

At `{REVISION[:9]}` the [guard timing helper]({clock}X2DiskBoyGuardWork.cs)
matches the no-weapon projection for both actors on 383–402, including
initialization. The normal-weapon adapter has the separate limitation
recorded in the contact review. [DiskBoyMotion]({engine}DiskBoyMotion.cs)
and [DiskBoyShieldMotion]({engine}DiskBoyShieldMotion.cs) agree on
12 body and 11 shield fields per visit from 383 through 419 once the
lethal event is supplied on 402. The independent shield control also
stops without moving when its owner is invalidated on 420.

The [host adapter]({engine}DiskBoyShield.cs#L64-L100) checks
`IsCrystallized` before motion. Its kill request does not determine
how much CPU work belongs to each native visit. The diagnostic uses
the existing [animation helper]({clock}X2ActorAnimationWork.cs) for
403–419 and the explicit frozen prefix above for 420–505.
The calculations expose the missing timing branches. They do not
test full host scheduling, the composed image or other games.

The [receipt](p01-burner-guard.json) checks 162 actor calls by
restarting each trampoline with its measured entry registers and
memory. The direct calls reproduce all 31,104 bytes checked across
the three 64-byte records per visit, plus the clocks and ordered
execution markers. The continuous replay checks 318 low-WRAM
observations of 8 KiB, transfer requests and 9,284 common callbacks
through 506. The complete paired reference has 24,357 callbacks.

Rows give display, then two groups of handler, empty-weapon projection,
player and weapon contact clocks. Next come body and shield reaction
animation clocks, then body routine, action, step, timer, condition,
draw, HP and pose. Through 421 they also include shield routine,
action, step, draw, HP, raw X/Y, native VY and pose. Poses list
script, countdown, frame flags and animation flags.

```sh
cd tools/parity
python -B native_x2_burner_guard.py --verify
python -B -m unittest test_x2_burner_guard
python -B native_x2_burner_guard.py --verify --rom
python -B native_x2_burner_guard.py --verify --private "$PAIRED" \\
  --reference-dir "$LOW_SERIES" --build "$TRUSTED_ENEMY_BUILD"
```

The private check needs the approved `XSHARP_TEST_ROM_X2`,
paired Moth captures, independent scene-memory series and a trusted
Release build with gameplay, enemy and shared assemblies plus portable
symbols. It verifies 12 source documents and two embedded metadata
hashes. Use `--write` with the private arguments to regenerate.
Keep recordings, raw memory, images and binaries private.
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
    cli.add_argument("--build",type=Path,help="Trusted managed build with symbols")
    args = cli.parse_args()
    paths = args.private,args.reference_dir,args.build
    if (args.write or any(paths)) and not all(paths):
        cli.error("Use --private, --reference-dir and --build together for full replay or --write")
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
    print(f"X2 Burner Disk Boy and shield 383–505 verified. CPU {bool(args.rom or args.private)}, full replay {bool(args.private)}.")


if __name__ == "__main__":
    main()

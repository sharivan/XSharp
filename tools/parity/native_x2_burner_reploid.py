"""P01. Hanged Reploids and small supports in the Burner movie."""
import argparse
from base64 import b64encode
from hashlib import sha256
import json
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import documents, source_bytes
from native_x2_burner_guard import (BEGIN, END, P, D, W, asm, dash, digest, route, compare, inputs, require, word,
    Window, Probe, Trace, preload, replay)
from native_x2_neons_reploid import RCONTROL, RPATHS, R, foreground, marker, material, project


REVISION = "78be450ea58391343df487a277d8339b13e9d38e"
DEST = dash.DEST.parent/"p01-burner-reploid"
OWNERS = (D,D+64,D+128,D+256)
BODY = 0xFCB3
SMALL = 0xF726


class Supports(Window):
    def append(self,pc):
        p=self.p
        if pc in (SMALL,SMALL+4) and BEGIN<=p.display<=END and p.byte(p.d+10)==0x0F:
            key=p.display,p.d
            if pc==SMALL:
                require(key not in p.links,"Duplicate support")
                p.links[key]=dict(start=self.elapsed,low=bytes(p.byte(k) for k in range(8192)),
                                  reg=(p.a,p.x,p.y,p.db,p.p,p.s))
            else:
                link=p.links[key]
                link["clocks"]=self.elapsed-link["start"]+42
                link["after"]=bytes(p.byte(p.d+i)for i in range(32))
        super().append(pc)


def follow(image,movie):
    p,phase,pc,offset,pads=route.start(image,movie,"MB")
    p.visits={}
    p.links={}
    p.trace=Supports(p,None)
    rows=list(route.game.advance(p,phase,pc,offset,pads[:END-route.FIRST+1]))
    return p,rows


SOURCES=RPATHS+tuple("XSharp.Gameplay.X2/"+n+".cs" for n in ("X2ActorFloorWork","X2PlayerAnimationClock",
    "X2MainActorWorkPlanner","X2PlayerDispatchWorkPlanner"))
PROGRAM=RCONTROL.split("var m = new HangedReploidMotion")[0]+r'''
var motion=new Dictionary<int,HangedReploidMotion>();
var hanging=new Dictionary<int,X2ReploidSupport>();
byte Read(ushort x,ushort y)
{
    int col=(x-336)>>4,row=(y-800)>>4;
    if((uint)col>=42 || (uint)row>=14) throw new InvalidDataException($"Tile {x} {y}");
    return table[42*row+col];
}
CollisionData Tile(Vector v)=>(CollisionData)Read((ushort)v.X.Floor(),(ushort)v.Y.Floor());
var fall=X2ReploidWork.Fall(928,864*256+128,0,700,696,false,new(4,0,129,0xada9),bank,default,Read,
    out int fy,out short fvy,out bool probeLanded);
Console.WriteLine(JsonSerializer.Serialize(new int[]{fall.HandlerMasterCycles,fy,unchecked((ushort)fvy),probeLanded?1:0}));
while(Console.ReadLine() is string line)
{
    string[] a=line.Split(' ');
    int t=int.Parse(a[0]),k=int.Parse(a[1]);
    var ram=Convert.FromBase64String(a[2]);
    int N(int i)=>int.Parse(a[i]);
    ushort U(int n)=>BitConverter.ToUInt16(ram,n);
    ushort x=U(5),y=U(8),cx=(ushort)N(3),cy=(ushort)N(4);
    var player=default(X2PlayerDispatchState) with {
        Motion=new(N(5),N(6),0,0,0,0,0),
        Descriptor20=(ushort)N(7), Flags11=(byte)N(8),DamageGate8A=(byte)N(9)
    };
    int[] body=null,work=null,link=null;
    string error=null;
    int cue=0;
    byte mode=ram[1],state=ram[2],step=ram[3];
    if(mode==0) motion[k]=new HangedReploidMotion((x,y));
    if(motion.TryGetValue(k,out var m))
    {
        if(mode!=0) cue=m.Advance(player.Motion.XRaw>>8,Tile);
        body=[m.Origin.X.RawValue>>8,m.Origin.Y.RawValue>>8,m.State,m.Step,
            unchecked((ushort)(m.Velocity.X.RawValue>>8)),unchecked((ushort)(-(m.Velocity.Y.RawValue>>8))),m.Health,
            m.Animation.ScriptAddress,m.Animation.Remaining,m.Animation.Frame,m.Animation.Flags,
            m.Facing==Direction.RIGHT?64:0,m.Hop,m.Wait];
    }
    var pose=new X2PlayerAnimationState(ram[19],ram[15],ram[23],U(20));
    bool visible=(ram[14]&1)!=0,right=(ram[17]&64)!=0,alerted=ram[60]!=0;
    ulong occupied=ulong.Parse(a[10]);
    var support=hanging.GetValueOrDefault(k);
    X2ReploidWork result=default;
    int yRaw=y*256+ram[7];
    short vy=unchecked((short)U(28));
    try
    {
        if(mode==4) work=[X2ReploidWork.Retire(U(12)!=0)];
        else
        {
            if(mode==0)
                result=X2ReploidWork.Initialize(bank);
            else if(state==0)
            {
                result=X2ReploidWork.RequestSupport(x,y,cx,cy,pose,bank,ref occupied,out var child);
                support=child.Value;
                hanging[k]=support;
            }
            else if(state==2)
            {
                x=(ushort)(U(56)+1-(pose.Flags&127)/2);
                result=X2ReploidWork.Hanging(x,y,cx,cy,visible,pose,bank,player,ref support,ref alerted);
            }
            else if(step==0)
            {
                result=X2ReploidWork.Unlink(x,y,cx,cy,visible,pose,bank,player,support,ref occupied);
                hanging.Remove(k);
            }
            else if(step==2)
            {
                result=X2ReploidWork.Fall(x,yRaw,vy,cx,cy,visible,pose,bank,player,Read,out yRaw,out vy,out bool landed);
                if(landed)step=4;
            }
            else
                result=X2ReploidWork.PrepareHop(step,x,y,right,visible,cx,cy,pose,bank,player,[],out step,out right);
            var p=result.Animation;
            work=[result.HandlerMasterCycles,p.ScriptAddress,p.Remaining,p.FrameFlags,p.Flags,result.Sprite.HasValue?1:0,
                  x,yRaw,ram[3]==6?-1:unchecked((ushort)vy),state==4 && ram[3]==0?-1:step,
                  right?64:0,hanging.ContainsKey(k)?0x1818+32*support.Slot:0];
        }
    }
    catch(NotSupportedException e){error=e.Message;}
    if(hanging.ContainsKey(k))
    {
        var effect=X2ReploidWork.VisitSupport(ref support,cx,cy,bank);
        var p=effect.Animation;
        link=[X2MainActorWorkPlanner.LongHandler(effect.HandlerMasterCycles),p.ScriptAddress,p.Remaining,p.FrameFlags,
              p.Flags,effect.Sprite.HasValue?1:0,support.X,support.Y,support.Timer,0x1818+32*support.Slot];
        hanging[k]=support;
    }
    Console.WriteLine(JsonSerializer.Serialize(new {t,k,body,work,link,cue,error}));
}
'''


def raw_pos(m,offset):
    return word(m,offset)*256+m[offset-1]


def managed(build,image,visits):
    p=foreground(image,1)
    table=bytes(material(p,336+16*i,800+16*j) for j in range(14) for i in range(42))
    ids=[sha256(source_bytes("XSharp.Enemies.X2/Assets/Enemies/HangedReploid"+ext,revision=REVISION)).hexdigest().upper()
         for ext in (".json",".animations.json")]
    raw=[*documents(build,SOURCES,revision=REVISION),*ids,b64encode(table).decode(),
         b64encode(asm.read(image,0x2F8000,32768)).decode()]
    for (t,k),v in visits.items():
        if v["site"]==BODY:
            m=v["low"]
            mask=sum((m[0x1818+32*i]!=0)<<i for i in range(40))
            raw.append(" ".join(map(str,(t,k,b64encode(m[k:k+64]).decode(),word(m,0x1e5d),word(m,0x1e60),
                      raw_pos(m,P+5),raw_pos(m,P+8),word(m,P+32),m[P+17],m[P+0x8a],mask))))
    return [json.loads(row) for row in run_control(build,PROGRAM,raw,x2_enemies=True,x2_gameplay=True)]


def gravity(image,x,mode,selector=0):
    p=Probe(image,d=D,db=6)
    p.trace=Trace(p)
    p.put(D+5,x,2)
    p.put(0x1f53,mode)
    p.put(0x1f54,selector)
    p.run(0x01C2F6,limit=20)
    return [x,mode,selector,p.trace.elapsed,p.byte(D+30)]


def controls(image):
    fields=[gravity(image,x,mode)for x in (927,928,1727,1728) for mode in (0,1,2)]
    launch=[]
    p=marker(image)
    for i in range(32):
        b=[p.byte(R+3),p.byte(R+15)]
        cost=project(p,630,682,762,788)
        launch.append([*b,cost,p.byte(R+3),p.byte(R+15),p.word(R+5)*256+p.byte(R+4),p.word(R+8)*256+p.byte(R+7),
                       p.word(R+26),p.word(R+28),p.byte(R+51),p.byte(R+53)])
    def fall(mode):
        p=marker(image)
        for addr,n in ((R+5,928),(R+8,864),(R+20,0xada9)):
            p.put(addr,n,2)
        for addr,n in ((R+3,2),(R+15,0),(R+19,4),(R+23,129),(0x1f53,mode)):
            p.put(addr,n)
        cost=project(p,700,696,814,788)
        return [mode,cost,p.byte(R+30),p.word(R+8)*256+p.byte(R+7),p.word(R+28),p.byte(R+3)]
    return dict(fields=fields,fall=[fall(i)for i in (0,1,2)],launch=launch)


def motion(r):
    return [raw_pos(r,5),raw_pos(r,8),r[2],r[3],word(r,26),word(r,28),r[39]&127,
            word(r,20),r[19],r[23]&127,r[15],r[17]&64,r[0x35],r[0x33]]


def pose(b):
    return [word(b,20),b[19],b[23],b[15],b[14]&1]


def summarize(image,visits,links,low,observations,records):
    q=dash.initialize(image,low[BEGIN-1])
    preload(q)
    receipts=sha256()
    small=sha256()
    timings=[]
    slots={f"{k:04X}":[]for k in OWNERS}
    linked={}
    left,right=(int.from_bytes(asm.read(image,a,2),"little") for a in (0x06E9DA,0x06E9DC))
    require((left,right)==(928,1728),"Wrong field edges")
    keys=[key for key,v in visits.items()if v["site"]==BODY]
    for (t,k),record in zip(keys,records[1:],strict=True):
        require((record["t"],record["k"])==(t,k),"Out of order")
        v=visits[t,k]
        clocks,post,marks=replay(q,k,v)
        require(clocks==v["clocks"] and post==v["actors"] and marks==v["marks"],f"Reploid replay {t}/{k:04X}")
        b=post[192:]
        receipts.update(post[128:])
        timings.append([t,k,clocks,marks])
        m=v["low"]
        bare=clocks
        if word(m,W):
            empty=bytearray(m)
            empty[W:W+2]=bytes(2)
            bare,bare_post,_=replay(q,k,dict(v,low=empty))
            require(bare_post[192:]==b,"Crystal Hunter changed body state")
        if k!=D:
            require(record["body"]==motion(b),f"Motion {t}/{k:04X}")
        else:
            require(record["body"] is None,"Unexpected initialization of inherited body")
        support=record["link"]
        if support:
            slot=word(b,54)
            link=links[t,slot]
            a=link["after"]
            cost,direct,_=replay(q,slot,dict(link,site=SMALL))
            require((cost,direct[192:224])==(link["clocks"],a),"Support replay")
            require(support==[cost,*pose(a),word(a,5),word(a,8),a[31],slot],"Managed support")
            require((t,slot)not in linked,"Shared support")
            linked[t,slot]=k
            small.update(a)
        else:
            require(not word(b,54),"Unobserved support")
        x=word(m,k+5)
        mode,state,step=m[k+1:k+4]
        field=m[0x1F53]
        require(m[0x1F54]==0 and field<=2,"Unexpected field selector")
        adjusted=mode==2 and left<=x<right
        if mode==2:
            require(b[30]==((64,32,128)[field] if adjusted else 64),"Wrong gravity")
        work=record["work"]
        if work:
            require(record["error"] is None,"Conflicting result")
            expected=bare-(166 if adjusted else 56 if mode==2 and x>=right else 0)
            expected_state=[*pose(b),word(b,5),raw_pos(b,8),-1 if step==6 else word(b,28),
                            -1 if state==4 and step==0 else b[3],b[17]&64,word(b,54)]
            require(work==[expected,*(expected_state if b[0] else [])],f"Work {t}/{k:04X}")
        else:
            require(record["error"]=="Expected a stationary Reploid before the jump cue.","Unexpected exception")
        command=8 if any(pc==0x01C003 for pc,_ in marks) else 9 if any(pc==0x01C02D for pc,_ in marks) else 0
        require(record["cue"]==command,"Wrong cue")
        slots[f"{k:04X}"].append([t,clocks,bare,work[0]if work else None,field,x,b[30],b[1],b[2],b[3],
                b[15],b[14],b[39]&127,raw_pos(b,5),raw_pos(b,8),word(b,28),command,word(b,54),
                support[0]if support else 0,support[8]if support else 0])
    require(linked.keys()==links.keys(),"Unclaimed support")
    return dict(rom=asm.REVISIONS["X2"],revision=REVISION,observations=observations,bodies=receipts.hexdigest(),
                supports=small.hexdigest(),markers=digest(timings),managed=digest(records),managedFall=records[0],
                slots=slots,controls=controls(image))


def study(image,base,root,build):
    p,rows=follow(image,inputs(base)[0])
    observations=compare(base,root,rows)
    low={r.phase.display:r.low for r in rows}
    return summarize(image,p.visits,p.links,low,observations,managed(build,image,p.visits))


def check(data):
    require(data["rom"]==asm.REVISIONS["X2"] and data["revision"]==REVISION,"Wrong revision")
    require(data["observations"]==[318,9284,24357],"Changed reference")
    windows={"0D18":(368,382),"0D58":(369,506),"0D98":(369,506),"0E18":(463,506)}
    require(data["slots"].keys()==windows.keys(),"Wrong owners")
    for key,(start,end) in windows.items():
        for t,r in zip(range(start,end+1),data["slots"][key],strict=True):
            require(len(r)==20 and r[0]==t,"Missing or malformed visit")
            require(r[1]-r[2]in (0,54,216,2418),"Unknown incremental scan")
            blocked=key=="0D58" and t>=497 or key=="0D98" and t>=489
            require((r[3]is None)==blocked,"Changed jump support")
            if not blocked:
                delta=166 if key=="0E18" and 464<=t<=496 else 0
                require(r[2]-r[3]==delta,"Changed field timing")
            require((r[17]==0)==(r[18]==0)==(r[19]==0),"Missing link")
    require(digest(data)=="a4b3e804b89e026d6f0e1d7ff659e6c3a7919c8ef36ed2ba95ca0f5b7a6d7ab0","Changed receipt")


def render(data):
    check(data)
    root="https://github.com/sharivan/XSharp/blob/"+REVISION+"/"
    game=root+"XSharp.Gameplay.X2/"
    return f"""# P01 · X2 USA · Four Reploids in Burner, displays 368–506

**Charge the field lookup before the body sways.** On 496 the
Reploid in $0E18 starts at X928 and ends at X927. Charge 452 master
clocks for the helper on 496 and 286 on 497. The gravity byte is 64
in both cases. Using the output position misses the boundary by one
visit. Using only the gravity byte misses **14 neutral lookups**.

[Machine-readable visits](p01-burner-reploid.json) ·
[Generator](../../../tools/parity/native_x2_burner_reploid.py) ·
[Tests](../../../tools/parity/test_x2_burner_reploid.py)

## What the recording establishes

Each body cost includes the $00:FCB3 dispatch, each support cost its
own $00:F726 dispatch. Both include the JSL and final RTS. The
4,286,192 clocks below exclude outer scans, interruptions, DMA and
other actors. Displays are the movie's observations. The clocks
measure work across many displays.

| Owner | Displays | Body calls | Clocks | Support | Calls | Clocks |
| --- | --- | ---: | ---: | --- | ---: | ---: |
| $0D18 | 368–382 | 15 | 77,514 | detached before the window | 0 | 0 |
| $0D58 | 369–506 | 138 | 1,640,802 | $1838 on 370–399 | 30 | 65,314 |
| $0D98 | 369–506 | 138 | 1,658,440 | $1858 on 370–394 | 25 | 54,736 |
| $0E18 | 463–506 | 44 | 695,044 | $18F8 on 464–506 | 43 | 94,342 |

* The first Reploid stops drawing at 374 and schedules removal
  at 381. The linked retirement still consumes 742 clocks on 382.
  [Disk Boy](p01-burner-guard.md) inherits $0D18 later that display
  and first runs on 383.
* $0D98 chooses action 04 on 394 and $0D58 does so on 399. Both
  supports still run later that display. Their bodies clear the
  links on 395 and 400 respectively. HP changes from 1 to 8 on
  unlink. The bodies land at Y927 on 415 and 423.
* The last body enters on 463 at X928, Y848 and stays hanging
  through 506. Its own support lives in slot seven. Motion starts
  one visit after allocation of this support.

### Field timing and motion

See the [decoded gravity routine](../native-code/x2/x2-shared-01c2f6.md)
for the shared instructions and unaligned parameter cases. All
433 measured entries use D at the slot, DBR $06, A8 and I8. The
active body calls `01:C2F6` (file `00C2F6`) from `01:BE25`.
It sets +$1E to 64 then widens A and compares the **incoming**
integer X at +$05. The operand $1F54 stays zero in this window.

| Read / branch | Role | Helper clocks |
| --- | --- | ---: |
| `01:C303 CMP $E9DA,X` then `BCC` | $06:E9DA, file $0369DA. Unsigned X below 928 exits here. | 286 |
| `01:C308 CMP $E9DC,X` then `BCS` | $06:E9DC, file $0369DC. X ≥ 1728 exits here. | 342 |
| `01:C30D SEP #$20` through `STA $1E` | $06:C31D, file $03431D. Read one byte indexed by $1F53. | 452 |

These isolated costs include the helper RTS and exclude its caller's
JSR. The upper exit and mode two come from CPU controls. In the
recording $0E18 spends 19 visits in mode one on 464–482, receiving
32, then 14 more in range in mode zero on 483–496, receiving 64.
The other bodies stay left of the interval. The [timing helpers]({game}X2ReploidWork.Entrance.cs)
at `{REVISION[:9]}` match the low-X path. They undercount $0E18
by 166 clocks on **33 calls**, totaling **5,478**. This holds with
the weapon removed from both inputs. Add 56 for the upper exit
relative to the same low-X path. The actor's unscaled byte index
differs from the nine-byte stride in the [player field test]({game}X2TriggerPlacementBuffer.cs).

A separate fall control starts at X928 and Y864.5 with zero speed,
clear ground and selector zero. The CPU subtracts +$1E from native
upward velocity before integrating. Modes 0, 1 and 2 each cost
17,592 clocks. They give raw Y 221,376, 221,344 and 221,440.
`X2ReploidWork.Fall` gives 17,426 and Y221,376, using fixed gravity
64. The [motion class]({root}XSharp.Enemies.X2/Enemies/Functional/HangedReploidMotion.cs)
already accepts a gravity argument. The movie's two actual falls use
64. A fall inside the active field remains a synthetic comparison.

### Handoff from the small pool

`01:ECFB` (file `00ECFB`) dispatches ID $0F by byte +$01 through
`JMP ($ED00,X)`. The owner keeps a 16-bit small-slot address at
+$36. On the first small visit `01:ED04` saves integer Y in +$1A,
sets upward speed +$1C to $0400, timer +$1F to eight and the pose
to sheet $0D, selector $12. It returns after 1,846 clocks without
drawing. Thereafter `01:ED28 JSL $00DA02` moves up four pixels.
`DEC $1F / BNE` skips the reset until zero. On zero `01:ED34`
restores Y from +$1A and the timer reloads to eight. A pose tick
and `JML $00D859` follow. The owner reads the preceding timer,
using the swayed body X for 5–8 and anchor X for 1–4.

All 98 small visits match `VisitSupport` with their own dispatch
cost added. There are 48 ordinary 1,886-clock visits, 36 at 2,460,
11 resets at 2,706 and three initializations.

### Turn, launch and landing

The [new timing helper]({game}X2ReploidWork.cs) accepts both marker
transitions that the [older Neons comparison](p01-neons-reploid.md)
identified in `654638a98` as a gap. At step 04 the incoming sign
bit of +$0F selects 06. Step 06 compares X against the player on
the **next** visit. Both face right and load VX +384 and upward
VY +512. Step 08 waits another marker before any translation.

| Owner | Last 04 → 06 | Turn → 08 | First outgoing marker in 08 | 08 → 0A | First motion | 0A → 0C |
| --- | ---: | ---: | ---: | ---: | ---: | --- |
| $0D98 | 473 | 474 | 488 | 489 | 490 | 502 |
| $0D58 | 481 | 482 | 496 | 497 | 498 | after the window |

`01:BFFC LDA $0F / BMI $C001` checks the old marker. The call at
`01:C003` emits command 08 before writing step 0A. `01:C00C`
integrates only on the following visit. On 502 `01:C01E BIT #$04`
takes $0D98 to command 09 at `01:C02D`, selector 05 and step 0C.
The actor retains the low Y byte $40, raw Y 237,376 and upward
velocity −320. Bank $01 offsets above $8000 equal the headerless
file offsets here. The [body review](../native-code/x2/x2-actor-hanged-reploid.md)
covers other paths. These results concern X2 USA only.

## Scope of the engine check

* [HangedReploidMotion]({root}XSharp.Enemies.X2/Enemies/Functional/HangedReploidMotion.cs)
  matches all 14 compared fields on 320 consecutive actor calls
  from initialization of the three new bodies. Fields are raw X/Y,
  action, step, VX/VY, HP, script pointer, countdown, frame, pose
  flags, facing, hop index and wait. The inherited $0D18 is excluded.
* The timing control imports each body's pre-dispatch pose, camera
  and player. The support state advances across visits. The
  [weapon scanner]({game}X2ContactBox.cs) lacks the ordinary
  [Crystal Hunter](p01-burner-crystal.md) group. Clearing only
  $10D8–D9 in a private CPU copy leaves each 64-byte body unchanged.
  The live weapon adds 2,418 clocks on four open misses, 54 on
  100 single masked scans and 216 on 41 four-way masked scans,
  totaling 23,928. These are separate from the field adjustment.
* Of 335 body calls, 274 match projected clocks directly, 33 have
  the field delta above and 28 starting with the two launches
  exceed `PrepareHop`'s scope. Those 28 calls cost 546,630 clocks.
  This is a component comparison. Whole-game input, interruptions
  and the recording after 506 remain outside the claim.

## Reproduction

The continuous replay checks 318 observations of 8 KiB low WRAM,
DMA requests and 9,284 common callbacks against a private reference
with 24,357 callbacks. Individual CPU calls repeat the clocks and
all four 64-byte snapshots on each body visit plus the marked PCs.
They also repeat each 32-byte support. The body digest retains only
the weapon and current body per call. The control validates {len(SOURCES)}
source files against portable symbols and two embedded metadata hashes.

For each slot, rows give display, native clocks, clocks without the
weapon, managed clocks (null when unsupported), field mode, incoming
X, final gravity, routine, action, step, animation flags, draw byte,
HP, raw X/Y, native upward VY as an unsigned word, command, link
pointer, support clocks and support timer. Raw positions use 1/256
pixel. Controls include field boundaries, falls and a clean first hop.

```sh
cd tools/parity
python -B native_x2_burner_reploid.py --verify
python -B -m unittest test_x2_burner_reploid
python -B native_x2_burner_reploid.py --verify --rom
python -B native_x2_burner_reploid.py --verify --private "$PAIRED" \\
  --reference-dir "$LOW_SERIES" --build "$TRUSTED_ENEMY_BUILD"
```

Set `XSHARP_TEST_ROM_X2` to the approved revision for CPU checks.
The full private check needs paired Moth captures, the separate
low-memory series and a trusted Release build with gameplay, shared
and enemy assemblies plus symbols. Use `--write` with all private
arguments to regenerate. Keep all inputs outside the repository.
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
    print(f"X2 Burner Reploids 368–506 verified. CPU {bool(args.rom or args.private)}, full replay {bool(args.private)}.")


if __name__ == "__main__":
    main()

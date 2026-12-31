"""P01. Neons. A hidden satellite can break the Hanged Reploid support and restart its trail."""
import argparse
from hashlib import sha256
from base64 import b64encode
import json
from pathlib import Path

import annotated_routines as asm
from linux_movie_audit import require
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
from native_probe import Probe
import native_x2_moth_full as route
import native_x2_neons_dash as dash
from native_x3_frost_post import Trace


D, A, B = 0x0D58, 0x1118, 0x1158
REVISION = "654638a98a8a6a4031a8850a92b484a1a6c2c5a3"
SOURCES = ("XSharp.Gameplay.X2/X2AirborneBusterTask.cs","XSharp.Gameplay.X2/X2ContactBox.cs",
         "XSharp.Gameplay.X2/X2AirborneBusterTask.First.cs") + tuple(
    "XSharpShared/Engine/Players/X2/"+name+".cs" for name in (
        "X2ArmBusterControl","X2BusterControl","X2ArmTrailHistory","X2ArmBusterData.g"))
PROGRAM = r'''#nullable disable
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
''' + SYMBOL_CHECK.split("var tests =")[0] + r'''
_ = hidden;
_ = instance;
var core = new X2ArmBusterControl();
var a = new X2ArmBusterControl();
var b = new X2ArmBusterControl();
var histA = new X2ArmTrailHistory();
var histB = new X2ArmTrailHistory();
int[] State(X2ArmBusterControl s)
{
    if(!s.Alive) return [0];
    var v=s.OriginalState;
    return [1,v.Routine,v.State,s.Origin.X.RawValue>>8,s.Origin.Y.RawValue>>8,
        s.Velocity.X.RawValue>>8,-(s.Velocity.Y.RawValue>>8),s.Visible?1:0,
        v.DamageFlags,v.PatternIndex,v.PatternTimer,v.TrailIndex];
}
X2ArmFlightActor Actor(X2ArmBusterControl p,ushort address,bool? forced)
{
    var v=p.OriginalState;
    return new(address,v.Variant,0x10D8,p.Origin.X.RawValue>>8,p.Origin.Y.RawValue>>8,
        (short)(p.Velocity.X.RawValue>>8),(short)(-(p.Velocity.Y.RawValue>>8)),v.RenderClass,
        v.AnimationRemaining,v.AnimationFrame,0x66,0,forced??p.Visible);
}
string Scan(bool? force)
{
    var box=new X2ContactBox(929,848,0,-34,6,15,false);
    try
    {
        return box.WeaponScan(true,[Actor(a,0x1118,force),Actor(b,0x1158,force)],out _,1).ToString();
    }
    catch(NotSupportedException e){return e.Message;}
}
while(Console.ReadLine() is string line)
{
    int[] parts=Array.ConvertAll(line.Split(' '),int.Parse);
    int t=parts[0],cx=parts[1],cy=parts[2];
    if(t==483)
    {
        var origin=new Vector(729,795);
        core.InitializeCore(true,origin,cx,cy);
        a.InitializeSatellite(2,true,origin,cx,cy);
        b.InitializeSatellite(1,true,origin,cx,cy);
    }
    else if(parts[3]!=0)
    {
        core.Step(cx,cy);
        a.Step(cx,cy,core,histA);
        b.Step(cx,cy,core,histB);
    }
    object contact=null;
    if(t==530)
    {
        var receiver=new Box((929,814),(-6,-15),(6,15));
        var weapon=b.Origin+b.Hitbox;
        if(!b.CanDamage || b.Visible || !X2BusterControl.Intersects(weapon,receiver) ||
            X2BusterControl.Intersects(a.Origin+a.Hitbox,receiver)) throw new InvalidDataException();
        var result=X2BusterControl.ContactPoint(receiver,weapon,b.Origin);
        contact=new {X=result.X.Floor(),Y=result.Y.Floor(),Dormant=Scan(null),Forced=Scan(true)};
        b.Hit(true);
    }
    Console.WriteLine(JsonSerializer.Serialize(new {t,Core=State(core),A=State(a),B=State(b),contact}));
}
'''


def managed(build,rows):
    raw = [*documents(build,SOURCES,revision=REVISION),*(' '.join(map(str,r)) for r in rows)]
    return [json.loads(v) for v in run_control(build,PROGRAM,raw,x2_gameplay=True)]


def word(m,k):
    return int.from_bytes(m[k:k+2],"little")


def slot(low,addr):
    b=low[addr:addr+64]
    if not b[0]:
        return [0]
    return [b[0],b[1],b[2],word(b,5)*256+b[4],word(b,8)*256+b[7],
        (word(b,26)^32768)-32768,(word(b,28)^32768)-32768,int(bool(b[14])),
        b[0x30],b[0x37],b[0x38],b[0x3D]]


def attack(image,*,hp=1,x=942,y=814,admit=1,visible=0,mask=0,first=1,order=False):
    """Synthetic support at 929,848 with two draining children, after the weapon visit."""
    p = Probe(image, db=6, d=D, ix=16)
    p.trace = Trace(p)
    for k,v in ((0,1),(1,2),(2,2),(10,0x11),(14,admit),(17,0x2B),(39,hp),(40,2)):
        p.put(D+k,v)
    for k,v in ((5,929),(8,848),(32,0xC2E0)):
        p.put(D+k,v,2)
    for base,child,px,py,vx,vy,cursor,timer,index in (
        (A,2,925,814 if order else 784,256,2560,88,19,72),
        (B,1,x,y,2048,256,88,24,48)):
        for k,v in ((0,1),(1,10),(2,1),(10,29),(11,child),(14,visible),(17,102),
                    (0x30,mask if base==B else 0),(0x37,index),(0x38,timer),(0x3D,cursor)):
            p.put(base+k,v)
        for k,v in ((5,px),(8,py),(0xC,0x10D8),(26,vx),(28,vy),(32,0xBA51),(0x39,0xB700+256*child)):
            p.put(base+k,v,2)
    p.put(A,first)
    for k in (0x35,0x7D):
        p.put(0x9D8+k,1+first)
    p.run(0x01C2A5,stop=(0x01C2A9,),limit=1800)
    return p


def shape(p):
    return [p.trace.elapsed,p.trace.count(0x8D865),p.byte(D+39),p.byte(A+1),p.byte(B+1),p.byte(B+0x30),
            p.word(B+0x33),p.word(B+0x35)]


def advance(p):
    """After the support scan, run just the weapon scheduler until both children retire."""
    rows=[]
    for t in range(531,LAST+1):
        p.d=0
        p.s=0x136
        p._status(0x36)
        p.run(0xCEA8,stop=(0xCEBD,),limit=5000)
        rows.append([t,p.trace.elapsed,p.byte(A),p.byte(B),p.byte(B+1),p.byte(B+2),p.byte(B+0x38),
                     p.byte(B+0x3D),p.byte(0xA0D),p.byte(0xA55)])
    return rows


DEST = dash.DEST.parent/"p01-neons-invisible-satellite"
FIRST,LAST = 483,563
CONTACT = 530
POINTS = (0x01C2A5,0x08D79A,0x08D865,0x08DAD4,0x08DB31,0x08DB67,0x08DB6D,0x01C2A9)


class Observe(route.Workers):
    """Passive observer. Preserve the scheduler's callback list and unmodified CPU state."""
    def append(self,pc):
        p = self.p
        t = p.display
        if FIRST<=t<=LAST:
            if pc in (0xCEA4,0xCEA8,0xCEBD,0xCF10,0xCF26,0xCF49):
                p.phases.setdefault(t,{})[pc] = self.elapsed
            if pc in (0x01C2A5,0x01C2A9) and p.d==D:
                p.search.setdefault(t,[]).append(self.elapsed)
            if t==CONTACT and p.d==D and pc in POINTS:
                if pc==0x01C2A5:
                    require((p.m,p.ix,p.db,p.word(D+5),p.word(D+8),p.word(D+32),p.byte(D+14),p.byte(D+39))==
                            (8,16,6,929,848,0xC2E0,1,1), "Wrong support")
                    require((p.byte(B+1),p.byte(B+2),p.byte(B+14),p.byte(B+48),p.byte(B+56))==
                            (10,1,0,0,24), "Changed satellite entry")
                p.marks.append([f"{pc:06X}",self.elapsed-p.search[t][0],p.x])
            if t==532 and p.d==B and pc==0x2AC417:
                require(p.db==0x7F and p.a==0xFFFF and p.word(B+0x39)+p.y==0xB858, "Drain marker")
                p.restart=True
        super().append(pc)


def independent(image):
    require(asm.read(image,0x06F3A8,2)==bytes((254,0)) and asm.read(image,0x06F4BF,1)==bytes((10,)),
            "Wrong weapon damage table")
    require(asm.read(image,0x06C2E0,4)==bytes((0,222,6,15)) and
            asm.read(image,0x06BA51,4)==bytes((0,0,8,8)), "Hitbox change")
    results = {}
    for k,settings in (("contact",{}),("mask",dict(mask=1)),("hidden",dict(admit=0)),("draw",dict(visible=129)),
                       ("omit",dict(first=0)),("both",dict(order=True)),("hp9",dict(hp=9)),("hp10",dict(hp=10)),
                       ("hp11",dict(hp=11)),("x943",dict(x=943)),("x944",dict(x=944)),
                       ("y837",dict(y=837)),("y838",dict(y=838))):
        results[k]=shape(attack(image,**settings))
    return dict(cases=results,live=advance(attack(image)),miss=advance(attack(image,admit=0)))


def digest(data):
    return sha256(json.dumps(data,separators=(",",":"),sort_keys=True).encode()).hexdigest()


def native(image,movie):
    p,phase,pc,offset,pads = route.start(image,movie,"MN")
    p.phases,p.search,p.marks,p.restart = {},{},[],False
    p.trace = Observe(p,None)
    rows = list(route.game.advance(p,phase,pc,offset,pads[:LAST-route.FIRST+1]))
    require(p.restart and len(rows)==LAST-route.FIRST+1, "Incomplete Moth continuation")
    return p,rows


def compare(base,root,rows):
    events,proof = route.full.paired(base,root,"MN")
    keep = [e for e in events if e["pc"] not in route.full.WEAPON]
    by_frame = route.moth.grouping(keep,route.full.END["MN"])
    ports = route.full.writes(base/"MN"/"normal","MN")
    requests = route.moth.transfer_rows(ports[1:],route.full.END["MN"])
    memory = (root/Path(route.full.live.MOVIES["MN"][1]).stem/"scene-memory.bin").read_bytes()
    count = 0
    for row in rows:
        t = row.phase.display
        route.game.compare(row,by_frame[t],requests[t],memory)
        count += len(row.schedule)
    return [len(rows),count,proof["callbacks"]]


def check_dash(build,low):
    """Recheck the previously published admission gap at the newer gameplay revision."""
    raw=[*documents(build,dash.SOURCES,revision=REVISION)]
    for t in range(508,530):
        mem=low[t-1]
        def active(first,count,stride):
            return sum(bool(mem[first+i*stride])<<i for i in range(count))
        held,edge,logic=word(low[t],0xA0E),word(low[t],0xA12),low[t][0x9CC]
        raw.append(" ".join(map(str,(t,b64encode(mem).decode(),held,edge,logic,
                                    active(0x1818,40,32),active(0x10d8,9,64)))))
    return [json.loads(v) for v in run_control(build,dash.PROGRAM,raw,x2_gameplay=True)]


def study(image,base,root,build):
    movie = base/"MN"/"normal"/"recording.bk2"
    require(route.full.live.digest(movie).upper()==route.full.live.reference("MN")["movie_sha256"].upper(),
            "Wrong private recording")
    p,rows = native(image,movie)
    proof = compare(base,root,rows)
    low = {r.phase.display:r.low for r in rows}
    require([t for t in range(FIRST,LAST+1) if t not in p.phases]==[484,491], "Different blocked visits")
    args = [(t,word(low[t-1],0x1E5D),word(low[t-1],0x1E60),int(t in p.phases)) for t in range(FIRST,LAST+1)]
    records = managed(build,args)
    for t,r in zip(range(FIRST,LAST+1),records,strict=True):
        require(r["t"]==t,"Managed visit order")
        for i,key in enumerate(("Core","A","B")):
            require(slot(low[t],0x10D8+64*i)==r[key], f"Managed state at {t} for {key}")
        require((r["contact"] is not None)==(t==CONTACT),"Unexpected impact")
    controls = independent(image)
    for row in controls["live"]:
        t,cost,*fields = row
        q = low[t]
        require([q[k] for k in (A,B,B+1,B+2,B+56,B+61,0xA0D,0xA55)]==fields, f"Isolated drain at {t}")
        require(p.phases[t][0xCEBD]-p.phases[t][0xCEA8]==cost, f"Isolated scan cost at {t}")
    for r in dash.read()["rows"]:
        times = p.phases[r["t"]]
        require(times[0xCEA8]-times[0xCEA4]==r["cost"] and times[0xCEBD]-times[0xCEA8]==r["weapon"],
                "Projected dash costs disagree with full replay")
    history=[]
    for t in range(527,LAST+1):
        q=low[t]
        times=p.phases[t]
        calls=p.search.get(t,[])
        require(len(calls)==(2 if t>=530 else 0),"Unexpected contact scan count")
        history.append([t,times[0xCEBD]-times[0xCEA8],calls[1]-calls[0] if calls else 0,
                        q[D],q[D+2],q[D+3],word(q,D+5),word(q,D+8),word(q,D+32),q[D+39],
                        q[B+1],q[B+2],q[B+56],q[B+61],q[0xA0D]])
    require([word(low[530],B+k) for k in (0x33,0x35)]==[934,814], "Native contact point")
    return dict(revision=REVISION,rom=asm.REVISIONS["X2"],observations=proof,managed=digest(records),
                dash=check_dash(build,low),
                contact=records[CONTACT-FIRST]["contact"],marks=p.marks,controls=controls,rows=history)


def check(data):
    require(data["revision"]==REVISION and data["rom"]==asm.REVISIONS["X2"],"Wrong build or ROM")
    require(data["observations"]==[375,13966,31396],"Unexpected full capture")
    require(data["contact"]==dict(X=934,Y=814,Dormant="Expected the ordered first charged arm shot.",
                                  Forced="Contact requires an impact handler."), "Unexpected planner outcome")
    prior = dash.read()
    dash.check(prior)
    require(data["dash"][0]==prior["managed"][0], "Changed pre-dash control")
    for ref,call in zip(prior["rows"],data["dash"][1:],strict=True):
        t = ref["t"]
        require(call["t"]==t, "Changed import order")
        if t in (525,526):
            require(call.get("Message")==dash.GUIDE[t-524] and call["reads"]==0, "Recovery guard")
            continue
        require(call.get("IntrinsicMasterCycles")==ref["cost"] and
                [call[k] for k in ("Mode","Substate","XRaw","YRaw")]==ref["atExit"][:4],
                f"Planner differs on {t}")
    cases = data["controls"]["cases"]
    require(cases["contact"]==cases["draw"]==cases["hp9"]==[13278,3,128,10,6,0,934,814],
            "Changed lethal satellite hit")
    require(cases["hp10"][:5]==[13294,3,128,10,6] and cases["hp11"]==[14336,3,129,10,8,1,934,814],
            "Damage boundary")
    require(cases["mask"][:3]==[5346,1,1] and cases["hidden"][:3]==[356,0,1],"Admission mask")
    for t,r in zip(range(527,LAST+1),data["rows"],strict=True):
        require(r[0]==t and r[-1]==int(t<549)+int(t<562),"Unexpected part count")
        cost = 0 if t<530 else 13278 if t==530 else 8416 if t<549 else 5328 if t<555 else 356
        require(r[2]==cost, f"Unexpected search cost {t}")
    for key,expiration in (("live",562),("miss",554)):
        for t,row in zip(range(531,LAST+1),data["controls"][key],strict=True):
            require(row[:1]==[t] and row[2:4]==[int(t<549),int(t<expiration)] and
                    row[-2:]==[sum(row[2:4])]*2, "Wrong retirement or counts")
            if key=="live":
                r=data["rows"][t-527]
                require(r[1]==row[1] and r[10:14]==row[4:8],"Integrated drain mismatch")
    require(digest(data)=="28b3b70479928815710c5570dae5e2efe176dbf40f4d1708860f02cf0995ebed","Changed receipt")


def read():
    return json.loads(DEST.with_suffix(".json").read_text(encoding="utf-8"))


def render(data):
    check(data)
    link = "https://github.com/sharivan/XSharp/blob/"+REVISION
    low = link+"/XSharpShared/Engine/Players/X2/"
    game = link+"/XSharp.Gameplay.X2/"
    count,callbacks,paired = data["observations"]
    table = []
    for t,weapons,search,_,mode,step,_,y,desc,hp,action,state,timer,cursor,parts in data["rows"]:
        if t in (528,529,530,531,532,533,548,549,554,555,557,561,562,563):
            table.append(f"| {t} | {mode:02X}/{step:02X} | {y} | {desc:04X} | {hp:02X} | "
                         f"{action:02X}/{state:02X} | {timer} | {cursor:02X} | {parts} | {weapons:,} | {search:,} |")
    return f"""# P01 · X2 USA · Neons, a hidden satellite breaks the support

**The second charged shot can hit after it disappears.** The right
satellite stops moving at (942, 814) on display 522. It breaks the
Hanged Reploid's support on 530 while its weapon slot is still active.
The hit restarts a 30-visit trail timer and delays slot retirement
from 554 to 562. The eight-point body survives. This explains the
next weapon difference after [the air dash](p01-neons-air-dash.md).

## Update to the player comparison

The earlier dash result applies to `{dash.REVISION[:9]}`. At `{REVISION[:9]}`
the [newer integrated check]({link}/docs/parity/x2-moth-interrupt-boundary.md#disk-boy-raises-the-shield-during-the-landing-exit)
reaches 514. The 515 landing marker belongs to the older body at `$0D98`.
The contact here involves a later spawn at `$0D58`.

Repeating the [planner]({game}X2PlayerDispatchWorkPlanner.cs#L116-L161)
on individual imported states with clear terrain gives the native
mode, substate, X/Y and intrinsic clocks for 509–524 and 527–529.
On 509 it reads nine tiles and charges 41,410 clocks. On 525 the
air dash guard still rejects the input before reading a tile. The
timer starts at zero and the CPU moves once more. On 526 the general
controls guard rejects `56/00` before the steered recovery. These are
independent calls. The intervening actor and weapon tasks still need
to agree before the integrated route can reach these displays.

## Which layer needs work

* At `{REVISION[:9]}` the [low-level controller]({low}X2ArmBusterControl.cs#L28-L34)
  already lets an invisible satellite in routine `0A` deal damage.
  From the core launch at (729, 795), feed the native pre-scroll
  camera and the two blocked visits, then explicitly call `Hit(true)`
  after the weapon update on 530. The [trail logic]({low}X2ArmBusterControl.cs#L175-L229)
  reproduces all **243 selected slot vectors** across 81 displays,
  including inactive slots. The [contact helper]({low}X2BusterControl.cs#L126-L140)
  agrees on (934, 814). This test supplies the lethal notification.
* The [airborne task]({game}X2AirborneBusterTask.cs#L144-L157)
  requires visible routine 2, state 0. On this route the first
  incompatible weapon state appears on 517, when
  the other satellite leaves visibility. In two direct calls to
  [`X2ContactBox.WeaponScan`]({game}X2ContactBox.cs#L32-L61)
  on 530, real submission flags give `{data["contact"]["Dormant"]}`
  Forcing both flags true gives `{data["contact"]["Forced"]}`
* Keep the occupied slots in address order through trail retirement.
  Submit graphics separately. Process geometry when the target is
  enabled and the weapon mask is zero. Notify the matching satellite
  after that pass. Use ten damage for this weapon and target type.
  [The earlier charged contact]({link}/docs/parity/x2-moth-interrupt-boundary.md#charged-release-and-two-lethal-contacts-30-december)
  uses eight damage on a different projectile.

## What reaches the receiver

The arm release on 483 allocates core `$10D8`, variant 2 at `$1118`
and variant 1 at `$1158`. Displays 484 and 491 are blocked. The first
satellite reaches X 925 with camera X 637 on 517. The core loses
visibility on 519 and retires on 521. The last satellite reaches
X 942 with camera X 654 on 522. Both satellites hit the exclusive
right cutoff X − camera X = 288. The camera keeps advancing, so the
stationary coordinates can later be inside the screen. The drain
routine keeps the visibility byte clear.

Slot `$0D58` receives event ID `11` on 527. Display 529 supplies the
visibility used on 530. With DBR `06` and D `0D58`, `$00:D211` clears
bit 7 of `+0E`, leaving `01`. The weapon scan uses the remaining value.
The support center is (929, 814) with half-size (6, 15). Both satellites
have half-size (8, 8). The first is at (925, 784), outside vertically
by seven pixels. The second has horizontal distance 13, within the
inclusive 14. Its overlap depth is 6 + 8 − 13 + 1 = 2. Subtracting
half from the receiver's right edge gives X 934. The deeper vertical
overlap selects the weapon's Y.

Selected instructions follow, using unheadered LoROM offsets. Values
with a dollar sign or in code spans are hexadecimal unless labeled.

| SNES | ROM | Operation and evidence |
|---|---|---|
| `01:BE9A` | `00BE9A` | `REP #$30 / LDA $0F / AND #$007F / TAX`. `LDA $38 / CLC / ADC $C308,X / STA $05` moves X from 928 to 929 before checking contacts. |
| `01:BEE4` | `00BEE4` | `LDA #$01 / STA $27 / LDA #$00 / JSR $C298`. Horizontal separation 119 reaches the one-point support scan. |
| `01:C298` | `00C298` | `REP #$30 / AND #$00FF / TAX / LDA $C2D8,X / STA $20`. Bank 06 words at `C2D8` and `C2DE` select `C2E0` for support and `C2FE` for body. `SEP #$20` restores A8, X/Y stay 16-bit. |
| `01:C2A5` | `00C2A5` | `JSL $08:D79A`. Health, receiver mask and previous visibility gate the search. `LDX #$10D8` starts nine slots of 64 bytes. `LDA $0000,X` and `LDA $0030,X` test occupancy and mask. The hidden `BA51` satellite qualifies. |
| `08:D7BB` | `0457BB` | `JSL $08:D865 / BCC` continues after the first miss. On carry set `JMP $DA9B`. The [overlap helper](../native-code/x2/x2-service-08d865.md) runs a third time for the contact point. |
| `08:DAB2` | `045AB2` | Type byte `+28 = 02` indexes `$06:F3A8`. Word `00FE` plus weapon ID `1D` gives `011B`. `LDA $F3A4,Y` reads `0A` from `$06:F4BF`. |
| `08:DB02` | `045B02` | `SBC $F3A4,Y / BMI $DB28`. One minus ten leaves `F7`. `STZ $27` clears health, `LDA #$06 / STA $0001,X` posts the lethal routine and `TSB $27` sets the hit bit. |
| `08:DB5D` | `045B5D` | `JSL $08:E191` [computes impact](../native-code/x2/x2-shared-08e191.md). `REP #$20` and `STA $0033,X / STA $0035,X` copy the two words to `$118B/$118D`. |
| `01:BF1F` | `00BF1F` | The nonzero result selects action 04 and clears step. On 531 `$BF71` loads `C2FE`, `$C2AC` clears linked slot `$1858` and `+36`, then `$BF81` restores health 8 and step 02. |
| `2A:C2FA` | `1542FA` | With D `1158` and 8-bit A/X/Y, `LDX $01 / JMP ($C2FF,X)` selects `C399` for routine 06 and `C402` for 0A. |
| `2A:C399` | `154399` | On 531 `LDA #$02 / STA $01 / STZ $30` resumes. `LDA $0E` sees zero and immediately replaces routine with 0A and step with 00. No decrement. |
| `2A:C402` | `154402` | On 532 `INC $02 / LDA #$1E / STA $38`. With DBR temporarily 7F and A16, `LDY $3D / LDA #$FFFF / STA ($39),Y` marks `$7F:B858`. Later visits add 8 to byte `+3D` then `DEC $38`. |

## Timing and controls

All visit numbers are displays. The table uses hexadecimal for modes,
descriptor, HP, routine and cursor. Counts and clocks are decimal.
Weapons covers `$00:CEA8..CEBD`. Search is the nested `$01:C2A5..C2A9`
interval of the subsequent enemy pass, with zero for no call. Both
use intrinsic master clocks. The [receipt](p01-neons-invisible-satellite.json)
includes the complete 527–563 sequence. Each row records display,
both costs, receiver occupancy, action, step, X, Y, descriptor and HP,
then weapon routine, step, timer, cursor and active count. Each
`marks` entry records PC, clocks since `01:C2A5` and register X.
The synthetic case vectors record cost, overlap calls, receiver HP,
both routines, mask and impact X/Y. The drain vectors record display,
cost, both occupancies, routine, step, timer, cursor and both counts.

| Display | +02/03 | Y | +20 | +27 | $1158 +01/02 | Timer | Cursor | Parts | Weapons | Search |
|---:|---|---:|---|---|---|---:|---|---:|---:|---:|
{chr(10).join(table)}

* Removing the first satellite takes 3,106 clocks off the 13,278-clock
  hit. When both overlap, the lower slot takes the notification.
  Changing only satellite visibility to `81` leaves the original result
  intact. A nonzero mask on the second satellite prevents the hit.
  Hiding the receiver cuts search to 356.
* Synthetic support health 9, 10 and 11 yields overkill, exact depletion
  and a surviving point. The last case returns `81` and posts routine 08
  with mask 01. The axis tests still hit at X 943 or Y 837 and miss one
  pixel farther out. These are controlled changes to private RAM.
* With the hit removed, the remaining timer is 24 after 530, hence
  retirement on 554. With the hit, the timer restarts on 532 and
  expires on 562. The other slot always retires on 549. The isolated
  weapon pass reproduces the full replay's 33 costs and both counters
  `+35/+7D` on every visit from 531 through 563.

## Reproduction and scope

Start the [complete route](p01-moth-full.md) at the private recording's
initial state and retain the task clocks and high WRAM. From 189 through
563, all {count} low WRAM samples of 8,192 bytes, DMA requests and
{callbacks:,} ordinary callback records agree. The paired collection has
{paired:,} callbacks including weapon hooks over the longer recording.
The 42 player and weapon costs in the preceding dash report also agree
with this full replay. The managed comparison checks both assemblies,
their symbols and fourteen distinct source documents at `{REVISION[:9]}`.
The Release .NET 9 build uses the base XSharp reference from `ce0f310a6`.
Each live vector compares occupancy, routine, step, raw X/Y, signed VX/VY,
visibility, mask, pattern index, timer and cursor. An empty slot compares
only occupancy. Rendering, live engine scheduling and other games remain
outside this comparison.

Run `python -B tools/parity/native_x2_neons_impact.py --verify` offline
or append `--rom` for the synthetic cases with `XSHARP_TEST_ROM_X2`.
Run `python -B -m unittest discover -s tools/parity -p test_x2_neons_impact.py`.
To replay the recording, append `--private PATH --reference-dir PATH --build PATH`
with the same private captures as [the dash control](p01-neons-air-dash.md)
and the newer gameplay build at `{REVISION[:9]}`.
Switch `--verify` to `--write` for regeneration. Keep all recordings,
states, assemblies and memory dumps outside Git.
"""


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
            require(independent(asm.load_game("X2"))==data["controls"], "Changed CPU controls")
    body = render(data)
    for ext,text in ((".md",body),(".json",json.dumps(data,sort_keys=True,indent=2)+"\n")):
        path = DEST.with_suffix(ext)
        if args.write:
            path.write_text(text,encoding="utf-8")
        else:
            require(path.read_text(encoding="utf-8")==text, "Stale "+path.name)
    print(f"X2 Neons satellite 483–563 verified. CPU {bool(args.rom or args.private)}, full replay {bool(args.private)}.")


if __name__ == "__main__":
    main()

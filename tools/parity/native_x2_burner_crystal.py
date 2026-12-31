"""P01. Measure ordinary Crystal Hunter visits and the shield and body contact branches."""
import argparse
from base64 import b64encode
from collections import Counter
from hashlib import sha256
import json
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import documents
from native_x2_burner_recovery import compare, inputs
from native_x2_neons_impact import REVISION, Probe, Trace, asm, dash, digest, require, route, word
from native_x2_neons_dash import P, span
from native_x2_neons_reploid import material
from test_x2_bank01_pickups import foreground


DEST = dash.DEST.parent/"p01-burner-crystal"
FIRST,LAST = 401,506
W,D,S = 0x10D8,0x0D18,0x0DD8
MILE = (0xCEA4,0xCEA8,0xCEBD,0xCF1A,0xCF1E)
TRACE = (0x058C90,0x058C94,0x058EE3,0x058EE7,0x08DB0D,0x08DB11,0x08D79A,0x08D865,0x08DA9B,0x08DAAF,0x08DAC3,0x08DAE7,0x08DB01,0x08DB05,
       0x08DB09,0x08DB19,0x08DB31,0x08DB38,0x018D1C,0x018D8E,0x018DAE,0x018DD4,0x018DE3,
       0x018E1E,0x018E38,0x018E6A,0x018EA1,0x018EFC,0x018F6D,0x018FA0,0x018FB1,0x018F14,0x018F77)

def actor(p,k):
    return bytes(p.byte(k+i) for i in range(64))

class Observer(route.Workers):
    def append(self,pc):
        p = self.p
        t = p.display
        if FIRST<=t<=LAST:
            if pc in MILE:
                p.marks[t,pc]=(self.elapsed,span(p,P),actor(p,W),actor(p,D),actor(p,S),p.word(0x1e5d),p.word(0x1e60))
            if pc in TRACE and (p.d==W or (p.d in (D,S) and t in (401,402,419))):
                v=(pc,self.elapsed,p.d,p.a,p.x,p.y,p.db,p.p)
                if pc in (0x058C94,0x058EE7):
                    v=v+(actor(p,W),actor(p,p.d))
                p.probes.setdefault(t,[]).append(v)
        super().append(pc)

def follow(image,movie):
    p,phase,pc,offset,pads=route.start(image,movie,"MB")
    p.probes,p.marks={},{}
    p.trace=Observer(p,None)
    rows=list(route.game.advance(p,phase,pc,offset,pads[:LAST-route.FIRST+1]))
    return p,rows

class ContactTrace(Trace):
    def clear(self):
        super().clear()
        self.visits = []

    def append(self,pc):
        if pc in TRACE:
            self.visits.append([pc,self.elapsed])
        super().append(pc)


def hit(image,*,shield=True,wx=None,wy=None,hp=None,mask=0,draw=129,admit=1,px=None):
    R = S if shield else D
    q = Probe(image,db=6,d=R)
    q.trace=ContactTrace(q)
    if wx is None:wx=694 if shield else 725
    if wy is None:wy=912 if shield else 908
    if hp is None:hp=1 if shield else 16
    for i,v in ((0,1),(1,2),(2,0 if shield else 2),(3,0 if shield else 6),
                (10,74 if shield else 73),(14,admit),(17,47),(39,hp),(40,12 if shield else 1),(48,0)):
        q.put(R+i,v)
    for i,v in ((5,720),(8,896),(32,0xd5e1 if shield else 0xd5d7)):
        q.put(R+i,v,2)
    for i,v in ((0,1),(1,2),(4,64),(7,16),(10,7),(14,draw),(17,102),(19,15 if shield else 16),(23,3),(48,mask)):
        q.put(W+i,v)
    for i,v in ((5,wx),(8,wy),(20,0xba6c),(26,832),(28,65520 if shield else 0),(32,0xb694)):
        q.put(W+i,v,2)
    for i in (0x35,0xaa):q.put(0x09d8+i,1)
    q.put(0x09dd,(658 if shield else 696)if px is None else px,2)
    site = 0x058ee3 if shield else 0x058c90
    q.run(site,stop=(site+4,),limit=4000)
    return q


def result(q):
    return [q.trace.elapsed,q.a&255,q.byte(q.d+39),q.byte(W+1),q.byte(W+2),q.byte(W+48),q.word(W+56)]


def contacts(image):
    return {name:result(hit(image,**args))for name,args in (
          ("shield",{}),("oneOutside",dict(wx=691)),("edge",dict(wx=692)),("below",dict(wy=919)),
          ("hidden",dict(draw=0)),("masked",dict(mask=1)),("disabled",dict(admit=0)),
          ("twoHp",dict(hp=2)),("body",dict(shield=False)),("bodyOne",dict(shield=False,hp=1)),
          ("farBody",dict(shield=False,px=0)),("bodyMasked",dict(shield=False,mask=1)),("zero",dict(shield=False,hp=0)))}

def positioned(image,px,width):
    """Call the body contact request with one changed caller width."""
    q = Probe(image,db=6,d=D,a=0x20,ix=width,x=0xD8,y=0x6D)
    q.trace = Trace(q)
    q.put(D+5,720,2)
    q.put(P+5,px,2)
    q.run(0x08DB0D,stop=(0x08DB11,),limit=300)
    require(q.ix==width and q.m==8 and q.s==0x1FF, "Cue width or stack leak")
    s = q.trace.start
    return [q.trace.elapsed,s[0x851F]-s[0x851E],s[0x8520]-s[0x851F],s[0x8566]-s[0x8565],s[0x8567]-s[0x8566]]


def controls(image):
    cases = contacts(image)
    cases["widths"] = [[px,positioned(image,px,8),positioned(image,px,16)]
                       for px in (696,466,467,720,721,974,975)]
    return cases


SOURCES = tuple("XSharpShared/Engine/Players/X2/"+n+".cs"for n in (
    "X2CrystalHunterControl","X2CrystalHunterCollision","X2SolidCollision","X2CrystalHunterData.g","NativeAnimation"))+(
    "XSharpShared/Engine/Collision/SnesSlopeSurface.cs","XSharp.Gameplay.X2/X2ContactBox.cs",
    "XSharp.Gameplay.X2/X2MainActorWorkPlanner.cs",
    "XSharp.Gameplay.X2/X2AirborneBusterTask.cs","XSharp.Gameplay.X2/X2DiskBoyGuardWork.cs",
    "XSharp/Engine/Entities/Weapons/X2CrystalHunterWeapon.cs")
PROGRAM=dash.PROGRAM.split("while(Console.ReadLine()")[0].replace("using System.Text.Json;","""using System.Text.Json;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;""")+r'''
var terrain=new Floor(Convert.FromBase64String(Console.ReadLine()));
var shot=new X2CrystalHunterControl();
Vector Position(int x,int y)=>new(FixedSingle.FromSubpixels(x),FixedSingle.FromSubpixels(y));
while(Console.ReadLine() is string line)
{
    int[] a=Array.ConvertAll(line.Split(' '),int.Parse);
    int t=a[0];
    object scan=null;
    bool wasSolid=shot.Solid;
    if(t is 401 or 419)shot.Begin(Position(a[3],a[4]),true);
    else if(shot.Alive)
    {
        if(t==420) shot.Capture(Position(a[5],a[6]));
        shot.Step(terrain,a[1],a[2]);
    }
    var v=shot.Snapshot;
    if(t is 402 or 419)
    {
        bool shield=t==402;
        var weapon=new X2ArmFlightActor(0x10d8,0,0,v.X,v.Y,v.Vx,v.NativeVy,0,v.Remaining,v.Image,0x66,0,v.Visible)
            { Group=0x10 };
        var receiver=shield?new X2ContactBox(720,896,-15,1,5,13,false):new X2ContactBox(720,896,-1,2,9,16,false);
        try
        {
            int work=receiver.WeaponScan(true,[weapon],out bool depleted);
            scan=new {work,depleted};
        }
        catch(NotSupportedException e){scan=new {e.Message};}
        if(shield)shot.ScheduleImpact();
    }
    var push=shot.Solid?X2CrystalHunterCollision.PlayerContact(a[7]-(v.X>>8),a[8]-(v.Y>>8),a[9]==0xB045):default;
    int[] fields=[v.Alive?1:0,v.Visible?1:0,v.X,v.Y,v.Vx,v.NativeVy,v.Contact,v.Expiry,v.Image,v.Script,v.Remaining];
    int[] positions=[696,466,467,720,721,974,975];
    var cue=t==419?Array.ConvertAll(positions, px=>X2MainActorWorkPlanner.PositionedCue(720,(ushort)px)):null;
    int cost=a[10];
    int delta=cost==0?0:X2MainActorWorkPlanner.BetweenPlayerCalls([cost])-X2MainActorWorkPlanner.BetweenPlayerCalls();
    Console.WriteLine(JsonSerializer.Serialize(new {t,cue,delta,fields,phase=v.Phase.ToString(),terrain.Count,scan,apply=wasSolid&&shot.Solid,
        side=push.Side.ToString(),push.X,push.Y}));
}

sealed class Floor(byte[] grid) : IX2CrystalHunterTerrain
{
    public int Count;
    public X2CrystalContact Probe(Vector v)
    {
        Count++;
        return X2CrystalHunterCollision.Terrain(v,false,(x,y)=>
        {
            int i=(x-672)>>4,j=(y-864)>>4;
            if((uint)i>=6 || (uint)j>=6)throw new InvalidDataException($"Tile {x} {y}");
            return (CollisionData)grid[6*j+i];
        });
    }
}
'''

def managed(image,build,p):
    q=foreground(image,1)
    table=bytes(material(q,672+16*i,864+16*j)for j in range(6) for i in range(6))
    raw=[*documents(build,SOURCES,revision=REVISION),b64encode(table).decode()]
    for t in range(FIRST,LAST+1):
        a,v,slot,_,_,cx,cy=p.marks[t,0xcea8]
        b,_,w,r,*_=p.marks[t,0xcebd]
        raw.append(' '.join(map(str,(t,cx,cy,word(w,5)*256+w[4],word(w,8)*256+w[7],word(r,5)*256+r[4],
                      word(r,8)*256+r[7],word(v,5),word(v,8),word(v,32),b-a-2862 if slot[0] else 0))))
    return [json.loads(v)for v in run_control(build,PROGRAM,raw,x2_gameplay=True)]



def prove(image,p,low):
    """Independent calls from the preceding low-memory frame to the returns after player and weapon work."""
    evidence = sha256()
    q = dash.initialize(image,low[FIRST-1])
    for t in range(FIRST,LAST+1):
        a,b,c = (p.marks[t,k] for k in MILE[:3])
        q._ram.update(enumerate(low[t-1],0x7E0000))
        q.s,q.a,q.x,q.y = 0x136,0,0,0
        q._status(0x36)
        early = dash.dispatch(q,word(a[1],0x36))
        require(span(q,P)==b[1] and actor(q,W)==b[2] and early==b[0]-a[0], f"Player return {t}")
        q.run(0xCEA8,stop=(0xCEBD,),limit=6000)
        require((span(q,P),actor(q,W),actor(q,D),actor(q,S))==c[1:5] and q.trace.elapsed==c[0]-b[0],
                f"Weapon return {t}")
        require(q.trace.start.get(0x018D1C)==(776 if b[2][0] else None), f"Weapon dispatch {t}")
        evidence.update(b[1]+b[2]+b"".join(c[1:5]))
    return evidence.hexdigest()


def receivers(image,p):
    results = []
    for t,k in ((401,D),(401,S),(402,D),(402,S),(419,D)):
        _,v,w,*_ = p.marks[t,0xCEBD]
        site = 0x058EE3 if k==S else 0x058C90
        z = [x for x in p.probes[t] if x[2]==k]
        origin = next(x[1] for x in z if x[0]==site)
        ret = next(x for x in z if x[0]==site+4)
        steps = [[pc,clk-origin] for pc,clk,*_ in z if origin<=clk<ret[1]]
        require(next(x[6:8] for x in z if x[0]==site)==(6,0x36) and ret[7]&0x30==0x30,
                f"Receiver entry and exit widths {t}")
        response = [ret[1]-origin,ret[3]&255,ret[9][39],ret[8][1],ret[8][2],ret[8][48],word(ret[8],56)]
        wx,wy = word(w,5),word(w,8)
        q = hit(image,shield=k==S,wx=wx,wy=wy,px=word(v,5))
        require(q.trace.visits==steps and result(q)==response, f"Receiver {k:04X} frame {t}")
        lookups = [[x[5],x[6],x[7],x[3]&255] for x in z if x[0]==0x08DB01]
        results.append(dict(t=t,receiver=k,x=wx,y=wy,steps=steps,response=response,lookup=lookups))
    return results


def signed(slot,n):
    return (word(slot,n)^0x8000)-0x8000


def describe(p,records):
    require([r["t"] for r in records]==list(range(FIRST,LAST+1)), "Control order")
    groups = Counter()
    visits = []
    for r in records:
        t = r["t"]
        a,b,c,d,e = (p.marks[t,k] for k in MILE[:5])
        _,v,w,*_ = c
        sites = [x[0] for x in p.probes.get(t,()) if x[2]==W]
        require((0x018DAE in sites)==(t==403) and (0x018DE3 in sites)==(t==506)
                and (0x018E1E in sites)==(t==420) and (0x018E6A in sites)==(421<=t<=438)
                and (0x018F77 in sites)==(t>=439), f"Weapon path {t}")
        fields = [w[0],int(bool(w[14])),word(w,5)*256+w[4],word(w,8)*256+w[7],
                  signed(w,26),signed(w,28),w[0x2B],w[0x3A],w[23]&127,word(w,20),w[19]]
        require(fields[:10]==r["fields"][:10], f"Weapon fields {t}")
        require((fields[10],r["fields"][10])==(39,40) if t==506 else fields[10]==r["fields"][10],
                f"Script countdown {t}")
        push = (r["X"],r["Y"]) if r["apply"] else (0,0)
        require(push==(word(v,5)-word(b[1],5),word(v,8)-word(b[1],8)) and b[1][7]==v[7], f"Contact {t}")
        require(r["side"]==("DOWN" if 438<=t<=443 else "NONE"), f"Overlap {t}")
        require(r["apply"]==(439<=t<=505), f"Solid gate {t}")
        require(r["scan"]==({"Message":"Expected the ordered first charged arm shot."} if t in (402,419) else None),
                f"Unexpected arm adapter {t}")
        pool = c[0]-b[0]
        work = pool-2862 if b[2][0] else 0
        require(pool==2462 if not b[2][0] else work>0, f"Empty scan {t}")
        require(r["delta"]==pool-2462, f"Planner slot increment {t}")
        groups[work] += 1
        visits.append([t,b[0]-a[0],pool,work,e[0]-d[0],w[0],w[1],w[2],w[14],w[19],r["fields"][10],
                       v[0x35],v[0xAA],v[0x2C],w[0x2C],word(b[1],5),word(b[1],8),word(v,8),
                       signed(v,28),v[7],r["Y"],int(r["apply"]),r["Count"]])
    return visits,sorted([k,v] for k,v in groups.items())


def summarize(image,p,low,observations,records):
    visits,groups = describe(p,records)
    cases = controls(image)
    require(records[419-FIRST]["cue"]==[x[1][0] for x in cases["widths"]], "PositionedCue baseline")
    return dict(rom=asm.REVISIONS["X2"],revision=REVISION,observations=observations,
                state=prove(image,p,low),managed=digest(records),controls=cases,
                receivers=receivers(image,p),rows=visits,groups=groups)


def study(image,base,root,build):
    movie,_ = inputs(base)
    p,rows = follow(image,movie)
    observations = compare(base,root,rows)
    low = {r.phase.display:r.low for r in rows}
    records = managed(image,build,p)
    return summarize(image,p,low,observations,records)


def check(data):
    require(data["rom"]==asm.REVISIONS["X2"] and data["revision"]==REVISION, "Wrong revisions")
    require(data["observations"]==[318,9284,24357], "Incomplete Burner replay")
    for t,r in zip(range(FIRST,LAST+1),data["rows"],strict=True):
        occupied = t<=403 or t>=419
        live = int(t<=402 or 419<=t<=505)
        require(len(r)==23 and r[0]==t and r[2]==2462+400*occupied+r[3], f"Slot cost {t}")
        require(r[5]==r[12]==live and r[11]==int(live and t<438), f"Counts {t}")
        require(r[8]==(129 if live and t!=505 else 0), f"Draw gate {t}")
        require(r[9]-r[10]==(-1 if t==506 else 0), f"Animation remainder {t}")
        require(r[13]==(196 if 439<=t<=443 else 0) and r[21]==int(439<=t<=505), f"Solid gate {t}")
        require(r[17]-r[16]==r[20]*r[21] and r[22]==min(18,max(0,t-420)), f"Correction {t}")
    require(data["groups"]==sorted([k,v] for k,v in Counter(r[3] for r in data["rows"]).items()),
            "Changed handler inventory")
    for px,a,b in data["controls"]["widths"]:
        require(a[1:]==[22,22,28,28] and b[1:]==[30,30,36,36] and b[0]-a[0]==32,
                f"Stack widths {px}")
    require(digest(data)=="f35878cbb20ef6b41a32b16113e7c061040feae7da0d9a746f4a9150adf94162", "Changed Crystal Hunter evidence")


def render(data):
    check(data)
    repo = "https://github.com/sharivan/XSharp/blob/"+REVISION+"/"
    src = repo+"XSharp.Gameplay.X2/"
    keep = (401,402,403,404,418,419,420,421,428,431,437,438,439,440,441,442,443,444,446,449,504,505,506)
    table = []
    for r in data["rows"]:
        if r[0] in keep:
            table.append(f"| {r[0]} | {r[0]-188} | {r[2]:,} | {r[3]:,} | `{r[6]:02X}/{r[7]:02X}` "
                         f"| {r[11]} / {r[12]} | `{r[8]:02X}` | `{r[13]:02X}/{r[14]:02X}` | {r[17]-r[16]} |")
    samples = "\n".join(table)
    return f"""# P01 · X2 USA · Ordinary Crystal Hunter in the Burner recording

**The shield and the body need different clocks.** The lethal hit at
402 takes 10,334 master clocks at the shield call site. The surviving
body at 419 takes 10,528, including 842 clocks for the positional
request. The [existing planner]({src}X2MainActorWorkPlanner.cs#L35-L41)
returns 810 for the same coordinates with byte indexes. Allow **32
more** when modeling this word-indexed caller.

This continues the [Burner release](p01-burner-recovery.md). It measures
the ordinary projectile, ID `07` in `$10D8`. The [weapon review](../x2-crystal-hunter/README.md)
already documents its fractions and geometry. The [annotated assembly](../native-code/x2/x2-crystal-hunter.md)
covers the branches and tables. Charged Crystal Hunter and the other
two games are outside this control.

## Contact work belongs to the receiver

The weapon pool runs before the enemies. The first three calls below
take the horizontal miss branch. On both hits the common scan calls
`$08:D865` twice, once before and once after the response.
The [receipt](p01-burner-crystal.json) preserves the ordered visits
and clock offsets, including that second test. Each cost includes the
call to `$08:D79A` and return to the following bank-05 instruction.

| Display | Receiver D | Shot X,Y | Master clocks | A low | HP byte after | Weapon routine |
|---:|---|---|---:|---|---|---|
| 401 | `0D18` body | 691, 912 | 4,568 | `00` | `10` | `02` |
| 401 | `0DD8` shield | 691, 912 | 4,568 | `00` | `01` | `02` |
| 402 | `0D18` body | 694, 912 | 4,568 | `00` | `10` | `02` |
| 402 | `0DD8` shield | 694, 912 | 10,334 | `FF` | `80` | `06` |
| 419 | `0D18` body | 725, 908 | 10,528 | `01` | `8F` | `08` |

The receiver enters with DB `06`, byte A and byte indexes. At
`$08:D79A`, `REP #$50` widens indexes and clears V. On contact
`$08:DAAF` stores D in weapon `+38` with A16. At `$08:DB01` A is
a byte again and X still holds `10D8`. The shield's Y `0234` reads
`$06:F5D8` and the body's Y `006D` reads `$06:F411`. Both subtract
one. A zero or negative result sets weapon routine `06`. A survivor
sets `08/00` and increments weapon `+30`. Receiver `+27` gains bit
7 on either accepted branch.

A stripped receiver and one weapon reproduce the five ordered traces
at the recorded coordinates. Moving the shield probe from X 691 to
692 crosses the inclusive edge. Clearing weapon `+0E` still permits
the hit. Setting `+30` to one costs 2,240 and skips it. Clearing
receiver `+0E` returns in 356. A two-HP shield takes 11,358 and
survives. A one-HP body takes 9,504 and dies. The 1,024-clock
difference in either comparison isolates the survival branch at
fixed geometry and player position.

## Account for index width only where it changes

On 419 the call at `$08:DB0D` starts 4,644 clocks after `$05:8C90`.
Execution resumes at `$08:DB11` at 5,486. The CPU issues request
`20` with D `0D18`, DB `06`, M8 and X16. The following short
sequence explains the full 32 clocks. It measures CPU work only.

| Bus | File offset | Operation | X8 | X16 |
|---|---|---|---:|---:|
| `00:851E` | `00051E` | `PHX` saves caller X | 22 | 30 |
| `00:851F` | `00051F` | `PHY` saves caller Y | 22 | 30 |
| `00:8565` | `000565` | `PLY` after `PLP` restores width | 28 | 36 |
| `00:8566` | `000566` | `PLX` before `RTL` | 28 | 36 |

With receiver X 720, byte-index probes at player X 696, 466, 467,
720, 721, 974 and 975 give 810, 828, 810, 810, 828, 828 and 868.
The managed helper matches all seven. The word-index calls each
cost 32 more. The correction belongs at the word-index call or an
explicit width option. A global change would disturb byte-index
paths. No audio or mixing result is inferred.

## Weapon slots and contact timing

Intrinsic clocks exclude refresh, transfer stalls and interrupts.
The interval `$00:CEA8..CEBD` costs 2,462 when empty. A single
occupied slot adds 400 and its handler. The [planner]({src}X2MainActorWorkPlanner.cs#L20-L33)
reproduces every occupied-slot increment when supplied the measured
handler, including the two visits that retire the slot. Across the
106 displays there are 91 entries, 89 live returns, 16 distinct
positive costs and 896,590 handler clocks. The entire interval
totals 1,193,962. Receiver work above belongs to a later scan.

The table gives display and call number relative to the first native
display 189. State is weapon `+01/+02` after the pool. Counts are
player `+35/+AA`. Draw is weapon `+0E`. Contact shows player and
weapon `+2C`. ΔY is the applied integer correction to the player.

| Display | Call | Pool | Handler | State | Counts | Draw | Contact | ΔY |
|---:|---:|---:|---:|---|---|---|---|---:|
{samples}

On 438 formation releases the outgoing count. Overlap alone would
project a two-pixel correction, but the crystal was still forming
at entry. [The host]({repo}XSharp/Engine/Entities/Weapons/X2CrystalHunterWeapon.cs#L92-L106)
requires solidity both before and after the visit. On 439 the real
push changes Y 857 to 856 while retaining fraction 147 and native
VY +147. Contact `C4` persists through 443. At 444 X reaches 743
and clears it. The crystal loses visibility on 505. On 506
`$01:8DD4` still calls the settled substate before `$01:8DE3`
removes the actor and releases the total count. The native slot
retains countdown 39. [The control]({repo}XSharpShared/Engine/Players/X2/X2CrystalHunterControl.cs#L69-L86)
returns early and retains 40. Both actors are inactive. No visible
effect of that residual difference was established.

## Reproduction and limits

Headerless LoROM offsets are `028C90` and `028EE3` for the body
and shield calls, `04579A` for the common scan, `045AAF` for the
target pointer and `045B0D` for the request. The response bytes are
at `0375D8` and `037411`. Weapon dispatch `$01:8D1C` is at `008D1C`,
the capture substate call `$01:8DD6` at `008DD6` and cleanup
`$01:8DE3` at `008DE3`. The pool interval starts at `004EA8`.

The paired reference contains 24,357 callbacks. Through display
506 the native replay agrees at 318 low-WRAM samples of 8 KiB,
9,284 common callbacks and the transfer requests. Independent
replays from each preceding observation and mapped input match
both call costs and 67,840 bytes over 106 displays. The player and
weapon contribute 192 and 64 bytes at each return. The second
return also covers both 64-byte receiver records.

At `{REVISION[:9]}`, 11 source documents are checked against
portable symbols. The gameplay and shared assemblies use a
`ce0f310a6` base with the same checked host source. The independent
managed control takes the two shot origins, target at attachment,
camera, player geometry and ROM terrain as inputs. It supplies
impact after 402 and capture on 420. All 89 live snapshots agree
on alive, visible, X, Y, VX, native VY, contact, expiry, image,
script and countdown. Passing a group `10` stand-in to the
[arm-specific scan]({src}X2ContactBox.cs#L31-L61) rejects it at
both hits. This diagnostic marks a limit of that timing adapter.
The test does not execute the full host or verify the displayed
image. A managed planner that derives the handler costs from its
own state and reproduces these two receiver decisions remains
to be checked.

Rows store display, player/pool/handler/late clocks, occupancy,
routine, substate, draw, native and managed countdown, outgoing
and total counts, player and weapon contact, input X/Y, corrected
Y, native VY, Y fraction, projected Y correction, solid gate and
cumulative terrain probes. Receiver responses store clocks, A low,
HP byte, routine, substate, mask and target. Lookup rows give
Y, DB, P and A low before `SEC`. Width controls give player X,
then total and four stack costs for each width.

```sh
cd tools/parity
python -B native_x2_burner_crystal.py --verify
python -B -m unittest test_x2_burner_crystal
python -B native_x2_burner_crystal.py --verify --rom
python -B native_x2_burner_crystal.py --verify --private "$PAIRED" \\
  --reference-dir "$LOW_SERIES" --build "$TRUSTED_BUILD"
```

Use the approved local `XSHARP_TEST_ROM_X2`, paired Moth captures,
independent low-memory references and a trusted Release build
with portable symbols. Use `--write` with all private arguments to
regenerate. Keep all recordings, images and raw memory private.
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
    print(f"X2 ordinary Crystal Hunter 401–506 verified. CPU {bool(args.rom or args.private)}, full replay {bool(args.private)}.")


if __name__ == "__main__":
    main()

"""P01. Separate Neons player, late terrain, charge and three wall kicks."""
import argparse
from base64 import b64encode
import json
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import documents
from native_x2_neons_dash import P, Trace, dispatch, initialize, span
from native_x2_neons_impact import REVISION, asm, compare, dash, digest, require, route, word
from native_x2_neons_reploid import material
from test_x2_bank01_pickups import foreground


DEST = dash.DEST.parent/"p01-neons-wall"
FIRST, LAST = 530, 603
MARKS = (0xCEA4,0x089428,0x08946D,0x089470,0x08947B,0x089602,0x089605,0x08947E,0x0894C5,
         0xCEA8,0xCEBD,0xCF10,0xCF1A,0x08C314,0xCF1E,0xCF26)
FLASH = (540,562,590)


SOURCES=dash.SOURCES+("XSharp.Gameplay.X2/X2LatePlayerWorkPlanner.cs","XSharp.Gameplay.X2/X2PlayerAnimationClock.cs",
    "XSharp.Gameplay.X2/X2GraphicsTransferQueue.cs","XSharp/Engine/Players/X3BusterChargeControl.cs",
    "XSharp/Engine/Players/SnesBusterChargeControl.cs","XSharpShared/Engine/Players/SnesChargePalette.cs")
PROGRAM=dash.PROGRAM.split("while(Console.ReadLine()")[0]+r'''
XSharp.Engine.Players.X2BusterChargeControl charge=null;
byte[] table=Convert.FromBase64String(Console.ReadLine());
byte Tile(ushort x,ushort y)
{
    int k=(x-704)>>4,h=(y-624)>>4;
    if((uint)k>=12 || (uint)h>=14) throw new InvalidDataException($"Tile {x} {y}");
    return table[12*h+k];
}
while(Console.ReadLine() is string line)
{
    var f=line.Split(' ');
    int t=int.Parse(f[0]);
    byte[] bytes=Convert.FromBase64String(f[1]);
    var loader=X2NormalGameplayClock.FromInitialState(new(),new(),new(),bytes,[0x40,0x80,0x20,8,4,1]);
    var player=loader.Player;
    var input=new X2PlayerDispatchInput(ushort.Parse(f[2]),ushort.Parse(f[3]),
        byte.Parse(f[4]),ulong.Parse(f[5]),ushort.Parse(f[6]),WeaponSlots:ushort.Parse(f[7]));
    var v=Convert.FromBase64String(f[8]);
    ushort W(int n) => (ushort)(v[n]|(v[n+1]<<8));
    byte B(int n)=>bytes[0x9d8+n];
    var state=new XSharp.Engine.Players.SnesBusterChargeControl.State(
        B(0x57),B(0x58),B(0x5b),B(0x5a),B(0x82),B(0x8e),B(0x8f));
    if(charge==null)
    {
        charge=new();
        charge.Restore(state);
    }
    if(charge.Snapshot!=state) throw new InvalidDataException($"Charge drift on {t}");
    charge.Step((input.Held&0x4000)!=0,(input.Pressed&0x4000)!=0,B(0x7d)!=0,false,true);
    var c=charge.Snapshot;
    int[] after=[c.Counter,c.Phase,c.PaletteLevel,c.PaletteTimer,c.PaletteIndex,c.FirstStored,c.SecondStored];
    object Measure(bool project, bool clear=false, bool charging=false)
    {
        try
        {
            var source=project?player with { Shot=default, Arm=default } : player;
            var pad=project?input with { Held=(ushort)(input.Held & ~0x4000) } : input;
            if(clear) source=source with { Contacts2B=0 };
            X2PlayerDispatchWork result;
            if(charging)
            {
                var part=new XSharp.Engine.Players.X2BusterChargeControl();
                part.Restore(state);
                result=X2PlayerDispatchWorkPlanner.MeasureCharging(source,pad,Tile,part,new(),true);
                if(part.Snapshot!=c) throw new InvalidDataException($"Charge prediction on {t}");
            }
            else result=X2PlayerDispatchWorkPlanner.MeasureNormal(source,pad,Tile);
            var r=result.Player;
            int[] fields=[r.Mode,r.Substate,r.Motion.XRaw,r.Motion.YRaw,
                unchecked((ushort)r.Motion.VelocityX),unchecked((ushort)r.Motion.VelocityY),
                r.Timers.StepTime,r.Timers.WalkGrace,r.Wall.SlideDelay77,r.Wall.Probe81,
                r.Wall.DashWindow56,unchecked((ushort)r.Wall.SlideVelocity61),r.Motion.AirSpeed,
                r.Motion.GravityY,r.DashBoost55,r.Flags11,r.FallFlags87,r.Contacts2B,r.SideTile2D,r.Slope2E,
                r.Descriptor20];
            return new {result.IntrinsicMasterCycles,fields,result.WallKick};
        }
        catch(NotSupportedException e){return new {e.Message};}
    }
    object late;
    try
    {
        late=X2LatePlayerWorkPlanner.Measure(W(0x22),W(0x24),W(5),W(8),unchecked((short)W(28)),
            v[0x11],v[0x2f],v[0x64],W(0x20),Tile);
    }
    catch(NotSupportedException e){late=new {e.Message};}
    Console.WriteLine(JsonSerializer.Serialize(new {t,player.SecondArmInFlight,
        actual=Measure(false),project=Measure(true),late,after,
        contact=t is 536 or 561 ? Measure(true,true):null,charging=Measure(false,false,true)}));
}
'''


def synth(image,*,wall=True,contact=1,jump=True,parts=1,kind=0x3B,marker=64,slide=False,contact2=0,active=None,charged=None):
    p=dash.arm(image,0)
    p.d=0
    p.trace=Trace(p)
    p.put(0x1fd0,0x6b)
    dash.X2Bank08Player.terrain(p,[(160,ky,kind) for ky in (160,176,192,208)] if wall else [])
    held=0x4100|(0x8000 if jump else 0)
    for k,v in [(2,18 if slide else 8),(3,2),(15,0),(17,0x62),(19,4 if slide else 1),(23,0x27 if slide else 0x99),
         (0x2B,contact),(0x2D,kind),(0x35,parts),(0x4E,64 if slide else 0),(0x50,255),(0x52,255),
         (0x57,9),(0x58,2),(0x69,64),(0x77,6),(0x7D,parts),(0x7E,marker),
         (0x7F,2),(0x80,8),(0x81,2),(0xA4,39 if slide else 25)]:
        p.put(P+k,v)
    for k,v in [(5,153),(8,192),(20,0xa5f6 if slide else 0xa52a),(26,256 if slide else 376),(28,0 if slide else -192),
         (0x36,held),(0x38,0x4100),(0x3a,held&0x8000),(0x31,0x9609),(0x61,-512)]:
        p.put(P+k,v&65535,2)
    p.put(P+0x2C,contact2)
    if active is not None:
        p.put(P+0x35,active)
    if charged is not None:
        p.put(P+0x7D,charged)
    for i in range(parts):
        p.put(0x10D8+i*64,1)
    dash.empty_queues(p)
    p.run(0xcea4,stop=(0xcea8,),limit=5000)
    r=span(p,P)
    return [p.trace.elapsed,r[2],r[3],word(r,5),word(r,8),r[0x4E],r[0x4F],r[0x77],r[0x81],
            r[0x57],r[0x2B],int(0x08D673 in p.trace),int(0x08BA57 in p.trace),int(0x08BA47 in p.trace)]


def controls(image):
    return {name:synth(image,**args) for name,args in (
        ("direct",{}),("clear",dict(contact=0)),("noJump",dict(jump=False)),
        ("clearNoJump",dict(jump=False,contact=0)),("noWall",dict(wall=False)),
        ("noParts",dict(parts=0)),("noMarker",dict(marker=0)),("slide",dict(slide=True)),
        ("slideClear",dict(slide=True,contact=0)),("kind36",dict(kind=0x36)),
        ("kind39",dict(kind=0x39)),("noActive",dict(active=0)),("noCharged",dict(charged=0)),
        ("actorSide",dict(contact=0,contact2=1,jump=False)),("actorKick",dict(contact=0,contact2=1)))}


class Window(route.Workers):
    def append(self,pc):
        p = self.p
        t = p.display
        if FIRST<=t<=LAST and pc in MARKS:
            stamps = p.wall.setdefault(t,{})
            require(pc not in stamps,"Repeated wall boundary")
            stamps[pc] = self.elapsed
            if pc==0xCEA4:
                def mask(base,count,stride):
                    return sum(bool(p.word(base+i*stride))<<i for i in range(count))
                p.entry[t] = [p.byte(0x9CC),p.word(0x9D6),mask(0x1818,40,32),mask(0x10D8,9,64)]
            if pc in (0xCEA4,0xCEA8,0xCEBD,0xCF1A,0xCF1E,0xCF26):
                p.bodies[t,pc] = span(p,P)
            if t in FLASH and pc==0xCEA8:
                k = 0x1858
                require((p.byte(k),p.word(k+10))==(1,0x0E10),"Wrong kick request")
                p.requests[t] = dict(Slot=2,X=p.word(k+5),Y=p.word(k+8),Flags11=p.byte(k+17))
        super().append(pc)


def follow(image,movie):
    p,phase,pc,offset,pads = route.start(image,movie,"MN")
    p.wall,p.entry,p.bodies,p.requests = {},{},{},{}
    p.trace = Window(p,None)
    rows = list(route.game.advance(p,phase,pc,offset,pads[:LAST-route.FIRST+1]))
    return p,rows


def managed(build,image,low,p):
    q = foreground(image,1)
    table = bytes(material(q,704+16*i,624+16*j) for j in range(14) for i in range(12))
    raw = [*documents(build,SOURCES,revision=REVISION), b64encode(table).decode()]
    for t in range(FIRST,LAST+1):
        mem = low[t-1]
        before = p.bodies[t,0xCEA4]
        terrain = p.bodies[t,0xCF1A]
        logic,seed,small,weapons = p.entry[t]
        raw.append(" ".join(map(str,(t,b64encode(mem).decode(),word(before,0x36),word(before,0x3A),
                                    logic,small,seed,weapons,b64encode(terrain).decode()))))
    return [json.loads(v) for v in run_control(build,PROGRAM,raw,x2_gameplay=True)]


def fields(v):
    return [v[2],v[3],word(v,5)*256+v[4],word(v,8)*256+v[7],word(v,26),word(v,28),
            v[0x4E],v[0x4F],v[0x77],v[0x81],v[0x56],word(v,0x61),word(v,0x5C),v[0x1E],
            v[0x55],v[0x11],v[0x87],v[0x2B],v[0x2D],v[0x2E],word(v,0x20)]


def replay(image,p,low,pads):
    """Repeat both local calls per sample. Skip all intervening owners explicitly."""
    q = initialize(image,low[FIRST-1])
    evidence = bytearray()
    for t,held in enumerate(pads,FIRST):
        tl = p.wall[t]
        require(tuple(tl)==MARKS and held==word(p.bodies[t,0xCEA4],0x36), f"Player entry {t}")
        q._ram.update(enumerate(low[t-1],0x7E0000))
        q.s,q.x,q.y,q.a = 0x136,0,0,0
        q._status(0x36)
        cost = dispatch(q,held)
        before = span(q,P)
        require(cost==tl[0xCEA8]-tl[0xCEA4] and before==p.bodies[t,0xCEA8], f"Early result {t}")
        require(all(q.trace.start[k]==tl[k]-tl[0xCEA4] for k in MARKS[:9]), f"Player sections {t}")
        require((0x08BA47 in q.trace)==(t in (539,561,589)) and
                (0x08BA57 in q.trace)==(t in (536,583)),f"Wall branch {t}")
        # Weapon retirement happens outside both player calls. It decrements the two
        # counts once on these visits. Check the full owner's intervening output.
        if t in (549,562):
            for offset in (0x35,0x7D):
                q.put(P+offset,q.byte(P+offset)-1)
        require(span(q,P)==p.bodies[t,0xCEBD]==p.bodies[t,0xCF1A], f"Intervening change {t}")
        q.run(0xCF10,stop=(0xCF26,),limit=6000)
        require(q.trace.elapsed==tl[0xCF26]-tl[0xCF10] and
                all(q.trace.start[k]==tl[k]-tl[0xCF10] for k in MARKS[11:-1]), f"Terrain sections {t}")
        after = span(q,P)
        require(after==p.bodies[t,0xCF1E]==p.bodies[t,0xCF26]==low[t][P:P+192], f"Terrain result {t}")
        evidence.extend(before+after)
    return dash.sha(evidence)


def charge_pair(t):
    """JSR through RTS for $946D and $9602, in intrinsic CPU master clocks."""
    if t<=562:
        return 286,614
    if t<=572:
        return 740,1080
    if t==573:
        return 740,2346
    if t>=577 and t&1:
        return 740,6642 if t%4==1 else 6640
    return 740,1140


def describe(p,records):
    rows = []
    for t,r in zip(range(FIRST,LAST+1),records,strict=True):
        tl = p.wall[t]
        before = p.bodies[t,0xCEA8]
        after = p.bodies[t,0xCF1E]
        expected = fields(before)
        cost = tl[0xCEA8]-tl[0xCEA4]
        late = tl[0xCF1E]-tl[0xCF1A]
        pair = tl[0x089470]-tl[0x08946D],tl[0x089605]-tl[0x089602]
        require(pair==charge_pair(t),f"Charge dispatch {t}")
        require(r["t"]==t and r["after"]==[before[i] for i in (0x57,0x58,0x5B,0x5A,0x82,0x8E,0x8F)],
                f"Charge controller {t}")
        require(r["late"]==dict(IntrinsicMasterCycles=late,X=word(after,5),Y=word(after,8),
                               Contacts2B=after[0x2B]),f"Late terrain {t}")
        result = dict(IntrinsicMasterCycles=cost,fields=expected,WallKick=p.requests.get(t))
        normal = t<=535 or t in (559,560)
        charged = t>=574
        require(r["actual"]==(result if normal else dict(Message=ERRORS[0 if t in (536,561) else 1])),
                f"Normal dispatch {t}")
        require(r["charging"]==(result if charged else dict(Message=ERRORS[2])), f"Charging dispatch {t}")
        # A projection of the same motion with the shot gate removed. The default
        # $946D + $9602 budget is 740 + 900. No projected cost enters the replay.
        motion = {**result,"IntrinsicMasterCycles":cost+1640-sum(pair)}
        if t==561:
            require(r["project"]==dict(Message=ERRORS[3]),"Direct kick unexpectedly accepted")
            motion["fields"] = expected.copy()
            motion["fields"][17] = 0
            require(r["contact"]==motion,"Direct kick without retained contact")
        else:
            require(r["project"]==motion,f"Movement without shot {t}")
        if t==536:
            require(r["contact"]["fields"][:2]==[8,2] and
                    r["contact"]["IntrinsicMasterCycles"]==motion["IntrinsicMasterCycles"]-356,
                    "Missing slide entry contrast")
        signed = lambda w:(w^0x8000)-0x8000
        rows.append([t,cost,late,*pair,*expected[:4],signed(expected[4]),signed(expected[5]),
                     before[0x2B],after[0x2B],after[0x2D],word(after,5),word(after,8),
                     before[0x4E],before[0x4F],before[0x77],before[0x81],before[0x55],before[0x56],
                     before[0x7D],after[0x7D],*r["after"][:5]])
    return rows


ERRORS = ("Expected a single X2 dash shot during a rising jump.",
          "Expected normal ground controls, a manual dash, jump or free fall.",
          "Expected a continuing visible buster charge without firing.",
          "Unexpected new button while dashing or airborne.")


def study(image,base,root,build):
    log,_ = dash.inputs(base,root)
    p,rows = follow(image,base/"MN"/"normal"/"recording.bk2")
    observations = compare(base,root,rows)
    low = {r.phase.display:r.low for r in rows}
    state = replay(image,p,low,dash.read_pads(log,FIRST,LAST))
    records = managed(build,image,low,p)
    return dict(rom=asm.REVISIONS["X2"],revision=REVISION,observations=observations,state=state,
                managed=digest(records),rows=describe(p,records),controls=controls(image),
                flashes=[[t,p.requests[t]] for t in FLASH])


def check(data):
    require(data["rom"]==asm.REVISIONS["X2"] and data["revision"]==REVISION,"Wrong revisions")
    require(data["observations"]==[415,16210,31396],"Incomplete paired reference")
    contact = 0
    for t,row in zip(range(FIRST,LAST+1),data["rows"],strict=True):
        require(len(row)==29 and row[0]==t and tuple(row[3:5])==charge_pair(t),f"Charge paths {t}")
        require(row[11]==contact and row[12]==int(535<=t<=538 or t==560 or 582<=t<=588),
                f"Contact order {t}")
        contact = row[12]
        require(not contact or row[14]==825 and row[13]==(0x39 if t>=582 else 0x3B),f"Right wall {t}")
        require(row[22:24]==[int(t<=549)+int(t<=562),int(t<549)+int(t<562)],f"Charged parts {t}")
        require(row[24:27]==[9+max(0,t-562),2 if t<573 else 4,0 if t<573 else 4],f"Charge tick {t}")
    R = {r[0]:r for r in data["rows"]}
    for start,vx in ((539,-376),(561,-376),(589,-885)):
        for n in range(14):
            row = R[start+n]
            phase = [16,0] if n==0 else [16,2] if n<5 else [16,4] if n<13 else [6,2]
            require(row[5:7]==phase, f"Kick phase {start+n}")
            if n<=5:
                require(row[7:9]==R[start][7:9],f"Early movement {start+n}")
            if 1<=n<5:
                require(row[16]==4-n, f"Startup timer {start+n}")
            if 5<=n<13:
                require(row[9:11]==[vx,1363-64*(n-5)] and row[16]==13-n,f"Kick velocity {start+n}")
    require(data["controls"]["direct"]==data["controls"]["noMarker"],"Marker altered direct kick")
    require(digest(data)=="3366ba1f22c2e329d59caa0bc41b6608d8a2a0b062a8f2ff86ab75d5753008ed",
            "Changed wall receipt")


def render(data):
    check(data)
    repo = "https://github.com/sharivan/XSharp/blob/"+REVISION+"/"
    src = repo+"XSharp.Gameplay.X2/"
    planner = src+"X2PlayerDispatchWorkPlanner"
    keep = (535,536,537,538,539,540,544,545,552,560,561,562,563,566,573,574,582,583,587,589,590,594,595,602)
    table = []
    for r in data["rows"]:
        if r[0] in keep:
            table.append(f"| {r[0]} | {r[1]:,} | {r[2]:,} | `{r[5]:02X}/{r[6]:02X}` | {r[7]>>8} → {r[14]} | "
                         f"{r[15]} | {r[11]} → {r[12]} | {r[9]}, {r[10]} | {r[22]} → {r[23]} | {r[24]} |")
    samples = "\n".join(table)
    return f"""# P01 · X2 USA · Neons, three wall kicks after the second arm shot

**Keep the old side contact for the jump test on 561.** X lands against
the right wall on 560. On the next visit he kicks directly out of the
fall with `+2B=01`. The earlier kick on 539 and the boosted one on 589
start from a slide. The three paths converge at `$08:BA47`.

These are isolated checks following the [manual dash](p01-neons-air-dash.md)
and the [hidden projectile hit](p01-neons-invisible-satellite.md). They
do not move the [continuous engine boundary]({repo}docs/parity/x2-moth-interrupt-boundary.md)
past the [Reploid on 515](p01-neons-reploid.md).

## Where the clock can reuse existing work

At `{REVISION[:9]}` the 74 calls from 530 to 603 have three distinct outcomes.

* [Late terrain]({src}X2LatePlayerWorkPlanner.cs#L19-L56) agrees on
  **74/74** costs, X, Y and contacts given the native pre-terrain state.
  All wall snaps use integer X 825. Keep the subpixel byte.
* [Normal dispatch]({planner}.cs#L101-L159) agrees on 530–535 and
  559–560. On 536 and 561 `SecondArmInFlight` is true but the retained
  side bit excludes `second`, routing the shot to the rising-jump guard.
  On the other rejected visits [FromInitialState]({src}X2NormalGameplayClock.cs#L105-L138)
  leaves the arm and shot records at default. Held Fire then fails the
  normal button guard. A projection with Fire and both records removed
  accepts the movement on 73/74 visits. Its one refusal is 561.
* [Charging dispatch]({planner}.Charge.cs#L15-L51) agrees on **30/30**
  costs and movement checks from 574 through 603, including the boosted kick.
  Its continuing-charge guard rejects the earlier visits. The independent
  [charge controller]({repo}XSharp/Engine/Players/SnesBusterChargeControl.cs#L146-L220)
  agrees on all 74 updates of seven fields when supplied the live `+7D`
  freeze gate. A slot freed during 562 can only affect this gate on 563.

Together the two unmodified dispatch entry points cover 38/74 calls
in isolation. Extend admission for the remaining **36** visits on
536–558 and 561–573. On 561, [airKick]({planner}.cs#L101-L105) also
requires zero contacts. In a motion-only control, clearing `+2B`
admits that call with 22,152 clocks. Applying the two native charge
costs below gives 21,412. Changing the same bit on 536 removes the slide
and saves 356 clocks. A global contact clear would break that case.

## Charge costs inside the first dispatch

Each column includes its JSR and RTS. Replace the standard 740 and 900
clock contributions only when measuring from a movement-only projection.
The [normal arm path]({planner}.cs#L277-L288) already uses the shorter
pair when admitted. Adding another adjustment there would double count it.

| Visits | `$08:946D → BECC` | `$08:9602 → BBD1` | Combined delta | Effect |
|---|---:|---:|---:|---|
| 530–562 | 286 | 614 | −740 | `+35` takes the early return. `+7D` holds `+57` at 9. |
| 563–572 | 740 | 1,080 | +180 | Counter advances from 10 to 19 in phase 02. |
| 573 | 740 | 2,346 | +1,446 | Counter 20 selects phase 04. Level and timer become 4, selector 0. |
| 574–603, no reload | 740 | 1,140 | +240 | Ordinary visible charge. |
| 577, 581, …, 601 | 740 | 6,642 | +5,742 | Reload with prior selector 0. |
| 579, 583, …, 603 | 740 | 6,640 | +5,740 | Reload with prior selector 2. |

The synthetic direct kick costs 21,412 with both gates. Clearing only
`+35` adds 454, clearing only `+7D` adds 466 and increments the counter.
These intentionally separated fields measure control flow. Their
combination in the movie follows the actual projectile pool.

## Assembly and data flow

All file offsets are hexadecimal for the unheadered X2 USA LoROM. The
player uses D=`09D8`, DB=06 and A8/X8 unless indicated. X8 and X16
also select Y width. Velocity is signed in 1/256 pixel units, positive Y
upward. A mode written via `$C664` resets the substate.

| SNES bus | File | Decoded path on the observed visits |
|---|---|---|
| `00:CEA4` | `004EA4` | `JSL $08:9428` returns at `CEA8`. `08:9436 LDA $2B / ORA $2C / STA $5E` combines the prior terrain and actor contacts. |
| `08:BEDC` | `043EDC` | `LDA $35 / BNE $BECB` skips selection. `08:BBD7 LDA $7D / BNE $BBD0` checks charged parts after the two palette calls. |
| `08:98DC` | `0418DC` | `LDA $5E / BIT #$04 / BEQ $98E8` reaches the edge check despite a side contact. `LDA $3B / BIT #$80 / BEQ $9938` takes the ordinary fall path if Jump was already held or absent. |
| `08:98FC` | `0418FC` | On 561 `JSL $08:D5B5` clears C for headroom. `JSL $08:D673` sets C on a wall. After the two spike tests, `BVC $9912` has a zero relative offset. V changes timing. `JMP $BA47` commits the kick. |
| `08:9938` | `041938` | `LDA $37 / AND #$03 / BIT $5E` tests direction against the old side. On 536 and 583 `LDA $2D / CMP #$36` allows `JSR $BA57`. Mode 12 still gets this visit's fall movement before the slide starts. |
| `08:9C09` | `041C09` | Slide Jump copies `+4E` to `+4F` and probes via `$D673`. With `+2C & 3` clear, `LDA $4E / EOR #$40 / TAY` supplies the direction. `$BA47` uses `TYA / EOR #$40 / STA $4F` for all three kicks. |
| `08:9A99` | `041A99` | Substate 02 starts `+4E=4`. `BIT #$80` on `+36` refreshes `+56` to 16 on 590. `JSR $C375` requests one flash. `DEC $4E / BMI $9AE4` counts down through zero. |
| `08:9AE4` | `041AE4` | Set substate 04 and `+4E=8`. `REP #$20` leaves X8. The default horizontal speed is `$0178`. A live `+56` and clear `+6C` set `+55=16` and choose `$0375`. `BIT $68` tests the direction via V. `EOR #$FFFF / INC A` negates for this right wall. `SEP #$20` restores A8. |
| `00:CF1A` | `004F1A` | `JSL $08:C314` returns at `CF1E`. With `+64=0`, `$CD5E` uses `REP #$30`, reads descriptor `+20=A153` and changes to D=0 with X=`09D8`. `LDA $2B,X / AND #$FF00 / STA $2B,X` clears just the terrain byte. |
| `08:CE4C` | `044E4C` | `LDA $05,X / SEC / SBC $22,X` compares integer X against the old position. A stationary integer skips the side sweep. For a right hit, A8/X16 `$CF8C LDA $0C / EOR #$FF / INC A` subtracts the one-based local column. `$CD8D` then resolves vertical contact. |

A jump edge alone cannot guarantee the kick. Synthetic fixtures with the
same remembered right contact but no supporting tile fall through the
failed wall search to the slide test. Type `36` rejects the slide too.
Using only actor contact `+2C=01` reproduces the side test on the no-jump
control. The measured geometry is dry and clear overhead.

## Transitions and costs

Costs in master clocks exclude refresh, DMA and intervening owners.
The early column spans `CEA4–CEA8`, late spans `CF1A–CF1E`. The mode
and signed velocities come from the early return. X and `+2B` show
both returns. Parts are `+7D` before and after weapon processing.
Y is the final integer coordinate.

| Display | Early | Late | Mode/step | X | Y | `+2B` | VX, VY | Parts | Charge |
|---:|---:|---:|---|---|---:|---|---|---|---:|
{samples}

Kick requests on 539, 561 and 589 each lead to four preparation
visits with `+4E` ending at 3, 2, 1 and 0. The three launch visits
are 544, 566 and 594. The first displacement occurs one visit later.
The slide on 537 starts with `+77=8` and immediately consumes one.
The second slide starts on 584. Dash on 587 sets `+56=10`. Its
refresh on 590 leaves 12 on 594, enabling the faster launch.

Each `$C375` request takes slot 2 at `$1858`, ID/subtype `10/0E`,
`+11=64` hex and X 839. The retained probe `+81=2` gives Y 786
on 540. Probe 0 gives Y 777 on 562 and 727 on 590. Flash agreement
refers to allocation and initial fields, before the small handler runs.

## Verification and limits

The [receipt](p01-neons-wall.json) checks 415 native observations
from 189 to 603 against the paired Neons reference, including 8 KiB
of low WRAM per display, 16,210 shared callbacks and the DMA requests.
The full recording has 31,396 callbacks. A second CPU run restarts
from each preceding native observation, supplies the recorded pad and
matches all 192 player bytes at both returns plus internal boundaries.
It explicitly models the two decrements between calls on 549 and 562.

The managed checks start each movement call from the preceding native
snapshot, with current masks, logic counter and seed. They compare
21 fields and any flash request on each accepted visit. The late
planner receives the native state after weapon processing. The charge
controller alone runs continuously from 529. These checks leave full
owner scheduling, rendering, later movement, other entrances and
other games open.

Rows contain display, early and late clocks, two charge costs, mode,
step, raw X/Y, signed VX/VY, both contacts, final side type and
integer X/Y, `+4E,+4F,+77,+81,+55,+56`, both charged counts and
`+57,+58,+5B,+5A,+82`. Synthetic cases store clocks, mode, step,
integer X/Y, `+4E,+4F,+77,+81,+57,+2B` and visits to `D673,BA57,BA47`.

```sh
cd tools/parity
python -B native_x2_neons_wall.py --verify
python -B -m unittest test_x2_neons_wall
python -B native_x2_neons_wall.py --verify --rom
python -B native_x2_neons_wall.py --verify --private "$PAIRED" \\
  --reference-dir "$LOW_SERIES" --build "$TRUSTED_BUILD"
```

Use the approved local `XSHARP_TEST_ROM_X2`, paired Moth observations,
independent scene-memory series and a trusted Release build with portable
symbols. The check verifies 14 source documents at `{REVISION[:9]}`.
The measured build uses the gameplay and shared projects from that
revision with an existing `ce0f310a6` base assembly. The two checked
charge documents in that assembly are identical across these revisions.
Use `--write` with the private arguments to regenerate. Keep all raw
game data, recordings and builds outside Git.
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
    print(f"X2 Neons wall 530–603 verified. CPU {bool(args.rom or args.private)}, full replay {bool(args.private)}.")


if __name__ == "__main__":
    main()

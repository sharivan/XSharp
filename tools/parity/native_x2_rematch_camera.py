"""B400 / B401. X2 room 8 to the hub, including checkpoint and camera transitions."""
import argparse
from base64 import b64encode
from hashlib import sha256
import json
from pathlib import Path
from types import SimpleNamespace

import annotated_routines as asm
from linux_movie_audit import require
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
from native_probe import Probe
from native_x3_frost_post import Trace
from test_x2_ostrich_blades import blade_math
from test_x2_ostrich_rematch import hub_buttons, bounds, route
from test_x2_slidame_contact import fork

DEST=asm.ROOT/"docs/parity/cloud-reviews/b400-b401-rematch-camera"
BODY=0x0D18
LIMIT=frozenset((0x08E949,0x08E94C,0x08E952,0x08E955))
FOCUS=frozenset((0x08E95B,0x08E961))
WRITERS=LIMIT|FOCUS|{0xE609,0xE60C,0xE688,0xE68B,0x08E2FA,0x08E2FF,0x08F0AE}


def digest(data):
    return sha256(json.dumps(data,separators=(",",":"),sort_keys=True).encode()).hexdigest()


class Watched(Probe):
    """Add observations to the same bus writes used by the stage-12 transfer fixture."""
    def _write(self,addr,value,bits):
        pc=self.trace[-1]
        if pc in WRITERS:
            require(self.db==6, "Observed store outside expected data bank")
            self.markers.append([self.index,pc,addr&65535,value&((1<<bits)-1),bits,self.d,self.m,self.ix])
            if pc in self.suppress:
                return
        super()._write(addr,value,bits)


def watch(p,suppress=frozenset()):
    p.__class__=Watched
    p.index=-1
    p.suppress=suppress
    p.markers=[]


def frame(p,t,raw=0):
    p.index=t
    route.play(p,raw)


def measure_status(source):
    """Follow the palette task independently. Convert the two wait calls to elapsed visits."""
    p=Probe(source.image,db=6)
    for i in range(0x300,0x500):
        p.put(i,source.byte(i))
    p.put(0x1F72,source.byte(0x1F72))
    p.put(0xA0,0x20)
    for k in (0x50,0x52):
        p.put(k,source.word(k),2)
    require((p.word(0x50),p.word(0x52))==(0x101,0x93A8),"Task registration")
    age=0
    stages=[]
    def wait(q):
        nonlocal age
        value=q.byte(0x58)
        if not stages or value!=stages[-1][1]:
            stages.append([age,value])
        age+=1 if q.pc==0x94AC else q.a&255
    p.run(0x93A8,stop=(0x8118,),hooks={0x816B:wait,0x815F:wait},limit=2400000)
    stages.append([age,p.byte(0x58)])
    require(p.pc==0x8118 and p.byte(0x50)==0 and stages[-1]==[520,255],"Task exit")
    return stages,len(p.trace)


class Fighter:
    """Ordinary Crystal Hunter shots and short walks during the volley."""
    flight=0
    def pad(self,p,t):
        if t==490:
            return 0x10
        x,y=route.world(p)[:2]
        bx,by=p.word(BODY+5),p.word(BODY+8)
        self.flight=self.flight+1 if p.byte(BODY+2)==10 else 0
        if self.flight==1:
            self.direction=0x200 if bx>=x else 0x100
        if 75<=self.flight<124:
            return self.direction
        turn=0
        if (bx>=x)!=bool(p.byte(0x09E9)&64):
            turn=0x100 if bx>=x else 0x200
        ready=abs(by-y)<41 and abs(bx-x)<185 and p.byte(BODY+53)<10
        return turn|(0x4000 if ready and t%5==1 else 0)


def hub_position(p,t):
    return [t,*route.world(p),*bounds(p),p.byte(0x09DA),p.byte(0x09DB),p.byte(0x0A3C)]


def opening(p,r,prior_mask=0):
    r.changes=[]
    r.hp=[]
    old=()
    for t in range(490):
        if t==480:
            r.before_meter=fork(p)
        frame(p,t)
        stage=tuple(p.byte(BODY+i)for i in (1,2,3))
        if stage!=old:
            r.changes.append([t,*stage,p.word(BODY+5),p.word(BODY+8)])
            old=stage
        if 0x08E911 in p.trace:
            r.hp.append([t,p.byte(BODY+39)])
        if t==206:
            r.handoff=[p.word(BODY+5),p.word(BODY+8),int(bool(p.byte(BODY+17)&64))]
        if t==482:
            order=(0x08E91A,0x08E949,0x08E94C,0x08E952,0x08E955,0x08E95B,0x08E961,0x08DD02,0xCF26,0xE166)
            require(tuple(k for k in p.trace if k in order)==order,"Battle release order")
    require((p.byte(BODY+39),p.byte(0x09FF),p.byte(0x1FD9))==(32,16,prior_mask),"Starting health")


def fight(p,r):
    player=Fighter()
    r.hits=[]
    for t in range(490,1627):
        hp=p.byte(BODY+39)&127
        frame(p,t,player.pad(p,t))
        if p.byte(BODY+39)&127!=hp:
            require(0x08E9E9 in p.trace and p.byte(0x1F2F)==7,"Unexpected damage source")
            r.hits.append([t,p.byte(BODY+39)&127,p.word(BODY+5),p.word(BODY+8),*route.world(p)])
        require(p.byte(0x09FF)&127==16 and p.byte(0xD2)==4 and p.byte(0x0A0B)==2,
                f"Player health or equipment {t}")
    require(p.byte(BODY+1)==4 and len(r.hits)==11 and r.hits[-1][:2]==[1626,0],"Defeat")


def finish(p,r,prior_mask=0):
    registered=None
    r.events=[]
    for t in range(1627,2271):
        if registered is not None:
            age=t-registered-1
            p.put(0x58,next(s for n,s in reversed(r.stages)if age>=n))
            if age==520:
                p.put(0x50,0)
        frame(p,t)
        if 0x2AC016 in p.trace:
            require(registered is None,"Duplicate registration")
            registered=t
            r.stages,r.taskInstructions=measure_status(p)
        for pc in p.trace:
            if pc in (0x2AC016,0x2AC03F,0x2AC05C,0x2AC07F,0x08F095,0x08E2F1,0x08F0AE,0x9932):
                r.events.append([t,pc])
        require(p.byte(0xD2)==(14 if t==2270 else 4),f"Stage transfer {t}")
    require((p.byte(BODY),p.byte(0x1F36),p.byte(0x1FB4),p.byte(0x1FD9))==(0,128,1,prior_mask|64),"Room exit")


def victory(image, *, prior_mask=0, selected=None):
    """Stop before the return transfer, with the actual $40 bit set.

    A nonzero prior_mask models other victories before the first hub load.
    The B400 and B401 route leaves the initial completion mask untouched.
    An optional probe can continue from the full campaign selector, including
    the weapon-award gate that the shorter pad fixture bypasses.
    """
    require(0 <= prior_mask < 256 and not prior_mask & 64, "Ostrich selector must be open")
    p=route.select(image) if selected is None else selected
    route.start(p)
    watch(p)
    for t in range(395):
        frame(p,t,route.buttons(0,t))
    require((p.byte(0xD2),p.byte(0x1FB4))==(14,1),"Entrance pad")
    r=SimpleNamespace(first=[],pads=[])
    p.index=-1
    if prior_mask:
        p.put(0x1FD9,prior_mask)
    r.enter=route.transfer(p)
    for t in range(258):
        frame(p,t,hub_buttons(t))
        r.first.append(hub_position(p,t))
        if 0x2AF06E in p.trace or 0x2AF0DB in p.trace:
            marker = next((p.word(k+10) for k in range(0x1518,0x1818,48) if p.word(k+10)==0x80D),0)
            r.pads.append([t,marker,*route.world(p)])
    require((p.byte(0xD2),p.byte(0x1FB4))==(14,8),"Ostrich pad")
    p.index=-2
    r.room=route.transfer(p)
    for a in range(0x6000,0x65A0):
        p.put(a,0)
    opening(p,r,prior_mask)
    with blade_math(p)as commands:
        fight(p,r)
        finish(p,r,prior_mask)
    r.requests=[len(v)for v in commands]
    r.finish=[p.d,p.s,p.db,p.m,p.ix,p.byte(0x09CC)]
    p.research=r
    return p


class FrameTrace(list):
    """Take private inputs only at the foreground call, before calculating any cost."""
    def __init__(self,p):
        super().__init__()
        self.p=p
        self.entries={}
        self.exits={}

    def append(self,pc):
        p=self.p
        if pc==0xCF26:
            self.entries[p.index]=dict(reg=(p.a,p.x,p.y,p.db,p.p,p.s,p.d),
                low=bytes(p._ram.get(0x7E0000+i,0)for i in range(8192)))
        if pc==0xCF29:
            self.exits[p.index]=route.world(p)+bounds(p)
        super().append(pc)


def window(source,begin,end,suppress,delayed=False):
    p=fork(source)
    watch(p,suppress)
    p.trace=FrameTrace(p)
    positions=[]
    pad=[]
    for t in range(begin,end):
        frame(p,t,hub_buttons(t)if begin==0 else 0)
        positions.append(hub_position(p,t))
        if delayed and t==482:
            # Omit these stores at the boss call, deliver the same request after tracking.
            require(len(p.markers)==6,"Unexpected release stores")
            for _,pc,addr,value,bits,*_ in p.markers:
                if pc in LIMIT:
                    p.put(addr,value,bits//8)
        if t==32:
            require(0x08A628 in p.trace and p.trace.index(0xE688)<p.trace.index(0xCF26),
                    "Arrival write must precede tracking")
        if t==207:
            require(p.byte(0x1FD9)==64 and p.byte(0x1FB4)==1,"Return mask or room")
            pad=[[k,p.byte(k+11)]for k in range(0x1518,0x1818,48)if p.byte(k)and p.byte(k+10)==13]
    require(len(p.trace.entries)==len(p.trace.exits)==end-begin,"Missing camera calls")
    return SimpleNamespace(release=483 if delayed else 482 if begin else 32,entries=p.trace.entries,exits=p.trace.exits,rows=positions,markers=p.markers,pads=pad)


def windows(p):
    p.index=-3
    r=p.research
    r.reloaded=route.transfer(p)
    require(r.reloaded[0]==(2767,0,1,64)and r.reloaded[2]==(512,768,384,768),"Hub transfer")
    r.writes=p.markers
    all_windows=[window(r.before_meter,480,512,removed) for removed in (set(),LIMIT,FOCUS,LIMIT|FOCUS)]
    all_windows.extend(window(p,0,225,removed)for removed in (set(),{0xE688},{0xE68B},{0xE688,0xE68B}))
    all_windows.append(window(r.before_meter,480,512,LIMIT,delayed=True))
    require(r.first[:207]==all_windows[4].rows[:207],"Initial and return motion diverged")
    return all_windows


def replay(q,v):
    q._ram.update(enumerate(v["low"],0x7E0000))
    q.a,q.x,q.y,q.db,status,q.s,q.d=v["reg"]
    q._status(status)
    q.trace=Trace(q)
    q.run(0xCF26,stop=(0xCF29,),limit=5000)
    require(q.pc==0xCF29 and not q.trace.dma,"Unexpected tracker exit")
    return route.world(q)+bounds(q),q.trace.elapsed


class Offset(Trace):
    def append(self,pc):
        if pc==0xE685:
            self.index=self.p.x
            require((self.p.m,self.p.ix)==(16,16),"Checkpoint index widths")
        super().append(pc)


def arrival(image,point):
    p=Probe(image,db=6,d=0x09D8)
    p.put(0x1FAD,12)
    p.put(0x1FB4,point)
    for key in (0x1E6A,0x1E78,0x1E60):
        p.put(key,768,2)
    p.trace=Offset(p)
    p.run(0xE67B)
    return [point,p.trace.index,p.x,p.word(0x1E6A),p.word(0x1E78),p.word(0x1E60),p.trace.elapsed]


def meter(image,stage,hp,divider):
    p=Probe(image,db=6,d=BODY)
    p.put(0x1FAD,stage)
    p.put(BODY+39,hp)
    p.put(BODY+52,divider)
    p.put(BODY+22,0x49)
    for key,v in zip((0x1E66,0x1E68,0x1E6A,0x1E6C,0x1E6E,0x1E70,0x1E78,0x1E7E,0x1E84,0x1E86),
                     (1536,1536,1792,1808,1536,1536,1792,1808,128,128)):
        p.put(key,v,2)
    p.run(0x08E8FE,hooks={0x851E:lambda cpu:None},limit=2000)
    return [stage,hp,divider,p.byte(BODY+39),p.byte(BODY+52),int(0x08E91A in p.trace),*bounds(p)]


def controls(image):
    return dict(arrival=[arrival(image,k)for k in range(10)],
                meter=[meter(image,s,h,d)for s in (7,12)for h in (31,32,160)for d in (1,2)])


REVISION="12d90e3ea87b48a14846a9298e24379a6834dbf2"
SOURCES=("XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs","XSharp.Bosses.X2/OverdriveOstrich.cs",
         "XSharp/Engine/Entities/NativeCameraBoundsControl.cs","XSharp/Engine/Entities/NativeCameraBoundsController.cs",
         "XSharp/Engine/IO/X2RematchRooms.cs","XSharp/Engine/IO/JsonLevelLoader.cs",
         "XSharpShared/Engine/Parity/X2SceneMemory.cs","XSharp.Gameplay.X2/X2TrackingCameraWorkPlanner.cs",
         "XSharp.Gameplay.X2/X2CameraTileQueue.cs","XSharp.Gameplay.X2/X2CameraBoundsControl.cs")
PROGRAM=r'''#nullable disable
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using System.Text.Json;
using Boss=XSharp.Bosses.X2.OverdriveOstrichControl;
'''+SYMBOL_CHECK.split("var tests =")[0]+r'''
_=hidden;
_=instance;
var boss=new Boss();
boss.Initialize((1576,1932),true);
var changes=new List<int[]>();
Boss.Terrain Terrain(Vector point) => point.Y>=1981?new(new Vector(point.X,1981),true):new(point,false);
for(int t=0;t<=482;t++)
{
    var previous=boss.Mode;
    var hp=boss.Health;
    var input=new Boss.Input(1584,1955,1536,1808,(142+t)&255,Grounded:t>=32,
        ApproachResult:t==206?new Boss.Handoff(1714,1791,true):null);
    var result=boss.Advance(input,Terrain,()=>0);
    if(previous!=boss.Mode || hp!=boss.Health || result.Room!=Boss.Request.None)
        changes.Add([t,(int)boss.Mode,boss.Health,(int)result.Room,boss.Origin.X.Floor(),boss.Origin.Y.Floor()]);
}
Console.WriteLine(JsonSerializer.Serialize(changes));
var bounds=new X2CameraBoundsControl();
var tiles=new X2CameraTileQueue();
ushort cx=0,cy=0;
while(Console.ReadLine()is string line)
{
    string[] item=line.Split(' ');
    var bytes=Convert.FromBase64String(item[1]);
    ushort Word(int k)=>BitConverter.ToUInt16(bytes,k);
    if(item[0]=="start")
    {
        bounds.ImportInitialState(bytes);
        cx=Word(0x1e5d);cy=Word(0x1e60);
    }
    if(item[0]=="release")bounds.ImportInitialState(bytes);
    tiles.Clear();
    ushort beforeX=Word(0x9fa),beforeY=Word(0x9fc),x=Word(0x9dd),y=Word(0x9e0);
    var work=X2TrackingCameraWorkPlanner.AppendForeground(tiles,bounds,cx,cy,x,y,beforeX,beforeY);
    cx=work.X;cy=work.Y;
    bounds.CompleteUpdate(cx,cy,work.PlayerX,y,beforeX,beforeY);
    var e=bounds.Effective;var r=bounds.Requested;
    Console.WriteLine(JsonSerializer.Serialize(new int[]{work.PlayerX,y,cx,cy,e.MinX,e.MaxX,e.MinY,e.MaxY,
        r.MinX,r.MaxX,r.MinY,r.MaxY,bounds.LeftTarget,bounds.RightTarget,work.IntrinsicMasterCycles}));
}
'''

def managed(build,series):
    lines=list(documents(build,SOURCES,revision=REVISION))
    for window in series:
        for t,item in window.entries.items():
            marker="start" if t in (0,480) else "release" if t in (482,window.release) else "step"
            lines.append(marker+" "+b64encode(item["low"]).decode())
    result=run_control(build,PROGRAM,lines,x2_gameplay=True,x2_bosses=True)
    return [json.loads(r)for r in result]


LABELS = ("room", "roomNoRequest", "roomNoFocus", "roomNoWrites",
          "hub", "hubNoEffective", "hubNoRequest", "hubNoWrites", "roomLate")
COLUMNS = {"player":(1,3),"camera":(3,5),"effective":(5,9),"requested":(9,13),
           "focus":(13,15),"clocks":(18,19)}
SAMPLES = {480,481,482,483,487,489,490,491,511,0,31,32,33,86,87,207,224}


def differences(reference, other):
    """First, last and count of visits at which any member of the group differs."""
    result = {}
    for name,(start,stop) in COLUMNS.items():
        ticks = [a[0] for a,b in zip(reference,other,strict=True) if a[start:stop]!=b[start:stop]]
        if ticks:
            result[name] = [ticks[0],ticks[-1],len(ticks)]
    return result


def compare_opening(r, managed_changes):
    """Match the observed room requests and pose changes. Leave body action 4 after release open."""
    require(r.handoff==[1714,1791,1],"Runner handoff")
    early = [[change[0],i,0,i if i<=2 else 0,*change[4:]]
             for i,change in enumerate(r.changes[1:9],1)]
    rises = [[t,8,hp,0,1714,1981] for t,hp in r.hp]
    expected = early+rises+[[r.changes[9][0],11,32,3,*r.changes[9][4:]]]
    require(expected==managed_changes,"Managed rematch changes")
    return early+[managed_changes[-1]]


def summarize(image,r,series,predicted):
    """Discard private entry data and retain only transition landmarks, counts and digests."""
    changes = compare_opening(r,predicted[0])
    q = Probe(image,db=6)
    it = iter(predicted[1:])
    windows = {}
    for name,w in zip(LABELS,series,strict=True):
        for row,(t,v) in zip(w.rows,w.entries.items(),strict=True):
            state,cost = replay(q,v)
            require(row[0]==t and state==w.exits[t] and list(state)==row[1:15],f"Tracker exit {name} {t}")
            require(next(it)==[*state,cost],f"Managed tracker {name} {t}")
            row.append(cost)
        base = series[4 if name.startswith("hub")else 0].rows
        windows[name] = dict(visits=len(w.rows),clocks=sum(row[18] for row in w.rows),
                             changes=differences(base,w.rows),digest=digest(w.rows),
                             samples=[v for v in w.rows if v[0] in SAMPLES])
    require(next(it,None) is None,"Unexpected managed output")
    record = {k:v for k,v in vars(r).items()if k not in ("first","before_meter")}
    record["openingDigest"] = digest(r.first)
    record["firstContact"] = r.first[206:208]
    record["returnPads"] = series[4].pads
    data = dict(rom=asm.REVISIONS["X2"], revision=REVISION,controls=controls(image),route=record,managedOpening=changes,
                calls=len(predicted)-1,windows=windows)
    return json.loads(json.dumps(data))


def study(image,build):
    p=victory(image)
    series=windows(p)
    return summarize(image,p.research,series,managed(build,series))


def check(data):
    require(data["rom"]==asm.REVISIONS["X2"] and data["revision"]==REVISION, "Image or source revision")
    require(data["calls"]==1060 and sum(w["visits"] for w in data["windows"].values())==1060,
            "Tracker comparisons")
    require(digest(data)=="4316a2f0da5298befa246eb4f3f26864b06497c08c063d7aa3899013f0bdde67",
            "Changed X2 rematch camera evidence")


def render(data):
    check(data)
    r=data["route"]
    scenarios = ("Ostrich", "Omit four requests", "Omit two focus stores", "Omit all six",
                 "Return", "Omit effective top", "Omit requested top", "Omit both tops",
                 "Delay four requests by one pass")
    detail = []
    for label,key in zip(scenarios,LABELS,strict=True):
        w=data["windows"][key]
        def span(name):
            v=w["changes"].get(name)
            return f"{v[0]}–{v[1]} ({v[2]})" if v else "—"
        detail.append(f"| {label} | {w['visits']} | {w['clocks']:,} | {span('effective')} | "
                      f"{span('camera')} | {span('clocks')} |")
    sample = []
    for which,title in (("hub","Hub"),("room","Ostrich")):
        for v in data["windows"][which]["samples"]:
            sample.append(f"| {title} {v[0]} | {v[1]}, {v[2]} | {v[3]}, {v[4]} | "
                          f"{v[5]}–{v[6]} | {v[7]}–{v[8]} | {v[13]}, {v[14]} | {v[18]:,} |")
    health=", ".join(f"{t}→{hp}" for t,hp,*_ in r["hits"])
    return f"""# X2 B400 and B401 · Ostrich victory and the climb back in the hub

**B400.** The second hub arrival restores **both** top limits to 512 at t32.
The first camera position that depends on the request is t87, where the
original reaches Y765. Keeping the request at 768 holds Y768 through t224.
Writing only the request hides a second fault. It preserves the positions
here but changes the work of 50 camera passes.

**B401.** In the rematch, the final health gain is t480. The boss changes the
four requested limits and two horizontal focus targets at **t482 before
tracking**. The first camera motion is t483. Delaying the requests until
after tracking shifts eight camera samples. Leaving just the focus targets
at 128 first changes the cost at t487 and camera X at t491.

These are CPU controls on X2 USA `{data['rom']}`.
The camera planner and limit helper at `{REVISION}`
match all {data['calls']:,} measured calls with the correct input state. The
integrated loader, boss and camera handoff still need a local runtime check.
This expands the evidence for two field reports. It adds no new decoded
byte range or whole-game behavior percentage.

## Route and clock

A visit is a pass through `$00:9785` with `$D2=04`. Reset t to zero at
each room's first such pass after the transfer harness releases gameplay.
This is a CPU fixture, separate from the [Linux Crab recording control](linux-x2-rematch.md).
The [selector harness](../../../tools/parity/test_x2_crab_rematch.py) supplies
the stage grid and unlocked selection context, splits the loader at its
waits, drains presentation queues and approximates brightness. The
[Ostrich route](../../../tools/parity/test_x2_ostrich_rematch.py) supplies
movement to the upper pad. The same harness clears the transformation
window and the [projectile bridge](../../../tools/parity/test_x2_ostrich_blades.py)
answers five integer divisions. There were zero single-shot bridge commands.
The run does not simulate the PPU, an audio stream or a full scheduler.

1. Reach selector 1 at t394, then selector 8 at hub t257. The first
   contact at hub t207 snaps X from (671,767) on t206 to (680,762).
   The room loads the player at (1584,1792) and camera at (1536,1792).
2. Wait through t489. Use the equipment button at t490, short walks and
   ordinary Crystal Hunter shots. [The receiver](../native-code/x2/x2-shared-08e9e9.md)
   sees weapon 7 on each observed health decrease. X stays at 16 HP.
   The boss starts at 32. The sequence in visit→remaining HP is {health}.
3. `$2A:C016` registers [the palette worker](../native-code/x2/x2-shared-0093a8.md)
   at t1688. Run `$00:93A8` separately from the registered state with
   waits reduced to elapsed visits. The isolated worker takes
   {r['taskInstructions']:,} instructions. Feed only its observed `$58` phases
   0/1/2/3/4/5/255 at ages 0/62/154/246/368/488/520 into the stage fixture
   beginning on the following visit, and clear the task slot at exit.
   Timing across tasks remains conditional on that scheduling convention.
4. At t2270 `$08:E2FA` writes `$1FB4=01`, `$08:E2FF` writes `$1F36=80`,
   `$08:F0AE` sets `$40` in `$1FD9` and `$00:9932` selects `$D2=0E`.
   `victory(image)` returns here with D=0, S=`$01FF`, DB=6, M/X=8/8.
   Run the transfer again with no selector, mask, position or HP edits.
   Nine scans and the brightness release leave the player at (512,768)
   and camera at (384,768). `$09CC` now reads 108, versus 139 on the first arrival.
5. Repeat the same climb. The recorded position, limits, focus and player
   action fields match the first hub visit through t206. At t207 slot
   `$15A8` holds selector 7, selector 8 is absent and X continues to
   (672,767). This distinguishes a completed rematch from repeating the
   initial selector test.

## Two release sites

Addresses below are SNES bus addresses. The unheadered LoROM offsets are
`$42628` for the player call, `$0667B` for the reload, `$32BFB` for
the hub top word, `$468FE` for the meter and `$04F26` for the tracking call.
See the [checkpoint routines](../native-code/x2/x2-checkpoint-loader.md),
[records](../native-code/x2/x2-additional-checkpoints-12.md),
[meter](../native-code/x2/x2-shared-08e8fe.md) and
[scroll code](../native-code/x2/x2-camera-scroll.md) for the full listings.

```asm
08:A624  LDA $0F       ; D=$09D8, byte marker
08:A626  BPL $A62F    ; wait while bit 7 is clear
08:A628  JSL $00E67B  ; hub t32, DB=$06
00:E685  LDA $A4D9,X  ; M/X=16/16, X=$0722, read $06:ABFB
00:E688  STA $1E6A    ; effective top
00:E68B  STA $1E78    ; requested top
00:E68E  PLP          ; restore caller widths, then RTL

08:E91A  LDA #$02     ; D=$0D18, M/X=8/8, meter divider reloaded
08:E924  REP #$30     ; after selecting mode/action/step 02/04/00
08:E949  STX $1E6E    ; rematch requests left 0, right 3840
08:E94C  STY $1E70
08:E94F  LDA $0000    ; Y=1816 from the stage-12 branch
08:E952  STA $1E78
08:E955  STA $1E7E
08:E95B  STA $1E84    ; after LDA #$0040, left focus 64
08:E961  STA $1E86    ; after LDA #$00C0, right focus 192
08:E964  SEP #$30     ; byte widths before the player request

00:CF26  JSR $DDDC    ; use current limits and focus
00:DDFD  JSR $E166    ; D=$1E58, M/X=16/8, update effective limits
00:CF29  JSR $D228    ; excluded from the cost below
```

The [hub record](../native-code/x2/x2-additional-checkpoints-12.md)
at `$06:ABE7` holds 768 at +`$0A` and 512 at +`$14`.
The transfer writes the former to both tops at `$00:E609/E60C`.
The later reload touches neither camera Y nor the X limits. Ten isolated
selector calls return tops 256, 512, 1024, 1024, 1024, 1024, 1024, 1024,
1792 and 1280. Each costs 802 intrinsic master clocks with the fixture's
registers. In room 8 the deferred top equals the initial 1792.

The Ostrich meter decrements +`$34` each visit. A gain to 32 still sets
bit 7 of +`$27`. A divider of two waits. A divider of one and masked HP
32 release on both `$20` and `$A0`. Twelve controls cross these states
with HP 31 and stages 7/12. Stage 7 requests X4096–7680 and Y792.
The rematch writes its six words before `$08:DD02` and the same visit's
`$00:CF26`. At t489 the left release in `$00:E17B–E1A4` sees screen X
1584−1522=62. Subtracting 64 leaves −2 with carry clear. `ADC #$0002`
produces zero, below four, so the effective left limit takes the exact
request of zero. The right edge still advances independently.

## Measured camera results

Positions and limits are decimal pixels after each pass. The room series
uses the same opening through t489 followed by neutral input through t511.
The victory route chooses the weapon at t490. The return series uses the
post-victory state throughout. The clocks cover `$00:CF26` up to, excluding,
`$00:CF29` using the instruction cost model, with no refresh or DMA.

| Visit | Player | Camera | Effective X | Effective Y | Focus X | Clocks |
|---|---|---|---|---|---|---:|
{chr(10).join(sample)}

For the controls, suppress only the named stores in a private copy of
the probe. The delay case keeps both focus writes on time and delivers
the four request words after t482 tracking. The table shows the first
and last difference with the number of affected visits in parentheses.
The two original series have separate baselines. All player positions
match their own baseline across these windows.

| Scenario | Calls | Total clocks | Effective limits | Camera XY | Cost |
|---|---:|---:|---|---|---|
{chr(10).join(detail)}

## Handoff to XSharp

- `X2RematchRooms.cs` builds the compatibility box from word offset 20,
  including the deferred top. `JsonLevelLoader.cs` appends those records
  when only one ordinary checkpoint is present. Check the actual resource
  path, then log the active and requested tops at arrival and at the
  marker transition. Check the value seen by the first tracking call
  after that transition before changing the resource.
- `OverdriveOstrichControl` issues `StartBattle` at t482 under the observed
  t32 grounding and t206 runner handoff (1714,1791,right), using a flat
  landing at 1981 and a fixed random response. The body control agrees
  at eight earlier mode transitions and 32 health gains. This isolates
  the request timing. The handoff, terrain and player inputs were supplied.
- `OverdriveOstrich.cs` handles that request with `OnStartBattle()`.
  The reviewed `Boss.cs` and `BaseEngine.cs` path ends the introduction
  and unlocks X. No corresponding six-word publication appears in that
  path. `NativeCameraBoundsController` applies a pending stage request
  after `CompleteUpdate` and initializes focus on first entry. Check
  focus publication and both bounds before the boss-release tracking
  call. Delaying those four limits alone reproduces the eight-sample lag.
- Each helper replay imports limits and focus on the first call and at
  the release boundaries, including the later request in the delay case.
  It carries camera XY across each series, feeds the measured current
  and prior player coordinates and runs `AppendForeground` and
  `CompleteUpdate`. The 14 output words and intrinsic clock count agree
  with an independent replay of each CPU call. Stage wiring, arbitrary
  motion, lag and displayed frames remain open. No inference for X1 or X3.

## Regeneration

[Evidence](b400-b401-rematch-camera.json) records route landmarks and
digests, store rows `visit, PC, address, value, width, D, M, X`, camera
samples `visit, player XY, camera XY, effective LRTB, requested LRTB,
horizontal focus pair, player mode/step/delay, clocks` and the independent
controls. Transfer tags −1, −2 and −3 identify the first hub load, room
8 load and second hub load. Other store indices restart by room.
All numeric JSON values are decimal.

```sh
cd tools/parity
python -B native_x2_rematch_camera.py --verify
python -B -m unittest test_x2_rematch_camera
python -B native_x2_rematch_camera.py --verify --rom
python -B native_x2_rematch_camera.py --verify --build "$TRUSTED_BUILD"
```

Use the approved `XSHARP_TEST_ROM_X2` for the CPU controls or full run.
The last command also needs a trusted Release build with portable symbols
and the named source revision in local history. It verifies {len(SOURCES)}
source documents against the build. The recorded run reused unchanged
compiled dependencies. The generic boss and engine methods were checked
in source. This is a component comparison. Use `--write --build` with the
same inputs for regeneration. Keep the image and temporary memory private.
"""


def read():
    return json.loads(DEST.with_suffix(".json").read_text(encoding="utf-8"))


def main():
    cli = argparse.ArgumentParser(description=__doc__)
    action = cli.add_mutually_exclusive_group(required=True)
    action.add_argument("--verify", action="store_true")
    action.add_argument("--write", action="store_true")
    cli.add_argument("--rom", action="store_true", help="Repeat the 22 CPU controls")
    cli.add_argument("--build", type=Path, help="Trusted managed build with symbols for the full route")
    args = cli.parse_args()
    if args.write and not args.build:
        cli.error("Use --build to regenerate the full route")
    if args.build:
        data = study(asm.load_game("X2"), args.build.resolve(strict=True))
    else:
        data = read()
        if args.rom:
            require(controls(asm.load_game("X2")) == data["controls"], "Changed CPU controls")
    body = render(data)
    for ext,text in ((".md",body),(".json",json.dumps(data,sort_keys=True,indent=2)+"\n")):
        path = DEST.with_suffix(ext)
        if args.write:
            path.write_text(text,encoding="utf-8")
        else:
            require(path.read_text(encoding="utf-8")==text, "Stale "+path.name)
    print(f"X2 B400/B401 verified. CPU {bool(args.rom or args.build)}, full replay {bool(args.build)}.")


if __name__ == "__main__":
    main()

"""P01. Burner release, residual fall speed and three weapon selections."""
import argparse
from base64 import b64encode
import json
from pathlib import Path
from zipfile import ZipFile

from managed_clock_control import run_control
from managed_field_symbols import documents
from native_x2_neons_dash import P, Trace, span
from native_x2_neons_impact import REVISION, asm, dash, digest, require, route, word
from native_x2_neons_wall import MARKS, SOURCES as WALL
from native_x2_neons_reploid import material
from test_x2_bank01_pickups import foreground


DEST = dash.DEST.parent/"p01-burner-recovery"
FIRST,LAST = 341,401
ERRORS = ("Expected normal ground controls, a manual dash, jump or free fall.",
          "Expected an unobstructed X2 air dash with the original heading.",
          "Expected the stored second arm shot out of an unobstructed dry air dash.")


SOURCES = WALL + tuple("XSharp.Gameplay.X2/"+n+".cs" for n in (
    "X2AirborneBurnerTask","X2NormalGameplayClock.Teleport","X2SpawnDispatch","X2SpriteGraphicsControl",
    "X2TeleportPlayer","X2MainActorWorkPlanner")) + tuple(
    "XSharpShared/Engine/Players/X2/"+n+".cs" for n in (
    "X2SpeedBurnerDashControl","X2SpeedBurnerAuraControl","X2SpeedBurnerAuraData.g"))
PROGRAM = dash.PROGRAM.split('while(Console.ReadLine()')[0]+r'''
byte[] table=Convert.FromBase64String(Console.ReadLine());
byte[] bank05=Convert.FromBase64String(Console.ReadLine());
byte[] bank06=Convert.FromBase64String(Console.ReadLine());
byte Tile(ushort x,ushort y)
{
    int k=(x-336)>>4,h=(y-768)>>4;
    if((uint)k>=26 || (uint)h>=12) throw new InvalidDataException($"Tile {x} {y}");
    return table[26*h+k];
}
X2AirborneBurnerTask task=null;
byte selected=0x10;
X2PlayerDispatchState carried=default;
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
    var queue=new X2GraphicsTransferQueue();
    ushort inventory=0;
    for(int i=1;i<=10;i++) if((bytes[0x1FB9+2*i]&64)!=0)inventory|=(ushort)(1<<i);
    object selection=null;
    if(t>367)
    {
        var s=X2SpawnDispatch.Select(new(input.Held,input.Pressed,input.Seed.Value,0),inventory,bank06,
            B(0xab),B(0x8e),queue,selected);
        selected=s.Weapon;
        selection=new {s.Weapon,s.Clocks,fire=X2SpawnDispatch.FireWork(s.Weapon,input.Held),
            count=queue.Transfers.Length,queue.UsedUnits,queue.PlayerPaletteRequests};
    }
    object Result(X2PlayerDispatchWork result)
    {
        var r=result.Player;
        int[] fields=[r.Mode,r.Substate,r.Motion.XRaw,r.Motion.YRaw,
            unchecked((ushort)r.Motion.VelocityX),unchecked((ushort)r.Motion.VelocityY),r.Motion.AirSpeed,
            r.Motion.GravityY,r.DashBoost55,r.Flags11,r.FallFlags87,r.Descriptor20,
            r.Animation.Remaining,r.Animation.Flags,r.Animation.FrameFlags,r.Animation.ScriptAddress,r.CachedFrame,
            r.Timers.DashTime,r.Timers.StepTime];
        return new {result.IntrinsicMasterCycles,fields};
    }
    object Measure(bool project,bool carry=false)
    {
        try
        {
            var pad=project?input with {Held=(ushort)(input.Held & ~0x30),Pressed=(ushort)(input.Pressed&~0x8030)}:input;
            var r = X2PlayerDispatchWorkPlanner.MeasureNormal(carry?carried:player,pad,Tile);
            if(project) carried=r.Player;
            return Result(r);
        }
        catch(NotSupportedException e){return new {e.Message};}
    }
    object actual=null,project=null,flame=null,continuous=null;
    if(t<=367)
    {
        X2PlayerDispatchWork step;
        if(t==341)
        {
            task=new X2AirborneBurnerTask(new(0x10d8,bytes[0x10dc],bytes[0x10df]));
            var charge=new XSharp.Engine.Players.X2BusterChargeControl();
            charge.Restore(new(B(0x57),B(0x58),B(0x5b),B(0x5a),B(0x82),B(0x8e),B(0x8f)));
            step=X2PlayerDispatchWorkPlanner.ReleaseAirborneBurner(player,input,Tile,charge,queue,task);
        }
        else step=X2PlayerDispatchWorkPlanner.MeasureAirborneBurner(carried,input,Tile,task.Dash);
        actual=Result(step);
        carried=task.Visit(step.Player,queue,bank05);
        flame=new {task.HandlerMasterCycles,task.Active,task.CanDamage,image=task.Sprite?.Frame??255,
            charged=carried.Arm.Charged7D,active=carried.Shot.Active35};
    }
    else
    {
        actual=Measure(false);
        continuous=Measure(false,true);
        project=Measure(true,true);
    }
    object late;
    try
    {
        late=X2LatePlayerWorkPlanner.Measure(W(0x22),W(0x24),W(5),W(8),unchecked((short)W(28)),
            v[0x11],v[0x2f],v[0x64],W(0x20),Tile);
    }
    catch(NotSupportedException e){late=new {e.Message};}
    Console.WriteLine(JsonSerializer.Serialize(new {t,actual,continuous,project,flame,selection,late}));
}
'''


def controls(image):
    output={}
    for name,weapon,keys,edges,arms,marker in (
          ("burner",0x10,0,0,True,64),("withoutMarker",0x10,0,0,True,0),
          ("noUpgrade",0x10,0,0,False,64),("plain",0,0,0,False,64),("upgraded",0,0,0,True,64),
          ("previous",0x10,32,32,True,64),("keep",12,32,0,True,64),
          ("reset",12,48,16,True,64),("heldPair",0,48,0,True,64),
          ("next",0,16,16,True,64)):
        q=dash.arm(image,0)
        q.d=0
        q.trace=Trace(q)
        q.put(0x1FD0,0x6b if arms else 0x69)
        for i in (1,4,6,8,10):
            q.put(0x1fb9+2*i,0xdc)
        dash.X2Bank08Player.terrain(q,[])
        for k,v in [(2,8),(3,2),(15,0x82),(17,0x62),(19,3),(23,0x9B),(0x2B,0),
                    (0x33,weapon),(0x4E,7),(0x50,255),(0x52,255),(0x55,16),(0x57,150),
                    (0x69,64),(0x7E,marker),(0x7F,2),(0x80,4),(0x82,4),(0xA4,27)]:
            q.put(P+k,v)
        for k,v in [(20,0xa530),(26,1141),(28,-576),(0x36,0x100|keys),
                    (0x38,0x100|keys&~edges),(0x3a,edges),(0x31,0x9609),(0x5c,1141)]:
            q.put(P+k,v&65535,2)
        dash.empty_queues(q)
        q.run(0xcea4,stop=(0xcea8,),limit=5000)
        r=span(q,P)
        tr=q.trace.start
        output[name]=[q.trace.elapsed,tr[0x089470]-tr[0x08946D],tr[0x08947B]-tr[0x089470],
                      tr[0x089605]-tr[0x089602],r[0x33],q.byte(0xa4)//8,q.byte(0x1f38),q.byte(0xa2),
                      word(r,5),word(r,8),r[0x57],r[0x58]]
    return output


class Window(route.Workers):
    def append(self,pc):
        p = self.p
        t = p.display
        if FIRST<=t<=LAST and pc in MARKS:
            stamps = p.times.setdefault(t,{})
            require(pc not in stamps,"Repeated command boundary")
            stamps[pc] = self.elapsed
            if pc==0xCEA4:
                def mask(base,count,stride):
                    return sum(bool(p.word(base+i*stride))<<i for i in range(count))
                p.entry[t] = [p.byte(0x9CC),p.word(0x9D6),mask(0x1818,40,32),mask(0x10D8,9,64),p.byte(0x1FC9)]
            if pc in (0x08946D,0x089470):
                p.select[t,pc] = [p.byte(P+0x33),p.byte(0xA4)//8,p.byte(0x1F38),p.byte(0xA2)]
            if pc in (0xCEA4,0xCEA8,0xCEBD,0xCF1A,0xCF1E,0xCF26):
                p.bodies[t,pc] = span(p,P)
                p.weapon[t,pc] = bytes(p.byte(0x10D8+i)for i in range(64))
        super().append(pc)


def follow(image,movie):
    p,phase,pc,offset,pads = route.start(image,movie,"MB")
    p.times,p.entry,p.bodies,p.weapon,p.select = {},{},{},{},{}
    p.trace = Window(p,None)
    rows = list(route.game.advance(p,phase,pc,offset,pads[:LAST-route.FIRST+1]))
    return p,rows


def compare(base,root,rows):
    events,proof = route.full.paired(base,root,"MB")
    keep = [e for e in events if e["pc"] not in route.full.WEAPON]
    by_frame = route.moth.grouping(keep,route.full.END["MB"])
    ports = route.full.writes(base/"MB"/"normal","MB")
    requests = route.moth.transfer_rows(ports[1:],route.full.END["MB"])
    memory = (root/Path(route.full.live.MOVIES["MB"][1]).stem/"scene-memory.bin").read_bytes()
    count = 0
    for row in rows:
        t = row.phase.display
        route.game.compare(row,by_frame[t],requests[t],memory)
        count += len(row.schedule)
    return [len(rows),count,proof["callbacks"]]


def frames(v):
    return [v[2],v[3],word(v,5)*256+v[4],word(v,8)*256+v[7],word(v,26),word(v,28),
            word(v,0x5C),v[0x1E],v[0x55],v[0x11],v[0x87],word(v,0x20),v[19],v[15],
            v[23],word(v,20),v[0xA4],v[0x52],v[0x4E]]


def managed(build,image,low,p):
    q = foreground(image,1)
    table = bytes(material(q,336+16*i,768+16*j) for j in range(12) for i in range(26))
    raw = [*documents(build,SOURCES,revision=REVISION),b64encode(table).decode(),
           *(b64encode(image[32768*i:32768*(i+1)]).decode() for i in (5,6))]
    for t in range(FIRST,LAST+1):
        mem = low[t-1]
        entry = p.bodies[t,0xCEA4]
        terrain = p.bodies[t,0xCF1A]
        logic,seed,small,weapons,_ = p.entry[t]
        raw.append(" ".join(map(str,(t,b64encode(mem).decode(),word(entry,0x36),word(entry,0x3A),
                                    logic,small,seed,weapons,b64encode(terrain).decode()))))
    return [json.loads(v) for v in run_control(build,PROGRAM,raw,x2_gameplay=True)]


def replay(image,p,low,pads):
    """Independent local player, first actor pool and terrain per prior state."""
    q = dash.initialize(image,low[FIRST-1])
    evidence = bytearray()
    for t,held in enumerate(pads,FIRST):
        tl = p.times[t]
        require(tuple(tl)==MARKS and held==word(p.bodies[t,0xCEA4],0x36), f"Player entry {t}")
        q._ram.update(enumerate(low[t-1],0x7E0000))
        q.s,q.a,q.x,q.y = 0x136,0,0,0
        q._status(0x36)
        cost = dash.dispatch(q,held)
        require(cost==tl[0xCEA8]-tl[0xCEA4] and
                all(q.trace.start[k]==tl[k]-tl[0xCEA4] for k in MARKS[:9]),f"Early clocks {t}")
        for stop in (0xCEA8,0xCEBD):
            if stop==0xCEBD:
                q.run(0xCEA8,stop=(0xCEBD,),limit=5000)
                require(q.trace.elapsed==tl[0xCEBD]-tl[0xCEA8] and
                        (0x02B04C in q.trace)==(t<=367),f"Weapon clocks {t}")
            v = span(q,P)
            weapon = bytes(q.byte(0x10D8+i) for i in range(64))
            require(v==p.bodies[t,stop] and weapon==p.weapon[t,stop], f"Weapon result {t}")
            evidence.extend(v+weapon)
        # The local probe skips the charge effect and the remaining pools.
        if t==341:
            require(q.byte(P+0xA5)==1,"Unexpected prior particle latch")
            q.put(P+0xA5,0)
        require(span(q,P)==p.bodies[t,0xCF1A], f"Intervening change {t}")
        q.run(0xCF10,stop=(0xCF26,),limit=6000)
        require(q.trace.elapsed==tl[0xCF26]-tl[0xCF10] and
                all(q.trace.start[k]==tl[k]-tl[0xCF10] for k in MARKS[11:-1]), f"Terrain clocks {t}")
        v = span(q,P)
        require(v==p.bodies[t,0xCF1E]==p.bodies[t,0xCF26]==low[t][P:P+192], f"Terrain {t}")
        evidence.extend(v)
    return dash.sha(evidence)


def describe(p,records):
    rows = []
    for t,r in zip(range(FIRST,LAST+1),records,strict=True):
        tl = p.times[t]
        early = tl[0xCEA8]-tl[0xCEA4]
        scan = tl[0xCEBD]-tl[0xCEA8]
        late = tl[0xCF1E]-tl[0xCF1A]
        selector = tl[0x089470]-tl[0x08946D]
        charge = tl[0x089605]-tl[0x089602]
        v = p.bodies[t,0xCEA8]
        z = p.bodies[t,0xCEBD]
        end = p.bodies[t,0xCF1E]
        shot = p.weapon[t,0xCEBD]
        expected = frames(v)
        require(r["t"]==t and r["late"]==dict(IntrinsicMasterCycles=late,
                X=word(end,5),Y=word(end,8),Contacts2B=end[0x2B]), f"Terrain work {t}")
        active = bool(shot[0])
        damage = active and shot[48]==0
        visible = shot[23]&127 if active and shot[1]!=10 else 255
        if t<=367:
            require(r["actual"]==dict(IntrinsicMasterCycles=early,fields=expected),f"Carried motion {t}")
            require(r["flame"]==dict(HandlerMasterCycles=scan-2862,Active=active,CanDamage=damage,
                                     image=visible,charged=z[0x7D],active=z[0x35]),f"Carried flame {t}")
            delta = 0
        else:
            a,b = (p.select[t,k] for k in (0x08946D,0x089470))
            count,units,palettes = (y-x for x,y in zip(a[1:],b[1:]))
            fire = tl[0x08947B]-tl[0x089470]-498
            require(r["selection"]==dict(Weapon=v[0x33],Clocks=selector,fire=fire,count=count,
                                          UsedUnits=units,PlayerPaletteRequests=palettes),f"Selection {t}")
            delta = selector-740 + charge-900 + fire
            if t==LAST:
                require(all(r[k]==dict(Message=ERRORS[2]) for k in ("actual","continuous","project")),
                        "Unexpected ordinary fire acceptance")
                delta = None
            else:
                require(charge==968,f"Phase zero charge {t}")
                motion = dict(IntrinsicMasterCycles=early-delta,fields=expected)
                require(r["project"]==motion,f"Projected movement {t}")
                if t<=376 or 386<=t<=394:
                    require(r["actual"]==r["continuous"]==motion and delta==68,f"Baseline {t}")
                else:
                    require(r["actual"]==dict(Message=ERRORS[int(t>=395)]) and
                            r["continuous"]==dict(Message=ERRORS[int(t in (395,398))]),f"Input guard {t}")
        signed = lambda w:(w^0x8000)-0x8000
        rows.append([t,early,scan,late,selector,charge,delta,*expected[:4],signed(expected[4]),
                     signed(expected[5]),expected[6],v[0x33],v[0x57],v[0x58],v[0x87],v[0x52],
                     v[23]&127,v[19],word(v,20),z[0x35],z[0x7D],shot[0],shot[1],shot[10],shot[48]])
    return rows


def inputs(base):
    movie = base/"MB"/"normal"/"recording.bk2"
    require(route.full.live.digest(movie).upper()==route.full.live.reference("MB")["movie_sha256"].upper(),
            "Wrong private recording")
    with ZipFile(movie) as z:
        log = z.read("Input Log.txt").decode("utf-8-sig").splitlines()
    require(log[:2]==["[Input]",dash.KEY] and log[-1]=="[/Input]" and len(log)==800,"Input layout")
    return movie,dash.read_pads(log,FIRST,LAST)


def summarize(image,p,low,pads,observations,records):
    state = replay(image,p,low,pads)
    changes = [[t,p.select[t,0x08946D],p.select[t,0x089470]] for t in (377,379,395)]
    require(p.entry[341][-1]==0x5C and p.entry[342][-1]==0x5A,"Burner energy")
    return dict(rom=asm.REVISIONS["X2"],revision=REVISION,observations=observations,state=state,
                managed=digest(records),rows=describe(p,records),controls=controls(image),changes=changes)


def study(image,base,root,build):
    movie,pads = inputs(base)
    p,rows = follow(image,movie)
    observations = compare(base,root,rows)
    low = {r.phase.display:r.low for r in rows}
    records = managed(build,image,low,p)
    return summarize(image,p,low,pads,observations,records)


def check(data):
    require(data["rom"]==asm.REVISIONS["X2"] and data["revision"]==REVISION,"Wrong revisions")
    require(data["observations"]==[213,5538,24357],"Incomplete paired reference")
    require(data["changes"]==[[377,[16,0,0,0],[12,2,32,2]],
                              [379,[12,0,0,0],[0,0,0,1]],
                              [395,[0,0,0,0],[2,4,32,2]]],"Changed weapon or transfer counts")
    prev = None
    for t,r in zip(range(FIRST,LAST+1),data["rows"],strict=True):
        require(len(r)==28 and r[0]==t and r[6]==(0 if t<=367 else None if t==401 else
                {377:20468,378:114,379:10732,395:22428}.get(t,68)),f"Work replacement {t}")
        require(r[14]==(16 if t<377 else 12 if t<379 else 0 if t<395 else 2),f"Selection {t}")
        require(r[15:18]==([0,2,0] if t==401 else [150,0,4 if t==367 else 0]),f"Charge fields {t}")
        require(r[22:24]==([1,1] if t<=366 else [1,0] if t==401 else [0,0]),f"Shot count {t}")
        if 342<=t<=366:
            require(r[9]==prev[9]+1141 and r[10]==prev[10] and r[18]==((365-t)&255), f"Flame dash {t}")
        if 368<=t<=393:
            vy = -64*min(23,t-367)
            require(r[7:9]==[8,2] and r[9:14]==[prev[9]+1141,prev[10]-vy,1141,vy,1141],
                    f"Unassisted fall {t}")
        if 394<=t<=401:
            require(r[7:9]==[84,1] and r[9:14]==[prev[9]+885,prev[10],885,-192,885] and
                    r[18]==409-t, f"Manual dash {t}")
        prev = r
    require(digest(data)=="af4068969030094e32512bd51f1518fcb5094e4c5ea5d4c27884bdd269098a68",
            "Changed recovery receipt")


def render(data):
    check(data)
    repo = "https://github.com/sharivan/XSharp/blob/"+REVISION+"/"
    src = repo+"XSharp.Gameplay.X2/"
    keep = (341,342,365,366,367,368,369,376,377,378,379,390,393,394,395,398,400,401)
    table = []
    for r in data["rows"]:
        if r[0] in keep:
            table.append(f"| {r[0]} | {r[0]-188} | {r[1]:,} | {r[2]:,} | {r[3]:,} | `{r[7]:02X}/{r[8]:02X}` "
                         f"| {r[9]>>8}, {r[10]>>8} | {r[11]}, {r[12]} | `{r[19]:02X}`, {r[20]} |")
    samples = "\n".join(table)
    return f"""# P01 · X2 USA · Burner, the first fall after release

**On display 368, keep horizontal speed `$0475` and charge 19,388
master clocks for the player.** The ordinary movement planner gives
the same 19 checked fields and 19,320 clocks. The missing 68 are in
the idle charge call. They recur on every display through 400.

The [historical movie review]({repo}docs/parity/cloud-reviews/movie-followup.md)
flagged the player image at 341. The [current Burner path]({src}X2AirborneBurnerTask.cs#L108-L225)
at `{REVISION[:9]}` agrees there. The player keeps frame `19` hex,
countdown 2 and script `A51D` on 341. The carried flame already has
its first frame. X switches to frame `36` hex on 342.

## What to carry past admission 179

The [entrance test]({repo}XSharp.Tests/X2TeleportPlayerTests.cs#L304-L326)
stops Burner at display 367. The following checks isolate movement and
selection with the same gameplay assembly. They leave the controller
and stage owners in the complete engine clock open.

* Begin from the prior native player on 340. Release and carry the flame
  through 367. All 27 early costs, 19 player fields per visit and flame
  handler costs match. The flame check also covers active and charged
  counts, lifetime, damage gate and submitted image.
* For 368–400 the default [normal dispatch]({src}X2PlayerDispatchWorkPlanner.cs#L80-L161)
  accepts 18 visits on 368–376 and 386–394. All 18 return the expected
  player fields but undercount by 68. The other 15 have a shoulder held.
  Reimporting an isolated snapshot on 395–400 additionally loses the
  manual dash marker. Carrying the projected state preserves it.
* A separate diagnostic keeps the player returned by the preceding step.
  Route the shoulder bits to [Select and FireWork]({src}X2SpawnDispatch.cs#L42-L131).
  For movement alone omit the shoulders and the Jump edge on 398,
  retaining Jump held. The existing planner then agrees on all 33
  movement records. Adding the measured substitutions below reproduces
  every early cost. This is an offline composition of separate helpers.
* On 401 Fire requests an ordinary Crystal Hunter from selection 02.
  Both the isolated and carried controls enter [BeginSecondArm]({src}X2PlayerDispatchWorkPlanner.Arm.cs#L189-L217)
  and reject this input. The old branch tests the Fire edge during mode
  54 before checking the selected special weapon. Keep this as a
  separate case. The late terrain planner still agrees on all 61
  costs, integer positions and contact masks given native inputs.

## Substitutions for these 33 visits

For each projected player cost, replace the ordinary 740 with the
selector cost, include the selected weapon's FireWork, and replace 900
with 968 for the `$08:9602` call. The three selector costs come from
the unmodified helper with the real inventory and preceding selection.
The [teleport charge helper]({src}X2TeleportPlayer.cs#L140-L153)
already recognizes 968 in idle phase zero.

| Display | Offset before → after | Selector | FireWork | Add to projection | Descriptors | Units | Player palette requests |
|---|---|---:|---:|---:|---:|---:|---:|
| 377 | `10 → 0C` | 21,094 | 46 | 20,468 | 2 | 32 | 2 |
| 378 | `0C → 0C` | 740 | 46 | 114 | 0 | 0 | 0 |
| 379 | `0C → 00` | 11,404 | 0 | 10,732 | 0 | 0 | 1 |
| 395 | `00 → 02` | 23,100 | 0 | 22,428 | 4 | 32 | 2 |
| Other visits | unchanged | 740 | 0 | 68 | 0 | 0 | 0 |

The recording owns inventory indices 1, 4, 6, 8 and 10. A first
shoulder press steps back from 8 through the missing index 7 to 6.
The second edge with both shoulders held resets the index to zero.
Holding the pair causes no further reset. The next forward edge selects
index 1. The normal actor allocation on 401 observes that choice.

An independent CPU fixture holds the motion and timer inputs fixed.
With no arm upgrade, selection zero costs 900 for `$BBD1` and the
Burner costs 758 because it takes charge cancellation. With the arm
upgrade, both cost 968. Clearing only the dash marker in the falling
fixture leaves the result unchanged. The +68 correction is limited to
the measured arm, idle phase, unblocked controls and empty shot count.

## ROM path

Offsets use the unheadered X2 USA LoROM. For player work D=`09D8`,
DB=06, A8 and X8 unless specified. The even value at `+33` is the
weapon selection. `+35` counts actions and `+7D` counts charged
projectiles. Their extended lifetime includes the last invisible pass.

| Bus | File | Observed instruction and consequence |
|---|---|---|
| `08:B6E7` | `0436E7` | `LDA $35 / CMP $67 / BCS $B6E2` rejects a full selection. On 341 the first free weapon header is `$10D8`, ID `17`. The high energy byte `$1FC9` changes from `5C` to `5A`. |
| `02:B04C` | `01304C` | With D=`10D8`, `LDX $01` indexes the state words at `B051`. The initial visit writes `DE` to player `+A3`. State 0A survives the invisible pass on 366 and releases both counts on 367. |
| `08:AD01` | `042D01` | `INC $03 / LDA #$FF / STA $1D` preserves the lower Y rate byte. `LDA #$18 / STA $52` seeds the dash. The first decrement leaves 23. Underflow after 25 steps still includes horizontal motion. |
| `08:BA79` | `043A79` | `LDA $5E / BIT #$04` finds no support on 366 and selects mode 56. Steering out on 367 reaches `$9E0E TSB $87` with mask 04 and returns to mode 08. VX and VY are zero, air speed `+5C` remains 1,141. |
| `08:98AB` | `0418AB` | `LDA #$02 / STA $03 / LDA #$04 / BIT $87 / BNE $98BA`. `TRB $87` consumes bit 2. Request animation 4F and skip `JSR $BE74`. The fall uses the retained rate until 393. |
| `08:9602` | `041602` | `JSR $BBD1` visits `$BDDF` and `$BE18`. With `+7D=0` and `$1FD0 & 2` set, `$BBE0 BNE $BBE6` skips the special selection cancellation. `LDX $58 / JMP ($BC0D,X)` selects `BC19`. `LDA #$40 / BIT $37 / BEQ $BC25` takes the idle return. |
| `08:946D` | `04146D` | `JSR $BECC` consults mapped edges in `+36..+3B`. `$BF56` handles a new special, `$BF38` the return to zero. `$BF7D LDA $33 / LSR A / TAX / LDA $AF56,X / STA $67` caches the selected action limit. |
| `08:9D04` | `041D04` | `LDX $03 / BNE $9D45` skips initialization on later visits. On 394 `STA $1D` replaces only the high byte, changing VY from `FA40` to `FF40`. Motion uses the new horizontal speed 885. |
| `08:9D51` | `041D51` | `LDA $3B / BIT #$40` recognizes Fire on 401. `LDA #$13 / JSR $B6E7` precedes the normal dash step. The projectile ID is 07. `+35` increments and `+7D` stays zero. |

See the annotated [dash](../native-code/x2/x2-air-dash.md),
[arm and weapon limits](../native-code/x2/x2-weapon-slots.md),
[carried flame](../native-code/x2/x2-pool-f90d-17.md) and
[first selection](p01-moth-switch.md) for the shared code.

## Display and admission numbers

All three columns are intrinsic CPU master clocks. Early spans
`$00:CEA4–CEA8`, pool spans `CEA8–CEBD`, late spans `CF1A–CF1E`.
The pool costs 2,462 when empty. One active weapon adds 400 plus
its handler. Intervening owners, DMA and refresh are separate.
The mode, integer positions, signed 1/256 pixel rates (positive Y up)
and image/countdown come from the early return. Image is hexadecimal.

| Display | Admission | Early | Pool | Late | Mode/step | X, Y | VX, VY | Image, ticks |
|---:|---:|---:|---:|---:|---|---|---|---|
{samples}

## Evidence and reproduction

The [receipt](p01-burner-recovery.json) checks 213 native displays
from 189 through 401. All 8 KiB of low WRAM per display, 5,538 common
callbacks and DMA requests agree with the paired reference. The full
paired recording has 24,357 callbacks. Local CPU controls independently
repeat 61 player, weapon pool and late terrain calls from each preceding
observation and the mapped input. On 341 the isolated control clears the
known particle latch between pools. The integrated replay handles the
intervening owners. A matching animation index alone cannot certify
the composed image, or resolve the historical host's full movie result.

Rows store display, early/pool/late clocks, selector and charge clocks,
delta from the projected movement (null on 401), mode, step, raw X/Y,
signed VX/VY, air speed, weapon, counter, charge phase, fall flags,
dash timer, image, countdown, script, active and charged counts,
weapon occupancy, routine, ID and `+30`. Inactive slots retain stale
bytes. Selector tuples store selection, descriptor count, units and
palette requests. Synthetic controls store total, selector, tail to
`947B`, charge, selection, descriptor count, units, palette requests,
integer X/Y, counter and phase.

```sh
cd tools/parity
python -B native_x2_burner_recovery.py --verify
python -B -m unittest test_x2_burner_recovery
python -B native_x2_burner_recovery.py --verify --rom
python -B native_x2_burner_recovery.py --verify --private "$PAIRED" \\
  --reference-dir "$LOW_SERIES" --build "$TRUSTED_BUILD"
```

Use the approved local `XSHARP_TEST_ROM_X2`, paired Moth observations,
independent scene-memory series and a trusted Release build with portable
symbols. The control checks 23 source documents at `{REVISION[:9]}`.
The measured gameplay and shared builds use a `ce0f310a6` base
assembly with the same two checked charge source files. Use `--write`
with the private arguments to regenerate. Keep images, builds,
recordings and raw memory outside version control.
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
    print(f"X2 Burner recovery 341–401 verified. CPU {bool(args.rom or args.private)}, full replay {bool(args.private)}.")


if __name__ == "__main__":
    main()

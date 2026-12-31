"""P01. Burner 401–445, player clocks through shot admission, landing and launch."""
import argparse
from base64 import b64encode
import json
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import documents
from native_x2_burner_recovery import frames
from native_x2_burner_crystal import Observer, compare, inputs, route, asm, word, dash, require, digest, P, W, span, Probe, Trace
from native_x2_neons_impact import REVISION
from native_x2_neons_wall import MARKS, SOURCES as WALL
from native_x2_neons_reploid import material
from test_x2_bank01_pickups import foreground


DEST = dash.DEST.parent/"p01-burner-player"
FIRST,LAST = 401,445
GATES=(0x089436,0x08943A,0x089493,0x0898DC,0x0898E2,0x08BA31,0x089CBD,0x089CC3,0x089CC7,0x089CCF,0x089CCC,0x08B9C8,
       0x089D59,0x089D5C,0x089CBA,0x08B711,0x08B715,0x08B717,0x08B837,0x08B85C,0x08B853,0x08B8B8,0x08B8BB,0x08B8C6,
       0x08B90C,0x08B923,0x08B926,0x08B71A,0x08B720,0x08B723,0x08B735,0x08B76B,0x08B77D,0x08B795,
       0x08B930,0x08B937,0x08B93B,0x08B954,0x08C65F,0x08C30A,0x08C30C)


class Window(Observer):
    def append(self,pc):
        p=self.p
        t=p.display
        if FIRST<=t<=LAST and pc in MARKS+GATES:
            if pc==0xCEA4:
                def mask(base,count,stride):
                    return sum(bool(p.word(base+i*stride))<<i for i in range(count))
                p.entry[t]=[p.byte(0x09cc),p.word(0x09d6),mask(0x1818,40,32),mask(W,9,64)]
            if pc in (0x089D5C,0x089CBD) and t in (401,419):
                p.emit[t]=[p.word(0x1fba),p.byte(P+0x35),p.byte(P+0xaa),p.byte(0x1f1e),p.byte(P+0x50),
                           p.byte(P+19),p.byte(P+23),p.word(P+20),W if p.byte(W) and p.byte(W+10)==7 else 0,p.byte(W+0x3c)]
            p.times.setdefault(t,{}).setdefault(pc,[]).append((self.elapsed,p.p,p.a,p.x,p.y,p.db,p.d))
        super().append(pc)


def follow(image,movie):
    p,phase,pc,offset,pads=route.start(image,movie,"MB")
    p.probes,p.marks,p.times,p.entry,p.emit={},{},{},{},{}
    p.trace=Window(p,None)
    rows=list(route.game.advance(p,phase,pc,offset,pads[:LAST-route.FIRST+1]))
    return p,rows


def launch(image,*,ground=False,active=0,mask=0,total=0,energy=None,equip=0x6B,slots=0,busy=0,gate=0):
    q=Probe(image,db=6,d=P,a=0x13,p=4)
    q.trace=Trace(q)
    for off,val in ((15,1 if ground else 0x83),(17,98),(19,1),(22,24),(23,0x3a if ground else 0xb8),
                    (0x33,2),(0x35,active),(0x3d,gate),(0x50,0 if ground else 255),(0x55,16),(0x67,1),
                    (0x7e,64),(0xa5,mask),(0xaa,total)):
        q.put(P+off,val)
    q.put(P+20,0xa62d if ground else 0xa61d,2)
    q.put(0x1fd0,equip)
    q.put(0x1f1e,busy)
    q.put(0x1fba,energy if energy is not None else (0x5b00 if ground else 0x5c00),2)
    for i in range(slots):
        q.put(W+64*i,1)
    site=0x089cba if ground else 0x089d59
    q.run(site,stop=(site+3,),limit=1500)
    return q


def result(q):
    slots=[W+64*i for i in range(9) if q.byte(W+64*i+10)==7 and q.byte(W+64*i)]
    k=slots[0] if slots else 0
    return [q.trace.elapsed,q.word(0x1fba),q.byte(P+0x35),q.byte(P+0xaa),q.byte(0x1f1e),
            q.byte(P+0x50),q.byte(P+19),q.byte(P+23),q.word(P+20),k,q.byte(k+0x3c) if k else 0]


def cases(image):
    return {name:result(launch(image,**args)) for name,args in (
        ("air",{}),("ground",dict(ground=True)),("total2",dict(total=2)),("total3",dict(total=3)),
        ("active",dict(active=1)),("busy",dict(busy=1)),("locked",dict(mask=4)),
        ("firstFree",dict(slots=1)),("lastFree",dict(slots=8)),("full",dict(slots=9)),
        ("enhanced",dict(equip=0x6f)),("empty",dict(energy=0x4000)),("nearlyEmpty",dict(energy=0x40ff)),
        ("one",dict(energy=0x4100)),("lateGate",dict(gate=1)))}


def support(image,*,tile=0,actor=0xC4,jump=True,ceiling=False):
    q=Probe(image,db=6,d=P,p=4)
    q.trace=Trace(q)
    for off,val in ((2,0x14),(3,1),(0x2b,tile),(0x2c,actor),(0x3b,128 if jump else 0),
                    (0x55,16),(0x69,64)):
        q.put(P+off,val)
    for off,val in ((5,743),(8,856),(32,0xb045),(34,743),(36,856)):
        q.put(P+off,val,2)
    dash.X2Bank08Player.terrain(q,[(743,836,0x3b)] if ceiling else [])
    q.run(0x089436,stop=(0x08943C,))
    mark=q.trace.elapsed
    q.run(0x089CBD,stop=(0x08B9C8,0x089CDB,0x089CD5),limit=800)
    return [mark,q.byte(P+0x5e),q.trace.elapsed,q.pc,q.word(P+0x20),int(0x089ccf in q.trace),int(0x089cc3 in q.trace)]


def gates(image):
    return {name:support(image,**kw) for name,kw in (
         ("jump",{}),("leave",dict(actor=0)),("tile",dict(tile=4,actor=0)),("noEdge",dict(jump=False)),
         ("fall",dict(jump=False,actor=0)),("blocked",dict(ceiling=True)),("blockedFall",dict(ceiling=True,actor=0)))}


def select(image,active=0,total=0,retained=0):
    q=Probe(image,db=6,d=P)
    q.trace=Trace(q)
    for k,v in ((P+0x33,2),(P+0x35,active),(P+0x7E,64),(P+0xaa,total),(0x1f45,retained)):
        q.put(k,v)
    q.run(0x08946d,stop=(0x089470,),limit=200)
    return q.trace.elapsed


def timer(image,value):
    q=Probe(image,db=6,d=P,a=0x4a)
    q.trace=Trace(q)
    for k,v in ((15,0x82),(17,0x62),(19,4),(22,0x18),(23,0xA2),(0x50,value)):
        q.put(P+k,v)
    q.put(P+20,0xa5ce,2)
    q.run(0x08b930,stop=(0x08c65f,),limit=800)
    return [q.trace.elapsed,q.pc,q.byte(P+0x50),q.word(P+20),q.byte(P+23),q.byte(P+19)]


def controls(image):
    return dict(launch=cases(image),support=gates(image),
                select=[select(image,*x) for x in ((0,0,0),(0,1,0),(1,0,0),(1,1,1),(0,1,1),(0,0,1))],
                timer=[timer(image,n) for n in (255,16,1,0)])


SOURCES = WALL+("XSharp.Gameplay.X2/X2NormalStageTasks.cs",)
PROGRAM=dash.PROGRAM.split("while(Console.ReadLine()")[0]+r'''
XSharp.Engine.Players.X2BusterChargeControl charge=new();
byte[] table=Convert.FromBase64String(Console.ReadLine());
byte Tile(ushort x,ushort y)
{
    int k=(x-608)>>4,h=(y-816)>>4;
    if((uint)k>=12 || (uint)h>=10) throw new InvalidDataException($"Tile {x} {y}");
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
    if(t==401) charge.Restore(state);
    bool matched=charge.Snapshot==state;
    var emit=charge.StepSpecial((input.Held&0x4000)!=0,(input.Pressed&0x4000)!=0,B(0x7d)!=0,true,true,input.LogicCounter);
    var c=charge.Snapshot;
    int[] after=[c.Counter,c.Phase,c.PaletteLevel,c.PaletteTimer,c.PaletteIndex,c.FirstStored,c.SecondStored];
    object Measure(bool project,bool floor=false,bool charging=false)
    {
        try
        {
            var source=project?player with { Shot=default, Arm=default } : player;
            var pad=project?input with { Held=(ushort)(input.Held & ~0x4030),Pressed=(ushort)(input.Pressed & ~0x4030) } : input;
            if(project && player.Mode==0x54)
                source=source with { Arm=source.Arm with {Active7E=(byte)(B(0x7e)&64)} };
            if(floor)source=source with { Contacts2B=4 };
            X2PlayerDispatchWork result;
            if(charging)
            {
                var part=new XSharp.Engine.Players.X2BusterChargeControl();
                part.Restore(state);
                result=X2PlayerDispatchWorkPlanner.MeasureCharging(source,input,Tile,part,new(),true);
                if(part.Snapshot!=c)throw new InvalidDataException($"Charge drift {t}");
            }
            else result=X2PlayerDispatchWorkPlanner.MeasureNormal(source,pad,Tile);
            var r=result.Player;
            int[] fields=[r.Mode,r.Substate,r.Motion.XRaw,r.Motion.YRaw,
                unchecked((ushort)r.Motion.VelocityX),unchecked((ushort)r.Motion.VelocityY),r.Motion.AirSpeed,
                r.Motion.GravityY,r.DashBoost55,r.Flags11,r.FallFlags87,r.Descriptor20,
                r.Animation.Remaining,r.Animation.Flags,r.Animation.FrameFlags,r.Animation.ScriptAddress,r.CachedFrame,
                r.Timers.DashTime,r.Timers.StepTime];
            return new {result.IntrinsicMasterCycles,fields};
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
    var actual=Measure(false);
    var project=Measure(true);
    var floor=t>=440?Measure(true,true):null;
    var charged=t>=440?Measure(true,t>=441,true):null;
    Console.WriteLine(JsonSerializer.Serialize(new {t,after,matched,shot=emit.Shot.HasValue,emit.StartSound,
        loaded=new int[]{player.Shot.Timer50,player.Shot.Active35,player.Arm.Weapon33,player.Contact2C},
        actual,project,floor,charged,late}));
}
'''

def managed(image,build,p,low):
    q = foreground(image,1)
    table = bytes(material(q,608+16*i,816+16*j) for j in range(10) for i in range(12))
    raw = [*documents(build,SOURCES,revision=REVISION),b64encode(table).decode()]
    for t in range(FIRST,LAST+1):
        mem=low[t-1]
        entry=p.marks[t,0xcea4][1]
        terrain=p.marks[t,0xcf1a][1]
        logic,seed,small,weapons=p.entry[t]
        raw.append(" ".join(map(str,(t,b64encode(mem).decode(),word(entry,0x36),word(entry,0x3a),
               logic,small,seed,weapons,b64encode(terrain).decode()))))
    return [json.loads(v) for v in run_control(build,PROGRAM,raw,x2_gameplay=True)]


ERRORS = ("Expected the stored second arm shot out of an unobstructed dry air dash.",
          "Expected an unobstructed X2 air dash with the original heading.",
          "Expected normal ground controls, a manual dash, jump or free fall.",
          "Unsupported X2 jump contact or turn.",
          "Turn, collision or support loss requires another path.")


def replay(q,mem,held,*,tile=None,actor=None):
    q._ram.update(enumerate(mem,0x7E0000))
    q.s,q.a,q.x,q.y = 0x136,0,0,0
    q._status(0x36)
    if tile is not None:
        q.put(P+0x2B,tile)
    if actor is not None:
        q.put(P+0x2C,actor)
    cost = dash.dispatch(q,held)
    return cost,span(q,P),q.trace.start


def alternatives_early(q,low,p):
    """Separate the two fire edges, dash release and shared attachment count."""
    results = {}
    for t in (401,419):
        v = p.marks[t,0xCEA4][1]
        cost,b,s = replay(q,low[t-1],word(v,0x36)&~0x4000)
        require(0x08B6E7 not in s and b[0x50]==255 and b[0x35]==0, f"No Fire {t}")
        results["noFire"+str(t)] = [cost,s[0x089605]-s[0x089602],s[0x08C65F]-s[0x08B930],
                                      s[0x0894AD]-s[0x0894A9]-6 if 0x0894A9 in s else 0,
                                      b[23],word(b,20)]
    for t in (406,407):
        held = word(p.marks[t,0xCEA4][1],0x36)
        for name,actor,pad in (("recorded",0,held),("dash",0,held|128),("noDirection",0,held&~0x300),
                               ("floor",4,held)):
            cost,v,s = replay(q,low[t-1],pad,actor=actor)
            results[name+str(t)] = [cost,v[2],v[3],word(v,5)*256+v[4],word(v,8)*256+v[7],
                                  (word(v,26)^32768)-32768,(word(v,28)^32768)-32768,
                                  v[0x50],v[0x52],v[0x4E],v[0x87]]
    results["unretained"] = []
    for t in range(438,446):
        a,b = (p.marks[t,k] for k in (0xCEA4,0xCEA8))
        mem = bytearray(low[t-1])
        require(mem[0x1F45]==1, "Expected attachment")
        mem[0x1F45] = 0
        cost,v,s = replay(q,mem,word(a[1],0x36))
        require(v==b[1] and cost-(b[0]-a[0])==(0 if t==438 else 346), f"Retained selector {t}")
        results["unretained"].append([t,cost,s[0x089470]-s[0x08946D]])
    return results


def alternatives(q,mem,held,t,record):
    """One change at a time to the surface or Jump inputs before the early call."""
    result = {}
    setups = [("none",0,0,held),("floor",0,4,held),("body",0,196,held),
              ("upper",0,192,held),("tile",4,0,held)]
    if t==440:
        setups.append(("hold",0,196,held|0x8000))
    if t==445:
        setups.extend((("fall",0,0,held&~0x8000),("dash",0,196,held&~0x8000)))
    full = {}
    for name,tile,actor,keys in setups:
        cost,v,_ = replay(q,mem,keys,tile=tile,actor=actor)
        require(v[0x5E]==(tile|actor) and not v[0x2C], f"Saved contact {t}")
        full[name] = (cost,frames(v))
        result[name] = [cost,v[2],v[3],word(v,5),word(v,8),
                        (word(v,26)^32768)-32768,(word(v,28)^32768)-32768]
    require(full["body"]==full["floor"]==full["tile"] and full["none"]==full["upper"], f"Floor bit {t}")
    require((full["body"]==full["none"])==(t==445), f"Jump order {t}")
    if t==440:
        require(full["none"][1]==record["charged"]["fields"], "Unsupported surface control")
    return result


def emission(image,p,t):
    site = 0x089D59 if t==401 else 0x089CBA
    q = launch(image,ground=t==419)
    marks = p.times[t]
    start = marks[site][0]
    require(start[1]&48==48 and start[2]&255==19 and start[5:]==(6,P), f"Emission entry {t}")
    require([marks[site+3][0][0]-start[0],*p.emit[t]]==result(q), f"Slot result {t}")
    path = [[k,clk] for k,clk in q.trace.start.items() if k in GATES and k!=site]
    require(all(marks[k][0][0]-start[0]==clk for k,clk in path), f"Slot clocks {t}")
    require(marks[0x08B715][0][3]==W and marks[0x08B8BB][0][1]&48==0
            and marks[0x08B90C][0][3]==1 and marks[0x08B923][0][2]&255==7,
            f"Weapon mapping {t}")
    return path


def describe(p,low,image,records):
    require([r["t"] for r in records]==list(range(FIRST,LAST+1)), "Missing player visits")
    q = dash.initialize(image,low[FIRST-1])
    rows,variants,pose = [],[],[]
    evidence = bytearray()
    for r in records:
        t = r["t"]
        a,b,d,e = (p.marks[t,k] for k in (0xCEA4,0xCEA8,0xCF1A,0xCF1E))
        i,v,z = a[1],b[1],e[1]
        held = word(i,0x36)
        cost,local,s = replay(q,low[t-1],held)
        require(local==v and cost==b[0]-a[0], f"Player replay {t}")
        evidence.extend(v)
        native = p.times[t]
        for k in (*MARKS[:9],*GATES):
            if k in s:
                require(k in native and native[k][0][0]-a[0]==s[k],f"Control boundary {t} {k:06X}")
        require(v[0x5E]==(i[43]|i[44]) and not v[44], f"Contact union {t}")
        require(r["loaded"]==[0,0,0,i[44]], f"Loaded fields {t}")
        require(r["after"]==[v[j] for j in (0x57,0x58,0x5B,0x5A,0x82,0x8E,0x8F)] and r["matched"]
                and r["shot"]==(t in (401,419)) and r["StartSound"]==(t==439), f"Special control {t}")
        late = e[0]-d[0]
        require(r["late"]==dict(IntrinsicMasterCycles=late,X=word(z,5),Y=word(z,8),Contacts2B=z[43]),
                f"Late terrain {t}")
        if t in (401,419):
            value = 0x5C00 if t==401 else 0x5B00
            require(word(low[t-1],0x1FBA)==value and word(low[t],0x1FBA)==value-256, f"Energy {t}")
        if t>=440:
            variants.append(alternatives(q,low[t-1],held,t,r))
        selector = s[0x089470]-s[0x08946D]
        charge = s[0x089605]-s[0x089602]
        timer = s[0x08C65F]-s[0x08B930] if 0x08B930 in s else 0
        emit = s[0x089D5C]-s[0x089D59] if t==401 else s[0x089CBD]-s[0x089CBA] if t==419 else 0
        refresh = s[0x0894AD]-s[0x0894A9]-6 if 0x0894A9 in s else 0
        raw = r["actual"]
        accepted = 415<=t<=418
        if accepted:
            require(raw==r["project"], f"Unmodified input {t}")
        else:
            require(raw==dict(Message=ERRORS[0 if t==401 else 1 if t<=405 else 2]), f"Dispatch guard {t}")
        plan = r["floor"] if t>=441 else r["project"]
        delta = None
        diff = []
        if t in (406,407):
            require(plan==dict(Message=ERRORS[1 if t==406 else 2]), f"Dash release {t}")
        else:
            delta = cost-plan["IntrinsicMasterCycles"]
            diff = [[k,x,y] for k,(x,y) in enumerate(zip(plan["fields"],frames(v),strict=True)) if x!=y]
            if diff:
                pose.append([t,diff])
        charged = None
        if t>=440:
            require((r["floor"] if t==440 else r["project"])==dict(Message=ERRORS[3 if t==440 else 4]),
                    f"Surface guard {t}")
            require(r["charged"]["fields"]==plan["fields"], f"Charge changed motion {t}")
            charged = cost-r["charged"]["IntrinsicMasterCycles"]
        rows.append([t,cost,late,selector,charge,timer,emit,refresh,i[2],v[2],v[3],i[0x50],v[0x50],
                     v[0x57],v[0x58],i[0x35],i[0xAA],low[t-1][0x1F45],i[43],i[44],v[0x5E],
                     v[23],word(v,20),int(accepted),delta,charged])
    return rows,variants,pose,dash.sha(evidence),alternatives_early(q,low,p)


def summarize(image,p,low,observations,records):
    rows,variants,pose,state,other = describe(p,low,image,records)
    path = emission(image,p,401)
    require(path==emission(image,p,419), "Different launch branches")
    return dict(rom=asm.REVISIONS["X2"],revision=REVISION,observations=observations,rows=rows,
                support=variants,changes=other,fields=pose,state=state,managed=digest(records),controls=controls(image),emission=path)


def study(image,base,root,build):
    movie,_ = inputs(base)
    p,rows = follow(image,movie)
    observations = compare(base,root,rows)
    low = {r.phase.display:r.low for r in rows}
    return summarize(image,p,low,observations,managed(image,build,p,low))


def check(data):
    require(data["rom"]==asm.REVISIONS["X2"] and data["revision"]==REVISION, "Wrong revisions")
    require(data["observations"]==[257,6682,24357], "Incomplete paired captures")
    for t,r in zip(range(FIRST,LAST+1),data["rows"],strict=True):
        require(r[0]==t and len(r)==26 and r[23]==int(415<=t<=418), f"Dispatch admission {t}")
        require(r[3]==(286 if r[15] else 394 if r[17] else 740), f"Selector {t}")
        require(r[20]==r[18]|r[19] and r[19]==(196 if 440<=t<=444 else 0), f"Contact {t}")
        require(r[6]==(5920 if t in (401,419) else 0) and r[5] in (0,108,168,1752), f"Firing work {t}")
        if r[6]:
            require(r[12]==15 and r[13:15]==[0,2], f"Emission timer {t}")
        if t>=440:
            support = data["support"][t-440]
            require(support["floor"]==support["body"]==support["tile"] and
                    support["none"]==support["upper"] and r[1]==support["body"][0], f"Support {t}")
        # The projection removes the Fire edge and the old timer.
        # Only two of the observed pose changes add a transfer relative to this control.
        delta = r[3]-740+r[4]-900+max(0,r[5]-108)+(r[6]+10 if r[6] else 0)
        if t in (401,436):
            delta += r[7]
        landing = 0 if t!=440 else data["support"][0]["body"][0]-data["support"][0]["none"][0]
        require(r[24]==(None if t in (406,407) else delta+landing), f"Movement difference {t}")
        require(r[25]==(None if t<440 else landing-346), f"Charged movement difference {t}")
    for t,cost,selector in data["changes"]["unretained"]:
        r = data["rows"][t-FIRST]
        require(cost-r[1]==selector-r[3]==(0 if t==438 else 346), f"Actor count {t}")
    require(digest(data)=="f4717b033f4cbab65e5e42b5cdc87ad9766420b7060e54127535a61b9d3c8af2",
            "Changed Burner player evidence")


def render(data):
    check(data)
    repo = "https://github.com/sharivan/XSharp/blob/"+REVISION+"/"
    src = repo+"XSharp.Gameplay.X2/"
    chosen = (401,402,404,406,407,410,415,417,418,419,420,421,435,436,438,439,440,441,442,443,444,445)
    def delta(value):
        return "—" if value is None else f"{value:+,}"
    samples = "\n".join(
        f"| {r[0]} | {r[1]:,} | {r[2]:,} | {r[3]} | {r[4]:,} | {r[5]:,} | `{r[9]:02X}/{r[10]:02X}` "
        f"| `{r[12]:02X}` | {delta(r[24])} | {delta(r[25])} |"
        for r in data["rows"] if r[0] in chosen)
    return f"""# P01 · X2 USA · Burner player calls through the jump from a crystal

**Display 440 needs the saved actor floor. Display 445 needs the Jump
edge before the floor check.** The first visit would cost 7,664 fewer
clocks and land in a different state without the crystal. On the second,
removing the old floor bit changes neither timing nor movement.
Between them, the retained actor saves 346 clocks per player visit.

This isolates the early player call at `$00:CEA4` after the
[Burner release](p01-burner-recovery.md). The separate
[Crystal Hunter control](p01-burner-crystal.md) measures the weapon
pool and enemy contacts. Only ordinary shots are in scope.

## Two equal admissions with different total costs

The dash Fire edge takes `LDA #$13` and `JSR $B6E7` at `$08:9D59`
in air or `$08:9CBA` on ground. Both calls take **5,920** intrinsic
master clocks, including JSR and RTS, with the first slot free.
The immediate load and the untaken skip branch add 10 more relative
to the held-input path. Independent stripped calls reproduce 17
ordered internal offsets and ten output fields at both returns.

| Display | Player call | Clear Fire only | Difference | Shot timer cost with / without Fire | Extra frame transfer |
|---:|---:|---:|---:|---:|---:|
| 401 | 22,938 | 12,734 | +10,204 | 168 / 108 | +4,098 |
| 419 | 19,288 | 18,924 | +364 | 168 / 1,752 | −4,098 |

Each press also adds 116 in `$08:BBD1` (1,084 against 968).
On 419, timer `+50` already reads zero. Without a press it underflows,
restores the nonfiring animation and forces the cached-frame refresh.
The shot replaces this work. Using the whole-call difference to price
the emitter would undercount the ground shot by 5,556.

### Admission order and counters

Player DP is `09D8`, DB `06`, M8 and X8 on entry. Offsets below are
for headerless LoROM. The [generic converter](../native-code/x2/x2-buster-storage.md)
also handles arm requests. Selection `+33=02` here takes the special
weapon path with `+59=00`.

| Bus | File | Instruction or test | Effect in these calls |
|---|---|---|---|
| `08:B6EA` | `0436EA` | `LDA $35 / CMP $67` | An outgoing shot at the limit of one rejects in 254 clocks. |
| `08:B6F0` | `0436F0` | `LDA $1F1E` | A busy request rejects in 302. Mask `04` in `+A5` rejects in 410 at the next gate. |
| `08:B711` | `043711` | `JSL $00DB02` | X16 returns `10D8` on the first vacancy. Eight occupied slots add 1,392. A full nine-slot search returns in 2,244 total. |
| `08:B85C` | `04385C` | `LDA $AA / CMP #$03` | Total two permits a shot. Three rejects **after** allocation search in 1,038. |
| `08:B88C` | `04388C` | `LDA $AF28,X` | A16, X16. Selection 2 reads cost `0100` at `06:AF2A` (file `032F2A`). `LSR $0002` at `08:B89D` halves this if `$1FD0 & 5` equals 5. |
| `08:B8A0` | `0438A0` | `LDA $1FB8,X / BIT #$3F00` | `40FF` fails like `4000`. `4100` is enough and stores `C000`. |
| `08:B8BB` | `0438BB` | `SBC $0002` | Carry set. Immediate stores at `08:B8C6` are `DB00` and `DA00`. End-of-display words are `5B00` and `5A00`. |
| `08:B90C` | `04390C` | `LDA $AF61,X` | A8, X16, index one. `06:AF62` (file `032F62`) supplies actor `07`. |
| `08:B71D` | `04371D` | `STA $1F1E` | Stores actor plus one. `+3D` is checked later, after the energy write. |
| `08:B735` | `043735` | `INC $35` | Start the outgoing count. The weapon pass owns `+AA`. |
| `08:B76B` | `04376B` | `STA $50` | Write 16, leave 15 after the animation visit. Weapon `+3C` receives `2C` in air and `28` on ground. |

The isolated `+3D=1` control spends energy and sets `$1F1E` but leaves
the slot inactive. Its reachability in this recording is unproven.
The other synthetic gate combinations are branch tests as well.

## What the movement clock must preserve

- At 406, releasing Dash with `+7E & $40` set exits before motion
  through `$08:C30A` and `$08:9D6D`. The [air recovery](../native-code/x2/x2-air-dash.md)
  request is `56/00`, 11,288 clocks. Keeping Dash costs 12,224,
  moves another 885 subpixels and decrements both `+50` and `+52`.
  Substituting floor mask `04` on release gives `20/00` in 11,340.
  On 407 Right exits recovery to `08/00` with no motion and sets
  `+87 & 4`. Neutral instead stays `56/01` and moves down 64 subpixels.
- At 436 the zero timer expires at `$08:B937`. The path from
  `$08:B930` through the jump to `$08:C65F` takes 1,752 clocks,
  versus 168 for a positive timer and 108 for `FF`. Expiry switches
  to `A51D`. The additional transfer at `$08:94A9` costs 4,098 net
  after the branch difference. The same net transfer occurs on 401.
- `$08:BECC` tests outgoing `+35` before global `$1F45`. They select
  286 and 394 clocks respectively, against 740 with both clear.
  On 438, outgoing is still set at the player call. Formation releases
  it later. Clearing only `$1F45` in isolated controls adds zero on
  438 and **346** on each of 439–445. All 192 player bytes still agree.
  The retained count is distinct from total `+AA`.

## Surface and Jump order

At `$08:9436` (file `041436`), `LDA $2B / ORA $2C / STA $5E` takes
90 clocks. The player later clears `+2C` at `$08:9493`. The weapon
can repopulate it before the next visit. The actual tile byte stays
zero on 440–445. Actor `C4` supplies the floor on 440–444.

On 440, releasing Jump reaches `$08:9878` with upward VY +147.
`$08:98DC` tests saved mask `04` and `$08:98E2` calls `$BA31`.
The landing state `0A/00` is transient. `$08:99C2` starts walking
to X 733, VY 0, VX 376. Clearing only the actor floor gives
`08/02`, X 735, VY −64, VX 885 in 17,088 clocks. Holding Jump
instead keeps `06/02` and VY +83 in 14,096. On all six visits
`C4` and `04` agree on 19 fields and clocks. `C0` behaves like zero.

On 445 the instruction starts at **`$08:9CBD`** (file `041CBD`).
The earlier [contact note](../x2-crystal-hunter/README.md) names
`9CBE`, the operand of `LDA $3B`. `BIT #$80` starts at `9CBF`.
The Jump edge calls `$08:D5B5`, returns with carry clear and reaches
`$08:B9C8` before `$08:9CCF` could read support. No Jump gives
`08/00` in 22,892 without support or `14/01` in 24,536 with it.
A synthetic ceiling at (743,836) also routes the jump through the
support test. The open-head branch alone costs 8,286 to `$B9C8`.

## XSharp comparison at `{REVISION[:9]}`

- [StepSpecial]({repo}XSharp/Engine/Players/SnesBusterChargeControl.cs#L102-L116)
  carries seven charge fields through 45 of 45 visits, issuing the
  two shot requests and crossing the threshold at 439. The late
  terrain planner agrees on X, Y, contact and clocks all 45 times
  with native pre-terrain input.
- [FromInitialState]({src}X2NormalGameplayClock.cs#L105-L140)
  retains actor contact but imports default shot and arm records
  for these states. [MeasureNormal]({src}X2PlayerDispatchWorkPlanner.cs#L80-L160)
  accepts just 415–418 with actual inputs. It tries the second
  airborne arm at 401. Three accepted visits match all 19 fields.
  On 417 image `36` and script `A614` should be `39` and `A62A`.
- The diagnostic projection removes Fire and shoulder input, resets
  the shot and arm records, restores the manual dash marker in `54`
  and supplies floor `04` only for 441–445. That last substitution
  gets past a guard, including on 445 when there was no actual floor.
  It produces 43 results, 37 exact on the checked fields. Five
  differences are confined to animation at 401, 410, 417, 421 and
  436. The sixth is the missing landing on 440. It rejects the two
  dash-recovery visits. The separate [charging projection]({src}X2PlayerDispatchWorkPlanner.Charge.cs#L18-L55)
  on 440–445 keeps Fire. On 440 it reproduces the no-floor motion.
  On 441–445 the residual difference is entirely the selector.

The table uses intrinsic CPU master clocks. Early and late are the
two player JSL intervals. Timer zero in the cost column means the
timer path was skipped. Deltas are native minus the projected call.
No projection is reported for a rejected path.

| Display | Early | Late | Select | Charge | Timer | Mode | +50 | Δ motion | Δ charging |
|---:|---:|---:|---:|---:|---:|---|---|---:|---:|
{samples}

## Evidence and reproduction

The [receipt](p01-burner-player.json) covers 257 independent 8 KiB
low-WRAM checks through 445, 6,682 common callbacks and transfer
requests. The complete paired reference has 24,357 callbacks.
The 45 direct early calls check 8,640 player bytes. Native execution,
private paired captures and managed projections have separate roles.
These controls do not establish continuous host parity, image parity
or behavior on X1 and X3.

Rows store display, early/late/select/charge/timer/emitter/extra
transfer clocks, input mode, output mode and step, timer before
and after, charge count and phase, input outgoing/total/retained
counts, tile/actor/saved contact, frame flags and script, actual
admission, motion and charging deltas. Field differences store
index, projected and native values. The 19 fields in order are
mode, step, raw X/Y, VX/VY words, air speed, gravity, boost,
flags, fall flags, descriptor, countdown, animation flags,
frame flags, script, cached frame, dash timer and step timer.
Support alternatives store clocks, mode, step, integer X/Y and
native VX/VY. Emission offsets are relative to each JSR.

```sh
cd tools/parity
python -B native_x2_burner_player.py --verify
python -B -m unittest test_x2_burner_player
python -B native_x2_burner_player.py --verify --rom
python -B native_x2_burner_player.py --verify --private "$PAIRED" \\
  --reference-dir "$LOW_SERIES" --build "$TRUSTED_BUILD"
```

Use the approved private `XSHARP_TEST_ROM_X2`, paired Moth captures,
the independent scene-memory series and a trusted Release build with
portable symbols. Fifteen source documents are checked, including
the charge sources shared with the `ce0f310a6` base assembly.
Use `--write` with all three private paths to regenerate. Keep raw
memory, media and recordings out of version control.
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
    print(f"X2 Burner player 401–445 verified. CPU {bool(args.rom or args.private)}, full replay {bool(args.private)}.")


if __name__ == "__main__":
    main()

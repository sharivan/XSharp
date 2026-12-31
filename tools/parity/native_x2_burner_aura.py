"""P01. Charged Speed Burner, the Heart Tank and the right camera limit in MB."""
import argparse
from base64 import b64encode
import csv
from dataclasses import replace
from hashlib import sha256
import json
from pathlib import Path
from types import SimpleNamespace

from native_probe import Probe
from managed_clock_control import run_control
from managed_field_symbols import documents
from linux_movie_audit import playback_checks
from native_x2_neons_dash import P, Trace, span
from native_x2_neons_release import (REVISION as EARLIER, asm, dash, ex, digest, word, require, route,
    raw_pos, preload, signed, foreground, material)
import native_x2_burner_recovery as rec

REVISION="12d90e3ea87b48a14846a9298e24379a6834dbf2"
DEST=dash.DEST.parent/"p01-burner-aura"
FIRST,LAST=605,718
W=0x10D8
POINTS=frozenset((*rec.MARKS,*ex.STOPS,0x02B04C,0x08AD01,0x08AD4C,0x08B6E7,
                   0xD0C2,0xD0A0,0x08C30A,0x08C30C,0x08BA47,0x08BA57,0x08BA25))


class Record(route.Workers):
    def append(self,pc):
        p=self.p
        t=p.display
        if FIRST<=t<=LAST:
            if pc in ex.EXTRA:
                self.visits.append(route.game.ready.state(p,pc,self.elapsed))
            if pc in POINTS:
                stamps=p.local.times.setdefault(t,{})
                if pc not in stamps:
                    stamps[pc]=self.elapsed
                if pc in (0xCEA4,0xCEA8,0xCEBD,0xCF10,0xCF1A,0xCF1E,0xCF26,0xCF2F,0xCF49):
                    p.local.bodies[t,pc]=span(p,P)
                    p.local.weapon[t,pc]=bytes(p.byte(W+i)for i in range(64))
                if pc in (0xCEA4,0xCEA8,0xCF10,0x02B04C):
                    p.local.entry[t,pc]=dict(site=pc,reg=(p.a,p.x,p.y,p.db,p.p,p.s,p.d),
                        low=bytes(p.byte(i)for i in range(8192)))
        super().append(pc)


def follow(image,base):
    movie=base/"MB"/"normal"/"recording.bk2"
    require(route.full.live.digest(movie).upper()==route.full.live.reference("MB")["movie_sha256"].upper(),
            "Wrong private recording")
    p,phase,pc,offset,pads=route.start(image,movie,"MB")
    p.local=SimpleNamespace(times={},entry={},bodies={},weapon={},writes=[])
    p.trace=Record(p,None)
    original=p._write
    def observe(address,value,bits):
        original(address,value,bits)
        if FIRST<=p.display<=LAST and P-1<=address&65535<W+64:
            start=p._address(address)-0x7E0000
            if P-1<=start<P+192 or W-1<=start<W+64:
                p.local.writes.append([p.display,p.trace[-1],start,bits,value&((1<<bits)-1)])
    p._write=observe
    rows=list(route.game.advance(p,phase,pc,offset,pads[:LAST-route.FIRST+1]))
    p._write=original
    return p.local,rows


CHECKS=(*ex.POINTS,0xCEA4,0xCF4E)


def verify(root,base,tasks,rows):
    filtered=[replace(r,schedule=tuple(e for e in r.schedule if e[0]not in ex.EXTRA))for r in rows]
    proof=rec.compare(base,root,filtered)
    name=Path(route.full.live.MOVIES["MB"][1]).stem
    run=tasks/name
    playback_checks(run,"normal","X2")
    memory=(run/"scene-memory.bin").read_bytes()
    require(len(memory)==798*8192 and memory==(root/name/"scene-memory.bin").read_bytes(),
            "Different full memory sequence")
    require(route.full.live.digest(run/"recording.bk2").upper()==route.full.live.reference("MB")["movie_sha256"].upper(),
            "Wrong independent recording")
    observed=[]
    vectors=[]
    ticks=0
    with (run/"tasks.csv").open(encoding="ascii",newline="")as f:
        for count,item in enumerate(csv.DictReader(f),1):
            t,site,stamp=(int(item[a])for a in ("display","pc","tick"))
            require(1<=t<=797 and stamp>ticks and stamp%2==0,"Task order")
            if site==0x7e2000:vectors.append(t)
            if FIRST<=t<=LAST and site in CHECKS:
                observed.append((t,tuple(int(item[a])for a in ("pc","tick","a","x","y","p","d","b","sp")),
                                 int(item["v"]),int(item["h"])))
            ticks=stamp
    require(vectors==list(range(1,798)),"Wrong interrupt count")
    projected=[(r.phase,event)for r in rows if r.phase.display>=FIRST for event in r.schedule if event[0]in CHECKS]
    for (phase,event),(t,actual,v,h)in zip(projected,observed,strict=True):
        require((phase.display,event)==(t,actual)and phase.matches(dict(frame=t,cycles=actual[1],v=v,h=h)),
                f"Different task {t}/{actual[0]:04X}")
    return [*proof,count,len(projected),sha256(memory).hexdigest()]


SOURCES=rec.SOURCES+("XSharpShared/Engine/Collision/SnesSlopeSurface.cs",
    "XSharpShared/Engine/Parity/X2SceneMemory.cs","XSharp/Engine/Entities/NativeCameraBoundsControl.cs",
    "XSharp.Gameplay.X2/X2TrackingCameraWorkPlanner.cs","XSharp.Gameplay.X2/X2CameraTileQueue.cs",
    "XSharp.Gameplay.X2/X2CameraBoundsControl.cs")
PROGRAM=dash.PROGRAM.split('while(Console.ReadLine()')[0]+r'''
byte[] table=Convert.FromBase64String(Console.ReadLine());
byte[] bank05=Convert.FromBase64String(Console.ReadLine());
byte Tile(ushort x,ushort y)
{
    int k=(x-912)>>4,h=(y-512)>>4;
    if((uint)k>=12 || (uint)h>=12) throw new InvalidDataException($"Tile {x} {y}");
    return table[12*h+k];
}
X2AirborneBurnerTask task=null,wrong=null;
var bounds=new X2CameraBoundsControl();
var tiles=new X2CameraTileQueue();
while(Console.ReadLine() is string line)
{
    var a=line.Split(' ');
    int t=int.Parse(a[0]);
    byte[] before=Convert.FromBase64String(a[1]);
    byte[] after=Convert.FromBase64String(a[2]);
    byte[] v=Convert.FromBase64String(a[3]);
    ushort W(int n)=>(ushort)(v[n]|v[n+1]<<8);
    byte B(int n)=>before[0x9d8+n];
    byte A(int n)=>after[0x9d8+n];
    X2PlayerDispatchState Load(byte[] b)=>X2NormalGameplayClock.FromInitialState(
        new(),new(),new(),b,[0x40,0x80,0x20,8,4,1]).Player;
    if(t==605)bounds.ImportInitialState(before);
    var old=Load(before);
    // Supply the live fields used by the task. Keep the loader result separate.
    var post=Load(after) with {
        Shot=new(A(0x50),A(0x57),A(0x58),A(0x35)),
        Arm=new(A(0x7e),A(0x8f),A(0xa5),A(0x69),A(0x33),A(0x5b)) {Charged7D=A(0x7d)} };
    var input=new X2PlayerDispatchInput(BitConverter.ToUInt16(before,0x9d8+0x36),
        BitConverter.ToUInt16(before,0x9d8+0x3a),before[0x9cc],ulong.Parse(a[4]),
        BitConverter.ToUInt16(before,0x9d6),WeaponSlots:ushort.Parse(a[5]));
    var queue=new X2GraphicsTransferQueue();
    if(t==607)
    {
        task=new(new(0x10d8,before[0x10dc],before[0x10df]));
        wrong=new(new(0x10d8,before[0x10dc],before[0x10df]));
    }
    object Measure()
    {
        var imported=old with {Shot=new(B(0x50),B(0x57),B(0x58),B(0x35)),
            Arm=new(B(0x7e),B(0x8f),B(0xa5),B(0x69),B(0x33),B(0x5b)) {Charged7D=B(0x7d)}};
        try
        {
            if(t==607)
            {
                var charge=new XSharp.Engine.Players.X2BusterChargeControl();
                charge.Restore(new(B(0x57),B(0x58),B(0x5b),B(0x5a),B(0x82),B(0x8e),B(0x8f)));
                return X2PlayerDispatchWorkPlanner.ReleaseAirborneBurner(old,input,Tile,charge,new(),task).IntrinsicMasterCycles;
            }
            return X2PlayerDispatchWorkPlanner.MeasureAirborneBurner(imported,input,Tile,task.Dash).IntrinsicMasterCycles;
        }
        catch(NotSupportedException e){return e.Message;}
    }
    bool called=t>=607&&t<=717&&after[0x1f25]==0;
    object handler=null,control=null,status=null;
    if(t>=608 && t<=716 && called)
    {
        var dash=task.Dash;
        if(t==608)dash.Begin(false,(B(0x69)&0x40)!=0,old.Motion.VelocityY);
        int contact=B(0x2b)|B(0x2c);
        dash.Step(new((contact&4)!=0,(contact&1)!=0,(input.Held&512)!=0,(input.Pressed&0x8000)!=0));
        status=new {dash.Active,dash.Timer,dash.Exit,dash.SoundRequested,
            dx=dash.Motion.X.RawValue>>8,vy=-(dash.Velocity.Y.RawValue>>8)};
    }
    if(called)
    {
        var owner=task.Visit(post,queue,bank05);
        var part=task.Carrier;
        handler=new {task.HandlerMasterCycles,task.Active,task.CanDamage,
            owner.Shot.Active35,owner.Arm.Charged7D,carrier=part is {} p?
            new int[]{p.XRaw,p.YRaw,p.Group,p.Image,p.Remaining,p.Flags,p.Submitted?1:0,p.InhibitContact?1:0}:null};
    }
    // Negative control that omits the gate for two calls.
    if(t>=607 && t<=612)
    {
        var next=wrong.Visit(post,new(),bank05);
        control=new {wrong.HandlerMasterCycles,wrong.Active,wrong.CanDamage,next.Shot.Active35,next.Arm.Charged7D};
    }
    object late=null,camera=null;
    if(a[6]=="0")
    {
        var predicted=X2LatePlayerWorkPlanner.Measure(W(0x22),W(0x24),W(5),W(8),unchecked((short)W(28)),
            v[0x11],v[0x2f],v[0x64],W(0x20),Tile);
        late=predicted;
        var follow=X2TrackingCameraWorkPlanner.AppendForeground(tiles,bounds,
            BitConverter.ToUInt16(before,0x1e5d),BitConverter.ToUInt16(before,0x1e60),
            predicted.X,predicted.Y,W(0x22),W(0x24));
        camera=follow;
        bounds.CompleteUpdate(follow.X,follow.Y,follow.PlayerX,predicted.Y,W(0x22),W(0x24));
    }
    Console.WriteLine(JsonSerializer.Serialize(new {t,handler,control,status,late,camera,old.Shot.Active35,old.Arm.Charged7D,
        gate=called && t<=716?Measure():null}));
}
'''


def managed(image,build,w,revision=REVISION):
    q=foreground(image,1)
    grid=bytes(material(q,912+16*i,512+16*j)for j in range(12)for i in range(12))
    raw=[*documents(build,SOURCES,revision=revision),b64encode(grid).decode(),
         b64encode(image[5*32768:6*32768]).decode()]
    for t in range(FIRST,LAST+1):
        before=w.entry[t,0xCEA4]["low"]
        after=w.entry[t,0xCEA8]["low"]
        terrain=w.bodies[t,0xCF10]
        def mask(base,count,stride):
            return sum(bool(word(before,base+i*stride))<<i for i in range(count))
        raw.append(" ".join(map(str,(t,b64encode(before).decode(),b64encode(after).decode(),
                b64encode(terrain).decode(),mask(0x1818,40,32),mask(W,9,64),w.entry[t,0xCF10]["low"][0x1f2b]))))
    return [json.loads(s)for s in run_control(build,PROGRAM,raw,x2_gameplay=True)]


def run(p,entry,stop,*changes):
    p._ram.update(enumerate(entry["low"],0x7e0000))
    for k,value,n in changes:
        p.put(k,value,n)
    p.a,p.x,p.y,p.db,status,p.s,p.d=entry["reg"]
    p._status(status)
    p.trace=Trace(p)
    p.run(entry["site"],stop=(stop,),limit=8000)
    require(not p.trace.dma and p.pc==stop,f"Did not reach {stop:04X}")
    return p.trace,span(p,P),bytes(p.byte(W+i)for i in range(64))


def diff(a,b):
    return [i for i,(x,y)in enumerate(zip(a,b,strict=True))if x!=y]


def blocked(image,contact,opposite,fraction):
    p=Probe(image,d=P,db=6)
    p.trace=Trace(p)
    for i,value in ((2,0x5e),(3,1),(4,fraction),(0x5e,contact),(0x69,64),(0x37,opposite*2),
                    (0x52,5),(0x30,128),(0x2f,5)):
        p.put(P+i,value)
    p.run(0x08AD27,stop=(0x08AD4C,),limit=100)
    return [contact,opposite,fraction,p.byte(P+2),p.byte(P+3),p.byte(P+0x2f),p.byte(P+0x30),
            p.byte(P+0x52),p.pc,p.trace.elapsed]


def frozen(image,closed,visible):
    p=Probe(image,db=6)
    p.trace=Trace(p)
    for k,v in ((0x1f25,closed),(P+2,0x18),(P+0x35,1),(P+0x7d,1),(W,1),(W+1,2),(W+10,0x17),
                (W+14,128*visible+1),(W+19,1),(W+0x30,1)):
        p.put(k,v)
    p.run(0xCEA8,stop=(0xCEBD,),limit=4000)
    return [closed,visible,p.byte(W+1),p.byte(W+14),p.byte(W+19),p.byte(W+0x30),
            int(0x02B04C in p.trace),int(0xD859 in p.trace),p.trace.elapsed]


def camera(image,requested,x):
    p=Probe(image,d=0x1e58,db=6,m=16)
    p.trace=Trace(p)
    p.put(0x1e5d,requested,2)
    p.put(0x1e66,0,2)
    p.put(0x1e68,768,2)
    p.put(P+4,145)
    p.put(P+5,x,2)
    p.run(0x00E08F,stop=(0x00E0CF,),limit=100)
    return [requested,x,p.word(0x1e5d),p.word(P+5),p.byte(P+4),int(0xE0B0 in p.trace),p.trace.elapsed]


def hold(image):
    p=Probe(image,d=0x1518,db=6)
    p.trace=Trace(p)
    for i,value in ((2,0x5E),(3,1),(0x52,21)):
        p.put(P+i,value)
    cases=[]
    for site in (0x08DC64,0x08DC9C):
        p.run(site)
        cases.append([site,p.trace.elapsed,*(p.byte(P+k)for k in (2,3,0x52,0x6a,0x6e,0xa3,0xa5,0xa6))])
        if site==0x08DC64:
            p.put(P+2,0x18,2)
            p.put(P+0xA3,0)
    return cases


def controls(image):
    return dict(hold=hold(image),camera=[camera(image,r,x)for r in (768,769,776)for x in (1015,1016,1017,1021)],
                blocked=[blocked(image,c,o,f)for c in (0,1,4,5)for o in (0,1)for f in (0,4)],
                frozen=[frozen(image,c,v)for c in (0,1)for v in (0,1)])


GUARDS=("Expected a stored Speed Burner release on a free rising jump.",
        "Expected the dry airborne Speed Burner without a reversal or obstruction.")


def projected(q,w):
    """Local one-variable controls. No archive or input source is rewritten."""
    def attempt(t,begin,stop,*changes):
        tr,b,s=run(q,w.entry[t,begin],stop,*changes)
        return [tr.elapsed,b[2],b[3],b[82],raw_pos(b,5),s[1],s[14],s[48],
                int(0x08AD01 in tr),int(0xE0B0 in tr),q.word(0x1e5d)]
    def player(t,*edits):
        return attempt(t,0xCEA4,0xCEA8,*((P+k,x,1)for k,x in edits))
    result=dict(noRestore=player(700,(0xA5,0)),stepZero=player(700,(0xA6,0)),
                noOpposite=player(716,(0x37,0x40),(0x3b,0)),noSupport=player(716,(0x2b,0)),
                side=player(716,(0x2b,5)),max776=attempt(704,0xCF10,0xCF2F,(0x1e68,776,2)),
                hidden=attempt(611,0xCEA8,0xCEBD,(W+14,1,1)))
    result["open"]=attempt(611,0xCEA8,0xCEBD,(0x1f25,0,1))
    slot=bytes(q.byte(W+i)for i in range(64))
    result["next"]=attempt(612,0xCEA8,0xCEBD,(0x1f25,0,1),*((W+i,v,1)for i,v in enumerate(slot)))
    return result


def verify_motion(t,tr,old,post,r):
    if 608<=t<=610 or 700<=t<=716:
        exit_now=t==716
        require((0x08AD27 in tr)and (0x08AD01 in tr)==(t==608)and
                (0x08AD4C in tr)!=exit_now and (0x08AD47 in tr)==exit_now,f"Dash path {t}")
        require((old[0x2b]|old[0x2c])==post[0x5e] and post[0x5e]==(0 if t==608 else 4),f"Contact {t}")
        gap=(tr.start[0x08AD47 if exit_now else 0x08AD4C]-tr.start[0x08AD27])
        clear=bool(post[0x5e]&old[4])
        require((0x08AD2D in tr)==clear and gap==(310 if exit_now else 316)+24*int(clear),
                f"Fraction test {t}")
        require(r["status"]==dict(Active=not exit_now,Timer=post[82],Exit=3 if exit_now else 0,
                SoundRequested=0x08AD0D in tr,dx=raw_pos(post,5)-raw_pos(old,5),
                vy=signed(word(post,28))),f"Independent dash {t}")
        require((post[2],post[3])==((0x20,0)if exit_now else(0x5e,1)) and
                (0x08BA72 in tr)==exit_now and (0x08962B in tr)==(t==700),f"Mode {t}")
        return gap
    require(r["status"]is None and 0x08AD27 not in tr,f"Unexpected dash {t}")
    return 0


def verify_flame(t,tr,b,s,r,w):
    called=607<=t<=610 or 700<=t<=717
    require((0x02B04C in tr)==called and (0x02B04C in w.times[t])==called,f"Weapon admission {t}")
    require((r["Active35"],r["Charged7D"])==(0,0),f"Imported counts {t}")
    if not called:
        require(r["handler"]is None and r["gate"]is None,f"Unexpected visit {t}")
        if 611<=t<=699:
            require(0xD0C2 in tr and 0xD859 in tr and tr.elapsed==3444 and
                    s==w.weapon[610,0xCEBD],f"Frozen submission {t}")
        return 0
    require(0xD0A0 in tr and tr.count(0xF9CC)==1 and (0xD859 in tr)==(t<=715),
            f"Wrapper {t}")
    v=w.entry[t,0x02B04C]
    require(v["reg"][-1]==W and v["reg"][3]==6 and v["reg"][4]&0x30==0x30 and
            v["low"][W+10]==0x17,f"Weapon registers {t}")
    cost=tr.start[0xF9D0]-tr.start[0xF9CC]+42
    require(tr.elapsed==cost+2862,f"Other scan costs {t}")
    carrier=None
    if s[0]:
        carrier=[raw_pos(s,5),raw_pos(s,8),s[22],s[23],s[19],s[17],int(s[14]>=128),int(bool(s[48]))]
        if t<=715:
            require((word(s,5),word(s,8),s[4],s[7])==(word(b,5),word(b,8),64,16),f"Carrier copy {t}")
    require(r["handler"]==dict(HandlerMasterCycles=cost,Active=bool(s[0]),CanDamage=bool(s[0]and not s[48]),
            Active35=b[53],Charged7D=b[125],carrier=carrier),f"Carried task {t}")
    require(r["gate"]==(GUARDS[int(t!=607)]if t<=716 else None),f"Movement gate {t}")
    return cost


def verify_late(t,tr,b,w,r,memory):
    if 610<=t<=698:
        require(tr.elapsed==188 and 0xCF1A not in tr and 0xCF26 not in tr
                and r["late"]is None and r["camera"]is None,f"Late gate {t}")
        return 0,0
    late=tr.start[0xCF1E]-tr.start[0xCF1A]
    camera=tr.start[0xCF29]-tr.start[0xCF26]
    a=w.bodies[t,0xCF1E]
    require(a==w.bodies[t,0xCF26]and r["late"]==dict(IntrinsicMasterCycles=late,
            X=word(a,5),Y=word(a,8),Contacts2B=a[43]),f"Terrain {t}")
    require(r["camera"]==dict(IntrinsicMasterCycles=camera,PlayerX=word(b,5),X=word(memory,0x1E5D),
            Y=word(memory,0x1E60))and (0xE0B0 in tr)==(704<=t<=717),f"Camera {t}")
    require(diff(a,b)==([5]if 704<=t<=715 else[]),f"Integer correction {t}")
    return late,camera


def summarize(image,w,rows,proof,predictions):
    low={r.phase.display:r.low for r in rows}
    q=foreground(image,1)
    preload(q)
    checks=sha256()
    visits=[]
    override=[]
    for t,r in zip(range(FIRST,LAST+1),predictions,strict=True):
        require(r["t"]==t,f"Prediction order {t}")
        tl=w.times[t]
        def checked(begin,stop):
            tr,b,s=run(q,w.entry[t,begin],stop)
            require(tr.elapsed==tl[stop]-tl[begin] and b==w.bodies[t,stop] and s==w.weapon[t,stop],
                    f"Probe output {t}/{begin:04X}")
            checks.update(b+s)
            return tr,b,s
        old=w.bodies[t,0xCEA4]
        player,a,_=checked(0xCEA4,0xCEA8)
        gap=verify_motion(t,player,old,a,r)
        scan,b,s=checked(0xCEA8,0xCEBD)
        handler=verify_flame(t,scan,b,s,r,w)
        gate=w.entry[t,0xCEA8]["low"][0x1F25]
        terrain=w.entry[t,0xCF10]["low"][0x1F2B]
        require((gate,terrain)==(int(611<=t<=699),int(610<=t<=698)),f"Gate offsets {t}")
        after,e,u=checked(0xCF10,0xCF2F)
        late,camera=verify_late(t,after,e,w,r,low[t])
        require(s==u==w.weapon[t,0xCF49]==low[t][W:W+64],f"Final carrier {t}")
        require(e==w.bodies[t,0xCF49] and diff(e,low[t][P:P+192])==([39]if t in (694,698)else[]),
                f"Final player {t}")
        if t in (611,612):
            c=r["control"]
            require(c==dict(HandlerMasterCycles=9608 if t==611 else 544,Active=t==611,
                    CanDamage=False,Active35=int(t==611),Charged7D=int(t==611)),f"Unconditional visit {t}")
            override.append(c["HandlerMasterCycles"])
        visits.append([t,player.elapsed,scan.elapsed,handler,late,camera,after.elapsed,gap,
            a[2],a[3],a[82],a[94],a[127],a[128],raw_pos(a,5),raw_pos(a,8),raw_pos(e,5),raw_pos(e,8),
            e[43],e[53],e[125],e[106],e[110],e[163],e[165],e[166],
            s[0],s[1],s[14],s[19],s[23],s[48],word(s,5),word(s,8),gate,terrain])
    cases=projected(q,w)
    require(override==[cases[k][0]-2862 for k in ("open","next")],"Early retirement control")
    marks=[z for z in w.writes if z[1]in (0x08B735,0x08DD50,0x08DD5E,0x02B093,0x08DC7B,0x08DC81,
        0x08DC8B,0x08DCA4,0x08DCA9,0x08962B,0x08C551,0x08C555,0x08C55C,0xE0B0,
        0x02B0C0,0x02B0C2,0x02B102,0x02B105,0x01E4EA,0x01E4EF)]
    return dict(rom=asm.REVISIONS["X2"],revision=REVISION,observations=proof,checks=checks.hexdigest(),
                writes=marks,allWrites=digest(w.writes),visits=visits,controls=controls(image),variants=cases,
                guards=list(GUARDS),ungatedHandler=override)


def study(image,base,root,tasks,build,earlier=None):
    w,rows=follow(image,base)
    predictions=managed(image,build,w)
    if earlier is not None:
        require(managed(image,earlier,w,EARLIER)==predictions,"Different historical predictions")
    return summarize(image,w,rows,verify(root,base,tasks,rows),predictions)


def check(data):
    require(data["rom"]==asm.REVISIONS["X2"] and data["revision"]==REVISION,"Wrong revision")
    require(data["observations"][:5]==[530,16000,24357,19545,1051],"Unexpected callbacks")
    for t,v in zip(range(FIRST,LAST+1),data["visits"],strict=True):
        require(len(v)==36 and v[0]==t,"Unexpected visit")
        require(bool(v[3])==(607<=t<=610 or 700<=t<=717) and
                bool(v[4])==bool(v[5])==(t<610 or t>=699),"Unexpected gate")
    require(digest(data)=="2c7c4c6f3aa3445b3b0110ba9c99371441b6699426808ea12e096c7cb0603e10",
            "Different aura receipt")


def render(data):
    check(data)
    root="https://github.com/sharivan/XSharp/blob/"+REVISION+"/"
    game=root+"XSharp.Gameplay.X2/"
    reports=[]
    for v in data["visits"]:
        t,player,scan,handler,late,camera,_,_,mode,step,timer=v[:11]
        if t not in (607,608,609,610,611,612,630,631,699,700,703,704,705,715,716,717):
            continue
        actor=f"{v[32]}, {v[33]}"if v[26]else"–"
        reports.append(f"| {t} | {mode:02X}/{step:02X} | {timer} | {v[14]//256}, {v[15]//256} | "
            f"{actor} | {v[16]//256}, {v[17]//256} | {player:,} | {scan:,} | {handler:,} | {late:,} | {camera:,} |")
    table="\n".join(reports)
    return f"""# P01 · X2 USA · Speed Burner across the Heart Tank

**The weapon and camera gates are one visit apart.** The heart
closes late terrain and camera work on **610–698**. The weapon keeps
its prior animation and still submits on **611–699**. When X resumes,
the camera clamps his integer X to 1016 *after* the aura has copied
1019–1021. Floor contact stays $04. Left input ends the rightward
dash on 716 with **five counts left**.

[Receipt](p01-burner-aura.json) · [Generator](../../../tools/parity/native_x2_burner_aura.py) ·
[Tests](../../../tools/parity/test_x2_burner_aura.py) · [Earlier free release](p01-burner-recovery.md) ·
[Heart timing](p01-moth-workers.md)

## Engine handoff

The local Release comparisons on [`{EARLIER[:9]}`](https://github.com/sharivan/XSharp/tree/{EARLIER})
and [`{REVISION[:9]}`](https://github.com/sharivan/XSharp/tree/{REVISION}) returned
the same predictions for the 114 displays. Keep the following boundaries
separate in a longer admission test.

* On 607 [ReleaseAirborneBurner]({game}X2AirborneBurnerTask.cs)
  requires a free rising jump in $06/02. The recording releases in
  $10/04 during a wall kick. On all 20 subsequent dash decisions the
  same file's `MeasureAirborneBurner` rejects the live inputs even
  with shot and arm fields supplied. On 608 the owner still enters
  as $10/04. On 609 onward the prior floor bit is set. On 700 the
  player first has to consume a pending request in $18.
* [FromInitialState]({game}X2NormalGameplayClock.cs) exposes zero
  for both weapon counts in all 114 sampled entries. On 608–717
  the source bytes are both one. This describes the narrow import
  helper. The carrier test supplies the live post-player motion,
  action and counts explicitly and keeps one task across the scan.
* `X2AirborneBurnerTask.Visit` agrees on **22/22** admitted
  handlers and **132,338** intrinsic master clocks. This includes
  charge ownership, visibility, integer copies with the slot's own
  fractions, image, timer, attributes, retirement and the contact
  gate. [X2SpeedBurnerDashControl]({root}XSharpShared/Engine/Players/X2/X2SpeedBurnerDashControl.cs)
  agrees on **20/20** decisions when given the contacts and input,
  including 19 displacements and the ground recovery on 716.
  These controls rely on the caller to choose their visits.
* [Late terrain]({game}X2LatePlayerWorkPlanner.cs) and
  [camera tracking]({game}X2TrackingCameraWorkPlanner.cs) agree
  on all **25** calls each, totaling **410,320** and **139,826**
  clocks respectively. The camera test imports bounds once and
  feeds the terrain result into tracking. A direct player-to-aura
  comparison against end-of-display coordinates would miss both
  the floor correction on 608 and the camera writes on 704–715.

## Ordering and clocks

The display number follows the Burner recording. Coordinates here
are integer pixels. Player is the interval `00:CEA4→CEA8`. Scan is
`CEA8→CEBD`. Handler is the $F9CC wrapper including its RTS inside
the scan. Terrain is `CF1A→CF1E`. Camera is `CF26→CF29`. A zero in
these last three cost columns marks a skipped call. Gated submission
is already included in Scan.

| Display | Action/step | +52 | Early X,Y | Slot X,Y | Final X,Y | Player | Scan | Handler | Terrain | Camera |
|---:|---|---:|---|---|---|---:|---:|---:|---:|---:|
{table}

1. **607–609.** The player spends two energy units, $1FC9 going
   from $5A to $58. With D=$09D8 the allocator increments +35
   and occupies $10D8 with ID $17. [The weapon](../native-code/x2/x2-pool-f90d-17.md)
   sets +7D and queues $DC then $DE because player +5E bit 2
   is clear. On 608 the player enters $5E/01, sets the high VY
   byte to $FF and keeps the low $13, giving −237. Each dash
   step adds $0475 to X in 1/256 pixels. Only X integrates here.
   Later on 608, $08:D261 writes integer Y 591 over 599. The
   player's Y fraction remains $CB. The weapon's own X and Y
   fractions remain $40 and $10. It first sees 591 on 609.
2. **610.** After the fourth weapon call the
   [heart](../native-code/x2/x2-life-cycle.md#01e488)
   sets the seven gates. [The hold request](../native-code/x2/x2-intro-door.md#08dc64)
   saves $5E/01 at player +6A/+A6. It sets +6E and queues $98
   in +A3. The late bypass costs 188 clocks through $CF2F.
3. **611–699.** The regular player dispatch still runs on all 89
   visits, totaling **803,702** clocks. +52 stays 21 while
   [the direction timer](../native-code/x2/x2-shared-08c52e.md#08c558)
   counts down from 20. The parser clears +7F on 630. The weapon
   scan costs **3,444** each time. All 64 slot bytes match their
   610 values. $D859 resubmits the slot on each of these visits.
   The two grants on 694 and 698 still have the dirty HP bit
   at $CF49. The later HUD work clears that bit. On 699 the
   item reopens the gates after the scan, so terrain and camera
   can run in this same visit.
4. **700.** The release queued $DE in +A3 with +A5 bit 7 set.
   $08:962B restores step **1** from +A6 after action initialization.
   The $AD01 setup is skipped and the timer moves to 20. Raw X
   increases from 255,304 to 256,445. The image timer of one
   expires, advancing the aura from image 2 to 0.
5. **704–717.** The horizontal [camera](../native-code/x2/x2-camera-scroll.md#00e08f)
   exceeds effective maximum 768 during follow. The right edge
   comparison uses the player's integer X plus eight. Equality
   qualifies for a write. $00:E0B0 writes 1016 on 14 visits,
   changing the integer on the first 12. The low fraction keeps
   advancing. On 716 and 717 the same store writes 1016 over 1016.
   All 14 pay the extra 110 clocks.
6. **716–718.** [The airborne action](../native-code/x2/x2-speed-burner.md#08ad4c)
   exits on the opposite direction before motion or decrement.
   It clears +30, selects $20 from the floor bit and leaves +52=5.
   The slot moves to routine $0A with +30=$0A and loses submission.
   The next player visit selects $06/00. The following weapon
   scan clears both counts and frees $10D8 on 717, leaving stale
   coordinates. The jump reaches $06/02 on 718.

## Instruction boundaries

Headerless X2 USA SHA-1 `{data["rom"].upper()}`. Bus and file
offsets are hexadecimal. DB=$06 in these local dispatches. M and X
denote operand and index widths. Direct pages differ by owner.

| SNES | File | M/X | Decoded operation and effect |
|---|---|---|---|
| `00:CEA8` | `004EA8` | 8/8 | `STZ $0A04` clears player +2C. With $1F35 clear, `LDA $1F25 / BEQ $CEBA` selects the regular scan. |
| `00:D0C2` | `0050C2` | 16/8 after REP | `LDA #$10D8 / TCD` starts the nine-slot scan. `LDA $00 / BEQ / BPL` separates empty, positive and negative status. For the positive slot `LDA $0E / BPL` skips submission when N clears. |
| `00:F9CC` | `0079CC` | 8/8 | `JSL $02B04C / RTS`. With D=$10D8, `LDX $01 / JMP ($B051,X)` indexes the state words without doubling. States $00, $02 and $0A occur here. |
| `02:B04C` | `01304C` | 8/8 | State zero initializes. `JSR $B10C` copies integer words. At $B0CD, `LDA $30 / EOR #$01 / STA $30` alternates contact. The gated scan skips this entire handler. |
| `02:B0BE` | `0130BE` | 8/8 | `LDA #$0A / STA $01 / STA $30` defers release. $B102 and $B105 clear player +35 and +7D only on the next admitted scan. |
| `01:E48E` | `00E48E` | 8/8 | `STA $1F25` starts the seven stores. $E4AE calls $08:DC64. $01:E502 starts the corresponding clears and $E51F calls $08:DC9C. |
| `08:DC64` | `045C64` | 8/8 after SEP | `LDX $0A7B / BPL $DC7B` selects saving the current action and step. The release uses `ORA #$80 / STA $0A7B` and `TSB $0A7D`. |
| `08:9611` | `041611` | 8/8 | With D=$09D8, `LDA $A3` supplies the pending action. `LDA $A5 / BPL $962D` skips the saved step when N clears. Otherwise `TRB $A5 / LDA $A6 / STA $03` restores it. |
| `08:AD27` | `042D27` | 8/8 | `LDA $5E / BIT $04` uses the direct-page fraction as a mask. When Z clears, `STZ $2F` costs 24 extra clocks. The trace takes this path nine times. |
| `08:AD37` | `042D37` | 8/8 | `BIT $5E / BNE $AD47` would stop on side contact. Here `BIT $37 / BEQ $AD4C` selects motion unless left is held. In recovery, `BIT #$04` at $BA7D chooses the ground branch. |
| `00:E08F` | `00608F` | 16/8 | With D=$1E58, `LDA $10 / CMP $05 / BPL $E0B3` bypasses right correction at equal camera positions. With a greater candidate, `ADC #$0008 / CMP $0000 / BMI $E0B3` compares against the right edge. $E0B0 writes only $09DD..DE. |

## Isolated controls

These branches change in-memory probe inputs only. They do not
occur on the recorded path.

| Change | Result |
|---|---|
| Open $1F25 for the 611 scan and carry only that resulting slot into a second open scan | $18 fails the burning-action test. The slot begins retirement at 611 and clears on 612, **105 displays early**. The forced managed visits also cost 9,608 and 544 before the fixed scan overhead of 2,862. |
| On 611 clear only bit 7 of weapon +0E | The gated scan skips $D859, costing 2,546 instead of 3,444. |
| On 700 clear +A5 bit 7 | The same raw X hides a different pose and timer 23. The player costs 18,630, **1,460 more**. Keeping the restore flag and forcing saved step zero gives 18,744. |
| On 704 give the effective maximum X the value 776 | Camera reaches 776. Player X stays 1019. Separate $E08F controls exercise values either side of the equality tests. |
| On 716 clear Left in both held and newly pressed directions | Movement reaches 1021 before terrain, in $5E/01 with four counts. Keeping Left and removing support gives $56/00. Adding side contact reaches $20/00 by the earlier branch. |

## Checks and limits

The comparison begins at the pinned movie state and predicts
through display 718. On 189–718 it checks 16,000 scheduled CPU
callbacks and all 530 low-WRAM blocks against the paired controls.
A fresh muted Linux BizHawk 2.11 BSNESv115+ run under Xvfb with
Lua collected 19,545 callbacks and 798 matching memory states.
Its log reports one Waterbox hash warning and two X11 BadMatch
warnings. On 605–718 the check compares **1,051** entries at
ten sites, including CPU registers, timestamps and beam positions.
It independently reruns each player, weapon and late interval
from its local entry, checking clocks and both the player block
(192 bytes) and weapon block (64 bytes), **342** intervals.
The CPU comparisons do not establish pixel parity, damage outcomes
against an enemy or a complete managed replay. This is an X2-only
test. No equivalent timing in X1 or X3 is assumed.

`visits` stores display, seven clock counts (player, scan, handler,
terrain, camera, late envelope and AD27 branch), action, step,
+52, +5E, +7F, +80, early and final raw XY, final +2B, +35, +7D,
+6A, +6E, +A3, +A5, +A6, slot +00, +01, +0E, +13, +17, +30,
integer slot X and Y, then the two gate samples. `writes` stores
display, writer PC, low address, bit width and value. `variants`
stores clocks, mode, step, timer, raw player X, slot +01/+0E/+30,
AD01 and E0B0 execution flags, then camera X.

```sh
cd tools/parity
python -B native_x2_burner_aura.py --verify
python -B -m unittest test_x2_burner_aura
python -B native_x2_burner_aura.py --verify --rom
python -B native_x2_burner_aura.py --verify --private "$PAIRED" \\
  --reference-dir "$LOW_SERIES" --tasks "$TASK_SERIES" --build "$TRUSTED_GAMEPLAY_BUILD"
```

Use the approved `XSHARP_TEST_ROM_X2` and the Burner route from
[the paired collector](../../../tools/parity/linux_x2_moth_full.py).
For the independent task capture see `x2_stage_task_clock.py` at
the referenced engine revision. Use a trusted Release build with
portable symbols for the {len(SOURCES)} source checks. Add
`--earlier-build` for the optional earlier revision comparison.
Use `--write` with the private arguments for regeneration.
Keep the movie, state, image, firmware and raw traces private.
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
    cli.add_argument("--earlier-build",type=Path,help="Compare the earlier gameplay build with symbols")
    args = cli.parse_args()
    paths = args.private,args.reference_dir,args.tasks,args.build
    if (args.write or args.earlier_build or any(paths)) and not all(paths):
        cli.error("Use --private, --reference-dir, --tasks and --build together for full replay or --write")
    if args.private:
        data = study(asm.load_game("X2"),*(p.resolve(strict=True) for p in paths),
                     earlier=args.earlier_build.resolve(strict=True)if args.earlier_build else None)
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
    print(f"X2 Burner held aura 605–718 verified. CPU {bool(args.rom or args.private)}, full replay {bool(args.private)}.")


if __name__ == "__main__":
    main()

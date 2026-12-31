"""P01. Extra life contact and the inherited heart slot in the Neons route."""
import argparse
from base64 import b64encode
from hashlib import sha256
import json
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import documents
import native_x2_neons_second_hop as hop
from native_x2_neons_release import (REVISION, asm, dash, ex, digest, word, require, route,
    verify, raw_pos, preload, signed, foreground, material, Trace)


DEST=dash.DEST.parent/"p01-neons-life"
FIRST,LAST=525,686
K=0x1518
LIFE,HEART=0xF5E0,0xF603
KEYS=(0x1FB3,0x1FD3,0x1F4F,0x7EFA34,0x7EFA4D)
EVENTS=frozenset((0x01D90E,0x01D945,0x01DA17,0x01DA49,0x01DA4D,0x01DA59,0x01DA5D,0x01DA63,0x01DA68,
    0x01DA6D,0x01DA7B,0x008549,0x01DA81,0x01DA84,0x01DA89,0x01E345,0x01E350,0x01E395,0x01E3AF,0x01E3C4,
    0x01E3D6,0x01E3F6,0x01E402,0x01E41A,0x01E463,0x01E54B,0x01D386,0x01D40B,
    0x08D865,0x08D8A5,0x08C673,0x00D859,0x00D919,0x00DB4B,0x00DB5C,LIFE+4,HEART+4))


def record(p):
    return bytes(p.byte(K+i)for i in range(48))+bytes(p.byte(k)for k in KEYS)


class Pickup(route.Workers):
    def append(self,pc):
        p=self.p
        t=p.display
        if ex.FIRST<=t<=p.last and pc in ex.EXTRA:
            self.visits.append(route.game.ready.state(p,pc,self.elapsed))
        if FIRST<=t<=p.last:
            if p.d==K and pc==0xCFF1:
                require(t not in p.items,"Duplicate item dispatch")
                p.items[t]=dict(before=record(p),entry=self.elapsed)
            if p.d==K and pc in (LIFE,HEART):
                require(p.m==p.ix==8 and p.db==6,"Unexpected dispatch")
                p.items[t].update(site=pc,reg=(p.a,p.x,p.y,p.db,p.p,p.s),low=bytes(p.byte(i) for i in range(8192)),
                                 start=self.elapsed,marks=[])
            if t in p.items and "site" in p.items[t] and "after" not in p.items[t] and pc in EVENTS:
                v=p.items[t]
                v["marks"].append([pc,self.elapsed-v["start"]])
                if pc==v["site"]+4 and p.d==K:
                    v["clocks"]=self.elapsed-v["start"]+42
                    v["after"]=record(p)
        super().append(pc)


def follow(image,base,last=LAST):
    movie=base/"MN"/"normal"/"recording.bk2"
    require(route.full.live.digest(movie).upper()==route.full.live.reference("MN")["movie_sha256"].upper(),
            "Wrong private recording")
    p,phase,pc,offset,pads=route.start(image,movie,"MN")
    p.items={}
    p.last=last
    p.trace=Pickup(p,None)
    original=p._write
    writes=[]
    def observe(address,value,bits):
        original(address,value,bits)
        if 613<=p.display<=627 and (K-1<=address&65535<K+48 or address&65535==0x1FB3):
            start=p._address(address)-0x7E0000
            if start==0x1FB3 or any(start<=i+K<start+bits//8 for i in (0,1,2,3,7,8,9,10,11,12,13,28,29,43)):
                writes.append([p.display,p.trace[-1],start,bits,value&((1<<bits)-1),p.byte(K+7)])
    p._write=observe
    rows=list(route.game.advance(p,phase,pc,offset,pads[:last-route.FIRST+1]))
    p._write=original
    return p.items,rows,writes


SOURCES=tuple("XSharp.Gameplay.X2/"+s+".cs" for s in ("X2PlacedLifeWork","X2ActorAnimationWork",
    "X2TriggerPlacementBuffer","X2MainActorWorkPlanner","X2PlayerDispatchWorkPlanner",
    "X2PlayerAnimationClock","X2Cx4SpriteWork"))+("XSharpShared/Engine/Collision/SnesSlopeSurface.cs",)
PROGRAM=dash.PROGRAM.split('while(Console.ReadLine()')[0]+r'''
var bank=Convert.FromBase64String(Console.ReadLine());
byte tile=byte.Parse(Console.ReadLine());
var link=Convert.FromBase64String(Console.ReadLine());
byte Terrain(ushort x,ushort y)
{
    if(x!=849 || y!=698)throw new InvalidDataException($"Tile {x} {y}");
    return tile;
}
while(Console.ReadLine() is string line)
{
    string[] f=line.Split(' ');
    int t=int.Parse(f[0]);
    byte[] b=Convert.FromBase64String(f[1]),initial=Convert.FromBase64String(f[2]),after=Convert.FromBase64String(f[3]);
    ushort Word(int k)=>BitConverter.ToUInt16(b,k);
    int Raw(int k)=>Word(k)*256+b[k-1];
    object Visit(int x,byte life)
    {
        var item=initial.ToArray();
        var player=default(X2PlayerDispatchState) with { Motion = new(x,Raw(0x9e0),0,0,0,0,0),
            Descriptor20=Word(0x9f8),Flags11=b[0x9e9] };
        try
        {
            var r=X2PlacedLifeWork.Visit(item,bank,Word(0x1e5d),Word(0x1e60),player,life,Terrain);
            int[] sprite=r.Sprite is { } s?[s.Group,s.Frame,s.Flags,s.Y]:null;
            return new {cost=r.HandlerMasterCycles,sprite,equal=item.SequenceEqual(after)};
        }
        catch(NotSupportedException e){return new {e.Message,untouched=item.SequenceEqual(initial)};}
    }
    object Placement(byte id,byte sub)
    {
        var place=new X2TriggerPlacementBuffer(0);
        byte[] record=link.ToArray();
        record[3]=id;
        record[4]=sub;
        try
        {
            int cost=place.Allocate(record,0,BitConverter.ToUInt16(after,12),0,initial);
            var output=place.ItemSlots[..48];
            return new {cost,frac=output[7],vy=BitConverter.ToInt16(output[28..]),contact=output[43]};
        }
        catch(NotSupportedException e){return new {e.Message};}
    }
    if(t==623)
        Console.WriteLine(JsonSerializer.Serialize(new {t,live=Placement(11,1),control=Placement(4,128)}));
    else
        Console.WriteLine(JsonSerializer.Serialize(new {t,live=Visit(Raw(0x9dd),b[0x9ff]),
            miss=t==613?Visit(836*256,b[0x9ff]):null,dead=t==613?Visit(Raw(0x9dd),128):null}));
}
'''


def managed(image,build,items,rows):
    tile=material(foreground(image,1),849,698)
    raw=[*documents(build,SOURCES,revision=REVISION),b64encode(asm.read(image,0x2f8000,32768)).decode(),str(tile),
         b64encode(asm.read(image,0x29D69A,7)).decode()]
    def append(t,b,before,after):
        raw.append(f"{t} "+' '.join(b64encode(v).decode()for v in (b,before,after)))
    for t in range(FIRST,615):
        v=items[t]
        append(t,v['low'],v['before'][:48],v['after'][:48])
    low={r.phase.display:r.low for r in rows}
    append(623,low[622],low[622][K:K+768],low[623][K:K+48])
    return [json.loads(s)for s in run_control(build,PROGRAM,raw,x2_gameplay=True)]


class Replay(Trace):
    def clear(self):
        super().clear()
        self.marks=[]

    def append(self,pc):
        if pc in EVENTS:
            self.marks.append([pc,self.elapsed])
        super().append(pc)


def run(p,v,*changes):
    p._ram.update(enumerate(v["low"],0x7e0000))
    for k,b in zip(KEYS,v["before"][48:],strict=True):
        p.put(k,b)
    for addr,value,width in changes:
        p.put(addr,value,width)
    p.a,p.x,p.y,p.db,status,p.s=v["reg"]
    p.d=K
    p._status(status)
    p.trace=Replay(p)
    p.run(v["site"],limit=8000)
    return p.trace.elapsed,record(p),p.trace.marks


def start(image):
    q=foreground(image,1)
    preload(q)
    q.put(0x1fad,1)
    for key,val in ((0,1),(10,4),(11,128)):
        q.put(K+key,val)
    for key,val in ((5,848),(8,688),(12,0xFA34)):
        q.put(K+key,val,2)
    for key,val in ((0x1E5D,708),(0x1E60,571),(0x09DD,836),(0x09E0,674),(0x09F8,0xA153)):
        q.put(key,val,2)
    for key,val in ((0x1FB3,2),(0x09FF,26),(0x09E9,98),(0x7EFA34,1)):
        q.put(key,val)
    return q

def call(q,pc):
    q.d=K
    q.db=6
    q._status(0x36)
    q.trace=Replay(q)
    q.put(K+14,q.byte(K+14)&127)
    q.put(K+34,q.word(K+5),2)
    q.put(K+36,q.word(K+8),2)
    q.run(pc,limit=8000)
    return q.trace.elapsed


def brief(q,cost):
    return [cost,q.byte(K),q.byte(K+1),q.byte(K+2),q.byte(K+3),q.word(K+8)*256+q.byte(K+7),
            signed(q.word(K+28)),q.byte(K+43),q.byte(0x1fb3),q.byte(0x7EFA34),int(0x8549 in q.trace)]


CASES=((220,4,-110),(0,4,-110),(220,0,-110),(220,4,0),(0,0,0))
CONTACT=((836,674,2,26),(837,674,2,26),(839,674,2,26),(861,674,2,26),(862,674,2,26),
         (839,662,2,26),(839,663,2,26),(839,709,2,26),(839,710,2,26),
         (839,674,8,26),(839,674,9,26),(839,674,10,26),(839,674,2,128),(839,674,2,0))


def inputs(q,x,y,lives,hp):
    q.put(0x09DD,x,2)
    q.put(0x09E0,y,2)
    q.put(0x1FB3,lives)
    q.put(0x09FF,hp)


def change(q,fraction,ground,speed):
    q.put(K+7,fraction)
    q.put(K+43,ground)
    q.put(K+28,speed&65535,2)


def collect(q,args):
    inputs(q,*args)
    return [*args,*brief(q,call(q,LIFE))]


def inherit(q,args):
    q.put(K,1)
    for key,val in ((5,1008),(8,597),(10,0x010b),(12,0xFA4D)):
        q.put(K+key,val,2)
    change(q,*args)
    q.put(0x1E5D,738,2)
    q.put(0x7EFA4D,1)
    q.put(0x09DD,869,2)
    q.put(0x09E0,668,2)
    q.put(0x09F8,0xB045,2)
    return [list(args),[brief(q,call(q,HEART)) for _ in range(12)]]


def controls(image):
    for address,x,y,id_,sub in ((0x29D673,848,688,4,128),(0x29D69A,1008,597,11,1)):
        b=asm.read(image,address,7)
        require((b[0]&15,word(b,5)&8191,word(b,1),b[3],b[4])==(0,x,y,id_,sub),"Unexpected placement")
    q=start(image)
    setup=[brief(q,call(q,LIFE))for _ in range(5)]
    crossings=[collect(ex.fork(q),args)for args in CONTACT]
    collected=collect(q,CONTACT[2])
    cleanup=brief(q,call(q,LIFE))
    transitions=[inherit(ex.fork(q),args)for args in CASES]
    return dict(setup=setup,crossings=crossings,collected=collected,cleanup=cleanup,transitions=transitions)


def heart_edges(q,v):
    edges=[]
    for x,y,hp,lock in ((995,591,26,0),(996,591,26,0),(996,577,26,0),(996,578,26,0),
                        (996,622,26,0),(996,623,26,0),(996,591,128,0),(996,591,26,1)):
        cost,b,_=run(q,v,(0x09dd,x,2),(0x09e0,y,2),(0x09ff,hp,1),(0x1f1d,lock,1))
        edges.append([x,y,hp,lock,cost,b[0],b[2],b[49],b[50],q.byte(0x1f2b)])
    return edges


def project(p,items,args):
    """Propagate only the item. Every external input and camera pair is held at its original visit."""
    out=[]
    for t in range(624,LAST+1):
        v=items[t]
        mem=bytearray(v["low"])
        if t==624:
            fraction,contact,velocity=args
            mem[K+7]=fraction
            mem[K+43]=contact
            mem[K+28:K+30]=(velocity&65535).to_bytes(2,"little")
        else:
            mem[K:K+48]=post[:48]
            mem[K+34:K+36]=post[5:7]
            mem[K+36:K+38]=post[8:10]
            mem[K+14]&=127
        cost,post,marks=run(p,dict(v,low=mem))
        if tuple(args)==CASES[0]:
            require((cost,post,marks)==(v["clocks"],v["after"],v["marks"]),f"Item continuity {t}")
        out.append(brief(p,cost))
    return out


def compare_managed(q,items,predictions):
    details={}
    for t,r in zip([*range(FIRST,615),623],predictions,strict=True):
        require(t==r["t"],"Wrong managed visit")
        live=r["live"]
        if t<613:
            v=items[t]
            b=v["after"]
            sprite=[b[22],b[23]&127,b[17]&192,word(b,8)]
            require(live==dict(cost=v["clocks"],sprite=sprite,equal=True),f"Changed life state at {t}")
        elif t==613:
            require(live["untouched"] and "Vertical contact" in live["Message"],"Unexpected collection")
            for key,address,value,width in (("miss",0x09dd,836,2),("dead",0x09ff,128,1)):
                cost,b,_=run(q,items[t],(address,value,width))
                require(r[key]["cost"]==cost and b[1]==2 and b[48]==2,f"Changed {key}")
            details[str(t)]=r
        elif t==614:
            require(live["untouched"] and "Unreviewed" in live["Message"],"Unexpected cleanup")
            details[str(t)]=r
        else:
            require("extra life" in live["Message"]and r["control"]==dict(cost=1770,frac=220,vy=-110,contact=4),
                    "Unexpected placement control")
            details[str(t)]=r
    return details


def dispatch(rows):
    stream=ex.digests(rows[:-1])
    require(stream["607"]==hop.read()["dispatch"]["607"],"Different previous stage sequence")
    endpoint=rows[-1]
    sequence=[(pc,stamp)for pc,stamp,*_ in endpoint.schedule if pc in ex.POINTS]
    require(endpoint.phase.display==LAST and tuple(pc for pc,_ in sequence)==tuple(k for k in ex.POINTS if k!=0xcf26),
            "Unexpected pickup branch")
    result={k:v for k,v in stream.items()if int(k) in (608,612,613,614,623,624,625,626,627,685)}
    result[str(LAST)]=[digest(sequence),sha256(ex.state(endpoint.low)).hexdigest()]
    return result


def summarize(image,items,rows,writes,proof,predictions):
    low={r.phase.display:r.low for r in rows}
    q=dash.initialize(image,low[FIRST-1])
    preload(q)
    tests=controls(image)
    trials=compare_managed(q,items,predictions)
    require(low[685][0x1f25:0x1f2c]==bytes(7) and low[686][0x1f25:0x1f2c]==bytes([1])*7,"Acquisition gates")
    require(all(low[t][K:K+48]==low[614][K:K+48]for t in range(615,623)),"Vacant slot changed")
    direct=sha256()
    timing=[]
    results=[]
    for t in (*range(FIRST,615),*range(624,LAST+1)):
        v=items[t]
        a=v["low"]
        require(v["start"]-v["entry"]==360,"Wrong actor preamble")
        cost,b,marks=run(q,v)
        require((cost,b,marks)==(v["clocks"],v["after"],v["marks"]),f"Direct execution at {t}")
        require(b[:48]==low[t][K:K+48],f"Item changed after handler {t}")
        direct.update(b)
        timing.append([t,marks])
        results.append([t,cost,word(a,0x9dd),word(a,0x9e0),word(a,0x9f8),a[0x9e9],b[0],b[1],b[2],b[3],raw_pos(b,8),
                        signed(word(b,28)),b[43],b[47],b[48],b[49],b[50],b[51],b[52]])
    contacts=[]
    for x,y,l,h in CONTACT:
        c,b,m=run(q,items[613],(0x9dd,x,2),(0x9e0,y,2),(0x1fb3,l,1),(0x9ff,h,1))
        contacts.append([x,y,l,h,*brief(q,c)])
    require(contacts==tests["crossings"],"Independent contact controls")
    projections=[]
    for args,control in tests["transitions"]:
        out=project(q,items,args)
        require(out[:len(control)]==control,"Projected landing sequence")
        projections.append([args,sum(v[0]for v in out),next(i+624 for i,v in enumerate(out)if v[3]==4),out[-1],digest(out)])
    return dict(rom=asm.REVISIONS["X2"],revision=REVISION,observations=proof,dispatch=dispatch(rows),
                direct=direct.hexdigest(),markers=digest(timing),managed=digest(predictions),trials=trials,
                controls=tests,heart=heart_edges(q,items[686]),projections=projections,visits=results,writes=writes)


def study(image,base,root,tasks,build):
    items,rows,writes=follow(image,base)
    proof=verify(root,base,tasks,rows)
    return summarize(image,items,rows,writes,proof,managed(image,build,items,rows))


def check(data):
    require(data["rom"]==asm.REVISIONS["X2"] and data["revision"]==REVISION,"Wrong revision")
    require(data["observations"]==[498,18368,31396,1247],"Wrong callback sequence")
    sequence=[*range(FIRST,615),*range(624,LAST+1)]
    for t,r in zip(sequence,data["visits"],strict=True):
        require(len(r)==19 and r[0]==t and r[1]>0,"Wrong visit")
        require(r[14:19]==[2+int(t>=613),182+int(t==686),6*int(t==686),1,int(t>=624)],
                "Changed awards or links")
    require(len(data["writes"])==31 and len(data["projections"])==5,"Missing slot tests")
    require(digest(data)=="7eac628e4bec0aa28b3ac6ae8106f147656d241ee6cb3bb082d1ec0c5648fa0a",
            "Changed receipt")


def render(data):
    check(data)
    root="https://github.com/sharivan/XSharp/blob/"+REVISION+"/"
    game=root+"XSharp.Gameplay.X2/"
    rows=[]
    for t,cost,x,y,desc,flags,header,mode,state,step,raw,speed,floor,reach,lives,*_ in data["visits"]:
        if t in (525,589,612,613,614,624,625,626,627,628,660,685,686):
            rows.append(f"| {t} | {x},{y} | {mode:02X}/{state:02X}/{step:02X} | {raw:,} | {speed} | "
                        f"{floor:02X} | {reach:02X} | {lives} | {cost:,} |")
    visits="\n".join(rows)
    rows=[]
    reference=data["projections"][0][1]
    for (fraction,contact,speed),cost,first,last,_ in data["projections"]:
        rows.append(f"| {fraction} | {contact:02X} | {speed} | {first} | {last[5]:,} | {last[6]} | "
                    f"{cost:,} | {cost-reference:+,} |")
    cases="\n".join(rows)
    return f"""# P01 · X2 USA · Neons, extra life to heart tank

**Keep the floor bit in the freed item slot.** On 614 the life
leaves $1518 with Y fraction $DC, VY −110 and floor flags $04.
The heart inherits all three on 623. It resets VY on 625. On 627
it consumes bit 2 of +$2B **before** its own first floor check.
Clearing just that byte delays the supported state until 631 and
adds **26,288 intrinsic master clocks** to the isolated item calls.
Clearing just the Y fraction changes the resting Y by 36 subpixels
even though the total work still agrees.

[Data](p01-neons-life.json) ·
[Generator](../../../tools/parity/native_x2_neons_life.py) ·
[Tests](../../../tools/parity/test_x2_neons_life.py) ·
[Related Reploid slot](p01-neons-release.md)

## Engine handoff

At [`{REVISION[:9]}`]({root}XSharp.Tests/X2AirborneSearchTests.Approach.cs)
[X2PlacedLifeWork]({game}X2PlacedLifeWork.cs) agrees on **88/88**
supported visits from 525 to 612. Each test compares all 48 slot
bytes, the submitted sprite record and handler clocks, totaling
995,512. Three calls need further work in this path.

1. **613** reaches the vertical contact test. The helper refuses
   the visit before writing any state. With player X836 it agrees
   on 11,156 clocks. Setting the HP byte to $80 instead gives 8,778.
   The actual award costs **12,360** and leaves the item queued
   for drawing on this visit.
2. **614** enters routine 04. The helper rejects this mode. The
   CPU spends **792** clocks, clears the slot header and keeps the
   placement marker at `7E:FA34` equal to 1.
3. **623** reaches the heart with all sixteen item slots supplied.
   [X2TriggerPlacementBuffer.Allocate]({game}X2TriggerPlacementBuffer.cs)
   currently accepts type 0 only for selector/subtype 04/80. It
   refuses 0B/01. A control changes only that pair to 04/80. The
   accepted path preserves all three fields and returns 1,770
   clocks. This control checks retention, without assigning that
   cost to a future heart implementation.

## Where the life is awarded

The slot at D=$1518 is the first of sixteen 48-byte records.
`00:CFF1` copies the integer X and Y words to +$22/+24, clears
bit 7 of +$0E and jumps through `($F59A,X)` with twice the ID.
This preamble costs 360 and is outside the table. DBR is $06
and A/I are 8-bit on entry at `00:F5E0 JSL $01D90E` for the
life or `00:F603 JSL $01E345` for the heart. The listed clocks
include JSL and RTS. For headerless file offsets, bank $00 uses
the low 15 bits and bank $01 adds $8000. Bank $08 adds $40000.

The life comes from `29:D673` (file $14D673), selector 04 with
subtype $80, at (848,688). Its original event link is $FA34.
The [placement]({root}docs/parity/x2-moth-interrupt-boundary.md) and first
landing precede this window. In the table, X and Y are the
player's integer coordinates during the item call. Item raw Y
and signed upward VY use 1/256 pixel. +$2F controls floor reach.

| Display | Player | Mode/action/step | Item raw Y | VY | +2B | +2F | Lives | Clocks |
| --- | --- | --- | ---: | ---: | --- | --- | ---: | ---: |
{visits}

The life costs **1,008,664** across 90 calls. `01:D90E LDX $01 /
JSR ($D917,X)` selects $D945 at mode 02. `01:D95B JMP ($D95E,X)`
selects $DA17 at action 04. With support, the negative subtype
skips the dynamic lifetime. `01:DA49 JSL $00D859` precedes the
award check. `LDA $09FF / AND #$7F / BEQ $DA63` skips contact at
masked HP zero. Otherwise `REP #$10 / LDX #$09D8 / JSL $08D865`
tests the player. The result is carry, preserved by `SEP #$10`.

On 612 the descriptor at `06:E34D` places the receiver at
(849,685) with half sizes (6,9). `06:A153` places the player
at (836,672) with half sizes (6,14). Horizontal separation 13
exceeds 12. On 613 the player center is (839,673), within both
limits. The overlap routine starts at 8,212 on each visit and
returns at 10,444 and 11,204 respectively. Tests at the four
edges confirm inclusive player-origin ranges **837–861** and
**663–709**. Crossing to a negative component adds 54 per axis
when the branch reaches that component.

On carry set `01:DA6D LDA #$09 / CMP $1FB3` distinguishes three
cases. Below nine, `JSL $008549` queues request $1A and `INC
$1FB3` takes the count from 2 to 3. Exactly nine skips both
operations and costs 11,754. Above nine clamps to nine without a
request and costs 11,818. All three branches write mode 04.
On the next visit `01:DA68 JSL $00DB5C` clears words +$00,
+$02 and +$0E. `01:DA89` still refreshes descriptor +$20.
The vacant record stays unchanged through 622.

## Reuse controls

The heart comes from `29:D69A` (file $14D69A), selector 0B and
mask $01, at (1008,597). `00:DD69..DD92` writes integer Y,
selector, mask, integer X, status and link $FA4D. The new marker
at `7E:FA4D` is 1 alongside the previous marker. See the
[decoded life and heart branches](../native-code/x2/x2-life-cycle.md).

- **624** checks the mask against $1FD3, installs descriptor
  $E66D at +$20 and writes $28 to +$2F. No motion occurs.
- **625** takes `01:E3B5 REP #$20 / STZ $1A / STZ $1C`, removing
  both velocity words. Gravity at +$1E becomes 55.
- **626** tests bit 3 of +$2B. It is clear. `JSL $00D919`
  adds 55 to raw Y. Fraction $DC becomes $13 with a carry into
  integer Y. The negative speed selects action 02 and resets VY.
- **627** takes `01:E3F6 LDA $2B / BIT #$04`. The inherited bit
  selects `STZ $2F` and action 04. It still integrates another
  55 and submits the sprite before `01:E41A JSL $01D386`.
  The widened floor check changes integer Y from 598 to 599 at
  `08:D261` while retaining fraction $4A. +$2B is recomputed
  as $04 only after the action choice.

Each control changes only the listed inputs on 624. It carries
the complete resulting slot forward through 686 while supplying
the same camera, player and other external inputs on each visit.
A separate CPU fixture creates and collects a life from scratch
and reproduces the first twelve heart calls of every case.

| Initial fraction | +2B | Initial VY | First action 04 | Last raw Y | Last VY | 63 calls | Difference |
| ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: |
{cases}

The controls reach contact on 686 with the same external player
trajectory. Altering total work could change the full scheduler.
Only the first row has an independently observed route.

## Contact changes the current dispatch

Before player terrain correction on 660 the item reads X988. The
display ends at X985. For the pickup use coordinates at dispatch.
On 685 the horizontal separation is 16. On 686 the heart at
(1008,599) sees a player origin of (996,591). Its descriptor
`06:E66D` has half sizes (6,8). The separation equals the inclusive
X limit 12. On copies of 686, X995 misses. At X996, Y578 and
622 hit while 577 and 623 miss. Masked HP zero and $1F1D nonzero
also prevent contact in `01:D40B`.

`01:E452..E45B` selects action 06, writes $1F4F and immediately
enters $E463. `TSB $1FD3` changes $B6 to $B7. With capacity below
32 the routine sets $1F25–$1F2B to 1 and raises bit 7 of the
item header. In the very same display `00:CF21 LDX $1F2B / BNE
$CF2F` skips `$CF26`. The paired task trace has **seven** of the
usual eight callbacks. Subsequent [held visits](p01-moth-workers.md)
and [HUD release](p01-moth-full.md) are covered separately.

## Reproduction and scope

The [recording checks](p01-neons-exit.md#reproduction-and-scope)
cover 498 low-WRAM samples and 18,368 callbacks through 686.
The additional pass verifies 1,247 timestamps and beam positions
on 531–686, including 631 beyond the [second hop](p01-neons-second-hop.md).
All 153 item handlers run again from independent copies of the
CPU state with ordered marker times, 48 slot bytes and five flags
or counters compared. The receipt also checks 31 selected writes.
This is X2 USA CPU evidence. Graphics, audio and a complete managed
route beyond the entrance remain unverified.

`visits` records display, clocks, player X/Y, descriptor, flags,
status, mode, action, step, raw Y, VY, +$2B, +$2F, lives, heart
mask, $1F4F and both event markers. Write records contain display,
instruction, low-WRAM offset, width, value and resulting fraction.
The last dispatch digest covers only the seven observed PC and
clock pairs and a separate 54-byte state. The preceding dispatch
digests accumulate from 492.

```sh
cd tools/parity
python -B native_x2_neons_life.py --verify
python -B -m unittest test_x2_neons_life
python -B native_x2_neons_life.py --verify --rom
python -B native_x2_neons_life.py --verify --private "$PAIRED" \\
  --reference-dir "$LOW_SERIES" --tasks "$TASK_SERIES" --build "$TRUSTED_GAMEPLAY_BUILD"
```

Use the approved `XSHARP_TEST_ROM_X2`, private recording directories
and a trusted Release build with portable symbols. The check verifies
{len(SOURCES)} source documents. Use `--write` with the full private inputs to
regenerate the report. Keep media, state and raw traces private.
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
    print(f"X2 Neons life and heart 525–686 verified. CPU {bool(args.rom or args.private)}, full replay {bool(args.private)}.")


if __name__ == "__main__":
    main()

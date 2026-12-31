"""P01. Neons, Disk Boy and the shield during the second hop."""
import argparse
from base64 import b64encode
from hashlib import sha256
import json
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import documents, source_bytes
import native_x2_burner_guard as guard
import native_x2_neons_release as release
from native_x2_neons_release import (D, S, A, B, REVISION, asm, dash, ex, digest, word, require, follow,
    verify, raw_pos, preload, signed, foreground, material, checked, changed, run, Trace)
from native_probe import Probe


DEST=dash.DEST.parent/"p01-neons-second-hop"
FIRST,LAST=528,607
SOURCES=tuple(dict.fromkeys(guard.SOURCES+tuple("XSharp.Gameplay.X2/"+n+".cs" for n in
    ("X2DiskBoyHopWork","X2ActorFloorWork","X2AirborneBusterTask","X2PlayerAnimationClock"))))
PROGRAM=guard.PROGRAM.split("DiskBoyMotion m=null;")[0]+r'''
var grid=Convert.FromBase64String(Console.ReadLine());
byte Terrain(ushort x,ushort y)
{
    int c=(x-672)>>4,r=(y-784)>>4;
    if((uint)c>=8 || (uint)r>=12)throw new InvalidDataException($"Tile {x} {y}");
    return grid[8*r+c];
}
CollisionData Tile(Vector v)=>(CollisionData)Terrain((ushort)v.X.Floor(),(ushort)v.Y.Floor());
var m=new DiskBoyMotion((720,896),578,43);
var shield=new DiskBoyShieldMotion(default,m.Facing);
while(Console.ReadLine()is string line)
{
    string[] argsIn=line.Split(' ');
    int t=int.Parse(argsIn[0]);
    byte[] mem=Convert.FromBase64String(argsIn[1]);
    ushort U(int n)=>BitConverter.ToUInt16(mem,n);
    int Raw(int n)=>U(n)*256+mem[n-1];
    short Signed(int n)=>unchecked((short)U(n));
    X2PlayerAnimationState Pose(int n)=>new(mem[n+19],mem[n+15],mem[n+23],U(n+20));
    X2ArmFlightActor Shot(int n)=>new((ushort)n,mem[n+11],0x10d8,Raw(n+5),Raw(n+8),Signed(n+26),Signed(n+28),
        mem[n+18],mem[n+19],mem[n+23],mem[n+17],0,(mem[n+14]&1)!=0);
    int k=0xd18,h=0xdd8;
    int draws=0,px=U(0x9dd);
    ushort Draw()
    {
        draws++;
        return ushort.Parse(argsIn[2]);
    }
    byte cue=0;
    if(t>397 && t<606)
    {
        cue=m.Advance(px,mem[0x1f1e],mem[0xa07],Draw,Tile);
        if(shield.Advance(new(m.Origin,m.Facing,m.Animation.Flags,m.ShieldCondition,m.ShieldVisible,true))!=0)
            throw new InvalidDataException("Unexpected shield action");
    }
    if(t<528)continue;
    if(t==606)shield.Advance(new(m.Origin,m.Facing,m.Animation.Flags,m.ShieldCondition,m.ShieldVisible,false));
    int[] body=[m.State,m.Step,m.Timer,m.ShieldCondition,m.ShieldVisible?1:0,m.Origin.X.RawValue>>8,m.Origin.Y.RawValue>>8,
        m.Facing==Direction.RIGHT?64:0,m.Animation.ScriptAddress,m.Animation.Remaining,m.Animation.Frame,m.Animation.Flags,
        m.ProximityBand,-(m.Velocity.Y.RawValue>>8)];
    int[] shieldState=[shield.State,shield.Step,shield.Health,shield.Origin.X.RawValue>>8,shield.Origin.Y.RawValue>>8,
        -(shield.Velocity.Y.RawValue>>8),shield.Facing==Direction.RIGHT?64:0,shield.Animation.ScriptAddress,
        shield.Animation.Remaining,shield.Animation.Frame,shield.Animation.Flags];
    var player=default(X2PlayerDispatchState) with {Motion=new(Raw(0x9dd),Raw(0x9e0),0,0,0,0,0),
        Descriptor20=U(0x9f8),Flags11=mem[0x9e9],DamageGate8A=mem[0xa62]};
    object Work(bool armed,ushort cy)
    {
        var pool=new List<X2ArmFlightActor>();
        if(armed)foreach(int n in new int[]{0x1118,0x1158})if(mem[n]!=0)pool.Add(Shot(n));
        var weapons=pool.ToArray();
        ushort cx=U(0x1e5d),x=U(k+5),y=U(k+8);
        byte wait=mem[k+53];
        bool visible=(mem[k+14]&1)!=0;
        try
        {
            if(t<=572)
            {
                var job=t==572?X2DiskBoyGuardWork.StartHop(x,y,false,visible,cx,cy,wait,m.ProximityBand,bank,player,weapons):
                    X2DiskBoyGuardWork.Guard(x,y,false,visible,cx,cy,wait,Pose(k),bank,player,weapons);
                int shieldCycles=X2DiskBoyHopWork.HiddenShieldMasterCycles;
                if(t!=572)
                {
                    var follow=X2DiskBoyGuardWork.Follow(x,y,false,(mem[h+14]&1)!=0,cx,cy,Pose(h),player,weapons);
                    shieldCycles=follow.HandlerMasterCycles;
                }
                return new {cost=job.HandlerMasterCycles,shieldCycles,draw=job.Sprite.HasValue};
            }
            short vy=(short)(Signed(k+28)-64);
            var hop=X2DiskBoyHopWork.Measure(x,Raw(k+8)-vy,vy,false,visible,mem[k+47],cx,cy,player,weapons,Terrain);
            return new {cost=hop.BodyMasterCycles,shieldCycles=hop.ShieldMasterCycles,draw=hop.Sprite.HasValue};
        }
        catch(NotSupportedException e){return new {e.Message};}
    }
    Console.WriteLine(JsonSerializer.Serialize(new {t,cue,draws,body,shieldState,shield.Finished,shield.Visible,
        live=t<=606?Work(true,U(0x1e60)):null,empty=t<606?Work(false,U(0x1e60)):null,
        boundary=t==606?Work(true,580):null}));
}
'''


def managed(image,build,visits,rows):
    p=foreground(image,1)
    grid=bytes(material(p,672+16*i,784+16*j)for j in range(12)for i in range(8))
    ids=[sha256(source_bytes("XSharp.Enemies.X2/Assets/Enemies/DiskBoy08"+ext,revision=REVISION)).hexdigest().upper()
         for ext in (".json",".animations.json")]
    raw=[*documents(build,SOURCES,revision=REVISION),*ids,b64encode(asm.read(image,0x2F8000,32768)).decode(),
         b64encode(grid).decode()]
    for r in rows:
        t=r.phase.display
        if t<397 or not any(e[0]==0xce75 for e in r.schedule):continue
        b=r.low if t<FIRST else visits[t,D]["low"]
        draw=word(r.low,0x9d6) if t<FIRST else word(visits[t,S]["low"],0x9d6)
        raw.append(f'{t} {b64encode(b).decode()} {draw}')
    return [json.loads(v)for v in run_control(build,PROGRAM,raw,x2_gameplay=True,x2_enemies=True)]


CHOICE=((817,0,8),(817,1,8),(817,0,0),(847,0,8),(848,0,8),(593,0,8),(592,0,8))


def decision(q):
    return [q.trace.elapsed,q.byte(D+52),q.byte(D+2),q.byte(D+3),q.byte(D+53),
            q.byte(D+54),q.byte(D+55),signed(q.word(D+28)),q.word(0x9d6)]


def decision_control(image,x,first,second):
    q=Probe(image,d=D,db=6)
    q.trace=Trace(q)
    for i,value in ((0,1),(1,2),(2,2),(3,2),(7,54),(10,0x49),(15,128),(17,47),(19,127),
                    (22,0x7d),(23,142),(39,16),(51,47),(52,2),(53,1),(54,1),(55,1)):
        q.put(D+i,value)
    for i,value in ((5,720),(8,893),(20,0xF346),(28,65536-1145),(30,64),(32,0xD5D7)):
        q.put(D+i,value,2)
    for i,value in ((0x1E5D,690),(0x1E60,640),(0x9DD,x),(0x9D6,0x4E2F)):
        q.put(i,value,2)
    q.put(0x1F1E,first)
    q.put(0xA07,second)
    q.run(0xFDC7,limit=4000)
    return [x,first,second,*decision(q)]


def cleanup(q):
    q.trace=Trace(q)
    q.run(0xFDC7,limit=1000)
    return [q.trace.elapsed,q.byte(D),q.byte(D+1),q.byte(D+2),q.byte(D+3),
            q.byte(0x7EFA1B),q.byte(D+7),signed(q.word(D+28))]


def outer_control(image,cy):
    q=Probe(image,d=D,db=6)
    q.put(0x7EFA1B,1)
    for i,value in ((0,1),(1,2),(2,6),(3,4),(7,143),(10,0x49),(15,128),(30,64)):
        q.put(D+i,value)
    for i,value in ((5,720),(8,867),(12,0xFA1B),(28,65536-825)):
        q.put(D+i,value,2)
    q.put(0x1E5D,686,2)
    q.put(0x1E60,cy,2)
    return [cy,cleanup(q),cleanup(q)]


def controls(image):
    return dict(selection=[decision_control(image,*case)for case in CHOICE],
                retirement=[outer_control(image,y)for y in (574,579,932)])


def verify_choice(q,v,cases):
    for x,first,second,*expected in cases:
        temp=changed(v,(0x9dd,x))
        temp["low"][0x1f1e]=first
        temp["low"][0xa07]=second
        run(q,D,temp)
        require(decision(q)==expected,"Changed proximity selection")


def verify_window(q,v,r):
    require(r["live"]=={"Message":"Disk Boy left the active window."} and r["Finished"],"Exit guard")
    edges=[]
    for y in (574,579,580,931,932):
        clocks,b,_=run(q,D,changed(v,(0x1e60,y)))
        detail=[y,clocks,b[1],raw_pos(b,8),signed(word(b,28)),b[14]]
        if y==580:
            require(r["boundary"]==dict(cost=clocks,shieldCycles=798,draw=False),"Active projection")
        edges.append(detail)
    return edges


def agree(r,b,s,t):
    body=[b[2],b[3],b[53],b[54],b[55],raw_pos(b,5),raw_pos(b,8),*guard.motion(b),
          b[52],signed(word(b,28))]
    shield=[s[2],s[3],s[39]&127,raw_pos(s,5),raw_pos(s,8),signed(word(s,28)),*guard.motion(s)]
    require(body==r["body"] and shield==r["shieldState"],f"Changed motion at {t}")
    require(r["draws"]==int(t==572) and not r["cue"] and not r["Finished"] and r["Visible"]==bool(b[55]),
            f"Unexpected action at {t}")


def summarize(image,visits,rows,proof,predictions):
    stream=ex.digests(rows)
    require(stream["574"]==release.read()["dispatch"]["574"],"Changed previous sequence")
    dispatch={k:v for k,v in stream.items()if int(k)in (575,584,593,594,597,605,606,607)}
    q=dash.initialize(image,next(r.low for r in rows if r.phase.display==FIRST-1))
    preload(q)
    test=controls(image)
    verify_choice(q,visits[572,D],test["selection"])
    direct=sha256()
    timing=[]
    results=[]
    for t,r in zip(range(FIRST,LAST+1),predictions,strict=True):
        require(t==r["t"],"Wrong order")
        live=[]
        bare=[]
        for k in (D,S):
            v=visits[t,k]
            cost,post,marks=checked(q,v,k)
            direct.update(post)
            timing.append([t,k,marks])
            empty,without,_=run(q,k,changed(v,(A,0),(B,0)))
            require(post[:64]==without[:64],"Unexpected receiver interaction")
            live.append(cost)
            bare.append(empty)
        a=visits[t,D]["low"]
        b=visits[t,D]["after"]
        s=visits[t,S]["after"]
        require(word(b,12)==0xFA1B and word(s,55)==D and b[1]==s[1],"Unexpected owner link")
        if t<=605:
            agree(r,b,s,t)
            for key,(cost,follower)in (("live",live),("empty",bare)):
                require(r[key]==dict(cost=cost,shieldCycles=follower,draw=bool(b[14]&1)),f"{key} timing at {t}")
        elif t==606:
            edges=verify_window(q,visits[t,D],r)
        else:
            require(not any(b[:4]+s[:4]) and r["live"] is None,"Unexpected cleanup")
        results.append([t,*live,*bare,b[1],b[2],b[3],b[53],b[55],word(a,0x1e60),raw_pos(a,D+8),
                        raw_pos(b,8),signed(word(b,28)),a[D+14],b[14],s[14]])
    return dict(rom=asm.REVISIONS["X2"],revision=REVISION,observations=proof,dispatch=dispatch,
                direct=direct.hexdigest(),markers=digest(timing),managed=digest(predictions),
                controls=test,window=edges,visits=results)


def study(image,base,root,tasks,build):
    visits,rows,_=follow(image,base,LAST)
    proof=verify(root,base,tasks,rows)
    return summarize(image,visits,rows,proof,managed(image,build,visits,rows))


def check(data):
    require(data["rom"]==asm.REVISIONS["X2"] and data["revision"]==REVISION,"Wrong revision")
    require(data["observations"]==[419,16314,31396,616],"Wrong callback sequence")
    for t,r in zip(range(FIRST,LAST+1),data["visits"],strict=True):
        require(len(r)==17 and r[0]==t,"Wrong visit")
        fee=4872 if t<=548 else 2436 if t<=561 else 0
        require(r[1]-r[3]==r[2]-r[4]==fee,"Unexpected weapon cost")
        require(r[5]==(2 if t<=605 else 4 if t==606 else 0),"Unexpected lifetime")
    require(digest(data)=="d8f2d61f06c1b900568766f9bc2725e0987ee4a713816684aa7b6d1e93516c47",
            "Changed receipt")


def render(data):
    check(data)
    root="https://github.com/sharivan/XSharp/blob/"+REVISION+"/"
    game=root+"XSharp.Gameplay.X2/"
    actors=root+"XSharp.Enemies.X2/Enemies/Functional/"
    samples=[]
    for t,d,s,db,sb,mode,state,step,wait,show,cy,y0,y,vy,draw_in,draw_out,shield in data["visits"]:
        if t in (528,549,562,569,570,571,572,573,584,585,592,593,594,597,605,606,607):
            samples.append(f"| {t} | {mode:02X}/{state:02X}/{step:02X} | {wait} | {cy} | {y:,} | {vy:,} | "
                           f"{draw_in:02X}→{draw_out:02X} | {shield:02X} | {d:,} | {s:,} |")
    table="\n".join(samples)
    return f"""# P01 · X2 USA · Neons, Disk Boy's second hop

**Test lifetime before motion.** On display 605 the body starts
287 pixels below the camera and ends 290 below. That call still
moves. On 606 the old Y is 293 pixels below the new camera. The
body and shield both enter mode 04 before any more motion, then
release their slots on 607. Budget **788 + 676** intrinsic master
clocks for 606 and **666 + 414** for 607.

[Visits and task digests](p01-neons-second-hop.json) ·
[Generator](../../../tools/parity/native_x2_neons_second_hop.py) ·
[Tests](../../../tools/parity/test_x2_neons_second_hop.py)

## Engine comparison

At [`{REVISION[:9]}`]({root}XSharp.Tests/X2AirborneSearchTests.Approach.cs)
the [guard]({game}X2DiskBoyGuardWork.cs) and
[hop]({game}X2DiskBoyHopWork.cs) helpers agree with **78 calls
per actor** on 528–605, both with live weapon slots and with the
two shot headers independently cleared. The body sprite presence
also agrees. On 606 `Measure` explicitly reports `Disk Boy left
the active window.` Its caller needs to take the retirement path.
On a fresh copy of 606 with camera Y580, the same helper agrees
with the CPU at **15,928** body clocks, with no submitted sprite.
No managed cleanup time was assumed.

[DiskBoyMotion]({actors}DiskBoyMotion.cs) and
[DiskBoyShieldMotion]({actors}DiskBoyShieldMotion.cs) also match
the 14 body and 11 shield state fields on every visit through 605.
This separate test starts at initialization on 397 using body
(720,896), player X578 and retained band 43. It skips the two
missed admissions 484 and 491. Inputs include native player X,
the two raw context bytes, stage collision cells and the observed
random returns. The shield's `Finished` flag on 606 requires an
explicit owner loss in this test. The work tests import each
call's initial state. These checks leave the integrated schedule
and the source of the context bytes open.

## Timing and visibility

D points at $0D18 for ID $49 or $0DD8 for ID $4A. DBR is $06,
A8 and I8 on entry. `00:FDC7 JSL $058C1F` and `00:FDCC JSL
$058E83` have file offsets $007DC7 and $007DCC. The totals include
the returning RTS. Bank $05 addresses below map to file $028000
plus the low 15 bits. Bank $00 maps to file offset 0 plus those
bits. Raw Y and upward VY are in 1/256 pixel. The shield column
reports its +$0E byte on return, independently of the owner flag.

| Display | Mode/action/step | Wait | Camera Y | Raw Y | VY | Body +0E | Shield +0E | Body | Shield |
| --- | --- | ---: | ---: | ---: | ---: | --- | --- | ---: | ---: |
{table}

The 80 calls per slot total **759,902** and **473,314**. Clearing
only $1118 and $1158 on fresh copies saves 2,436 per occupied shot
**for each actor**. Both slots participate on 528–548, then one on
549–561. The 64-byte actor results stay identical in each control.
The saving totals 133,980 per actor. This comparison holds the
rest of the world fixed for each call.

The guard's shield control at +$37 stays 1 on 569–571 even though
its draw bit is clear on return. Both actors still pay the longer
contact path on 569. On 572 the owner clears +$37 and the linked
shield stops following at integer Y893. The body returns to the
draw window on 584 and leaves it again on 597. Each change affects
the contact path on the next call. This is independent of the
[Reploid release](p01-neons-release.md) in the same room.

## Three dispatches inside display 572

1. `05:8C1F LDX $01 / JMP ($8C24,X)` selects mode 02 at $8C79.
   The action call `LDX $02 / JSR ($8CBF,X)` at $8C83 selects
   $8CC7, $8D40, $8DAE or $8DED for choice, guard, disk or hop.
   At +$02/+03 = 02/02, `05:8D65 LDA $36` sees an intact shield.
   `DEC $35` takes 1 to 0. Z set reaches `STZ $02 / STZ $03`.
   The return loop `LDA $03 / BEQ $8C83` repeats immediately.
2. `05:8CC7` clears +$34. A16 computes `$09DD − $05` and negates
   negative distances before `CMP #$0080`. C set keeps band 0.
   A8 otherwise increments to band 1, then to 2 for $1F1E zero,
   then to 3 for $0A07 zero. `ASL / TAX / JMP ($8CF7,X)` selects
   $8CFF, $8D03, $8D19 or $8D2F. Only band 0 skips `JSL $08CB42`.
   Here 817 − 720 = 97, $1F1E = 0, $0A07 = 8. Band 2 uses the
   low nibble 9 of $EA19. Its thresholds 2 and 6 select hop.
3. `05:8DED LDX $03 / JMP ($8DF2,X)` uses offsets 0/2/4/6 for $8DFA, $8E18,
   $8E25 and $8E44. On entry, A16 `STZ $1A / LDA #$0507 / STA
   $1C` stops X and loads upward speed. A8 sets gravity $40, hides
   the shield, installs animation 3 and writes step 02. The first
   `JSL $00D98D` is on **573**.

The three visits to $8C85 start at clocks 732, 1,160 and 2,516.
Keeping the pre-call random word at $4E2F and changing the two
context bytes yields guard in band 1 or disk in band 3. Guard
immediately decrements the new 60 to 59. The strict boundary
tests at player X847/848 and X593/592 show that distance 127
draws and 128 skips. Negating a negative distance costs 32.
These context tests are counterfactuals.

For n = display − 572, 1 through 33, VY = 1287 − 64n and
raw Y = 228662 − 1287n + 32n(n+1). This carries the $36 fraction
left by the first landing on 497. `05:8E1C LDA $1D / BPL $8E24`
falls through on 593 at VY −57 and sets step 04. The first floor
test `05:8E29 JSL $08CD5E` follows on 594 at VY −121.

## Deferred cleanup

- `00:D813..D833` compares the unsigned 16-bit values
  `x−cameraX+64` and `y−cameraY+64` to 384 and 352 before motion.
  C set reaches `05:8CB8 SEP #$30 / LDA #$04 / STA $01`.
  The separate `00:D859` draw checks run after motion and use
  [−32,287] and [−16,239]. On copies of 606, camera Y580 and
  931 pass lifetime. Y579 and 932 fail at the adjacent pixels.
- `05:8EBA JSR $8FD8` reads the shield's word +$37 with I16.
  It points to $0D18. `CMP #$04 / BEQ $8FF3` on owner +$01
  returns C set and I8. `05:8ED3` sets shield mode 04 before
  testing whether the owner wants it shown.
- On 607 `05:8E53 JML $00DB4B` loads the body's +$0C event
  pointer $FA1B, temporarily sets DBR $7E and clears one byte.
  `05:8FB6 JML $00DB5C` lets the shield skip that step. Both
  clear the +$00, +$02 and +$0E words. The independent control
  primes the event byte with 1 and confirms 1 on the first visit,
  0 on the second, retaining Y fraction $8F and speed −825.

## Reproduction

The [private capture](p01-neons-exit.md#reproduction-and-scope)
and paired references provide 419 low-WRAM observations and
16,314 callbacks through 607. The additional eight-site pass has
616 stamps on 531–607, including 264 beyond the previous report.
Direct dispatches compare 160 ordered marker sequences and
40,960 selected result bytes. This is CPU evidence for X2 USA.
It does not measure pixels or audio.

`visits` gives display, body and shield clocks, the same with
empty weapon headers, mode, action, step, wait, owner show flag,
camera Y, raw Y before and after, VY, body +$0E before and after
and shield +$0E after. Motion checks compare action, step, X/Y,
VY, facing, script, countdown, frame and animation flags for both,
plus wait, condition, show flag and band for the owner and HP for
the shield. `window` rows give camera Y, clocks, mode, raw Y, VY
and draw byte.

```sh
cd tools/parity
python -B native_x2_neons_second_hop.py --verify
python -B -m unittest test_x2_neons_second_hop
python -B native_x2_neons_second_hop.py --verify --rom
python -B native_x2_neons_second_hop.py --verify --private "$PAIRED" \\
  --reference-dir "$LOW_SERIES" --tasks "$TASK_SERIES" --build "$TRUSTED_ENEMY_BUILD"
```

Use the approved `XSHARP_TEST_ROM_X2`, private directories and
a trusted Release build with portable symbols. This check verifies
{len(SOURCES)} source documents and two embedded resources. Use `--write`
with the full private arguments to regenerate. Keep media, state
and raw traces private.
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
    print(f"X2 Neons second hop 528–607 verified. CPU {bool(args.rom or args.private)}, full replay {bool(args.private)}.")


if __name__ == "__main__":
    main()

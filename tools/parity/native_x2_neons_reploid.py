"""P01. X2 USA. Hanged Reploid $0D98 through the Neons landing, first hop and removal."""
import argparse
from base64 import b64encode
from hashlib import sha256
import json
from pathlib import Path

import annotated_routines as asm
from linux_movie_audit import require
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
from native_x2_neons_dash import initialize, sha
from native_x2_neons_impact import compare, digest, route, word
from native_x2_moth_gameplay import preload
from native_x3_frost_post import Trace
from test_x2_bank01_pickups import foreground
from test_x2_slidame_contact import fork


REVISION = "654638a98a8a6a4031a8850a92b484a1a6c2c5a3"
DEST = asm.ROOT/"docs/parity/cloud-reviews/p01-neons-reploid"
R = 0x0D98
RPATHS = ("XSharp.Enemies.Common/EnemyDefinition.cs","XSharp.Enemies.X2/Enemies/Functional/HangedReploid.cs",
        "XSharp.Enemies.X2/Enemies/Functional/HangedReploidMotion.cs",
        "XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs","XSharp.Gameplay.X2/X2ActorAnimationWork.cs",
        "XSharpShared/Engine/Collision/CollisionData.cs","XSharp.Gameplay.X2/X2ReploidWork.cs",
        "XSharp.Gameplay.X2/X2ReploidWork.Entrance.cs","XSharp.Gameplay.X2/X2ContactBox.cs")
RCONTROL = r'''#nullable disable
using XSharp.Gameplay.X2;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using System.Text.Json;
''' + SYMBOL_CHECK.split("var tests =")[0] + r'''
_ = hidden;
_ = instance;
foreach(string suffix in new[]{"HangedReploid.json","HangedReploid.animations.json"})
{
    using var stream=typeof(HangedReploid).Assembly.GetManifestResourceStream("XSharp.Enemies.X2.Assets.Enemies."+suffix);
    if(!String.Equals(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stream)),Console.ReadLine()))
        throw new InvalidDataException("Metadata mismatch "+suffix);
}
var table=Convert.FromBase64String(Console.ReadLine());
var bank=Convert.FromBase64String(Console.ReadLine());
var m = new HangedReploidMotion((643,880));
CollisionData Tile(Vector v)
{
    int k=(v.X.Floor()-624)>>4,h=(v.Y.Floor()-848)>>4;
    if((uint)k>=4 || (uint)h>=7) throw new InvalidDataException($"Tile {v.X.Floor()} {v.Y.Floor()}");
    return (CollisionData)table[4*h+k];
}
while(Console.ReadLine() is string line)
{
    int[] v = Array.ConvertAll(line.Split(' '),int.Parse);
    int t=v[0];
    object landing=null;
    if(t is 514 or 515)
    {
        var anim=m.Animation;
        var pose=new X2PlayerAnimationState((byte)anim.Remaining,(byte)anim.Flags,(byte)(anim.Frame|0x80),
            (ushort)anim.ScriptAddress);
        try
        {
            var result=X2ReploidWork.Landing(644,927,false,false,(ushort)v[2],(ushort)v[3],pose,bank,default,[]);
            landing=new { result.HandlerMasterCycles, result.Animation.Flags, result.Animation.ScriptAddress };
        }
        catch(NotSupportedException e){landing=new { e.Message };}
    }
    int cue=t is 377 or 484 or 491 ? 0 : m.Advance(v[1],Tile);
    int[] resultState = [m.Origin.X.RawValue>>8,m.Origin.Y.RawValue>>8,m.State,m.Step,
            unchecked((ushort)(m.Velocity.X.RawValue>>8)),unchecked((ushort)(-(m.Velocity.Y.RawValue>>8))),m.Health,
            m.Animation.ScriptAddress,m.Animation.Remaining,m.Animation.Frame,m.Animation.Flags,
            m.Facing==Direction.RIGHT?64:0,m.Hop,m.Wait];
    Console.WriteLine(JsonSerializer.Serialize(new {t,resultState,cue,landing}));
}
'''


def vector(m):
    r=m[R:R+64]
    return [word(r,5)*256+r[4],word(r,8)*256+r[7],r[2],r[3],word(r,26),word(r,28),r[39]&127,
            word(r,20),r[19],r[23]&127,r[15],r[17]&64,r[0x35],r[0x33]]


def material(p,x,y):
    page=p.byte(0x7ee800+(x>>8)+32*(y>>8))
    cell=0x7e2800+512*page+32*(y>>4&15)+2*(x>>4&15)
    base=p.word(0x9c2)+65536*p.byte(0x9c4)
    return p.byte(base+p.word(cell))


def managed(build,image,sample):
    p=foreground(image,1)
    table=bytes(material(p,624+16*i,848+16*j) for j in range(7) for i in range(4))
    ids=[sha256(source_bytes("XSharp.Enemies.X2/Assets/Enemies/HangedReploid"+ext,revision=REVISION)).hexdigest().upper()
         for ext in (".json",".animations.json")]
    raw=[*documents(build,RPATHS,revision=REVISION),*ids,b64encode(table).decode(),
         b64encode(asm.read(image,0x2F8000,32768)).decode()]
    for t in range(377,574):
        low=sample(t-1)
        raw.append(f'{t} {word(sample(t),0x9DD)} {word(low,0x1e5D)} {word(low,0x1E60)}')
    return [json.loads(row) for row in run_control(build,RCONTROL,raw,x2_enemies=True,x2_gameplay=True)]


FIRST, LAST = 514, 574
MARKS=(0xFCB3,0x01BF3C,0x01BF41,0x01BF5E,0x01BE2D,0x01BE31,0x01BE37,0x01BE3B,0xFCB7)


class Window(route.Workers):
    """Observe body dispatch edges without changing the ordinary scheduler trace."""
    def append(self,pc):
        p=self.p
        t=p.display
        if FIRST<=t<=LAST and p.d==R and pc in MARKS:
            if pc==0xFCB3:
                require(t not in p.controls,"Repeated body visit")
                p.controls[t]=[p.word(k) for k in (0x1E5D,0x1E60,0x09DD,0x09E0)]
            p.breakpoints.setdefault(t,[]).append((pc,self.elapsed))
        super().append(pc)


def follow(image,movie):
    p,phase,pc,offset,pads=route.start(image,movie,"MN")
    p.controls,p.breakpoints={},{}
    p.trace=Window(p,None)
    rows=list(route.game.advance(p,phase,pc,offset,pads[:LAST-route.FIRST+1]))
    require(sorted(p.controls)==list(range(FIRST,LAST+1)), "Missing Hanged Reploid calls")
    return p,rows


def body(p):
    return bytes(p.byte(k) for k in range(R,R+64))


def project(p,camx,camy,px,py):
    p.d=R
    p._status(0x36)
    for addr,v in ((0x1E5D,camx),(0x1E60,camy),(0x9DD,px),(0x9E0,py)):
        p.put(addr,v,2)
    for k in range(0xE8,0xEE):
        p.put(k,0)
    p.trace=Trace(p)
    p.run(0xD211,limit=8000)
    tr=p.trace
    require(tr[-1]==0xFCB7,"Missing trampoline return")
    return tr.elapsed-tr.start[0xFCB3]


def replay(image,rows,p):
    low={r.phase.display:r.low for r in rows}
    b=initialize(image,low[FIRST-1])
    preload(b)
    b.put(0x7EFA16,1)
    actors=bytearray()
    details=[]
    for t in range(FIRST,LAST+1):
        controls=p.controls[t]
        cost=project(b,*controls)
        tr=b.trace
        visits=p.breakpoints[t]
        require(visits[0][0]==0xFCB3 and visits[-1][0]==0xFCB7,"Unexpected call limits")
        expected=visits[-1][1]-visits[0][1]+42
        real=body(b)
        state=low[t][R:R+64]
        require(expected==cost and real==state, f"Actor or cost mismatch at {t}")
        require([(k,v-visits[0][1]) for k,v in visits]==
                [(k,tr.start[k]-tr.start[0xFCB3]) for k in MARKS if k in tr.start],
                f"Different handler section at {t}")
        actors.extend(real)
        divs=(0x01BF41,0x01BE2D,0x01BE31)
        bounds=[tr.start[0xFCB3]]+[tr.start[k] for k in divs if k in tr.start]+[tr.elapsed]
        sections=[end-start for start,end in zip(bounds,bounds[1:])]
        if t==LAST:
            sections += [0,0,0]
        cue=8 if 0x01C003 in tr else 9 if 0x01C02D in tr else 0
        signed=lambda w:(w^0x8000)-0x8000
        details.append([t,cost,*sections,real[1],real[3],real[4]+256*word(real,5),real[7]+256*word(real,8),
                        signed(word(real,26)),signed(word(real,28)),word(real,20),real[19],real[15],real[0x35],
                        real[0x33],cue,*controls[:2]])
    require(not b.byte(0x7EFA16) and not b.word(R), "Event and actor still linked")
    return details,sha(actors)


def marker(image):
    p=foreground(image,1)
    p.d=R
    p.put(0x7EFA16,1)
    for k,v in ((0,1),(1,2),(2,4),(3,4),(7,128),(10,17),(15,128),(17,43),(18,4),(19,1),(22,13),
                (23,128),(30,64),(39,8),(40,2),(52,43),(60,1)):
        p.put(R+k,v)
    for k,v in ((5,644),(8,927),(12,0xFA16),(20,0xADC3),(32,0xC2FE),(56,643)):
        p.put(R+k,v,2)
    return p


def snap(p):
    return [p.byte(R+1),p.byte(R+3),p.byte(R+17)&64,p.word(R+26),p.word(R+28),p.word(R+20),
            p.byte(R+19),p.byte(R+15),p.byte(R+53),p.byte(R+51),p.byte(0x7EFA16)]


def controls(image):
    start=marker(image)
    admission=[]
    for camx,camy in ((630,682),(630,688),(630,687),(676,688),(677,688),(708,682),(709,682),
                       (630,640),(630,639),(630,636)):
        p=fork(start)
        cost=project(p,camx,camy,762,788)
        admission.append([camx,camy,cost,p.byte(R+1),p.byte(R+3),p.byte(R+14)])
    branches=[]
    p=fork(start)
    cost=project(p,630,682,762,788)
    branches.append([cost,*snap(p)])
    for px in (643,644,645):
        sub=fork(p)
        cost=project(sub,634,682,px,788)
        branches.append([cost,*snap(sub)])
    p=fork(start)
    p.put(R+15,0)
    p.put(R+19,2)
    cost=project(p,630,682,762,788)
    branches.append([cost,*snap(p)])
    p=fork(start)
    p.put(R+15,0)
    p.put(R+20,0xADC0,2)
    cost=project(p,627,682,758,788)
    branches.append([cost,*snap(p)])
    retired=[]
    for camx,camy in ((709,682),(630,639),(630,636)):
        p=fork(start)
        project(p,camx,camy,762,788)
        cost=project(p,camx,camy,762,788)
        retired.append([cost,*snap(p)])
    return dict(lifetime=admission,flags=branches,release=retired)


def study(image,base,root,build):
    movie = base/"MN"/"normal"/"recording.bk2"
    require(route.full.live.digest(movie).upper()==route.full.live.reference("MN")["movie_sha256"].upper(),
            "Wrong private recording")
    p,rows = follow(image,movie)
    details,state = replay(image,rows,p)
    observations = compare(base,root,rows)
    low = {r.phase.display:r.low for r in rows}
    records = managed(build,image,low.__getitem__)
    for t,r in zip(range(377,574),records,strict=True):
        require(r["t"]==t and vector(low[t])==r["resultState"], f"Motion disagreement at {t}")
        if t>=FIRST:
            require(r["cue"]==details[t-FIRST][-3], f"Different command at {t}")
    return dict(rom=asm.REVISIONS["X2"],revision=REVISION,observations=observations,
                rows=details,state=state,motion=digest(records),controls=controls(image),
                accepted=records[514-377]["landing"],blocked=records[515-377]["landing"])


def check(data):
    require(data["revision"]==REVISION and data["rom"]==asm.REVISIONS["X2"],"Wrong revisions")
    require(data["observations"]==[386,14925,31396],"Incomplete paired reference")
    require(data["accepted"]==dict(HandlerMasterCycles=3774,Flags=128,ScriptAddress=0xADC3) and
            data["blocked"]==dict(Message="A finished landing selects Hanged Reploid's next action."),
            "Landing guard changed")
    for t,r in zip(range(FIRST,LAST+1),data["rows"],strict=True):
        require(len(r)==20 and r[0]==t and r[1]==sum(r[2:6]), f"Visit sections {t}")
        require(r[3]==(1068 if t<LAST else 0), f"Contacts {t}")
        require(r[6]==(2 if t<573 else 4 if t==573 else 0), f"Major action {t}")
        require(r[7]==(4 if t==514 else 6 if t==515 else 8 if t<=530 else 10 if t<=543 else 12 if t<=558
                      else 8 if t<=573 else 0), f"Step {t}")
        n=max(0,min(13,t-531))
        expected_y=237440-512*n+32*n*(n+1) if t<544 else 237376
        require(r[8:10]==[164864+384*n,expected_y], f"Hop position {t}")
        require(r[17]==(8 if t==531 else 9 if t==544 else 0), f"Command {t}")
        if t<573:
            require(r[5]==(858 if r[8]//256-r[18] < -32 else 1022), f"Submission {t}")
    require(data["controls"]["flags"][2]==data["controls"]["flags"][3],"Equality should face right")
    require(digest(data)=="784a1821b84caee3e3454d278011cca63bfde2b63e876b7dd0e9514fec602aac",
            "Changed receipt")


def render(data):
    check(data)
    link = "https://github.com/sharivan/XSharp/blob/"+REVISION
    count,callbacks,paired = data["observations"]
    table = []
    for t,cost,a,b,c,d,major,step,x,y,vx,vy,script,timer,flags,hop,wait,cue,cx,cy in data["rows"]:
        if t in (514,515,516,517,523,527,530,531,532,536,538,539,540,541,542,543,544,545,546,
                 551,558,559,560,569,573,574):
            table.append(f"| {t} | {major:02X}/{step:02X} | {x} | {y} | {vy} | {script:04X} | {timer} | "
                         f"{a:,} | {b:,} | {c:,} | {d:,} | **{cost:,}** |")
    return f"""# P01 · X2 USA · Neons, the older Hanged Reploid on 515

**The landing marker changes the next step on 515.** For slot `$0D98`
measure **3,934 master clocks** from `$00:FCB3` through the RTS at
`$00:FCB7`. Keep the body still at (644, 927.5). Choose its heading
and prepare the jump on 516. The jump command occurs on 531 and
the first position change on 532. This is a different actor from the
[one whose support breaks on 530](p01-neons-invisible-satellite.md).

## Managed boundary

At `{REVISION[:9]}`, [the continuous check]({link}/docs/parity/x2-moth-interrupt-boundary.md#disk-boy-raises-the-shield-during-the-landing-exit)
reaches 514. Two calls isolate [`X2ReploidWork.Landing`]({link}/XSharp.Gameplay.X2/X2ReploidWork.cs#L9-L20).
The first accepts the 514 input and returns 3,774 clocks, script
`ADC3` and flags `80`. The next raises `{data["blocked"]["Message"]}`
before measuring the work on 515.

The [motion controller]({link}/XSharp.Enemies.X2/Enemies/Functional/HangedReploidMotion.cs#L182-L254)
already handles this transition. Starting at the placement (643, 880)
on 377, the controller matches 14 fields on each of 197 observations
through 573. Those fields are two raw positions, action, step, two
velocities, HP, script, countdown, frame index, frame flags, heading,
hop index and wait. Use the existing transition when extending the work
calculation. Continue charging both contact gates even with no submitted
sprite. Keep actor lifetime separate from motion.

## Steps, markers and slot lifetime

All addresses refer to the unheadered X2 USA revision. D is `0D98`
and DBR is `06` on actor entry. Native velocity Y is positive up.
The table shows selected instructions. The two dispatch tables take
even byte offsets. Action `+02` stays 04 while the body is released.

| SNES | ROM | Decoded operation and evidence |
|---|---|---|
| `00:D221` | `005221` | `LDA $0A / ASL / TAX / JMP ($FB8E,X)`. ID 11 selects `$00:FBB0 → FCB3`. `JSL $01:BDE2` dispatches `+01` through `BDE7`. |
| `01:BE28` | `00BE28` | `LDX $02 / JSR ($BE45,X)` selects `BF3C`. `LDX $03 / JSR ($BF63,X)` maps steps 04, 06, 08, 0A and 0C to `BFAE, BFB8, BFFC, C00C, C043`. |
| `01:BFAE` | `00BFAE` | A8. `LDA $0F / BMI $BFB3` takes the prior marker. `LDA #$06 / STA $03 / RTS` defers preparation to 516. No motion or command. |
| `08:C677` | `044677` | `DEC $13` reaches zero. With DBR 2F and A16, add three to `+14`. The negative flag at `+0F` selects the signed loop displacement at `ADC6`. This revisits `ADC3` on 515 with one tick. |
| `01:BFB8` | `00BFB8` | `TRB $11` clears bit 6. `REP #$20 / LDA $C30E / STA $1A` sets −384. `LDA $09DD / CMP $05 / BCC` keeps left only for strictly smaller X. Otherwise negate VX and set bit 6. Copy VX to `+3A`. |
| `01:BFE2` | `00BFE2` | `SEP #$30 / STZ $1F / STZ $35`. Load word `$06:C310` into `+1C` for +512. `LDA #$04 / JSL $08:C690` starts `ADC8`. Step 08 then waits for another negative marker. |
| `01:BFFC` | `00BFFC` | `LDA $0F / BMI $C001` consumes the marker produced on 530. `JSL $00:851E` takes command 08. Store step 0A and return. |
| `01:C00C` | `00C00C` | `JSL $00:D98D` subtracts gravity 64 from VY before integrating X and Y. `JSL $08:CD5E` checks `C2FE` afterwards. `BIT #$04` tests floor before `BIT #$0B` for other contacts. |
| `01:C02B` | `00C02B` | On 544 post command 09, load selector 05, read wait from `$06:C312,X` using hop index `+35` and enter 0C. Floor correction keeps fraction 64. |
| `01:C043` | `00C043` | An ending marker, zero wait and hop index 0 allow the next hop. On 559 five increments select the next five-byte row at `$06:C313`. Reuse the heading and return to 08. |
| `01:BE31` | `00BE31` | `JSL $00:D813 / BCS $BE3B` fails the wider lifetime window on 573. Y 927 minus camera Y 636 is 291. `$C2AC` finds no support link. `+01` becomes 04 while `+03` remains 08. |
| `01:C294` | `00C294` | On 574 `JML $00:DB4B` uses X16 for event link `FA16`. The temporary bank switch clears `$7E:FA16` before the header and flag words clear. |

## Work per call

The [receipt](p01-neons-reploid.json) contains every call from 514
through 574. Costs exclude the 360 clocks from `$00:D211` to the
trampoline and exclude refresh. Split at `$01:BF41`, `$01:BE2D`
and `$01:BE31`. A is the action path including the trampoline entry,
B the contact work, C the animation tick, D the lifetime and submission
path including return. The release call bypasses all three split points.

| Display | +01/03 | Raw X | Raw Y | VY | Script | Ticks | A | B | C | D | Total |
|---:|---|---:|---:|---:|---|---:|---:|---:|---:|---:|---:|
{chr(10).join(table)}

* The 160 extra clocks on 515 over 514 are 52 for the marker branch
  plus 108 for the animation loop. A simple decrement costs 294,
  advancing to the next entry 868, following a loop 976.
* `+0E` is zero on these live calls. The `$08:D79A` and `$08:D752`
  gates cost 356 and 264 including their JSLs. With descriptor setup
  and returns, the contact section always costs 1,068.
* The first hop makes 13 steps at VX 384. For step n from 1 to 12,
  X = 164864 + 384n and Y = 237440 − 512n + 32n(n + 1), in 1/256
  pixels. On step 13 the floor check leaves X 169856 and Y 237376.
  The stored speeds remain +384 and −320 through the landing.
* A hidden sprite can still occupy its slot. When the narrow X test
  fails, the final section costs 858. An X pass and Y rejection costs
  1,022. Controls with body X 644 place camera X at 676 and 677 to
  cross the narrow boundary, then 708 and 709 to cross the wide one.
  At Y 927 the corresponding camera thresholds are 688/687 and 640/639.
  The linked release costs 742 on the following visit.

## Evidence and reproduction

The [full native replay](p01-moth-full.md) starts at the private
recording's initial state. Across displays 189–574, {count} low WRAM
samples of 8,192 bytes, DMA requests and {callbacks:,} ordinary callbacks
match. The paired recording contains {paired:,} callbacks including
weapon hooks across the full route. A second actor-only replay starts
from 513 with event link restored. It takes just the live pre-scroll
camera and player coordinates on entry. All 61 sets of 64 actor
bytes and section timestamps match the integrated path.
The managed check uses initial placement, the player's integer X,
the level's 28 local collision cells and the two blocked displays
484 and 491. Its commands agree on 531 and 544. Lifetime and the
remaining scheduler work need separate implementation checks.

Rows store display, total, four sections, major routine, step, raw X/Y,
signed VX/VY, script, remaining ticks, flags, hop index, wait, command
and both pre-scroll camera coordinates. The 574 position and script
cells are residual data in an inactive slot.

Run `python -B tools/parity/native_x2_neons_reploid.py --verify`
offline and append `--rom` for independent CPU checks with the approved
`XSHARP_TEST_ROM_X2`. Run `python -B -m unittest discover -s tools/parity -p test_x2_neons_reploid.py`.
For full replay append `--private PATH --reference-dir PATH --build PATH`
with the same capture parents as [the satellite control](p01-neons-invisible-satellite.md)
and a trusted Release .NET 9 build including the X2 enemy assembly and
both Hanged Reploid metadata resources. The check verifies the symbols,
nine source files and both embedded metadata digests at `{REVISION[:9]}`.
The local gameplay and shared build uses an XSharp base reference
from `ce0f310a6` and existing source-checked enemy libraries.
Use `--write` instead of `--verify` to regenerate. Keep recordings,
builds and original game data private.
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
    print(f"X2 Neons Reploid 514–574 verified. CPU {bool(args.rom or args.private)}, full replay {bool(args.private)}.")


if __name__ == "__main__":
    main()

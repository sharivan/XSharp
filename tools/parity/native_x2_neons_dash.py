"""P01. Neons physical air dash with the second arm shot still in the pool."""
import argparse
from base64 import b64encode
from hashlib import sha256
import json
from pathlib import Path
from struct import pack
from zipfile import ZipFile

import annotated_routines as asm
import linux_x2_moth_full as full
from linux_movie_audit import require
from linux_x2_moth_entry import vblank_phase
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
from native_x2_moth_cx4 import stamp
from native_x3_catfish_scenes import KEY, buttons
from native_x3_frost_post import Trace
from native_x3_poll_clock import USABLE
from test_x2_bank01_pickups import foreground
from test_x2_bank08_charge_switch import arm, empty_queues
from test_x2_bank08_player import X2Bank08Player
from test_x2_slidame_contact import fork


P = 0x09D8
REVISION = '8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b'
SOURCES = tuple("XSharp.Gameplay.X2/"+name+".cs" for name in (
    "X2PlayerDispatchWorkPlanner","X2PlayerDispatchWorkPlanner.Arm","X2PlayerDispatchWorkPlanner.Charge",
    "X2PlayerDispatchWorkPlanner.Ladder","X2PlayerDispatchWorkPlanner.LockedFall","X2PlayerDispatchWorkPlanner.Wall",
    "X2NormalGameplayClock","X2AirborneBusterTask"))
PROGRAM = r'''#nullable disable
using XSharp.Gameplay.X2;
using System.Text.Json;
''' + SYMBOL_CHECK.split("var tests =")[0] + r'''
_ = hidden;
_ = instance;
while(Console.ReadLine() is string line)
{
    var fields=line.Split(' ');
    int t=int.Parse(fields[0]);
    byte[] bytes=Convert.FromBase64String(fields[1]);
    var loader=X2NormalGameplayClock.FromInitialState(new(),new(),new(),bytes,[0x40,0x80,0x20,8,4,1]);
    var player=loader.Player;
    var input=new X2PlayerDispatchInput(ushort.Parse(fields[2]),ushort.Parse(fields[3]),
        byte.Parse(fields[4]),ulong.Parse(fields[5]),WeaponSlots:ushort.Parse(fields[6]));
    var reads=0;
    try
    {
        var result=X2PlayerDispatchWorkPlanner.MeasureNormal(player,input,(x,y)=>{ reads++; return 0; });
        Console.WriteLine(JsonSerializer.Serialize(new {t,reads,player.SecondArmInFlight,result.IntrinsicMasterCycles,
                result.Player.Mode,result.Player.Substate,result.Player.Motion.XRaw,result.Player.Motion.YRaw}));
    }
    catch(NotSupportedException e)
    {
        Console.WriteLine(JsonSerializer.Serialize(new {t,reads,player.SecondArmInFlight,e.Message}));
    }
}
'''


def managed(build, rows):
    build = Path(build).resolve()
    raw = [*documents(build,SOURCES,revision=REVISION)]
    for t,memory,row in rows:
        def mask(start,count,stride):
            return sum(bool(memory[start+i*stride])<<i for i in range(count))
        raw.append(' '.join(map(str,(t,b64encode(memory).decode(),row['held'],row['edge'],row['logic'],
            mask(0x1818,40,32),mask(0x10d8,9,64)))))
    return [json.loads(v) for v in run_control(build,PROGRAM,raw,x2_gameplay=True)]


def synthetic(image, *, right=True, vy=-557, mode=8, gear=0x6B, air=0x178,
              held=None, edge=0x80, parts=3, flags=0, tiles=(), animation_offset=0):
    p=arm(image,0)
    p.d=0
    p.trace=Trace(p)
    p.put(0x1FD0,gear)
    p.put(P+0x6F,animation_offset)
    X2Bank08Player.terrain(p,tiles)
    sign=1 if right else -1
    face=64*int(right)
    if held is None:
        held=0xC080|(0x100 if right else 0x200)
    for k,v in [(2,mode),(3,2),(15,0x82),(17,0x22|face),(19,3),(23,0x9B),(0x2B,0),(0x35,parts),
                (0x50,255),(0x52,3),(0x55,16),(0x57,9),(0x58,2),(0x69,face),(0x7D,parts),(0x7E,flags),
                (0x7F,2),(0x80,18),(0xA4,27)]:
        p.put(P+k,v)
    for k,v in [(20,0xA530),(26,sign*376),(28,vy),(0x20,0xB045),(0x36,held),(0x38,held&~edge),
                (0x3A,edge),(0x5C,air),(0x31,0x9609)]:
        p.put(P+k,v&65535,2)
    for i in range(parts):
        p.put(0x10D8+i*64,1)
    empty_queues(p)
    p.run(0x089428,limit=5000)
    return p


DEST = asm.ROOT/"docs/parity/cloud-reviews/p01-neons-air-dash"
FIRST, LAST = 509,529
HITS = (0xCEA4,0x089428,0x08946D,0x089470,0xCEA8)
GUIDE = ("Expected a single X2 dash shot during a rising jump.",
         "Expected an unobstructed X2 air dash with the original heading.",
         "Expected normal ground controls, a manual dash, jump or free fall.")


def sha(value):
    return sha256(value).hexdigest()


def player(p):
    """Coordinates and rates are raw. The native Y velocity is positive up."""
    signed = lambda word: (word^0x8000)-0x8000
    return [p.byte(P+2),p.byte(P+3),p.byte(P+4)+256*p.word(P+5),p.byte(P+7)+256*p.word(P+8),
            signed(p.word(P+26)),signed(p.word(P+28)),p.word(P+0x20),p.byte(P+0x52),p.byte(P+0x7E),
            p.byte(P+0x35),p.byte(P+0x7D),p.byte(P+0x87),p.byte(P+0x4E)]


def dispatch(p, held):
    old = p.word(P+0x36)
    for offset,value in ((0x36,held),(0x38,old),(0x3A,held&~old)):
        p.put(P+offset,value,2)
    for a in (0xA1,0xA2,0xA3,0xA4,0xA5,0xA6,0xA7,0xE8,0xE9,0xEA,0xEB,0xEC,0xED,0x1F38,0x1F1E):
        p.put(a,0)
    p.d = 0
    p.trace = Trace(p)
    p.run(0xCE75, stop=(0xCEA4,))
    require(p.trace.elapsed==596, "Different pre-player admission")
    p.run(0xCEA4, stop=(0xCEA8,), limit=4000)
    return p.trace.elapsed


def span(p, address):
    return bytes(p.byte(address+i) for i in range(192))


def initialize(image, low):
    p = foreground(image,1)
    require(len(low)==8192 and low[0x1FAD]==1, "Expected Moth stage")
    p._ram.update(enumerate(low,0x7E0000))
    p.s = 0x136
    p._status(0x36)
    return p


def window(p, pads, *, follow=True):
    """Predict without reading a later state or timestamp."""
    predictions = []
    for t, held in enumerate(pads, FIRST):
        cost = dispatch(p,held)
        tr = p.trace
        require(not tr.dma and tr[0]==0xCEA4 and tr[-1]==0x0894C5, "Unexpected player exit")
        sites = [tr.start[pc] for pc in HITS[:-1]]+[cost]
        marks = [tr.start[0x08947B],tr.start[0x08960B],tr.start[0x08947E],cost]
        sections = [b-a for a,b in zip([0]+marks,marks)]
        require(sum(sections)==cost and min(sections)>0, "Unexpected envelope")
        internal = {}
        if t==FIRST:
            landmarks = (0x08BB8D,0x08BBAE,0x08BBB2,0x08BB84,0x08BB88,0x08BBC9,
                         0x089D04,0x089D45,0x089D70,0x089D73,0x08947E)
            internal = {f"{a:06X}":tr.start[a] for a in landmarks}
        if t==512:
            require(0x08C232 in tr and p.byte(0x1858)==1 and p.word(0x1862)==0x020B, "Effect allocation")
        at_exit = player(p)
        p.run(0xCEA8,stop=(0xCEBD,),limit=5000)
        weapon = p.trace.elapsed
        require(0xD0A0 in p.trace, "Expected the weapon scan")
        p.run(0xCF10,stop=(0xCF26,),limit=5000)
        if follow:
            p.put(0x1E5D,p.word(P+5)-128,2)
        predictions.append(dict(t=t,cost=cost,sections=sections,offsets=sites,entry=internal,
                                atExit=at_exit,after=player(p),weapon=weapon,
                                camera=[p.word(0x1E5D),p.word(0x1E60)],
                                body=span(p,P),parts=span(p,0x10D8)))
    return predictions


def compare(events, predictions, memory):
    observations = [e for e in events if e["pc"] in (*HITS,0x7E2000,0xCE75)
                    and FIRST<=e["frame"]<=LAST]
    selected = {(e["frame"],e["pc"]):e for e in observations}
    require(len(selected)==len(observations)==7*(LAST-FIRST+1), "Missing or duplicate callbacks")
    clocks = bytearray()
    state = bytearray()
    result = []
    for r in predictions:
        t = r["t"]
        marker = selected[t,0x7E2000]
        phase = vblank_phase(t,marker["cycles"])
        start = selected[t,0xCE75]
        line = start["v"]-225
        short = int(phase.odd and line>=16)
        origin = phase.origin+1364*line-4*short
        dot = start["cycles"]-origin
        require(0<=line<37 and phase.matches(start), "Unexpected admission line")
        begin = line*USABLE-4*short+dot-40*(dot>=538-origin%8)
        require(stamp(phase,begin)==start["cycles"], "Refresh phase disagrees")
        for pc,offset in zip(HITS,r["offsets"]):
            actual = selected[t,pc]
            tick = stamp(phase,begin+596+offset)
            require(phase.matches(actual) and actual["cycles"]==tick, f"Clock mismatch {t} at {pc:06X}")
            clocks += pack("<Q",tick)
        end = selected[t,0xCEA8]
        require((end["playerX"],end["playerY"])==tuple(r["atExit"][2:4]), "Position at player exit")
        r["elapsed"] = end["cycles"]-selected[t,0xCEA4]["cycles"]
        target = memory[t*8192:t*8192+8192]
        require(not any(target[0xE8:0xEE]), f"Undrained priority queue at {t}")
        for address,key in ((P,"body"),(0x10D8,"parts")):
            require(r[key] == target[address:address+192], f"Record mismatch {t} at {address:04X}")
            state.extend(r[key])
        cam = [int.from_bytes(target[k:k+2],"little") for k in (0x1E5D,0x1E60)]
        require(cam == r["camera"], f"Camera mismatch {t}")
        result.append({k:v for k,v in r.items() if k not in ("body","parts","offsets")})
    return dict(rows=result,ticks=sha(clocks),state=sha(state))


def read_pads(log, first, last):
    return [buttons(log[t+1]) for t in range(first,last+1)]


def inputs(base,root):
    reference = full.live.reference("MN")
    movie = base/"MN"/"normal"/"recording.bk2"
    require(full.live.digest(movie).upper()==reference["movie_sha256"].upper(), "Wrong private movie")
    with ZipFile(movie) as z:
        log = z.read("Input Log.txt").decode("utf-8-sig").splitlines()
    require(log[:2]==["[Input]",KEY] and log[-1]=="[/Input]" and len(log)==920, "Input layout")
    memory = (root/Path(reference["movie"]).stem/"scene-memory.bin").read_bytes()
    require(len(memory)==918*8192, "Incomplete low WRAM series")
    return log,memory


def study(image,base,root,build):
    log,memory=inputs(base,root)
    before = lambda t: memory[(t-1)*8192:t*8192]
    pads = read_pads(log, FIRST, LAST)
    initial = initialize(image,before(FIRST))
    require(player(initial)==[8,2,188940,201882,376,-557,0xB045,3,0,3,3,0,3], "Unexpected 508 input")
    require(initial.word(P+0x36)==0xC100 and pads==[0xC180]+[0x4180]*20,"Unexpected button edge")
    predictions = window(fork(initial),pads)
    frozen = window(fork(initial),pads,follow=False)
    control = fork(initial)
    control_time = dispatch(control,pads[0]&~128)
    events,proof = full.paired(base,root,"MN")
    result = compare(events,predictions,memory)
    result.update(rom=asm.REVISIONS["X2"],revision=REVISION,callbacks=proof["callbacks"],
                  frozenFirst=next(r["t"] for r in frozen if not r["parts"][0]),
                  noDash=[control_time,*player(control)])
    calls = {e["frame"]:e for e in events if e["pc"]==0xCEA4}
    tests = [(t,before(t),calls[t]) for t in range(508,530)]
    tests.append((509,before(509),dict(calls[509],held=pads[0]&~128,edge=0)))
    result["managed"]=managed(build,tests)
    result["controls"]=independent(image)
    return result


def independent(image):
    """Direct player calls on a synthetic clear floorless patch. No scene inputs."""
    require(asm.read(image,0x089688,4)==pack("<HH",0x9D04,0x9DD2),"Mode pointer changed")
    costs = []
    for queue in (31,32):
        p = arm(image,0)
        p.d = 0x1158
        p.trace = Trace(p)
        p.put(0xEC,queue)
        p.run(0xD8EF)
        require(p.byte(0xEC)==32 and bool(p.word(0x83E))==(queue<32), "Priority insertion")
        costs.append(p.trace.elapsed)
    require(costs[0]-costs[1]==172, "Full priority queue cost")
    trials = []
    for right in (True,False):
        for parts in (1,2,3):
            for vy in (-557,-256,-1,0,1,511):
                p = synthetic(image, right=right, parts=parts,vy=vy)
                sign = 1 if right else -1
                r = player(p)
                require(r[:12] == [84,1,136*256+sign*885,192*256,sign*885,(vy&255)-256,0xB045,
                                   15,64,parts,parts,0], "Mixed-width air-dash entry")
                require(p.trace.elapsed+62 == (41410 if right else 41552), "Heading clock changed")
                trials.append(r)
    guards = []
    for changes in (dict(edge=0,held=0xC100),dict(gear=0x63),dict(air=885),
                    dict(tiles=[(143,200,59)]),dict(tiles=[(143,182,59)]),dict(tiles=[(150,200,59)])):
        p = synthetic(image,**changes)
        guards.append([p.byte(P+2), p.trace.elapsed+62])
    require(guards==[[8,12936],[8,30154],[8,30376],[8,33308],[8,35928],[84,28042]],
            "Dash admission guard mismatch")
    recovery = []
    for variant in ("steer","neutral","release","reverse"):
        p = synthetic(image)
        for i in range(1,25):
            held = dict(steer=0x4180,neutral=0x4080,release=0x4100,reverse=0x4280)[variant]
            empty_queues(p)
            p.put(P+0x38,p.word(P+0x36),2)
            p.put(P+0x36,held,2)
            p.put(P+0x3A,0,2)
            p.run(0x089428,limit=4000)
            if p.byte(P+2)==0x56 and p.byte(P+3)==0:
                recovery.append([i,p.byte(P+0x52)])
                if i==1:
                    break
            if p.byte(P+2)==8:
                recovery[-1].append(i)
                break
    require(recovery==[[16,255,17],[16,255,24],[1,15],[1,15]], "Recovery boundary")
    return dict(matrix=sha(json.dumps(trials,separators=(",",":")).encode()), count=len(trials),
                guards=guards,recovery=recovery)


def expected(t, *, after):
    """Closed form for just this clear, rightward sequence."""
    require(FIRST<=t<=LAST, "Outside Neons dash")
    n = min(17,t-508)
    gravity = max(t-526,0)
    mode,phase = (0x54,1) if t<=524 else ((0x56,0) if t==525 else (8,2*int(t>=527)))
    x = 188940 + 885*(n+gravity)
    y = 201882 + 32*gravity*(gravity+1)
    count = 3-int(t>=522-int(after))
    return [mode,phase,x,y,885*int(t!=526),-45 if t<=525 else -64*gravity,
            0xB045 if t<=525 else 0xA153, (16-n)&255,64,count,count,
            4*int(t==526),3 if t<=525 else 7]


def check(data):
    require(data["revision"]==REVISION and data["rom"]==asm.REVISIONS["X2"], "Different revisions")
    require(data["callbacks"]==31396 and data["frozenFirst"]==517, "Changed run or camera control")
    require(data["noDash"]==[12936,8,2,189316,202503,376,-621,0xB045,3,0,3,3,0,3], "No-dash control")
    calls = data["managed"]
    rows = data["rows"]
    require(len(calls)==23 and len(rows)==21, "Incomplete window")
    for t,i,x,y in ((508,0,188940,201882),(509,-1,189316,202503)):
        require(calls[i]==dict(t=t,IntrinsicMasterCycles=12936,Mode=8,Substate=2,XRaw=x,YRaw=y,
                               SecondArmInFlight=True,reads=1), "Control mismatch")
    for t,r,c in zip(range(FIRST,LAST+1),rows,calls[1:-1],strict=True):
        require(r["t"]==t and r["atExit"]==expected(t,after=False)
                and r["after"]==expected(t,after=True), f"Player mismatch {t}")
        require(r["camera"]==[r["after"][2]//256-128,682], f"Camera {t}")
        require(sum(r["sections"])==r["cost"] and len(r["sections"])==4 and r["weapon"]>0
                and 0 < r["elapsed"]-r["cost"] and (r["elapsed"]-r["cost"])%40==0, f"Clock {t}")
        message = GUIDE[0 if t==509 else 1 if t<=525 else 2]
        require(c==dict(Message=message,SecondArmInFlight=t==509,reads=0,t=t), f"Dispatch guard {t}")
    # Bind the paired clock and state digests, section lengths and independent CPU controls.
    require(sha(json.dumps(data,sort_keys=True,separators=(",",":")).encode())==
            "87ecb68dec703e192dee554a1c3c22e6e99efe8881d74613e61590f8432ebb7c", "Changed receipt")


def render(data):
    check(data)
    link = "https://github.com/sharivan/XSharp/blob/"+REVISION
    source = link+"/XSharp.Gameplay.X2"
    table = []
    for r in data["rows"]:
        m,s,x,y,vx,vy,descriptor,timer,active,count,_,flags,_ = r["after"]
        table.append(f'| {r["t"]} | {m:02X}/{s:02X} | {x} | {y} | {vx} | {vy} | {timer:02X} | '
                     f'{flags:02X} | {count} | {r["cost"]:,} | {r["elapsed"]:,} | {r["weapon"]:,} |')
    return f"""# P01 · X2 USA · Neons, dash while the second arm shot is active

**Display 509 accepts a physical Dash press during the fall.** X moves
885 subpixels immediately. All three shot parts remain live on entry. The
first retires during the weapon scan on 521. Two outlast the dash. The
dispatch after timer zero still moves X, for **17 steps** in all. Steering consumes the first recovery visit on 526. Falling resumes
at dash speed on 527. The next enemy contact on 530 is outside this test.

## Where XSharp stops

The [previous report]({link}/docs/parity/x2-moth-interrupt-boundary.md#falling-while-the-second-arm-shot-is-still-active)
reaches 508. At the same boundary the
[planner]({source}/X2PlayerDispatchWorkPlanner.cs#L115-L154) in
`{REVISION[:9]}` accepts the retained shot in 508 and charges 12,936
master clocks. On 509 it sees `SecondArmInFlight`. Pressing Dash
invalidates `second` and does not satisfy `dashTap`. The generic
`shooting` guard then throws `{GUIDE[0]}` before reading terrain.
Remove just that Dash press and both the planner and the CPU give
`08/02`, raw X/Y 189316/202503 and 12,936 clocks.

The later imports help bound the repair. [The importer]({source}/X2NormalGameplayClock.cs#L126-L140)
only keeps the airborne shot under specific gates. The
[second-shot predicate]({source}/X2PlayerDispatchWorkPlanner.cs#L29-L33)
requires `Active7E == 0`. The CPU sets bit 6 of that same byte during
the physical dash. Independent imports on 510–525 lose the predicate
and hit the air dash guard. The held button alone violates that guard,
and timer zero on entry to 525 also matters. Recovery and falling
imports on 526–529 reach the generic controls guard. All 21 exceptions
precede tile reads.

For implementation, track action bit 6 and live charged parts independently.
Preserve the manual hold and cancellation checks, the last step at timer zero,
and the move from `56/00` to `08/00`. Keep weapon retirement downstream of
the player pass. An extra direction edge is unnecessary here. Leave the
existing double-tap and stored-first-shot cases as separate controls.

## ROM path

The addresses below use LoROM offsets without a copier header. The
`$00:CEA4` call at `$004EA4` enters `$08:9428` at `$041428` with DB
`06`. It saves status and direct page, sets 8-bit A/X/Y and DP `$09D8`
and restores DP and status before returning to `$00:CEA8`. Player offsets
below are hexadecimal. The read-only test starts at 508 in `08/02` with
descriptor `B045`, velocity `+376/−557`, held `C100` and armor `6B`.
The only new press on 509 is `0080`. Fire and Right stay held, Jump is
released on 510. These are selected instructions on the observed path.

| SNES | ROM | Decoded operation and effect |
|---|---|---|
| `08:BB8D` | `043B8D` | `LDA $1F36 / BNE` skips on lock. `LDA $3A / BIT #$80 / BEQ` checks the physical edge. |
| `08:BBAA` | `043BAA` | With `+2C` nonnegative, `JSL $08:D673` probes both sides of `B045` at X ±14, Y +8, −1, −18. The clear path costs 16,592. `JSR $BB49` rejects ground dispatch for mode 08. |
| `08:BB65` | `043B65` | `LDA $1FD0 / BIT #$08` checks the boots. Modes 06 and 08 reach `REP #$20 / LDA $5C / CMP #$0375 / SEP #$20 / BEQ`. Equality prevents another air dash. |
| `08:BB84` | `043B84` | `JSL $08:D60C / BCS` checks the leading face, X +7 here, Y +8 then −10. With A8 and X16, `AND #$3F / CMP #$33` returns carry set on obstruction. The clear path costs 5,530. |
| `08:BBC9` | `043BC9` | `LDA #$40 / TSB $7E / JMP $BA6B`. `$C664` writes mode 54 and clears substate. |
| `08:962F` | `04162F` | `LDX $02 / JMP ($9634,X)` uses byte offsets. Pointers `$9688` and `$968A` select `$9D04` and `$9DD2`. |
| `08:9D08` | `041D08` | `INC $03 / LDA #$FF / STA $1D / STZ $75` writes the high velocity byte only. `FDD3` becomes `FFD3`, a dormant −45 while Y is fixed. |
| `08:9D21` | `041D21` | Load `10` into `+55` and `+52`. `REP #$20 / LDA #$0375 / STA $5C / BIT $68` preserves the unsigned speed and uses V for heading. `+1A` receives signed speed. Words `+20/+31` receive `B045/9609`. `SEP #$20` restores A8. |
| `08:C2ED` | `0442ED` | `BIT $7E / BVS $C2FC` selects physical hold. Opposite direction in `+37` or losing bit 7 in `+36` cancels before motion. |
| `08:9D70` | `041D70` | `JSR $C610` calls `$00:D9E3` for X. `DEC $52 / BMI $9D6D` uses N after movement. With ground clear `$BA79` selects mode 56 on underflow. |
| `08:9D77` | `041D77` | `BIT $0F / BVC` skips a small actor. Bit 6 from 511 selects `LDA #$02 / JSR $C232` on 512, reserving `$1858` with ID `0B` and parameter 02. |
| `08:9DD8` | `041DD8` | `REP #$20 / LDA #$A153 / STA $20 / STZ $1A / STZ $1C / SEP #$20` clears both velocities. `+5C` remains 885. `+4E` starts at 8. |
| `08:9E06` | `041E06` | `DEC $4E` leaves 7. `LDA $37 / BIT #$03 / BNE $9E0A` takes the steering exit. `LDA #$04 / TSB $87 / JMP $BA25` enters fall. |

## Measured visits

Positions are raw, with 256 units per pixel. Velocity Y is positive up.
The byte columns show hexadecimal values, except for the part count
`+35 = +7D` at the end of the sample. That count is still 3 at player
exit on 521. Player clocks include the 62-clock JSL. Elapsed adds the
40-clock refresh intervals between `CEA4` and `CEA8`. The separate weapon
column counts intrinsic work from `CEA8` to `CEBD` in this projection.
Reset all six priority counts `$E8..ED` between visits. The prior
observations show the drained queues. Carrying stale actors across
visits can saturate `$EC` on 520 and 521. At [`$00:D8EF`](../native-code/x2/x2-service-00d834.md)
that suppresses insertion into `$0800` and removes 172 clocks per call.

| Display | +02/03 | X | Y | VX | VY | +52 | +87 | Parts | Player | Elapsed | Weapons |
|---:|---|---:|---:|---:|---:|---|---|---:|---:|---:|---:|
{chr(10).join(table)}

On 509 the player clock partitions at `08:947B`, `08:960B` and
`08:947E` into 5,512 + 1,584 + 28,456 + 5,858. The
[receipt](p01-neons-air-dash.json) gives offsets from `CEA4`, including
both probe spans. Its `atExit` and `after` vectors contain mode, substate,
X, Y, VX, VY, descriptor, timer, `+7E`, `+35`, `+7D`, `+87` and `+4E`.

## Controls and limits

* Two private runs agree on {data["callbacks"]:,} callbacks for the full
  recording. For the selected visits, take `$7E:2000` and `$00:CE75` as
  timing anchors. Account for the 596-clock preamble, refresh phase and
  odd short scanline. All 105 predicted stamps at `CEA4`, `08:9428`,
  `08:946D`, `08:9470` and `CEA8` match.
* Only the native projection is continuous. Start from low WRAM after
  508 and stage 01 geometry, reset queues, update pad words and execute
  `CE75..CEBD` and `CF10..CF26`, endpoints excluded. Follow integer X
  minus 128 after the weapon pass with camera Y fixed at 682. All 192
  bytes at `$09D8`, all 192 at `$10D8` and both camera words match at
  every visit. Freezing the camera retires slot zero at 517. The omitted
  enemy and small actor scans, full level timing and rendering remain
  separate work. This evidence does not extend to X1 or X3.
* The 36 synthetic calls cross both headings, one to three occupied
  parts and initial VY −557, −256, −1, 0, 1 and 511. All preserve the
  low byte. Clear right and left cost 41,410 and 41,552. Missing boots,
  speed already 885 or material `3B` at either leading point reject entry.
  The same material at X +14, Y +8 still accepts after a shorter wide
  probe. Holding without steering consumes eight recovery visits. Releasing
  Dash or reversing on visit two cancels with timer 15.
* The managed controls import each prior sample afresh, using a clear
  terrain callback. The Release .NET 9 gameplay and shared sources are
  from `{REVISION[:9]}`, with a base XSharp reference from `ce0f310a6`.
  Replay checks the gameplay assembly against its portable symbols and
  eight source documents. This isolates the clock planner. No full engine
  run or graphics comparison is implied.

## Reproduction

Run `python -B tools/parity/native_x2_neons_dash.py --verify` offline.
With the project's approved `XSHARP_TEST_ROM_X2` append `--rom` for the
synthetic controls. Run `python -B -m unittest discover -s tools/parity -p test_x2_neons_dash.py`.
For a full replay append `--private PATH --reference-dir PATH --build PATH`
with the [Moth captures](p01-moth-workers.md) parent containing `MN`,
the independent scene directory parent and the trusted managed build.
Keep all three private. Use `--write` in place of `--verify` to regenerate.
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
            require(independent(asm.load_game("X2"))==data["controls"], "Changed CPU controls")
    body = render(data)
    for ext,text in ((".md",body),(".json",json.dumps(data,sort_keys=True,indent=2)+"\n")):
        path = DEST.with_suffix(ext)
        if args.write:
            path.write_text(text,encoding="utf-8")
        else:
            require(path.read_text(encoding="utf-8")==text, "Stale "+path.name)
    print(f"X2 Neons 509–529 verified. CPU {bool(args.rom or args.private)}, full replay {bool(args.private)}.")


if __name__ == "__main__":
    main()

"""B402. X2 Stag terrain contact and the opaque bottom of the submitted body."""
import argparse
from hashlib import sha256
import json
from pathlib import Path
from struct import unpack
from types import SimpleNamespace

import annotated_routines as asm
from linux_movie_audit import require
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
from native_probe import M, X
import native_obj_order as obj
import native_object_programs as programs
import native_resource_streams as streams
import native_sprite_assemblies as sprites
from native_x2_moth_cx4 import Ready
from native_x2_moth_parts import Allocation
from test_x2_bank04_stag import BODY, ROOMS, room
import test_x2_boss_victory as defeat
from test_x2_slidame_contact import fork

DEST = asm.ROOT / "docs/parity/cloud-reviews/b402-stag-floor"
REVISION = "12d90e3ea87b48a14846a9298e24379a6834dbf2"
B = BODY
S = defeat.SHOT
SHAPES = (0xD044, 0xD04E, 0xD058, 0xD062)


def digest(data):
    return sha256(json.dumps(data, separators=(",",":"), sort_keys=True).encode()).hexdigest()


def staging(image):
    """Compare the two stage programs and rebuild only the body page in memory."""
    table = programs.catalogue("X2", image)
    require([table["stages"][stage]["selectors"][5] for stage in (4,12)]==["2A:B869","2A:BF06"],
            "Changed load selectors")
    require(streams.descriptor("X2",image,0x5D)[1:]==(0x239471,8032),"Body stream")
    sets = {}
    rows = []
    for stage in (4, 12):
        host, batches = programs.probe_set("X2", image, table, stage, 5)
        sets[stage] = host
        require(host.word(0x7F80BA)==4288 and host.byte(0x7F835D)==41, "Stag body load offset or attributes")
        rows.append([unpack("<BHHHB", raw) for _, batch in batches for raw in batch])
    require(rows[0]==rows[1] and len(rows[0])==8, "Stage 4 and 12 body upload commands")
    worker, _ = streams.probe("X2", image, 0x5D, base=4288)
    vram = bytearray(65536)
    total = 0
    for mode,dst,size,source,bank in rows[0]:
        require((mode,dst,source,bank)==(128,0x7000+total//2,4288+total,127), "Changed scatter")
        vram[2*dst:2*dst+size] = bytes(worker.byte(0x7F0000+source+i) for i in range(size))
        total += size
    require(total==8032, "Incomplete body page")
    return sets, vram


def launch(image, stage, resources):
    """One ordinary launch at the standing descriptor, relative to the room's real camera."""
    p = room(image, stage)
    for a in range(0x7F8000,0x7F8400):
        p.put(a, resources.byte(a))
    x,y = p.word(B+5), p.word(0x1E60)+80
    for a,v in ((0x09DD,x-25),(0x09E0,y+11),(B+8,y)):
        p.put(a,v,2)
    for a,v in ((0x09E9,64),(0xA0D,1),(0xA0F,64),(0x09D9,2),(0x1FD1,16),(0x1F22,2),
                (0xA03,4),(0x1E58,1),(0x1F44,2),(S,1),(S+10,0),(S+60,2)):
        p.put(a,v)
    p.put(B,0)  # Launch before admitting the receiver.
    defeat.visit(p)
    p.put(B,1)
    require((p.word(S+5),p.word(S+8))==(x,y+5),"No centered buster")
    p.d = B
    p.p |= M|X
    defeat.clear_queues(p)
    p.run(0xDA22)
    require((p.byte(B+17),p.byte(B+22),p.byte(B+24))==(41,88,0),"Body loading")
    for off,value in ((14,1),(18,6),(39,1),(40,14),(54,p.byte(B+17)&14)):
        p.put(B+off,value)
    p.put(B+32,SHAPES[0],2)
    p.a = 0
    p.run(0x08C690)
    p.run(0x04C0C6,limit=7000)
    require((p.byte(B+1),p.byte(B+39)&127)==(4,0),"Lethal receiver")
    return p


def q8(p):
    return p.word(B+8)*256+p.byte(B+7)


def signed(value,bits):
    sign = 1 << (bits-1)
    return (value ^ sign)-sign


class Watch(list):
    def __init__(self,p):
        super().__init__()
        self.p = p

    def clear(self):
        super().clear()
        self.probes = []
        self.before = None

    def append(self,pc):
        p = self.p
        if pc==0x04C2A0:
            self.before = q8(p)
        if pc==0x08D15D:
            require((p.m,p.ix,p.x)==(8,16,B),"Unexpected floor sampler")
            self.probes.append([p.word(B+5)+signed(p.byte(B+41),8),p.word(B+8)+signed(p.byte(B+42),8),p.a&255])
        super().append(pc)


def position(p,t):
    return [t,p.word(B+5)*256+p.byte(B+4),q8(p),signed(p.word(B+28),16),p.byte(B+30),p.byte(B+23)&127,
            int(bool(p.byte(B+17)&64)),int(bool(p.byte(B+43)&4)),int(0x2AC016 in p.trace),
            p.trace.before,p.trace.probes,p.byte(B+15)]


def plane(image,p,vram):
    """Follow one submitted body through the CPU list and actual CX4 code. Keep only measurements."""
    actor = obj.Submission(B,p.byte(B+18),p.word(B+5),p.word(B+8),p.byte(B+17),
                           p.byte(B+22),p.byte(B+23)&127,p.byte(B+24))
    q = Ready(image)
    q._ram = p._ram.copy()
    q.run(0xCE41,limit=1400)
    q.run(0xD25A,stop={0xD29D},limit=12000)
    camera = q.word(0x6621),q.word(0x6623)
    reserve = q.byte(0x6626)
    source = obj.address("X2",image,actor)
    expected = (actor.x,actor.y,actor.attr&63,actor.bias,actor.attr&192,source)
    actual = (q.word(0x6220),q.word(0x6222),q.byte(0x6224),q.byte(0x6225),q.byte(0x6226),
              q.word(0x6227)|q.byte(0x6229)<<16)
    require((q.pc,q.trace.count(0xD42A),q.byte(0x6620),reserve,actual)==(0xD29D,1,1,16,expected),
            "Unexpected command or submission count")
    count = len(tuple(sprites.parts("X2",image,source)))
    device = Allocation(image,None)
    device.measure(q,SimpleNamespace(parts=count,count=1),(B,))
    entries = obj.unpack(device.data[:544])[reserve:device.cursor//4]
    model = obj.project("X2",image,[actor],camera,reserve)
    require(len(entries)==count and entries==tuple(m.entry for m in model),"CX4 entry discrepancy")
    dots = set()
    for e in entries:
        require(0<=e.x<=256-e.side and 0<=e.y<=224-e.side,"Clipped component")
        for y in range(e.y,e.y+e.side):
            for x in range(e.x,e.x+e.side):
                if obj.ink(e,vram,x,y):
                    dots.add((x+camera[0]-actor.x,y+camera[1]-actor.y))
    require(all(a<=32 and b<=34 for a,b in (obj.row_budget(entries,y) for y in range(224))),
            "Body-only OBJ budget")
    xs,ys = zip(*dots)
    mask = bytes(u+128 for point in sorted(dots) for u in point)
    return [actor.pose,int(bool(actor.attr&64)),source,count,len(dots),min(xs),max(xs),min(ys),max(ys),
            ys.count(max(ys)),sha256(mask).hexdigest()]


def scenario(image,base,delta,grounded,vram):
    p = fork(base)
    p.trace = Watch(p)
    p.put(0x09DD,p.word(B+5)+delta,2)
    p.put(0x09E0,p.word(B+8)+111,2)
    rows = []
    displayed = {}
    registered = None
    for t in range(1,max(89,grounded)+4):
        defeat.body_visit(p,t,registered=registered,grounded=t>=grounded)
        if 0x2AC016 in p.trace:
            require(registered is None,"Multiple registrations")
            registered = t
        hold = 61<t<max(89,grounded)
        require((0x04C2F6 in p.trace)==hold and (0x04C2CF in p.trace)!=hold, "Submit or advance")
        rows.append(position(p,t))
        if t in (1,5,6,61,62,88,89,90,100,101):
            displayed[t] = plane(image,p,vram)
    require(registered==max(89,grounded),"Grounding gate")
    return rows, displayed


def boundaries(image):
    """Find the first accepted foot sample on both actual foreground maps."""
    group = sprites.pointer(image,0x2FA000+3*0x58)
    ptr = group+int.from_bytes(asm.read(image,group+40,2),"little")
    require((group,ptr)==(0x2FC17D,0x2FC2DD), "Hurt script")
    require([list(asm.read(image,ptr+3*i,3)) for i in range(3)]==[[6,29,51],[14,30,52],[1,158,52]],
            "Hurt timing or flags")
    require(int.from_bytes(asm.read(image,ptr+9,2),"little",signed=True)==-3,"Hurt hold")
    rows = []
    for stage in (4,12):
        p = room(image,stage)
        p.trace = Watch(p)
        p.d = B
        p.p |= M|X
        x,floor = p.word(B+5),p.word(0x1E60)+208
        p.put(B+34,x,2)
        p.put(B+28,0xFF00,2)
        for descriptor in SHAPES:
            require(list(asm.read(image,0x060005+descriptor,5))==[0,5,10,19,6],"Descriptor terrain half")
            p.put(B+32,descriptor,2)
            for gap in (29,28,25,24):
                for fraction in (0,193):
                    p.put(B+36,floor-gap-1,2)
                    p.put(B+8,floor-gap,2)
                    p.put(B+7,fraction)
                    p.run(0x08CD5E,limit=5000)
                    marks = p.trace.probes
                    require((p.d,p.m,p.ix,p.db)==(B,8,8,6),"Terrain ABI")
                    require(marks and marks[0][:2]==[x,floor-gap+28],"Center sample")
                    rows.append([stage,descriptor,gap,fraction,marks[0][1],marks[0][2],len(marks),
                                 int(bool(p.byte(B+43)&4)),p.word(B+8),p.byte(B+7)])
    return rows


SOURCES = (
    "XSharp.Bosses.X2/Controllers/FlameStagControl.cs",
    "XSharp.Bosses.X2/Controllers/FlameStagAnimation.cs",
    "XSharp.Bosses.X2/Controllers/FlameStagTerrain.cs",
    "XSharp.Bosses.X2/Controllers/X2FlatTerrain.cs",
    "XSharp.Bosses.X2/FlameStagAtlas.cs",
    "XSharp.Bosses.X2/FlameStag.cs",
    "XSharpShared/Engine/Collision/CollisionData.cs",
    "XSharp/Engine/Graphics/SpriteSheet.cs",
    "XSharp/Engine/Graphics/Animation.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharpShared/Math/Fixed/Geometry/Box.cs",
)
SHEET = "XSharp/Assets/Sprites/Enemies/Bosses/X2/Flame Stag.png"
PROGRAM = r'''#nullable disable
using System.IO.Compression;
using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X2.FlameStagControl;
''' + SYMBOL_CHECK.split("var tests =")[0] + r'''
_=hidden;
_=instance;
static string Hash(byte[] data) => Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();
using var stream = typeof(FlameStagAtlas).Assembly.GetManifestResourceStream("XSharp.Bosses.X2.Assets.FlameStag.png");
if (stream == null) throw new InvalidDataException("Missing Stag resource");
using var bytes = new MemoryStream();
stream.CopyTo(bytes);
if (Hash(bytes.ToArray()) != Console.ReadLine()) throw new InvalidDataException("Wrong embedded sheet");
bytes.Position = 8;
using var image = new MemoryStream();
byte[] head = new byte[8];
while (true)
{
    bytes.ReadExactly(head);
    int length = BinaryPrimitives.ReadInt32BigEndian(head);
    byte[] chunk = new byte[length];
    bytes.ReadExactly(chunk);
    bytes.Position += 4;
    if (head.AsSpan(4).SequenceEqual("IHDR"u8) &&
        (BinaryPrimitives.ReadInt32BigEndian(chunk) != 960 || BinaryPrimitives.ReadInt32BigEndian(chunk.AsSpan(4)) != 915
        || chunk[8] != 8 || chunk[9] != 6 || chunk[12] != 0)) throw new InvalidDataException("PNG format");
    if (head.AsSpan(4).SequenceEqual("IDAT"u8)) image.Write(chunk);
    if (head.AsSpan(4).SequenceEqual("IEND"u8)) break;
}
image.Position = 0;
using var png = new ZLibStream(image, CompressionMode.Decompress);
const int stride = 4*960;
byte[] rgba = new byte[915*stride];
for (int i=0; i<rgba.Length; i+=stride)
{
    int step = png.ReadByte() switch { 1 => 4, 2 => stride, _ => throw new InvalidDataException("PNG filter") };
    png.ReadExactly(rgba.AsSpan(i,stride));
    int first = step==4 ? i+4 : System.Math.Max(i,stride);
    for (int k=first; k<i+stride; ++k) rgba[k] = unchecked((byte)(rgba[k]+rgba[k-step]));
}
using var sheet = new BoundsSheet();
var sequence = sheet.AddFrameSquence("Body");
foreach (int pose in new[]{51,52})
foreach (int right in new[]{0,1})
{
    var cut = FlameStagAtlas.Body(pose);
    var frame = sequence.AddFrame(cut.HotspotX,cut.HotspotY,cut.X,cut.Y,cut.Width,cut.Height,1);
    var bounds = frame.BoundingBox;
    if (right==1) bounds = bounds.Mirror(Vector.NULL_VECTOR);
    var dots = new SortedSet<(int x,int y)>();
    for (int x=0; x<cut.Width; x++)
    for (int y=0; y<cut.Height; y++)
    {
        int k = (x+cut.X + 960*(y+cut.Y))*4;
        if (((rgba[k]<<16)|(rgba[k+1]<<8)|rgba[k+2]) == 0x5C8BB1) continue;
        int dx = right==1 ? cut.Width-1-x : x;
        dots.Add((bounds.Left.Floor()+dx,bounds.Top.Floor()+y));
    }
    byte[] mask = dots.SelectMany(d=>new[]{checked((byte)(128+d.x)),checked((byte)(128+d.y))}).ToArray();
    Console.WriteLine(JsonSerializer.Serialize(new object[]{pose,right,cut.Width,cut.Height,cut.HotspotX,cut.HotspotY,
        dots.Count,dots.Min(d=>d.x),dots.Max(d=>d.x),dots.Min(d=>d.y),dots.Max(d=>d.y),Hash(mask)}));
}
while (Console.ReadLine() is string line)
{
    int[] a = line.Split(' ').Select(int.Parse).ToArray();
    int stage=a[0], x=a[1], top=a[2], delta=a[3], grounded=a[4], stop=a[5];
    var body = new Body((byte)stage);
    void Set(string name,object value) => typeof(Body).GetProperty(name).SetValue(body,value);
    Set(nameof(body.Mode),Body.Behavior.Decide);
    Set(nameof(body.X256),x*256);
    Set(nameof(body.Y256),(top+80)*256);
    Set(nameof(body.Health),(byte)1);
    var input = new Body.Input(x+delta,top+191,top);
    var probes = new List<int[]>();
    bool floor = false;
    int? before = null;
    CollisionData At(int px,int py)
    {
        int value = py >= top+208 ? 59 : 0;
        probes.Add([px,py,value]);
        return (CollisionData)value;
    }
    Body.Contact Terrain(Body.Probe probe)
    {
        before = probe.Y256;
        var result = FlameStagTerrain.Resolve(probe,At);
        floor = result.Floor;
        return result;
    }
    body.Advance(input with { AcceptedHit=new Body.Hit(0,0,delta<=0) },Terrain);
    if (body.Mode!=Body.Behavior.Defeat) throw new InvalidDataException("Hit not accepted");
    for(int t=1; t<=stop; ++t)
    {
        before = null;
        floor = false;
        probes.Clear();
        var result = body.Advance(input with { PlayerGrounded=t>=grounded },Terrain);
        var pose = FlameStagAnimation.Pose(body.Animation,body.AnimationAge);
        Console.WriteLine(JsonSerializer.Serialize(new object[]{t,body.X256,body.Y256,body.Upward,body.Gravity,
            pose,body.FacingRight?1:0,floor?1:0,result.Signals.HasFlag(Body.Signal.RequestExplosion)?1:0,before,probes,
            FlameStagAnimation.Flags((int)body.Animation,body.AnimationAge)}));
    }
}
sealed class BoundsSheet : SpriteSheet
{
    public override Frame AddFrame(Box box, Box hitbox) =>
        CreateFrame(0,box-box.Origin,hitbox,null,true);
}
'''


def managed(build,cases):
    lines = [*documents(build,SOURCES,revision=REVISION),sha256(source_bytes(SHEET,revision=REVISION)).hexdigest()]
    for stage,delta,grounded in cases:
        left,top = ROOMS[stage][3:5]
        lines.append(f"{stage} {left+128} {top} {delta} {grounded} {max(89,grounded)+3}")
    result = run_control(build,PROGRAM,lines,x2_bosses=True)
    return [json.loads(line) for line in result]


CASES = [(s,d,g) for s in (4,12) for d in (-1,0,1) for g in (0,101)]
KEYS = (1,5,6,19,20,61,62,88,89,90,99,100,101)


def study(image,build):
    control = boundaries(image)
    result = managed(build,CASES)
    projections = {(v[0],v[1]):v for v in result[:4]}
    expected = iter(result[4:])
    sets,vram = staging(image)
    base = {stage:launch(image,stage,resources) for stage,resources in sets.items()}
    cases = []
    examples = []
    drawings = {}
    for stage,delta,grounded in CASES:
        rows,displayed = scenario(image,base[stage],delta,grounded,vram)
        for v in rows:
            other = next(expected)
            require(other==v,f"Stag state {stage}, {delta}, {grounded}, {v[0]}")
        for t,v in displayed.items():
            key = (v[0],v[1])
            atlas = projections[key]
            require(v[4:9]+v[-1:]==atlas[6:],"Opaque silhouette")
            require(rows[t-1][5:7]==list(key),"Submitted pose or facing")
            line = [*v,*atlas[2:6]]
            require(drawings.setdefault(key,line)==line,"Changed projection")
        cases.append([stage,delta,grounded,len(rows),len(displayed),sum(len(v[10]) for v in rows),digest(rows)])
        if (delta==-1 and grounded==0) or (delta==1 and grounded==101):
            for row in rows:
                if row[0] not in KEYS or (grounded and row[0]<89):
                    continue
                marks = row[10]
                body_y = row[2]//256
                bottom = body_y+drawings[(row[5],row[6])][8]
                examples.append([stage,delta,grounded,row[0],row[5],row[9],row[2],row[3],row[4],
                                *(marks[0][1:3] if marks else [None,None]),row[7],row[8],body_y+24,bottom,row[11]])
    require(next(expected,None) is None,"Excess managed visits")
    return dict(revision=REVISION,rom=asm.REVISIONS["X2"],drawings=[drawings[k] for k in sorted(drawings)],
                boundary=control,cases=cases,samples=examples,states=len(result)-4)


def check(data):
    require(data["rom"]==asm.REVISIONS["X2"] and data["revision"]==REVISION, "Image or source revision")
    require(data["states"]==sum(v[3] for v in data["cases"])==1176, "Stag comparison count")
    require(digest(data)=="5da29b5a180b9464dfe07d9244d3cb566f075cf629f9c065f193879837b314c3",
            "Changed X2 Stag measurements")


def render(data):
    check(data)
    poses = []
    for pose,right,source,count,dots,x0,x1,y0,y1,last,_,width,height,ox,oy in data["drawings"]:
        poses.append(f"| {pose} | {'Right' if right else 'Left'} | `{asm.label(source)}` | {count} | "
                     f"{dots:,} | {x0}…{x1} | {y0}…{y1} | {last} | {width}×{height} at {ox},{oy} |")
    samples = []
    for stage,_,grounded,t,pose,before,after,speed,_,probe,_,floor,trigger,edge,bottom,_ in data["samples"]:
        if t not in (5,6,62,88,89,90,101) or (stage==12 and t not in (88,89)):
            continue
        y = "—" if before is None else f"{before/256:g}"
        samples.append(f"| {stage} | {grounded} | {t} | {pose} | {y} | {probe or '—'} | "
                       f"{after/256:g} | {speed/256:g} | {floor} | {trigger} | {edge} | {bottom} |")
    submissions = sum(v[4] for v in data["cases"])
    probes = sum(v[5] for v in data["cases"])
    return f"""# X2 B402 · Flame Stag at floor contact

**The original leaves six rows without body pixels above the first solid
row.** In the Volcano the first admitted landing puts the origin at
Y663.5. The collision edge is 687 and the lowest opaque body pixel is
681. In the rematch those values are 1447.5, 1471 and 1465. Body pose 52
ends at origin +18 while the terrain box reaches origin +24. Both
measurements use the integer part of the origin.

XSharp `{REVISION}` matches these results in the isolated
body, terrain and atlas controls. A six-row separation in this pose alone
does not justify moving the body or changing the hotspot. If a local
recording shows more space, compare the first floor bit, submitted pose,
draw origin and foreground separately. The tests measure the body OBJ
plane and the material map. They leave the visible background edge,
explosion coverage, display latency and final renderer output open.

## Controlled defeat

Use the [two Stag rooms](../../../tools/parity/test_x2_bank04_stag.py)
and [defeat harness](../../../tools/parity/test_x2_boss_victory.py)
on X2 USA `{data['rom']}`. The tests place a vulnerable
one-HP body 80 pixels below the camera top at the real event X (3456 or
1408). Visit 0 launches the ordinary buster at the center of the standing
hurtbox and enters the lethal receiver. After the hit put X one pixel
left of, level with or one pixel right of the boss's horizontal coordinate.
Supply the player floor flag either throughout or from visit 101. Hold
the camera fixed at (3328,480) or (1280,1264) and advance the body slot.
No recorded player input or uninterrupted boss fight is claimed.

- t1 selects script `$14`, clears the provisional launch speeds and enters
  the common freeze. The script pointer at `$2F:C1A5` is relative to
  `$2F:C17D` and resolves to `$2F:C2DD` (file `$17C2DD`). The first
  animation tick is on t1. Pose 51 lasts through t5. At t6 the opaque
  bottom rises eight pixels **while the origin stays fixed**. At t20
  the flags change from `$1E` to `$9E` and the last step repeats.
- t61 releases the freeze. From t62 the speed loses 64 units of 1/256
  pixel per visit. The body passes through `$08:CD5E` before the
  terminal speed clamp. At t88 the center and both sides miss. At t89
  the center sees `$3B` and corrects Y by +2, keeping the fraction.
  The contact byte reports floor in both player cases.
- With X grounded, t89 admits the explosion request. Otherwise the
  body remains on the same integer Y while the speed and fraction
  continue changing. The request then waits until t101. On the blocked
  visits `$04:C2F6` submits the held image without advancing the
  animation or the shared effect.

The next table gives Y before correction, center probe Y, resulting
origin Y, signed upward speed after the visit, floor bit, effect
registration, terrain edge and last body row. `X floor` gives the
first supplied player floor visit, with 0 meaning throughout.
All coordinates are world pixels.

| Stage | X floor | Visit | Pose | Before | Probe | Origin | Up | Floor | Register | Edge | Opaque |
|---|---|---|---|---:|---:|---:|---:|---:|---:|---:|---:|
{chr(10).join(samples)}

## What sets the two heights

[Body defeat](../native-code/x2/x2-shared-04c250.md) starts at
`$04:C250` (file `$024250`) with DB=6, D=`$0D18` and M/X=8/8.
The common terrain entry `$08:CD5E` is at file `$044D5E`.
The [floor sampler](../native-code/x2/x2-terrain-slopes.md) uses
descriptor +6 and +8. The standing, airborne, dash and carry descriptors
at `$06:D044/D04E/D058/D062` (first file offset `$035044`)
share the terrain half. Its center is (0,5), radii (10,19), inset 6.
The nominal bottom offset is 5+19. Here the four-pixel lookahead
moves the probe to origin +28. It does not move the resting edge.
All {len(data['boundary'])} boundary controls distinguish a miss at floor−29 from
a hit at floor−28 and confirm the retained fraction (0 or 193).

```asm
04:C29C  JSL $00D98D    ; integrate Q8 motion with gravity $40
04:C2A0  JSL $08CD5E    ; D becomes zero, X holds the body base
08:CE01  ADC $0008,Y    ; byte A, word indexes, add radius to offset
08:CE04  STA $2A,X      ; nominal foot offset 24
08:CE12  JSR $D14E      ; add lookahead, then fetch raw material
08:D15D  STA $2E,X      ; retain the unmasked material
04:C2B1  LDA $0A03      ; after the speed clamp, byte A and indexes
04:C2B4  ORA $0A04
04:C2B7  AND #$04
04:C2B9  BEQ $C2F6      ; player airborne, submit only
04:C2BB  LDA $2B
04:C2BD  AND #$04
04:C2BF  BEQ $C2F6      ; body airborne, submit only
```

The two load sets at `$2A:B869` and `$2A:BF06` both select resource
`$5D` from `$23:9471` (file `$119471`). Execute its native worker,
follow eight transfers totaling 8,032 bytes into the private OBJ page
and read group `$58` through `$0D:9C98`. The pose-51 and pose-52
assembly records start at file `$081A2C` and `$081A85`. Run the CPU
queue at `$00:D25A` to the packed list and execute the CX4 OAM command
on the instruction probe. Each check reserves 16 slots and submits just
this body. Check every packed entry, clipping and line budgets before
counting the union of nonzero four-bit color indices. The last row of
pose 52 contains **one** opaque pixel. The measurement includes that pixel.

| Pose | Facing | Assembly | Parts | Opaque pixels | Relative X | Relative Y | Last row pixels | Cut and hotspot |
|---|---|---|---:|---:|---|---|---:|---|
{chr(10).join(poses)}

## XSharp comparison

The {len(data['cases'])} cases compare {data['states']:,} body visits, {probes:,} individual terrain
lookups and {submissions} CPU/CX4 display submissions. The compiled
`FlameStagControl` starts from the matching accepted hit. Its
`FlameStagTerrain.Resolve` callback uses a two-material flat floor
(0 above, `$3B` at and below the threshold). Every sampled coordinate,
order and value matches the original placed map. The comparison includes
pre-correction and final Q8 positions, speed, gravity, orientation,
ground bit, effect request, pose and animation flags.

The compiled `FlameStagAtlas` sheet matches the source image by hash.
Poses 51 and 52 are outside the temporary crop corrections. The test uses
`FrameSequence.AddFrame`, the atlas hotspots, the transparent key
`5C8BB1` and `Box.Mirror`. A texture-free sheet performs the same
origin subtraction as the two backends. All four sets of opaque coordinates
match by digest. In source, `SyncPosition` takes the Q8 actor origin,
`Entity.PixelOrigin` rounds down and `Animation.DrawOrigin` then adds
the animation offset. Check that offset and actual stage composition
before inferring a rendering discrepancy. The controlled pair covers
X2 only. It changes neither decoded-byte coverage nor full-game parity.

## Regeneration

[Evidence](b402-stag-floor.json) keeps aggregate measurements.
Case rows give stage, relative player X, player floor visit, visit count,
submission count, sampler count and trace digest. Boundary rows give stage,
descriptor, gap, starting fraction, center probe Y, material, attempts,
floor bit, final Y and final fraction. Drawing rows give pose, facing,
source, part and opacity counts, X and Y extrema, last row count, digest,
width, height and hotspot XY. Sample rows give the three case inputs,
visit, pose, pre- and post-contact Y in Q8, upward Q8 speed, gravity,
center sample Y and material, floor and registration bits, edge, opaque
bottom and flags. The coordinates absent during the freeze are null.

```sh
cd tools/parity
python -B native_x2_stag_floor.py --verify
python -B -m unittest test_x2_stag_floor
python -B native_x2_stag_floor.py --verify --rom
python -B native_x2_stag_floor.py --verify --build "$TRUSTED_BUILD"
```

Set `XSHARP_TEST_ROM_X2` for the boundary controls or full replay.
The last command needs the source revision in local history and trusted
Release assemblies with the embedded sheet and portable symbols for
{len(SOURCES)} checked source files. Use `--write --build` with the same inputs
for regeneration. The image, sheet, tile data and OAM stay out of the report.
"""


def read():
    return json.loads(DEST.with_suffix(".json").read_text(encoding="utf-8"))


def main():
    cli = argparse.ArgumentParser(description=__doc__)
    action = cli.add_mutually_exclusive_group(required=True)
    action.add_argument("--verify", action="store_true")
    action.add_argument("--write", action="store_true")
    cli.add_argument("--rom", action="store_true", help="Repeat the 64 CPU controls")
    cli.add_argument("--build", type=Path, help="Trusted managed build with symbols for the full route")
    args = cli.parse_args()
    if args.write and not args.build:
        cli.error("Use --build to regenerate the full route")
    if args.build:
        data = study(asm.load_game("X2"), args.build.resolve(strict=True))
    else:
        data = read()
        if args.rom:
            require(boundaries(asm.load_game("X2")) == data["boundary"], "Changed CPU controls")
    body = render(data)
    for ext,text in ((".md",body),(".json",json.dumps(data,sort_keys=True,indent=2)+"\n")):
        path = DEST.with_suffix(ext)
        if args.write:
            path.write_text(text,encoding="utf-8")
        else:
            require(path.read_text(encoding="utf-8")==text, "Stale "+path.name)
    print(f"X2 B402 verified. CPU {bool(args.rom or args.build)}, full replay {bool(args.build)}.")


if __name__ == "__main__":
    main()

"""B205. Bound X2 Wire Sponge and CF-0 pass work using a fixed stage-02 viewport."""
from pathlib import Path
import argparse
from hashlib import sha256
import json
from base64 import b64encode
from struct import pack

import annotated_routines as asm
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
from native_resource_streams import probe
from native_object_programs import word
from native_x2_sponge_pipe import PACKAGE, SHA, packaged
from linux_movie_audit import require

DEST = asm.ROOT/"docs/parity/cloud-reviews/b205-storm-cost"
BUILD = "ce0f310a6cdcdf87e155493f6df2f85840e8997f"
REVISION = "8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b"
SOURCES = ("XSharp.Tests/X2GreenhousePlatformTests.cs", "XSharp.Tests/X2StormColorTests.cs",
           "XSharp/Engine/World/ForegroundLayout.cs", "XSharp/Engine/Entities/Logical/BackgroundFollow.cs",
           "XSharp/Engine/Entities/IX2WeatherSource.cs", "XSharp.Enemies.X2/X2StormTransfer.cs",
           "XSharp.Gameplay.X2/WeatherSelectionController.cs", "XSharp.Gameplay.X2/X2WeatherSelection.cs",
           "XSharp.Gameplay.X2/X2WeatherTransition.cs", "XSharp.Gameplay.X2/X2WeatherCommands.cs",
           "XSharpShared/Graphics/Snes/SnesWindowColorFrame.cs",
           "XSharp/Engine/X2FlashColor.cs", "XSharp/Engine/X2StormColor.cs", "XSharp/Engine/BaseEngine.cs",
           "XSharp/Engine/SnesColorComposition.cs", "XSharp/Engine/CentipedeAlarmColor.cs",
           "XSharp/Engine/MorphMothBeamColor.cs", "XSharp/Engine/PowerPlantLighting.cs",
           "XSharp/Engine/World/BackgroundLayout.cs", "XSharp.Enemies.X2/Enemies/Functional/GreenhousePlatform.cs",
           "XSharp.Bosses.X2/Mechaniloid.cs", "XSharp.Bosses.X2/Controllers/MechaniloidHead.cs")
CONTROL = r"""#nullable disable
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.IO;
using XSharp.Gameplay.X2;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Enemies.X2;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var engine = new Moq.Mock<BaseEngine>().Object;
typeof(BaseEngine).GetProperty("Engine").SetValue(null, engine);
typeof(BaseEngine).GetProperty("Entities").SetValue(engine, new EntityFactory());
typeof(BaseEngine).GetProperty("RNG").SetValue(engine, new RNG(1));
typeof(BaseEngine).GetProperty("World").SetValue(engine, new World(5, 25, 6, 13));
void Set(string name, object value) => typeof(BaseEngine).GetField(name,instance).SetValue(engine,value);
Set("precachedPalettesByName", new Dictionary<string, int>());
Set("precachedPalettes", new List<Palette> { null });
Set("spriteSheetsByName", new Dictionary<string, int>());
Set("spriteSheets", new List<SpriteSheet>());
Set("spawnedEntities", new EntitySet<Entity>());
Set("removedEntities", new EntitySet<Entity>());
Set("aliveEntities", new EntitySet<Entity>());
Set("sprites", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
Set("huds", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<XSharp.Engine.Entities.HUD.HUD>()).ToArray());
Set("partition", new Partition<Entity>(new Box(0, 0, 3328, 1536), 6, 13));
var actions = new Dictionary<string, PrecacheAction>();
foreach (var kind in new[]{typeof(Camera),typeof(Player),typeof(X2ActorDispatcher),typeof(GreenhousePlatform),typeof(BackgroundFollow)})
    actions[kind.AssemblyQualifiedName] = new(kind) { Called=true };
Set("precacheActions", actions);
Camera camera = engine.Entities.Create<Camera>(new { Width=(FixedSingle)256, Height=(FixedSingle)224 });
Set("camera", engine.Entities.GetReferenceTo(camera));
engine.UseOriginalObjectSlots = true;
camera.NoConstraints = true;
camera.SetOrigin(128,128,false);
Player player = engine.Entities.Create<Player>(new {Origin=new Vector(2432,866),CheckTouchingEntities=false});
player.Alive = true;
player.Health = 32;
Set("player", engine.Entities.GetReferenceTo(player));
typeof(Sprite).GetField("spriteCollider",instance).SetValue(player,
    new XSharp.Engine.Collision.SpriteCollider(player, player.Hitbox) { CheckCollisionWithSolidSprites=true });
var follow = engine.Entities.Create<BackgroundFollow>(new {TargetName="greenhouse_background"}).Target;
follow.Spawn();
var parent = (GreenhousePlatform)GreenhousePlatform.Create(engine,0,(2400,896));
parent.Spawn();
engine.CompleteGameplaySpawns();
follow.Change(default, BackgroundFollowMode.Hold);
var platforms = engine.Entities.OfType<GreenhousePlatform>().ToArray();
var start = platforms.Select(p=>p.Origin).ToArray();
engine.Camera.LeftTop = (2304,783);
typeof(BaseEngine).GetProperty("FrameCounter").SetValue(engine,1L);
void Reset()
{
    player.Origin = (2432,866);
    for(int i=0;i<platforms.Length;i++) platforms[i].Origin = start[i];
}
void Step()
{
    foreach(var p in platforms) {p.PreThink(); p.DoFrame();}
    follow.PreThink(); follow.DoFrame();
}
Reset();
Step();
Console.WriteLine(JsonSerializer.Serialize(new { left=engine.Camera.LeftTop.X.Floor(),top=engine.Camera.LeftTop.Y.Floor(),
 bx=follow.BackgroundCameraPosition.X.Floor(),by=follow.BackgroundCameraPosition.Y.Floor(),
 x=player.Origin.X.Floor(),y=player.Origin.Y.Floor(),visible=platforms.Count(p=>p.Visible),
 slots=platforms.Select(p=>p.SlotAddress),heights=platforms.Select(p=>p.Origin.Y.Floor()),r=follow.RepeatingSceneRow }));
engine.ForegroundTilemap = new Moq.Mock<XSharp.Graphics.ITexture>().Object;
engine.BackgroundTilemap = new Moq.Mock<XSharp.Graphics.ITexture>().Object;
engine.BackgroundPalette = new Moq.Mock<Palette>().Object;
engine.ForegroundPalette = new Moq.Mock<Palette>().Object;
actions[typeof(Checkpoint).AssemblyQualifiedName] = new(typeof(Checkpoint)) { Called=true };
Set("currentCheckpoint",engine.Entities.Create<Checkpoint>());
var foreground = engine.World.ForegroundLayout;
var background = engine.World.BackgroundLayout;
var counter = new CountScene();
for(int y=0;y<5;y++)
    for(int x=0;x<25;x++)
        foreground.SetScene(new Vector(x*256,y*256),counter);
for(int x=0;x<13;x++)
    background.SetScene(new Vector(x*256,1280),counter);
void LowerBackground() => BackgroundLayout.RenderGrid(background,0,follow);
void LowerTerrain() => ForegroundLayout.RenderGrid(foreground,0);
void UpperBackground() => BackgroundLayout.RenderGrid(background,1,follow);
void UpperTerrain() => ForegroundLayout.RenderGrid(foreground,1);
int Calls(Action draw)
{
    counter.Count=0;
    draw();
    return counter.Count;
}
Console.WriteLine(JsonSerializer.Serialize(new {bg0=Calls(LowerBackground),fg0=Calls(LowerTerrain),
    bg1=Calls(UpperBackground),fg1=Calls(UpperTerrain)}));

var measuring = Console.ReadLine()=="measure";
var samples = new Dictionary<string,long[]>();
void Time(string label, int n, Action action, Action restore=null)
{
    if (!measuring) return;
    var ticks = new long[15];
    var alloc = new long[15];
    for(int k=-3; k<ticks.Length; k++)
    {
        long total = 0, bytes = 0;
        for(int j=0; j<n; j++)
        {
            restore?.Invoke();
            long before = GC.GetAllocatedBytesForCurrentThread();
            long begin = Cpu.Now();
            action();
            total += Cpu.Now()-begin;
            bytes += GC.GetAllocatedBytesForCurrentThread()-before;
        }
        if(k>=0) { ticks[k]=total; alloc[k]=bytes; }
    }
    Array.Sort(ticks);
    Array.Sort(alloc);
    samples.Add(label, [ticks[7]/n,alloc[7]/n]);
}
void Grids(string mode)
{
    if (camera.LeftTop != new Vector(2304,783) || player.Origin != new Vector(2432,865) ||
        (Calls(LowerBackground),Calls(LowerTerrain),Calls(UpperBackground),Calls(UpperTerrain)) != (6,6,6,6))
        throw new InvalidDataException("Dry/wet geometry changed");
    Time(mode+"Background",128,()=>{LowerBackground();UpperBackground();});
    Time(mode+"Terrain",128,()=>{LowerTerrain();UpperTerrain();});
}
Time("clock",128,()=>{});
Time("platforms",64,Step,Reset);
Reset();
Step();
int[] Input() => System.Runtime.InteropServices.MemoryMarshal.Cast<byte,int>(Convert.FromBase64String(Console.ReadLine())).ToArray();
var lower = Input();
var upper = Input();
using var stageFile = File.OpenRead(Console.ReadLine());
var package = LevelPackage.Read(stageFile);
Set("customLevel",new JsonLevelLoader(package));
typeof(BaseEngine).GetProperty("CurrentStage").SetValue(engine,package.Stage);
typeof(BaseEngine).GetProperty("CurrentLevelPackage").SetValue(engine,package);
foreach(var kind in new[]{typeof(SnesObjectPoolController),typeof(X2WeatherHelper),typeof(X2StormTransfer),typeof(WeatherSelectionController)})
    actions[kind.AssemblyQualifiedName] = new(kind) { Called=true };
var rain = new X2StormRain(Convert.FromBase64String(Console.ReadLine()));
Set("stormRain",rain);
var owner = engine.Entities.Create<WeatherSelectionController>().Target;
owner.Spawn();
engine.CompleteGameplaySpawns();
owner.AlignLogicClock(0);
var colors = (SnesWindowColorFrame)typeof(BaseEngine).GetField("snesColor",instance).GetValue(engine);
var configure = typeof(BaseEngine).GetMethod("ConfigureX2Flash",instance).CreateDelegate<Func<X2FlashWindow,bool>>(engine);
void Passes(string mode)
{
    if(colors.FixedWhiteAddition(SnesColorLayer.Bg1).HasValue)
        throw new InvalidDataException("Unexpected fixed white shortcut");
    foreach(int scale in new[]{1,2,4})
    {
        int width=256*scale, height=224*scale;
        var copy = new int[width*height];
        void Add(string name,int[] logical,SnesColorLayer layer)
        {
            var source = new int[copy.Length];
            for(int y=0;y<height;y++)
                for(int x=0;x<width;x++)
                    source[y*width+x]=logical[y/scale*256+x/scale];
            void Restore() => source.CopyTo(copy,0);
            void Apply() => colors.Apply(copy,width,height,layer,viewWidth:256,viewHeight:224);
            Restore();
            Apply();
            var native = new int[logical.Length];
            for(int y=0;y<height;y++)
                for(int x=0;x<width;x++)
                {
                    int address = y/scale*256+x/scale;
                    if(y%scale==0 && x%scale==0) native[address]=copy[y*width+x];
                    if(native[address]!=copy[y*width+x]) throw new InvalidDataException("Scale disagreement");
                }
            string hash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
                System.Runtime.InteropServices.MemoryMarshal.AsBytes(native.AsSpan())));
            Console.WriteLine(JsonSerializer.Serialize(new {mode,name,scale,hash}));
            Time(mode+name+scale,3,Apply,Restore);
        }
        Add("Maps",lower,SnesColorLayer.Bg1);
        Add("Upper",upper,SnesColorLayer.Bg1);
        if((colors.MathEnable&0x20)!=0)
            Add("Backdrop",Enumerable.Repeat(unchecked((int)0xFF000000),256*224).ToArray(),SnesColorLayer.Backdrop);
    }
}
for (int t=0;t<=188;t++)
{
    typeof(BaseEngine).GetProperty("FrameCounter").SetValue(engine,1L+t);
    camera.LeftTop=t<119?(0,768):(2304,783);
    player.Origin=t<119?(1431,870):(2432,865);
    if(t==2) owner.RequestClimate(10);
    foreach(var actor in engine.Entities.OfType<X2StormTransfer>().ToArray())
        if(actor.Alive && !actor.MarkedToRemove) { actor.PreThink(); actor.DoFrame(); }
    owner.PreThink();
    owner.DoFrame();
    engine.CompleteGameplaySpawns();
    if(t>=105)
    {
        Console.WriteLine(JsonSerializer.Serialize(new {t,active=engine.ConfigureX2WorldColor(),owner.Candidate,
            owner.Region,frame=((IX2StormDisplay)owner).StormFrame}));
    }
    if(t==136)
    {
        var display = ((IX2StormDisplay)owner).StormFrame.Value;
        Time("rainBuild",128,()=>rain.Build(display));
        Time("wetSelect",128,()=>engine.ConfigureX2WorldColor());
        Grids("wet");
        Passes("rain");
        configure(new X2FlashWindow(64,192,18));
        Passes("flash");
    }
    if(t==187)
    {
        Time("drySelect",128,()=>engine.ConfigureX2WorldColor());
        Grids("dry");
    }
}
Console.WriteLine(JsonSerializer.Serialize(samples));

// CLOCK_THREAD_CPUTIME_ID excludes time waiting for the host scheduler.
static class Cpu
{
    [System.Runtime.InteropServices.DllImport("libc")]
    static extern int clock_gettime(int id,out Stamp value);
    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    struct Stamp {public long seconds, nanoseconds;}
    public static long Now()
    {
        if (!OperatingSystem.IsLinux() || IntPtr.Size!=8 || clock_gettime(3,out var t)!=0)
            throw new PlatformNotSupportedException("Use 64-bit Linux for the thread CPU measurement");
        return 1000000000*t.seconds+t.nanoseconds;
    }
}
sealed class CountScene() : Scene(0)
{
    public int Count;
    protected override void RefreshLayersImpl(int a,int b,int c,int d) { }
    protected override void TesselateImpl() { }
    protected internal override void RenderLayer(int layer, XSharp.Graphics.ITexture tiles,
        Palette palette, FadingControl fade, Box box) => Count++;
}
"""


def decode(image):
    def page(selector, size):
        pointer = 0x060000 | word(image, 0x06F831+selector)
        index = asm.read(image, pointer, 1)[0]
        require(word(image, pointer+1) == size, "Wrong weather page length")
        cpu, _ = probe("X2", image, index)
        return bytes(cpu.byte(0x7F0000+i) for i in range(size))

    tilemap = page(0x68, 4096)[2048:]
    require(tilemap == pack("<1024H", *(0x2C30+(i&3)+((i>>3)&12) for i in range(1024))),
            "BG3 repeat changed")
    bank = page(0x6E, 1024)[768:] + asm.read(image, 0x2BCAA0, 640)
    require(sha256(bank).hexdigest() == "b9f4bca7d1bd0085e77ad41774d3b93b59d9bd7bb98b8328c082e6ce33034a17",
            "Unexpected private storm bank")
    return bank


def viewport():
    # Map the prepared stage package to a controlled sample of opaque and
    # transparent cells. Stage palettes here use AABBGGRR source words.
    with packaged() as z:
        read = lambda k: json.loads(z.read(k+".json"))
        scenes = {s["id"]: s["blocks"] for s in read("scenes/scenes")}
        blocks = {b["id"]: b["maps"] for b in read("blocks/blocks")}
        layouts = {v["name"]: v["scenes"] for v in read("layouts/layouts")}

        def layer(prefix, left, top):
            layout = layouts[prefix+"Layout"]
            maps = {m["id"]: m["cells"] for m in read("tilemaps/"+prefix+"Tilemap")["maps"]}
            tiles = {t["id"]: t["data"] for t in read("tilesets/"+prefix+"Tileset")["tiles"]}
            def color(value):
                c = int(value[1:], 16)
                return (c & 0xFF00FF00) | (c & 0xFF)<<16 | (c>>16 & 0xFF)
            colors = list(map(color,read("palettes/"+prefix+"Palette")["colors"]))
            planes = [[0]*(256*224) for _ in range(2)]
            for j in range(224):
                y = j+top
                for i in range(256):
                    x = left+i
                    scene = layout[y//256][x//256]
                    block = scenes[scene][y//32%8][x//32%8]
                    descriptor = blocks[block][y//16%2][x//16%2]
                    cell = maps[descriptor][y//8%2][x//8%2]
                    u = x%8 ^ (7 if cell["mirrored"] else 0)
                    v = y%8 ^ (7 if cell["flipped"] else 0)
                    shade = tiles[cell["tile"]][v][u]
                    if shade:
                        planes[int(cell["upLayer"])][j*256+i] = colors[cell["palette"]*16+shade]
            return planes

        lower, upper = layer("Foreground", 2304, 784)
        back, front = layer("Background", 0, 1281)
        combined = [a or b or c for a,b,c in zip(front, lower, back)]
        return combined, upper, [sum(map(bool,p)) for p in (back,lower,front,upper,combined)]


def packed(row):
    return pack("<57344I",*row)


def compare(build, measure=False):
    build = Path(build).resolve(strict=True)
    for path in SOURCES+("XSharpDX9/Engine/DX9Engine.cs",):
        require(source_bytes(path,revision=BUILD) == source_bytes(path,revision=REVISION), "Recheck "+path)
    image = asm.load_game("X2")
    source_checks()
    bank = decode(image)
    lower, upper, counts = viewport()
    inputs = [*documents(build,SOURCES,revision=BUILD), "measure" if measure else "check",
              b64encode(packed(lower)).decode(), b64encode(packed(upper)).decode(), str(PACKAGE),
              b64encode(bank).decode()]
    entries = run_control(build,CONTROL,inputs,x2_enemies=True,moq=True,x2_gameplay=True)
    pose, grid, *frames, timing = map(json.loads,entries)
    weather = [r for r in frames if "t" in r]
    passes = [r for r in frames if "mode" in r]
    control = dict(pose=pose,grid=grid,weather=weather,counts=counts,passes=passes)
    return check_control(control, timing, bank, (lower,upper), native(image))


def oracle(bank, lower, upper):
    # Independently sample the four by four repeat. Only the selected
    # 256-byte slice of the 896-byte bank may be used at the peak.
    results = {}
    opaque = 0
    colors = ((0, 0, 0), (14, 12, 15), (12, 10, 13), (11, 9, 12))
    for mode, layers in (("rain", (lower, upper)), ("flash", (lower, upper, [0xFF000000]*57344))):
        for source, name in zip(layers, ("Maps","Upper","Backdrop")):
            pixels = []
            for pos, p in enumerate(source):
                x,y = pos%256,pos//256
                if mode == "rain":
                    u,v = (159+x)&31,(145+1+y)&31
                    tile = 4*(v//8) + u//8
                    k = 640+16*tile+2*(v&7)
                    index = ((bank[k] >> (7-u%8))&1) + 2*((bank[k+1] >> (7-u%8))&1)
                    if name == "Maps":
                        opaque += bool(index)
                    rgb = colors[index]
                else:
                    rgb = (18,)*3 if 64<=x<=192 else None
                if p and rgb:
                    def channel(shift, delta):
                        c = min(31, (p >> (shift+3)&31)+delta)
                        return (c*8+c//4)<<shift
                    p = 0xFF000000 | sum(channel(a,b) for a,b in zip((16,8,0),rgb))
                pixels.append(p)
            results[mode+name] = sha256(packed(pixels)).hexdigest().upper()
    require(opaque == 54*56, "Different peak coverage")
    return results


def native(image):
    """Exercise the selector, ring update, rain scroll and mask reset independently of graphics."""
    from test_x2_weather_commands import SMALL, admit, advance, launch, markers, ring, small, stamp, table
    p = admit(table(image), markers(image), 1)
    advance(p,0)
    advance(p,1)
    launch(p,image,2)
    advance(p,2)
    prior = (0,4,8,10)
    after = (0,4,8,6,0)
    result = []
    for t in range(3,189):
        p.put(0x1E5D,0 if t<119 else 2304,2)
        p.put(0x1E60,768 if t<119 else 783,2)
        if t == 119:
            p.put(0x09DD,2432,2)
            p.put(0x09E0,865,2)
        trace = small(p,t)
        require(ring(p) == (prior if t<119 else after), "Weather queue changed")
        if t<105:
            continue
        active = 106<=t<=186
        require((0x07FB61 in trace) == active and (0x07FA81 in trace) == (t==106)
                and (stamp(p)[4]==8) == active and (p.byte(0xC9)==2) == active,
                "Different native pass lifetime")
        result.append([t, p.byte(SMALL+16), int(active), p.byte(0xBD) if active else 0,
                       p.byte(0xBF) if active else 0])
    return result


OUTPUTS = {
    "flashBackdrop": "E303BBDA58F077B193715D6FD29772FF905D01559EF30CAF3A3611029C1E4AFC",
    "flashMaps": "A6545C9751BD47D2EFC45D22E9C416CCA5CEF4F04A0B6710B4E3AE642CDF13C8",
    "flashUpper": "2204F379F0881A1C541737460C29977E7C0133AA5154EC3C3263D5361C7C5A09",
    "rainMaps": "CC25FD45E24ECC5615D13B4DB2A43CE00340EDFB0D0B74ACE6FD64532C2AF053",
    "rainUpper": "958E418DE7140830F0C1F205CF33CC730BE85CBA2A93078CCAE682FDC0557F89"
}
SCALES = (1,2,4)
NAMES = ("rainMaps","rainUpper","flashMaps","flashUpper","flashBackdrop")
SAMPLES = (105,106,108,119,136,156,186,187,188)


def adjusted(rows):
    return [[v["t"],v["Region"],int(v["active"]), (v["frame"] or {}).get("X",0),
             (v["frame"] or {}).get("Y",0)] for v in rows]


def check_control(control, timing, bank, pixels, native_rows):
    rows = control["weather"]
    require(adjusted(rows)==native_rows, "Native selector/action/scroll disagreement")
    for v in rows:
        t = v["t"]
        require(v["Candidate"]==(8 if t<119 else 0) and v["active"]==(106<=t<=186),
                "Unexpected weather interval")
    expected = oracle(bank,*pixels)
    observed = control["passes"]
    require(len(observed)==15 and {(p["mode"]+p["name"],p["scale"]): p["hash"] for p in observed} ==
            {(name,s):expected[name] for name in NAMES for s in SCALES}, "Color operator disagrees with oracle")
    return dict(rom=asm.REVISIONS["X2"], package=SHA, revision=REVISION, build=BUILD,
                pose=control["pose"], calls=control["grid"], counts=control["counts"],
                states=[v for v in rows if v["t"] in SAMPLES],
                nativeDigest=sha256(bytes(x for row in native_rows for x in row)).hexdigest(),
                outputs=expected, timing=timing)


def check(data):
    require((data["revision"],data["build"],data["rom"],data["package"]) ==
            (REVISION,BUILD,asm.REVISIONS["X2"],SHA), "Revision mismatch")
    require(data["pose"] == dict(left=2304,top=783,bx=0,by=1280,x=2432,y=865,visible=0,r=5,
                                slots=list(range(0xD18,0xE98,64)),heights=[895,1407,1151,895,639,383]),
            "Platform pose mismatch")
    require(data["calls"]==dict(bg0=6,fg0=6,bg1=6,fg1=6) and data["counts"]==[0,40960,4944,16384,40960],
            "Terrain control mismatch")
    rows = data["states"]
    require(tuple(v["t"] for v in rows)==SAMPLES, "Missing weather sample")
    expected = []
    for t in range(105,189):
        active = 106<=t<=186
        expected.extend((t,9 if t<119 else 12,int(active),
                         (t-105+(128 if t>=119 else 0)) if active else 0,281-t if active else 0))
        if t in SAMPLES:
            page = 0 if t<108 else 1+((t-107)//4 % 4)
            palette = min(15,(t-106)//2) if t<157 else 15-(t-157)//2
            require(rows[SAMPLES.index(t)]==dict(t=t,active=active,Candidate=8 if t<119 else 0,
                    Region=expected[-4],frame=dict(X=expected[-2],Y=expected[-1],Palette=palette,
                    Leaving=t>=156,Page=page) if active else None), "Unexpected submitted page or boundary")
    require(sha256(bytes(expected)).hexdigest()==data["nativeDigest"], "Native interval mismatch")
    require(data["outputs"]==OUTPUTS, "Different composited sample")
    timing = data["timing"]
    keys = {"clock","platforms","rainBuild","wetSelect","wetBackground","wetTerrain",
            "drySelect","dryBackground","dryTerrain"} | {f"{n}{s}" for n in NAMES for s in SCALES}
    require(set(timing)==keys and all(type(t) is int and type(a) is int and t>0 and a>=0 for t,a in timing.values()),
            "Incomplete benchmark")


def work(scale, *, flash=False, separated=False, objects=0):
    """Logical Marshal.Copy payload with all map layers enabled."""
    if scale not in SCALES or type(objects) is not int or objects<0:
        raise ValueError("Invalid scale or OBJ group count")
    reads = (4 if separated else 2) + objects
    uploads = reads + int(flash)
    return reads, uploads, (reads+uploads)*4*256*224*scale**2


def source_checks():
    checks = {
        "XSharp/Engine/SnesColorComposition.cs": (
            "SupportsSnesFixedWhite && snesColor.FixedWhiteAddition(layer)",
            "ReadSnesColorPixels(snesPass, snesPixels);", "UploadSnesPass(layer);",
            "if (!actors || !HasRearSprites())", "if (pending && !math)"),
        "XSharp/Engine/CentipedeAlarmColor.cs": (
            "UploadSnesPass(SnesColorLayer.Backdrop)", "RenderLowerWorld(",
            "FinishSnesPass(SnesColorLayer.Bg1)"),
        "XSharpDX9/Engine/DX9Engine.cs": (
            "Device.GetRenderTargetData(source, readback);", "Marshal.Copy(IntPtr.Add(locked.DataPointer",
            "override bool SupportsSnesFixedWhite => true;")
    }
    for path, tokens in checks.items():
        text = source_bytes(path,revision=REVISION).decode("utf-8")
        for token in tokens:
            start = text.find(token)
            require(start>=0, "Stage control changed in "+path)
            text = text[start+len(token):]



def render(data):
    check(data)
    timing = data["timing"]
    def ms(key):
        return timing[key][0]/1e6

    def table(scale):
        rain = [ms(f"rain{label}{scale}") for label in ("Maps","Upper")]
        flash = [ms(f"flash{label}{scale}") for label in ("Maps","Upper","Backdrop")]
        values = (rain[0],rain[1],sum(rain),sum(flash[:2]),flash[2],sum(flash))
        return f"| {scale}× | " + " | ".join(f"{n:.3f}" for n in values)+" |"

    keys = ("clock","platforms","dryBackground","wetBackground","dryTerrain","wetTerrain",
            "drySelect","wetSelect","rainBuild")
    labels = ("Empty call with the same clock", "Parent, five contacts and follow",
              "Dry BG2, both priorities", "Wet BG2, both priorities", "Dry FG, both priorities",
              "Wet FG, both priorities", "Dry ConfigureX2WorldColor", "Wet ConfigureX2WorldColor",
              "Build the secondary image alone")
    small = "\n".join(f"| {label} | {timing[k][0]/1000:.3f} | {timing[k][1]} |"
                      for label,k in zip(labels,keys))
    scales = "\n".join(table(s) for s in SCALES)
    bridge = "\n".join(f"| {s}× | {work(s)[2]:,} | {work(s,flash=True)[2]:,} | {work(s,objects=1)[2]-work(s)[2]:,} |"
                       for s in SCALES)
    url = f"https://github.com/sharivan/XSharp/blob/{REVISION}"
    allocated = max(timing[f"{n}{s}"][1] for n in NAMES for s in SCALES)
    return f"""# X2 B205 | Rain over the moving greenhouse platforms

In the fixed-camera control, the largest measured CPU cost is the two
full-size map color operations. The rain tile expansion and all six
platform actors are small by comparison. [R58]({url}/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r58-sponge-rain-and-moving-platforms-b205)
reports 24.83 ms per frame. The report gives no exact camera or stage
texture size. This experiment cannot attribute those 24.83 ms, identify
a Windows bottleneck or close B205. It also identifies one shared cost
with [CF-0 destruction, B202]({url}/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r55-cf-0-defeat-performance-b202).

## Why a clear candidate can still draw rain

X2 USA, SHA-1 `{data["rom"]}`. The [orb fixture](../native-weather/commands.md)
uses the second pedestal, item at (1456,864), and weapon source 2 on
visit 2. Run the small-pool dispatcher at `$00:D008` with owner `$1818`
on ordinary consecutive visits. On 119 place X at (2432,865) with
camera (2304,783) and keep both fixed. The managed control requests 10
directly on 2. The position change deliberately isolates the band switch.
It gives no elapsed travel time from the pedestal to the platform.

The ROM and managed owner agree on region, action-8 lifetime and both
active BG3 scroll bytes for every visit from 105 through 188. The native
ring `$7F:CD90` changes from `0,4,8,10` to `0,4,8,6,0` on 119.
The head stays on 8 until the outgoing program starts. The region selector
now proposes clear weather. Filtering by that proposal would skip real
work for 68 visits, including the peak. The submitted page below is the
managed transfer actor's result. No NMI or PPU timing is inferred.

| Visit | Region | BG3 X,Y | Page | Ramp | Display |
| ---: | ---: | --- | ---: | ---: | --- |
| 105 | 9 | — | — | — | Bridge ends |
| 106 | 9 | 1,175 | 0 | 0 | Initial image |
| 108 | 9 | 3,173 | 1 | 1 | First request |
| 119 | 12 | 142,162 | 4 | 6 | Clear candidate |
| 136 | 12 | 159,145 | 4 | 15 | Wet sample |
| 156 | 12 | 179,125 | 1 | 15 | Exit begins |
| 186 | 12 | 209,95 | 4 | 1 | Last active pass |
| 187 | 12 | — | — | — | Dry sample, `$1F53` still 3 |
| 188 | 12 | — | — | — | Bridge 6 |

## Native boundaries

Offsets are headerless. The excerpts identify the dispatch and operands
used by the control. The ROM's color hardware does the per-pixel addition.
The CPU probe executes the selection, weather state and resource workers.
It does not emulate a video device.

| Bus | Offset | Selected instructions | Consequence |
| --- | --- | --- | --- |
| `$07:FF03` | `$03FF03` | `REP #$20 / LDA $09E0 / CMP #$0400 / BPL` | A16, DB `$06`. Below the Y cutoff the region scan uses three-byte records. |
| `$07:FA81` | `$03FA81` | `LDA #$03 / STA $1F53 / LDA #$02 / STA $03 / STA $0B / STA $7FCDA2` | A8, DP is the owner. Enter rain and mark the transition busy. Later stores put `$02,$13` at `$00C9,$00CA`. |
| `$07:FB61` | `$03FB61` | `REP #$30 / LDA $1C / CLC / ADC $07 / STA $07` | A16 and I16. Step the vertical word by `$FF00` with carry cleared. The next store masks its high byte to `$00BF`. |
| `$07:FB72` | `$03FB72` | `LDA $1A / CLC / ADC $04 / STA $04 / LDA $1E5D / LSR / CLC / ADC $05` | Add one horizontal pixel and half camera X. Mask to eight bits for `$00BD`. |
| `$02:B816` | `$013816` | `LDA $0B / BNE / LDX $01 / BNE` | A8 and I8. Select the child or parent update before the anchor is consumed. |
| `$00:D228` | `$005228` | `REP #$31 / LDX $1F42 / BEQ / LDA $0012,X / ADC $1E5D / SEC / SBC $0005,X` | A16 and I16, carry cleared on entry. Publish the BG2 origin and clear the pending pointer. |
| `$07:9978` | `$039978` | `LDA #$80 / STA $00C8 / LDA #$10 / STA $00C9 / LDA #$37 / STA $00CA` | A8. CF-0 selects the second color window and includes the backdrop. |

The private worker follows `$06:F831` lists `$68` and `$6E`. All 1,024
BG3 map entries repeat a 4×4 cell block. The initial 256 bytes and the
four overlapping 256-byte slices at `$2B:CAA0` (offset `$15CAA0`,
stride 128) form 896 bytes. Page 4 has 54 opaque samples per 32×32
repeat, or 3,024 in 256×224. The independent pixel check applies the
one-scanline bias and saturates each five-bit channel. The other samples
use fixed light, zero here. See [the stage controls]({url}/docs/parity/cloud-reviews/x2-storm-rain.md)
for the pulse and interrupted transfers.

## Separating the work

The symbols belong to `{BUILD[:9]}`. The tested source files in
`SOURCES` and the DX9 readback source match [`{REVISION[:9]}`]({url}/XSharp/Engine/SnesColorComposition.cs)
byte for byte. The assemblies come from the earlier revision. The
fixture uses the production actors with a device-free engine, original
slots and muted sound. It holds the platform tick at 1 outside the motor
cue. After one step the parent is at (2432,895), the rider moves from
Y 866 to 865, and the five children are at 1407,1151,895,639,383.
All six are invisible. The held background follows (0,1280), row 5.

The dry and wet grid calls reach a counting `Scene.RenderLayer` sink six
times per priority for each grid. This measures traversal and submission
to the sink. Actual scene drawing, tessellation, X's own physics and the
device remain outside the clock. Grid placeholders are separate from the
next experiment's package-derived color buffers.

| Operation | Median thread µs | Managed bytes per call |
| --- | ---: | ---: |
{small}

Wet selection already includes building BG3. Do not add the two rows.
Each pair of grid calls covers both priorities. The 256×224 map sample
uses stage 02 default tiles and palettes, no animation or actor art.
The world offset (0,−1) maps screen row zero to foreground row 784
and resident BG2 row 1281. The lower BG2, lower terrain, upper BG2
and upper terrain contribute 0, 40,960, 4,944 and 16,384 nontransparent
source samples before overlap. Drawing upper BG2 over lower terrain
leaves 40,960 nontransparent lower samples.

The wet sample uses the real owner and `X2StormRain.Build`. The CF-0
control applies `ConfigureX2Flash` to **the same** map buffers plus an
opaque black backdrop. It assumes a center of 128 and the ninth growth
step with latched radius 64, inclusive window 64…192 and level 18.
This isolates the operator shared with B202. It does not measure a CF-0
battle, explosion count, transition duration or departure.

| Scale | Rain lower ms | Rain upper ms | Rain sum ms | CF-0 maps ms | CF-0 backdrop ms | CF-0 sum ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
{scales}

These are separate `SnesWindowColorFrame.Apply` medians and sums of
medians. The dry path has zero such map transforms. The largest median
allocation among these 15 transforms was {allocated} bytes. Each output
matches the independent scalar result at all three nearest-neighbor
scales, including repeated rows and the transparent areas. Preallocated
source restoration is outside the timer. Thread CPU uses Linux
`CLOCK_THREAD_CPUTIME_ID` with three warm-up batches and 15 measured
batches. Each batch uses three calls for a color pass, 64 for the
platform group and 128 for the remaining operations. Clock overhead
is included. Host timings vary. No test treats these values as targets.

## What to instrument on Windows

Rain selects secondary BG3 via `$2130/$2131 = $02/$13`. BG1, BG2
and OBJ palettes 4–7 use the addition. The backdrop and palettes 0–3
bypass it. CF-0 uses `$10/$37`, adding inside window two.
Both configurations miss `FixedWhiteAddition`. With all map layers
enabled and no separating rear object, `RenderLowerWorld` finishes one
combined lower pass. `RenderStageColor` adds one upper pass. Each
`FinishSnesPass` reads a full surface into managed memory and uploads
one transformed surface. CF-0 additionally uploads the backdrop without
reading it. The optional logical-size blend path is separate.

| Scale | Wet, two maps, bytes | CF-0 with backdrop, bytes | Each extra math pass, bytes |
| --- | ---: | ---: | ---: |
{bridge}

These are `Marshal.Copy` payloads only, assuming four bytes per pixel.
They exclude the device transfer to system memory and all wait time.
With rear objects and interleaved maps, the lower path can split into
three. Each contiguous group of eligible OBJ palettes 4–7 within a plane
adds a pass. An ineligible visible sprite breaks the group. Hidden
platform actors contribute zero OBJ passes. The counts for the actual
reported frame remain unknown.

Log the active weather frame, camera, target dimensions, lower split,
OBJ runs, and time for `GetRenderTargetData`, both locks, row copies,
`Apply`, final draw and present. Compare wet and dry at the same pose.
Any replacement must preserve palette exclusions, transparent secondary
fallback, five-bit saturation, row scaling and the window edges. This
control covers X2 only. X3’s uniform white shortcut requires a different
register combination.

## Reproduction

Run `python -B tools/parity/native_x2_storm_cost.py --verify` for the
[receipt](b205-storm-cost.json) and `python -B -m unittest discover -s tools/parity -p test_x2_storm_cost.py`
for the controls. With the approved `XSHARP_TEST_ROM_X2`, both commits
and the trusted Release .NET 9 build available, append `--build PATH`
to replay. Set `DOTNET_TieredCompilation=0` and append `--measure` on
Linux x64 for fresh CPU samples. Replace `--verify` by `--write` with
both arguments to record a new benchmark. Only aggregate data and
digests leave the control.
"""


def read():
    return json.loads(DEST.with_suffix(".json").read_text(encoding="utf-8"))


def main():
    cli = argparse.ArgumentParser(description=__doc__)
    action = cli.add_mutually_exclusive_group(required=True)
    action.add_argument("--verify", action="store_true")
    action.add_argument("--write", action="store_true")
    cli.add_argument("--build", type=Path, help="Replay the CPU and test build using the approved X2 source")
    cli.add_argument("--measure", action="store_true", help="Sample thread CPU on Linux x64")
    args = cli.parse_args()
    if (args.write and not args.measure) or (args.measure and not args.build):
        cli.error("Use --build with --measure for a new receipt")
    data = read() if not args.write else None
    if args.build:
        new = compare(args.build, args.measure)
        if args.write:
            data = new
        else:
            if args.measure:
                print(json.dumps(new["timing"], sort_keys=True))
            require(dict(new, timing=data["timing"]) == data, "Replay changed")
    body = render(data)
    for extension, contents in ((".md",body),(".json",json.dumps(data,indent=2,sort_keys=True)+"\n")):
        path = DEST.with_suffix(extension)
        if args.write:
            path.write_text(contents,encoding="utf-8")
        else:
            require(path.read_text(encoding="utf-8")==contents, "Stale "+path.name)
    print(f"B205 verified. Native and managed replay {bool(args.build)}, fresh timings {args.measure}.")


if __name__ == "__main__":
    main()

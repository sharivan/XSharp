"""Observe selected controller behavior in a throwaway project with no game executable."""
import json
import re

import annotated_routines as asm
from native_stream_comparison import run_managed

ADMISSION = "XSharp/Engine/Players/X3ArmorCapsulePolicy.cs"
CHIMERA = "XSharp/Engine/Entities/Objects/ChimeraRideArmor.Combat.cs"
PLAYER = "XSharp/Engine/Entities/PlayerGigaCrush.cs"
CHARGE = "XSharp/Engine/Players/SnesBusterChargeControl.cs"
ENUMS = "XSharp/Engine/Content/EnemyContentRegistry.cs"
BOSS = "XSharp.Bosses.X1/Controllers/StingChameleonControl.cs"
ROUTE = "XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerRoute.cs"
SHARED = "XSharpShared/"
X2 = SHARED+"Engine/Players/X2/"
SOURCES = [
    X2+"X2BusterControl.cs", X2+"X2StrikeChainControl.cs",
    "XSharp.Bosses.X3/Controllers/PressDisposerControl.cs",
    "XSharp.Bosses.X3/Controllers/BlastHornetControl.cs",
    "XSharp.Bosses.X3/Controllers/BlastHornetGravityControl.cs",
    "XSharp/Engine/Players/X3ArmorCapsuleHologramControl.cs", "XSharp/Engine/Players/X3CapsuleHologramData.g.cs",
    "XSharp.Enemies.X1/Enemies/Functional/HighwayCollapseMotion.cs",
    "XSharp.Enemies.X3/Enemies/Functional/X3RoomDefeat.cs",
    BOSS, ROUTE, CHARGE, "XSharp/Engine/Players/X3BusterChargeControl.cs",
    "XSharp.Bosses.X1/Controllers/X1BossCombat.cs",
    SHARED+"Engine/Parity/X2Cx4Geometry.cs", SHARED+"Serialization/SerializableAttribute.cs",
    SHARED+"Engine/Enemies/Native/NativeAim32.cs", SHARED+"Util/TupleExtensions.cs",
    SHARED+"Engine/Enemies/X1/X1JammingerData.g.cs", SHARED+"Engine/Enemies/X1/X1SnowShooterData.g.cs",
    X2+"NativeAnimation.cs", X2+"BusterAnimationData.cs", X2+"X2PlayerAnimationData.cs",
    X2+"X2GigaCrushControl.cs", X2+"X2GigaWindowControl.cs",
    *(X2+"X2"+s+"Data.g.cs" for s in ("ArmBuster", "GigaCrush", "ItemTracer", "SpinWheel", "StrikeChain", "SpeedBurner",
                                       "SpeedBurnerAura", "WaterVapor", "CrystalHunter")),
    *(str(f.relative_to(asm.ROOT)) for f in sorted((asm.ROOT/SHARED/"Math/Fixed").glob("*.cs")) if f.name != "MathUtil.cs"),
    *(str(f.relative_to(asm.ROOT)) for f in sorted((asm.ROOT/SHARED/"Math/Fixed/Geometry").glob("*.cs"))),
]

PROGRAM = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using XSharp.Gameplay.X2;
using XSharp.Engine.Players;
using XSharp.Enemies.X1;
using XSharp.Enemies.X3;
using Hornet = XSharp.Bosses.X3.BlastHornetControl;
using Boss = XSharp.Bosses.X1.StingChameleonControl;

static void Seed(object instance, string name, object value) =>
    instance.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.NonPublic |
        BindingFlags.Public)!.SetValue(instance, value);

var b = new Boss(128, 96);
Seed(b, "State", Boss.Phase.Pursuit);
Seed(b, "Health", (byte)32);
Seed(b, "Airborne", true);
Seed(b, "Hidden", true);
Seed(b, "Timer", (byte)32);
var bounds = new Boss.PlayerBox(0, -1, 6, 14);
b.Step(new(157, 128, Hurtbox: bounds), () => throw new InvalidDataException());
int wait = 0;
var bossStates = new List<string>();
while (b.State != Boss.Phase.AirTongue) {
    if (wait >= 128) throw new InvalidDataException("Tongue never started");
    if (wait == 0 || !bossStates.Last().EndsWith(" " + b.State))
        bossStates.Add($"{wait} {b.State}");
    b.Step(new(38, 186, Hurtbox: bounds), () => throw new InvalidDataException());
    wait++;
}
bossStates.Add($"{wait} {b.State}");
Console.WriteLine(JsonSerializer.Serialize(new {id = "pursuit", wait, bossStates, script = b.Script}));

Boss Hold(bool hidden, byte timer) {
    var actor = new Boss(128, 112);
    Seed(actor, "State", Boss.Phase.TongueWait);
    Seed(actor, "Health", (byte)32);
    Seed(actor, "Airborne", true);
    Seed(actor, "Hidden", hidden);
    Seed(actor, "Timer", timer);
    return actor;
}
var hide = Hold(true, 2);
var defeat = new List<bool>();
for (int i = 0; i < 3; i++) {
    var response = hide.Step(new(128, 112, WeaponDamage: 127), () => throw new InvalidDataException());
    defeat.Add(response.BeginDefeat);
}
var visible = Hold(false, 20);
var contacts = new List<int>();
var recovery = new List<int>();
for (int i = 0; i < 8; i++) {
    var response = visible.Step(new(128, 112, WeaponDamage: (byte)(i == 0 ? 1 : 0)),
                                () => throw new InvalidDataException());
    recovery.Add(visible.HitTimer);
    if (response.BodyContact) contacts.Add(visible.HitTimer);
}
Console.WriteLine(JsonSerializer.Serialize(new {id = "reveal", defeatVisit = defeat.IndexOf(true)+1,
    contacts, recovery}));

static SeaCanthllerRoute Prepare() {
    var route = new SeaCanthllerRoute();
    route.Reset((384, 1216));
    Seed(route, "Cursor", 13);
    Seed(route, "Origin", new Vector(400, 1200));
    Seed(route, "Velocity", Vector.NULL_VECTOR);
    route.Advance(0, 0, () => throw new InvalidDataException(), broken: true);
    for (int tick = 0; tick < 240; tick++)
        route.Advance(0, tick, () => 0, broken: true);
    return route;
}
var counts = new int[3];
for (int roll = 0; roll < 256; roll++) {
    var route = Prepare();
    int draws = 0;
    var result = route.Advance(0, 240, () => { draws++; return (ushort)roll; }, broken: true);
    if (draws != 12 || result.Drops == null || result.Drops.Count is not (0 or 4))
        throw new InvalidDataException("Check drop route and RNG schedule");
    int index = result.Drops.Count == 0 ? 0 : result.Drops[0].Large ? 1 : 2;
    counts[index]++;
}
var one = Prepare();
var queue = new Queue<ushort>([0, 0, 219, 63, 31, 220, 2, 16, 243, 32, 0, 244]);
var drops = one.Advance(0, 240, queue.Dequeue, broken: true).Drops!;
var origin = one.Origin.RoundToFloor();
var offsets = drops.Select(d => new[] {(d.Origin.X-origin.X).Floor(), (d.Origin.Y-origin.Y).Floor(),
                                        d.Large ? 1 : 0}).ToArray();
Console.WriteLine(JsonSerializer.Serialize(new {id = "drops", counts, offsets, unconsumed = queue.Count,
    misses = counts[0], requests = offsets.Length}));

int Gate(int initialLeft, int followingLeft) {
    var c = new X2GigaCrushControl();
    c.Begin((160, 112), true);
    for (int n = 0; c.Phase != 14; n++) {
        if (n >= 512) throw new InvalidDataException("Unable to reach phase 14");
        c.Step(initialLeft);
    }
    c.Restore(c.Snapshot with {X = 160 << 8});
    if (c.Origin.X.Floor() != 160) throw new InvalidDataException("Unexpected controller motion");
    c.Step(initialLeft);
    int ticks = 0;
    while (c.Phase == 16 && ticks < 100) {
        c.Step(followingLeft);
        ticks++;
    }
    if (c.Phase != 18) throw new InvalidDataException("Wrong expansion boundary");
    return ticks;
}
int Setup(bool extended) {
    var w = new X2GigaWindowControl();
    w.Initialize(new byte[13], 0, 0, new byte[65536], new byte[20], new byte[14]);
    w.Step(26, (160, 112), 0, 0, 0, 0, 0, extended);
    if (w.Registers[4] != w.Registers[5]) throw new InvalidDataException("Window pair mismatch");
    return w.Registers[4];
}
Console.WriteLine(JsonSerializer.Serialize(new {id = "giga", centered = Gate(32,32), full = Gate(0,0),
    moved = Gate(32,113), extended = Setup(true), compact = Setup(false)}));

var weapon = new X2BusterChargeControl();
weapon.Restore(new(200, 0, 1, 1, 4, 0, 2));
var blink = new List<int[]>();
for (int n = 0; n < 5; n++) {
    weapon.Step(false, false, false, true, arms:true);
    blink.Add([weapon.Snapshot.PaletteIndex, weapon.Snapshot.PaletteTimer,
               weapon.HighlightPalette ? 1 : 0]);
}
Console.WriteLine(JsonSerializer.Serialize(new {id = "charge", blink}));

var v = new Warning();
v.BeginOverheat();
int calls = 0;
var reloads = new List<int>();
while (v.warningInterval > 0 && calls < 1000) {
    int old = v.warningInterval;
    calls++;
    v.UpdateWarning();
    if (v.warningInterval != old) reloads.Add(calls);
}
Console.WriteLine(JsonSerializer.Serialize(new {id = "chimera", calls, reloads}));

var hornet = new Hornet((8100,2150));
Seed(hornet, "State", Hornet.Phase.TrackerDelay);
Seed(hornet, "Timer", 1);
Seed(hornet, "Health", 17);
Seed(hornet, "Animation", 4);
var bees = new List<int>();
var zeroWait = new List<int>();
int firstEnd = -1;
var available = 0;
for(int tick = 0; tick <= 200; ++tick) {
    if (tick == 1) available = 8;
    var action = hornet.Advance(new((0,0), (0,0), LogicCounter: System.Math.Min(199, tick),
        FreeShots: available, TrackerFinished: tick == 200));
    available -= action.Shots.Count;
    if (action.Shots.Kind == Hornet.ShotKind.Bee && action.Shots.Count == 1) bees.Add(tick);
    if (hornet.State == Hornet.Phase.Dispatch && hornet.BeesRemaining == 0 && tick >= 174) zeroWait.Add(tick);
    if (firstEnd < 0 && hornet.State == Hornet.Phase.EndSignal) firstEnd = tick;
}
Console.WriteLine(JsonSerializer.Serialize(new {id = "hornet", bees, zeroWait, firstEnd}));

var stages = new[] {1,2,3,4,5,6,7,8,10};
var mirrored = stages.Where(stage => new X3ArmorCapsuleHologramControl(stage).MirrorSourceFacing).ToArray();
Console.WriteLine(JsonSerializer.Serialize(new {id = "hologram", stages, mirrored}));

var gates = new List<string>();
var timers = new List<int>();
var inputs = new[] { new[]{208,127,192}, new[]{207,127,192}, new[]{208,128,100}, new[]{207,128,191} };
foreach (var point in inputs) {
    var press = new XSharp.Bosses.X3.PressDisposerControl();
    for (int n = 0; n < 94; ++n) press.Advance(new(0,0));
    if (press.Fill != 32 || press.Phase != XSharp.Bosses.X3.PressPhase.Waiting || press.Timer != 2)
        throw new InvalidOperationException("Expected the press to finish filling with timer two");
    press.Advance(new(point[0],point[1]), cargoX:point[2]);
    gates.Add(press.Phase.ToString());
    timers.Add(press.Timer);
}
Console.WriteLine(JsonSerializer.Serialize(new {id = "press", inputs, gates, timers}));

var slabs = new[] { new[]{3984,386,0}, new[]{4240,386,0}, new[]{4368,354,1},
                    new[]{4432,354,2}, new[]{4816,386,2} };
var released = new List<int[]>();
var falling = new List<int[]>();
foreach (var row in slabs) {
    int x = row[0], y = row[1];
    var road = new HighwayCollapseMotion((x,y), (HighwayCollapseSection)row[2]);
    var box = new Box(x-6, y-56, 12, 28);
    if (box.Center != new Vector(x, y-42)) throw new InvalidOperationException("Expected standing center");
    for(int visit = 2; visit <= 33; ++visit) {
        road.Advance(box,true,_ => 0,(_,_) => {},(_,_) => {});
        if (visit == 2 && road.Delay != 30) throw new InvalidOperationException("No initial warning");
        if (visit >= 32) (visit == 32 ? released : falling).Add(
            [road.Mode, road.CarryPlayer ? 1 : 0, road.PlayerContact, (int)(road.Origin.Y.DoubleValue*256), road.Upward]);
    }
}
Console.WriteLine(JsonSerializer.Serialize(new {id="road", slabs, released, falling}));

int defeatTick = 1, nextBurst = 1, hideTick = -1, done = -1;
var bursts = new List<int[]>();
for(int visit = 1; visit <= 674; ++visit) {
    var change = X3RoomDefeat.Advance(ref defeatTick, ref nextBurst, out int radius);
    if (radius > 0) bursts.Add([visit,radius]);
    if (change == X3RoomDefeat.Step.Hide) hideTick = visit;
    if (change == X3RoomDefeat.Step.Done) {done = visit; break;}
}
Console.WriteLine(JsonSerializer.Serialize(new {id="room", bursts, hideTick, done}));

{
    Vector initialShotPosition = (XSharp.Math.Fixed.FixedSingle.FromSubpixels(32128),
                     XSharp.Math.Fixed.FixedSingle.FromSubpixels(24128));
    var shot = new X2BusterControl();
    shot.Initialize(1,2,true,initialShotPosition);
    var markers = new List<int[]>();
    var centers = new[] {new[]{159,94}, new[]{160,94}, new[]{161,94}, new[]{162,94},
                         new[]{125,112}, new[]{125,113}};
    var hits = new List<int>();
    for(int step=1; step<=10; ++step){
        shot.Step((100,100),0,0);
        if(step<8) continue;
        var s = shot.OriginalState;
        var stepBounds = shot.Hitbox;
        markers.Add([step,(int)(shot.Origin.X.DoubleValue*256),(int)(shot.Origin.Y.DoubleValue*256),
                     s.State,s.Substate,s.AnimationFlags,s.AnimationRemaining,
                     stepBounds.Center.X.Floor(),stepBounds.Center.Y.Floor(),stepBounds.Width.Floor()/2,stepBounds.Height.Floor()/2]);
        if(step==9) foreach(var point in centers){
            var target = new Box((point[0],point[1]), (-9,-9), (9,9));
            hits.Add(X2BusterControl.Intersects(shot.Origin + stepBounds, target)?1:0);
        }
    }
    Console.WriteLine(JsonSerializer.Serialize(new {id="semi-box", markers, centers, hits}));
    var launch = new List<int[]>();
    foreach(int edge in new[]{157,158}) {
        shot = new X2BusterControl();
        shot.Initialize(3,2,true,initialShotPosition);
        for(int step=1;step<=7;++step) {
            shot.Step((100,100),step>=6?edge:0,0);
            if(step<5) continue;
            var s = shot.OriginalState;
            launch.Add([edge,step,shot.Alive?1:0,(int)(shot.Origin.X.DoubleValue*256),
                        (int)(shot.Origin.Y.DoubleValue*256),shot.Alive?s.Routine:0,shot.Alive?s.State:0,
                        shot.Alive?s.Substate:0,shot.CanDamage?1:0]);
        }
    }
    Console.WriteLine(JsonSerializer.Serialize(new {id="charged-bounds", launch}));
}


{
    var chainLaunch = new List<int[]>();
    var chainCollision = new List<int[]>();
    foreach (var chargedShot in new[]{false,true})
    foreach (int delta in new[]{14,15,17,18}) {
        var chain = new X2StrikeChainControl();
        var scene = new EmptyChainWorld();
        chain.Begin((125,94),true,chargedShot);
        int age = chargedShot ? 12 : 3;
        int energy = 1024;
        for(int step=1;step<=age;++step) chain.Step(scene);
        int[] snap(int t) {
            var stateNow = chain.Snapshot;
            return [chargedShot?1:0,delta,t,stateNow.Routine,stateNow.Phase,stateNow.SavedPhase,
                    stateNow.Timer,chain.Origin.X.Floor(),chain.Origin.Y.Floor(),energy];
        }
        chainLaunch.Add(snap(age));
        // Supply the observed receiver outcome independently of the C# five-pixel box.
        bool reflected = delta <= (chargedShot?17:14);
        if(reflected) chain.Hit(true);
        chainCollision.Add([chargedShot?1:0,delta,reflected?1:0,chain.Snapshot.Routine]);
        chain.Step(scene);
        energy -= chain.EnergyDebit;
        chainLaunch.Add(snap(age+1));
    }
    Console.WriteLine(JsonSerializer.Serialize(new {id="chain-reflect", chainLaunch, chainCollision}));
}

class EmptyChainWorld : IX2StrikeChainWorld {
    public X2StrikeChainPlayer Player {get;} = new(new(100,100),100,new(25,-6),true,true);
    public X2StrikeChainContact Probe(Vector origin, Vector velocity) =>
        new(origin,0,0,origin.X.Floor(),origin.Y.Floor());
    public bool TryGrab(Vector origin) => false;
    public void Carry(Vector origin) => throw new InvalidOperationException();
    public void Release() {}
    public void PullPlayer(Vector position) => throw new InvalidOperationException();
    public void StopPlayerFall() => throw new InvalidOperationException();
}

class Warning {
    public int warningInterval, warningTicks;
    public void BeginOverheat() {
        /* begin */
    }
    public void UpdateWarning() {
        /* warning */
    }
}
namespace XSharp.Engine.Players {
    /* admission */
}
namespace XSharp.Engine.Content {
    /* enums */
}
"""


def prefix(source, method, marker):
    """Keep only the original guard and counter operations before engine side effects."""
    header = "private void "+method+"()"
    if source.count(header) != 1:
        raise ValueError(f"Revisit signature of {method}")
    body = source.split(header)[1].split("{", 1)[1].split("}", 1)[0]
    if body.count(marker) != 1:
        raise ValueError(f"Revisit {method} boundary")
    return body.split(marker)[0]


def compare():
    source = (asm.ROOT/CHIMERA).read_text(encoding="utf-8")
    begin = prefix(source, "BeginOverheat", "foreach (var entity")
    warning = prefix(source, "UpdateWarning", "Rider?.DismountVehicle(")
    code = PROGRAM.replace("/* begin */", begin).replace("/* warning */", warning)
    policy = (asm.ROOT/ADMISSION).read_text(encoding="utf-8")
    admission, = re.findall(r"public enum ArmorCapsuleAdmission\s*\{[^{}]+\}", policy)
    refusal, = re.findall(r"public static byte NativeRefusalReason\(ArmorCapsuleAdmission admission\).*?\n    \}", policy, re.S)
    wrapper = "public static class X3ArmorCapsulePolicy { "+refusal+" }"
    code = code.replace("/* admission */", admission+"\n"+wrapper)
    types = (asm.ROOT/ENUMS).read_text(encoding="utf-8")
    definitions = []
    for name in ("PlayerWeaponKind", "OriginalGame"):
        definition, = re.findall(r"public enum "+name+r" : byte\s*\{[^{}]+\}", types)
        definitions.append(definition)
    data = run_managed({}, SOURCES, code.replace("/* enums */", "\n".join(definitions)))
    result = {row["id"]: {k: v for k, v in row.items() if k != "id"} for row in data}
    if len(result) != len(data):
        raise ValueError("Duplicate controller measurement")
    return result


if __name__ == "__main__":
    print(json.dumps(compare(), indent=2))

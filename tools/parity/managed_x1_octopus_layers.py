"""B344. Measure first scatter activation and exercise the actual X1 render-list insertion."""
from itertools import permutations
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
from managed_x1_armadillo_rebound import BUILD, REVISION

SOURCES = (
    "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Bosses.X1/Octopus.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/IO/SpriteLayers.cs",
    "XSharp/Engine/PlayerProfiles.cs",
    "XSharp/Engine/Players/PlayerProfile.cs",
    "XSharp/Engine/RNG.cs",
    "XSharp/Engine/SnesColorComposition.cs",
    "XSharp/Engine/X1SmallEffectSlots.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/EntityFactory.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.X1.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Sprite.X1ObjectOrder.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/ChillPenguin.cs",
    "XSharp/Engine/Entities/Effects/ExplosionEffect.cs",
    "XSharp/Engine/Entities/Effects/Smoke.cs",
    "XSharp/Engine/Entities/Effects/SpriteEffect.cs",
    "XSharp/Engine/Entities/Effects/X1BossSmoke.cs",
    "XSharp/Engine/Entities/Effects/X1ExpandingSmoke.cs",
    "XSharp/Engine/Entities/Effects/X1SmallExplosionEffect.cs",
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
    "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
    "XSharpShared/Engine/SnesRandom.cs",
)

ORDERS = tuple(permutations(("X", "B", "S0", "E1")))
MODES = ("N", "Q", "L", "C")

PROGRAM = r"""
#nullable disable
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Enemies.Bosses.ChillPenguin;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var suite = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true);
var insert = typeof(BaseEngine).GetMethod("InsertIntoSpriteLayer", hidden);
var take = typeof(BaseEngine).GetMethod("RemoveFromRenderLayer", hidden).MakeGenericMethod(typeof(Sprite));
var complete = typeof(BaseEngine).GetMethod("CompleteEntitySpawn", instance);
var scatter = typeof(Boss).GetMethod("AdvanceX1Explosions", instance);
while (Console.ReadLine() is string input)
{
    var stage = ushort.Parse(input);
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    FieldInfo Field(string name) => typeof(BaseEngine).GetField(name, instance);
    void Assign(string name, object value) => Field(name).SetValue(engine, value);
    T Read<T>(string name) => (T)Field(name).GetValue(engine);
    typeof(BaseEngine).GetProperty("RNG").SetValue(engine, new RNG(1));
    var actions = Read<Dictionary<string, PrecacheAction>>("precacheActions");
    foreach (var type in new[] { typeof(Octopus), typeof(ChillPenguin), typeof(Boss), typeof(BossHealthHUD),
        typeof(Player), typeof(X1BossSmoke), typeof(X1ExpandingSmoke), typeof(X1SmallExplosionEffect),
        typeof(SnesObjectPoolController), typeof(ExplosionEffect) })
        actions[type.AssemblyQualifiedName] = new PrecacheAction(type) { Called = true };
    void Sheet(string name, string sequence)
    {
        var sheets = Read<List<SpriteSheet>>("spriteSheets");
        var sheet = (SpriteSheet)Activator.CreateInstance(suite.GetNestedType("Sheet", BindingFlags.NonPublic));
        Read<Dictionary<string, int>>("spriteSheetsByName")[name] = sheets.Count;
        sheets.Add(sheet);
        var frames = sheet.AddFrameSquence(sequence);
        for (int n = 0; n < 32; n++) frames.AddFrame(new Box(0, 0, 24, 24), Box.EMPTY_BOX, 1, true);
    }
    Sheet("Explosion", "Explosion");
    Sheet("TombotDust", "Expand");
    Assign("aliveEntities", Activator.CreateInstance(Field("aliveEntities").FieldType));
    List<Sprite>[] Empty() => Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray();
    var layers = Empty();
    Assign("sprites", layers);
    engine.PlayerProfile = PlayerProfile.X1Strict;
    engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
    engine.Camera.NoConstraints = true;
    engine.Camera.SetOrigin((128, 112), false);
    Player player = engine.Entities.Create<Player>(new { Origin = new Vector(160, 144), CheckTouchingEntities = false });
    player.CapturePhysics(engine.PlayerProfile.Physics);
    player.Layer = SpriteLayers.PlayerDefault(OriginalGame.X1, stage);
    player.Alive = true;
    player.Health = 32;
    Assign("player", engine.Entities.GetReferenceTo(player));
    var boss = engine.Entities.Create<Octopus>().Target;
    boss.Origin = new Vector(160, 144);
    boss.Alive = boss.Visible = true;
    boss.CameraEventSlotAddress = 0x0E68;
    insert.Invoke(null, [layers[player.Layer], player]);
    insert.Invoke(null, [layers[boss.Layer], boss]);
    void Pair(int u)
    {
        typeof(Boss).GetProperty("ExplodingFrameCounter", instance).SetValue(boss, u - 61);
        typeof(BaseEngine).GetProperty("FrameCounter", instance).SetValue(engine, (long)(416 + u));
        scatter.Invoke(boss, null);
        foreach (var s in engine.Entities.OfType<Sprite>().Where(s => s is IX1SmallPoolEffect && !s.Alive).ToArray())
        {
            s.CreateResources();
            engine.spawnedEntities.Remove(s);
            complete.Invoke(engine, [s]);
        }
    }
    Pair(64);
    var smoke = engine.Entities.OfType<X1BossSmoke>().Single();
    var burst = engine.Entities.OfType<X1SmallExplosionEffect>().Single();
    string Tag(Sprite s) => s switch
    {
        Player => "X", Boss => "B", X1BossSmoke a => "S" + a.NativeSlot,
        X1SmallExplosionEffect b => "E" + b.NativeSlot, _ => throw new InvalidDataException()
    };
    string Order(List<Sprite>[] lists)
    {
        foreach (var list in lists)
            for (int i = 0; i < list.Count; i++)
                if (list[i].Priority != i || list[i].ObjectPlane != list[i].Layer)
                    throw new InvalidDataException("Layer or priority");
        return string.Join(" ", lists.SelectMany(list => list).Select(Tag));
    }
    if (engine.CurrentGame != OriginalGame.X1 || !smoke.Visible || !burst.Visible)
        throw new InvalidDataException("First active effects");
    Console.WriteLine($"{stage} F {player.Layer} {boss.Layer} {smoke.Layer} {burst.Layer} " +
        $"{(int?)boss.ReleasedQueue ?? -1} {smoke.ReleasedQueue} {burst.ReleasedQueue} {Order(layers)}");

    int initialLayer = player.Layer;
    player.Layer = 1 - initialLayer;
    Pair(68);
    var secondSmoke = engine.Entities.OfType<X1BossSmoke>().Single(s => s.NativeSlot == 2);
    var secondBurst = engine.Entities.OfType<X1SmallExplosionEffect>().Single(s => s.NativeSlot == 3);
    Console.WriteLine($"{stage} G {player.Layer} {smoke.Layer} {burst.Layer} {secondSmoke.Layer} {secondBurst.Layer}");

    string[][] ReadSet(int count) => Enumerable.Range(0, count).Select(_ => Console.ReadLine().Split(' ')).ToArray();
    var timeline = ReadSet(396);
    var orders = ReadSet(24);
    foreach (string mode in new[] { "N", "Q", "L", "C" })
    {
        bool classified = mode == "Q" || mode == "C";
        bool matchPlane = mode == "L" || mode == "C";
        // Keep all controls outside the scene. The engine under test supplies the insertion routine.
        Sprite New(string tag)
        {
            if (tag == "X") return new Player { Layer = initialLayer };
            if (tag == "B")
            {
                Boss b = classified ? new ChillPenguin() : new Octopus();
                b.CameraEventSlotAddress = boss.CameraEventSlotAddress;
                b.Layer = boss.Layer;
                if (((int?)b.ReleasedQueue ?? -1) != (classified ? 4 : -1))
                    throw new InvalidDataException("Unexpected body queue");
                return b;
            }
            int slot = int.Parse(tag[1..]);
            return tag[0] == 'S'
                ? new X1BossSmoke { NativeSlot = slot, Layer = matchPlane ? initialLayer : smoke.Layer }
                : new X1SmallExplosionEffect { NativeSlot = slot, Layer = burst.Layer };
        }
        var current = Empty();
        var members = new Dictionary<string, Sprite>();
        string Transition(string[] tags)
        {
            foreach (var name in members.Keys.Except(tags).ToArray())
            {
                var old = members[name];
                take.Invoke(null, [current[old.Layer], old]);
                members.Remove(name);
            }
            foreach (var name in tags)
            {
                if (members.ContainsKey(name)) continue;
                var actor = New(name);
                members.Add(name, actor);
                insert.Invoke(null, [current[actor.Layer], actor]);
            }
            return Order(current);
        }
        for (int u = 0; u < timeline.Length; u++)
            Console.WriteLine($"{stage} {mode} T {u} {Transition(timeline[u])}");
        for (int i = 0; i < orders.Length; i++)
        {
            members.Clear();
            current = Empty();
            Console.WriteLine($"{stage} {mode} P {i} {Transition(orders[i])}");
        }
    }
}
"""


def reference(path, revision):
    data = source_bytes(path, revision=revision)
    if path.endswith("/Player.cs"):
        logic = data.index(b"    public byte X1LogicCounter")
        capture = data.index(b"    internal void CapturePhysics(")
        return (data[logic:data.index(b"    internal void AlignX1LogicClock", logic)],
                data[capture:data.index(b"    public Player()", capture)])
    if path.endswith("/Boss.cs"):
        data = data.replace(b"    public virtual bool PausesX3PaletteCycles => false;\n", b"")
    return data


def commands(build, timelines):
    for path in SOURCES:
        if reference(path, BUILD) != reference(path, REVISION):
            raise ValueError("Review changes in " + path)
    directory = Path(build).expanduser().resolve(strict=True)
    records = list(documents(directory, SOURCES, revision=BUILD))
    for stage, visits in timelines.items():
        records.append(str(stage))
        for visit in visits:
            occupants = ["X"] + (["B"] if visit.body else [])
            occupants.extend(f"S{slot}" for slot in visit.smoke)
            occupants.extend(f"E{slot}" for slot in visit.bursts)
            records.append(" ".join(occupants))
        records.extend(" ".join(order) for order in ORDERS)
    return run_control(directory, PROGRAM, records, x1_bosses=True, x1_enemies=True, moq=True)

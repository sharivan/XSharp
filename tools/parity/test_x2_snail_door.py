"""B72. Contact, crossing and center clamp at the first stage 06 vertical door."""
from copy import deepcopy
from functools import lru_cache
from hashlib import sha256
from itertools import product
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from native_probe import C
import native_x2_snail_passage as passage
from native_x2_snail_passage import cliff
from test_x2_snail_impact import PACKAGE_SHA, body, unshaken
from test_x2_snail_managed import BIN, PACKAGE

# One ready visit precedes each window. Age zero is the native contact.
FIRST = {0: 103, 313: 407, 296: 411}
LENGTH = 253
MODES = tuple(product((1, 0), range(4)))  # slots, horizontal extension (1), center clamp (2)


@lru_cache(maxsize=1)
def right():
    cpu = cliff.position(cliff.settled(cliff.asm.load_game("X2")))
    rows = cliff.approach(cpu, count=102)
    # Fork before the decisive visit. The original continues without overrides.
    fork = deepcopy(cpu)
    cliff.drain(fork)
    fork.put(0xA8, 0x100, 2)
    cliff.run(fork, stop={0x01DFC8})
    return rows + cliff.approach(cpu, count=LENGTH, first=103), fork


@lru_cache(maxsize=1)
def windows():
    paths = {0: right()[0], **{k: [v for v, _ in path] for k, path in passage.routes().items()}}
    return {k: (paths[k][n-2], paths[k][n-1:n-1+LENGTH]) for k, n in FIRST.items()}


def phase(r):
    return {(1, 2): 0, (255, 4): 1, (255, 6): 2, (255, 8): 3, (0, 0): 0}[r.door]


def transitions(seq):
    return [(i, v) for i, v in enumerate(seq) if not i or v != seq[i-1]]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 image")
class NativeContact(unittest.TestCase):
    def test_descriptor_edges_and_fractional_extremes(self):
        p = deepcopy(right()[1])
        self.assertEqual((p.pc, p.d, p.db, p.m, p.ix), (0x01DFC8, 0x1518, 6, 8, 8))
        self.assertEqual((p.word(0x151D), p.word(0x1520)), (5112, 679))
        for slot, pointer, shape in ((0x1518, 0xE371, (0, 0, 13, 12)),
                                     (0x09D8, 0xA153, (0, 255, 6, 14))):
            self.assertEqual(p.word(slot+32), pointer)
            self.assertEqual(tuple(p.byte(0x60000+pointer+i) for i in range(4)), shape)
        for frac in (0, 255):
            p.put(0x09DC, frac)
            p.put(0x09DF, frac)
            for x, y in product(range(-21, 22), range(-28, 31)):
                p.put(0x09DD, 5112+x, 2)
                p.put(0x09E0, 679+y, 2)
                p.run(0x01DFC8, stop={0x01DFED, 0x01DFEE})
                self.assertIn(0x08D865, p.trace)
                self.assertEqual(bool(p.p&C), p.pc == 0x01DFEE)
                self.assertEqual(bool(p.p&C), abs(x) <= 19 and abs(y-1) <= 26, (frac, x, y))

    def test_guards_precede_the_rectangle(self):
        for action, flag, hit, blink, eligible in (
            (0x58, 0, 0, 0, False), (4, 16, 0, 0, False),
            (4, 0, 1, 0, False), (4, 0, 1, 1, True), (4, 0, 0, 0, True)
        ):
            p = deepcopy(right()[1])
            for address, value in zip((0x09DA, 0x0A7D, 0x0A08, 0x0A43), (action, flag, hit, blink)):
                p.put(address, value)
            p.run(0x01DFC8, stop={0x01DFED, 0x01DFEE})
            self.assertEqual(0x08D865 in p.trace, eligible)
            self.assertEqual(p.pc == 0x01DFEE, eligible)

    def test_native_clocks_from_first_contact_to_retirement(self):
        for key, (ready, rows) in windows().items():
            with self.subTest(route=key):
                self.assertEqual((ready.number, ready.door, ready.world[:2]), (FIRST[key]-1, (1, 2), (5092, 687)))
                self.assertEqual(len(rows), LENGTH)
                self.assertEqual(transitions([phase(r) for r in rows]), [(0, 1), (52, 2), (170, 3), (252, 0)])
                self.assertEqual(body(rows[0])[0], (5093 << 8) + {0: 200, 313: 256, 296: 122}[key])
                self.assertEqual(next(i for i, r in enumerate(rows) if unshaken(r) == 5120), 169)
                for age, r in enumerate(rows):
                    self.assertEqual(r.number, FIRST[key]+age)
                    self.assertEqual(body(r), (body(ready)[0] + 376 + 116*min(118, max(0, age-52)), body(ready)[1]))
                    self.assertEqual(r.world[3], 512)
                    if 53 <= age <= 169:
                        prev = rows[age-1]
                        self.assertEqual(unshaken(r), min(prev.effective[1],
                                        max(prev.effective[0], r.world[0]-128)), r.number)


def inputs():
    if sha256(PACKAGE.read_bytes()).hexdigest() != PACKAGE_SHA:
        raise ValueError("Expected the original stage 06 package at 999a448e")
    yield str(Path(BIN).resolve())
    yield str(PACKAGE.resolve())
    for route, (before, _) in windows().items():
        x, y = body(before)
        for slots, mode in MODES:
            grid = route == 0 and slots and mode < 2
            yield f"{slots} {x} {y} {mode} {int(grid)}"


# Existing device-free player and enemy fixtures with the original stage's
# terrain, door markers, stage slots and production panel durations.
PROGRAM = r"""
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Sound;
using System.Text.Json.Nodes;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

string directory = Console.ReadLine()!;
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
};
var tests = Assembly.LoadFile(Path.Combine(directory, "XSharp.Tests.dll"));
var type = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true)!;
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
string package = Console.ReadLine()!;
while (Console.ReadLine() is string header)
{
    var config = Array.ConvertAll(header.Split(' '), int.Parse);
    var host = tests.GetType("XSharp.Tests.CameraConstraintObserverTests", true)!;
    using var observer = (IDisposable)Activator.CreateInstance(host)!;
    var engine = (BaseEngine)host.GetField("engine", instance)!.GetValue(observer)!;
    var suite = RuntimeHelpers.GetUninitializedObject(type);
    type.GetField("engine", instance)!.SetValue(suite, engine);
    object? Call(string name, params object?[] args) => type.GetMethod(name, instance)!.Invoke(suite, args);
    typeof(BaseEngine).GetProperty("RNG")!.SetValue(engine, new RNG(1));
    typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(6, 22));
    Call("Set", "spawnedEntities", new EntitySet<Entity>());
    Call("Set", "removedEntities", new EntitySet<Entity>());
    Call("Set", "precachedPalettesByName", new Dictionary<string, int>());
    Call("Set", "precachedPalettes", new List<Palette> { null! });
    Call("Set", "spriteSheets", new List<SpriteSheet>());
    var cam = engine.Entities.Create<Camera>(new { Width = (FixedSingle)256, Height = (FixedSingle)224 }).Target;
    Call("Set", "camera", engine.Entities.GetReferenceTo(cam));
    Call("PrepareEventSpawning");
    const BindingFlags stat = BindingFlags.Static | BindingFlags.NonPublic;
    Call("PrepareX2EncounterPlayer");
    engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
    Call("PrepareEnemyExplosion");
    T Get<T>(string name) => (T)typeof(BaseEngine).GetField(name,instance)!.GetValue(engine)!;
    foreach (string cue in new[] { "Door Opening", "Door Closing" })
    {
        var sounds = Get<List<PrecachedSound>>("precachedSounds");
        Get<Dictionary<string, int>>("precachedSoundsByName")[cue] = sounds.Count;
        sounds.Add(new(cue, "fixture"));
    }
    engine.UseOriginalObjectSlots = config[0] != 0;
    Call("Set", "freezingSpriteExceptions", new EntitySet<Sprite>());
    var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
    foreach (Type t in new[] { typeof(BossDoor), typeof(X2VerticalDoor) })
        actions[t.AssemblyQualifiedName!] = new(t) { Called=true };
    type.GetMethod("PrepareFacingSprite", instance)!.MakeGenericMethod(typeof(BossDoorSprite))
        .Invoke(suite, new object[] { "BoosDoor", "Closed", 1 });
    var sheet = Get<List<SpriteSheet>>("spriteSheets").Last();
    sheet.AddFrameSquence("Opening");
    var cells = sheet.AddFrameSquence("OpeningCells");
    for (int j=2; j<10; j++)
        cells.AddFrame(new Box(32*j, 0, 32, 48), new Box(-8,-23,32,48));
    sheet.AddFrameSquence("PlayerCrossing").AddFrame(new Box(0,0,32,48), new Box(-8,-23,32,48),1,true);
    sheet.AddFrameSquence("Closing");
    typeof(BossDoorSprite).GetMethod("PrepareStandardPanels",stat)!.Invoke(null,new object[] { sheet, OriginalGame.X2 });
    using var stream = File.OpenRead(package);
    var content = LevelPackage.Read(stream);
    Call("EncounterTerrain", content, new Box(4608,512,768,256));
    var camera = engine.Camera;
    engine.CameraConstraintsBox = new Box(4624,512,496,224);
    camera.LeftTop = (4864,512);
    var player = (Player)Call("NewX2EncounterPlayer")!;
    player.NoClip=false;
    player.CheckTouchingEntities=true;
    var loader=tests.GetType("XSharp.Tests.LevelPackageTests", true)!;
    var source=(Dictionary<string, JsonNode>)loader.GetMethod("Fixture",stat)!.Invoke(null, new object[]{false,false})!;
    source["level.json"]["game"]="X2";
    source["level.json"]["stageId"]=6;
    source["level.json"]["nativeControllers"]=true;
    var markers = new JsonArray();
    foreach (var e in content.Entries["events/native.json"].EnumerateArray())
        if (e.GetProperty("type").GetInt32() == 0 && e.GetProperty("id").GetInt32() == 7)
            markers.Add(JsonNode.Parse(e.GetRawText()));
    source["events/native.json"]=markers;
    foreach (var e in content.Entries["entities/entities.json"].EnumerateArray())
        if (e.GetProperty("ClassName").GetString()=="boss_door")
            source["entities/entities.json"].AsArray().Add(JsonNode.Parse(e.GetRawText()));
    using var archive=(Stream)loader.GetMethod("Archive",stat)!.Invoke(null, new object[]{source})!;
    foreach (var place in LevelEntityLoader.Prepare(LevelPackage.Read(archive))) place(engine);
    engine.CompleteGameplaySpawns();
    var door=engine.Entities.OfType<BossDoor>().Single(d => d.Origin.X.Floor()==5112);
    var panel=engine.Entities.OfType<BossDoorSprite>().Single(d => d.Origin.X.Floor()==5112);
    var scanner=engine.Entities.OfType<CameraEventSpawner>().SingleOrDefault();
    scanner?.OnCameraUpdated();
    engine.CompleteGameplaySpawns();
    var stages=engine.Entities.OfType<X2VerticalDoor>().ToArray();
    void Step(Entity obj)
    {
        obj.PreThink();
        obj.DoFrame();
        obj.PostThink();
    }
    foreach (var s in stages.Where(e=>e.Alive)) Step(s);
    void Act(string name,params object[] args) => player.GetType().GetMethod(name, instance)!.Invoke(player,args);
    Act("Walk", Direction.RIGHT, false);
    Act("ConfirmFloorContact");
    // Diagnostic changes apply only to the local fixture.
    if ((config[3]&1) != 0) door.Hitbox = new Box(door.Origin,(-14,-13),(14,13));
    if (config[4] == 1)
    {
        foreach (int frac in new[] {0,255})
        {
            int count=0,x0=99,y0=99,x1=-99,y1=-99;
            for (int x=-21;x<=21;x++)
            for (int y=-28;y<=30;y++)
            {
                player.Origin = new Vector(FixedSingle.FromSubpixels(((5112+x)<<8)+frac),FixedSingle.FromSubpixels(((679+y)<<8)+frac));
                if (!door.IntersectsHitboxes(player)) continue;
                count++;
                x0=System.Math.Min(x0,x);
                x1=System.Math.Max(x1,x);
                y0=System.Math.Min(y0,y);
                y1=System.Math.Max(y1,y);
            }
            Console.WriteLine($"grid {config[3]} {frac} {count} {x0} {x1} {y0} {y1}");
        }
    }
    player.Origin = new Vector(FixedSingle.FromSubpixels(config[1]),FixedSingle.FromSubpixels(config[2]));
    player.UpdatePartition(true);
    player.PushKeys(Keys.RIGHT);
    player.PushKeys(Keys.RIGHT);
    Step(door);
    if (door.State != BossDoorState.READY) throw new Exception("Early door");
    for (int age=0;age<=252;age++)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
        engine.BeginEntityUpdateFrame();
        engine.CompleteGameplaySpawns();
        panel.FinishX2PanelBeforeActors();
        Act("Tick",Keys.RIGHT,true);
        player.UpdatePartition(true);
        if (!player.CrossingBossDoor) Step(door);
        foreach (var s in stages.Where(e=>e.Alive)) Step(s);
        int before = camera.Left.Floor();
        bool open = door.State == BossDoorState.OPEN;
        Step(panel);
        int cut = 0;
        // Allow the two-pixel minimum while clipping the extra step at the current focus.
        if (open && (config[3]&2) != 0)
        {
            int limit = System.Math.Max(before + 2, player.Origin.X.Floor() - 128);
            cut = System.Math.Max(0, camera.Left.Floor() - limit);
            if (cut != 0) camera.SetOrigin(camera.Origin - new Vector(cut,0), false);
        }
        foreach (var removed in engine.removedEntities.ToArray())
        {
            engine.removedEntities.Remove(removed);
            Call("FinishRemoval", removed);
        }
        scanner?.OnCameraUpdated();
        Console.WriteLine($"{age} {player.Origin.X.RawValue >> 8} {player.Origin.Y.RawValue >> 8} " +
            $"{camera.Left.Floor()} {camera.Top.Floor()} {(int)door.State} {(player.CrossingBossDoor ? 1 : 0)} " +
            $"{player.Velocity.X.RawValue >> 8} {player.DoorMotion.X.RawValue >> 8} {panel.CurrentAnimation.CurrentFrame} " +
            $"{(player.Animating ? 1 : 0)} {stages.Count(e=>e.Alive)} {cut}");
    }
}
"""


def parse(lines):
    rows = iter(lines)
    grids, traces = [], {}
    for route in FIRST:
        for slots, mode in MODES:
            if route == 0 and slots and mode < 2:
                grids.extend((next(rows), next(rows)))
            values = [tuple(map(int, next(rows).split())) for _ in range(LENGTH)]
            if [v[0] for v in values if len(v) == 13] != list(range(LENGTH)):
                raise ValueError("Malformed door records")
            traces[route, slots, mode] = values
    if next(rows, None) is not None:
        raise ValueError("Unexpected extra record")
    return grids, traces


@unittest.skipUnless(BIN and os.environ.get("XSHARP_TEST_ROM_X2") and PACKAGE.is_file(),
                     "Supply the 999a448e build, stage package and private X2 image")
class DoorComparison(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.grids, cls.runs = parse(run_control(BIN, PROGRAM, inputs(), x2_gameplay=True, x2_enemies=True))

    def test_integer_edges(self):
        self.assertEqual(self.grids, [f"grid {mode} {frac} {(2*edge+1)*53} {-edge} {edge} -25 27"
                                      for mode, edge in enumerate((18, 19)) for frac in (0, 255)])

    def test_contacts_phases_and_118_integrations(self):
        for (route, slots, mode), rows in self.runs.items():
            with self.subTest(route=route, slots=slots, mode=mode):
                late = int(route != 313 and not mode & 1)
                contact = body(windows()[route][1][0])[0] + late*376
                expected = [(0, 0)] if late else []
                expected += [(late, 1), (52+late, 2), (170+late, 3)]
                if not late:
                    expected.append((252, 0))
                self.assertEqual(transitions([m[5] for m in rows]), expected)
                for m in rows:
                    age = m[0]-late
                    self.assertEqual(m[1], contact+116*min(118, max(0, age-52)) if age >= 0 else contact-376)
                    self.assertEqual(m[6], int(0 <= age < 252))
                    self.assertEqual(m[8], 116 if 52 <= age < 170 else 0)
                    self.assertEqual(m[10], int(not 0 <= age < 52))
                    self.assertEqual(m[11], slots*(int(age < 252)+int(m[0] >= 154+late)))

    def test_independent_controls_for_admission_and_center(self):
        for (route, slots, mode), rows in self.runs.items():
            with self.subTest(route=route, slots=slots, mode=mode):
                native = windows()[route][1]
                horizontal, states, scroll = [], [], {}
                for m, r in zip(rows, native, strict=True):
                    i = m[0]
                    if m[1] != body(r)[0]:
                        horizontal.append(i)
                    self.assertEqual((m[2], m[4]), (body(r)[1], r.world[3]))
                    if m[5] != phase(r):
                        states.append(i)
                    if m[3] != unshaken(r):
                        scroll[i] = m[3] - unshaken(r)
                    other = self.runs[route, 1-slots, mode][i]
                    self.assertEqual(m[:11]+m[12:], other[:11]+other[12:])
                late = route != 313 and not mode & 1
                self.assertEqual(horizontal, list(range(1, 253)) if late else [])
                self.assertEqual(states, [0, 52, 170, 252] if late else [])
                if late:
                    self.assertEqual(list(scroll), list(range(53, 170)))
                    self.assertTrue(all(-3 <= dx < 0 for dx in scroll.values()))
                elif route != 313 and not mode & 2:
                    self.assertEqual(scroll, dict.fromkeys(range(103, 169), 1))
                else:
                    self.assertFalse(scroll)
                if mode == 3:
                    self.assertEqual([(m[0], m[12]) for m in rows if m[12]],
                                     [] if route == 313 else [(103, 1)])


if __name__ == "__main__":
    unittest.main()

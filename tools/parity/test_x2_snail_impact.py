"""B72. Compare the original $51/03 block to the 999a448e actor and shake dispatch."""
from copy import deepcopy
from hashlib import sha256
from itertools import product
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_snail_passage as passage
from native_x2_snail_passage import cliff
from managed_clock_control import run_control
from test_x2_snail_managed import BIN, PACKAGE

PACKAGE_SHA = "ae46811d225055f57c4d51063ed5a8c7ac5b7e1bba6ed670c540dd1a3cce36af"
# Engine dispatch, immediate activation, immediate activation plus controller tick.
MODES = tuple(product((1, 0), (0, 1, 2)))


def samples():
    ready = cliff.settled(cliff.asm.load_game("X2"))
    windows = {}
    for start, address, count, buttons in (
        (passage.START, 0xD98, 170, lambda n: passage.buttons(n, 313)),
        (cliff.START, 0xD58, 140, lambda n: 0x100 if n >= 10 else 0),
    ):
        cpu = cliff.position(deepcopy(ready), start)
        if cpu.word(address+10) != 0x0351 or cpu.word(address+12) != 0xFC55:
            raise ValueError("Expected the last crystal placement")
        rows = []

        def collect(p, visit):
            rows.append((visit, (p.byte(address+4), p.byte(address+7))))

        cliff.approach(cpu, count, buttons, block=address, observe=collect)
        windows[start] = rows
    return windows


def body(r):
    return tuple((n << 8)+f for n, f in zip(r.world, r.fractions))


def unshaken(r):
    return r.world[2] - 3*int(0xE12B in r.events)


def inputs(windows):
    if sha256(PACKAGE.read_bytes()).hexdigest() != PACKAGE_SHA:
        raise ValueError("Expected stage 06 from the comparison revision")
    yield str(Path(BIN).resolve())
    yield str(PACKAGE.resolve())
    for start, rows in windows.items():
        for slots, mode in MODES:
            yield " ".join(map(str, (slots, mode, len(rows), *start)))
            for r, _ in rows:
                x, y = body(r)
                yield f"{x} {y} {unshaken(r)} {r.world[3]}"
    # One subpixel separates the control from the first pixel past the gate.
    for slots, cross in product((1, 0), (0, 1)):
        yield f"{slots} 0 140 4880 642 4712 559"
        for n in range(1, 141):
            yield f"{(4880 << 8)+255+int(cross and n>10)} {642 << 8} 4712 559"


PROGRAM = r"""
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
int[] Read() => Array.ConvertAll(Console.ReadLine()!.Split(' '), int.Parse);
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
    engine.UseOriginalObjectSlots = config[0] != 0;
    Call("PrepareCrystalBlock", false);
    using var stream = File.OpenRead(package);
    var content = LevelPackage.Read(stream);
    Call("EncounterTerrain", content, new Box(4848,688,160,160));
    var row = content.Entries["events/native.json"].EnumerateArray().Single(e =>
        e.GetProperty("type").GetInt32() == 3 && e.GetProperty("id").GetInt32() == 0x51 &&
        e.GetProperty("subtype").GetInt32() == 3);
    Vector anchor = (row.GetProperty("x").GetInt32(), row.GetProperty("y").GetInt32());
    Player player = (Player)Call("Target")!;
    player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
    engine.PlayerProfile = PlayerProfile.X2;
    player.Origin = (config[3],config[4]);
    var camera = engine.Camera;
    camera.SetOrigin(config[5]+128, config[6]+128, false);
    if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 6 || anchor != new Vector(4960, 751))
        throw new Exception("Unexpected X2 placement");
    var block = (CrystalBlock)CrystalBlock.Create(engine, 3, anchor);
    block.CreateResources();
    engine.CompleteGameplaySpawns();
    engine.Entities.OfType<X2ActorDispatcher>().Single().OnCameraUpdated();
    if (!block.Spawning) throw new Exception("Crystal not admitted");
    for (int i = 1; i <= config[2]; i++)
    {
        int[] a = Read();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        engine.BeginEntityUpdateFrame();
        engine.CompleteGameplaySpawns();
        engine.HoldPlayerForCurrentUpdate();
        player.Origin = new Vector(FixedSingle.FromSubpixels(a[0]), FixedSingle.FromSubpixels(a[1]));
        foreach (var obj in engine.AliveEntities)
            if (engine.CanUpdateGameplayEntity(obj) && obj != camera) obj.PreThink();
        engine.AdvanceEntityControllers(false);
        CrystalImpact? fresh = engine.spawnedEntities.OfType<CrystalImpact>().SingleOrDefault();
        if (fresh is { InitializeInCurrentUpdate: true }) throw new Exception("Review impact admission");
        // Leave ordinary dispatch intact in mode 0. Move the new effect into the
        // live set in both controls. Mode 2 also consumes one real actor update.
        if (config[1] > 0 && fresh != null)
        {
            engine.spawnedEntities.Remove(fresh);
            Call("FinishSpawn", fresh);
            if (config[1] == 2)
            {
                fresh.PreThink();
                fresh.DoFrame();
            }
        }
        foreach (var removed in engine.removedEntities.ToArray())
        {
            engine.removedEntities.Remove(removed);
            Call("FinishRemoval", removed);
        }
        foreach (var obj in engine.AliveEntities)
            if (engine.CanUpdateGameplayEntity(obj) && obj != camera) engine.CompleteEntityPostThink(obj);
        camera.SetOrigin(a[2]+128,a[3]+128,false);
        engine.AdvanceAfterCameraControllers(false);
        var actor = engine.AliveEntities.OfType<CrystalImpact>().SingleOrDefault();
        int remaining = (actor ?? fresh) is CrystalImpact active
            ? ((SteppedShakeControl)typeof(CrystalImpact).GetField("horizontal", instance)!.GetValue(active)!).Remaining
            : 0;
        int effect = engine.EffectCameraLeftTop.X.Floor();
        int world = engine.ObserveForegroundScroll().X.Floor();
        Console.WriteLine($"{i} {(int)block.Action} {block.Origin.X.Floor()} {block.Origin.Y.Floor()} " +
            $"{(fresh != null ? 1 : 0)} {(actor != null ? 1 : 0)} {effect} {world} {camera.Left.Floor()} " +
            $"{player.Origin.X.RawValue >> 8} {player.Origin.Y.RawValue >> 8} " +
            $"{block.Origin.X.RawFracPart >> 8} {block.Origin.Y.RawFracPart >> 8} " +
            $"{(block.Alive ? 1 : 0)} {remaining} {camera.EventScroll.X.Floor()}");
    }
}
"""

def parse(lines, windows):
    it = iter(lines)

    def read(count):
        rows = [tuple(map(int, next(it, "").split())) for _ in range(count)]
        if any(len(row) != 16 or row[0] != n for n, row in enumerate(rows, 1)):
            raise ValueError("Incomplete player or impact record")
        return rows

    runs = {(start, slots, mode): read(len(rows)) for start, rows in windows.items() for slots, mode in MODES}
    gates = {case: read(140) for case in product((1, 0), (0, 1))}
    if next(it, None) is not None:
        raise ValueError("Unexpected extra observation")
    return runs, gates


@unittest.skipUnless(BIN and os.environ.get("XSHARP_TEST_ROM_X2") and PACKAGE.is_file(),
                     "Requires X2 USA, stage 06 package and 999a448e test assemblies")
class ManagedImpact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.windows = samples()
        lines = run_control(BIN, PROGRAM, inputs(cls.windows), x2_gameplay=True, x2_enemies=True)
        cls.runs, cls.gates = parse(lines, cls.windows)

    def test_actual_gate_block_and_requests(self):
        for (start, slots, mode), result in self.runs.items():
            first = 87 if start == passage.START else 49
            with self.subTest(start=start, slots=slots, mode=mode):
                self.assertEqual([a[0] for a in result if a[4]], [first, first+50])
                for (r, frac), a in zip(self.windows[start], result, strict=True):
                    self.assertEqual(a[9:11], body(r), r.number)
                    self.assertEqual(a[4], int(0x08DF87 in r.events), r.number)
                    self.assertEqual(a[13], r.block[0], r.number)
                    if a[13]:
                        self.assertEqual(a[2:4], r.block[2:], r.number)
                        self.assertEqual(a[11:13], frac, r.number)
                        action = {0: 0, 12: 1, 2: 2, 8: 6 if a[4] else 8}[r.block[1]]
                        self.assertEqual(a[1], action, r.number)

    def test_birth_phase_and_offset(self):
        for (start, slots, mode), result in self.runs.items():
            first = 87 if start == passage.START else 49
            mismatch = []
            with self.subTest(start=start, slots=slots, mode=mode):
                for (r, _), a in zip(self.windows[start], result, strict=True):
                    age = r.number - first
                    if age >= 50:
                        age -= 50
                    expected = 30 - age - int(mode == 2) if 0 <= age < 30 else 0
                    self.assertEqual(a[14], expected, r.number)
                    self.assertEqual(a[5], int(expected > 0 and (age != 0 or mode > 0)))
                    self.assertEqual((a[8], a[15]), (unshaken(r),)*2)
                    offset = 3 if a[5] and expected % 2 == 0 else 0
                    self.assertEqual((a[6], a[7]), (unshaken(r)+offset,)*2)
                    if a[7] != r.world[2]:
                        mismatch.append(r.number)
                    if mode == 2 and 0 <= age < 30:
                        self.assertEqual(a[14], r.pulse[1])
                self.assertEqual(passage.spans(mismatch),
                                 [] if mode == 2 else [[i+int(mode == 0), i+28] for i in (first, first+50)])

    def test_one_subpixel_gate_controls(self):
        for (slots, cross), rows in self.gates.items():
            with self.subTest(slots=slots, cross=cross):
                self.assertEqual([a[0] for a in rows if a[4]], [59, 109] if cross else [])
                for a in rows:
                    self.assertEqual(a[9], (4880 << 8)+255+int(cross and a[0]>10))
                    if a[0] <= 10 or not cross:
                        self.assertEqual(a[1:9], (0, 4960, 751, 0, 0, 4712, 4712, 4712))
                    elif a[0] < 59:
                        self.assertEqual(a[1], 1)


if __name__ == "__main__":
    unittest.main()

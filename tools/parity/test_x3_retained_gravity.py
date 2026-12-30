"""P04. Check the two retained enemy $37 owners with the historical X3 actor reader."""
from collections import Counter
from hashlib import sha256
import os
from pathlib import Path
import subprocess
import sys
from types import ModuleType
import unittest
from unittest.mock import patch

import annotated_routines as asm
from managed_clock_control import run_control
from native_x3_catfish_scenes import FROST, TORNADO, load_scene, word

SLOT = 0x0D18
BUILD = os.getenv("XSHARP_TEST_X3_WALL_MANAGED")
CURRENT_BUILD = os.getenv("XSHARP_TEST_X3_GRAVITY_MANAGED")
CAPTURES = os.getenv("XSHARP_TEST_X3_CAPTURES")
READER = "c2cf539ed42e5b7e0dc93f3cb41861f3554e9119"
SOURCES = {
    "movie_identity": "303bc4b380d6a9e2410de6b728257e76213aaee62f016df2193aec4543af4f4f",
    "verified_movies": "0a998af91a2367200166383dd95249926e8778d85e2a67238972409c276fd950",
    "movie_scene_actor_fields": "73f5aceab88c13309256ad30835344b71b6490280e355554efcedce4f3fb7c31",
    "movie_scene_arm_orb_x3": "c01f3eac370728298a4689d7a766f11dd8151d43f814095f16f0735584014b75",
    "movie_scene_actors_x3": "38872f6bf04929b68e6a678c1906a2185e0a809844f049c229f762043705d925",
}


def original_reader():
    """Use exactly the five reviewed files without checking out or modifying another branch."""
    root = Path(__file__).resolve().parents[2]
    with patch.dict(sys.modules):
        for name, digest in SOURCES.items():
            path = f"tools/parity/{name}.py"
            raw = subprocess.check_output(["git", "show", f"{READER}:{path}"], cwd=root)
            if sha256(raw).hexdigest() != digest:
                raise ValueError(f"Changed projection source {path}")
            module = ModuleType(name)
            module.__file__ = str(root/path)
            sys.modules[name] = module
            exec(compile(raw, module.__file__, "exec"), module.__dict__)
        return sys.modules["movie_scene_actors_x3"]


def advance(previous, current):
    """The enemy pass sees the new restricted-dispatch flag, even at a transaction edge."""
    delta = (current[0x9CC]-previous[0x9CC]) & 255
    if delta > 1 or current[0x1F27] > 1:
        raise ValueError("Unexpected enemy pass")
    return bool(delta and not current[0x1F27])


def projection(reader, sample, fields):
    slot, x, y, vx, vy = fields
    row = sample[SLOT:SLOT+64]
    actor = dict(type=reader.GRAVITY_PLATFORM, state=dict(spawning=False, alive=True),
                 position=[x, y], velocity=[vx, vy])
    if (slot != SLOT or row[:3] != bytes((1, 2, 0)) or row[14] & 128 or
            row[10] != reader.dispatch("enemy", actor) or row[10] != 0x37):
        raise ValueError("Expected one retained, initialized idle owner outside the submission window")
    pairs = reader.measurements("enemy", actor, row)
    if set(pairs) != {"position", "velocity"}:
        raise ValueError("Changed compared fields")
    return [key for key, (a, b) in pairs.items() if a != b]


PROGRAM = r"""
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Enemies.Common.Native;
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
var host = tests.GetType("XSharp.Tests.CameraConstraintObserverTests", true)!;
var body = Convert.FromHexString(Console.ReadLine()!);
string? line;
while ((line = Console.ReadLine()) != null)
{
    var words = line.Split(' ');
    var ram = Convert.FromHexString(words[0]);
    using var observer = (IDisposable)Activator.CreateInstance(host)!;
    var engine = (BaseEngine)host.GetField("engine", instance)!.GetValue(observer)!;
    var suite = RuntimeHelpers.GetUninitializedObject(type);
    type.GetField("engine", instance)!.SetValue(suite, engine);
    void Call(string name, params object?[] args) => type.GetMethod(name, instance)!.Invoke(suite, args);
    typeof(BaseEngine).GetProperty("RNG")!.SetValue(engine, new RNG(1));
    typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(16, 16));
    Call("Set", "spawnedEntities", new EntitySet<Entity>());
    Call("Set", "removedEntities", new EntitySet<Entity>());
    Call("Set", "spriteSheets", new List<SpriteSheet>());
    Call("Set", "cameraConstraints", new List<Vector>());
    Call("Set", "partition", new Partition<Entity>(new Box(0, 0, 4096, 4096), 16, 16));
    var camera = engine.Entities.Create<Camera>(new {Width=(FixedSingle)256, Height=(FixedSingle)224}).Target;
    Call("Set", "camera", engine.Entities.GetReferenceTo(camera));
    Call("PrepareTerrainGroup", true, 0);
    type.GetMethod("PrepareFacingSprite",instance)!.MakeGenericMethod(typeof(X3GravityWellPlatform))
        .Invoke(suite,[nameof(X3GravityWellPlatform),"Original",7]);
    Call("Set", "gravityPlatformScript", body);
    typeof(BaseEngine).GetProperty("CurrentStage")!.SetValue(engine,(ushort)5);
    var deck = (X3GravityWellPlatform)engine.AddObjectEvent(0x37, 0, (1080,896));
    engine.RestoreX3Terrain(ram);
    var script = (NativeSpriteAnimation)typeof(X3GravityWellPlatform).GetField("script",instance)!.GetValue(deck)!;
    if (words[2] != "import")
    {
        const int slot = 0x0D18;
        ushort address = System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(slot + 0x14));
        int at = address - 0xA047;
        if (at < 4 || at > body.Length - 3 || ram[slot+0x13] == 0 || ram[slot+0x13] > body[at])
            throw new InvalidDataException("Invalid idle cursor");
        void Assign(string name, object value) => typeof(NativeSpriteAnimation).GetProperty(name)!.SetValue(script, value);
        Assign("ScriptAddress", address);
        Assign("Remaining", ram[slot+0x13]);
        Assign("Flags", body[at+1]);
        Assign("Frame", (byte)(body[at+2] & 127));
    }
    void Record()
    {
        Console.WriteLine($"{deck.CameraEventSlotAddress} {deck.Origin.X.RawValue} {deck.Origin.Y.RawValue} " +
            $"{deck.Velocity.X.RawValue} {deck.Velocity.Y.RawValue} {script.ScriptAddress} {script.Remaining} {script.Flags} {script.Frame}");
    }
    Record();
    foreach(var visit in words[1])
    {
        if (visit=='1') { deck.PreThink(); deck.DoFrame(); deck.PostThink(); }
        Record();
    }
}
"""


class PassGate(unittest.TestCase):
    def test_new_restriction_and_wrap(self):
        a = bytearray(8192)
        b = bytearray(a)
        a[0x9CC] = 255
        self.assertTrue(advance(a, b))
        b[0x1F27] = 1
        self.assertFalse(advance(a, b))
        a[0x1F27], b[0x1F27] = 1, 0
        self.assertTrue(advance(a, b))
        self.assertFalse(advance(b, b))
        b[0x9CC] = 1
        with self.assertRaises(ValueError):
            advance(a, b)


class GravityComparison:
    """Both outputs use the same original observations and actor reader."""
    @classmethod
    def setUpClass(cls):
        cls.reader = original_reader()
        cls.scenes = [load_scene(CAPTURES, name) for name in (FROST, TORNADO)]

    def test_fraction_sign_slot_and_owner_controls(self):
        for scene in self.scenes:
            row = bytearray(scene.sample(0))
            body = [SLOT, 1080 << 16, 896 << 16, 0, 0]
            self.assertEqual(projection(self.reader, row, body), [])
            for index, delta in ((1, 1), (2, -256), (3, 256), (4, -256)):
                changed = body.copy()
                changed[index] += delta
                self.assertEqual(projection(self.reader, row, changed), ["position" if index < 3 else "velocity"])
            row[SLOT+28] = 1
            self.assertEqual(projection(self.reader, row, body[:-1]+[-256]), [])
            with self.assertRaises(ValueError):
                projection(self.reader, row, [SLOT+64, *body[1:]])
            row[SLOT+10] = 0x36
            with self.assertRaises(ValueError):
                projection(self.reader, row, body)

    def test_real_import_and_one_initial_clock_change(self):
        directory = Path(self.build).resolve()
        raw = asm.read(asm.load_game("X3"), 0x3FA047, 0x6B)
        records, jobs = [str(directory), raw.hex()], []
        for scene in self.scenes:
            gates = "".join(str(int(advance(scene.sample(i-1), scene.sample(i)))) for i in range(1, len(scene)))
            self.assertEqual(gates.count("1"), 5445 if scene.name == FROST else 2035)
            for mode in ("import", "seed", "always"):
                if mode == "always" and "0" not in gates:
                    continue
                visits = gates if mode != "always" else "1"*len(gates)
                records.append(f"{scene.sample(0).hex()} {visits} {mode}")
                jobs.append((scene, mode))
        rows = iter(run_control(directory, PROGRAM, records))
        totals = {}
        for scene, mode in jobs:
            counts = Counter()
            for t in range(len(scene)):
                sample = scene.sample(t)
                values = list(map(int, next(rows).split()))
                self.assertEqual(projection(self.reader, sample, values[:5]), [], (scene.name, t, mode))
                pointer = word(sample, SLOT+0x14)
                at = pointer-0xA047
                self.assertTrue(4 <= at <= len(raw)-3 and 0 < sample[SLOT+19] <= raw[at])
                self.assertEqual(raw[at+2] & 127, sample[SLOT+23] & 127)
                expected = [pointer, sample[SLOT+19], raw[at+1], sample[SLOT+23] & 127]
                if t == 0 and mode == "import" and self.historical:
                    self.assertEqual(values[5:], [0xA04B, 60, 0, 0])
                diff = [a != b for a, b in zip(expected, values[5:], strict=True)]
                counts.update(dict(enumerate(diff)))
                counts[4] += any(diff)
            totals[scene.name, mode] = [counts[i] for i in range(5)]
        self.assertIsNone(next(rows, None))
        # Pointer, countdown, flags from the keyed script, masked cell, union.
        self.assertEqual(totals, {
            (FROST, "import"): [5516, 5516, 241, 5516, 5516] if self.historical else [0]*5,
            (TORNADO, "import"): [1884, 2036, 92, 1686, 2036] if self.historical else [0]*5,
            (FROST, "seed"): [0]*5, (TORNADO, "seed"): [0]*5,
            (FROST, "always"): [4998, 4344, 244, 4415, 5515],
        })


@unittest.skipUnless(CAPTURES and BUILD and os.getenv("XSHARP_TEST_ROM_X3"),
                     "Needs the historical managed build, pinned reader, private captures and X3 USA")
class RetainedGravity(GravityComparison, unittest.TestCase):
    build = BUILD
    historical = True


@unittest.skipUnless(CAPTURES and CURRENT_BUILD and os.getenv("XSHARP_TEST_ROM_X3"),
                     "Needs the current managed build, pinned reader, private captures and X3 USA")
class ImportedGravity(GravityComparison, unittest.TestCase):
    build = CURRENT_BUILD
    historical = False


if __name__ == "__main__":
    unittest.main()

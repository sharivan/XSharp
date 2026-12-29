"""P04. A stored shot, four live weapons, six logical readers and the next shoulder selection."""
from pathlib import Path
import unittest

from test_x3_arm_exit import SLOTS
from test_x3_catfish_managed_arm import BIN, ROOT, FROST, load_scene, position, stock, word


START, END = 1120, 1275
EDGES = (1121, 1126, 1127, 1128, 1205, 1206)


PROGRAM = r"""
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

string directory = Console.ReadLine()!;
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
};
var tests = Assembly.LoadFile(Path.Combine(directory, "XSharp.Tests.dll"));
var type = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true)!;
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
string? line;
while ((line = Console.ReadLine()) != null)
{
    int[] v = Array.ConvertAll(line.Split(' '), int.Parse);
    using var suite = (IDisposable)Activator.CreateInstance(type)!;
    Action<bool> reject = _ => throw new InvalidOperationException("Unexpected special shot");
    var player = (Player)type.GetMethod("ChargeSwitchPlayer", instance)!.Invoke(
        suite, new object[] { OriginalGame.X3, reject })!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    var tick = player.GetType().GetMethod("Tick", instance)!;
    player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
    T Get<T>(string key) => (T)typeof(BaseEngine).GetField(key, instance)!.GetValue(engine)!;
    // Allocate blank logical animation entries. No image or level resource is read.
    var sheets = Get<List<SpriteSheet>>("spriteSheets");
    var names = Get<Dictionary<string, int>>("spriteSheetsByName");
    var sheet = (SpriteSheet)Activator.CreateInstance(type.GetNestedType("Sheet", BindingFlags.NonPublic)!)!;
    foreach (string key in new[] { "X3/ArmCore", "X3/ArmOrb", "X3/ArmFusion" })
        sheet.AddFrameSquence(key).AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, false);
    names["X Weapons"] = sheets.Count;
    sheets.Add(sheet);
    void Call(string name) => player.GetType().GetMethod(name, instance)!.Invoke(player, null);
    Call("ClearFloorContact");
    player.Origin = new Vector(224, 320);
    player.Origin += new Vector(0, 335 - player.CollisionBox.Bottom);
    for (int x = 176; x < 288; x += 16) engine.World.ForegroundLayout.AddMap((x, 336), CollisionData.SOLID);
    Call("ConfirmFloorContact");
    if (!player.Landed) throw new InvalidOperationException("Missing support");
    type.GetMethod("Set", instance)!.Invoke(suite, new object[] { "mmx", DispatchProxy.Create<IRomLevelRuntime, Level>() });
    engine.UseOriginalObjectSlots = true;
    if (engine.CurrentGame != OriginalGame.X3) throw new InvalidOperationException("Expected X3");
    var acts = Get<Dictionary<string, PrecacheAction>>("precacheActions");
    foreach (var kind in new[] { typeof(SnesObjectPoolController), typeof(X3ArmOrbTrail) })
        acts[kind.AssemblyQualifiedName!] = new PrecacheAction(kind) { Called = true };
    var memory = new byte[8192];
    int j = 11;
    for (int slot = 0x10d8; slot <= 0x1198; slot += 64)
        foreach (int offset in new[] { 4, 7, 48 }) memory[slot + offset] = (byte)v[j++];
    engine.X3WeaponPool().Pool.ImportInitialState(memory);
    engine.AllowSimultaneousWeaponFamilies = false;
    engine.Camera.NoConstraints = true;
    bool wide = v[j++] != 0;
    engine.Camera.Width = wide ? 512 : 256;
    engine.Camera.Height = wide ? 512 : 224;
    engine.Camera.LeftTop = player.Origin.RoundToFloor() - new Vector(v[0], v[1]);
    player.Direction = Direction.RIGHT;
    player.RestoreNativeBusterCharge(new((byte)v[2], (byte)v[3], (byte)v[4], (byte)v[5],
                                           (byte)v[6], (byte)v[7], (byte)v[8], (byte)v[9]));
    int clock = v[10];
    for (int i = j; i < v.Length; i++)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)(i - j + 1120));
        engine.BeginEntityUpdateFrame();
        player.AlignX3LogicClock((byte)++clock);
        bool gate = engine.HasSwitchBlockingPlayerShot;
        tick.Invoke(player, new object[] { (Keys)v[i], false });
        var charge = player.NativeBusterChargeState;
        int image = player.TryGetNativeArmorPose(out var pose, out var ticks) ? pose.Image : -1;
        var arm = player.NativeArmFiringState;
        void Start(X3ArmOrbWeapon item)
        {
            if (!item.Spawning || item.Alive) return;
            item.CreateResources();
            item.NotifySpawn();
            item.PostSpawn();
            item.CheckTouchingEntities = false;
        }
        // The core creates its three children in the weapon pass.
        foreach (var item in engine.Entities.OfType<X3ArmOrbWeapon>().Where(w => w.Variant == 0).ToArray()) Start(item);
        foreach (var item in engine.Entities.OfType<X3ArmOrbWeapon>().Where(w => w.Variant != 0).ToArray()) Start(item);
        var items = engine.Entities.OfType<X3ArmOrbWeapon>().Where(w => !w.MarkedToRemove && w.Alive).ToArray();
        foreach (var item in items)
        {
            item.PreThink();
            item.DoFrame();
            item.PostThink();
        }
        // Each new reader consumes its first sample at PostSpawn.
        var trails = engine.Entities.OfType<X3ArmOrbTrail>().Where(w => !w.MarkedToRemove && (w.Alive || w.Spawning)).ToArray();
        foreach (var item in trails)
        {
            if (item.Spawning && !item.Alive)
            {
                item.NotifySpawn();
                item.PostSpawn();
            }
            else
            {
                item.PreThink();
                item.DoFrame();
                item.PostThink();
            }
        }
        var camera = engine.Camera.LeftTop;
        string Shot(X3ArmOrbWeapon w)
        {
            var q = w.OriginalState;
            var d = w.Origin - camera;
            return $"{q.Variant}/{q.Routine}/{q.State}/{q.Substate}/{q.DamageFlags}/{d.X.RawValue >> 8}/{d.Y.RawValue >> 8}/{w.FrameCounter}";
        }

        string id = engine.SelectedSpecialWeapon?.Id ?? "-";
        string Reader(X3ArmOrbTrail item)
        {
            // The uninitialized reader position is an absolute sentinel.
            var d = item.Origin.X.Floor() == 0x7F00 ? item.Origin : item.Origin - camera;
            return $"{item.Producer!.Variant}/{item.Subtype}/{d.X.Floor()}/{d.Y.Floor()}/{(item.Submitted ? 1 : 0)}";
        }
        int count = engine.ActivePlayerWeapons(player).Count();
        Console.WriteLine($"{i - j + 1120} {gate} {engine.HasSwitchBlockingPlayerShot} {count} {id} " +
            $"{image} {arm.Remaining} {player.Shooting} {charge.SecondStored} " +
            $"{trails.Count(w => w.Alive && !w.MarkedToRemove)} {trails.Count(w => w.Alive && !w.MarkedToRemove && w.Submitted)} " +
            $"{charge.Counter} {charge.Phase} {charge.PaletteLevel} {charge.PaletteTimer} {charge.PaletteIndex} " +
            $"{charge.FirstStored} {charge.SaberStored} {player.NativeArmGunImage ?? 255} {player.CurrentAnimationName ?? "-"} " +
            string.Join(" ", items.Where(w => w.Alive && !w.MarkedToRemove).Select(Shot)) + " | " +
            string.Join(" ", trails.Where(w => w.Alive && !w.MarkedToRemove).Select(Reader)));
    }
}
public class Level : DispatchProxy
{
    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        if (method!.Name == "get_Type") return (byte)OriginalGame.X3;
        if (method.ReturnType == typeof(void) || !method.ReturnType.IsValueType) return null;
        return Activator.CreateInstance(method.ReturnType);
    }
}
"""


def controls(scene):
    r = scene.sample(START - 1)
    if r[0x09DA] or not r[0x09E9] & 64 or scene.pad(START - 1) != 0x4000:
        raise ValueError("Expected the idle right-facing charge")
    x = word(r, 0x09DD) - word(r, 0x1E5D)
    y = word(r, 0x09E0) - word(r, 0x1E60)
    residue = [r[slot + offset] for slot in SLOTS for offset in (4, 7, 48)]
    head = [x, y, *stock(r), r[0x09CC], *residue]
    if (x, y) != (128, 143) or any(r[slot] for slot in SLOTS):
        raise ValueError("Unexpected entry slots or location")
    pads = [scene.pad(t) for t in range(START, END)]
    if set(pads) != {0, 32}:
        raise ValueError("Unexpected input after the release")
    for wide in (0, 1):
        yield " ".join(map(str, [*head, wide] + [256 if pad else 0 for pad in pads]))
    for edge in EDGES:
        yield " ".join(map(str, [*head, 0] + [256 if t == edge else 0 for t in range(START, edge + 3)]))


def parse(line):
    header, suffix = line.split("|")
    fields = header.split()
    shots = [tuple(map(int, w.split("/"))) for w in fields[20:]]
    readers = [tuple(map(int, w.split("/"))) for w in suffix.split()]
    return fields[:20], shots, readers


def native_readers(r):
    result = []
    for a in range(0x1818, 0x1D18, 32):
        if r[a] and r[a + 10] == 0x32:
            variant = r[word(r, a + 12) + 11]
            x, y = word(r, a + 5), word(r, a + 8)
            if x != 0x7F00:
                x, y = x - word(r, 0x1E5D), y - word(r, 0x1E60)
            result.append((variant, r[a + 11], x, y, int(r[a + 14] == 0x81)))
    return result


@unittest.skipUnless(BIN and ROOT, "Requires the local .NET control and the private Frost Shield recording")
class ShotSelection(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        scene = cls.scene = load_scene(ROOT, FROST)
        directory = Path(BIN).resolve(strict=True)
        rows = iter(run_control(directory, PROGRAM, [str(directory), *controls(scene)]))
        cls.normal, cls.wide = ([parse(next(rows)) for _ in range(START, END)] for _ in range(2))
        cls.alternate = {edge: [parse(next(rows)) for _ in range(START, edge + 3)] for edge in EDGES}
        if next(rows, None) is not None:
            raise AssertionError("Unexpected trailing row")

    def test_from_player_release_through_the_last_selection(self):
        samples = trails = submitted = 0
        for t, (fields, shots, readers) in enumerate(self.normal, START):
            r, prior = self.scene.sample(t), self.scene.sample(t - 1)
            self.assertEqual((word(r, 0x1E5D), word(r, 0x1E60)), (2121, 1024), t)
            self.assertEqual((r[0x09CC] - prior[0x09CC]) & 255, 1, t)
            self.assertEqual(fields[:5], [
                str(t), str(bool(prior[0x0A0D])), str(bool(r[0x0A0D])), str(r[0x0A0D]),
                {0: "-", 16: "charge-b", 14: "charge-a"}[r[0x0A0B]],
            ], t)
            self.assertEqual(list(map(int, fields[11:17] + [fields[8], fields[17]])), stock(r), t)
            if t < 1136:
                self.assertEqual(tuple(map(int, fields[5:7])), (r[0x09EF] & 127, r[0x09EB]), t)
                self.assertEqual((fields[7], int(fields[18])), ("True", r[0x09EF] & 127))
            if t == 1136:
                self.assertEqual((r[0x09EF] & 127, r[0x09EB]), (85, 7))
                self.assertEqual((fields[5], fields[7], fields[18:]), ("-1", "False", ["255", "Stand"]))
            active = [a for a in SLOTS if r[a]]
            self.assertEqual(len(active), r[0x0A0D], t)
            for a, shot in zip(active, shots, strict=True):
                x = (position(r, a + 5) >> 8) - word(r, 0x1E5D) * 256
                y = (position(r, a + 8) >> 8) - word(r, 0x1E60) * 256
                self.assertEqual(shot, (*(r[a + j] for j in (11, 1, 2, 3, 48)), x, y, t - 1126), (t, a))
                samples += 1
            self.assertEqual(sorted(readers), sorted(native_readers(r)), t)
            self.assertEqual((int(fields[9]), int(fields[10])), (len(readers), sum(w[-1] for w in readers)))
            trails += len(readers)
            submitted += int(fields[10])
        self.assertEqual((len(self.normal), samples, trails, submitted), (155, 279, 297, 276))

    def test_larger_fixture_camera_changes_six_reader_submissions_only(self):
        extra = []
        for normal, wide in zip(self.normal, self.wide, strict=True):
            fields, shots, readers = normal
            alternative, parts, expanded = wide
            self.assertEqual(fields[:10] + fields[11:], alternative[:10] + alternative[11:])
            self.assertEqual(shots, parts)
            for native, broad in zip(readers, expanded, strict=True):
                self.assertEqual(native[:-1], broad[:-1])
                if native[-1] != broad[-1]:
                    self.assertEqual((native[-1], broad[-1]), (0, 1))
                    self.assertGreaterEqual(native[2], 288)
                    extra.append(int(fields[0]))
        self.assertEqual(extra, [1174, 1175, 1175, 1176, 1176, 1177])

    def test_fresh_left_edges_with_and_without_the_last_orbiter(self):
        for edge, rows in self.alternate.items():
            for t, (fields, _, _) in enumerate(rows, START):
                self.assertEqual(int(fields[0]), t)
                self.assertEqual(fields[4], "charge-b" if edge == 1206 and t >= edge else "-", (edge, t))
                if t == edge:
                    self.assertEqual(fields[1], str(edge in (1128, 1205)))
                    self.assertEqual(fields[2], str(edge in (1127, 1128)))

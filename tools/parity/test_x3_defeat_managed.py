"""B52. Existing X3 managed schedule getters, fresh effects and both restore states."""
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from test_x3_defeat_priority import BURST, SMOKE, pair, submit
from test_x3_defeat_priority_survey import FIRST


BIN = os.environ.get("XSHARP_TEST_X3_WALL_MANAGED")
ACTORS = {
    "BlizzardBuffalo": 0x52, "BlastHornet": 0x53, "CrushCrawfish": 0x54,
    "TunnelRhino": 0x55, "NeonTiger": 0x56, "ToxicSeahorse": 0x57,
    "VoltCatfish": 0x58, "GravityBeetle": 0x59, "PressDisposer": 0x5A,
    "VoltKurageil": 0x4A, "Godkarmachine": 0x5D, "CapSigma": 0x5E,
    "KaiserSigma": 0x5F, "Hotareeca": 0x42,
}


# Only empty sequences for the logical effects. Run the real schedule and
# initialization methods with the existing screenless test engine.
PROGRAM = r"""
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Enemies.Bosses.Sigma;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;

string directory = Console.ReadLine()!;
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
};
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
var tests = Assembly.LoadFile(Path.Combine(directory, "XSharp.Tests.dll"));
var host = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true)!;
using (var suite = (IDisposable)Activator.CreateInstance(host)!)
{
    var bosses = Assembly.Load("XSharp.Bosses.X3");
    int HornetDelay()
    {
        // The first fall update has contact in this controlled comparison.
        var control = bosses.GetType("XSharp.Bosses.X3.BlastHornetControl", true)!;
        var hornet = Activator.CreateInstance(control, new object[] { Vector.NULL_VECTOR })!;
        var state = control.GetProperty("State")!;
        state.SetValue(hornet, Enum.Parse(state.PropertyType, "Defeat"));
        var input = control.GetNestedType("Input")!;
        var data = Activator.CreateInstance(input)!;
        input.GetProperty("Contact")!.SetValue(data, true);
        for (int t = 1; t <= 64; t++)
        {
            control.GetMethod("Advance")!.Invoke(hornet, new object?[] { data, null });
            if (state.GetValue(hornet)!.ToString() == "Explosions") return t;
        }
        throw new InvalidOperationException("Missing Hornet handoff");
    }
    void Survey(string name, X3DefeatSchedule schedule, int offset)
    {
        int delay = 1, count = 0, smoke = 0, firstBurst = -1, firstSmoke = -1;
        for (int t = schedule.PaletteVisit + 1; t < schedule.HideVisit; t++)
        {
            if (schedule.NextBurst(t, ref delay) != null)
            {
                if (count == 0) firstBurst = offset + t;
                count++;
            }
            if (schedule.Phase(t) < 3 && ((t + offset) & 3) == 0)
            {
                if (smoke == 0) firstSmoke = offset + t;
                smoke++;
            }
        }
        Console.WriteLine($"{name} {offset} {schedule.WorkerVisit} {schedule.PaletteVisit + offset} " +
            $"{firstBurst} {firstSmoke} {count} {smoke} {schedule.HideVisit + offset}");
    }
    var list = new[] { "BlizzardBuffalo", "BlastHornet", "CrushCrawfish", "TunnelRhino", "NeonTiger",
        "ToxicSeahorse", "VoltCatfish", "GravityBeetle", "PressDisposer", "VoltKurageil", "Godkarmachine" };
    foreach (var name in list.Append("CapSigma").Append("KaiserSigma"))
    {
        var type = name == "CapSigma" ? typeof(CapSigma) : name == "KaiserSigma" ? typeof(KaiserSigma)
            : bosses.GetType("XSharp.Bosses.X3." + name, true)!;
        var boss = (Boss)Activator.CreateInstance(type)!;
        if (!boss.UsesX3Defeat) throw new InvalidOperationException(name);
        Survey(name, boss.X3Defeat, name == "BlastHornet" ? HornetDelay() : 0);
    }
    var room = Assembly.Load("XSharp.Enemies.X3").GetType("XSharp.Enemies.X3.X3RoomDefeat", true)!;
    var schedule = room.GetField("Schedule", BindingFlags.NonPublic | BindingFlags.Static)!;
    Survey("Hotareeca", (X3DefeatSchedule)schedule.GetValue(null)!, 0);
}
string? line;
while ((line = Console.ReadLine()) != null)
{
    int[] v = Array.ConvertAll(line.Split(' '), int.Parse);
    using var suite = (IDisposable)Activator.CreateInstance(host)!;
    var engine = (BaseEngine)host.GetField("engine", instance)!.GetValue(suite)!;
    void Set(string key, object value) => host.GetMethod("Set", instance)!.Invoke(suite, new object[] { key, value });
    T Get<T>(string key) => (T)typeof(BaseEngine).GetField(key, instance)!.GetValue(engine)!;
    var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
    var sheets = Get<List<SpriteSheet>>("spriteSheets");
    var names = Get<Dictionary<string, int>>("spriteSheetsByName");
    foreach (var kind in new[] { typeof(BossDefeatSmoke), typeof(BossDefeatExplosion),
                                  typeof(X3SmallExplosionEffect), typeof(SnesObjectPoolController) })
        actions[kind.AssemblyQualifiedName!] = new PrecacheAction(kind) { Called = true };
    foreach (var (name, count) in new[] { ("Explosion", 22), ("Smoke", 24) })
    {
        var sheet = (SpriteSheet)Activator.CreateInstance(host.GetNestedType("Sheet", BindingFlags.NonPublic)!)!;
        var sequence = sheet.AddFrameSquence(name);
        for (int i = 0; i < count; i++) sequence.AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, false);
        names[name] = sheets.Count;
        sheets.Add(sheet);
    }
    Set("mmx", DispatchProxy.Create<IRomLevelRuntime, Level>());
    Set("aliveEntities", new EntitySet<Entity>());
    Set("sprites", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
    typeof(BaseEngine).GetProperty("CurrentStage")!.SetValue(engine, (ushort)v[0]);
    engine.UseOriginalObjectSlots = v[3] != 0;
    engine.Camera.LeftTop = (0, 0);
    var player = (Player)host.GetMethod("PrepareNativeChargeHost", instance)!.Invoke(suite, null)!;
    player.Layer = v[2];
    void Spawn(Sprite sprite)
    {
        sprite.Spawn();
        engine.spawnedEntities.Remove(sprite);
        typeof(BaseEngine).GetMethod("CompleteEntitySpawn", instance)!.Invoke(engine, new[] { sprite });
    }
    var smoke = engine.CreateSmallPoolEffect<BossDefeatSmoke>((80, 120));
    smoke.Game = OriginalGame.X3;
    var burst = engine.CreateSmallPoolEffect<BossDefeatExplosion>((80, 120));
    burst.NativeSoundGame = OriginalGame.X3;
    Spawn(smoke);
    Spawn(burst);
    int firstSmoke = smoke.Layer, firstBurst = burst.Layer;
    player.Layer = 1 - v[2];
    burst.AdvanceBurst();
    smoke.PreThink();
    smoke.DoFrame();
    smoke.PostThink();

    var ram = new byte[8192];
    ram[0x1FAE] = (byte)v[0];
    ram[0x1F5D] = (byte)v[1];
    ram[0x09E9] = (byte)v[4];
    var write = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true)!
        .GetMethod("WriteBurst", BindingFlags.Static | BindingFlags.NonPublic)!;
    write.Invoke(null, new object[] { ram, 2, -1, (byte)0, (byte)0x81 });
    write.Invoke(null, new object[] { ram, 3, 0, (byte)1, (byte)0x81 });
    ram[0x1858 + 17] = (byte)(v[5] ^ 16);
    ram[0x1878 + 17] = (byte)v[5];
    engine.RestoreX3SmallEffects(ram);
    var effects = engine.Entities.OfType<X3SmallExplosionEffect>().OrderBy(e => e.Index).ToArray();
    var pending = effects[0];
    var active = effects[1];
    int entry = pending.Layer, retained = active.Layer;
    player.Layer = v[2];
    pending.AdvanceBurst();
    active.AdvanceBurst();
    int initialized = pending.Layer;
    player.Layer = 1 - v[2];
    pending.AdvanceBurst();
    Console.WriteLine($"{firstSmoke} {firstBurst} {smoke.Layer} {burst.Layer} {entry} {initialized} " +
        $"{pending.Layer} {retained} {active.Layer} {smoke.OriginalObjectPalette} {burst.OriginalObjectPalette} " +
        $"{pending.OriginalObjectPalette} {active.OriginalObjectPalette} {smoke.ReleasedQueue} {burst.ReleasedQueue} " +
        $"{pending.ReleasedQueue} {active.ReleasedQueue} {pending.CurrentAnimation.CurrentFrame} " +
        $"{active.CurrentAnimation.CurrentFrame} {engine.CurrentGame} {engine.CurrentStage}");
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


@unittest.skipUnless(BIN and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA and the local .NET control")
class ManagedDefeat(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        from managed_clock_control import run_control

        image = asm.load_game("X3")
        cls.cases = []
        for stage in (4, 13):
            for flags in (0x28, 0x29):
                for plane in (0x20, 0x30):
                    p = pair(image, stage)
                    p.put(0x1F5D, flags)
                    p.put(0x09E9, plane | 2)
                    p.d = 0
                    p.run(0x00DA16, stop=(0x00DA23,), limit=5000)
                    smoke, burst = submit(p)
                    if (smoke, burst) != ((SMOKE, 255, 0, plane | 4),
                                          (BURST, 0, 1, 0x34 if flags & 1 else plane | 4)):
                        raise AssertionError("Unexpected X3 CPU submissions")
                    for bounded in (0, 1):
                        cls.cases.append((stage, flags, (smoke[3] >> 4) & 1, bounded, plane | 2, burst[3]))
        directory = Path(BIN).expanduser().resolve(strict=True)
        records = [str(directory)] + [" ".join(map(str, values)) for values in cls.cases]
        answers = run_control(directory, PROGRAM, records)
        cls.schedules = answers[:len(ACTORS)]
        cls.layers = answers[len(ACTORS):]

    def test_first_requests_for_selected_schedules_and_two_inherited_sigma_defaults(self):
        native = {actor: (burst, smoke) for actor, burst, smoke in FIRST}
        differences = {}
        for expected, row in zip(ACTORS, self.schedules, strict=True):
            name, *fields = row.split()
            self.assertEqual(name, expected)
            offset, worker, palette, burst, smoke, total, moving, hide = map(int, fields)
            self.assertEqual(offset, 32 if name == "BlastHornet" else 0)
            self.assertEqual((palette, burst, smoke), (worker + offset + 61, palette + 1, (burst + 3) & ~3))
            self.assertEqual((total, moving, hide), (43, 61 if burst % 4 in (1, 2) else 62, palette + 489))
            first = native[ACTORS[name]]
            if first != (burst, smoke):
                differences[name] = (first, (burst, smoke))
        self.assertEqual(differences, {"CapSigma": ((96, 96), (124, 124)),
                                       "KaiserSigma": ((155, 156), (124, 124))})

    def test_fresh_and_pending_take_player_layer_active_retains_the_cpu_priority(self):
        differences = []
        for case, row in zip(self.cases, self.layers, strict=True):
            stage, flags, layer, bounded, _, attr = case
            native = (attr >> 4) & 1
            *fields, game, current = row.split()
            data = list(map(int, fields))
            self.assertEqual((game, int(current)), ("X3", stage))
            self.assertEqual(data[:4], [layer] * 4, case)
            self.assertEqual(data[4:9], [1 - layer, layer, layer, native, native], case)
            self.assertEqual(data[9:], [2, 2, 2, 2, 255, 0, 0, 0, 1, 1], case)
            if (data[1], data[5]) != (native, native):
                differences.append((stage, flags, layer, bounded))
        self.assertEqual(differences, [(s, 0x29, 0, b) for s in (4, 13) for b in (0, 1)])

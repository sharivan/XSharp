"""B190–193. Doppler III return request order, retry and game-over state.

Record the numeric identifier at the CPU command boundary. Supply the
transition fade as complete, with no transfer, audio or peripheral model.
"""
from copy import deepcopy
import json
import os
from pathlib import Path
import unittest
from zipfile import ZipFile

import annotated_routines as asm
from native_probe import Probe
from test_x3_boss_defeat import BODY, prepare, strike
from test_x3_gauntlet import PADS
from test_x3_gauntlet_rooms import BOSSES


BUILD = os.environ.get("XSHARP_TEST_X3_DOPPLER_B2_MANAGED")
COMMITS = (0x39A159, 0x03CDAA, 0x13E9D5, 0x13E3B8, 0x13F0CC, 0x13F7CF, 0x3FEB20, 0x03D5C1)
REQUEST = (0x04D8E1, 0x04D8E4, 0x0084BC, 0x0084C4, 0x04D8EA, 0x04D8EF)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class DopplerReturn(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_all_eight_returns_request_the_hub_command_before_committing_the_completion_bit(self):
        with ZipFile(asm.ROOT / "XSharp.LevelSandbox/Assets/Levels/X3/12.xlevel") as level:
            identifier = json.loads(level.read("level.json"))["music"]["nativeCommand"]
        self.assertEqual(identifier, 0x29)
        for pad, commit in enumerate(COMMITS, start=1):
            actor = BOSSES[pad][1]
            checkpoint = PADS[pad][3]
            bit = 1 << (pad - 1)
            base = prepare(self.image, actor)
            strike(base, actor)
            for old in (0, 255 ^ bit):
                p = deepcopy(base)
                self.assertEqual(p.byte(0x068917), identifier)
                for address, value in ((0x1FAE, 12), (0x1FB2, 0), (0x1FB5, checkpoint), (0x1FDA, old),
                                       (BODY + 58, 4), (0x09CC, 1)):
                    p.put(address, value)
                for address in (0xA4, 0xE8, 0xE9, 0xEA, 0xEB, 0xEC, 0x09D3):
                    p.put(address, 0)
                calls = []

                def request(q):
                    calls.append((q.a & 255, q.db, q.d, q.byte(0x1FB5), q.byte(0x1F36), q.byte(0x1FDA)))

                p.d = 0
                p.run(0x00D9CB, stop=(0x00D9D8,), hooks={0x0084CA: request}, limit=8500)
                self.assertEqual(calls, [(identifier, 6, 0, checkpoint, 0, old)], pad)
                order = (*REQUEST, commit, 0x02D928)
                self.assertEqual(tuple(pc for pc in p.trace if pc in order), order)
                self.assertEqual([(a & 65535, v) for a, v in p.writes if a & 65535 in (0x1FB5, 0x1F36, 0x1FDA)],
                                 [(0x1FB5, 1), (0x1F36, 128), (0x1FDA, old | bit)])
                self.assertEqual(p.word(BODY), 0)
                for hp in (0, 16):
                    q = deepcopy(p)
                    q.d = 0
                    q.put(0x09FF, hp)
                    q.run(0x009C5D)
                    self.assertEqual(q.byte(0xD2), 14 if hp else 6)
                    self.assertEqual(q.byte(0x1FDA), old | bit)

    def test_retries_and_game_over_cover_all_nine_stage_checkpoints(self):
        for checkpoint in range(9):
            for lives in (0, 1, 2):
                p = Probe(self.image, db=6)
                for address, value in ((0x1FAE, 12), (0x1FB5, checkpoint), (0x1FB4, lives), (0x1FDA, 127)):
                    p.put(address, value)
                hooks = {0x008641: lambda _: None}
                p.run(0x009D1C, stop=(0x009D40,), hooks=hooks)
                self.assertEqual(p.byte(0x1FDA), 127)
                if lives:
                    self.assertEqual((p.pc, p.byte(0xD1), p.byte(0x1FB4), p.byte(0x1FB5)),
                                     (0x009D40, 4, lives - 1, int(checkpoint > 0)))
                else:
                    self.assertEqual((p.pc, p.byte(0xD1), p.byte(0x1FB5)), (0x009D5E, 10, checkpoint))
                    p.run(0x00A17C, stop=(0x00A188,), hooks=hooks)
                    self.assertIn(0x00A185, p.trace)
                    self.assertEqual((p.byte(0x1FDA), p.byte(0x1FB5)), (0, checkpoint))


@unittest.skipUnless(BUILD, "Requires the private b278f85d XSharp.Tests output directory")
class DopplerReturnManaged(unittest.TestCase):
    def test_room_request_event_and_respawn_gate(self):
        from managed_clock_control import run_control
        directory = Path(BUILD).expanduser().resolve(strict=True)
        expected = []
        for pad in range(1, 9):
            actor = BOSSES[pad][1]
            expected.append(f"{pad} {actor:02X} False 255 False HubReturn 0")
            expected.append(f"{pad} {actor:02X} True {255 ^ (1 << (pad - 1))} True Occupied 0")
        for ended in (False, True):
            for cp in range(9):
                target = cp if ended else int(cp > 0)
                expected.append(f"retry {ended} {cp} {target} {0 if ended else 127} False")
        self.assertEqual(run_control(directory, PROGRAM, [str(directory)]), expected + ["reload 6 127 3"])


PROGRAM = r"""
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Players;
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.IO;

string directory = Console.ReadLine()!;
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
};
var tests = Assembly.LoadFile(Path.Combine(directory, "XSharp.Tests.dll"));
var type = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true)!;
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
using var suite = (IDisposable)Activator.CreateInstance(type)!;
var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
type.GetMethod("Set", instance)!.Invoke(suite, new object[] { "mmx", DispatchProxy.Create<IRomLevelRuntime, Level>() });
void Set(string field, object? value) =>
    typeof(BaseEngine).GetField(field, instance)!.SetValue(engine, value);
typeof(BaseEngine).GetProperty("CurrentStage")!.SetValue(engine, (ushort)12);
var player = (Player)type.GetMethod("Target", instance)!.Invoke(suite, null)!;
var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", instance)!.GetValue(engine)!;
actions[typeof(BossHealthHUD).AssemblyQualifiedName!] = new PrecacheAction(typeof(BossHealthHUD)) { Called = true };
var assembly = Assembly.Load("XSharp.Bosses.X3");
var module = assembly.GetTypes().Single(t => !t.IsAbstract && typeof(IGameContentModule).IsAssignableFrom(t));
engine.Content.RegisterModule((IGameContentModule)Activator.CreateInstance(module)!);
var finish = typeof(BaseEngine).GetMethod("FinishDopplerRematch", instance)!;
var pending = typeof(BaseEngine).GetField("pendingTransport", instance)!;
int requests = 0;
engine.NativeSoundRequested += _ => requests++;
for (byte pad = 1; pad <= 8; pad++)
{
    var route = DopplerRoute.Select(pad)!.Value;
    var target = engine.Content.GetDefaultActorType(OriginalGame.X3, route.Actor);
    actions[target.AssemblyQualifiedName!] = new PrecacheAction(target) { Called = true };
    var boss = (Boss)engine.Entities.Create(target, new { }).Target;
    boss.RematchPad = pad;
    Set("customCheckpoint", (ushort)route.Checkpoint);
    foreach (bool occupied in new[] { false, true })
    {
        engine.ActiveDopplerRematch = route;
        engine.DopplerCompletionMask = (byte)(255 ^ route.Mask);
        Set("pendingTransport", occupied ? new Occupied() : null);
        requests = 0;
        finish.Invoke(engine, new object[] { boss, player });
        Console.WriteLine($"{pad} {route.Actor:X2} {occupied} {engine.DopplerCompletionMask} " +
            $"{engine.ActiveDopplerRematch.HasValue} {pending.GetValue(engine)?.GetType().Name} {requests}");
    }
}
Set("pendingTransport", null);
Set("respawning", true);
foreach (bool ended in new[] { false, true })
{
    Set("gameOver", ended);
    for (ushort cp = 0; cp < 9; cp++)
    {
        engine.ActiveDopplerRematch = DopplerRoute.Select(3);
        engine.DopplerCompletionMask = 127;
        var next = engine.PrepareDopplerProgress(12, cp);
        Console.WriteLine($"retry {ended} {cp} {next} {engine.DopplerCompletionMask} {engine.ActiveDopplerRematch.HasValue}");
    }
}
Set("gameOver", false);
typeof(BaseEngine).GetProperty("ReloadingRoom", instance)!.SetValue(engine, true);
engine.ActiveDopplerRematch = DopplerRoute.Select(3);
engine.DopplerCompletionMask = 127;
var kept = engine.PrepareDopplerProgress(12, 6);
Console.WriteLine($"reload {kept} {engine.DopplerCompletionMask} {engine.ActiveDopplerRematch?.Pad}");
public class Occupied : IRoomTransferSource
{
    public void Complete() => throw new InvalidOperationException();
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


if __name__ == "__main__":
    unittest.main()

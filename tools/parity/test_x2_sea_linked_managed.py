"""P04. Compare the two Sea Canthller firing parts and their projectiles.

The isolated b278f85d control build excludes X3GravityWellLightTests.cs (CS0103).
"""
from collections import Counter
from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, current_documents, documents, source_bytes
from annotated_routines import ROOT
from test_x2_sea_wait_managed import B2
import linux_x2_sea_bubble as live

SOURCES = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp.Tests/ImportedFacingTests.cs",
    "XSharp.Tests/X2EncounterTerrain.cs",
    "XSharp.Tests/SeaCanthllerLinkedTests.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/IO/LevelPackage.cs",
    "XSharp/Engine/X1TransferTiming.cs",
    "XSharp/Engine/HUDLayouts.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/World/Layout.cs",
    "XSharp.Enemies.X2/X2ActorDispatcher.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SeaCanthller.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerPart.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerProjectile.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerProjectileMotion.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerRoute.cs",
    "XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs",
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
    "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
    "XSharpShared/Engine/Parity/X2Cx4Geometry.cs",
)

STAGE = "XSharp.LevelSandbox/Assets/Levels/X2/03.xlevel"
PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Engine.Parity;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using System.Security.Cryptography;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var data=File.ReadAllBytes(Console.ReadLine());
if(Convert.ToHexString(SHA256.HashData(data))!=Console.ReadLine())throw new InvalidDataException("Stage archive");
var type=tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
bool current=bool.Parse(Console.ReadLine());
foreach (int mode in current ? new[]{0} : new[]{0,1})
{
    using var suite=(IDisposable)Activator.CreateInstance(type);
    var engine=(BaseEngine)type.GetField("engine",instance).GetValue(suite);
    object Call(string method, params object[] args)=>type.GetMethod(method,instance).Invoke(suite,args);
    Call("PrepareEventSpawning");
    Call("Prepare",typeof(SeaCanthller));
    Call("PrepareEnemyExplosion");
    type.GetMethod("PrepareFacingSprite", instance).MakeGenericMethod(typeof(X2EnemyExplosion))
        .Invoke(suite,["X2 Enemy Explosion","Original",9]);
    engine.UseOriginalObjectSlots=true;
    Call("EncounterTerrain",LevelPackage.Read(new MemoryStream(data)),new Box(0,768,1024,768));
    var dispatcher=X2EnemyFactories.EnsureDispatcher(engine);
    dispatcher.NotifySpawn();
    dispatcher.PostSpawn();
    var body=(SeaCanthller)Call("Spawn",typeof(SeaCanthller));
    var encounter=body.ActiveEncounter;
    var route=encounter.Route;
    route.Reset((384,1216));
    body.Origin=route.Origin;
    encounter.Advance(368,false);
    Call("CompleteSpawns");
    SeaCanthllerPart Part(int j)=>engine.Entities.OfType<SeaCanthllerPart>().Single(p=>p.Part==j);
    var launcher=Part(6);
    var turret=Part(2);
    if(launcher.ControllerPriority>=turret.ControllerPriority)throw new InvalidOperationException("Part order");
    var camera=engine.Camera;
    var player=(Player)Call("Target");
    player.NoClip=true;
    var time=typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter));
    var attack=typeof(SeaCanthllerPart).GetField("preparingBubble",instance);
    var live=typeof(SeaCanthllerEncounter).GetField("volleyCount",instance);
    var motion=typeof(SeaCanthllerRoute).GetProperty("Velocity",instance);
    var dispatch=typeof(BaseEngine).GetMethod("DispatchRemainingActors",instance);
    var slot=typeof(SeaCanthllerProjectile).GetField("slot",instance);
    var phase=typeof(SeaCanthllerProjectile).GetField("phase",instance);
    int StateOf(SeaCanthllerProjectile p)=>p.Spawning?0:phase.GetValue(p).ToString() switch
    {
        "Flying"=>2,
        "Remove"=>4,
        _=>throw new InvalidOperationException("Unreviewed projectile phase")
    };
    Vector Pair(int x,int y)=>new(FixedSingle.FromSubpixels(x),FixedSingle.FromSubpixels(y));
    string XY(Vector v)=>$"{v.X.RawValue>>8} {v.Y.RawValue>>8}";
    int Count()=> (int)live.GetValue(encounter);
    int Armed()=> (bool)attack.GetValue(launcher)?2:0;
    string State(SeaCanthllerPart p)=>$"{XY(p.Origin)} {p.ActivePartAnimation.Flags} {p.ActivePartAnimation.Remaining} {p.Health.Floor()}";
    int Address(SeaCanthllerProjectile p)=> ((SnesObjectSlot)slot.GetValue(p)).Address;
    IEnumerable<SeaCanthllerProjectile> Shots()=>engine.Entities.OfType<SeaCanthllerProjectile>()
        .Where(p=>(p.Spawning || p.Alive)&&!p.MarkedToRemove).OrderBy(Address);
    long clock=0;
    for(int n=218;n<=805;n++)
    {
        var input=Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
        if(n!=input[0])throw new InvalidDataException("frame");
        if(n==218)
        {
            launcher.Origin=Pair(input[11],input[12]);
            turret.Origin=Pair(input[13],input[14]);
            clock=input[1];
        }
        else if(input[2]!=0)
        {
            time.SetValue(engine,++clock);
            if(dispatcher.CurrentLogicCounter!=input[1])throw new InvalidOperationException("logic");
            player.Origin=Pair(input[7],input[8]);
            camera.LeftTop=(input[9],input[10]);
            body.Origin=Pair(input[3],input[4]);
            body.Velocity=Pair(input[5],-input[6]);
            motion.SetValue(route,body.Velocity);
            // External orders belong to the body and the searchlight. Leave the
            // latch, part clocks, live count and slot releases to the actors.
            if(n==432)route.Attack=0;
            if(n==508||n==802)route.Attack=2;
            if(n==509||n==713||n==804)route.Attack=4;
            // Only mode one holds the newly completed shots for this turn.
            var fresh=Shots().Where(p=>p.Spawning).ToArray();
            engine.CompleteGameplaySpawns();
            Entity[] selected=Shots().Where(p=>mode==0||!fresh.Contains(p)).Cast<Entity>()
                .Append(launcher).Append(turret).OrderBy(e=>e.ControllerPriority).ToArray();
            foreach(var actor in selected)actor.PreThink();
            // The current dispatcher also accepts the late player-chain flag.
            dispatch.Invoke(engine,current ? [selected,false,false,false] : [selected,false,false]);
            foreach(var actor in selected)actor.PostThink();
            if(n==431)route.Attack=64;
            if(n==711)route.Attack=0;
        }
        Console.WriteLine($"P {mode} {n} {route.Attack} {Armed()} {Count()} {State(launcher)} {State(turret)}");
        foreach(var p in Shots())
            Console.WriteLine($"S {mode} {n} {Address(p)} {p.NativeProjectileId} {p.Subtype} {StateOf(p)} {XY(p.Origin)} {XY(p.Velocity)} {p.FrameCounter}");
    }
}
"""


def value(w, offset, width=3, signed=False):
    return int.from_bytes(w[offset:offset+width], "little", signed=signed)


def motion(w, s):
    return value(w, s+26, 2, True), -value(w, s+28, 2, True)


def position(w, s):
    return value(w, s+4), value(w, s+7)


def state(w, s):
    return *position(w, s), w[s+15], w[s+19], w[s+39]


def records(build, memory, turns, *, current=False):
    yield from (current_documents(build, SOURCES) if current else documents(build, SOURCES, revision=B2))
    yield str(ROOT/STAGE)
    yield sha256(source_bytes(STAGE, revision=B2)).hexdigest().upper()
    yield str(current)
    for _ in range(1 if current else 2):
        for n, w in memory.items():
            vx, vy = motion(w, 0xD18)
            row = [n, w[0x9CC], int(n in turns), *position(w, 0xD18), vx, -vy,
                   *position(w, 0x9D8), value(w, 0x1E5D, 2), value(w, 0x1E60, 2)]
            if n == 218:
                row.extend((*position(w, 0xD98), *position(w, 0xE98)))
            yield " ".join(map(str, row))


def samples(prefix, extension):
    low, calls, _ = live.start.receipt(prefix)
    more, tail, _ = live.receipt(extension, prefix)
    memory = {n: live.start.block(low, n) for n in range(218, 661)}
    memory.update({n: live.block(more, n) for n in range(661, 806)})
    turns = {r[0] for r in calls+tail if r[1] == 0xCEA4 and r[0] > 218}
    return memory, turns


def check(test, memory, turns, lines):
    test.assertEqual((len(memory), len(turns)), (588, 449))
    parts, shots = {}, {}
    for line in lines:
        kind, *fields = line.split()
        mode, n, *row = map(int, fields)
        test.assertIn(mode, (0, 1))
        test.assertIn(n, memory)
        if kind == "P":
            test.assertNotIn((mode, n), parts)
            test.assertEqual(len(row), 13)
            parts[mode, n] = tuple(row)
            shots[mode, n] = {}
        else:
            test.assertEqual(kind, "S")
            test.assertEqual(len(row), 9)
            test.assertNotIn(row[0], shots[mode, n])
            shots[mode, n][row[0]] = tuple(row[1:])
    test.assertEqual(len(parts), 2*len(memory))
    for mode in (0, 1):
        counts, occupied, phase, pending, moving, speeds, births = [], [], [], [], [], [], []
        states = Counter()
        for n, w in memory.items():
            order, arm, count, *fields = parts[mode, n]
            test.assertEqual((order, arm), (w[0xD53], w[0xD9B]), n)
            test.assertEqual(fields, [*state(w, 0xD98), *state(w, 0xE98)], n)
            if count != w[0x1F59]:
                counts.append((n, count, w[0x1F59]))
            want = {s for s in range(0x1318, 0x1518, 64) if w[s]}
            actual = shots[mode, n]
            if want != set(actual):
                occupied.append((n, sorted(want.symmetric_difference(actual))))
            for s, (kind, sub, step, x, y, vx, vy, age) in actual.items():
                states[step] += 1
                test.assertIn(s, want)
                test.assertEqual((kind, sub), (w[s+10], w[s+11]), (mode, n, s))
                if w[s+1] != step:
                    phase.append((n, s, step, w[s+1]))
                if not step:
                    if n in turns:
                        births.append((n, s, kind, sub))
                    if (x, y) != position(w, s):
                        pending.append((n, s, x, y, *position(w, s)))
                    continue
                if (x, y) != position(w, s):
                    moving.append((n, s))
                if (vx, vy) != motion(w, s):
                    speeds.append((n, s))
        test.assertEqual(births, [(508, 0x1318, 19, 0), (508, 0x1358, 19, 1), (508, 0x1398, 19, 2),
                                  (703, 0x1318, 18, 0), (802, 0x1358, 19, 1), (802, 0x13D8, 19, 2)])
        test.assertEqual(pending, [(n, 0x1318, 129448, 302909, 129503, 303027) for n in (703, 704)]
                         + [(n, 0x1358, 119040, 297728, 119228, 297891) for n in (802, 803)])
        if mode == 0:
            test.assertEqual(states, {0: 9, 2: 460, 4: 4})
            test.assertEqual(counts, [(540, 1, 3), (541, 1, 3)])
            test.assertEqual(occupied, [(n, [0x1318, 0x1358]) for n in (540, 541)])
            test.assertEqual(phase, [(n, s, 4, 2) for n in (538, 539) for s in (0x1318, 0x1358)])
            test.assertEqual((moving[0], len(moving), len(speeds)), ((509, 0x1318), 460, 399))
        else:
            test.assertEqual(states, {0: 9, 2: 464, 4: 4})
            test.assertEqual((counts, occupied, phase, moving), ([], [], [], []))
            test.assertEqual(speeds, [(804, 0x1358), (805, 0x1358)])
    old = shots[0, 509][0x1318]
    new = shots[1, 509][0x1318]
    test.assertEqual(old[3:], (97280, 301825, 0, -511, 1))
    test.assertEqual(new[3:], (97280, 302336, 0, 0, 0))
    test.assertEqual(shots[0, 705][0x1318][3:], (129618, 303000, 0, -27, 1))
    test.assertEqual(shots[1, 705][0x1318][3:], (129503, 303027, 123, -31, 0))
    test.assertEqual(shots[0, 705][0x1318], shots[1, 707][0x1318])
    test.assertEqual(shots[1, 804][0x1358][5:7], (0, 0))
    test.assertEqual(motion(memory[804], 0x1358), motion(memory[540], 0x1358))
    test.assertEqual(motion(memory[804], 0x1358), (166, -482))


@unittest.skipUnless(all(os.getenv(v) for v in ("XSHARP_TEST_SEA_TIMING", "XSHARP_TEST_SEA_BUBBLE",
                                                "XSHARP_TEST_B2_BUILD")), "Set both Sea folders and XSHARP_TEST_B2_BUILD")
class SeaLinked(unittest.TestCase):
    def test_projectile_admission_and_position(self):
        build = Path(os.environ["XSHARP_TEST_B2_BUILD"])
        memory, turns = samples(Path(os.environ["XSHARP_TEST_SEA_TIMING"]), Path(os.environ["XSHARP_TEST_SEA_BUBBLE"]))
        lines = run_control(build, PROGRAM, records(build, memory, turns), x2_enemies=True)
        check(self, memory, turns, lines)


@unittest.skipUnless(all(os.getenv(v) for v in ("XSHARP_TEST_SEA_TIMING", "XSHARP_TEST_SEA_BUBBLE",
                                                "XSHARP_TEST_SEA_ENGINE")), "Set both Sea folders and XSHARP_TEST_SEA_ENGINE")
class SeaCurrentLinked(unittest.TestCase):
    def test_all_parts_and_missile_records_including_pending_speeds(self):
        build = Path(os.environ["XSHARP_TEST_SEA_ENGINE"])
        memory, turns = samples(Path(os.environ["XSHARP_TEST_SEA_TIMING"]), Path(os.environ["XSHARP_TEST_SEA_BUBBLE"]))
        self.assertEqual((len(memory), len(turns)), (588, 449))
        lines = iter(run_control(build, PROGRAM, records(build, memory, turns, current=True), x2_enemies=True))
        states = Counter()
        for n, w in memory.items():
            tag, mode, number, *fields = next(lines).split()
            self.assertEqual((tag, mode, int(number)), ("P", "0", n))
            self.assertEqual(list(map(int, fields)),
                             [w[0xD53], w[0xD9B], w[0x1F59], *state(w, 0xD98), *state(w, 0xE98)], n)
            for slot in range(0x1318, 0x1518, 64):
                if not w[slot]:
                    continue
                tag, mode, number, *fields, age = next(lines).split()
                self.assertEqual((tag, mode, int(number)), ("S", "0", n))
                self.assertEqual(list(map(int, fields)),
                                 [slot, w[slot+10], w[slot+11], w[slot+1], *position(w, slot), *motion(w, slot)],
                                 (n, hex(slot)))
                self.assertEqual(int(age) == 0, w[slot+1] == 0, (n, hex(slot)))
                states[w[slot+1]] += 1
        self.assertIsNone(next(lines, None))
        self.assertEqual(states, {0: 9, 2: 464, 4: 4})


if __name__ == "__main__":
    unittest.main()

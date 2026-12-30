"""B99. Isolated compiled X2 recovery on the two measured Moth drop approaches.

The b278f85d private test build excludes X3GravityWellLightTests.cs (CS0103).
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents

B2 = "b278f85d130287be3f85d863e2b8356148211937"
SOURCES = (
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/NativeX2HealthRecovery.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/Player.X2ArmorFollowers.cs",
    "XSharp/Engine/Entities/PlayerArmorGraphics.cs",
    "XSharp/Engine/Entities/PlayerX1AirPresentation.cs",
    "XSharp/Engine/Entities/Items/BigHealthRecover.cs",
    "XSharp/Engine/Entities/Items/Item.cs",
    "XSharp/Engine/Entities/Items/Item.X2Health.cs",
    "XSharpShared/Engine/Players/X2/X2BusterControl.cs",
    "XSharp.Tests/ArmorAirDashTests.cs",
    "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Tests/PlayerArmFiringTests.cs",
    "XSharp.Tests/PlayerBusterChargeTests.cs",
    "XSharp.Tests/IntroRoadDropTests.cs",
    "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp.Tests/X2HealthRecoveryTests.cs",
    "XSharp.Tests/X2RecoveryTimingTests.cs",
)

PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
int[] ReadRow() => Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
var type = tests.GetType("XSharp.Tests.LadderGapPhysicsTests",true);
var pickup = typeof(BigHealthRecover).GetMethod("OnCollecting",instance);
var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects",instance);
var cell = typeof(Player).GetMethod("X2FollowerCell",instance);
foreach (bool jump in new[]{false,true})
{
    int[] input=ReadRow();
    int contact=input[0];
    foreach (bool heal in new[]{true,false})
    {
        using var fixture = (IDisposable)Activator.CreateInstance(type);
        var player=(Player)type.GetMethod("PrepareEquippedX3Arms",instance).Invoke(fixture,["x2"]);
        var engine=(BaseEngine)type.GetField("engine",instance).GetValue(fixture);
        var tick=player.GetType().GetMethod("Tick",instance);
        engine.EquipArmor(new());
        player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX2);
        engine.PlayerProfile=PlayerProfile.X2;
        engine.HealthCapacity=28;
        player.Health=27;
        type.GetMethod("Set",instance).Invoke(fixture,["aliveEntities",new EntitySet<Entity>{player}]);
        var fading=typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl));
        if (fading.GetValue(engine)==null)fading.SetValue(engine,Activator.CreateInstance(fading.PropertyType));
        if (engine.RNG==null)typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG)).SetValue(engine,new RNG(1));
        player.Origin=new Vector(62,player.Origin.Y);
        player.Direction=Direction.RIGHT;
        player.SetStandState();
        player.PushKeys(Keys.NONE);
        var origin=player.Origin;
        for(int t=1148; t<=1191; t++)
        {
            var keys=input[1+t-1148] switch { 0x0100=>Keys.RIGHT, 0x8100=>Keys.RIGHT|Keys.JUMP,
                                              _=>throw new InvalidDataException("Unexpected route input") };
            engine.BeginEntityUpdateFrame();
            screen.Invoke(engine,null);
            bool block=engine.Freezing || engine.IsPlayerUpdateHeld(player);
            if (block) player.PushKeys(keys);
            else tick.Invoke(player,[keys,true]);
            if (t==contact && heal) pickup.Invoke(new BigHealthRecover(),[player]);
            var pose=((byte? Image, byte? Ticks))cell.Invoke(player,null);
            var d=player.Origin-origin;
            Console.WriteLine($"{t} {player.State} {d.X.RawValue>>8} {d.Y.RawValue>>8} {player.Velocity.X.RawValue>>8} {player.Velocity.Y.RawValue>>8} {player.X2TransferImage ?? 255} {pose.Image ?? 255} {pose.Ticks ?? 255} {player.Health.Floor()} {block} {engine.Freezing} {engine.AcquiringX2Health} {engine.IsPlayerUpdateHeld(player)}");
        }
    }
}

var suite = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
var itemStep = suite.GetMethod("TickRecoveryActor",hidden);
var handle = typeof(BaseEngine).GetMethod("HandleScreenEffects",instance);
var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter));
foreach (bool previous in new[]{false,true})
foreach (bool jump in new[]{false,true})
{
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine",instance).GetValue(fixture);
    object[] args0 = [null];
    suite.GetMethod("PrepareX2Health",instance).Invoke(fixture,args0);
    var player = (Player)args0[0];
    engine.PlayerProfile=PlayerProfile.X2;
    player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
    engine.HealthCapacity=28;
    player.Health=27;
    var pool=SnesObjectPoolController.GetOrCreate(engine,0x1518,48,16).Pool;
    byte[] carried=new byte[8192];
    int[] k=ReadRow();
    int[] fields=[4,7,28,29,43];
    for(int i=0;i<fields.Length;i++) carried[0x1518+fields[i]]=(byte)k[i];
    pool.RestoreVacantRecords(carried);
    Item.DropX2Health(engine,(128,122),true);
    var item=engine.Entities.OfType<BigHealthRecover>().Single();
    engine.spawnedEntities.Remove(item);
    suite.GetMethod("FinishSpawn",instance).Invoke(fixture,[item]);
    suite.GetMethod("Set",instance).Invoke(fixture,["aliveEntities",new EntitySet<Entity>{item}]);
    var fading=typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl));
    if(fading.GetValue(engine)==null)fading.SetValue(engine,Activator.CreateInstance(fading.PropertyType));
    Console.WriteLine($"item {jump} {item.CameraEventSlotAddress} {item.X2HealthFloorContact} {item.Origin.X.RawValue>>8} {item.Origin.Y.RawValue>>8}");
    for(int t=1140;t<=(jump?1166:1182);t++)
    {
        var pos=ReadRow();
        int index=previous ? 2 : 0;
        player.Origin=new Vector(FixedSingle.FromSubpixels(pos[index]-2771*256),FixedSingle.FromSubpixels(pos[index+1]-260*256));
        typeof(Player).GetField("state",instance).SetValue(player,t<1148 ? PlayerState.STAND : jump ? PlayerState.JUMP : PlayerState.WALK);
        clock.SetValue(engine,(long)(t-1140));
        engine.BeginEntityUpdateFrame();
        handle.Invoke(engine,null);
        if(!engine.Freezing)itemStep.Invoke(null,[item]);
        int x=(item.Origin.X.RawValue>>8)+2771*256;
        int y=(item.Origin.Y.RawValue>>8)+260*256;
        Console.WriteLine($"{t} {x} {y} {item.Velocity.Y.RawValue>>8} {item.Visible} {item.Collected} {player.Health.Floor()} {engine.Freezing} {engine.IsPlayerUpdateHeld(player)} {pool.FreeCount} {item.MarkedToRemove}");
    }
}
"""

FIRST, LAST, SLOT = 1148, 1191, 0x1518
CONTACT = {False: 1176, True: 1160}


def position(w, base):
    return [int.from_bytes(w[base+i:base+i+3], "little") for i in (4, 7)]


def speed(w, address):
    return int.from_bytes(w[address:address+2], "little", signed=True)


def records(build, cases):
    yield from documents(build, SOURCES, revision=B2)
    for jump, (_, inputs) in cases.items():
        yield " ".join(map(str, [CONTACT[jump], *inputs[FIRST-1:LAST]]))
    for _ in ("post", "previous"):
        for jump, (frames, _) in cases.items():
            yield " ".join(str(frames[1138][SLOT+i]) for i in (4, 7, 28, 29, 43))
            for t in range(1140, CONTACT[jump]+7):
                xy = position(frames[t], 0x09D8) + position(frames[t-1], 0x09D8)
                yield " ".join(map(str, xy))


def compare(build, cases):
    return run_control(build, PROGRAM, records(build, cases), x2_gameplay=True, x2_enemies=True)


def check_player(test, lines, jump, frames):
    pickup = CONTACT[jump]
    x, y = position(frames[FIRST-1], 0x09D8)
    run, control = ({t: next(lines).split() for t in range(FIRST, LAST+1)} for _ in range(2))
    for t, row in run.items():
        at = t-pickup
        w = frames[t]
        tag = jump, t
        observed = position(w, 0x09D8)
        test.assertEqual(int(row[0]), t)
        test.assertEqual(list(map(int, row[2:6])),
                         [observed[0]-x, observed[1]-y, speed(w, 0x09F2), -speed(w, 0x09F4)], tag)
        test.assertEqual(row[9:], list(map(str, [w[0x09FF], 1 <= at <= 5, bool(w[0x1F29]),
                                               0 <= at <= 4, at == 5])), tag)
        test.assertEqual(control[t][9:], ["27", "False", "False", "False", "False"], tag)
        if t < pickup:
            test.assertEqual(row, control[t], tag)
        expected_pose = [w[0x09EF] & 127]*2+[w[0x09EB]]
        if t == FIRST:
            # Isolated stand starts without the prior room's presentation history.
            test.assertEqual(expected_pose, [0, 0, 1] if jump else [1, 1, 4])
            expected_pose = [255, 255, 255] if jump else [0, 0, 255]
        test.assertEqual(list(map(int, row[6:9])), expected_pose, tag)
        if 0 <= at <= 8:
            test.assertEqual(row[1], "GOING_UP" if jump else "WALK")
            test.assertEqual(row[1:9], control[max(pickup, t-5)][1:9], tag)
    test.assertNotEqual(run[pickup+1][2:4], control[pickup+1][2:4])
    test.assertEqual(run[pickup+6][1:9], control[pickup+1][1:9])


def check_drop(test, lines, jump, frames):
    test.assertEqual(next(lines), f"item {jump} {SLOT} True {128*256} {122*256+74}")
    pickup = CONTACT[jump]
    test.assertEqual([frames[1138][SLOT+i] for i in (0, 4, 7, 28, 29, 43)], [0, 0, 74, 201, 255, 4])
    test.assertEqual((frames[pickup][SLOT+10], frames[pickup][SLOT+39]), (2, 8))
    for t in range(1140, pickup+7):
        w, at = frames[t], t-pickup
        row = next(lines).split()
        test.assertEqual(list(map(int, row[:4])), [t, *position(w, SLOT), -speed(w, SLOT+28)], (jump, t))
        test.assertEqual(row[4:], list(map(str, [t != 1141 and at <= 0, at >= 0, w[0x09FF], bool(w[0x1F29]),
                                                at == 5, 15 if w[SLOT] else 16, at == 6])), (jump, t))


def check_previous(test, lines, jump, frames):
    """Feed the preceding player position but preserve the regular item update order."""
    if not jump:
        return check_drop(test, lines, jump, frames)
    test.assertEqual(next(lines), f"item True {SLOT} True {128*256} {122*256+74}")
    for t in range(1140, 1167):
        row = next(lines).split()
        if t <= 1160:
            coords = [*position(frames[t], SLOT), -speed(frames[t], SLOT+28)]
        else:
            coords = [742144, 94198, 330]
        test.assertEqual(list(map(int, row[:4])), [t, *coords], t)
        test.assertEqual(row[4:], list(map(str, [t != 1141 and t <= 1161, t >= 1161, 27 + int(t >= 1165),
                                                1161 <= t < 1166, t == 1166, 15, False])), t)


@unittest.skipUnless(os.getenv("XSHARP_TEST_B2_BUILD") and os.getenv("XSHARP_TEST_X2_REFILL"),
                     "Set XSHARP_TEST_B2_BUILD and XSHARP_TEST_X2_REFILL")
class MothRefill(unittest.TestCase):
    def test_two_recorded_approaches_and_compiled_no_pickup_controls(self):
        from linux_x2_moth_refill import collect, pads
        from linux_x2_pararoid_order import block

        root = Path(os.environ["XSHARP_TEST_X2_REFILL"])
        cases = {}
        for jump in (False, True):
            low = collect(root/("b99jump" if jump else "b99walk"), jump)[0]
            cases[jump] = {t: block(low, t) for t in range(1138, LAST+1)}, pads(jump)
        outputs = iter(compare(Path(os.environ["XSHARP_TEST_B2_BUILD"]), cases))
        for check in (check_player, check_drop, check_previous):
            for jump, (frames, _) in cases.items():
                check(self, outputs, jump, frames)
        self.assertIsNone(next(outputs, None))


if __name__ == "__main__":
    unittest.main()

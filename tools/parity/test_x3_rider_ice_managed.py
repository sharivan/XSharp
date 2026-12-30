"""R27 / B175. Compare the mounted rear pellet against the b278f85d engine."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x3_rider_ice import CASES, EDGES


DIRECTORY = os.environ.get("XSHARP_TEST_X3_RIDER_B2_MANAGED")


def run(records):
    from managed_clock_control import run_control

    directory = Path(DIRECTORY).expanduser().resolve(strict=True)
    program = r"""
using XSharp.Engine.Collision;
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Engine.Players;
using XSharp.Engine.Games;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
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
    int[] argsIn = line.Split(' ').Select(int.Parse).ToArray();
    int jump = argsIn[0], impact = argsIn[1], x = argsIn[2], lastEdge = argsIn[3];
    using var suite = (IDisposable)Activator.CreateInstance(type)!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
    object? Call(string method, params object[] args) => type.GetMethod(method, instance)!.Invoke(suite, args);
    engine.PlayerProfile = PlayerProfile.X3;
    engine.UpdatePlayerPhysicsBeforeActors = true;
    engine.Camera.Size = (256,224);
    engine.Camera.LeftTop = (0,0);
    var player = (Player)Call("PrepareDrillReceiver", typeof(SnowRider), SnowRider.Data,
        new[] { typeof(SnowRiderPellet), typeof(SnowRiderFragment), typeof(SnesObjectPoolController) })!;
    Call("Set", "mmx", DispatchProxy.Create<IRomLevelRuntime, Level>());
    player.ApplyConsolePhysics(engine.PlayerPhysics);
    var tick = player.GetType().GetMethod("Tick", instance)!;
    player.GetType().GetMethod("ClearFloorContact", instance)!.Invoke(player, null);
    for (int i = 0; i < 256; i += 16)
        engine.World.ForegroundLayout.AddMap((i,128), CollisionData.SOLID);
    engine.UseOriginalObjectSlots = true;
    player.Origin = (x,110.5);
    var rider = engine.Entities.Create<SnowRider>(new { Origin = new Vector(176,110) }).Target;
    rider.Spawn();
    rider.CreateResources();
    rider.NotifySpawn();
    rider.PostSpawn();
    // Hold the shooter at marker 91's first stop in local coordinates.
    rider.Origin = (63.5,110);
    SnowRiderPellet? pellet = null;
    void Dump(int t, string stage)
    {
        if (player.Health.Floor() != 16 || player.Velocity.X != 0)
            throw new InvalidOperationException("Unexpected displacement or damage");
        int Raw(FixedSingle v) => v.RawValue >> 8;
        string motion = $"{Raw(player.Origin.X)} {Raw(player.Origin.Y)} {-Raw(player.Velocity.Y)} {player.State} {player.Landed} {player.EncounterHeld}";
        string proj = pellet == null ? "" : $"{Raw(pellet.Origin.X)} {Raw(pellet.Origin.Y)} {Raw(pellet.Velocity.Y)} {pellet.IceTimer} {pellet.IcePresses} {rider.ActiveIce?.Target == pellet}";
        Console.WriteLine($"{jump} {lastEdge} {t} {stage} {motion} {proj}");
    }
    for (int t = 16; t <= impact + (lastEdge == 30 ? 32 : 30); t++)
    {
        int dt = t-impact;
        var key = t >= jump ? Keys.JUMP : Keys.NONE;
        if (dt >= 16 && dt <= lastEdge && dt % 2 == 0) key |= Keys.UP;
        tick.Invoke(player, new object[] { key,true });
        if (t==49)
        {
            typeof(SnowRider).GetMethod("Fire",instance)!.Invoke(rider,new object[] { player.Origin });
            pellet = engine.Entities.OfType<SnowRiderPellet>().Single();
            pellet.CreateResources();
            pellet.NotifySpawn();
            pellet.PostSpawn();
            if (pellet.Launcher?.Target != rider || !pellet.Alive)
                throw new InvalidOperationException("Missing launcher");
            Dump(t, "spawn");
        }
        if (t>49)
        {
            pellet!.PreThink();
            if (dt==0) Dump(t, "flight");
            pellet.DoFrame();
            pellet.PostThink();
        }
        Dump(t, "end");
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
    return run_control(directory, program, [str(directory), *records], x3_enemies=True)


def truth(value):
    return {"True": True, "False": False}[value]


@unittest.skipUnless(DIRECTORY, "Requires private X3 b278f85d assemblies with SnowRider sequences")
class RiderIceManagedTests(unittest.TestCase):
    def test_first_contact_wait_gravity_attachment_and_escape(self):
        controls = [(case, 30) for case in CASES] + [(CASES[1], 28)]
        records = [f"{case.jump or 999} {case.hit} {case.x - 4992} {last}" for case, last in controls]
        rows = {}
        for line in run(records):
            jump, last, tick, stage, *values = line.split()
            key = int(jump), int(last), int(tick), stage
            self.assertNotIn(key, rows)
            rows[key] = values
        for case, last in controls:
            with self.subTest(phase=case.phase, last_edge=last):
                self.compare(rows, case, last)
        self.assertFalse(rows)

    def compare(self, rows, case, last):
        def read(tick, stage="end"):
            values = rows.pop((case.jump or 999, last, tick, stage))
            player = (int(values[0]) + 4992 * 256, int(values[1]) + 800 * 256, int(values[2]),
                      values[3], truth(values[4]), truth(values[5]))
            if tick < 49:
                self.assertEqual(len(values), 6)
                return player, None
            x, y, vy, timer, count, owner = values[6:]
            pellet = (int(x) + 4992 * 256, int(y) + 800 * 256, -int(vy),
                      int(timer), int(count), truth(owner))
            return player, pellet

        def flight(tick):
            n = tick - 49
            return ((5087 + 2 * n) * 256, 902 * 256 - 1024 * n + 32 * n * (n + 1),
                    1024 - 64 * n, 0, 0, False)

        self.assertEqual(read(49, "spawn")[1], flight(49))
        for tick in range(16, case.hit):
            state, pellet = read(tick)
            self.assertFalse(state[-1])
            if tick >= 49:
                self.assertEqual(pellet, flight(tick))
        x = case.x * 256
        action = {0: "STAND", 6: "GOING_UP", 8: "FALL"}[case.action]
        before, shot = read(case.hit, "flight")
        self.assertEqual(before, (x, case.y, case.vy, action, not case.floor, False))
        self.assertEqual(shot, flight(case.hit))
        held_action = action if case.floor else "STAND"
        for k in range(31):
            state, pellet = read(case.hit + k)
            cleared = k == 30 and last == 30
            self.assertEqual(state, (x, case.y, 0, held_action, not case.floor, not cleared))
            xy = shot[:2] if k == 0 else (x, (case.y // 256 - 1) * 256)
            count = sum(edge <= min(k, last) for edge in EDGES)
            timer = 30 - k
            if k == 30:
                timer, count = (-2, 8) if cleared else (30, 0)
            self.assertEqual(pellet, (*xy, 0, timer, count, not cleared))
        if last == 30:
            for k in (1, 2):
                state, pellet = read(case.hit + 30 + k)
                delta = 32 * k * (k + 1) if case.floor else 0
                self.assertEqual(state[:3], (x, case.y + delta, -64 * k if case.floor else 0))
                self.assertFalse(state[-1])
                self.assertEqual(pellet[3:], (-3, 8, False))


if __name__ == "__main__":
    unittest.main()

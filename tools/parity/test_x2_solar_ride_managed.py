"""B92. Replay X2 USA pre-actor positions through a compiled Sole Solar contact pass.

The b278f85d private test build excludes X3GravityWellLightTests.cs (CS0103).
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from managed_clock_control import run_control
from managed_field_symbols import documents
from test_x2_solar_attachments_managed import B2, HEAD, SOURCES
from test_x2_solar_ride import cases


PROGRAM = HEAD + r"""
int jobs = int.Parse(Console.ReadLine());
for (int job=0; job<jobs; job++)
{
    int x = int.Parse(Console.ReadLine());
    int n = int.Parse(Console.ReadLine());
    bool muted = Console.ReadLine()=="0";
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine",instance).GetValue(fixture);
    suite.GetMethod("Prepare",instance).Invoke(fixture,[typeof(SoleSolar)]);
    suite.GetMethod("PrepareEnemyExplosion",instance).Invoke(fixture,null);
    suite.GetMethod("Set",instance).Invoke(fixture,["precachedSoundsByName",new Dictionary<string,int>{{"X Hurt",0}}]);
    engine.Camera.SetOrigin(new Vector(100,116),false);
    engine.PlayerPhysics=PlayerPhysicsProfile.FromName("x2");
    var player = (Player)suite.GetMethod("Target",instance).Invoke(fixture,null);
    player.ApplyConsolePhysics(engine.PlayerPhysics);
    player.Origin = (164,36);
    var body = (SoleSolar)suite.GetMethod("Spawn",instance).Invoke(fixture,[typeof(SoleSolar)]);
    step.Invoke(null,[body,81]);
    if (muted) body.ContactDamage=0;
    int starts=0,hits=0,writes=0;
    body.StartTouchEvent+=(sender,target)=>{if(ReferenceEquals(player,target))starts++;};
    body.TouchingEvent+=(sender,target)=>{if(ReferenceEquals(player,target))hits++;};
    player.Health=16;
    player.HealthChangedEvent+=(sender,hp)=>writes++;
    var box = body.Hitbox;
    Console.WriteLine($"box {x} {body.CollisionData} {body.ContactDamage.Floor()} {box.Left.Floor()+932} {box.Top.Floor()+804} {box.Right.Floor()+932} {box.Bottom.Floor()+804}");
    for (int t=82; t<82+n; t++)
    {
        int y = int.Parse(Console.ReadLine());
        player.Origin = new Vector(x-932, FixedSingle.FromSubpixels(y-804*256));
        if (t==82) player.CheckTouchingEntities=true;
        step.Invoke(null,[body,1]);
        int postY = (player.Origin.Y.RawValue >> 8)+804*256;
        Console.WriteLine($"{x} {body.ControllerAge} {postY} {body.Origin.Y.Floor()+804} {body.Phase} {starts} {hits} {writes} {player.Health.Floor()} {player.TakingDamage}");
    }
    if (n>19)
    {
        var shot = engine.Entities.OfType<XSharp.Enemies.Common.EnemyShot>().Single();
        Console.WriteLine($"shot {shot.Origin.X.Floor()+932} {shot.Origin.Y.Floor()+804} {shot.ContactDamage.Floor()}");
    }
}
"""


def trials(rows):
    for x, samples in rows.items():
        yield x, samples[:19], 2
    yield 1035, rows[1035], 0


def replay(build, rows):
    jobs = list(trials(rows))

    def source():
        yield from documents(build, SOURCES+("XSharpShared/Math/Fixed/Geometry/Box.cs",), revision=B2)
        yield str(len(jobs))
        for x, ticks, damage in jobs:
            yield from map(str, (x, len(ticks), damage))
            yield from (str(tick.entry) for tick in ticks)

    return run_control(build, PROGRAM, source(), x2_gameplay=True, x2_enemies=True)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2") and os.getenv("XSHARP_TEST_B2_BUILD"),
                     "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_B2_BUILD for the b278f85d control")
class CompiledRider(unittest.TestCase):
    def test_contact_pass_floor_and_tracking(self):
        rows = cases(load_game("X2"))
        lines = iter(replay(Path(os.environ["XSHARP_TEST_B2_BUILD"]), rows))
        for x, samples, damage in trials(rows):
            self.assertEqual(next(lines), f"box {x} NONE {damage} 1020 818 1041 846")
            inside = 1015 <= x <= 1046
            for tick in samples:
                t = tick.t
                body_y = 840+min(12, max(0, t-172))
                starts = int(inside and t >= 96)
                hits = max(0, t-96) if inside else 0
                loss = damage if hits else 0
                writes = int(loss > 0)
                phase = ("Open" if t < 142 else "Charging" if t < 185 else "Aligning" if t == 185
                         else "Beam" if t < 206 else "Recovering")
                self.assertEqual(next(lines), f"{x} {t} {tick.entry} {body_y} {phase} "
                                 f"{starts} {hits} {writes} {16-loss} {bool(loss)}")
                self.assertEqual(tick.damage, 0)
                if t == 98:
                    self.assertEqual(tick.entry-tick.after, 512 if 1014 <= x <= 1048 else 0)
                if not damage:
                    self.assertEqual(tick.body-body_y, min(30, max(0, t-142)))
            if not damage:
                self.assertEqual(next(lines), "shot 1040 847 5")
        self.assertIsNone(next(lines, None))


if __name__ == "__main__":
    unittest.main()

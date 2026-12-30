"""B186. Isolate the unsupported scripted WALK branch in b278f85d.

The private build omitted X3GravityWellLightTests.cs after CS0103.
"""
import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
from test_x3_volt_upper import B2
from managed_field_symbols import SYMBOL_CHECK,documents
from managed_clock_control import run_control
import os
PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var fixture = tests.GetType("XSharp.Tests.LadderGapPhysicsTests",true);
foreach(bool scripted in new[]{true,false})
foreach(bool locked in new[]{true,false})
{
    using var suite=(IDisposable)Activator.CreateInstance(fixture);
    var player=(Player)fixture.GetMethod("CapturePlayer",instance).Invoke(suite,null);
    var engine=(BaseEngine)fixture.GetField("engine",instance).GetValue(suite);
    object Call(string key, params object[] args) => player.GetType().GetMethod(key,instance).Invoke(player,args);
    player.ApplyConsolePhysics(PlayerPhysicsProfile.MegaManX3);
    engine.PlayerProfile=PlayerProfile.X3;
    engine.PlayerBuster=BusterProfile.X3;
    player.Origin=new Vector(FixedSingle.FromSubpixels(1128016)-4288,111);
    player.Direction=Direction.RIGHT;
    Call("Walk",Direction.RIGHT,false);
    player.InputLocked=player.Invincible=locked;
    if(scripted)
    {
        player.WalkTo((313,111),null);
    }
    Call("ClearFloorContact");
    player.PushKeys(Keys.RIGHT);
    player.PushKeys(Keys.RIGHT);
    var start=player.Origin;
    for(int t=1656;t<=1660;t++)
    {
        if(t>1656) Call("Tick",Keys.RIGHT,true);
        var pos=player.Origin-start;
        Console.WriteLine($"{scripted} {locked} {t} {player.State} {pos.X.RawValue>>8} {pos.Y.RawValue>>8} {player.Velocity.X.RawValue>>8} {player.Velocity.Y.RawValue>>8} {player.ScriptedWalking} {player.Landed} {player.Falling} {player.CurrentAnimation?.CurrentFrame}");
    }
}
"""
SOURCES = (
    "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Tests/PlayerCaptureTests.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp.Bosses.X3/VoltKurageil.cs",
    "XSharp.Bosses.X3/Controllers/VoltKurageilControl.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs",
)


@unittest.skipUnless(os.getenv("XSHARP_TEST_B2_BUILD"), "Set XSHARP_TEST_B2_BUILD")
class CompiledWalk(unittest.TestCase):
    def test_scripted_state_and_displacement_at_loss_of_contact(self):
        build = Path(os.environ["XSHARP_TEST_B2_BUILD"]).resolve(strict=True)
        actual = run_control(build, PROGRAM, documents(build, SOURCES, revision=B2))
        expected = []
        for scripted in (True,False):
            for locked in (True,False):
                for i in range(5):
                    falling = bool(i and not scripted)
                    state = "FALL" if falling else "WALK"
                    moved = i-int(falling)
                    vx = 0 if locked and not scripted and moved else 376
                    expected.append(f"{scripted} {locked} {1656+i} {state} {moved*vx} "
                                    f"{32*moved*(moved+1)} {vx} {64*moved} "
                                    f"{scripted} False {falling} {i%4}")
        self.assertEqual(actual, expected)


if __name__ == "__main__":
    unittest.main()

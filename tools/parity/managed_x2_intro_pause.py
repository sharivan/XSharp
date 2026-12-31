"""B403. Inspect eligibility on the first visit to eight X2 rematch actors."""
import argparse
from pathlib import Path
from managed_clock_control import run_control
from managed_field_symbols import documents, SYMBOL_CHECK
REV = "12d90e3ea87b48a14846a9298e24379a6834dbf2"
SOURCES = tuple("XSharp.Tests/"+s+".cs" for s in (
    "CommonEnemyIntegrationTests","X2RematchAdmissionTests","X2RematchEncounterTests","X2RematchTransitTests",
    "X2CameraEnemyPoolTests","NativeEventActivationTests","X2CapturePoseTests","LadderGapPhysicsTests"
))+("XSharp/Engine/Entities/Player.cs","XSharp/Engine/BaseEngine.cs","XSharp/Engine/NativePauseMenu.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs","XSharp.Bosses.X2/X2Maverick.cs",
    "XSharp.Bosses.X2/OverdriveOstrich.cs","XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs")
BODIES = ("MorphMoth", "WireSponge", "BubbleCrab", "FlameStag",
          "MagnaCentipede", "CrystalSnail", "OverdriveOstrich", "WheelGator")
SOURCES += tuple(f"XSharp.Bosses.X2/{sub}{body}{tail}.cs" for body in BODIES if body != "OverdriveOstrich"
                 for sub, tail in (("", ""), ("Controllers/", "Control")))
PROGRAM = r"""
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
var fixture = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true)!;
foreach(bool stand in new[]{false,true})
foreach(var (point,id,kind) in new (byte,ushort,Type)[]{
 (8,0x35,typeof(OverdriveOstrich)), (2,0x3B,typeof(MorphMoth)), (3,0x23,typeof(WireSponge)),
 (4,0x1E,typeof(BubbleCrab)), (5,0x38,typeof(FlameStag)), (6,0x34,typeof(MagnaCentipede)),
 (7,0x1D,typeof(CrystalSnail)),(9,0x3C,typeof(WheelGator))})
{
 using var suite=(IDisposable)Activator.CreateInstance(fixture)!;
 object Call(string name,params object[] args)=> fixture.GetMethod(name,instance)!.Invoke(suite,args)!;
 var engine=(BaseEngine)fixture.GetField("engine",instance)!.GetValue(suite)!;
 Call("PrepareX2RematchEncounter",kind);
 var player=(Player)Call("PrepareX2Captive");
 player.GetType().GetMethod("EnableVehicleCollisions",instance)!.Invoke(player,null);
 if (stand) player.SetStandState();
 if (stand!=player.Standing) throw new InvalidDataException("Initial stance");
 player.Origin=(48,100);
 player.Visible=true;
 typeof(Player).GetField("solidContactSides",instance)!.SetValue(player,Direction.DOWN);
 engine.RecordRespawnCheckpoint(engine.Checkpoints[point].Target);
 if (!engine.Content.TryCreate(OriginalGame.X2,id,engine,0,(168,110),out var candidate))
    throw new InvalidDataException("Spawn");
 var boss=(Boss)candidate;
 boss.Spawn();
 Call("FinishSpawn",boss);
 void Print(string step) {
  Console.WriteLine($"{point} {stand} {step} {engine.Boss==boss} {engine.BossIntroducing} {player.InputLocked} {player.CanEnterNativePauseMenu}");
 }
 Print("before");
 fixture.GetMethod("VisitRematchActor",hidden)!.Invoke(null,new object[]{boss});
 Print("after");
 bool saved=player.InputLocked;
 player.InputLocked=false;
 Print("cleared");
 player.InputLocked=saved;
 Print("restored");
 engine.FinishBossEncounter(boss);
 Print("finish");
}
"""


def expected(point, standing):
    """Boss ownership, introduction, movement hold and player pause predicate."""
    if point not in range(2, 10) or type(standing) is not bool:
        raise ValueError("Expected rematch checkpoint 2..9 and a Boolean stance")
    locked = point != 5 or standing
    free = (False, False, False, True)
    admission = (True, True, locked, not locked)
    return dict(before=free, after=admission, cleared=(True, True, False, True),
                restored=admission, finish=free)


def compare(lines):
    actual = {}
    for row in lines:
        fields = row.split()
        if len(fields) != 7 or any(value not in ("True", "False") for value in (fields[1], *fields[3:])):
            raise ValueError("Malformed admission record")
        point, stand, phase = int(fields[0]), fields[1] == "True", fields[2]
        if (point, stand, phase) in actual:
            raise ValueError("Duplicate admission record")
        actual[point, stand, phase] = tuple(value == "True" for value in fields[3:])
    reference = {(point, stand, stage): result for point in range(2, 10) for stand in (False, True)
                 for stage, result in expected(point, stand).items()}
    if actual != reference:
        raise ValueError("Missing or different rematch state")
    return len(actual)


def run(folder):
    folder = folder.resolve(strict=True)
    return compare(run_control(folder, PROGRAM, documents(folder, SOURCES, revision=REV), x2_bosses=True))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("build", type=Path)
    print("Verified", run(parser.parse_args().build), "player admission records.")

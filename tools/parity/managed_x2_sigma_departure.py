"""B406. Verify the X2 rematch departure and the selector on a pinned local .NET test build."""
from hashlib import sha256
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import documents, source_bytes, SYMBOL_CHECK
from native_x1_factory_chute import check
from native_x2_sigma_hub import REVISION


BUILD = "ce0f310a6cdcdf87e155493f6df2f85840e8997f"
SOURCES = tuple("XSharp.Tests/" + name + ".cs" for name in (
    "LadderGapPhysicsTests", "BossVictoryTests", "CommandDashTests", "X2VictoryTimingTests", "X2RematchExitTests"
)) + tuple("XSharp/Engine/" + name + ".cs" for name in (
    "BaseEngine", "X2RematchProgress", "StageProgress", "Entities/Player", "Entities/PlayerX2Victory",
    "Entities/Camera", "Entities/Entity", "Entities/Sprite", "Entities/EntityFactory", "Games/GameManager",
    "Players/X2CapsulePlayerAnimation", "Levels/LevelDefinition", "FadingControl", "Entities/Objects/X2RematchExit"
)) + ("XSharpShared/Engine/MegaManX2PhysicsProfile.cs", "XSharpShared/Engine/PlayerPhysicsProfile.cs"
) + tuple("XSharp.Gameplay.X2/" + name + ".cs" for name in (
    "X2StageCampaign", "X2StageSelectControl", "X2StageSelectControl.Markers",
    "X2StageSelectControl.Presentation", "X2StageSelectMap"
))
PLAYER = "XSharp/Engine/Entities/Player.cs"
CHANGED = {PLAYER: (
    "7a2a8236fd2e599d4e4bb4ed8aa9662a6b562e7e13910d4eb54e578ae6b75db1",
    "0cb84a4adcc66f4cace28fd3d992bc05f5a60f8e90e666492b7e98a0beb09944",
)}


def check_sources():
    changes = {}
    for path in SOURCES:
        before, after = (sha256(source_bytes(path, revision=r)).hexdigest() for r in (BUILD, REVISION))
        if before != after:
            changes[path] = before, after
    check(changes == CHANGED, "Unexpected change between host build and field revision")


PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Gameplay.X2;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var suite=tests.GetType("XSharp.Tests.LadderGapPhysicsTests",true);
foreach (var mode in new[]{"normal","short"})
{
    using var fixture=(IDisposable)Activator.CreateInstance(suite);
    var engine=(BaseEngine)suite.GetField("engine",instance).GetValue(fixture);
    foreach (string name in new[] {"Victory", "PreTeleporting"})
        engine.GetSpriteSheetByName("X").AddFrameSquence(name)
            .AddFrame(new Box(0,0,32,34), Consts.HITBOX,4);
    var room=suite.GetMethod("PrepareX2VictoryRoom",instance).Invoke(fixture,new object[]{(ushort)12});
    var player=(Player)room.GetType().GetField("Item1").GetValue(room);
    var stage=new LevelDefinition("fortress",()=>Stream.Null);
    var manager=new WatchCampaign(stage);
    manager.Context.NativeStageVariant=3;
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager),instance).SetValue(engine,manager);
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelDefinition),instance).SetValue(engine,stage);
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl),instance).SetValue(engine,new FadingControl());
    player.Visible=true;
    engine.Camera.Top=player.Origin.Y.Floor()-159;
    int calls=0;
    engine.NativeMusicRequested+=(game,id)=> { if(game==OriginalGame.X2) calls++; };
    engine.FinishX2Rematches(player);
    if(mode=="short") player.X2VictoryBypass=true;
    var tick=player.GetType().GetMethod("Tick",instance);
    var phase=typeof(Player).GetField("x2VictoryPhase",instance);
    var delay=typeof(Player).GetField("x2VictoryDelay",instance);
    var start=player.Origin.Y;
    for(int i=0;i<430;i++)
    {
        if(i>0) tick.Invoke(player,new object[]{Keys.NONE,true});
        string now=phase.GetValue(player).ToString();
        var pos=(start-player.Origin.Y).RawValue>>8;
        Console.WriteLine($"{mode} {i} {now} {delay.GetValue(player)} {player.VictoryTimer} {calls} {pos} {player.Visible} {player.X2VictoryBypass} {manager.Context.NativeStageVariant} {manager.Context.CompletedStages.Contains(stage.Id)} {manager.Context.DefeatedMavericks.Count} {engine.Camera.Top.Floor()} {start.Floor()} {player.HasFloorContact}");
        if(now=="Fade")
        {
            for(int j=1;j<=61;j++)
            {
                engine.FadingControl.DoFrame();
                if(manager.Done != (j==61))throw new InvalidDataException("Wrong campaign callback");
            }
            Console.WriteLine($"callback {mode} {i} {manager.Done} {engine.FadingControl.FadingTick} {manager.Context.NativeStageVariant}");
            break;
        }
    }
}
foreach(var (variant,gate) in new[] {(4,1),(3,1),(4,0)})
{
    var route=new X2StageSelectRoute((byte)gate,63,255,(byte)variant,0,default,12);
    var select=new X2StageSelectControl(route);
    int presses=0;
    int exit=0;
    for(int i=0;i<800 && select.Handoff is null;i++)
    {
        if(select.PendingWork is {} work) select.CompleteWork(work);
        else
        {
            bool confirm=select.Mode==0 && select.Phase==10;
            if(confirm)presses++;
            if(select.Mode==0 && select.Phase==12)exit++;
            select.Advance(confirm?Keys.START:Keys.NONE);
        }
    }
    var result=select.Handoff.Value;
    Console.WriteLine($"selector {variant} {gate} {presses} {exit} {result.Stage} {result.Checkpoint} {result.SavedCursor} {result.BypassPresentation}");
}
public sealed class WatchCampaign : CampaignGameManager
{
    public bool Done {get;private set;}
    public WatchCampaign(LevelDefinition stage) : base("fortress",[stage],stage.Id) { SourceGame=OriginalGame.X2; }
    public override void OnPlayerTeleportCompleted(BaseEngine engine) => Done=true;
}
"""


def visits(mode):
    """Rebuild every observed Player.Tick line using transition visits and integer counters."""
    bypass = mode == "short"
    expiry = 36 if bypass else 300
    depart = expiry if bypass else expiry + 58
    rise, gone = depart + 8, depart + 29
    for i in range(gone+2):
        if i <= 3:
            phase = ("Request", "Initialize", "Grounded", "Command")[i]
        elif i < expiry:
            phase = "Wait"
        elif i < depart:
            phase = "Pose"
        elif i < rise:
            phase = "Depart"
        elif i < gone:
            phase = "Rise"
        else:
            phase = "Gone" if i == gone else "Fade"
        delay = 0
        if 3 <= i < expiry:
            delay = expiry - max(i, 4)
        elif depart <= i < rise:
            delay = rise - i
        timer = 480 - min(i, gone)
        calls = int(i >= 4 and not bypass)
        displacement = 2726 * min(21, max(0, i - rise))
        yield (f"{mode} {i} {phase} {delay} {timer} {calls} {displacement} {i < gone} {bypass} "
               f"4 True 0 16 175 {i < rise}")
    yield f"callback {mode} {gone+1} True 61 4"


def expected():
    return [*visits("normal"), *visits("short"),
            "selector 4 1 1 47 5 0 63 True",
            "selector 3 1 1 47 12 0 63 True",
            "selector 4 0 0 0 0 0 63 True"]


def digest(lines):
    return sha256(("\n".join(lines) + "\n").encode("ascii")).hexdigest()


def verify(directory):
    check_sources()
    path = Path(directory).expanduser().resolve(strict=True)
    rows = documents(path, SOURCES, revision=BUILD)
    actual = list(run_control(path, PROGRAM, rows, x2_gameplay=True))
    wanted = expected()
    check(len(actual) == len(wanted), "Wrong departure control record count")
    for i, (a, b) in enumerate(zip(actual, wanted)):
        check(a == b, f"Row {i} expected {b!r}, observed {a!r}")
    return digest(actual)

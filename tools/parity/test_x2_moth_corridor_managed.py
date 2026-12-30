"""B166. Run the packaged lock through the .NET 9 observer and door handoff."""
from io import BytesIO
import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes

CA = "ca446c283199bf107b5a92f8aff9a1259dec39bd"
B2 = "b278f85d130287be3f85d863e2b8356148211937"
PACKAGE = "XSharp.LevelSandbox/Assets/Levels/X2/01.xlevel"
SOURCES = (
    "XSharp.Tests/CameraConstraintObserverTests.cs",
    "XSharp.Tests/X3CameraLockStreamingTests.cs",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp.Gameplay.X2/CameraBoundsController.cs",
    "XSharp/Engine/Entities/NativeCameraBoundsController.cs",
    "XSharp/Engine/Entities/NativeCameraBoundsControl.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/Entities/Objects/BossDoor.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/Camera.cs",
    "XSharp/Engine/Entities/Triggers/CameraLockTrigger.cs",
)
# Fixed player coordinates. The last value specifies an independent host control.
CASES = (
    (4992, 1919, 0), (4992, 1920, 0),
    (4975, 1967, 0), (4976, 1967, 0),
    (5007, 1967, 0), (5008, 1967, 0),
    (5104, 1967, 0),  # Stale right edge, no door
    (4224, 1888, 0),  # Ordinary wider request
    (5104, 1967, 1),  # Destination already installed
    (4992, 1967, 2),  # Door supersedes the pending lock
    (4992, 1967, 3),  # No active policy
    (5104, 1967, 4),  # Standard X2 crossing
    (5104, 1967, 5),  # Synthetic trigger hold
)


def records(build, revision):
    yield from documents(build, SOURCES, revision=revision)
    with ZipFile(BytesIO(source_bytes(PACKAGE, revision=revision))) as z:
        entities = json.loads(z.read("entities/entities.json"))
        events = json.loads(z.read("events/native.json"))
    types = {"logic_camera_group", "trigger_camera_lock",
             "trigger_background_scroll", "trigger_change_dynamic_property"}
    yield json.dumps([e for e in entities if e["ClassName"] in types])
    yield json.dumps(events)
    door = entities[138]
    if (door["ClassName"], door["Properties"]["secondDoor"], events[157]["subtype"]) != ("boss_door", True, 129):
        raise ValueError("Expected the second standard door")
    yield str(int(door["Properties"]["origin"]["x"]))
    for slot in (1, 0):
        for i, (x, y, mode) in enumerate(CASES):
            yield f"{i} {slot} {x} {y} {mode}"


PROGRAM = r"""
#nullable disable
using System.Runtime.CompilerServices;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var type = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
var host = tests.GetType("XSharp.Tests.CameraConstraintObserverTests",true);
using var data = JsonDocument.Parse(Console.ReadLine());
using var native = JsonDocument.Parse(Console.ReadLine());
var entries = data.RootElement.EnumerateArray().ToArray();
int doorX=int.Parse(Console.ReadLine());
while(Console.ReadLine() is string line)
{
    int[] v=Array.ConvertAll(line.Split(' '),int.Parse);
    int x=v[2], y=v[3], mode=v[4];
    int left=x==4224?4096:mode==1?5120:4864, top=1792;
    var initial = new X2CameraLimits(x==4224?3328:left,left,top,top);
    using var observer=(IDisposable)Activator.CreateInstance(host);
    var engine=(BaseEngine)host.GetField("engine", instance).GetValue(observer);
    var suite=RuntimeHelpers.GetUninitializedObject(type);
    type.GetField("engine",instance).SetValue(suite,engine);
    void Call(string name,params object[] args)=>type.GetMethod(name,instance).Invoke(suite,args);
    typeof(BaseEngine).GetProperty("RNG").SetValue(engine,new RNG(1));
    Call("Set","spawnedEntities",new EntitySet<Entity>());
    Call("Set","removedEntities",new EntitySet<Entity>());
    var policy=(NativeCameraBoundsController)host.GetMethod("CreatePolicy",instance).Invoke(observer,[initial,initial,false]);
    var camera=engine.Camera;
    var player=engine.Player;
    typeof(BaseEngine).GetProperty("World").SetValue(engine,new World(8,21));
    Call("PrepareCameraLocks",entries,native.RootElement,"X2",v[1]!=0);
    Call("Set","partition",new Partition<Entity>(new Box(0,0,8192,4096),16,16));
    Call("Set","cameraConstraints",new List<Vector>());
    if(engine.CurrentGame!=OriginalGame.X2 || engine.World.ForegroundLayout.Width!=5376)
        throw new InvalidOperationException("Expected X2 corridor");
    engine.CameraConstraintsBox=new Box(initial.MinX,top,left+256-initial.MinX,224);
    var alive=(EntitySet<Entity>)engine.AliveEntities;
    var precache=(Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",instance).GetValue(engine);
    precache[typeof(Recorder).AssemblyQualifiedName]=new PrecacheAction(typeof(Recorder)){Called=true};
    var capture=engine.Entities.Create<Recorder>().Target;
    capture.Alive=true;
    alive.Add(capture);
    policy.Alive=true;
    if(mode!=3) alive.Add(policy);
    player.Alive=true;
    player.CheckTouchingEntities=true;
    player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
    engine.PlayerProfile=PlayerProfile.X2;
    player.Origin=(x,y);
    player.UpdatePartition(true);
    camera.SetOrigin(left+128,top+128,false);
    var scanner=engine.Entities.OfType<CameraEventSpawner>().Single();
    var locks=engine.Entities.OfType<CameraLockTrigger>().ToArray();
    int contacts=0;
    foreach(var r in locks)
        r.ApplyLimitsEvent+=(_,actor)=>{ if(actor==player) contacts++; };
    scanner.OnCameraUpdated();
    engine.BeginEntityUpdateFrame();
    policy.BeforePlayerUpdate(player);
    // Start a standard crossing, then repeat with the explicit camera-trigger hold.
    if(mode>=4)
    {
        var door=new BossDoor { Origin=(doorX,1959) };
        camera.FocusOn=null;
        camera.NoConstraints=true;
        player.StartBossDoorCrossing(mode==5 || door.SinglePanel);
        door.LockDestination(camera);
        capture.Last=default;
        capture.World=default;
    }
    foreach(var r in locks.Where(r=>r.Spawning).OrderBy(r=>r.CameraEventSlotAddress))
    {
        engine.spawnedEntities.Remove(r);
        Call("FinishSpawn",r);
    }
    foreach(var r in locks.Where(r=>r.Alive).OrderBy(r=>r.CameraEventSlotAddress))
    {
        r.PreThink();
        r.DoFrame();
    }
    string Pair(X2CameraLimits b)=>$"{b.MinX} {b.MaxX}";
    string BoxX(Box b)=>$"{b.Left.Floor()} {b.Right.Floor()}";
    string Pre()=> $"{BoxX(engine.CameraConstraintsBox)} {BoxX(policy.RequestedSceneBounds.Value)} {Pair(policy.RequestedBounds)} {Pair(policy.EffectiveBounds)}";
    var q=capture.Last;
    string a=$"{v[0]} {v[1]} {contacts} {(int)q.ChangedEdges} {q.Left.Floor()} {q.Right.Floor()} {BoxX(capture.World)} {Pre()}";
    // Advance only the door's boundary handoff. No simulation of the scroll duration.
    if(mode==2 || mode>=4)
    {
        camera.FocusOn=null;
        camera.NoConstraints=true;
        var door=new BossDoor { Origin=(doorX,1959) };
        if(mode==2) door.LockDestination(camera);
        camera.SetOrigin((5120+128,top+128),false);
        if(mode>=4) player.StopBossDoorCrossing();
        player.Origin=(5148,1967);
        policy.CompleteDoorScroll(horizontalScroll:true);
        camera.NoConstraints=false;
        camera.FocusOn=player;
    }
    camera.PostThink();
    int failed=0;
    if(mode!=3)
    {
        try
        {
            policy.OnCameraUpdated();
        }
        catch(ArgumentException e) when(e.ParamName=="limits" && e.Message.StartsWith("Inverted camera limits.") &&
                                        e.StackTrace.Contains("NativeCameraBoundsControl.Request("))
        {
            failed=1;
        }
    }
    string b=$"{failed} {camera.Left.Floor()} {Pre()}";
    if(failed==0 && mode!=3) policy.OnCameraUpdated();
    // Check the published viewport after bypassing the optional observer.
    if(mode==3)
    {
        player.Origin=(5114+FixedSingle.FromSubpixels(177),1967);
        if(!camera.UsesX2HorizontalClip(player)) throw new InvalidOperationException("Missing clip");
        camera.PostThink();
        if(player.Origin.X!=5112+FixedSingle.FromSubpixels(177)) throw new InvalidOperationException("Clip changed");
    }
    Console.WriteLine($"{a} {b} {Pair(policy.EffectiveBounds)}");
}
public sealed class Recorder:Entity, ICameraConstraintRequestObserver
{
    public CameraConstraintRequest Last;
    public Box World;
    protected override Box GetHitbox()=>Box.EMPTY_BOX;
    public void OnCameraConstraintsRequested(Box bounds)=>throw new InvalidOperationException();
    public void OnCameraConstraintsRequested(CameraConstraintRequest request)
    {
        Last=request;
        World=Engine.CameraConstraintsBox;
    }
}
"""


def verify(test, raw):
    # World edges contain the whole viewport. The numerical limits store scroll X.
    corridor, door = (4864, 5120), (5120, 5376)
    fixed, arrival = (4864, 4864), (5120, 5120)
    old, wide = (3328, 4096), (4096, 4608)
    existing, extension = (3328, 4352), (4096, 4864)
    test.assertEqual(len(raw), 2*len(CASES))
    for offset, line in enumerate(raw):
        i = offset % len(CASES)
        slots = int(offset < len(CASES))
        with test.subTest(case=i, slots=slots):
            a = tuple(map(int, line.split()))
            test.assertEqual(len(a), 28)
            test.assertEqual(a[:2], (i, slots))
            # Count, edge mask and directed left/right. The observer then
            # records the world box visible to it at notification time.
            if i in (0, 2, 5, 12):
                test.assertEqual(a[2:8], (0,)*6)
            elif i == 6:
                test.assertEqual(a[2:8], (1, 1, *arrival, *corridor))
            elif i == 7:
                test.assertEqual(a[2:8], (1, 3, *extension, *existing))
            elif i in (8, 11):
                test.assertEqual(a[2:8], (1, 1, *door, *door))
            else:
                test.assertEqual(a[2:8], (1, 7, *fixed, *corridor))

            # Before the camera update, check the world, pending scene and
            # old request/effective pairs separately.
            if i == 7:
                before = (*existing, *extension, *old, *old)
            elif i == 8:
                before = (*door, *door, *arrival, *arrival)
            elif i in (11, 12):
                before = (*door, *door, *fixed, *fixed)
            else:
                pending = fixed if i in (1, 3, 4, 9) else arrival if i == 6 else corridor
                before = (*corridor, *pending, *fixed, *fixed)
            test.assertEqual(a[8:16], before)

            # Failure flag, scroll, world, scene, request, effective and
            # effective after another call when a transition was accepted.
            if i == 7:
                expected = (0, 4096, *existing, *extension, *wide, *old, *wide)
            elif i in (8, 9, 11, 12):
                expected = (0, 5120, *door, *door, *arrival, *arrival, *arrival)
            else:
                expected = (int(i in (1, 3, 4, 6)), 4864, *before, *fixed)
            test.assertEqual(a[16:], expected)


class ManagedCorridor(unittest.TestCase):
    def check(self, variable, revision):
        build = Path(os.environ[variable]).expanduser().resolve(strict=True)
        verify(self, run_control(build, PROGRAM, records(build, revision), x2_gameplay=True))

    @unittest.skipUnless(os.getenv("XSHARP_TEST_CA_BUILD"), "Supply ca446c28 .NET 9 test output")
    def test_ca446c28(self):
        self.check("XSHARP_TEST_CA_BUILD", CA)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_B2_BUILD"), "Supply b278f85d .NET 9 test output")
    def test_b278f85d(self):
        self.check("XSHARP_TEST_B2_BUILD", B2)


if __name__ == "__main__":
    unittest.main()

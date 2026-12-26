"""X1 highway traffic on a repeated camera crossing."""
import json
import sys
from zipfile import ZipFile

import annotated_routines as asm
import native_placements as placements
import native_visit_reports as visits
import test_x1_highway_emitters as cars


DEST = asm.ROOT / "docs/parity/native-traffic-reentry"
FILES = (
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/X1SmallEffectSlots.cs",
    "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/CameraEventSpawner.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs", "XSharp/Engine/Levels/CameraEventScanner.cs",
    "XSharp/Engine/Entities/Camera.cs", "XSharp/Engine/PlayerProfiles.cs", "XSharp/Engine/Players/PlayerProfile.cs",
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs", "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
    "XSharp.Enemies.X1/Module.cs", "XSharp.Enemies.X1/Enemies/Functional/HighwayCar.cs",
    "XSharp.Enemies.X1/Assets/Enemies/HighwayCars.json", "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/NativeEventActivationTests.cs", "XSharp.Tests/ImportedFacingTests.cs",
    "tools/parity/native_probe.py", "tools/parity/native_placements.py",
    "tools/parity/native_camera_preload.py", "tools/parity/native_object_programs.py",
    "tools/parity/test_x1_stage_admission.py", "tools/parity/native_x1_stage_composition.py",
    "tools/parity/test_x1_bank82_successors.py", "tools/parity/test_x1_highway_emitters.py",
    "tools/parity/native_traffic_reentry.py",
)
TRIALS = tuple((d, side, *case) for d, side in ((1, "right"), (-1, "left")) for case in cars.REENTRY)
CASES = tuple(f"traffic_{side}_{name}" for _, side, name, *_ in TRIALS)
FILTER = "FullyQualifiedName~ResearchTrafficReentry"
CS_NAME = "TrafficReentryResearch.cs"


def _cases():
    return "\n".join(f'    [InlineData({d}, "{side}", "{name}", {scan}, {first}, {used})]'
                     for d, side, name, scan, first, used in TRIALS)


FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class TrafficReentryResearch
{
    const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly Type Host = typeof(CommonEnemyIntegrationTests);

    static T Field<T>(string name) =>
        (T)typeof(BaseEngine).GetField(name, Instance)!.GetValue(BaseEngine.Engine)!;

    [Theory]
__CASES__
    public void ResearchTrafficReentry(int direction, string edge, string name, int scan, int first, int used)
    {
        using var host = new CommonEnemyIntegrationTests();
        var engine = BaseEngine.Engine;
        typeof(BaseEngine).GetField("playerProfile", Instance)!.SetValue(engine, PlayerProfile.X1);
        Host.GetMethod("PrepareEventSpawning", Instance)!.Invoke(host, null);
        var player = (Player)Host.GetMethod("Target", Instance)!.Invoke(host, null)!;
        Assert.Same(player, engine.Player);
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        engine.UseOriginalObjectSlots = true;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        // Dummy cells provide animation state only. No texture or render loop.
        Host.GetMethod("PrepareFacingSprite", Instance)!.MakeGenericMethod(typeof(HighwayCar))
            .Invoke(host, ["X1 Highway Cars", "Standard", 2]);
        var sheet = Field<List<SpriteSheet>>("spriteSheets").Last();
        foreach (var model in new[] { "Compact", "Damaged" })
            sheet.AddFrameSquence(model).AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        Field<Dictionary<string, int>>("precachedPalettesByName")["HighwayCarStandard"] = 0;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int i = 0; i < used; ++i) Assert.True(pool.TryAllocate(2000+i, out _));
        var residue = new Vector(FixedSingle.FromSubpixels(144), FixedSingle.FromSubpixels(72));
        if (used < 31)
        {
            Assert.True(pool.TryAllocate(2100, out _));
            pool.Release(2100, residue);
        }

        // Reproduce the authored X1/00 prop_highway_car at event 2.
        const int x = 383;
        int left = direction > 0 ? 96 : 383;
        engine.Camera.SetOrigin(left+128, 384, false);
        player.Origin = (x + scan, 352);
        var car = engine.Entities.Create<HighwayCar>(new { Origin = new Vector(x, 368) }).Target;
        car.Place();
        car.Model = HighwayCarModel.Standard;
        car.SpeedSubpixels = 512;
        car.DrawBehindPlayer = false;
        Assert.True(car.Respawnable && car.SpawnOnNear && car.SpawnOnCameraColumn);
        var observer = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var scanner = (CameraEventScanner)typeof(CameraEventSpawner).GetField("scanner", Instance)!.GetValue(observer)!;
        scanner.Reset((ushort)(left-direction), 256);
        void Scan(int origin)
        {
            engine.Camera.SetOrigin(origin+128, 384, false);
            Assert.Equal(origin, engine.Camera.Left.Floor());
            Assert.Equal(256, engine.Camera.Top.Floor());
            observer.OnCameraUpdated();
        }

        int calls = 0;
        var rows = new List<int[]>();
        void Sample()
        {
            bool held = (car.Spawning || car.Alive) && !car.MarkedToRemove;
            rows.Add([rows.Count, calls, held ? 0x1928 + 32*car.NativeSlot : 0,
                held ? car.Origin.X.RawValue >> 8 : 0, held ? car.Origin.Y.RawValue >> 8 : 0, pool.FreeCount]);
        }

        Scan(left);
        Sample();
        typeof(BaseEngine).GetMethod("CompleteGameplaySpawns", Instance)!.Invoke(engine, null);
        while (car.Alive && !car.MarkedToRemove)
        {
            typeof(Entity).GetMethod("PreThink", Instance)!.Invoke(car, null);
            player.Origin = (x + first, 352);
            typeof(Entity).GetMethod("DoFrame", Instance)!.Invoke(car, null);
            Assert.True(++calls < 250, "Unexpected car lifetime");
            if (name != "expiry") break;
        }
        if (car.MarkedToRemove)
            Host.GetMethod("FinishRemoval", Instance)!.Invoke(host, [car]);
        Sample();
        if (used == 31)
            pool.Release(2030, residue);
        player.Origin = (x - 1, 352);
        Scan(left-direction);
        Sample();
        Scan(left);
        Sample();
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            $"traffic_{edge}_{name}.json"), JsonSerializer.Serialize(rows));
    }
}
""".replace("__CASES__", _cases())


def _placement(image):
    # Fixture inputs must still match both the type 1 record and the
    # authored object. The level archive stays outside the test build.
    row = placements.decode_directory(image, placements.DIRECTORIES["X1"])[0][2][2]
    export = placements.read_events(placements.LEVELS, "X1", 0)[2]
    if row.exported() != export or (row.kind, row.selector, row.parameter, row.x, row.y) != (1, 33, 5, 383, 368):
        raise ValueError("Changed native traffic marker")
    with ZipFile(placements.LEVELS / "X1" / "00.xlevel") as archive:
        objects = json.loads(archive.read("entities/entities.json"))
    cars_here = [r["Properties"] for r in objects if r.get("ClassName") == "prop_highway_car" and
                 r["Properties"].get("origin") == {"x": "383", "y": "368"}]
    if len(cars_here) != 1:
        raise ValueError("Expected one standard traffic marker")
    car = cars_here[0]
    if (car.get("Model") != "Standard" or car.get("SpeedSubpixels") != 512 or car.get("DrawBehindPlayer") is not False
            or car.get("SpawnOnNear") is not True or car.get("Respawnable") is not True):
        raise ValueError("Changed car settings")


def native():
    image = asm.load_game("X1")
    _placement(image)
    try:
        observations = {}
        for key, (d, _, *trial) in zip(CASES, TRIALS):
            rows, claims = cars.car_reentry(image, d, *trial)
            if claims != ([0, 0, 0, 1] if trial[-1] == 31 else [1]*4):
                raise ValueError("Unexpected placement state")
            observations[key] = rows
        return observations
    finally:
        cars._base.cache_clear()


def _verify(rows, used, key):
    visits.require_visits(rows, 4, len(cars.COLUMNS), first=0)
    for t, count, slot, x, y, free in rows:
        occupied = 30 if used == 31 and t >= 2 else used
        if (t == 0 and count != 0) or (t and not 0 <= count < 250) or (t > 1 and count != rows[1][1]):
            raise ValueError(f"Invalid callback count for {key}/{t}")
        if (slot and (slot != 0x1928 + 32*occupied or occupied == 31)) or free != 31 - occupied - bool(slot):
            raise ValueError(f"Wrong effect reservation for {key}/{t}")
        if not (0 <= x < 1 << 24 and 0 <= y < 1 << 24) or (not slot and (x or y)):
            raise ValueError(f"Invalid traffic position for {key}/{t}")


def _differences(a, b):
    return [dict(checkpoint=native[0], values={
        field: [x, y] for field, x, y in zip(cars.COLUMNS, native, managed) if x != y})
        for native, managed in zip(a, b) if native != managed]


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Unexpected scenario list")
    report = {}
    for key, (d, edge, name, scan, first, used) in zip(CASES, TRIALS):
        a, b = samples[key], observations[key]
        for rows in (a, b):
            _verify(rows, used, key)
        left = 96 if d > 0 else 383
        report[key] = dict(edge=edge, control=name, cameraX=[left-d, left, left-d, left], cameraY=256,
                           playerX=[383+scan, 383+first, 382, 382], occupied=used,
                           nativeClaims=[0, 0, 0, 1] if used == 31 else [1]*4,
                           nativeCalls=a[1][1], managedCalls=b[1][1],
                           nativeSlots=[r[2] for r in a], managedSlots=[r[2] for r in b],
                           differences=_differences(a, b))
    return report


def _slot(s):
    return f"${s:04X}" if s else "—"


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    matched = sum(not row["differences"] for row in report.values())
    lines = []
    for key, row in report.items():
        a, b = row["nativeSlots"], row["managedSlots"]
        first = row["differences"][0]["checkpoint"] if row["differences"] else "Match"
        px = row["playerX"]
        lines.append(f'| {row["edge"]} | {row["control"]} | {px[0]} / {px[1]} | {row["occupied"]} | '
                     f'{row["nativeCalls"]} / {row["managedCalls"]} | {_slot(a[1])} / {_slot(b[1])} | '
                     f'{_slot(a[3])} / {_slot(b[3])} | {first} |')
    message = f"""# X1 highway traffic on a repeated camera crossing

Event 2 on stage 00 places the standard car at (383, 368). Its record
at `$85:82F3` is type 1, ID `$21`, argument `$05`. The
[controller](../native-code/x1/x1-pool-f3cf-21.md) compares integer
player X with integer car X **at dispatch**. Equality removes the car.

When a car has been admitted once, the placement flag at `$7E:FA0C`
stays set after both tested exits. The next scan therefore skips that
record. Compare a full pool at the initial crossing. No reservation means
no flag, and the same camera path can admit the car when capacity returns.

{matched} of {len(CASES)} cases match through the second crossing. The player
columns give X at the scan and at the first callback. Calls and slots
are shown as USA 1.0 / recorded .NET. The final column gives the first
checkpoint with any differing field. A dash means no held slot.

| Camera | Case | Player X | Used | Calls | After callbacks | After recross | First difference |
| --- | --- | --- | --- | --- | --- | --- | --- |
{chr(10).join(lines)}

## Checkpoints

0. Cross the placement column once. Rightward uses camera X 95 to 96,
   leftward 384 to 383. The camera top is 256 throughout. The first
   available slot carries fractions (144, 72) in 1/256-pixel units.
1. Complete any pending birth. Move the player to the dispatch position
   after the managed pre-think callback. Dispatch one car update, or
   repeat to retirement for `expiry`. Finish the removal if requested.
2. Put player X at 382, move the camera back one pixel and scan.
   In `full` release the last occupied slot before this scan.
3. Cross again in the original direction. Sample a pending birth
   immediately, before any further car callback.

## What the test isolates

- `$80:DD75` writes the placement flag after successful allocation.
  `$80:DDA7` copies the backlink into slot +$0C. The admission failure
  at `$82:F55C` and the later window exit at `$82:F5B9` both jump to
  `$82:8398`. This clears the header and visibility words only.
- `expiry` starts one pixel ahead of the player and continues with a
  stationary camera. The integer window starts at relative X = -96.
  The car advances by -2 pixels per update. Initial relative X is
  287 or 0. Reaching -97 or -98 takes 192 or 49 calls respectively.
- The harness checks the marker against both the exported event stream
  and the authored `prop_highway_car` in `X1/00.xlevel`. It reproduces the
  factory's `Place()` plus these scalar settings on an isolated
  `HighwayCar`. It runs the X1 camera observer, spawn completion, real
  car callbacks and the host removal method. Check `RetireForProximity`,
  `CameraEventSpawner.Scan` and the respawn flag when diagnosing a
  discrepancy. An active, previously accepted car is a control against
  duplicate reservations.
- The test keeps unrelated occupied slots inert and steps the player
  and camera explicitly. It does not assert that these coordinates are
  reachable by ordinary input. It excludes textures, rendering, scene
  reloads, later claims and collisions with unrelated actors. The
  standard model has no exhaust. For the damaged model's timing, see
  `test_x1_highway_emitters.py`.

The headerless [managed rows](managed.csv) follow the column order of
[native rows](native.csv). Slot zero means absent. Positions are absolute
subpixels, 256 per pixel. [Case details](comparison.json) contain the
controlled positions, placement flags, slot histories, per-field
differences and hashes.

Repeat with `python -B tools/parity/native_traffic_reentry.py`.
Use `--compare-managed` for a fresh .NET measurement and append
`--write` only to replace the recorded comparison.
"""
    files = visits.pack(("X1",), FILES, CASES, observations, report, message, hashes)
    files["native.csv"] = visits.table(["case", *cars.COLUMNS],
                                        ([key, *row] for key in CASES for row in samples[key]))
    return files


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

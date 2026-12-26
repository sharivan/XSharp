"""Compare X1 Turn Cannon projectile retention at both horizontal edges and the diagonal lifetime."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import native_x1_platform_tables as platforms


DEST = asm.ROOT / "docs/parity/native-turn-cannon-flight"
FILES = (
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/X1SmallEffectSlots.cs",
    "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs", "XSharp/Engine/Entities/Camera.cs",
    "XSharp/Engine/PlayerProfiles.cs", "XSharp/Engine/Players/PlayerProfile.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs", "XSharp/Engine/Entities/Effects/X1ExpandingSmoke.cs",
    "XSharp/Engine/Entities/Enemies/TurnCannon/TurnCannon.cs",
    "XSharp/Engine/Entities/Enemies/TurnCannon/TurnCannonShot.cs",
    "XSharp/Engine/Entities/Enemies/TurnCannon/TurnCannonCycle.cs",
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs", "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp.Tests/ImportedFacingTests.cs", "XSharp.Tests/X1HoverPlatformTests.cs",
    "tools/parity/native_probe.py", "tools/parity/native_placements.py", "tools/parity/annotated_routines.py",
    "tools/parity/native_camera_preload.py", "tools/parity/native_object_programs.py",
    "tools/parity/test_x1_stage_admission.py", "tools/parity/native_x1_stage_composition.py",
    "tools/parity/test_x1_bank82_successors.py", "tools/parity/test_x1_bank83_riders.py",
    "tools/parity/test_x1_anglerge.py", "tools/parity/test_x1_bank81_effects.py",
    "tools/parity/native_x1_platform_tables.py", "tools/parity/native_turn_cannon_flight.py",
)
MODES = ("flat", "up", "down")
CASES = tuple(f"cannon_{mode}_{ctrl}" for mode in MODES for ctrl in ("ordinary", "restored"))
FILTER = "FullyQualifiedName~ResearchTurnCannonFlight"
CS_NAME = "TurnCannonFlightResearch.cs"
COLUMNS = ("tick", "side", "active", "slot", "x", "y", "vx", "vy")


FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.TurnCannon;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class TurnCannonFlightResearch
{
    const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly Type Host = typeof(CommonEnemyIntegrationTests);
    static T Field<T>(string name) =>
        (T)typeof(BaseEngine).GetField(name, Instance)!.GetValue(BaseEngine.Engine)!;

    [Theory]
    [InlineData("flat", false)]
    [InlineData("flat", true)]
    [InlineData("up", false)]
    [InlineData("up", true)]
    [InlineData("down", false)]
    [InlineData("down", true)]
    public void ResearchTurnCannonFlight(string mode, bool restore)
    {
        using var host = new CommonEnemyIntegrationTests();
        var engine = BaseEngine.Engine;
        typeof(BaseEngine).GetField("playerProfile", Instance)!.SetValue(engine, PlayerProfile.X1);
        Host.GetMethod("PrepareEventSpawning", Instance)!.Invoke(host, null);
        var player = (Player)Host.GetMethod("Target", Instance)!.Invoke(host, null)!;
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        engine.UseOriginalObjectSlots = true;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        // Precache guards and empty animation cells. Only the two shots run.
        void Fake(Type type, string sheet, string animation) =>
            Host.GetMethod("PrepareFacingSprite", Instance)!.MakeGenericMethod(type)
                .Invoke(host, [sheet, animation, 2]);
        Fake(typeof(TurnCannon), "TurnCannon", "Idle");
        Host.GetMethod("PrepareFacingSprite", Instance)!.MakeGenericMethod(typeof(TurnCannonSmoke))
            .Invoke(host, ["TombotDust", "Expand", 6]);
        Fake(typeof(TurnCannonShot), "TurnCannon", "Shot");
        Field<Dictionary<string, int>>("precachedPalettesByName")["TurnCannonPalette"] = 0;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        const int left = 1024, top = 256;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(left+128, top+128, false);
        Assert.Equal(left, engine.Camera.Left.Floor());
        Assert.Equal(top, engine.Camera.Top.Floor());
        player.Origin = (left + 64, top + 16);
        TurnCannon gun = engine.Entities.Create<TurnCannon>();
        gun.Origin = (left + 128, top + 112);
        gun.UpsideDown = mode == "down";
        string fire = mode == "flat" ? "ShootHorizontally" : "ShootDiagonally";
        typeof(TurnCannon).GetMethod(fire, Instance)!.Invoke(gun, null);
        var shots = engine.Entities.OfType<TurnCannonShot>().OrderBy(s => s.Origin.X.RawValue).ToArray();
        Assert.Equal(2, shots.Length);
        var launch = shots.Select(s => s.Velocity).ToArray();
        var smoke = engine.Entities.OfType<TurnCannonSmoke>().OrderBy(s => s.Origin.X.RawValue)
            .Select(s => new[] { s.Origin.X.Floor()-left, s.Origin.Y.Floor()-top }).ToArray();
        Assert.Equal(2, smoke.Length);
        var rows = new List<int[]>();
        void Sample(int tick)
        {
            for (int side = 0; side < shots.Length; side++)
            {
                var s = shots[side];
                bool live = (s.Spawning || s.Alive) && !s.MarkedToRemove;
                bool owned = pool.TryGetOwnedSlot(s.Index, out var slot);
                rows.Add([tick, side, live ? 1 : 0, owned ? slot.Address : 0,
                    live ? (s.Origin.X.RawValue >> 8)-256*left : 0, live ? (s.Origin.Y.RawValue >> 8)-256*top : 0,
                    live ? s.Velocity.X.RawValue >> 8 : 0, live ? s.Velocity.Y.RawValue >> 8 : 0]);
            }
        }
        for (int side = 0; side < shots.Length; side++)
            rows.Add([-2, side, 0, 0, smoke[side][0], smoke[side][1],
                engine.Camera.Width.Floor(), engine.Camera.Height.Floor()]);
        Sample(-1);
        typeof(BaseEngine).GetMethod("CompleteGameplaySpawns", Instance)!.Invoke(engine, null);
        Sample(0);
        if (restore)
            for (int side = 0; side < shots.Length; side++)
                shots[side].Velocity = launch[side];
        for (int tick = 1; tick <= 100; tick++)
        {
            foreach (var method in new[] { "PreThink", "DoFrame", "PostThink" })
                foreach (var shot in shots)
                    if (shot.Alive && !shot.MarkedToRemove)
                        typeof(Entity).GetMethod(method, Instance)!.Invoke(shot, null);
            foreach (var shot in shots)
                if (shot.Alive && shot.MarkedToRemove)
                    Host.GetMethod("FinishRemoval", Instance)!.Invoke(host, [shot]);
            Sample(tick);
        }
        string suffix = restore ? "restored" : "ordinary";
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            $"cannon_{mode}_{suffix}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    image = asm.load_game("X1")
    shots = {mode: platforms.flight(image, mode) for mode in MODES}
    return {key: shots[key.split("_")[1]] for key in CASES}


def _check(rows):
    if len(rows) != 206:
        raise ValueError("Expected two rows at each launch checkpoint and through visit 100")
    for i, row in enumerate(rows):
        if (len(row) != 8 or any(type(value) is not int for value in row)
                or row[:2] != [i//2-2, i % 2] or row[2] not in (0, 1)):
            raise ValueError("Invalid shot order or numeric field")
        if i < 2:
            if row[2:4] != [0, 0] or row[-2:] != [256, 224]:
                raise ValueError("Unexpected camera or smoke record")
            continue
        if row[3] not in (0, 0x1428, 0x1468):
            raise ValueError("Unexpected projectile slot")
        if not row[2] and any(row[4:]):
            raise ValueError("Coordinates on an inactive shot")


def _end(rows, field):
    return next((r[0] for r in rows if r[0] >= 0 and not r[field]), None)


def _diff(a, b):
    changes = [(u, v) for u, v in zip(a, b) if u != v]
    active = [(u, v) for u, v in changes if u[2] and v[2] and u[4:] != v[4:]]
    return dict(nativeEnd=_end(a, 2), managedEnd=_end(b, 2),
                nativeSlotEnd=_end(a, 3), managedSlotEnd=_end(b, 3),
                differentRows=len(changes), activeMotionDifferences=len(active),
                firstDifference=changes[0][0][0] if changes else None,
                lastDifference=changes[-1][0][0] if changes else None,
                nativeFirst=changes[0][0] if changes else [], managedFirst=changes[0][1] if changes else [])


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Unexpected release case set")
    report = {}
    for key in CASES:
        a, b = samples[key], observations[key]
        _check(a)
        _check(b)
        report[key] = dict(smokeMatches=a[:2] == b[:2], launchMatches=a[2:4] == b[2:4],
                           completionMatches=a[4:6] == b[4:6], firstVisitMatches=a[6:8] == b[6:8],
                           left=_diff(a[0::2], b[0::2]), right=_diff(a[1::2], b[1::2]))
    return report


def _when(value):
    return str(value) if value is not None else "held at 100"


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    restored = sum(observations[f"cannon_{mode}_ordinary"] == observations[f"cannon_{mode}_restored"]
                   for mode in MODES)
    setup = sum(all(row[k+"Matches"] for k in ("smoke", "launch", "completion", "firstVisit"))
                for row in report.values())
    motion = sum(r[side]["activeMotionDifferences"] for r in report.values() for side in ("left", "right"))
    lines = [
        "# X1 Turn Cannon projectile lifetimes", "",
        "Two empty projectile slots and a fixed 256 by 224 viewport isolate lifetime from launch pressure. "
        "The cannon center is (128, 112) relative to the camera. X and Y increase rightward and downward. "
        "One visit means one dispatch of each live projectile. Initialization is visit one. The sample "
        "window ends after visit 100.", "",
        "| Mode | Control | Side | Native removal | Managed removal | Native slot free | Managed slot free | Differing rows |",
        "| --- | --- | --- | ---: | ---: | ---: | ---: | ---: |",
    ]
    for key, row in report.items():
        _, mode, ctrl = key.split("_")
        for side in ("left", "right"):
            d = row[side]
            lines.append(f"| {mode} | {ctrl} | {side} | {_when(d['nativeEnd'])} | {_when(d['managedEnd'])} | "
                         f"{_when(d['nativeSlotEnd'])} | {_when(d['managedSlotEnd'])} | {d['differentRows']} |")
    lines += [
        "",
        f"{setup} of {len(CASES)} cases agree on the smoke origins, launch, spawn completion and "
        f"first visit. There are {motion} differing position or velocity samples while both sides "
        f"report an active shot. Reapplying launch velocity immediately after spawn completion "
        f"leaves {restored} of the three managed traces unchanged.", "",
        "## Native paths", "",
        f"X1 USA 1.0, SHA-1 `{asm.REVISIONS['X1']}`. The [platform and cannon probes]"
        "(../native-x1-platform-tables/README.md) establish the firing markers. Here a controlled "
        "camera step admits a fixed stage 06 cannon at marker 52 for flat or upward shots and marker "
        "50 for downward shots. The test centers the camera, initializes the actor and invokes either "
        "`$87:9A26` (file `039A26`) or `$87:9A5B` (file `039A5B`) without waiting for the firing pose. "
        "It dispatches both resulting slot handlers in address order with DBR `$86` and byte A and "
        "indices. In a separate mounted check starting at `$80:D24D`, the smoke runs in the firing pass, "
        "the shot initializes on the next pass and the first movement follows one pass later. "
        "Contact is suppressed via `$0C32=1` with no vehicle.", "",
        "* Horizontal ID `$13` enters `$83:A652` (file `01A652`). On a live countdown its movement "
        "precedes `$82:80B4`. The surviving interval is X [−32, 288) and Y [−16, 240). "
        "With 2 pixels per move the right shot reaches X=288 on visit 73. The left shot remains at "
        "X=−32 on that visit and reaches X=−34 on visit 74.",
        "* Diagonal ID `$27` enters `$83:AE3F` (file `01AE3F`). Both components have magnitude 368/256 "
        "pixels per move. The post-motion cull at `$82:806E` uses X [−64, 320) and Y [−64, 288). "
        "After 95 moves both sides remain in that region. The countdown from 96 reaches zero on "
        "visit 97 before the next displacement. A tracked-camera test exercises the same expiry for "
        "horizontal shots otherwise lost to the smaller rectangle.", "",
        "## Managed controls", "",
        "The isolated .NET 9 fixture uses X1 with original slots, a stationary camera and no contact "
        "target on the flight path. It invokes the actual `TurnCannon.ShootHorizontally` or "
        "`ShootDiagonally` method, calls `CompleteGameplaySpawns` and steps the two shot instances "
        "through PreThink, DoFrame and PostThink. It completes any marked removal before sampling slot "
        "ownership. Only the restored control writes velocity after spawn completion. The placeholders "
        "supply animation cells without loading graphics. The cannon cycle, later smoke updates, camera "
        "scroll, world contact and the full game scheduler are outside this comparison.", "",
        "The historical [TurnCannonShot](../../../XSharp/Engine/Entities/Enemies/TurnCannon/TurnCannonShot.cs) "
        "uses a 64-pixel margin for both slot-backed directions. The isolated instance provides a check "
        "of that margin and the missing 96-count expiry. Retest with live pool pressure before assigning "
        "a level-wide consequence.", "",
        "## Records and regeneration", "",
        "[Native](native.csv) and [managed](managed.csv) row fields follow the header in the native file. "
        "Side zero is left and one is right. Row −2 records the smoke X/Y and camera width/height in "
        "pixels. Row −1 records the shot after creation. Row zero records spawn completion, represented by "
        "the unchanged constructor state on the native side. Remaining rows use subpixels of 1/256 and "
        "zero the motion fields after removal. A zero slot indicates no owner. The "
        "[comparison](comparison.json) includes input fingerprints and the first differing rows.", "",
        "Set `XSHARP_TEST_ROM_X1` to the approved image. The ordinary check replays the ROM against "
        "the recorded managed rows. A fresh comparison uses a temporary .NET 9 test project.", "",
        "```sh",
        "python -B tools/parity/native_turn_cannon_flight.py",
        "python -B tools/parity/native_turn_cannon_flight.py --compare-managed",
        "python -B -m unittest discover -s tools/parity -p test_native_turn_cannon_flight.py",
        "```", "",
    ]
    docs = visits.pack(["X1"], FILES, CASES, observations, report, "\n".join(lines), hashes)
    docs["native.csv"] = visits.table(["case", *COLUMNS],
                                       ([name, *r] for name in CASES for r in samples[name]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

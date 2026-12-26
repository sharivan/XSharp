"""Compare X2 launch velocities, gravity order and initial trajectories."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x2_launch_controllers import seed_visits, dive_visits
from test_x3_launch_solver import launch_controls


DEST = asm.ROOT / "docs/parity/native-launch-controllers"
FILES = (
    "XSharp.Bosses.X2/Controllers/WireSpongeProjectile.cs",
    "XSharp.Bosses.X2/Controllers/WireSpongeControl.cs",
    "XSharp.Bosses.X2/Controllers/WireSpongeTerrain.cs",
    "XSharp.Bosses.X2/Controllers/WireSpongeAnimation.cs",
    "XSharp.Enemies.X2/Enemies/Functional/ScramblerMotion.cs",
    "XSharp.Enemies.X2/Enemies/Functional/ScramblerAnimation.cs",
    "XSharp.Enemies.X2/Enemies/AclandaAimData.cs", "XSharp.Enemies.X2/Enemies/AclandaHead.cs",
    "XSharpShared/Math/Fixed/Physics/MovementUtil.Discrete.cs", "XSharpShared/Math/Fixed/FixedSingle.cs",
    "XSharp.Tests/X2WireSpongeProjectileTests.cs", "XSharp.Tests/X2ScramblerReviewTests.cs",
    "XSharp.Tests/AclandaHeadTests.cs", "XSharp.Tests/Fixtures/X2/aclanda-aim.csv",
    "tools/parity/test_x2_launch_controllers.py", "tools/parity/test_x3_launch_solver.py",
    "tools/parity/native_launch_controllers.py",
)
AIMS = {"seed": 8, "dive": 7, "head": 50}
FLIGHTS = {"seedFlight": 12, "diveFlight": 26}
CASES = (*AIMS, *FLIGHTS)
FILTER = "FullyQualifiedName~ResearchLaunchControllers"
CS_NAME = "LaunchControllerResearch.cs"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using Xunit;
using XSharp.Engine.Collision;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Math.Fixed.Physics;
using Body = XSharp.Bosses.X2.WireSpongeControl;
using Shot = XSharp.Bosses.X2.WireSpongeProjectile;

namespace XSharp.Tests;

public sealed class LaunchControllerResearch
{
    const BindingFlags Hidden = BindingFlags.Static | BindingFlags.NonPublic;
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    static readonly Assembly Enemies = typeof(X2EnemiesModule).Assembly;
    static readonly Type Motion = Enemies.GetType("XSharp.Enemies.X2.ScramblerMotion")!;

    static void Store(string name, List<int[]> rows)
    {
        var directory = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(directory, name + ".json"), JsonSerializer.Serialize(rows));
    }

    static int Subpixels(FixedSingle value)
    {
        Assert.Equal(0, value.RawValue & 255);
        return value.RawValue >> 8;
    }

    [Fact]
    public void ResearchLaunchControllersAim()
    {
        var data = Enemies.GetType("XSharp.Engine.Entities.Enemies.AclandaAimData")!;
        short[] coefficients = (short[])data.GetField("Coefficients", Hidden)!.GetValue(null)!;
        var scrambler = Motion.GetMethod("Aim", Hidden)!;
        var tether = Motion.GetMethod("Confine", Hidden)!;
        static (int, int) Velocity(Vector v) => (Subpixels(v.X), -Subpixels(v.Y));
        (int, int) Common(int x, int y, int tx, int ty, int magnitude) =>
            Velocity(MovementUtil.GetObliqueLaunchVelocity(new Vector(x, y), new Vector(tx, ty),
                FixedSingle.FromSubpixels(magnitude), 0.25, coefficients));

        List<int[]> rows = [];
        foreach (var (dx, dy) in new (int, int)[] {
            (0, 0), (48, 0), (-48, 0), (-19, -60), (100, 90), (160, 0), (10, -300), (50, 256)
        })
        {
            var (vx, vy) = Shot.Aim(dx, dy);
            var (x, y) = Common(1024, 512, 1024 + dx, 512 + dy, 0x600);
            rows.Add([rows.Count + 1, 1024 + dx, 512 + dy, 1024, 512, 0, 0x600, vx, vy, x, y]);
        }
        Store("seed", rows);
        rows.Clear();
        foreach (var (dx, dy, offset) in new (int, int, int)[] {
            (0, 0, 0), (64, 64, 0), (-64, 64, 0), (384, 64, 383), (384, 64, 384),
            (-384, 64, -384), (-384, 64, -385)
        })
        {
            var (vx, vy) = ((int, int))scrambler.Invoke(null, [dx, dy, offset])!;
            var (x, y) = Common(1024, 512, 1024 + dx, 512 + dy, 0x680);
            x = (int)tether.Invoke(null, [x, offset])!;
            rows.Add([rows.Count + 1, 1024 + dx, 512 + dy, 1024, 512, offset, 0x680, vx, vy, x, y]);
        }
        Store("dive", rows);
        rows.Clear();
        foreach (int sx in new[] { 5794, 5774 })
        foreach (int tx in new[] { 5384, 5684, 5784, 5884, 6184 })
        foreach (int ty in new[] { 65356, 40, 120, 200, 420 })
        {
            var (x, y) = Common(sx, 69, tx, ty, 0x580);
            rows.Add([rows.Count + 1, tx, ty, sx, 69, 0, 0x580, x, y]);
        }
        Store("head", rows);
    }

    [Fact]
    public void ResearchLaunchControllersFlight()
    {
        static ushort NoDraw() => throw new InvalidOperationException("Unexpected random draw");
        var owner = new Body();
        var seed = new Shot(new(Body.Child.Seed, 100, 128), owner);
        var input = new Shot.Input(148, 128, 0, 0, 0, owner,
            () => throw new InvalidOperationException("Unexpected seed draw"), (_, _) => CollisionData.NONE);
        List<int[]> rows = [];
        for (int i = 1; i <= 12; i++)
        {
            seed.Advance(input);
            rows.Add([i, seed.XRaw, seed.YRaw, seed.VelocityX, -seed.VelocityY]);
        }
        Store("seedFlight", rows);
        rows.Clear();
        var ctor = Motion.GetConstructor(Private, [typeof(Vector)])!;
        object dive = ctor.Invoke([new Vector(300, 300)]);
        var advance = Motion.GetMethod("Advance", Private)!;
        object[] args = [new Vector(300, 365), true, true, (Func<ushort>)NoDraw,
                         (Func<Vector, CollisionData>)(_ => CollisionData.NONE)];
        T Get<T>(string name) => (T)Motion.GetProperty(name, Private)!.GetValue(dive)!;
        for (int i = 1; i <= 26; i++)
        {
            advance.Invoke(dive, args);
            Vector pos = Get<Vector>("Origin");
            Vector vel = Get<Vector>("Velocity");
            rows.Add([i, Subpixels(pos.X), Subpixels(pos.Y), Subpixels(vel.X), Subpixels(vel.Y),
                      Get<byte>("State"), Get<byte>("Step"), Get<bool>("Expanded") ? 1 : 0]);
        }
        Store("diveFlight", rows);
    }
}
"""

PAIR = "case target_x target_y source_x source_y offset speed vx vy row".split()
MOTION = "visit x256 y256 vx vy".split()
DIVE = MOTION + "state step expanded".split()


def native():
    image = asm.load_game("X2")
    rows = {k: [] for k in CASES}
    for control in launch_controls(image):
        rows[control["family"]].append([control[name] for name in PAIR])
    for k, func in (("seedFlight", seed_visits), ("diveFlight", dive_visits)):
        rows[k] = [row for row, p in func(image)]
    return rows


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Unexpected launch comparison cases")
    aims, flights = {}, {}
    for key, count in AIMS.items():
        a = visits.require_visits(samples[key], count, len(PAIR))
        b = visits.require_visits(observations[key], count, 9 if key == "head" else 11)
        changed, shared = [], []
        for x, y in zip(a, b):
            if x[:7] != y[:7]:
                raise ValueError(f"{key} input mismatch in case {x[0]}")
            if x[-1] not in range(0, 65, 2):
                raise ValueError(f"Invalid output row in {key}")
            if x[7:9] != y[7:9]:
                changed.append(x[0])
            if x[7:9] != y[-2:]:
                shared.append(x[0])
        aims[key] = dict(count=count, differing=changed, commonDiffering=shared)
    for key, count in FLIGHTS.items():
        names = DIVE if key == "diveFlight" else MOTION
        a = visits.require_visits(samples[key], count, len(names))
        b = visits.require_visits(observations[key], count, len(names))
        first = {}
        for i, name in enumerate(names[1:], 1):
            first[name] = next((dict(visit=x[0], cpu=x[i], managed=y[i])
                                for x, y in zip(a, b) if x[i] != y[i]), None)
        flights[key] = dict(count=count, differing=[x[0] for x, y in zip(a, b) if x != y],
                            first=first)
    return dict(velocities=aims, trajectories=flights)

def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    aims, flights = report["velocities"], report["trajectories"]
    scores, differences = [], []
    for key, result in aims.items():
        changed, common = len(result["differing"]), len(result["commonDiffering"])
        scores.append(f'| {key} | {result["count"]} | {changed} | {common} |')
        for i in sorted(set(result["differing"] + result["commonDiffering"])):
            a, b = samples[key][i - 1], observations[key][i - 1]
            differences.append(f'| {key} | {i} | ({a[1]-a[3]},{a[2]-a[4]}) | {a[5]} | {a[9]} | '
                               f'({a[7]},{a[8]}) | ({b[7]},{b[8]}) | ({b[-2]},{b[-1]}) |')
    if not differences:
        differences.append("| All pairs agree | | | | | | | |")
    first = []
    for key, result in flights.items():
        for field, event in result["first"].items():
            if event is not None:
                first.append(f'| {key} | {field} | {event["visit"]} | {event["cpu"]} | {event["managed"]} |')
    if not first:
        first.append("| All visits agree | | | | |")
    message = f"""# X2 launch controllers and the common velocity helper

For each input, the historical runner invokes the two actor methods or
the Aclanda calculation in .NET 9. A separate column invokes the shared
MovementUtil calculation with the Aclanda coefficients for every input.
The dive control applies the existing ScramblerMotion.Confine method.
Head uses the shared helper directly, so its columns are one observation.

| Family | Cases | Actor calculation differs | Common helper differs |
|---|---:|---:|---:|
{chr(10).join(scores)}

## Differing velocity pairs before movement

| Family | Case | Target minus source | Anchor offset | CPU row | CPU | Actor | Common |
|---|---:|---|---:|---:|---|---|---|
{chr(10).join(differences)}

All pairs use 1/256 pixel units. In this table and the aim rows, positive Y
means up for the seed and head, down for the dive. Coordinate inputs use
the original integer words. The seven dive offsets include both boundaries
of the half-open interval [-384,384). The uniform source (1024,512) in
seed and dive controls keeps their target deltas within ordinary room
coordinates.

- The [CPU reader](../native-code/x2/x2-shared-0481c1.md) increments the
  byte angle before lookup. Angle 255 wraps to pair zero, 32 checks pair
  33 and the final odd angle selects an even pair. Equal-height dx=48
  checks 0,33,49,57,53,51 and emits 50. The historical seed and dive
  methods use the angle itself after their initial fallback trial.
  The [three-title test](../native-code/x3/x3-shared-04de22.md) checks
  the relocated services, the common coefficient table and the reachable
  search rows. A service in X3 does not establish use by an X3 actor.
- The CPU scenarios execute from $03:DA5F and $02:B2FC for the seed
  and dive. They measure the stored pair after the caller's direction
  and anchor handling. The 50 head inputs use the tracked Aclanda fixture,
  including both orientations. They execute from $29:B29D with the launch
  marker and an empty projectile pool, through allocation and velocity
  installation. The .NET head calculation matches the expression in
  AclandaHeadTests. It does not run the head's attack selection.
- Each multiplication and division consumes the result implied by the
  preceding Mode 7 or divider register writes. The test checks the
  signed multiplier, the divisor and the eight-NOP wait without modelling
  device latency. A velocity pair alone does not predict a hit.

## First difference per motion field

The motion samples use **positive Y down** for both actors, including
velocity. Missing fields agree through the final observed visit. Of 12
seed visits {len(flights["seedFlight"]["differing"])} have a difference.
Of 26 dive visits {len(flights["diveFlight"]["differing"])} have a difference.

| Scenario | Field | Visit | CPU | Managed |
|---|---|---:|---:|---:|
{chr(10).join(first)}

- Seed starts at (100,128) with player (148,128). $00:D15A visits
  projectile $10/08 with its owner held stationary. The first visit
  selects the launch, subtracts 64 from upward speed and immediately
  moves. WireSpongeProjectile.Advance gets the same coordinates and
  empty terrain. No grapple or storm state is exercised.
- Scrambler starts at (300,300) with player (300,365) and camera
  (172,196). One $00:D1C1 admission pass corresponds to construction.
  Visits 1 through 26 then run the normal enemy walker with a free pool.
  The .NET side calls ScramblerMotion.Advance with visibility and rotor
  allocation true. Visit 24 produces the marker. On 25 the hover step
  completes before the CPU launches. Gravity and first dive motion follow
  on 26. The status fields cover action, substep and receiver expansion.
- These are bounded empty-map tests. The CPU uses a synthetic zero
  material table with stationary player coordinates and no attack
  records. The managed observations used a small device-free .NET 9
  fixture linked against matching historical research assemblies.
  Changes to the sound queue, sprite output, collision in occupied rooms
  and later untethering are outside this measurement.

## Reproduction

Run `python -B tools/parity/native_launch_controllers.py` with
`XSHARP_TEST_ROM_X2` to check the historical measurement. Supply
`--compare-managed` to repeat in a temporary test assembly, and add
`--write` to record the new observations. No engine sources are edited.

`native.csv` has a header and leaves fields of the other scenario type
empty. The common `managed.csv` format has no header. The family name
selects the following integer columns.

- seed and dive use `{" ".join(PAIR[:-1])} commonX commonY`.
- head uses `{" ".join(PAIR[:-1])}`.
- seedFlight uses `{" ".join(MOTION)}`.
- diveFlight uses `{" ".join(DIVE)}`.
"""
    files = visits.pack(("X2",), FILES, CASES, observations, report, message, hashes)
    native_rows = []
    for key in CASES:
        for sample in samples[key]:
            if key in AIMS:
                native_rows.append([key, *sample, *([""] * len(DIVE))])
            else:
                native_rows.append([key, *([""] * len(PAIR)), *sample, *([""] * (len(DIVE) - len(sample)))])
    columns = ["family", *PAIR, "visit", "x256", "y256", "motionVX", "motionVY", "state", "step", "expanded"]
    files["native.csv"] = visits.table(columns, native_rows)
    return files


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

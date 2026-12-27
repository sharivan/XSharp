"""Compare stage 02 beam and seeker trajectories with the X2 Sole Solar controllers."""

import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_solar_flight as cpu


DEST = asm.ROOT / "docs/parity/native-solar-flight"
FILES = ("XSharp.Enemies.X2/Enemies/Functional/SoleSolar.cs",
         "XSharp.Enemies.X2/Enemies/Functional/SoleSolarSeeker.cs", "XSharp.Enemies.X2/Assets/Enemies/SoleSolar.json",
         "XSharp.Enemies.Common/EnemyDefinition.cs", "XSharp.Enemies.Common/ContentEnemy.cs",
         "XSharp.Enemies.Common/ContentEnemyRegistration.cs",
         "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/Sprite.cs",
         "XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/Enemies/Enemy.cs", "XSharp/Engine/BaseEngine.cs",
         "XSharp/Engine/Entities/Camera.cs", "XSharp/Engine/World/Layout.cs", "XSharpShared/Engine/Consts.cs",
         "XSharp.Tests/CommonEnemyIntegrationTests.cs", "tools/parity/test_x2_bank08_charge_switch.py",
         "XSharp.Tests/X2SoleSolarReviewTests.cs",
         "tools/parity/native_probe.py", "tools/parity/native_layouts.py", "tools/parity/native_placements.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank02_actors.py",
         "tools/parity/test_x2_slidame_contact.py", "tools/parity/test_x2_croaker_weather.py",
         "tools/parity/test_x2_croaker_hop.py", "tools/parity/test_x2_solar_light.py",
         "tools/parity/test_x2_solar_flight.py", "tools/parity/native_solar_flight.py")
MODES = ("Contact", "Blocked", "Follow")
TRIALS = {"solar-flight-" + "-".join(map(str, case)): case for case in cpu.TRIALS}
CASES = tuple(TRIALS)
CS_NAME = "X2SolarFlightResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2SolarFlight"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2SolarFlightResearch
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    public sealed class Receiver : Player
    {
        public int Request { get; set; }

        protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
        {
            Assert.True(attacker is EnemyShot || attacker.GetType().Name == "SoleSolarSeeker");
            Assert.Equal(0, Request);
            Request = damage.Floor();
            return Health == 16;
        }
    }

    public static IEnumerable<object[]> Scenarios()
    {
        foreach (int left in new[] { 0, 1 })
        {
            foreach (int mode in new[] { 0, 1 }) yield return [8, left, 0, mode];
            foreach (int light in new[] { 0, 1 })
                foreach (int mode in new[] { 0, 1, 2 }) yield return [7, left, light, mode];
        }
        yield return [8, 0, 1, 1];
        yield return [8, 0, 2, 1];
    }

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void ResearchX2SolarFlight(int kind, int left, int light, int mode)
    {
        bool homing = kind == 8;
        int x = homing ? 904 : 1032, y = homing ? 952 : 904;
        using var fixture = new CommonEnemyIntegrationTests();
        var type = fixture.GetType();
        var engine = (BaseEngine)type.GetField("engine", Hidden)!.GetValue(fixture)!;
        object? Call(string name, params object?[] args) => type.GetMethod(name, Hidden)!.Invoke(fixture, args);
        engine.PlayerProfile = PlayerProfile.X2;
        engine.PlayerPhysics = PlayerPhysicsProfile.FromName("x2");
        Call("Floor");
        var world = (World)Activator.CreateInstance(typeof(World), Hidden, null, [8, 8], null)!;
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, world);
        var partition = typeof(BaseEngine).GetField("partition", Hidden)!;
        partition.SetValue(engine, Activator.CreateInstance(partition.FieldType, [new Box(0, 0, 2048, 2048), 8, 8]));
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((x, y), false);
        var data = (EnemyDefinition)Call("Prepare", typeof(SoleSolar))!;
        var prepared = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", Hidden)!.GetValue(engine)!;
        prepared[typeof(Receiver).AssemblyQualifiedName!] = prepared[typeof(Player).AssemblyQualifiedName!];
        if (homing && left != 0) world.ForegroundLayout.AddMap((784, 896), (CollisionData)59);
        Receiver player = engine.Entities.Create<Receiver>(new
        {
            Origin = new Vector(x + (left == 0 ? 64 : -64), y - (homing ? 80 : 64)),
            CheckTouchingEntities = mode == 0
        });
        typeof(Entity).GetProperty("Alive")!.SetValue(player, true);
        player.Health = 16;
        typeof(BaseEngine).GetField("player", Hidden)!.SetValue(engine, engine.Entities.GetReferenceTo<Player>(player));
        typeof(Player).GetMethod("CapturePhysics", Hidden)!.Invoke(player, [engine.PlayerPhysics]);
        typeof(Entity).GetMethod("UpdatePartition", Hidden)!.Invoke(player, [true]);
        var body = (SoleSolar)ContentEnemyRegistration.Create(engine, data, (ushort)(homing ? 2 : 0), new Vector(x, y));
        body.Spawn();
        typeof(Sprite).GetMethod("CreateResources", Hidden)!.Invoke(body, null);
        Call("CompleteSpawns");
        var tick = type.GetMethod("StepSoleSolar", BindingFlags.Static | BindingFlags.NonPublic)!;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        int birth = 0;
        engine.NativeSoundRequested += r => { if (r.Command == (homing ? 19 : 94)) birth = body.ControllerAge; };
        body.Light = (SoleSolarLight)light;
        for (int t = 1; t <= 425 && birth == 0; t++)
        {
            clock.SetValue(engine, (long)t);
            tick.Invoke(null, [body, 1]);
        }
        Assert.Equal(homing ? new[] { 212, 255, 425 }[light] : new[] { 206, 249 }[light], birth);
        var shot = engine.Entities.OfType<Enemy>().Single(e => homing
            ? e.GetType().Name == "SoleSolarSeeker" : e is EnemyShot);
        typeof(Sprite).GetMethod("CreateResources", Hidden)!.Invoke(shot, null);
        Call("CompleteSpawns");
        var rows = new List<int[]>();
        int events = 0;
        shot.StartTouchEvent += (_, other) => { if (other == player) events |= 1; };
        shot.TouchingEvent += (_, other) => { if (other == player) events |= 2; };
        shot.EndTouchEvent += (_, other) => { if (other == player) events |= 4; };
        int Raw(FixedSingle value) => (int)(value.RawValue >> 8);
        for (int k = 1; k <= (homing ? 201 : 97); k++)
        {
            clock.SetValue(engine, (long)birth+k);
            player.Request = events = 0;
            if (mode == 2) engine.Camera.SetOrigin((shot.Origin.X.Floor(), y), false);
            if (k > 1) tick.Invoke(null, [shot, 1]);
            int frame = shot.CurrentAnimation.CurrentFrame;
            if (!homing)
            {
                Assert.Equal("Shot", shot.CurrentAnimationName);
                frame = Assert.Single(data.Art.Shot); // The sequence repeats a single source frame.
            }
            int heading = homing ? (int)shot.GetType().GetField("heading", Hidden)!.GetValue(shot)! : -1;
            rows.Add([k, birth+k, Raw(shot.Origin.X), Raw(shot.Origin.Y), Raw(shot.Velocity.X),
                Raw(shot.Velocity.Y), frame, shot.ContactDamage.Floor(), player.Health.Floor(),
                shot.MarkedToRemove ? 0 : 1, heading, events, player.Request]);
            if (shot.MarkedToRemove) break;
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        string key = $"{kind}-{left}-{light}-{mode}";
        File.WriteAllText(Path.Combine(path, $"solar-flight-{key}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    samples = cpu.solar_flight_samples(asm.load_game("X2"))
    return {key: samples[trial] for key, trial in TRIALS.items()}


def _timeline(rows, trial, host):
    kind, _, light, _ = trial
    cap = 201 if kind == 8 else 97
    power = 2 if kind == 8 else 3 if light else 5
    if len(rows) not in range(2, cap+1):
        raise ValueError("Outside the flight window")
    for r in visits.require_visits(rows, len(rows), len(cpu.FIELDS) + 2*host):
        if (r[1] != cpu.birth(kind, light)+r[0] or any(a not in range(2048*256) for a in r[2:4])
                or any(a not in range(-1024, 1025) for a in r[4:6]) or r[6] not in range(18, 55)
                or r[7] != power or r[8] not in range(17) or r[9] != int(r[0] < len(rows))
                or (r[10] not in range(8192) if kind == 8 else r[10] != -1)
                or host and (r[11] not in range(8) or r[12] not in (0, power))):
            raise ValueError(f"Invalid shot sample at age {r[0]}")
    timeline = dict(retirement=len(rows), contact=next((r[0] for r in rows if r[8] < 16), None),
                    finalHP=rows[-1][8], finalX256=rows[-1][2], finalY256=rows[-1][3],
                    frames=sorted({r[6] for r in rows}))
    if host:
        timeline.update(firstTouch=next((r[0] for r in rows if r[11] & 1), None),
                        firstRequest=next((r[0] for r in rows if r[12]), None))
    return timeline


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Incomplete projectile runs")
    report = {}
    for key, trial in TRIALS.items():
        a, b = samples[key], measured[key]
        left, right = _timeline(a, trial, False), _timeline(b, trial, True)
        first, totals = {}, {}
        count = min(len(a), len(b))
        for row, host in zip(a[:count], b[:count], strict=True):
            for name, value, observed in zip(cpu.FIELDS, row, host[:-2], strict=True):
                if value != observed:
                    first.setdefault(name, dict(age=row[0], cpu=value, managed=observed))
                    totals[name] = totals.get(name, 0) + 1
        report[key] = dict(cpu=left, managed=right, compared=count, differingFields=totals, firstDifference=first)
    return report


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    table = []
    for key, (kind, left, light, mode) in TRIALS.items():
        item = report[key]
        a, b = item["cpu"], item["managed"]
        first = item["firstDifference"]
        t = min((v["age"] for v in first.values()), default="—")
        label = "Seeker" if kind == 8 else "Beam"
        table.append(f"| {label} | {'Left' if left else 'Right'} | {light} | {MODES[mode]} | "
                     f"{a['contact'] or '—'} / {b['contact'] or '—'} | {a['retirement']} / {b['retirement']} | {t} |")
    text = f"""# X2 Sole Solar projectile flight

**The first accepted hit changes which projectile continues.** The CPU beam
continues after damaging X. The host beam stops. The CPU seeker enters
retirement on contact. The host seeker keeps flying. Both sides subtract
the same HP on the first hit under the controlled receiver below.

## Contact and end of flight

Paired ages are CPU / XSharp. Age 1 is setup, one tick after reservation.
The first difference covers all 11 shared fields, including source frame.
A dash means no hit or no difference during the common lifetime.

| Shot | Direction | Light | Test | First HP loss | Last age | First difference |
| --- | --- | ---: | --- | ---: | ---: | ---: |
{chr(10).join(table)}

* **Contact** uses a stationary 16 HP target, an unarmored X descriptor on
  the CPU and a Player subclass in the X2 host profile. Its receiver accepts
  one hit and vetoes repeats. It retains the real entity contact callbacks
  and health subtraction. The ROM leaves the hurt flags set. There is no
  free player motion, recoil simulation or test of the host damage timer.
* **Blocked** disables player contact with $1F1D on the CPU and excludes the
  host player from contact queries. Aim still sees the player.
* **Follow** adds horizontal camera tracking before each blocked beam update.
  It isolates the 96-move timer from range retirement.

The native beam has damage 5 or 3 and horizontal half-width 20 or 11.
It hits on age 9 or 11. The generic host EnemyShot first touches on 12 and
requests damage on 13, then marks itself for removal before moving. The
bright beam selects frames 19 through 22. The host uses frame 18 at either
strength. In Follow both stop on 97. The CPU makes the last four-pixel step,
while the host ends one step earlier in space. Odd global ticks with 1..15
remaining skip the native display submission after movement and decrement.
No pixel comparison is made here.

The native seeker hits on 29. Its owner count drops on 30. The host first
touches on 30 and requests damage on 31. With contact blocked, every compared
field agrees on all four seeker paths. Going left, a pre-move probe at
(799,897) reads material $3B on age 72 and stops. Going right the seeker spends
200 moves, visits all 32 heading records and submits once before expiry.

## Setup and limits

The [Sole Solar study](../native-code/x2/x2-actor-sole-solar.md) maps the real
stage 02 markers. The actor starts at (904,952) for seekers or (1032,904)
for beams. The target is 64 pixels to the indicated side and 80 or 64 pixels
above the actor respectively. Camera center starts on the marker. Under a
fixed light, the first beam is reserved on tick 206 or 249 and the first
seeker on 212, 255 or 425. After that reservation only the projectile steps.
The CPU uses the original stage map. The host supplies the single solid cell
at (784,896) reached on the left path and leaves the other sampled cells
empty. The observations do not establish behavior at other map boundaries.

A separate CPU test starts a left-facing charged Strike Chain on age 3.
The same weapon deals one point on ages 18 and 19, the first seeker releases
its slot on 20 and the next seeker reuses both fractions. It is hit on 23
and 24. The chain also damages the plant on 24..29 and 36..37. The request
is prepared directly. This comparison leaves the host weapon path open.

Run `python -B tools/parity/native_solar_flight.py` with the pinned X2 USA
image. Add `--compare-managed` to measure matching controller sources.
The [recording](managed.csv) columns after the case name are
{", ".join(cpu.FIELDS)}, events, requested. Positions and velocities
use 1/256 pixel, positive right and down. Heading retains the low 13 bits
or −1 for beams. Events use bits 0..2 for touch start, continuation and end.
Active ends at CPU retirement selection or host removal request. The
[comparison](comparison.json) counts differing samples only through the
earlier endpoint and records both endpoints separately.
"""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

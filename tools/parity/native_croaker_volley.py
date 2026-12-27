"""Compare X2 Croaker Hopper admission, slot reuse and projectile display decisions."""

import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_croaker_volley as cpu


DEST = asm.ROOT / "docs/parity/native-croaker-volley"
FILES = ("XSharp.Enemies.X2/Enemies/Functional/CroakerHopper.cs",
         "XSharp.Enemies.X2/Enemies/Functional/CroakerHopperProjectile.cs",
         "XSharp.Enemies.X2/Enemies/Functional/CroakerHopperPose.cs",
         "XSharp.Enemies.X2/X2ActorDispatcher.cs", "XSharp.Enemies.X2/Factories.cs",
         "XSharp.Enemies.X2/X2ActorCulling.cs", "XSharp.Enemies.Common/ContentEnemyRegistration.cs",
         "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs", "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
         "XSharp/Engine/BaseEngine.cs", "XSharp.Tests/X2CameraEnemyPoolTests.cs",
         "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/X2CroakerHopperReviewTests.cs",
         "tools/parity/native_probe.py", "tools/parity/native_layouts.py", "tools/parity/native_placements.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank02_actors.py",
         "tools/parity/test_x2_slidame_contact.py", "tools/parity/test_x2_croaker_weather.py",
         "tools/parity/test_x2_croaker_hop.py", "tools/parity/test_x2_croaker_toss.py",
         "tools/parity/test_x2_croaker_volley.py", "tools/parity/native_croaker_volley.py")
TRIALS = {"croaker-volley-" + "-".join(map(str, case)): case for case in cpu.CASES}
CASES = tuple(TRIALS)
CS_NAME = "X2CroakerVolleyResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2CroakerVolley"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CroakerVolleyResearch
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    public static IEnumerable<object[]> Scenarios()
    {
        foreach (int sign in new[] { -1, 1 })
        {
            yield return [sign, 254, false, 0];
            yield return [sign, 254, false, 1];
            foreach (int mask in new[] { 0, 16, 66, 146 })
                yield return [sign, mask, true, 0];
        }
    }

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void ResearchX2CroakerVolley(int sign, int mask, bool recycled, int bias)
    {
        using var fixture = new CommonEnemyIntegrationTests();
        var type = fixture.GetType();
        var engine = (BaseEngine)type.GetField("engine", Hidden)!.GetValue(fixture)!;
        object? Call(string name, params object?[] args) => type.GetMethod(name, Hidden)!.Invoke(fixture, args);
        Call("PrepareX2CameraPool", true);
        var data = (EnemyDefinition)Call("Prepare", typeof(CroakerHopper))!;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((432 + sign * 64, 864), false);
        ((Sprite)Call("Target")!).Origin = (432 + sign * 50, 948);
        var dispatcher = (X2ActorDispatcher)typeof(X2EnemyFactories)
            .GetMethod("EnsureDispatcher", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, [engine])!;
        typeof(Entity).GetMethod("NotifySpawn", Hidden)!.Invoke(dispatcher, null);
        typeof(Entity).GetMethod("PostSpawn", Hidden)!.Invoke(dispatcher, null);
        var ram = new byte[8192];
        ram[0x09CC] = (byte)bias;
        ram[0x1318] = 1; // reserve the earlier weather actor
        ram[0x1322] = 25;
        for (int i = 1; i < 8; i++)
        {
            int address = 0x1318 + 64 * i;
            if ((mask & (1 << i)) == 0) ram[address+1] = 2;
            if (recycled)
            {
                ram[address+4] = (byte)(16 + 16 * i);
                ram[address+7] = (byte)(240 - 16 * i);
            }
        }
        dispatcher.ImportInitialEnemyPool(ram);
        var pool = (ContentObjectSlotPool)typeof(X2ActorDispatcher).GetField("projectileSlots", Hidden)!
            .GetValue(dispatcher)!;
        int Free() => Enumerable.Range(0, 8).Sum(i => pool.IsVacant(i) ? 1 << i : 0);
        Assert.Equal(mask, Free());
        int Logic() => Convert.ToInt32(typeof(X2ActorDispatcher).GetProperty("CurrentLogicCounter", Hidden)!
            .GetValue(dispatcher));
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        var body = (CroakerHopper)ContentEnemyRegistration.Create(engine, data, 1, new Vector(432, 948));
        body.Condition = CroakerHopperCondition.FireOnly;
        body.Spawn();
        var resources = typeof(Sprite).GetMethod("CreateResources", Hidden)!;
        resources.Invoke(body, null);
        Call("CompleteSpawns");
        int cues = 0;
        engine.NativeSoundRequested += r => { if (r.Command == 0x2E) cues++; };
        var tick = type.GetMethod("TickCroaker", BindingFlags.Static | BindingFlags.NonPublic)!;
        for (int t = 1; t <= 87; t++)
        {
            clock.SetValue(engine, (long)t);
            tick.Invoke(null, [body, 1]);
            if (t < 87) Call("CompleteSpawns");
        }
        static Vector Launch(Sprite s) => (Vector)s.GetType().GetProperty("Launch", Hidden)!.GetValue(s)!;
        static int Raw(FixedSingle f) => (int)(f.RawValue >> 8);
        Sprite[] Pending() => engine.Entities.OfType<Sprite>()
            .Where(s => s.GetType().Name == "CroakerHopperProjectile" && s.Spawning)
            .OrderBy(s => Launch(s).Y.RawValue).ToArray();
        var shots = Pending();
        var rows = new List<int[]>();
        bool second = mask == 254 && bias == 0;
        for (int t = 87; t <= (second ? 224 : 184); t++)
        {
            clock.SetValue(engine, (long)t);
            if (t == 185)
            {
                foreach (var shot in shots) Call("FinishRemoval", shot);
                shots = [];
            }
            if (t is 88 or 223)
            {
                foreach (var shot in shots) resources.Invoke(shot, null);
                Call("CompleteSpawns");
            }
            if (t is >= 89 and <= 184 or 224)
                foreach (var shot in shots.Where(s => !s.MarkedToRemove))
                    foreach (var method in new[] { "PreThink", "DoFrame", "PostThink" })
                        typeof(Entity).GetMethod(method, Hidden | BindingFlags.Public)!.Invoke(shot, null);
            if (t > 87 && second)
            {
                tick.Invoke(null, [body, 1]);
                if (t >= 185 && shots.Length == 0) shots = Pending();
            }
            var row = new List<int> { t, Logic(), cues, shots.Length, Free() };
            for (int i = 0; i < 3; i++)
            {
                if (i >= shots.Length)
                {
                    row.AddRange(Enumerable.Repeat(-1, 7));
                    continue;
                }
                var shot = shots[i];
                int timer = (int)shot.GetType().GetField("remaining", Hidden)!.GetValue(shot)!;
                row.AddRange(new[] { Raw(Launch(shot).X), Raw(Launch(shot).Y), Raw(shot.Origin.X),
                    Raw(shot.Origin.Y), timer, shot.MarkedToRemove ? 0 : 1,
                    t is 87 or 88 or 222 or 223 || shot.MarkedToRemove ? -1 : shot.Visible ? 1 : 0 });
            }
            rows.Add(row.ToArray());
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        string key = $"{sign}-{mask}-{(recycled ? 1 : 0)}-{bias}";
        File.WriteAllText(Path.Combine(path, $"croaker-volley-{key}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    samples, _ = cpu.volley_samples(asm.load_game("X2"))
    return {key: samples[case] for key, case in TRIALS.items()}


def _check(rows, case):
    _, mask, _, bias = case
    second = mask == 254 and bias == 0
    for row in visits.require_visits(rows, 138 if second else 98, len(cpu.FIELDS), first=87):
        t, clock, cues, admitted, free = row[:5]
        if clock not in range(256) or cues < 0 or admitted not in range(4) or free not in range(256):
            raise ValueError(f"Invalid counts on {t}")
        for i in range(3):
            shot = row[5+7*i:12+7*i]
            if i >= admitted:
                if shot != [-1]*7:
                    raise ValueError(f"Missing shot has live fields on {t}")
                continue
            vx, vy, x, y, timer, alive, draw = shot
            if (min(vx, vy) < -32768 or max(vx, vy) >= 32768 or min(x, y) < 0 or max(x, y) >= 1 << 24
                    or timer not in range(256) or alive not in (0, 1) or draw not in (-1, 0, 1)):
                raise ValueError(f"Invalid projectile row on {t}")


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Incomplete projectile scenarios")
    report = {}
    for key, case in TRIALS.items():
        a, b = samples[key], measured[key]
        _check(a, case)
        _check(b, case)
        first, totals = {}, {}
        for row, host in zip(a, b, strict=True):
            for name, x, y in zip(cpu.FIELDS, row, host, strict=True):
                if x != y:
                    first.setdefault(name, dict(visit=row[0], cpu=x, managed=y))
                    totals[name] = totals.get(name, 0) + 1
        report[key] = dict(visits=len(a), nativeLaunch=a[0][3:5], managedLaunch=b[0][3:5],
                           differentVisits=sum(x != y for x, y in zip(a, b, strict=True)),
                           differingFields=totals, firstDifference=first)
    return report


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    table = []
    for key, (sign, mask, recycled, bias) in TRIALS.items():
        case = report[key]
        n, free = case["nativeLaunch"]
        h, other = case["managedLaunch"]
        table.append(f"| {sign:+d} | `{mask:02X}` | {recycled} | {bias} | {n} / {h} | "
                     f"`{free:02X}` / `{other:02X}` | {case['differentVisits']} / {case['visits']} |")
    text = f"""# X2 Croaker Hopper projectile admission and reuse

**A second volley reuses the fractions from the first flight.** Both controllers release
three shots on visits 87 and 222 with the open budget. At 222 the first two shots start
at different coordinates. The managed controller also leaves the dispatcher slots free,
so a later allocation can use a slot that the ROM would still consider occupied.

The [actor listing](../native-code/x2/x2-actor-croaker-hopper.md) covers $07:A99B
and $01:CE56. The table shows admitted shots and remaining vacancies at visit 87,
in CPU / managed order. Bit i marks a free slot at $1318 + 64i. The last column counts
visits with any difference, including slot ownership.

| Facing | Initial mask | Recycled | Bias | Shots | Free mask | Different / measured |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(table)}

## Earliest differences

- **Visit 87**. The actor reads three word pairs backwards from $06:C4DB. Each successful
  $00:DB1C takes the first vacant word. The manager imported the same eight-slot budget
  with original slots enabled, but CroakerHopper.Shoot only checks the global entity count.
  It produces all three shots even on mask 00. The single command $2E agrees in every
  case, including complete failure.
- **Visit 169**. With one extra initial count the dispatcher and $09CC both read 170.
  The CPU submits the shot at remaining time 15. The host checks FrameCounter=169 and
  hides it. This inverts all 15 final draw decisions per shot. With equal clocks all
  movement, timer and draw fields agree through expiration on 184.
- **Visit 222**. With no prepared fractions, the first two right-facing shots inherit
  (32,160) and (96,128) in units of 1/256 pixel. Facing left yields (224,160) and
  (160,128). These are the low bytes left by 96 steps of the previous volley.
  The third shot moves by whole pixels. All three managed shots start at (432,938).
  Separate recycled-slot controls show the same integer-only overwrite on the first
  release. No input corrects either trajectory after release.

## Conditions and limits

Visit zero places the first stage 02 marker at (432,948) with the player target
50 pixels to either side. The camera center is (432 ± 64,864), shifted in that direction.
[Weather](../native-croaker-weather/README.md) occupies slot zero and supplies scene 1.
The linked body starts pose 10 on visit 3. Marker 85, decision 86 and release 87 occur
after the preceding projectile scans. Initialization follows on 88 and movement on 89.
Both open cases without a counter bias run through 224. The CPU schedules both actor
pools, projectile scans and weather. The fixture supplies FireOnly, ticks the real owner
and its shots, completes their spawns at the next scan and removes them after expiration.
It reserves the weather slot on import. This is a controlled encounter, with no player
traversal, host camera streaming or measurement of rendered pixels.

The shorter runs isolate the first projectile lifetime after the same release gate.
Bias 1 changes the initial logic count. Recycled controls fork the CPU immediately
before release and assign (+4,+7)=(16+16i,240−16i) to slots 1 through 7. A reserved
slot there has header $0200, forcing the word test despite an inactive low byte.
The dispatcher receives those inactive records before simulation. A separate CPU test
covers all 256 vacancy masks at the release entry.

Each [managed record](managed.csv) starts with its case ID and carries
{", ".join(cpu.FIELDS)}. Velocities and coordinates use 1/256 pixel, positive Y down.
Missing shots use seven −1 values. The expiration row retains final coordinates and
sets alive to zero. Draw is −1 outside the live movement window. The comparison uses
the CPU draw branch and host visibility for in-range centers. It excludes pixel output.

Run `python -B tools/parity/native_croaker_volley.py` with the pinned X2 USA image
to check the [recorded comparison](comparison.json). Add `--compare-managed` to run
the fixture with the current assemblies.
"""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

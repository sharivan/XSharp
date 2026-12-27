"""Compare stage 02 Sole Solar rider transport, touch requests and beam launch heights."""

import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_solar_rider as cpu


DEST = asm.ROOT / "docs/parity/native-solar-rider"
FILES = ("XSharp.Enemies.X2/Enemies/Functional/SoleSolar.cs",
         "XSharp.Enemies.Common/ContentEnemy.cs", "XSharp.Enemies.Common/ContentEnemyRegistration.cs",
         "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/Sprite.cs",
         "XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/Enemies/Enemy.cs", "XSharp/Engine/BaseEngine.cs",
         "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/NativeEventActivationTests.cs",
         "XSharp.Tests/X2SoleSolarReviewTests.cs",
         "tools/parity/native_probe.py", "tools/parity/native_layouts.py", "tools/parity/native_placements.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank02_actors.py",
         "tools/parity/test_x2_slidame_contact.py", "tools/parity/test_x2_croaker_weather.py",
         "tools/parity/test_x2_croaker_hop.py", "tools/parity/test_x2_solar_light.py",
         "tools/parity/test_x2_solar_rider.py", "tools/parity/native_solar_rider.py")
MODES = ("Touch", "Blocked", "Rise supplied")
TRIALS = {f"solar-rider-{x}-{mode}": (x, mode) for x, mode in cpu.TRIALS}
CASES = tuple(TRIALS)
EXTRA = "events requested touching".split()
CS_NAME = "X2SolarRiderResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2SolarRider"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2SolarRiderResearch
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    public sealed class Receiver : Player
    {
        public int Request { get; set; }

        protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
        {
            Assert.IsType<SoleSolar>(attacker);
            Assert.Equal(0, Request);
            Request = damage.Floor();
            return false;
        }
    }

    [Theory]
    [InlineData(1312, 0)]
    [InlineData(1312, 1)]
    [InlineData(1312, 2)]
    [InlineData(1313, 0)]
    [InlineData(1313, 2)]
    public void ResearchX2SolarRider(int x, int mode)
    {
        using var fixture = new CommonEnemyIntegrationTests();
        var type = fixture.GetType();
        var engine = (BaseEngine)type.GetField("engine", Hidden)!.GetValue(fixture)!;
        object? Call(string name, params object?[] args) => type.GetMethod(name, Hidden)!.Invoke(fixture, args);
        engine.PlayerProfile = PlayerProfile.X2;
        engine.PlayerPhysics = PlayerPhysicsProfile.FromName("x2");
        var world = (World)Activator.CreateInstance(typeof(World), Hidden, null, [8, 8], null)!;
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, world);
        var partition = typeof(BaseEngine).GetField("partition", Hidden)!;
        partition.SetValue(engine, Activator.CreateInstance(partition.FieldType, [new Box(0, 0, 2048, 2048), 8, 8]));
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((1304, 952), false);
        var data = (EnemyDefinition)Call("Prepare", typeof(SoleSolar))!;
        var prepared = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", Hidden)!.GetValue(engine)!;
        prepared[typeof(Receiver).AssemblyQualifiedName!] = prepared[typeof(Player).AssemblyQualifiedName!];
        Receiver player = engine.Entities.Create<Receiver>(new
        {
            Origin = new Vector(x, 888 + 33 / 256.0),
            CheckTouchingEntities = mode != 1
        });
        typeof(Entity).GetProperty("Alive")!.SetValue(player, true);
        player.Health = 16;
        typeof(BaseEngine).GetField("player", Hidden)!.SetValue(engine, engine.Entities.GetReferenceTo<Player>(player));
        typeof(Player).GetMethod("CapturePhysics", Hidden)!.Invoke(player, [engine.PlayerPhysics]);
        typeof(Entity).GetMethod("UpdatePartition", Hidden)!.Invoke(player, [true]);
        var body = (SoleSolar)ContentEnemyRegistration.Create(engine, data, 0, new Vector(1304, 952));
        body.Spawn();
        typeof(Sprite).GetMethod("CreateResources", Hidden)!.Invoke(body, null);
        Call("CompleteSpawns");
        var tick = type.GetMethod("StepSoleSolar", BindingFlags.Static | BindingFlags.NonPublic)!;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        int events = 0;
        body.StartTouchEvent += (_, other) => { if (other == player) events |= 1; };
        body.TouchingEvent += (_, other) => { if (other == player) events |= 2; };
        body.EndTouchEvent += (_, other) => { if (other == player) events |= 4; };
        var commands = new List<int>();
        engine.NativeSoundRequested += r => commands.Add(r.Command);
        var rows = new List<int[]>();
        int limit = mode == 1 ? 206 : x == 1312 ? 505 : 245;
        int Raw(FixedSingle value) => (int)(value.RawValue >> 8);
        for (int t = 1; t <= limit; t++)
        {
            clock.SetValue(engine, (long)t);
            player.Request = events = 0;
            commands.Clear();
            body.Light = x == 1312
                ? t <= 21 ? SoleSolarLight.Partial : SoleSolarLight.Bright
                : t <= 106 ? SoleSolarLight.Partial : SoleSolarLight.Dark;
            tick.Invoke(null, [body, 1]);
            Assert.Equal(t, body.ControllerAge);
            Assert.Equal(mode != 1, player.CheckTouchingEntities);
            Assert.True(body.CheckTouchingEntities);
            if (mode == 2 && t is >= 53 and <= 81)
                player.Origin -= new Vector(0, 1);
            var last = commands.SingleOrDefault();
            var beam = last == 0 ? null : engine.Entities.OfType<EnemyShot>().Last();
            rows.Add([t, (int)body.Light, (int)body.Phase, Raw(body.Origin.Y), Raw(player.Origin.Y),
                body.CurrentAnimation.CurrentFrame, last, beam?.Origin.Y.Floor() ?? -1,
                events, player.Request, body.IsTouching(player) ? 1 : 0]);
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"solar-rider-{x}-{mode}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    samples = cpu.rider_samples(asm.load_game("X2"))
    return {key: samples[trial] for key, trial in TRIALS.items()}


def _timeline(rows, count, managed):
    for r in visits.require_visits(rows, count, len(cpu.FIELDS) + (len(EXTRA) if managed else 0)):
        if (r[1] not in range(4) or r[2] not in range(16) or min(r[3:5]) < 0 or max(r[3:5]) >= 1 << 24
                or r[5] not in range(17) or r[6] not in (0, 94) or (r[7] not in range(65536) if r[6] else r[7] != -1)):
            raise ValueError(f"Invalid motion or beam on visit {r[0]}")
        if managed and (r[8] not in range(8) or r[9] not in range(256) or r[10] not in (0, 1)):
            raise ValueError(f"Invalid managed contact on visit {r[0]}")
    result = dict(launches=[[r[0], r[7]] for r in rows if r[6]],
                  playerEnd=rows[-1][4], bodyRange=[min(r[3] for r in rows), max(r[3] for r in rows)])
    if managed:
        requests = [[r[0], r[9]] for r in rows if r[9]]
        result.update(firstRequest=next(iter(requests), None), requestCount=len(requests),
                      starts=[r[0] for r in rows if r[8] & 1], exits=[r[0] for r in rows if r[8] & 4])
    return result


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Incomplete rider controls")
    report = {}
    for key, (x, mode) in TRIALS.items():
        count = 206 if mode == 1 else 505 if x == 1312 else 245
        a, b = samples[key], measured[key]
        left, right = _timeline(a, count, False), _timeline(b, count, True)
        first, totals = {}, {}
        for row, host in zip(a, b, strict=True):
            for name, value, observed in zip(cpu.FIELDS, row, host[:len(row)], strict=True):
                if value != observed:
                    first.setdefault(name, dict(visit=row[0], cpu=value, managed=observed))
                    totals[name] = totals.get(name, 0) + 1
        report[key] = dict(cpu=left, managed=right, differingFields=totals, firstDifference=first)
    return report


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    table = []
    for key, (x, mode) in TRIALS.items():
        item = report[key]
        first = item["firstDifference"]
        py, by = [first.get(name, {}).get("visit", "—") for name in ("playerY256", "bodyY256")]
        launches = [", ".join(str(v) for _, v in item[side]["launches"]) or "none" for side in ("cpu", "managed")]
        start = item["managed"]["firstRequest"]
        table.append(f"| {x} | {MODES[mode]} | {py} | {by} | {start[0] if start else '—'} | "
                     f"{launches[0]} | {launches[1]} |")
    text = f"""# X2 Sole Solar rider transport

**A rider changes the direction of motion during charge.** The first four beam
requests still occur on visits 206, 305, 404 and 503. Their heights differ even
when the host receives the same 29 one-pixel steps during the initial rise.

The [body](../native-code/x2/x2-actor-sole-solar.md) starts at the stage 02
marker (1304,952). A stationary player starts at Y=888 + 33/256 with 16 HP.
Only the initial X changes between the two weather bands. The CPU runs the
weather marker in the small-object pass after the actor. The host receives
the [previously published light](../native-solar-light/README.md) before each
body step. Visit 0 is actor setup.

The three timing columns show the first positional difference on each axis
of interest and the first managed request to damage the receiver. Beam Y is
the integer origin in world pixels. A dash means no difference or request
within the specified interval.

| Player X | Control | Player Y | Body Y | Request | CPU beam Y | Managed beam Y |
| ---: | --- | ---: | ---: | ---: | --- | --- |
{chr(10).join(table)}

## Upper surface and movement

On visit 53 the body starts at Y=917. $08:CC7F sees the top edge of the
collision box. It sets +$2C to $81, marks player +$2C with bit 2 and leaves
the player's integer Y at 888. After the body moves to 916, $08:CD2E transfers
−1 pixel using the snapshot at +$24. The player's fraction stays $21.
At the end of the rise the pair is at 888 and 859 + 33/256.

- At X=1312 light becomes bright for the body on 22. The first charge moves
  downward on 143 through 184, then skips motion on carry. The second charge
  steps from 952 to 953 on 264, turns without moving on 265 and ascends on 266.
  At the other end the body reaches 888 on 444, turns on 445 and descends on
  446. Body Y minus player integer Y stays exactly 29.
- At X=1313 the small-object pass on 106 publishes light 3. The plant starts
  retracting on 107. It lowers through visit 242, carrying the player to
  923 + 33/256. The body becomes dormant on 243.
- A separate CPU control switches to partial light just after charge opens.
  The body takes half-pixel steps. The player, stem and charge effect all
  receive only changes in integer position.

## Contact controls

**Touch** allows the host partition to find a Player subclass and records every
body damage request. The receiver rejects it to preserve the test position and
HP. The first managed start event occurs on 48. The subsequent Enemy.OnTouching
path requests two damage on 49. This measures requests only. It leaves knockback,
actual HP loss and invulnerability untested. The CPU runs through these visits
with 16 HP. The host controller does not transfer the player's position.

**Blocked** starts the CPU from visit 52, sets $0A3C and advances only the
normal actor pool under the already published bright light through 206. The host
receiver has CheckTouchingEntities disabled. The first beam appears at Y=883.
**Rise supplied** moves the host receiver up one pixel after each body step on
53 through 81. Both controls isolate transport from the actor's charge logic.

The host advances the body, leaving any emitted projectiles reserved. The CPU
includes the projectile pass in its two full runs. Player input, full player
physics, hardware rendering and the ordinary approach are outside these controls.

## Reproduction

Run `python -B tools/parity/native_solar_rider.py` with the pinned X2 USA image,
or add `--compare-managed` to repeat the host tests. [Managed rows](managed.csv)
give the trial key followed by {", ".join(cpu.FIELDS + EXTRA)}.
Body and player Y use 1/256 pixel, beam Y uses −1 if absent, phase follows
SoleSolarPhase and command 94 indicates a beam request. Events bits 0, 1 and
2 are start, continued and end touch. The final two values give nominal damage
and post-pass touching status. The two full intervals end on 505 and 245.
"""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

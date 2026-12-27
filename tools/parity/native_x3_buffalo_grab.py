"""Compare X3 Buffalo grab, escape and close-range damage with the managed body."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x3_buffalo_successors as cpu


DEST = asm.ROOT / "docs/parity/native-x3-buffalo-grab"
FILES = (
    "XSharp.Bosses.X3/BlizzardBuffalo.cs", "XSharp.Bosses.X3/Controllers/BlizzardBuffaloControl.cs",
    "XSharp.Bosses.X3/Controllers/BlizzardBuffaloContact.cs", "XSharp.Bosses.X3/Controllers/BlizzardBuffaloTerrain.cs",
    "XSharp.Bosses.X3/Controllers/X3ProjectileWindow.cs", "XSharp/Engine/RNG.cs",
    "XSharpShared/Math/Fixed/Geometry/Box.cs", "XSharpShared/Math/Fixed/Geometry/Vector.cs",
    "XSharpShared/Engine/Collision/CollisionData.cs", "XSharp.Tests/X3BlizzardBuffaloControlTests.cs",
    "XSharp.Tests/X3BlizzardBuffaloTerrainTests.cs", "tools/parity/test_x3_bank01_pickups.py",
    "tools/parity/test_x3_bank03_successors.py", "tools/parity/test_x3_buffalo_successors.py",
    "tools/parity/native_x3_buffalo_grab.py",
)
SETUP = {"buffalo_" + name: values for name, values in cpu.CASES.items()}
CASES = tuple(SETUP)
COLUMNS = ("x", "y", "playerX", "playerY", "hp", "damage", "phase", "command", "step", "timer", "rngLow")
CS_NAME = "X3BuffaloGrabResearch.cs"
FILTER = "FullyQualifiedName~ResearchX3BuffaloGrab"
FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Phase = XSharp.Bosses.X3.BlizzardBuffaloControl.Phase;

namespace XSharp.Tests;

public sealed class ResearchX3BuffaloGrab
{
    [Fact]
    public void RecordBodyVisits()
    {
        foreach (var (name, rematch, presses) in new[]
        {
            ("stage02", false, 0), ("stage0c", true, 0), ("three", false, 3), ("four", false, 4)
        })
        {
            int left = rematch ? 3328 : 5888, top = rematch ? 1024 : 768;
            int y = top + (rematch ? 159 : 143);
            Vector player = (left + 128, y);
            Vector placement = rematch ? (3456, 1152) : (6048, 880);
            var body = new BlizzardBuffaloControl(placement, rematch);
            var rng = (RNG)Activator.CreateInstance(typeof(RNG),
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public,
                null, [(ushort)0x8AAC], null)!;

            CollisionData Material(int px, int py)
            {
                if (px < left + 16) return rematch ? CollisionData.SOLID : CollisionData.DOOR;
                if (px >= left + 496 || py >= y + 33) return CollisionData.SOLID;
                return CollisionData.NONE;
            }
            BlizzardBuffaloTerrain.Contact Resolve(Vector proposed, Vector movement) =>
                BlizzardBuffaloTerrain.Resolve(proposed, movement, Material);

            List<int[]> rows = [];
            for (int t = 0; t < (presses == 4 ? 626 : 630); t++)
            {
                int camera = System.Math.Clamp(player.X.Floor() - 128, left, left + 256);
                Box target = new(player, new Vector(-6, -15), new Vector(6, 13));
                bool overlap = body.State == Phase.GrabRun &&
                    BlizzardBuffaloContact.CanGrab(body.Origin + body.Velocity, target, false);
                var input = new BlizzardBuffaloControl.Input((camera, top), player,
                    Struggle: t >= 451 && t < 451 + presses, GrabContact: overlap,
                    MusicEnabled: false, Terrain: Resolve);
                var result = body.Advance(input, () => (byte)rng.NextValue());
                if (result.HeldPlayer is { } held) player = held;
                var (primary, command, step) = Dispatch(body.State);
                rows.Add([t, body.Origin.X.Floor(), body.Origin.Y.Floor(),
                    player.X.Floor(), player.Y.Floor(), body.Health, body.ContactDamage,
                    primary, command, step, body.Timer, rng.Value & 255]);
            }
            string dest = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
            File.WriteAllText(Path.Combine(dest, "buffalo_" + name + ".json"), JsonSerializer.Serialize(rows));
        }
    }

    private static (int, int, int) Dispatch(Phase state) => state switch
    {
        Phase.Loading => (0, 2, 0),
        Phase.PreparingEntry => (0, 4, 0),
        Phase.Entering => (0, 4, 2),
        Phase.Braking => (0, 4, 4),
        Phase.Announcing => (0, 4, 6),
        Phase.Filling => (0, 4, 8),
        Phase.WaitingForAction => (2, 2, 0),
        Phase.Choosing => (2, 0, 0),
        Phase.PreparingCharge => (2, 4, 0),
        Phase.Charging => (2, 4, 2),
        Phase.ChargePause => (2, 4, 4),
        Phase.ChargeRecovery => (2, 4, 6),
        Phase.PreparingGrab => (2, 10, 0),
        Phase.GrabRun => (2, 10, 2),
        Phase.Carrying => (2, 10, 4),
        Phase.ReleasedRun => (2, 10, 6),
        Phase.Slam => (2, 10, 8),
        Phase.GrabRecovery => (2, 10, 10),
        _ => throw new InvalidOperationException($"Unexpected controller state {state}")
    };
}
"""


def native():
    return {"buffalo_" + name: rows for name, rows in cpu.buffalo_runs(asm.load_game("X3")).items()}


def _events(key, rows):
    stage, pulses = SETUP[key]
    _, x, y, left, top = cpu.ROOMS[stage]
    length = 626 if pulses == 4 else 630
    visits.require_visits(rows, length, 12, 0)
    if rows[0][1:5] != [x, y, left + 128, top + (143 if stage == 2 else 159)]:
        raise ValueError("Wrong room or initial coordinates")
    for row in rows:
        if any(not 0 <= v <= 65535 for v in row[1:5]) or any(not 0 <= v <= 255 for v in row[5:]):
            raise ValueError("Unexpected word or byte in a body visit")
        if row[5] > 127:
            raise ValueError("Use HP without the high update bit")

    def first(state):
        return next((r[0] for r in rows if tuple(r[7:10]) == state), None)

    return dict(grab=first((2, 10, 4)), escape=first((2, 10, 6)), slam=first((2, 10, 8)),
                recovery=first((2, 10, 10)), finalDamage=rows[-1][6])


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Expected the four Buffalo scenarios")
    results = {}
    for key in CASES:
        a, b = samples[key], observations[key]
        data = dict(count=len(a), native=_events(key, a), managed=_events(key, b))
        for c, field in enumerate(COLUMNS, 1):
            diff = [[r[0], r[c], s[c]] for r, s in zip(a, b) if r[c] != s[c]]
            data[field] = dict(different=len(diff), first=diff[0] if diff else None,
                               last=diff[-1] if diff else None)
        results[key] = data
    return results


def documents(samples, observations, hashes=None):
    outcomes = analyze(samples, observations)
    table, comparison = [], []
    for key, info in outcomes.items():
        stage, pulses = SETUP[key]

        def pair(field):
            return "/".join(str(value) if value is not None else "–"
                            for value in (info["native"][field], info["managed"][field]))

        table.append(f"| {stage:02X} | {pulses} | {info['count']} | {pair('grab')} | {pair('escape')} | "
                     f"{pair('slam')} | {pair('recovery')} |")
        delta = info["damage"]
        begin, end = delta["first"], delta["last"]
        first = f"t{begin[0]} ({begin[1]}/{begin[2]})" if begin else "–"
        last = f"t{end[0]} ({end[1]}/{end[2]})" if end else "–"
        other = ", ".join(f"{field} ({info[field]['different']})"
                          for field in COLUMNS if field != "damage" and info[field]["different"]) or "none"
        comparison.append(f"| {stage:02X} | {pulses} | {delta['different']} | {first} | {last} | {other} |")

    message = f"""# X3 Blizzard Buffalo, release and contact damage

Use the first active body dispatch as t0. Every pair is SNES CPU / XSharp.
A dash means the controller never entered that state in the sample. The
position, action and counter rows end at the next choice after the grab.
The comparison covers 2,516 paired visits in the reviewed USA image.

| Stage | Pulses | Visits | Grab | Escape | Slam | Recovery |
| --- | ---: | ---: | --- | --- | --- | --- |
{chr(10).join(table)}

## Nominal contact damage

The first and last differences include the values in parentheses. The
last column lists any other mismatched fields and their counts.

| Stage | Pulses | Differences | First | Last | Other fields |
| --- | ---: | ---: | --- | --- | --- |
{chr(10).join(comparison)}

- [Entry](../native-code/x3/x3-shared-03c8b8.md) runs through helper creation,
  approach, the old pose markers and HP fill. The first
  [decision](../native-code/x3/x3-shared-03caa7.md) at t246 seeds the shared
  counter with one. The left impact at t310 starts the 60-visit pause. That
  counter survives until capture. Three pulses produce four on the first
  check at t480. Four pulses produce five and allow escape.
- In the [grab controller](../native-code/x3/x3-blizzard-buffalo.md)
  the carried target follows the proposed X before the wall correction.
  On impact the owner writes 5 at `$03:CCA1`. Four visits later
  `$03:CCD6` branches to `$03:CCC5`, skipping the store of 3 at
  `$03:CCC3`. A previously escaped run reaches that store. On an
  uninterrupted slam route, recovery and the next waiting action retain
  5 until `$03:CB23` on t629. In the recorded .NET 9 source, both
  recovery paths in `BlizzardBuffaloControl` call `RecoverGrab`, which
  sets `ContactDamage` to 3. The adjacent managed unit test explicitly
  expects 3 at slam expiry.
- [Contact controls](../native-code/x3/x3-shared-03cb75.md) fork the
  stationary target independently for one visit at t575, 578, 579,
  599, 628 and 629. Removing only the ordinary contact gate at
  `$0A43` allows the CPU routine at `$04:CD6A` to take 16 HP to 11
  on the first five visits, or to 13 on the last one. All gated copies
  remain at 16. No player update or invulnerability progression follows a
  hit. The managed fixture measures the controller property only. Actual
  managed HP loss and a normal player's position after release remain open.

## Reproduce

1. Set `XSHARP_TEST_ROM_X3` to the reviewed image. The native test uses
   the unmodified static foreground and type-three event 124 in stage 02
   or 75 in stage 0C. It supplies the actor directly to `$00:DD10`.
   Grant the synchronous command and any rematch loader completion by t1.
   Keep the player stationary until the body moves it, suppress ordinary
   damage, and omit other actors and player input processing. Use RNG
   seed `$8AAC`. Count body visits independently of interrupts.
2. The managed control calls `Advance`, the engine RNG, the terrain
   resolver and the overlap predicate. Supply flat ground at Y+33,
   walls outside [left+16, left+496), a door on the left in stage 02 and
   solid walls elsewhere. Use left/top (5888,768) or (3328,1024) and
   Y=911 or 1183. The target starts at left+128 and Y. Its box spans
   offsets (−6,−15) through (6,13). Both runs clamp camera left to the
   two-scene bounds around the previous target. Struggle inputs start
   on t451 and occupy consecutive visits. The managed sample excludes
   the scene, graphics, projectile retirement and external damage.
3. Run `python -B tools/parity/native_x3_buffalo_grab.py` to replay the
   CPU sample against the checked recording. Add `--compare-managed`
   to run the .NET fixture. Also add `--write` only to replace results.
   The original measurement used a small test project referencing
   previously built research assemblies.

CSV rows have no header. Read case, t, body X/Y, target X/Y, body HP,
nominal damage, phase, action, step, timer and RNG low byte. Phase,
action and step project the managed state onto the reviewed native
dispatch tables. The last two columns are a byte each. In
`comparison.json`, differences give [t, native value, managed value].
"""
    output = visits.pack(("X3",), FILES, CASES, observations, outcomes, message, hashes)
    output["native.csv"] = "".join(
        ",".join(map(str, (key, *row))) + "\n" for key in CASES for row in samples[key])
    return output


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

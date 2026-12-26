"""Compare X3 enemy gravity reactions, release ordering and effect draw costs."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x3_gravity_reactions as cpu


DEST = asm.ROOT / "docs/parity/native-gravity-reactions"
FILES = (
    "XSharp/Engine/Entities/Enemies/EnemyGravityWell.cs", "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/Weapons/X3GravityWellWeapon.cs", "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/Players/X3GravityReaction.cs",
    "XSharp/Engine/Players/X3GravityWellData.g.cs", "XSharp/Engine/RNG.cs",
    "XSharpShared/Engine/Enemies/Native/NativeAim32.cs", "XSharp/Engine/Entities/EntityFactory.cs",
    "XSharp.Tests/GravityWellReceiverTests.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Tests/FrostShieldIntegrationTests.cs", "tools/parity/test_x3_gravity_reactions.py",
    "tools/parity/native_gravity_reactions.py",
)
CASES = ("pullRight", "pullLeft", "pullNoParts", "shake", "shakeParts", "lift",
         "pullLost", "liftLost", "shakeLost", "pullLate", "liftLate")
CS_NAME = "GravityReactionsResearch.cs"
FILTER = "FullyQualifiedName~ResearchGravityReactions"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Field = XSharp.Tests.LadderGapPhysicsTests.GravityFieldProbe;
using static XSharp.Engine.Players.GravityWellReaction;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class GravityReactionsResearch
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    public sealed class Receiver : Enemy
    {
        public int Calls;
        public GravityWellReaction Response;
        public override GravityWellReaction GetGravityWellReaction(bool charged) => Response;
        protected override void OnThink() => Calls++;
        protected override void OnExplode() { }
        protected override void DropItems() { }
        protected override void DoPhysics() { }
        public void Prepare()
        {
            breakable = true;
            Origin = (128.5, 100);
            Velocity = (1, 2);
        }
    }

    [Fact]
    public void ResearchGravityReactions()
    {
        (string key, GravityWellReaction reaction, int fieldX, int lost)[] scenarios =
        [
            ("pullRight", Pull, 248, -1), ("pullLeft", Pull, 8, -1), ("pullNoParts", Pull, 248, -1),
            ("shake", Shake, 248, -1), ("shakeParts", Shake, 248, -1), ("lift", Lift, 248, -1),
            ("pullLost", Pull, 248, 1), ("liftLost", Lift, 248, 1), ("shakeLost", Shake, 248, 1),
            ("pullLate", Pull, 248, 31), ("liftLate", Lift, 248, 31)
        ];
        var clock = typeof(BaseEngine).GetProperty("FrameCounter")!;
        var bind = typeof(Enemy).GetMethod("BindGravityWell", Private)!;
        var steps = new[] {"PreThink", "DoFrame", "PostThink"}.Select(
            name => typeof(Entity).GetMethod(name, Private)!).ToArray();
        foreach (var (key, reaction, fieldX, lost) in scenarios)
        {
            using var host = new LadderGapPhysicsTests();
            typeof(LadderGapPhysicsTests).GetMethod("PrepareFrostShield", Private)!.Invoke(host, null);
            var engine = BaseEngine.Engine;
            engine.Camera.Size = (256, 224);
            engine.Camera.LeftTop = (0, 0);
            var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
                .GetField("precacheActions", Private)!.GetValue(engine)!;
            foreach (var type in new[] {typeof(Field), typeof(Receiver)})
            {
                var action = (PrecacheAction)typeof(PrecacheAction)
                    .GetConstructor(Private, null, [typeof(Type)], null)!.Invoke([type]);
                typeof(PrecacheAction).GetProperty("Called")!.SetValue(action, true);
                actions[type.AssemblyQualifiedName!] = action;
            }
            var source = engine.Entities.Create<Field>().Target;
            var target = engine.Entities.Create<Receiver>().Target;
            typeof(Entity).GetProperty("Alive")!.SetValue(source, true);
            typeof(Entity).GetProperty("Alive")!.SetValue(target, true);
            source.Origin = (fieldX, 100);
            target.Response = reaction;
            target.Prepare();
            bind.Invoke(target, [source, reaction == Lift, (byte)1]);
            var rng = (RNG) typeof(RNG).GetConstructor(Private, null, [typeof(ushort)], null)!
                .Invoke([(ushort)0x5678]);
            typeof(BaseEngine).GetProperty("RNG")!.SetValue(engine, rng);
            int draws = 0;
            engine.RNG.Advanced += (_, _) => draws++;
            List<int[]> lines = [];
            int last = lost == 1 ? 1 : reaction == Lift ? 66 : 60;
            for (int t = 0; t <= last; t++)
            {
                if (t == lost) source.FieldActive = false;
                clock.SetValue(engine, (long)t);
                int before = target.Calls;
                int previous = engine.Entities.Count;
                draws = 0;
                foreach (var f in steps) f.Invoke(target, null);
                lines.Add([t, target.Origin.X.RawValue >> 8, target.Origin.Y.RawValue >> 8,
                           target.Velocity.X.RawValue >> 8, target.Velocity.Y.RawValue >> 8,
                           draws, (int)engine.RNG.Value, engine.Entities.Count - previous,
                           target.Broke ? 1 : 0, target.Calls - before]);
            }
            string dest = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
            File.WriteAllText(Path.Combine(dest, key + ".json"), JsonSerializer.Serialize(lines));
        }
    }
}
"""


def native():
    return cpu.gravity_runs(asm.load_game("X3"))


def _checked(name, samples):
    _, charged, _, lost = cpu.CASES[name]
    count = 2 if lost == 1 else 67 if charged else 61
    seed = 0x5678
    for row in visits.require_visits(samples, count, 10, 0):
        _, x, y, vx, vy, draws, word, spawns, defeat, normal = row
        if not (-0x800000 <= x < 0x800000 and -0x800000 <= y < 0x800000
                and -0x8000 <= vx < 0x8000 and -0x8000 < vy <= 0x8000):
            raise ValueError("Position or velocity out of range")
        if not (0 <= draws <= 256 and 0 <= spawns <= 40 and defeat in (0, 1) and normal in (0, 1)):
            raise ValueError("Invalid event count or state")
        for _ in range(draws):
            high = ((seed * 3) >> 8) & 255
            seed = (high << 8) | ((seed + high) & 255)
        if seed != word:
            raise ValueError("Draw count and RNG word disagree")
    return samples


def analyze(source, measured):
    if set(source) != set(CASES) or set(measured) != set(CASES):
        raise ValueError("Missing or unexpected Gravity Well case")
    result = {}
    for case in CASES:
        left, right = _checked(case, source[case]), _checked(case, measured[case])
        record = {"visits": len(left)}
        for key, start, end in (("motion", 1, 5), ("rng", 5, 7), ("parts", 7, 8),
                                ("defeat", 8, 9), ("normal", 9, 10)):
            mismatch = [i for i, (a, b) in enumerate(zip(left, right)) if a[start:end] != b[start:end]]
            first = None
            if mismatch:
                i = mismatch[0]
                first = dict(t=i, native=left[i][start:end], managed=right[i][start:end])
            record[key] = dict(different=len(mismatch), first=first)
        for name, rows in (("native", left), ("managed", right)):
            record[name] = {key: [r[0] for r in rows for _ in range(r[column])]
                            for key, column in (("draws", 5), ("parts", 7), ("defeat", 8), ("normal", 9))}
        result[case] = record
    return result


def documents(samples, observations, hashes=None):
    out = analyze(samples, observations)
    size = sum(row["visits"] for row in out.values())
    motion = sum(row["motion"]["different"] for row in out.values())
    defeat = sum(row["defeat"]["different"] for row in out.values())
    normal = sum(row["normal"]["different"] for row in out.values())

    def costs(side, key):
        return sum(len(row[side][key]) for row in out.values())

    def pair(row, key):
        return " / ".join(", ".join(map(str, row[side][key])) or "–" for side in ("native", "managed"))

    lines = []
    for case, row in out.items():
        actor, _, _, lost = cpu.CASES[case]
        lines.append(f"| {case} | `${actor:02X}` | {lost if lost > 0 else '–'} | {row['visits']} | "
                     f"{pair(row, 'draws')} | {pair(row, 'parts')} | {pair(row, 'defeat')} | {pair(row, 'normal')} |")
    table = "\n".join(lines)
    message = f"""# X3 Gravity Well reactions and release timing

Across **{size} enemy visits** the comparisons found {motion} position or
velocity differences and {defeat} differences in the defeat signal.
The CPU made **{costs("native", "draws")} RNG draws** and allocated
{costs("native", "parts")} fragments. The managed test receiver made
{costs("managed", "draws")} draws and added {costs("managed", "parts")} entities.
Ordinary updates differed on {normal} visits.

Each pair lists **CPU / .NET** visit numbers. Visit zero starts the reaction.
Withdrawal clears the native source active byte or the test field’s active
flag immediately before the indicated visit. A dash means no event.

| Case | Native ID | Withdrawal | Visits | RNG draws | Parts | Defeat | Ordinary update |
| --- | --- | ---: | ---: | --- | --- | --- | --- |
{table}

## Interpretation

- [Pull](../native-code/x3/x3-shared-02db76.md) tries a fragment after
  moving on t38 and t46. [Shake and lift](../native-code/x3/x3-shared-02dc83.md)
  try before the shake on t8 and t16. Each
  [request](../native-code/x3/x3-shared-02dc4d.md) consumes a draw before
  the fragment table or slot capacity can reject it. The seed proceeds
  from `$5678` to `$037B` and then `$0A85` even for IDs `$06` and
  `$1F`, which admit no fragment. An RNG difference persists across many
  subsequent rows. Those rows do not represent additional draws.
- On a t1 loss the native wrapper selects mode eight, posts the actor and
  exits the reaction. The historical managed `EnemyGravityWell` calls the
  ordinary frame during that visit. The t31 controls remove the source after
  the first phase and leave both field coordinates intact. They do not
  exercise reuse of the source address.
- A separate **CPU-only** control runs Blady at the first stage 03 placement
  (3184,2384), on the original foreground, with fixed camera (3056,2272),
  player (3088,2384) and supplied field (3120,2360). The full 60-count
  delay admits 59 ordinary visits. Pass 60 starts capture at (3125,2391).
  Clearing the source on pass 61 selects mode eight without moving.
  The first ordinary callback resumes on pass 62 at (3124,2392).
  This verifies the extra visit on that body and does not establish a route.

## Controlled setup

1. Use the US image. Initialize the receiver via `$02:E15C`, supply the
   source in `$10D8` and execute the binding scan at `$01:A506` or
   `$01:B9DA`. Shorten the ordinary delay to its final count, as for the
   charged delay. Dispatch the actual enemy via `$00:D9CB`. Use camera
   (0,0), initial position (128.5,100), velocity (1,2), field (248,100)
   or (8,100) for the left control, and `$09CC` equal to the visit index.
   No other actor, effect or weapon updates consume the seed.
2. The .NET 9 fixture uses a **synthetic enemy** and the field probe from
   GravityWellReceiverTests. Supply the corresponding pull, shake or lift
   response directly and call `BindGravityWell` with one remaining tick.
   Run PreThink, DoFrame and PostThink. The receiver counts OnThink and
   suppresses ordinary physics, explosions and rewards. This isolates the
   base reaction. The fixture does not load enemy art or instantiate the
   concrete Blady controller. The historical run used prebuilt assemblies.
3. The CPU defeat signal is primary mode four. The managed signal is
   `Broke`. Parts count native slot allocations or the change in managed
   entity count over the visit. Subsequent rendering and destruction are
   outside these observations.
4. With `XSHARP_TEST_ROM_X3` set, replay
   `python -B tools/parity/native_gravity_reactions.py`.
   Add `--compare-managed` for a clean managed run. Use `--write` only
   with a fresh managed run to update the recording.

Both CSV files have no header. Fields are case, visit, X, Y, VX, VY,
draw count, RNG word, parts, defeat and ordinary-update flag. Positions
and velocities are signed, in 1/256 pixels with positive Y downward.
"""
    docs = visits.pack(("X3",), FILES, CASES, observations, out, message, hashes)
    docs["native.csv"] = "".join(
        ",".join(map(str, (name, *row))) + "\n" for name in CASES for row in samples[name])
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

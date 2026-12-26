"""Check the X3 Frog's descent test and stored swim acceleration across the water surface."""
import sys

import annotated_routines as asm
import native_visit_reports as visits

DEST = asm.ROOT / "docs/parity/native-frog-swim"
FILES = ("XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs",
         "XSharp/Engine/Entities/Objects/X3RideArmorMotion.cs", "XSharp/Engine/X3Water.cs",
         "XSharp.Tests/LadderGapPhysicsTests.cs", "XSharp.Tests/FrostShieldIntegrationTests.cs",
         "XSharp.Tests/X3RideArmorMotionTests.cs", "XSharp.Tests/X3RideArmorSlotTests.cs",
         "tools/parity/test_x3_frog_motion.py", "tools/parity/native_frog_swim.py")
SCENARIOS = [(384, 0), (6080, 0)] + [(384, t) for t in range(27, 47)]
CASES = [f"frog-{x}-{pulse}" for x, pulse in SCENARIOS]
FIELDS = "visit action x y vx vy gravity wet strokes window renewed".split()
FILTER = "FullyQualifiedName~ResearchFrogVisits"
CS_NAME = "FrogResearch.cs"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(384,0)]
    [InlineData(6080,0)]
    [InlineData(384,27)]
    [InlineData(384,28)]
    [InlineData(384,29)]
    [InlineData(384,30)]
    [InlineData(384,31)]
    [InlineData(384,32)]
    [InlineData(384,33)]
    [InlineData(384,34)]
    [InlineData(384,35)]
    [InlineData(384,36)]
    [InlineData(384,37)]
    [InlineData(384,38)]
    [InlineData(384,39)]
    [InlineData(384,40)]
    [InlineData(384,41)]
    [InlineData(384,42)]
    [InlineData(384,43)]
    [InlineData(384,44)]
    [InlineData(384,45)]
    [InlineData(384,46)]
    public void ResearchFrogVisits(int x, int pulse)
    {
        int y = x == 384 ? 1759 : 991;
        var pilot = PrepareFrostShield();
        PrepareRideArmorSprites();
        var boundary = new Moq.Mock<XSharp.Engine.IO.IRomLevelRuntime>();
        boundary.SetupGet(r => r.Type).Returns((byte)OriginalGame.X3);
        Set("mmx", boundary.Object);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)4);
        engine.Camera.SetOrigin((x + 128, y + 96), false);
        Assert.Equal(OriginalGame.X3, engine.CurrentGame);
        Assert.Equal(960, X3Water.Surface(engine.CurrentStage, x - 128, true));
        engine.UseOriginalObjectSlots = true;
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var pose = new byte[256];
        for (int i = 0; i < 128; i += 2) pose[i] = 128;
        pose[128] = 255;
        typeof(BaseEngine).GetProperty("RideArmorScripts",flags)!.SetValue(engine,pose);
        var pool = engine.X3WeaponPool().Pool;
        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        armor.Alive = true;
        armor.Origin = (x,y);
        armor.Direction = Direction.RIGHT;
        armor.Health = 32;
        var type = typeof(ChimeraRideArmor);
        type.GetField("rider", flags)!.SetValue(armor,engine.Entities.GetReferenceTo<Player>(pilot));
        type.GetProperty(nameof(ChimeraRideArmor.Model))!.SetValue(armor,RideArmorModels.Frog);
        armor.CreateResources();
        type.GetMethod("Enter",flags)!.Invoke(armor,[ChimeraState.Idle]);
        armor.ApplySolidContact(pilot, Direction.DOWN, 0, 0);
        Assert.True(armor.Landed);
        var motion = (X3RideArmorMotion)type.GetField("motion",flags)!.GetValue(armor)!;
        var think = type.GetMethod("OnThink",flags)!;
        var physics = type.GetMethod("DoPhysics",flags)!;
        var gravity = type.GetProperty("VehicleGravity",flags)!;
        int Counter(string name) => (int)typeof(X3RideArmorMotion).GetField(name,flags)!.GetValue(motion)!;
        var rows = new List<int[]>();
        int end = pulse != 0 ? pulse : x == 384 ? 46 : 30;
        for (int t = 1; t <= end; t++)
        {
            var keys = t == 1 || t == pulse ? Keys.DASH : Keys.NONE;
            if (t == 2) type.GetField("solidSides",flags)!.SetValue(armor, Direction.NONE);
            armor.ReadRiderInput(pilot, keys, keys);
            int previous = Counter("strokes");
            think.Invoke(armor,null);
            physics.Invoke(armor,null);
            Assert.False(armor.MarkedToRemove);
            int action = armor.Phase switch
            {
                ChimeraState.Swimming => 36, ChimeraState.Falling => 24,
                ChimeraState.Jumping => 8, ChimeraState.Landing => 10,
                _ => throw new InvalidOperationException(armor.Phase.ToString())
            };
            int strokes = Counter("strokes");
            int window = Counter("thrustTicks");
            int renewed = t == pulse && previous == strokes + 1 && window == 16 && armor.Velocity.Y < 0 ? 1 : 0;
            rows.Add([t, action, armor.Origin.X.RawValue >> 8, armor.Origin.Y.RawValue >> 8,
                      armor.Velocity.X.RawValue >> 8, armor.Velocity.Y.RawValue >> 8,
                      ((FixedSingle)gravity.GetValue(armor)!).RawValue >> 8, motion.Submerged ? 1 : 0,
                      strokes, window, renewed]);
        }
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        var file = $"frog-{x}-{pulse}.json";
        System.IO.File.WriteAllText(System.IO.Path.Combine(root, file), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    from test_x3_frog_motion import frog_swim

    batches = frog_swim(asm.load_game("X3"))
    return {f"frog-{x}-{pulse}": [[sample[k] for k in FIELDS] for sample in rows]
            for (x, pulse), rows in batches.items()}


def first(rows, condition):
    return next((r[0] for r in rows if condition(r)), None)


def analyze(samples, observations):
    for group in (samples, observations):
        if set(group) != set(CASES):
            raise ValueError("Expected two controls and 20 independent pulses")
        for key, (x, pulse) in zip(CASES, SCENARIOS, strict=True):
            rows = visits.require_visits(group[key], pulse or (46 if x == 384 else 30), len(FIELDS))
            if pulse and rows[:-1] != group["frog-384-0"][:pulse-1]:
                raise ValueError(f"Different history before {key}")
            for t, action, _, _, _, _, _, wet, strokes, window, renewed in rows:
                if (wet not in (0, 1) or renewed not in (0, 1) or (renewed and (pulse != t or action != 36))
                        or min(strokes, window) < 0):
                    raise ValueError(f"Inconsistent state in {key} at visit {t}")
    edges = []
    for pulse in range(27, 47):
        key = f"frog-384-{pulse}"
        n, m = samples[key][-1], observations[key][-1]
        edges.append([pulse, n[-1], m[-1], n[1], m[1], n[5], m[5], n[8], m[8], n[9], m[9]])
    controls = []
    for key in CASES[:2]:
        n, m = samples[key], observations[key]
        def pair(condition):
            return [first(block, condition) for block in (n, m)]

        def delta(index, common=False):
            return next((a[0] for a, b in zip(n, m, strict=True) if a[index] != b[index]
                         and (not common or a[1] == b[1] == 36)), None)

        controls.append(dict(scenario=key, firstDry=pair(lambda r: not r[7]),
                             firstFall=pair(lambda r: r[1] == 24), firstYDifference=delta(3),
                             firstWindowDifferenceWhileSwimming=delta(9, True),
                             firstGravityDifferenceWhileSwimming=delta(6, True)))
    return controls, edges


def documents(samples, observations, hashes=None):
    controls, edges = analyze(samples, observations)
    accepted = [[r[0] for r in edges if r[i]] for i in (1, 2)]
    mismatches = [r[0] for r in edges if r[1] != r[2]]
    report = dict(controls=controls, nativeRenewals=accepted[0], managedRenewals=accepted[1],
                  differentDecisions=mismatches)

    def show(ts):
        return ", ".join(map(str, ts)) if ts else "none"

    def pair(ts):
        return " / ".join(str(v or "—") for v in ts)

    md = f"""# X3 Frog swim renewal and surface crossing

[CPU branches](../native-code/x3/x3-shared-039815.md) ·
[Vehicle controller](../../../XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs) ·
[Input decision](../../../XSharp/Engine/Entities/Objects/X3RideArmorMotion.cs) ·
[Pulse table](renewals.csv)

Second Dash edges on independent deep-water visits 27 through 46 give
**{len(mismatches)} different renewal decisions**. The two no-input
continuations measure how the same first stroke ends.

- CPU accepts visits {show(accepted[0])}.
- Managed code accepts visits {show(accepted[1])}.
- Different decisions occur at visits {show(mismatches)}.

| Origin | First dry CPU / C# | First fall CPU / C# | First differing Y | First differing window while swimming | First differing gravity while swimming |
| --- | --- | --- | ---: | ---: | ---: |
"""
    for label, case in zip(("(384,1759)", "(6080,991)"), controls, strict=True):
        md += (f"| {label} | {pair(case['firstDry'])} | {pair(case['firstFall'])} | "
               f"{case['firstYDifference'] or '—'} | {case['firstWindowDifferenceWhileSwimming'] or '—'} | "
               f"{case['firstGravityDifferenceWhileSwimming'] or '—'} |\n")
    md += """
## What the traces distinguish

With the original foreground and a right-facing pilot, the first Dash
sets a velocity of 376 right and 832 up. Visit 27 finishes with zero
vertical velocity. At `$03:98A7`, BPL includes zero. The CPU first moves
down on visit 28 without spending the window. Only the next visit can
consume it. An edge with one tick left still reaches `$03:98C1`, restores
16 ticks and consumes one of five renewals. This visit skips integration.
With no edge, a tick starting at zero clears the budget. Falling is
selected on the following visit.

The surface run separately tests the acceleration in `$0CE6`. The first
dry result at `$0D14` happens on visit 8 with both bodies at the same
pre-movement position. The CPU continues the stroke with acceleration
32 through the fall decision on 29, then stores 64 on 30. Check the
velocity increment as well as the reported property. The managed
`VehicleGravity` is a candidate value after the physics call. A falling
state may reassign the timer for another purpose. Window and gravity
comparisons in the table therefore require both actions to remain 36.

## Scope and reproduction

- Native setup uses stage 4, `$1F53=1`, camera (X−128,Y−160) and 22
  boarding visits. Visit 1 is the first occupied idle dispatch. The
  managed setup supplies the matching pose, rider, support and type,
  calls the actual rider input, think and physics methods, and removes
  support on visit 2. It uses synthetic sprites and a level stub.
  Neither path simulates the complete stage scheduler or the renderer.
- [CPU](native.csv) and [managed](managed.csv) rows start with the case
  name, then `visit action x y vx vy gravity wet strokes window renewed`.
  Coordinates and velocities use 1/256 pixel units with Y positive down.
  Swimming maps to 36 and falling to 24. CPU renewal records entry to
  the impulse. Managed renewal requires an edge, one fewer stroke, 16
  ticks and upward velocity. Every pulse repeats the no-pulse history
  up to the preceding visit on its own side.
- Run `python -B tools/parity/native_frog_swim.py` with the X3 image
  configured. Add `--compare-managed` for a new .NET run and `--write`
  to accept that result. This comparison covers the X3 Frog only.
"""
    docs = visits.pack(["X3"], FILES, CASES, observations, report, md, hashes)
    docs["native.csv"] = visits.table(["case", *FIELDS], ([key, *r] for key in CASES for r in samples[key]))
    docs["renewals.csv"] = visits.table(["visit", "nativeRenewal", "managedRenewal", "nativeAction",
                                        "managedAction", "nativeVy", "managedVy", "nativeStrokes",
                                        "managedStrokes", "nativeWindow", "managedWindow"], edges)
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

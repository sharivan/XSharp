"""Compare the first decision on landing and the first vertical dash-jump update."""
import sys

import annotated_routines as asm
import native_visit_reports as visits


DEST = asm.ROOT / "docs/parity/native-kangaroo-inputs"
ENTITY = "XSharp/Engine/Entities/Objects/ChimeraRideArmor"
FILES = (ENTITY+".cs", ENTITY+".Combat.cs", ENTITY+".Kangaroo.cs",
         "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/NativeRideArmor.cs", "XSharp/Engine/Keys.cs",
         "XSharp.Tests/LadderGapPhysicsTests.cs", "XSharp.Tests/FrostShieldIntegrationTests.cs",
         "XSharp.Tests/X3RideArmorSlotTests.cs", "tools/parity/test_x3_vehicle_controls.py",
         "tools/parity/native_kangaroo_inputs.py")
PULSES = {0: "None", 0x8000: "Jump", 0x8800: "Up + Jump", 0x4000: "Shot",
          0xC000: "Jump + Shot", 128: "Dash", 256: "Right", 512: "Left"}
DIRECTIONS = (0, 256, 512)
ACTIONS = {2: "Idle", 4: "Walking", 6: "Punch", 8: "Jumping", 10: "Landing",
           14: "Dashing", 22: "Dismounting", 24: "Falling"}
LANDING = [(t, b) for t in range(54, 71) for b in (PULSES if t == 55 else [0x8000])]
CASES = [f"ride-{t}-{b}" for t, b in LANDING] + [f"ride-0-{b}" for b in DIRECTIONS]
CS_NAME = "RideResearch.cs"
FILTER = "FullyQualifiedName~ResearchRideVisits"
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
    [InlineData(54, 0x8000)]
    [InlineData(55, 0x0000)]
    [InlineData(55, 0x8000)]
    [InlineData(55, 0x8800)]
    [InlineData(55, 0x4000)]
    [InlineData(55, 0xC000)]
    [InlineData(55, 0x0080)]
    [InlineData(55, 0x0100)]
    [InlineData(55, 0x0200)]
    [InlineData(56, 0x8000)]
    [InlineData(57, 0x8000)]
    [InlineData(58, 0x8000)]
    [InlineData(59, 0x8000)]
    [InlineData(60, 0x8000)]
    [InlineData(61, 0x8000)]
    [InlineData(62, 0x8000)]
    [InlineData(63, 0x8000)]
    [InlineData(64, 0x8000)]
    [InlineData(65, 0x8000)]
    [InlineData(66, 0x8000)]
    [InlineData(67, 0x8000)]
    [InlineData(68, 0x8000)]
    [InlineData(69, 0x8000)]
    [InlineData(70, 0x8000)]
    [InlineData(0, 0x0000)]
    [InlineData(0, 0x0100)]
    [InlineData(0, 0x0200)]
    public void ResearchRideVisits(int pulse, int buttons)
    {
        var pilot = PrepareFrostShield();
        PrepareRideArmorSprites();
        engine.UseOriginalObjectSlots = true;
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var pose = new byte[256];
        for (int i = 0; i < 128; i += 2) pose[i] = 128;
        pose[128] = 255;
        typeof(BaseEngine).GetProperty("RideArmorScripts",flags)!.SetValue(engine,pose);
        var pool = engine.X3WeaponPool().Pool;
        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        armor.Alive = true;
        armor.Origin = (128,159);
        armor.Direction = Direction.RIGHT;
        armor.Health = 32;
        var type = typeof(ChimeraRideArmor);
        type.GetField("rider", flags)!.SetValue(armor,engine.Entities.GetReferenceTo<Player>(pilot));
        type.GetProperty(nameof(ChimeraRideArmor.Model))!.SetValue(armor,RideArmorModels.Kangaroo);
        armor.CreateResources();
        void Enter(ChimeraState phase) => type.GetMethod("Enter",flags)!.Invoke(armor,[phase]);
        Enter(pulse == 0 ? ChimeraState.Idle : ChimeraState.Falling);
        armor.ApplySolidContact(pilot, Direction.DOWN, 0, 0);
        Assert.True(armor.Landed);
        var think = type.GetMethod("OnThink", flags)!;
        var physics = type.GetMethod("DoPhysics", flags)!;
        var events = new List<int[]>();
        static Keys Map(int mask)
        {
            Keys keys = Keys.NONE;
            if ((mask & 0x8000) != 0) keys |= Keys.JUMP;
            if ((mask & 0x4000) != 0) keys |= Keys.SHOT;
            if ((mask & 0x0800) != 0) keys |= Keys.UP;
            if ((mask & 0x0200) != 0) keys |= Keys.LEFT;
            if ((mask & 0x0100) != 0) keys |= Keys.RIGHT;
            if ((mask & 0x0080) != 0) keys |= Keys.DASH;
            return keys;
        }
        for (int t = pulse == 0 ? 1 : 54; t <= (pulse == 0 ? 14 : pulse); t++)
        {
            if (pulse == 0 && t == 5)
                type.GetField("solidSides",flags)!.SetValue(armor,Direction.NONE);
            int held = pulse == 0 ? (t <= 3 ? 128 : t == 4 ? 0x8000 | buttons : buttons)
                      : (t == pulse ? buttons : 0);
            int pressed = (pulse == 0 ? (t == 1 || t == 4) : t == pulse) ? held : 0;
            armor.ReadRiderInput(pilot, Map(held), Map(pressed));
            var old = armor.Origin;
            think.Invoke(armor, null);
            physics.Invoke(armor, null);
            int action = armor.Phase switch
            {
                ChimeraState.Idle => 2,
                ChimeraState.Walking => 4,
                ChimeraState.Punch => 6,
                ChimeraState.Jumping => 8,
                ChimeraState.Landing => 10,
                ChimeraState.Dashing => 14,
                ChimeraState.Dismounting => 22,
                ChimeraState.Falling => 24,
                _ => throw new InvalidOperationException(armor.Phase.ToString())
            };
            var delta = armor.Origin - old;
            events.Add([t, action, delta.X.RawValue >> 8, delta.Y.RawValue >> 8,
                        armor.Velocity.X.RawValue >> 8, armor.Velocity.Y.RawValue >> 8]);
        }
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        var file = $"ride-{pulse}-{buttons}.json";
        System.IO.File.WriteAllText(System.IO.Path.Combine(root, file), JsonSerializer.Serialize(events));
    }
}
"""


def native():
    import test_x3_vehicle_controls as controls
    image = asm.load_game("X3")
    return controls.kangaroo_landing_inputs(image), controls.kangaroo_dash_jump(image)


def analyze(observed, measured):
    landing, dash = observed
    if set(landing) != set(LANDING) or set(dash) != {(b, t) for b in DIRECTIONS for t in range(1, 15)}:
        raise ValueError("Missing native input trial")
    if set(measured) != set(CASES):
        raise ValueError("Missing managed input trial")
    results, motion = [], []
    for visit, edge in LANDING:
        rows = visits.require_visits(measured[f"ride-{visit}-{edge}"], visit-53, 6, 54)
        if rows[:-1] != measured["ride-70-32768"][:visit-54]:
            raise ValueError("The landing controls diverged before an edge was supplied")
        action, step, dx = landing[visit, edge]
        _, managed, delta, _, _, _ = rows[-1]
        if action not in ACTIONS or managed not in ACTIONS:
            raise ValueError("Unmapped landing action")
        results.append(dict(visit=visit, input=edge, native=action, substep=step, nativeDX=dx,
                            managed=managed, managedDX=delta))
    for edge in DIRECTIONS:
        rows = visits.require_visits(measured[f"ride-0-{edge}"], 14, 6)
        for t, managed, mx, my, _, _ in rows:
            action, step, dx, dy = dash[edge, t]
            if action not in ACTIONS or managed not in ACTIONS:
                raise ValueError("Unmapped dash action")
            motion.append([edge, t, action, step, dx, dy, managed, mx, my])
    return results, motion


def documents(observed, measured, hashes=None):
    trials, motion = analyze(observed, measured)
    action_errors = sum(r["native"] != r["managed"] for r in trials)
    dx_errors = sum(dx != mx for _, _, _, _, dx, _, _, mx, _ in motion)
    dy_errors = sum(dy != my for _, _, _, _, _, dy, _, _, my in motion)
    lines = [
        "# Kangaroo landing and dash jump in X3", "",
        f"The landing action differs in {action_errors} of {len(trials)} cases. The dash jumps "
        f"have {dx_errors} horizontal and {dy_errors} vertical differences across {len(motion)} visits. "
        "All displacements use 256 units per pixel. [Full dash samples](dash.csv) preserve the "
        "native substeps and the action selected by each side.", "",
        "## One new edge at landing", "",
        "On the stage 07 foreground, run 22 boarding visits from (4224,1440). Jump on the first "
        "idle visit only. Support returns after visit 53. Clone the pre-update state and apply "
        "each requested edge once as both held and newly pressed. The managed control starts at "
        "the matching falling-to-landing dispatch on 54 with ground support at local (128,159). "
        "It uses the real input, `OnThink` and `DoPhysics` methods. Each case starts independently.", "",
        "| Visit | Input | Native action | Managed action | Native ΔX | Managed ΔX |",
        "| ---: | --- | --- | --- | ---: | ---: |"]
    for r in trials:
        lines.append(f"| {r['visit']} | {PULSES[r['input']]} | {ACTIONS[r['native']]} | "
                     f"{ACTIONS[r['managed']]} | {r['nativeDX']} | {r['managedDX']} |")
    lines += [
        "", "The [landing handler](../native-code/x3/x3-shared-039a5e.md) accepts a new jump on "
        "70, one visit after the return to idle. Earlier jump edges are consumed without a later "
        "jump. Test 55 with Shot plus Jump, then Up plus Jump. The two chords reach different "
        "native checks. Movement can occur before the landing action has ended.", "",
        "## Transition from horizontal to vertical movement", "",
        "Both actors initially face right on a supplied floor. Hold Dash on visits 1–3. On visit 4 "
        "release Dash and pulse Jump with the listed direction. Keep only that direction through "
        "visit 14. In the managed test remove the supplied support before visit 5. There are no "
        "platform contacts or terrain obstacles in this part of the managed test.", "",
        "| Direction | Visit | Native ΔX | Managed ΔX | Native ΔY | Managed ΔY |",
        "| --- | ---: | ---: | ---: | ---: | ---: |"]
    for mask, t, _, _, dx, dy, _, mx, my in motion:
        if 12 <= t <= 14:
            lines.append(f"| {PULSES[mask]} | {t} | {dx} | {mx} | {dy} | {my} |")
    lines += [
        "", "On visit 13 the [jump path](../native-code/x3/x3-shared-0399b0.md) runs "
        "`$02:D7F3` and `$02:D6F8`. The first uses the old positive dash speed. The second "
        "uses the newly selected direction. A left input therefore cancels the first move. "
        "Check the transition out of `ChimeraRideArmor.UpdateVehicle` and how "
        "`IntegratePhysicsVelocity` schedules the horizontal-only phase.", "",
        "## Scope and reproduction", "",
        "The managed fixture uses a synthetic constant pose and support contact with a mounted "
        "pilot. It does not replay boarding, the first jump, post-think combat, or a full scene. "
        "The native test executes the stage and fixed-slot handlers using the pinned image, "
        "including the boarding overlap. Neither fixture observes PPU output.", "",
        "The [input matrix](comparison.json) records each action and signed X change on the "
        "requested landing visit. In [managed.csv](managed.csv), the first column is "
        "`ride-visit-mask` with zero visit for the dash cases. Remaining columns are visit, "
        "action, ΔX, ΔY, stored VX and stored VY. The last four are in 1/256 pixel units. "
        "The first stored landing visit is 54. The dash records begin at 1.", "",
        "Run `python -B tools/parity/native_kangaroo_inputs.py` to check recorded observations "
        "against X3. Use `--compare-managed` to run the 27 temporary .NET 9 tests. "
        "Add `--write` only to record a reviewed comparison."]
    report = dict(landing=trials, actions=ACTIONS, landingActionDifferences=action_errors,
                  dashXDiffs=dx_errors, dashYDiffs=dy_errors)
    docs = visits.pack(["X3"], FILES, CASES, measured, report, "\n".join(lines), hashes)
    docs["dash.csv"] = visits.table(["direction", "visit", "nativeAction", "substep", "nativeDX",
                                     "nativeDY", "managedAction", "managedDX", "managedDY"], motion)
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

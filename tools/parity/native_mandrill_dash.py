"""Compare the first Spark Mandrill wall impact with and without the observed terrain fields."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x1_mandrill_shape as dash


DEST = asm.ROOT / "docs/parity/native-mandrill-dash"
FILES = (
    "XSharp.Bosses.X1/Mandrill.cs", "XSharp.Bosses.X1/MandrillAtlas.cs",
    "XSharp.Bosses.X1/Controllers/MandrillArt.g.cs",
    "XSharp.Bosses.X1/Controllers/MandrillContact.cs",
    "XSharp.Bosses.X1/Controllers/SparkMandrillControl.cs",
    "XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs",
    "XSharpShared/Engine/Enemies/X1/X1EnemyTerrain.cs",
    "XSharpShared/Engine/Collision/CollisionData.cs", "XSharpShared/Math/Fixed/Geometry/Vector.cs",
    "XSharp.Tests/X1MandrillAtlasTests.cs", "XSharp.Tests/X1SparkMandrillControlTests.cs",
    "tools/parity/native_probe.py", "tools/parity/native_placements.py", "tools/parity/annotated_routines.py",
    "tools/parity/native_layouts.py", "tools/parity/test_x1_bank81_effects.py",
    "tools/parity/test_x1_boss_victory.py", "tools/parity/test_x1_mandrill_rush.py",
    "tools/parity/test_x1_bee_capacity.py", "tools/parity/test_x1_mandrill_shape.py",
    "tools/parity/native_mandrill_dash.py",
)
CS_NAME = "MandrillDashResearch.cs"
FILTER = "FullyQualifiedName~ResearchMandrillDash"
CASES = tuple(f"dash_{name}_{source}" for name in dash.STARTS for source in ("live", "fields"))
COLUMNS = dash.COLUMNS

FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using XSharp.Bosses.X1;
using XSharp.Engine.Collision;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using Phase = XSharp.Bosses.X1.SparkMandrillState;
using Xunit;

namespace XSharp.Tests;

public sealed class MandrillDashResearch
{
    const BindingFlags Static = BindingFlags.Static | BindingFlags.NonPublic;
    const BindingFlags Local = BindingFlags.Instance | BindingFlags.NonPublic;
    static readonly Type Contact = typeof(Mandrill).Assembly.GetType("XSharp.Bosses.X1.MandrillContact")!;
    static readonly Type Atlas = typeof(Mandrill).Assembly.GetType("XSharp.Bosses.X1.MandrillAtlas")!;
    static readonly Func<int, bool, int> Read = Atlas.GetMethod("Read", Static)!.CreateDelegate<Func<int, bool, int>>();
    static readonly int Scripts = (int)Atlas.GetField("Scripts", Static)!.GetRawConstantValue()!;

    static CollisionData Material(int x, int y)
    {
        Assert.InRange(x, 7424, 7695);
        Assert.InRange(y, 880, 959);
        if (x < 7440) return (CollisionData)(y < 896 ? 0x3D : 0x3B);
        return x is >= 7664 and < 7680 ? (CollisionData)0x3B : CollisionData.NONE;
    }

    [Theory]
    [InlineData("left", 7632, -56, false)]
    [InlineData("right", 7504, 56, false)]
    [InlineData("tie", 7632, 0, false)]
    [InlineData("left", 7632, -56, true)]
    [InlineData("right", 7504, 56, true)]
    [InlineData("tie", 7632, 0, true)]
    public void ResearchMandrillDash(string name, int x, int dx, bool measuredFields)
    {
        // The first action and post-landing registers are supplied. The production
        // controller owns the action transitions and position corrections.
        var control = new SparkMandrillControl(SparkMandrillEncounter.PowerPlant, x << 8, (930 << 8) + 128);
        var type = typeof(SparkMandrillControl);
        type.GetProperty("VelocityY")!.SetValue(control, (short)-1728);
        type.GetProperty("Health")!.SetValue(control, 32);
        type.GetMethod("Begin", Local)!.Invoke(control, [SparkMandrillAction.Dash]);
        var animation = new NativeSpriteAnimation();
        var rows = new List<int[]>();
        int px = x + dx, sign = dx < 0 ? -1 : 1;
        var collider = Contact.GetMethod("Collider", Static)!;
        var resolve = Contact.GetMethod("Resolve", Static)!;
        for (int t = 430; t <= 478; t++)
        {
            Phase state = control.State;
            byte before = animation.Flags;
            if (state != Phase.DashStart)
                animation.Advance(Scripts & 0xFF0000, Read);
            bool stride = state == Phase.DashRun && (animation.Flags & 128) != 0;
            var probes = new List<(int x, int y)>();
            CollisionData Observe(int sx, int sy)
            {
                probes.Add((sx, sy));
                return Material(sx, sy);
            }
            SparkMandrillContact result = default;
            if (stride)
            {
                var shape = (X1TerrainCollider)collider.Invoke(null, [state, animation.Flags])!;
                if (measuredFields) shape = new(-24, -4, 24, 7, 3);
                result = (SparkMandrillContact)resolve.Invoke(null,
                    [control.X + control.VelocityX, control.Y, control.X, control.Y, control.VelocityY,
                     control.Airborne, control.FacingRight, shape, (Func<int, int, CollisionData>)Observe, 0])!;
            }
            var step = control.Advance(new(px)
            {
                BeforeAdvance = before, AfterAdvance = animation.Flags, Terrain = result,
                Ahead34 = (byte)Material(x + sign * 34, 930),
                Ahead50 = (byte)Material(x + sign * 50, 930),
                Ahead56 = (byte)Material(x + sign * 56, 930)
            });
            if (step.SelectedAnimation)
                animation.Set(Scripts, control.Animation, Read);
            int sub = control.State switch
            {
                Phase.DashRun => 2, Phase.DashBlocked => 4, Phase.Impact => 6, Phase.Recovery => 8,
                _ => throw new InvalidOperationException("Unexpected rush state")
            };
            (int firstX, int firstY) = probes.Count == 0 ? (0, 0) : probes[0];
            rows.Add([t, control.X, control.Y, sub, animation.Flags, control.Timer, stride ? 1 : 0,
                result.Wall ? 1 : 0, step.HorizontalShake, step.CheckPunchContact ? 1 : 0,
                firstX, firstY, probes.Count]);
        }
        string key = "dash_" + name + (measuredFields ? "_fields" : "_live");
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            key + ".json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    image = asm.load_game("X1")
    dash.check_cells(image)
    traces = {name: dash.dash_trace(image, name)[0] for name in dash.STARTS}
    return {case: traces[case.split("_")[1]] for case in CASES}


def _check(rows, name):
    visits.require_visits(rows, dash.LAST-dash.FIRST+1, len(COLUMNS), dash.FIRST)
    if rows[0][1:3] != [dash.STARTS[name][0]*256, 930*256+128]:
        raise ValueError("Unexpected Mandrill entrance")
    for r in rows:
        if (r[3] not in (2, 4, 6, 8) or not 0 <= r[4] <= 255 or not 0 <= r[5] <= 32
                or r[6] not in (0, 1) or r[7] not in (0, 1) or r[8] not in (0, 30) or r[9] not in (0, 1)):
            raise ValueError("Unexpected action state")
        if r[6]:
            if not 2 <= r[12] <= 6:
                raise ValueError("Incomplete terrain sweep")
            dash.material(r[10], r[11])
        elif r[7] or any(r[10:]):
            raise ValueError("Terrain sample without a stride")
    impacts = [r for r in rows if r[8]]
    if len(impacts) != 1 or impacts[0][3] != 6 or impacts[0][5] != 30:
        raise ValueError("Missing or repeated impact")


def _summary(rows):
    impact = next(r for r in rows if r[8])
    stride = next((r for r in rows if r[6]), None)
    return dict(impact=impact[0], x=impact[1], first=stride[0] if stride else None,
                probe=stride[10:12] if stride else None)


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Missing or unexpected scenario")
    result = {}
    for case in CASES:
        _, name, source = case.split("_")
        a, b = samples[case], observations[case]
        _check(a, name)
        _check(b, name)
        if a != samples[f"dash_{name}_live"]:
            raise ValueError("Different native histories across controls")
        if source == "fields":
            other = observations[f"dash_{name}_live"]
            if _summary(b)["first"] != _summary(other)["first"]:
                raise ValueError("Unpaired stride timing")
            if any(s != t for s, t in zip(other, b) if s[0] < 434):
                raise ValueError("Control changed the windup")
        pairs = list(zip(a, b))
        result[case] = dict(rows=len(a), native=_summary(a), managed=_summary(b),
                            firstDifference=next((r[0] for r, s in pairs if r != s), None),
                            firstPosition=next((r[0] for r, s in pairs if r[1:3] != s[1:3]), None),
                            differences=sum(r != s for r, s in pairs),
                            fields={name: sum(r[i] != s[i] for r, s in pairs) for i, name in enumerate(COLUMNS)})
    return result


def documents(samples, observations, hashes=None):
    result = analyze(samples, observations)
    lines = [
        "# X1 Spark Mandrill dash geometry", "",
        "The temporary pointer for the running punch is $86:CFD1. Its terrain fields start "
        "five bytes later at $86:CFD6. The first wall sample on the leftward dash exposes "
        "the distinction before it affects movement. Each comparison covers 49 visits.", "",
        "| Direction | Shape | First probe ROM / XSharp | First position difference | "
        "Impact visit and X in ROM | Impact visit and X in XSharp | Unequal rows |",
        "| --- | --- | --- | ---: | ---: | ---: | ---: |",
    ]

    def probe(item):
        pos = item["probe"]
        return f"({pos[0]}, {pos[1]})" if pos else "none"

    def impact(item):
        return f"{item['impact']} at {item['x']/256:g}"

    for case in CASES:
        _, name, source = case.split("_")
        shape = "Collider" if source == "live" else "Observed fields"
        d = result[case]
        a, b = d["native"], d["managed"]
        lines.append(f"| {name} | {shape} | {probe(a)} / {probe(b)} | {d['firstPosition'] or '–'} | "
                     f"{impact(a)} | {impact(b)} | {d['differences']} |")
    lines.extend([
        "", "## What the CPU reads", "",
        "At $88:A0D6 the body moves four pixels. $88:A0DF stores $CFD1 at slot +$20. "
        "The terrain call at $88:A0E3 uses offsets +5 through +9. The resulting center "
        "is (−24, −4), with half-extents (24, 7) and corner inset 3. The facing bit mirrors "
        "the horizontal center. When the first side sample misses, Y offsets −8 and 0 "
        "follow −4. See the [actor](../native-code/x1/x1-shared-88a068.md) and "
        "[terrain receipts](../native-x1-terrain-boxes/README.md).", "",
        "For the first leftward stride on visit 434, the body reaches (7628, 930.5). "
        "The side column is 7580. The original points lie at Y 926, 922 and 930. "
        "At 470 the attempted X is 7484 and the first sample at (7436, 926) hits "
        "material $3B. The terrain routine restores X to 7488 before the fist test. "
        "At $88:A104 the descriptor changes to $CFD6. Its first four bytes now "
        "describe the contact rectangle. The wall response starts a 30-visit shake.", "",
        "## Managed comparison", "",
        "Mandrill.IMandrillFrame.Sweep passes MandrillContact.Collider to "
        "MandrillContact.Resolve. In the reviewed code the DashRun case uses "
        "(−29, −28, 12, 15, 0). X1MandrillAtlasTests.ContactAndWeaponRowsMatchTheSource "
        "compares this tuple directly with $86:CFD1. That check can pass even when "
        "the wall probe uses different bytes. The diagnostic changes only the tuple "
        "passed to Resolve and retains the controller, material function and script.", "",
        "The .NET 9 fixture starts SparkMandrillControl at the first dash and calls "
        "its Advance method. It uses NativeSpriteAnimation with MandrillAtlas.Read "
        "and calls the production Collider and Resolve methods for the moving visits. "
        "It supplies the projected candidate X, previous center and sweep result through "
        "the public input structure. The controller owns the committed motion, timer, "
        "wall response, shake request and fist request. This isolates those calls from "
        "the entity scheduler, damage handling, rendering and camera displacement.", "",
        "## Room and controls", "",
        "The ROM fixture runs the original stage 06 entrance from a placed actor through "
        "visit 429. It keeps the player contact gate closed. The ordinary leftward case "
        "starts at X 7632 with target 7576. The artificial rightward case moves the "
        "actor to 7504 before visit 430 and sets the target to 7560. The tie keeps "
        "both at 7632, so the first forward test blocks the stride. The starting Y is "
        "930.5 with upward velocity −1728 subpixels per visit. The fixture checks all "
        "85 cells in the comparison window using the original $84:90A0 lookup.", "",
        "The two CSV files share the header in native.csv. Absolute X and Y are "
        "subpixels with 256 per pixel. Probe positions are integer pixels. A zero "
        "probe count excludes the initial dash gate and means no stride sweep ran. "
        "The recorded interval ends before recovery and the next action. Set "
        "XSHARP_TEST_ROM_X1 to replay the native cases. A fresh comparison needs .NET 9.", "",
        "~~~sh",
        "python -B tools/parity/native_mandrill_dash.py",
        "python -B tools/parity/native_mandrill_dash.py --compare-managed",
        "python -B -m unittest discover -s tools/parity -p 'test*mandrill*py'",
        "~~~", "",
    ])
    docs = visits.pack(["X1"], FILES, CASES, observations, result, "\n".join(lines), hashes)
    docs["native.csv"] = visits.table(["case", *COLUMNS],
                                      ([name, *r] for name in CASES for r in samples[name]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

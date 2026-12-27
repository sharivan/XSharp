"""Compare Spark Mandrill ceiling probes, wall release and fall across four terrain inputs."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x1_mandrill_climb as climb


DEST = asm.ROOT / "docs/parity/native-mandrill-climb"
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
    "tools/parity/test_x1_boss_victory.py", "XSharp.Bosses.X1/AssemblyInfo.cs",
    "tools/parity/test_x1_bee_capacity.py", "tools/parity/test_x1_mandrill_climb.py",
    "tools/parity/native_mandrill_climb.py",
)
CS_NAME = "MandrillClimbResearch.cs"
FILTER = "FullyQualifiedName~ResearchMandrillClimb"
CASES = tuple(f"climb_{name}_{source}" for name in climb.STARTS for source in ("live", "fields", "bias", "both"))
COLUMNS = climb.COLUMNS

FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using XSharp.Bosses.X1;
using XSharp.Engine.Collision;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using Phase = XSharp.Bosses.X1.SparkMandrillState;
using Xunit;

namespace XSharp.Tests;

public sealed class MandrillClimbResearch
{
    const BindingFlags Local = BindingFlags.Instance | BindingFlags.NonPublic;

    sealed class Host(SparkMandrillControl control, bool fields, bool bias) : IMandrillFrame
    {
        readonly NativeSpriteAnimation animation = new();
        readonly List<(int X, int Y)> probes = new();
        SparkMandrillContact result;
        int oldX, oldY, previousX;
        byte after;

        public byte Draw() => throw new InvalidOperationException("Unexpected second decision");

        void Select() => animation.Set(MandrillAtlas.Scripts, control.Animation, MandrillAtlas.Read);

        public byte AdvanceAnimation(byte selector, bool restart)
        {
            if (restart) Select();
            animation.Advance(0xAF0000, MandrillAtlas.Read);
            return animation.Flags;
        }

        public SparkMandrillInput CheckHits(in SparkMandrillInput input, in SparkMandrillStep step)
        {
            if (step.SelectedAnimation) Select();
            return input;
        }

        CollisionData Sample(int x, int y)
        {
            probes.Add((x, y));
            Assert.InRange(x, 7408, 7711);
            Assert.InRange(y, 720, 991);
            if (y < 784) return y >= 768 && x < 7680 ? (CollisionData)0x3B : CollisionData.NONE;
            if (x < 7440) return (CollisionData)(y is >= 848 and < 896 ? 0x3D : 0x3B);
            return x < 7680 && (x >= 7664 || y >= 960) ? (CollisionData)0x3B : CollisionData.NONE;
        }

        public SparkMandrillContact Sweep()
        {
            bool traverse = control.State == Phase.Traverse;
            Assert.True(traverse || control.State == Phase.Drop);
            after = animation.Flags;
            previousX = (oldX >> 8) + (bias && traverse ? (control.FacingRight ? -1 : 1) : 0);
            var box = MandrillContact.Collider(control.State, after);
            if (fields)
                box = traverse ? (after & 15) switch
                {
                    0 => new(-16, -27, 12, 15, 0),
                    1 => new(-16, -23, 12, 15, 0),
                    2 => new(-20, -27, 12, 15, 0),
                    3 => new(-29, -28, 12, 15, 0),
                    _ => throw new InvalidOperationException("Unexpected climbing marker")
                } : new(0, 0, 18, 29, 8);
            return result = MandrillContact.Resolve(control.X, control.Y, previousX << 8, oldY,
                control.VelocityY, control.Airborne, control.FacingRight, box, Sample, out _);
        }

        public int[] Visit(int t, int px)
        {
            oldX = control.X;
            oldY = control.Y;
            bool traverse = control.State == Phase.Traverse;
            byte before = animation.Flags;
            previousX = 0;
            after = 0;
            probes.Clear();
            result = default;
            var step = control.Advance(new(px) { BeforeAdvance = before, Frame = this });
            int sub = control.State switch
            {
                Phase.ClimbRise => 2, Phase.ClimbGrab => 4, Phase.Traverse => 6,
                Phase.Drop => 8, Phase.Land => 10, Phase.Recovery => 12,
                _ => throw new InvalidOperationException("Unexpected climb state")
            };
            Assert.InRange(probes.Count, 0, 6);
            var coords = new int[12];
            for (int i = 0; i < probes.Count; i++)
                (coords[2*i], coords[2*i+1]) = probes[i];
            return [t, control.X, control.Y, control.VelocityY, sub, traverse ? before : 0,
                traverse ? after : 0, animation.Flags, traverse && (before & 128) != 0 ? 1 : 0,
                result.Wall ? 1 : 0, result.Floor ? 1 : 0, step.VerticalShake, previousX,
                probes.Count, .. coords];
        }
    }

    [Theory]
    [InlineData("room", 7632, 7576, 626)]
    [InlineData("right", 7632, 7656, 594)]
    [InlineData("left", 7472, 7456, 594)]
    public void ResearchMandrillClimb(string name, int x, int px, int last)
    {
        foreach (string mode in new[] { "live", "fields", "bias", "both" })
        {
            var control = new SparkMandrillControl(SparkMandrillEncounter.PowerPlant, x << 8, (930 << 8) + 128);
            var type = typeof(SparkMandrillControl);
            type.GetProperty("VelocityY")!.SetValue(control, (short)-1728);
            type.GetProperty("Health")!.SetValue(control, 32);
            type.GetMethod("Begin", Local)!.Invoke(control, [SparkMandrillAction.Climb]);
            var host = new Host(control, mode is "fields" or "both", mode is "bias" or "both");
            var rows = new List<int[]>();
            for (int t = 430; t <= last; t++) rows.Add(host.Visit(t, px));
            string key = "climb_" + name + "_" + mode;
            File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
                key + ".json"), JsonSerializer.Serialize(rows));
        }
    }
}
"""


def native():
    image = asm.load_game("X1")
    climb.check_cells(image)
    histories = {name: climb.climb_trace(image, name)[0] for name in climb.STARTS}
    return {case: histories[case.split("_")[1]] for case in CASES}


def _check(rows, name):
    x, _, end = climb.STARTS[name]
    visits.require_visits(rows, end-climb.FIRST+1, len(COLUMNS), climb.FIRST)
    if rows[0][1:5] != [x*256, 930*256+128, 1731, 2]:
        raise ValueError("Unexpected climb start")
    previous = 0
    for r in rows:
        if r[4] not in (previous, previous+2) or not 2 <= r[4] <= 12:
            raise ValueError("Unexpected climb transition")
        if (not all(0 <= marker <= 255 for marker in r[5:8]) or
                any(flag not in (0, 1) for flag in r[8:11]) or r[11] not in (0, 10, 30)):
            raise ValueError("Invalid marker or flag")
        if previous != 6 and any(r[5:7]):
            raise ValueError("Traversal markers outside traverse")
        if bool(r[8]) != bool(r[5] & 128):
            raise ValueError("Stride disagrees with the old marker")
        if previous in (6, 8):
            if not r[12] or not 1 <= r[13] <= 6 or any(r[14+2*r[13]:]):
                raise ValueError("Invalid terrain probe list")
            for i in range(r[13]):
                climb.material(*r[14+2*i:16+2*i])
        elif any(r[9:11]) or any(r[12:]):
            raise ValueError("Terrain probe outside traverse or drop")
        previous = r[4]
    if previous < 10 or [r[11] for r in rows if r[11]] != [10, 30]:
        raise ValueError("Incomplete climb and landing")


def _summary(rows):
    release = next(r for r in rows if r[4] == 8)
    landing = next(r for r in rows if r[4] == 10)
    first = next(r for r in rows if r[13])
    return dict(firstSweep=first[0], firstPoint=first[14:16],
                release=release[0], x=release[1], y=release[2], wall=bool(release[9]),
                landing=landing[0], landingY=landing[2],
                floorWhileTraversing=[r[0] for r in rows if r[4] == 6 and r[10]])


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Missing or unexpected scenario")
    result = {}
    for case in CASES:
        _, name, _ = case.split("_")
        a, b = samples[case], observations[case]
        _check(a, name)
        _check(b, name)
        if a != samples[f"climb_{name}_live"]:
            raise ValueError("Different native histories across controls")
        control = observations[f"climb_{name}_live"]
        if any(r != s for r, s in zip(b, control) if r[0] < 524):
            raise ValueError("Diagnostic changed the pre-sweep history")
        pairs = list(zip(a, b))
        result[case] = dict(rows=len(a), native=_summary(a), managed=_summary(b),
                            firstDifference=next((r[0] for r, s in pairs if r != s), None),
                            firstPosition=next((r[0] for r, s in pairs if r[1:3] != s[1:3]), None),
                            differences=sum(r != s for r, s in pairs),
                            fields={key: sum(r[i] != s[i] for r, s in pairs) for i, key in enumerate(COLUMNS)})
    return result


def documents(samples, observations, hashes=None):
    result = analyze(samples, observations)
    lines = [
        "# X1 Spark Mandrill on the ceiling", "",
        "A stationary boss on the ceiling still checks the next column. The first probe "
        "with X=7632 and player X=7576 is (7604,815) on visit 524. With a target to "
        "the right at X=7656 the changing pose reaches the wall on visit 539, sixteen "
        "visits before the first scheduled stride. The original actor releases there.", "",
        "## Release and landing visits", "",
        "The table gives the first visit in the drop state, the corrected X on that "
        "visit in pixels and the first landing. A dash in the first position difference "
        "column means the coordinates agreed throughout the measured window.", "",
        "| Case | Native drop, X, land | Managed drop, X, land | First position difference | Different visits |",
        "|---|---|---|---:|---:|",
    ]
    for key, entry in result.items():
        def triple(record):
            return f"{record['release']}, {record['x']/256:g}, {record['landing']}"
        lines.append(f"| {key} | {triple(entry['native'])} | {triple(entry['managed'])} | "
                     f"{entry['firstPosition'] or '–'} | {entry['differences']} / {entry['rows']} |")
    lines.extend([
        "", "## Two inputs to the side test", "",
        "The [climb handlers](../native-code/x1/x1-shared-889f37.md) test the old "
        "marker for bit 7 before advancing pose 8. A set bit moves the boss 28 pixels. "
        "The updated low nibble then selects a temporary record through $88:9FBF. "
        "A nibble of 0 selects $86:CFBD. The terrain helper loads the "
        "horizontal offset at record +5 and the adjacent geometry at +6..9. The "
        "different pointer installed at $88:9DA1 is for the later weapon check.", "",
        "| New nibble | Temporary base in $86 | First terrain field | X, Y, half-width, half-height, inset |",
        "|---:|---|---|---|",
        "| 0 | $CFBD | $CFC2 | −16, −27, 12, 15, 0 |",
        "| 1 | $CFC2 | $CFC7 | −16, −23, 12, 15, 0 |",
        "| 2 | $CFC7 | $CFCC | −20, −27, 12, 15, 0 |",
        "| 3 | $CFCC | $CFD1 | −29, −28, 12, 15, 0 |", "",
        "The saved X word at +$22 also changes. $88:9FC7 adds one for left and "
        "$88:9FCB subtracts one for right. This produces a side delta of ±1 when stationary "
        "or ±29 on a stride. The room case performs 64 consecutive traverse sweeps, "
        "including visits 555 and 587 when the old marker is $83. The second stride reaches "
        "equality facing left, which starts the drop. Equality facing right preserves the grip.", "",
        "## Managed controls", "",
        "In the measured 3f93d11e build, MandrillContact.Collider reads shapes at "
        "the base, and Mandrill.IMandrillFrame.Sweep passes the old origin without "
        "the adjustment. X1EnemyTerrain.Horizontal skips its side probes when X is "
        "unchanged. The right case then samples the wall in the floor pass instead. "
        "At visits 547–549 its third point is (7664,830), (7664,815) and (7664,799). "
        "On 550 its first probe at (7652,783) hits the top row. Those corrections "
        "raise integer Y from 842 to 779. The delayed drop starts at 555 and lands at 590.", "",
        "The live rows use the production collider and previous position. The fields "
        "control supplies only the observed shapes. During vertical descent it passes "
        "the row starting at $CFBD, where only +0..3 of that row were read in this fall. "
        "The bias control adjusts only saved X during traversal. The combined control applies the two "
        "changes together. These are substitutions at the service boundary with no "
        "engine edits. In the fields-only wall controls, floor corrections during the "
        "grip produce an artificial high landing at visit 556. In the combined control "
        "the 3f93d11e controller agrees across all 527 visits including probe order.", "",
        "## Reproduction and limits", "",
        "The native run uses the stage 06 event and foreground, fixed camera and player, "
        "damage gated by $0C32 and RNG word 1 immediately before the choice on visit 429. "
        "Room uses the initial boss X=7632 and target X=7576. Right changes only target "
        "X to 7656. Left repositions the actor to X=7472 and the target to X=7456. "
        "All 323 cells used for the bounded material function are checked through "
        "$84:90A0. These are isolated actor visits. Player travel, interrupts from "
        "weapons, drawing and the complete frame scheduler remain outside the comparison.", "",
        "The .NET 9 fixture enters Climb at the matching post-choice position and uses "
        "SparkMandrillControl.Advance through IMandrillFrame. The fixture supplies the "
        "prior pose, samples the checked map cells, advances the production animation "
        "and calls MandrillContact.Resolve. It supplies no incoming hits. The traces end "
        "at 626 for room and 594 for both wall cases, before a new action can be chosen.", "",
        "CSV columns follow the native.csv header. X and Y are subpixels with 256 per "
        "pixel, positive right and down. Upward velocity is positive up. Before and after "
        "are the two markers inside traversal, marker is the final pose flag. Previous X "
        "and the ordered probe pairs are integer pixels. The samples column counts valid pairs. "
        "Unused pairs are zero. Shake is the requested duration on the emitting visit.", "",
        "Set XSHARP_TEST_ROM_X1 to the pinned private image. Only the managed replay needs .NET 9.", "",
        "~~~sh",
        "python -B tools/parity/native_mandrill_climb.py",
        "python -B tools/parity/native_mandrill_climb.py --compare-managed",
        "python -B -m unittest discover -s tools/parity -p 'test*mandrill*climb.py'",
        "~~~", "",
    ])
    docs = visits.pack(["X1"], FILES, CASES, observations, result, "\n".join(lines), hashes)
    docs["native.csv"] = visits.table(["case", *COLUMNS],
                                      ([name, *r] for name in CASES for r in samples[name]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

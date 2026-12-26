"""Compare X1 Intro Vile decisions, jump direction and the stun-to-capture boundary."""
import argparse
from hashlib import sha256
import json

import annotated_routines as asm
from native_managed_fixture import run_fixture
from test_x1_armor_choice import decision
from test_x1_armor_handoff import capture_trace, jump_trace


DEST = asm.ROOT / "docs/parity/native-x1-armor-choice"
FILES = (
    "XSharp.Enemies.X1/Enemies/Functional/IntroArmorCombat.cs",
    "XSharp.Enemies.X1/Enemies/Functional/IntroArmorEncounter.cs",
    "XSharp.Enemies.X1/Assets/Enemies/ArmorSoldier.animations.json",
    "XSharpShared/Engine/Enemies/X1/X1EnemyTerrain.cs",
    "XSharp/Engine/RNG.cs", "XSharp.Tests/IntroRoadAttackerTests.cs",
    "docs/parity/x1-intro/encounter-opening.csv",
    "tools/parity/native_managed_fixture.py", "tools/parity/native_x1_armor_choice.py",
    "tools/parity/test_x1_armor_choice.py", "tools/parity/test_x1_armor_handoff.py",
)
FIXTURE = r"""
using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using System.Text.Json;
using Xunit;

namespace XSharp.Tests;

public sealed class ArmorWindowTests
{
    private static byte Terrain(X1TerrainSample p)
    {
        if (p.X < 7296 || p.X >= 7584 || p.Y < 304 || p.Y >= 464)
            throw new InvalidOperationException("Terrain outside the checked Intro slice");
        return p.Y < 448 ? (byte)0 : p.X % 128 < 96 ? (byte)0x35 : (byte)0x34;
    }

    private static Vector Point(int x, int y) => new(x / 256.0, y / 256.0);

    private static int[] State(int tick, IntroArmorCombat armor, XSharp.Engine.RNG rng)
        => [tick, armor.Phase, armor.Step, armor.Position.X.RawValue >> 8,
            armor.Position.Y.RawValue >> 8, armor.Horizontal, armor.Upward, rng.Value];

    private static List<int[]> Jump(int x)
    {
        var rng = new XSharp.Engine.RNG(5920);
        var armor = new IntroArmorCombat(new RoadAttackerArrival(Point(1917684, 106022))
            { Image = 13, ImageTime = 1, Upward = -1408 });
        var result = new List<int[]>();
        for (int t = 1; t <= 48; ++t)
        {
            rng.NextValue();
            armor.Advance(x, 16, false, () => rng.NextValue(), Terrain,
                (_, _) => throw new InvalidOperationException("Unexpected shot"));
            result.Add(State(t, armor, rng));
        }
        return result;
    }

    private static int Impact(int shift)
    {
        var shot = new IntroStunMotion(Point(1928488 - 256 * shift, 98456));
        var player = Point(1873434, 110458);
        var rng = new XSharp.Engine.RNG(13876);
        rng.NextValue();
        shot.Aim(player, false, rng.NextValue());
        for (int t = 694; t <= 781; ++t)
        {
            // Up to t739 the height alone excludes a hit. Both trajectories use
            // the stationary recorded player thereafter, before any stun.
            if (t >= 739)
                player = Point(1880850, 110458);
            shot.Advance(player);
            if (shot.Touches(player, 6, 14))
                return t;
        }
        throw new InvalidOperationException("Expected overlap");
    }

    private static object Capture(int shift)
    {
        int hit = Impact(shift);
        var rng = new XSharp.Engine.RNG(973);
        var armor = new IntroArmorCombat(new RoadAttackerArrival(Point(1888540, 106165)))
            { Phase = 24, Horizontal = -1024, Upward = -1389, Image = 22, ImageTime = 3 };
        var player = Point(1880850, 110458);
        IntroCaptureMotion? capture = null;
        IntroStunMotion? second = null;
        var rows = new List<int[]>();
        for (int tick = 740; tick <= hit + 32; ++tick)
        {
            rng.NextValue();
            if (capture != null)
            {
                capture.Advance(Terrain);
                player = capture.Position;
            }
            if (second != null)
            {
                second.Aim(player, false, rng.NextValue());
                second = null;
            }
            int fired = 0;
            armor.Advance(player.X.Floor(), 2, capture?.Ready == true, () => rng.NextValue(), Terrain,
                (origin, right) =>
                {
                    if (right || tick != 792)
                        throw new InvalidOperationException("Unexpected launch");
                    second = new IntroStunMotion(origin + Point(40, 88));
                    fired = 1;
                });
            if (tick == hit)
                capture = new IntroCaptureMotion(player, true);
            rows.Add([.. State(tick, armor, rng), player.X.RawValue >> 8, player.Y.RawValue >> 8,
                capture?.Ready == true ? 1 : 0, fired]);
        }
        return new { shift, hit, rows };
    }

    [Fact]
    public void ResearchX1ArmorChoice()
    {
        var choices = new List<int[]>();
        foreach (int gap in new[] { 31, 32, 159, 160 })
            foreach (int hp in new[] { 3, 4 })
                foreach (ushort seed in new ushort[] { 0, 1, 2, 3, 4, 5, 6, 7, 257, 259, 261, 263 })
                    foreach (bool ready in new[] { false, true })
                    {
                        var rng = new XSharp.Engine.RNG(seed);
                        var armor = new IntroArmorCombat(new RoadAttackerArrival((400, 414)));
                        armor.Advance(400 + gap, hp, ready, () => rng.NextValue(), Terrain,
                            (_, _) => throw new InvalidOperationException("Unexpected attack"));
                        choices.Add([gap, hp, seed, ready ? 1 : 0, armor.Phase, rng.Value]);
                    }
        var report = new
        {
            choices,
            jumps = new[] { Jump(7451), Jump(7529) },
            captures = new[] { Capture(0), Capture(40), Capture(38) }
        };
        var path = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, "armor.json"), JsonSerializer.Serialize(report));
    }
}
"""


def source(combat):
    """Allow both known overlap signatures, preserving the release and aim schedule."""
    signature = "internal bool Touches(Vector center, int halfWidth, int halfHeight"
    if combat.count(signature) != 1:
        raise ValueError("Review the IntroStunMotion.Touches signature")
    if signature+")" in combat:
        return FIXTURE
    if signature+", bool previouslyVisible)" not in combat:
        raise ValueError("Unexpected IntroStunMotion.Touches visibility argument")
    # The first shot launches at 692 and is aimed at 693. Match the visibility
    # gate used by IntroRoadAttackerTests after the first movement at 694.
    return FIXTURE.replace("shot.Touches(player, 6, 14)",
                           "shot.Touches(player, 6, 14, previouslyVisible: t > 694)")


def fixture():
    return source((asm.ROOT/FILES[0]).read_text(encoding="utf-8"))


def managed():
    def collect(root):
        return json.loads((root / "armor.json").read_text(encoding="utf-8"))
    return run_fixture({"ArmorWindowTests.cs": fixture()}, "FullyQualifiedName~ResearchX1ArmorChoice",
                       collect, enemy_definitions=True)


def native(image):
    choices = []
    for gap in (31, 32, 159, 160):
        for hp in (3, 4):
            for seed in (*range(8), 257, 259, 261, 263):
                for ready in (0, 1):
                    p = decision(image, 0x32, gap, hp, seed, ready << 7)
                    choices.append([gap, hp, seed, ready, p.byte(p.d + 2), p.word(0x0BA6)])
    return dict(choices=choices, jumps=[jump_trace(image, x) for x in (7451, 7529)],
                captures=[capture_trace(image, shift) for shift in (0, 40, 38)])


def differences(left, right, key_count, fields):
    result = []
    for a, b in zip(left, right, strict=True):
        if a[:key_count] != b[:key_count] or len(a) != len(fields) or len(b) != len(fields):
            raise ValueError("Trace keys or fields changed")
        if a != b:
            changed = [name for name, n, m in zip(fields, a, b, strict=True) if n != m]
            result.append(dict(fields=changed, native=a, managed=b))
    return result


def report(image, output, hashes=None):
    if hashes is None:
        hashes = {name: sha256((asm.ROOT / name).read_bytes()).hexdigest() for name in FILES}
    data = native(image)
    choice_fields = ["gap", "hp", "seed", "ready", "phase", "rng"]
    jump_fields = ["visit", "phase", "step", "x", "y", "vx", "up", "rng"]
    capture_fields = [*jump_fields, "playerX", "playerY", "ready", "fired"]
    choices = differences(data["choices"], output["choices"], 4, choice_fields)
    jumps, captures = [], []
    for x, left, right in zip((7451, 7529), data["jumps"], output["jumps"], strict=True):
        jumps.append(dict(playerX=x, visits=len(left), changes=differences(left, right, 1, jump_fields)))
    for left, right in zip(data["captures"], output["captures"], strict=True):
        if left["shift"] != right["shift"]:
            raise ValueError("Launch offsets changed")
        captures.append(dict(shift=left["shift"], nativeHit=left["hit"], managedHit=right["hit"],
                             changes=differences(left["rows"], right["rows"], 1, capture_fields)))
    return dict(game="X1", romSha1=asm.REVISIONS["X1"], inputs=hashes,
                columns=dict(choices=choice_fields, jumps=jump_fields, captures=capture_fields),
                cases=len(data["choices"]), choices=choices, jumps=jumps, captures=captures, observed=output)


def recorded(image):
    old = json.loads((DEST / "comparison.json").read_text(encoding="utf-8"))
    return report(image, old["observed"], old["inputs"])


def _counts(d):
    return dict(choices=len(d["choices"]), jumps=[len(a["changes"]) for a in d["jumps"]],
                captures=[len(a["changes"]) for a in d["captures"]])


def documents(d):
    import re

    lines = [
        "# X1 Intro Vile, jump direction and stun priority", "",
        f"USA v1.0 `{d['romSha1']}`. The [measurements](comparison.json) record the selected "
        "managed observations, paired differences and SHA-256 hashes of the tracked inputs. "
        "Each row uses integer subpixels with 256 per pixel, right-positive X, down-positive Y "
        "and up-positive vertical speed. Visits are CPU updates without any frame-rate assumption.", "",
        "## Jump after the punch", "",
        "The release position, fractions, upward speed and RNG seed 5920 come from the opening "
        "[observation](../x1-intro/encounter-opening.csv). Both runs use HP 16, no body contact "
        "and no incoming weapons. The fixed player X tests opposite facings at a gap of 39. "
        "Each update advances the shared RNG before running the action. The ROM uses stage 00 "
        "foreground data. An independent test queries the terrain on the entire sampled platform "
        "for the managed terrain callback.", "",
        "The ROM starts dash on visit 1, selects punch on 4, starts its attack sequence on 20 "
        "and returns to decision on 45. The near choice on 46 sets actor +$10 bit 7 and action $0A. "
        "At $83:D1F9, 16-bit BIT +$0F reads that flag from the adjacent byte. The negative case "
        "negates the retained horizontal velocity before integration, then clears the flag. "
        "Compare IntroArmorCombat.Advance case 10 and the selector in "
        "[x1-shared-83d0da](../native-code/x1/x1-shared-83d0da.md).", "",
        "| Player X | Matched visits | First differing visit | ROM vx | Managed vx | End X gap in pixels |",
        "| ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for jump in d["jumps"]:
        changes = jump["changes"]
        if changes:
            a, b = changes[0]["native"], changes[0]["managed"]
            gap = abs(changes[-1]["native"][3] - changes[-1]["managed"][3]) / 256
            result = f"{a[0]} | {a[5]} | {b[5]} | {gap:g}"
        else:
            result = "none | — | — | 0"
        lines.append(f"| {jump['playerX']} | {jump['visits'] - len(changes)} | {result} |")
    lines.extend([
        "", "## Stun completion on a firing visit", "",
        "The recorded first shot is aimed on visit 693. Two controls move its starting X left "
        "while keeping the angle, speed, targets and initial seed. The ROM uses the standing "
        "rectangle and the visible shot flag. Stop at $84:9D07 after geometric overlap. The managed "
        "probe uses IntroStunMotion.Touches. Before 739 the vertical gap alone excludes contact. "
        "These three impact times agree in this sample. See the wider "
        "[contact sweep](../native-player-contacts/README.md) for differences on other edges.", "",
        "The second probe starts from the recorded state at 739. It assumes an eligible, accepted "
        "stun on the overlap visit and a leftward recoil. The CPU player pass at $81:813C and terrain "
        "pass at $81:9D5D produce the ready bit, then $81:8ED9 sets player +$7E bit 7 before "
        "the actor update on the 31st visit after impact. IntroCaptureMotion.Advance supplies the "
        "managed condition. The two altered launches are sensitivity tests. They have no recorded "
        "controller route. No branch crosses the excluded device access.", "",
        "| First shot offset | ROM hit | Managed hit | First different visit | ROM state | Managed state | Differences |",
        "| ---: | ---: | ---: | ---: | --- | --- | ---: |",
    ])
    for run in d["captures"]:
        changes = run["changes"]
        if changes:
            a, b = changes[0]["native"], changes[0]["managed"]
            states = f"{a[0]} | {a[1]:02X}/{a[2]:02X} | {b[1]:02X}/{b[2]:02X}"
        else:
            states = "none | — | —"
        lines.append(f"| {-run['shift']} | {run['nativeHit']} | {run['managedHit']} | {states} | {len(changes)} |")
    lines.extend([
        "", "At 792 the native retreat calls $83:D725, sets $04/00 at $83:D41C and returns "
        "through $83:86F1. The $83:D755 ready check occurs on the next decision. Both sides "
        "issue the second shot. On the −40 control, readiness coincides with that firing exit. "
        "Review the final phase filter in IntroArmorCombat.Advance and the separate "
        "IntroArmorEncounter.AdvanceCombat caller. The following visit includes the second "
        "shot's aim draw before the action. A skipped decision also changes the RNG stream.", "",
        "## Isolated decision controls", "",
        f"The separate dispatch matrix has {d['cases']} rows, including "
        f"{len(d['choices'])} differing rows. It supplies readiness directly at action $04 "
        "for distances 31, 32, 159 and 160, HP 3 or 4 and twelve seeds spanning the selection "
        "branches. This exercises the late capture test even when the provisional result is "
        "jump $0A or retreat $18. The matrix measures the callable contract. It does not "
        "establish how often each combination occurs during gameplay.", "",
        "## Reproduction", "",
        "Run `python -B tools/parity/native_x1_armor_choice.py` with the configured X1 image. "
        "The default reruns the native probes and compares them with the recorded managed states. "
        "Add `--compare-managed` to run a fresh .NET 9 fixture in a private build of the tracked "
        "C# sources and enemy metadata. Use `--compare-managed --write` after reviewing changes "
        "to the inputs, interpretation and tests.", "",
        "The recorded checkout uses the three-argument overlap method. When running against "
        "the four-argument method, the fixture follows the managed intro regression. The "
        "first shot launches at 692, is aimed at 693 and first moves at 694. The previous "
        "visibility flag becomes true on 695. The three candidate impacts are much later.", "",
    ])
    text = json.dumps(d, indent=2, ensure_ascii=False)
    # Keep the short numeric observation rows together for review.
    text = re.sub(r"\[\s*-?\d+(?:,\s*-?\d+)*\s*\]",
                  lambda m: json.dumps(json.loads(m.group())), text)
    return {"README.md": "\n".join(lines), "comparison.json": text + "\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Writing requires a fresh managed comparison")
    image = asm.load_game("X1")
    result = report(image, managed()) if args.compare_managed else recorded(image)
    print(_counts(result))
    asm.verify(documents(result), DEST, args.write)


if __name__ == "__main__":
    main()

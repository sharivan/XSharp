"""Compare the first pursuit of both X1 Batton subtypes over the same target paths."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x1_batton_opening as bats


DEST = asm.ROOT / "docs/parity/native-batton-opening"
FILES = (
    "XSharp.Enemies.X1/Enemies/Functional/BattonControl.cs",
    "XSharp.Enemies.X1/Enemies/Functional/BattonBone.cs", "XSharp.Enemies.X1/Enemies/Functional/BattonM501.cs",
    "XSharp.Enemies.X1/Assets/Enemies/BattonBone.json", "XSharp.Enemies.X1/Assets/Enemies/BattonM501.json",
    "XSharp.Enemies.X1/Assets/Enemies/BattonBone.animations.json",
    "XSharp.Enemies.X1/Assets/Enemies/BattonM501.animations.json",
    "XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs",
    "XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs", "XSharpShared/Engine/Enemies/Native/NativeAim32.cs",
    "XSharp.Enemies.Common/ContentEnemy.cs", "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/Camera.cs", "XSharp/Engine/BaseEngine.cs", "XSharpShared/Engine/Consts.cs",
    "XSharpShared/Math/Fixed/Geometry/Vector.cs",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp.Tests/X1BattonBoneReviewTests.cs", "XSharp.Tests/X1BattonM501ReviewTests.cs",
    "XSharp.Tests/BattonPlacementTests.cs",
    "docs/parity/penguin-stage-cave/native/metadata.json", "docs/parity/penguin-stage-cave/native/scene.bin.gz",
    "tools/parity/native_probe.py", "tools/parity/native_placements.py", "tools/parity/annotated_routines.py",
    "tools/parity/native_camera_preload.py", "tools/parity/native_layouts.py", "tools/parity/native_object_programs.py",
    "tools/parity/test_x1_stage_admission.py", "tools/parity/native_x1_stage_composition.py",
    "tools/parity/test_x1_bank81_effects.py", "tools/parity/test_x1_bank81_successors.py",
    "tools/parity/test_x1_bee_capacity.py", "tools/parity/test_x1_carrier_readers.py",
    "tools/parity/test_x1_bomb_slot_order.py", "tools/parity/test_x1_batton_opening.py",
    "tools/parity/native_batton_opening.py",
)
CS_NAME = "BattonOpeningResearch.cs"
FILTER = "FullyQualifiedName~ResearchBattonOpening"
CASES = tuple(f"bat_{marker}_{alignment}" for marker in bats.MARKERS for alignment in ("current", "next"))
COLUMNS = bats.COLUMNS

FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class BattonOpeningResearch
{
    const BindingFlags Local = BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly Type Host = typeof(CommonEnemyIntegrationTests);

    [Theory]
    [InlineData(14, true, 158, 204, 43, 1637, 0, 1104, 0)]
    [InlineData(14, false, 158, 204, 43, 1637, 0, 1104, 0)]
    [InlineData(15, true, 245, 307, 130, 1784, 1, 1204, 118)]
    [InlineData(15, false, 245, 307, 130, 1784, 1, 1204, 118)]
    [InlineData(17, true, 1, 71, 1, 1232, 0, 569, 0)]
    [InlineData(17, false, 1, 71, 1, 1232, 0, 569, 0)]
    [InlineData(19, true, 1, 71, 1, 1360, 0, 571, 0)]
    [InlineData(19, false, 1, 71, 1, 1360, 0, 571, 0)]
    public void ResearchBattonOpening(int marker, bool current, int first, int last, int logic,
        int x, int fx, int y, int fy)
    {
        using var host = new CommonEnemyIntegrationTests();
        var engine = BaseEngine.Engine;
        typeof(BaseEngine).GetField("playerProfile", Local)!.SetValue(engine, PlayerProfile.X1);
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        bool bone = marker != 17;
        Type type = bone ? typeof(BattonBone) : typeof(BattonM501);
        Host.GetMethod("PrepareEventSpawning", Local)!.Invoke(host, null);
        Host.GetMethod("Prepare", Local, null, [typeof(Type)], null)!.Invoke(host, [type]);
        var player = (Player)Host.GetMethod("Target", Local)!.Invoke(host, null)!;
        player.NoClip = true;
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((x, y), false);
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        // Integer target coordinates are measured in the existing cave WRAM
        // recording or fixed by the two controlled mine approaches.
        int[] px = marker switch
        {
            14 => [1506, 1507, 1509, 1510, 1512, 1513, 1515, 1516, 1518, 1519, 1520, 1522,
                   1523, 1525, 1526, 1528, 1529, 1531, 1532, 1534, 1535, 1537, 1538, 1540,
                   1541, 1542, 1544, 1545, 1547, 1548, 1550, 1551, 1553, 1554, 1556, 1557,
                   1559, 1560, 1562, 1563, 1565, 1566, 1567, 1569, 1570, 1572, 1573],
            15 => [1634, 1635, 1636, 1638, 1639, 1641, 1642, 1644, 1645, 1647, 1648, 1650,
                   1651, 1653, 1654, 1656, 1657, 1659, 1660, 1661, 1663, 1664, 1666, 1667,
                   1669, 1670, 1672, 1672, 1673, 1675, 1676, 1678, 1679, 1681, 1682, 1683,
                   1685, 1686, 1688, 1689, 1691, 1692, 1694, 1695, 1697, 1698, 1700, 1701,
                   1703, 1703, 1704, 1706, 1707, 1708, 1710, 1711, 1713, 1714, 1716, 1717,
                   1719, 1720, 1722],
            _ => []
        };
        int[] py = marker switch
        {
            14 => [1151, 1150, 1150, 1150, 1149, 1149, 1148, 1148, 1148, 1147, 1147, 1147,
                   1146, 1146, 1146, 1145, 1145, 1144, 1144, 1144, 1143, 1143, 1143, 1142,
                   1142, 1142, 1141, 1141, 1140, 1140, 1140, 1139, 1139, 1139, 1138, 1133,
                   1128, 1123, 1119, 1115, 1111, 1107, 1104, 1101, 1101, 1102, 1102],
            15 => [1135, 1135, 1135, 1135, 1135, 1135, 1135, 1135, 1135, 1135, 1135, 1135,
                   1135, 1135, 1135, 1135, 1135, 1135, 1135, 1135, 1135, 1135, 1135, 1135,
                   1135, 1135, 1135, 1135, 1135, 1136, 1137, 1138, 1139, 1140, 1142, 1144,
                   1146, 1149, 1152, 1155, 1158, 1161, 1165, 1167, 1167, 1167, 1167, 1167,
                   1167, 1167, 1167, 1168, 1169, 1170, 1171, 1172, 1174, 1176, 1178, 1181,
                   1184, 1187, 1190],
            _ => []
        };
        void Target(int t)
        {
            player.Origin = marker < 17 ? new Vector(px[t-first], py[t-first])
                                         : new Vector(x - (t <= 2 ? 128 : 127), y + 112);
            clock.SetValue(engine, (long)(logic + t - first));
        }
        Target(first);
        var origin = new Vector(FixedSingle.FromSubpixels(x * 256 + fx), FixedSingle.FromSubpixels(y * 256 + fy));
        BattonControl body;
        if (bone)
            body = engine.Entities.Create<BattonBone>(new { Origin = origin, LimitVerticalPursuit = marker < 17 });
        else
            body = engine.Entities.Create<BattonM501>(new { Origin = origin });
        typeof(Entity).GetProperty("CameraEventSlotAddress", Local)!.SetValue(body, (ushort)0x0E68);
        body.Spawn();
        Host.GetMethod("FinishSpawn", Local)!.Invoke(host, [body]);
        body.KillOnOffscreen = false;
        int Byte(string key) => Convert.ToInt32(typeof(BattonControl).GetField(key, Local)!.GetValue(body));
        var program = typeof(OriginalAnimatedEnemy).GetField("OriginalAnimation", Local)!.GetValue(body)!;
        int Value(string key) => Convert.ToInt32(program.GetType().GetProperty(key)!.GetValue(program));
        var rows = new List<int[]>();
        for (int t = first; t <= last; t++)
        {
            Target(t);
            if (t > first || current)
            {
                foreach (string action in new[] { "PreThink", "DoFrame", "PostThink" })
                    typeof(Entity).GetMethod(action, Local)!.Invoke(body, null);
            }
            Assert.True(body.Alive && !body.MarkedToRemove);
            rows.Add([t, Byte("mode"), Byte("phase"), Value("Flags"), Value("Remaining"),
                Value("Frame"), Byte("unfolding"), Byte("flapTimer"), Byte("flapPeriod"), Byte("timer"),
                body.Origin.X.RawValue >> 8, body.Origin.Y.RawValue >> 8, player.Origin.X.Floor(), player.Origin.Y.Floor()]);
        }
        string alignment = current ? "current" : "next";
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            $"bat_{marker}_{alignment}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    image, scene = asm.load_game("X1"), bats.captured_scene()
    traces = {marker: bats.opening_trace(image, marker, scene=scene)[0] for marker in bats.MARKERS}
    return {key: traces[int(key.split("_")[1])] for key in CASES}


def _check(marker, rows):
    _, _, x, y, _, first, last = bats.MARKERS[marker]
    visits.require_visits(rows, last-first+1, len(COLUMNS), first)
    fx, fy = (1, 118) if marker == 15 else (0, 0)
    if rows[0][10:12] != [x*256 + fx, y*256 + fy]:
        raise ValueError("Invalid initial position")
    for row in rows:
        if (row[1], row[2]) not in ((2, 0), (4, 0), (4, 2)) or row[6] not in (0, 1):
            raise ValueError("Unexpected pursuit state")
        if not all(0 <= field <= 255 for field in row[3:9]) or not 0 <= row[9] <= 600:
            raise ValueError("Invalid actor field")
        if marker in (17, 19) and row[12:] != [x - (128 if row[0] <= 2 else 127), y + 112]:
            raise ValueError("Invalid mine approach")


def _timeline(rows):
    def first(predicate):
        return next((r[0] for r in rows if predicate(r)), None)

    return dict(wake=first(lambda r: r[1] == 4), latch=first(lambda r: r[6] == 1),
                flight=first(lambda r: r[2] == 2), movement=first(lambda r: r[10:12] != rows[0][10:12]))


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Missing or unexpected scenario")
    result = {}
    for key in CASES:
        marker = int(key.split("_")[1])
        a, b = samples[key], observations[key]
        _check(marker, a)
        _check(marker, b)
        if a != samples[f"bat_{marker}_current"]:
            raise ValueError("Different native histories across timing controls")
        if any(r[12:] != s[12:] for r, s in zip(a, b)):
            raise ValueError("Unpaired player coordinates")
        differences = [(r, s) for r, s in zip(a, b) if r != s]
        result[key] = dict(rows=len(a), differences=len(differences),
                           fields={name: sum(r[i] != s[i] for r, s in differences)
                                   for i, name in enumerate(COLUMNS)},
                           native=_timeline(a), managed=_timeline(b),
                           positionChanges=[r[0] for r, s in differences if r[10:12] != s[10:12]],
                           poseChanges=[r[0] for r, s in differences if r[5] != s[5]],
                           changed=[r[0] for r, _ in differences])
    return result


def documents(samples, observations, hashes=None):
    result = analyze(samples, observations)
    lines = [
        "# X1 Batton wake, script advance and first pursuit", "",
        "The first two markers come from the Penguin cave in stage 08. Their visit numbers "
        "are local cave frames. The other two come from the stage 03 mine and use a controlled "
        "approach beginning at the first actor call. The same native history is compared twice. "
        "The .NET 9 fixture runs the first controller call on the spawn visit (**current**) "
        "or one visit later (**next**). The latter is an independent timing control.", "",
        "In each timeline, read the first wake, opening latch, flight state and position change "
        "in order. A dash denotes a transition that did not occur. Counts are unequal rows.", "",
        "| Marker | First call | ROM timeline | XSharp timeline | Duration | Pose | Position | Any / rows |",
        "| --- | --- | --- | --- | ---: | ---: | ---: | ---: |",
    ]

    def timeline(item):
        return " / ".join(str(value) if value is not None else "–" for value in item.values())

    for key, item in result.items():
        _, marker, timing = key.split("_")
        lines.append(f"| {marker} | {timing} | {timeline(item['native'])} | {timeline(item['managed'])} | "
                     f"{item['fields']['remaining']} | {item['fields']['pose']} | {len(item['positionChanges'])} | "
                     f"{item['differences']} / {item['rows']} |")
    lines.extend([
        "", "## Why the two alignments differ", "",
        "At initialization the ROM loads the first duration. On successful wake $87:A18D "
        "transfers Bone to the same animation advance used on a failed wake. M-501 instead "
        "loads a new program at $87:A1A1. Bone later sets +$3B and advances immediately "
        "after loading its opening program. Flight loads a 600-visit timer one call before "
        "the first position update.", "",
        "The measured BattonControl starts with SetOriginalAnimation during spawn. The "
        "current alignment also calls AdvanceFlight in that first visit. In the waiting "
        "branch the first advance changes the remaining duration. On a successful wake "
        "Bone skips that advance. Inspect marker 15 in particular.", "",
        "| Cave frame | ROM duration / pose | XSharp current | XSharp next |",
        "| ---: | --- | --- | --- |",
    ])
    for t in (245, 260, 261, 271, 272, 273, 274):
        rows = (samples["bat_15_current"][t-245], observations["bat_15_current"][t-245],
                observations["bat_15_next"][t-245])
        lines.append(f"| {t} | " + " | ".join(f"{r[4]} / {r[5]}" for r in rows) + " |")
    lines.extend([
        "", "Changing only the timing of the first call affects the duration at the wake "
        "boundary. Compare the movement columns before proposing a shift for every actor. "
        "A pose here is the low seven bits of +$17 versus NativeSpriteAnimation.Frame. "
        "The probe has no rendered output.", "",
        "## Inputs and boundaries", "",
        "The executable image is always X1 USA 1.0. The separate Rev 1 input is the existing "
        "[Penguin cave recording](../penguin-stage-cave/README.md). For markers 14 and 15 "
        "the right-edge scanner uses the previous camera, and the vacant slot supplies "
        "eleven residual bytes from the visit before its claim. Marker 15 retains fractions "
        "1 and 118. The actor sweep uses the captured integer player coordinates and logic "
        "clock each visit. The prior camera is supplied again before each sweep. Object set "
        "0 supplies the effect resource pair, also present in sets 1 to 3. All 64 body "
        "bytes agree with the recorded WRAM for 47 and 63 successive visits respectively, "
        "ending before the lethal shots. No post-update body byte is restored.", "",
        "In the mine the original scanner admits marker 17 (M-501) or 19 (Bone) separately. "
        "The player is 112 pixels below and 128 to the left of the marker, then 127 to "
        "the left from visit 3 onward. The camera stays at (marker X − 128, 512) during "
        "the actor sweep. These controlled targets test the strict comparison against "
        "the word at $86:E47D. No claim is made about reaching those poses by ordinary input.", "",
        "The integration fixture creates the real enemy and supplies the same target path, "
        "integer clock and camera slot $0E68. It sets the camera to the marker, turns off "
        "offscreen retirement and calls PreThink, DoFrame and PostThink directly. BaseEngine "
        "runs CompleteGameplaySpawns before its entity passes. The fixture isolates the "
        "relative timing and omits the live spatial admission and frame scheduler, other "
        "actors, projectiles, effect allocation, player damage and later pursuits.", "",
        "The managed CSV uses the same columns as the native CSV, without a header. X and "
        "Y are absolute subpixels (256 per pixel). Player coordinates are integers in pixels. "
        "The remaining columns record the script flags, duration, pose and controller "
        "state. The comparison JSON records per-field counts and hashes of the inputs. "
        "Set XSHARP_TEST_ROM_X1 to replay the native side. A new managed run needs .NET 9.", "",
        "```sh",
        "python -B tools/parity/native_batton_opening.py",
        "python -B tools/parity/native_batton_opening.py --compare-managed",
        "python -B -m unittest discover -s tools/parity -p test_native_batton_opening.py",
        "```", "",
    ])
    docs = visits.pack(["X1"], FILES, CASES, observations, result, "\n".join(lines), hashes)
    docs["native.csv"] = visits.table(["case", *COLUMNS],
                                      ([name, *r] for name in CASES for r in samples[name]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

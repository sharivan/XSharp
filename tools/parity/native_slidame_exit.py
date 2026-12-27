"""Compare bounded X2 Slidame field updates, exit programs and final foreground state."""

import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_slidame_exit as cpu


DEST = asm.ROOT / "docs/parity/native-slidame-exit"
FILES = ("XSharp.Enemies.X2/Enemies/Functional/Slidame.cs",
         "XSharp.Enemies.X2/Enemies/Functional/SlidameSideDevice.cs",
         "XSharp.Enemies.X2/Enemies/Functional/SlidameFieldContact.cs",
         "XSharp.Enemies.X2/Enemies/Functional/SlidameTerrain.cs",
         "XSharp.Enemies.X2/X2ActorDispatcher.cs",
         "XSharp/Engine/Entities/SnesObjectPoolController.cs",
         "XSharp/Engine/World/LayoutMapChanges.cs", "XSharp/Engine/World/Layout.cs",
         "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
         "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/SlidameControlTests.cs",
         "tools/parity/native_probe.py", "tools/parity/native_layouts.py", "tools/parity/native_placements.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank02_actors.py",
         "tools/parity/test_x2_slidame_pressure.py", "tools/parity/test_x2_slidame_exit.py",
         "tools/parity/native_slidame_exit.py", "docs/enemies/native/slidame-encounter-source.json")
CASES = tuple(f"slidame-exit-{key}" for key in (*range(5), *cpu.INTERRUPT, "221-late"))
FIELDS = ("visit state bodyX bodyY devices leftX rightX fields movement closure cells "
          "sha0 sha1 sha2 sha3 sha4 sha5 sha6 sha7").split()
CS_NAME = "X2SlidameExitResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2SlidameExit"
FIXTURE = r"""
using System.Buffers.Binary;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SlidameExitResearch
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    private static int[] MapDigest(Layout layout)
    {
        var capture = typeof(Layout).GetMethod("CaptureMapChanges", Hidden)!;
        string raw = (string)capture.Invoke(layout, null)!;
        using var doc = JsonDocument.Parse(raw);
        string text = string.Join("\n", doc.RootElement.EnumerateArray().Select(c =>
            $"{c.GetProperty("Row").GetInt32()},{c.GetProperty("Col").GetInt32()},{c.GetProperty("Map").GetInt32()}"));
        var digest = SHA256.HashData(Encoding.UTF8.GetBytes(text));
        return [doc.RootElement.GetArrayLength(), .. Enumerable.Range(0, 8).Select(
                i => BinaryPrimitives.ReadInt32BigEndian(digest.AsSpan(4 * i)))];
    }

    [Theory]
    [InlineData(0, 6528, 688, 410, 105, 16, 0, false)]
    [InlineData(1, 1408, 3744, 3338, 154, 33, 0, false)]
    [InlineData(2, 896, 2928, 2466, 175, 40, 0, false)]
    [InlineData(3, 640, 1904, 1442, 175, 40, 0, false)]
    [InlineData(4, 1920, 816, 258, 212, 40, 0, false)]
    [InlineData(0, 6528, 688, 410, 105, 16, 221, false)]
    [InlineData(0, 6528, 688, 410, 105, 16, 299, false)]
    [InlineData(0, 6528, 688, 410, 105, 16, 313, false)]
    [InlineData(0, 6528, 688, 410, 105, 16, 314, false)]
    [InlineData(0, 6528, 688, 410, 105, 16, 315, false)]
    [InlineData(0, 6528, 688, 410, 105, 16, 221, true)]
    public void ResearchX2SlidameExit(int variant, int x, int y, int anchor, int rise, int groups, int early, bool late)
    {
        using var fixture = new CommonEnemyIntegrationTests();
        var type = fixture.GetType();
        var engine = (BaseEngine)type.GetField("engine", Hidden)!.GetValue(fixture)!;
        object? Call(string name, params object?[] args) => type.GetMethod(name, Hidden)!.Invoke(fixture, args);
        engine.UseOriginalObjectSlots = true;
        int stage = variant == 0 ? 0 : 9;
        typeof(BaseEngine).GetProperty("CurrentStage")!.SetValue(engine, (ushort)stage);
        var world = (World)Activator.CreateInstance(typeof(World), Hidden, null, [16, 28], null)!;
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, world);
        Call("Floor");
        Call("SetSlidamePackage", stage, variant == 0 ? 21 : 137);
        var body = (Slidame)Call("SpawnSlidame", (ushort)variant, new Vector(x, y))!;
        var player = (Sprite)Call("Target")!;
        player.GetType().GetProperty("NoClip")!.SetValue(player, true);
        player.Origin = (x - 73, y);
        engine.Camera.LeftTop = (x - 128, y - 128);
        var layout = world.ForegroundLayout;
        layout.AddMap((x - 96, (anchor + 5) & ~15), CollisionData.SOLID);
        layout.AddMap((x + 80, (anchor + 5) & ~15), CollisionData.SOLID);
        var rows = new List<int[]>();
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        int move = 0, close = 0;
        engine.NativeSoundRequested += r =>
        {
            if (r.Command == (variant == 0 ? 0x71 : 0x72)) move++;
            if (r.Command == 0x5D) close++;
        };
        int Raw(FixedSingle v) => (int)(v.RawValue >> 8);
        if (early > 0 && !late)
        {
            clock.SetValue(engine, 0L);
            Call("PrepareSlidameDestruction");
        }
        int gate = early == 0 ? rise + 215 : early;
        int end = early == 0 ? gate + groups + 2 : gate + 30;
        for (int tick = 0; tick <= end; tick++)
        {
            move = close = 0;
            if (tick == gate)
            {
                engine.Camera.Left = x - 385;
                if (late) Call("PrepareSlidameDestruction");
            }
            clock.SetValue(engine, (long)tick + (variant == 2 ? 115 : 51));
            if (tick == gate && early == 221)
            {
                var dispatcher = engine.Entities.Single(s => s.GetType().Name == "X2ActorDispatcher");
                byte counter = (byte)dispatcher.GetType().GetProperty("CurrentLogicCounter", Hidden)!.GetValue(dispatcher)!;
                Assert.Equal(late ? 1 : 16, (int)counter);
            }
            Call("AdvanceSlidameEncounter", body);
            if (tick < (early == 0 ? rise + 74 : gate - 1)) continue;
            var phase = typeof(Slidame).GetField("phase", Hidden)!.GetValue(body)!.ToString();
            int code = !body.Alive || body.MarkedToRemove ? 0 : phase switch
            {
                "AtAnchor" => 6, "Departing" => 8, "Parked" => 10, "Restoring" => 12,
                "Leaving" => 14, _ => throw new InvalidOperationException(phase)
            };
            var sides = engine.Entities.OfType<Sprite>().Where(e => e.GetType().Name == "SlidameSideDevice" &&
                e.Alive && !e.MarkedToRemove).OrderBy(s => s.Origin.X.Floor()).ToArray();
            int fields = engine.Entities.Count(e => e.GetType().Name == "SlidameField" && e.Alive && !e.MarkedToRemove);
            rows.Add([tick, code, Raw(body.Origin.X), Raw(body.Origin.Y), sides.Length,
                      sides.Length > 0 ? Raw(sides[0].Origin.X) : -1, sides.Length > 1 ? Raw(sides[1].Origin.X) : -1,
                      fields, move, close, .. MapDigest(layout)]);
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        var suffix = late ? "221-late" : (early == 0 ? variant : early).ToString();
        File.WriteAllText(Path.Combine(path, $"slidame-exit-{suffix}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    image = asm.load_game("X2")
    markers = cpu.markers(image)
    runs = {}
    for variant in range(5):
        rows, _, _, forks = cpu.ordinary(image, variant, markers[variant])
        runs[CASES[variant]] = rows
        for tick, (interrupted, _, _) in forks.items():
            runs[f"slidame-exit-{tick}"] = interrupted
    runs[CASES[-1]] = runs["slidame-exit-221"]
    return runs


def _checked(case, rows):
    key = int(case.split("-")[2])
    if key < 5:
        first = cpu.RISE[key] + 74
        count = 144 + cpu.GROUPS[key]
    else:
        first = key - 1
        count = 32
    visits.require_visits(rows, count, len(FIELDS), first=first)
    for row in rows:
        if (row[1] not in (0, 6, 8, 10, 12, 14)
                or any(not 0 <= row[k] < 1 << 24 for k in (2, 3))
                or any(not -1 <= row[k] < 1 << 24 for k in (5, 6))
                or row[4] != sum(x >= 0 for x in row[5:7])
                or row[7] not in range(17) or row[8] not in range(3)
                or row[9] not in (0, 1) or not 0 <= row[10] <= 4096
                or any(not -(1 << 31) <= x < 1 << 31 for x in row[11:])):
            raise ValueError(f"Invalid {case} observation on {row[0]}")
    return rows


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Incomplete Slidame exit cases")
    report = {}
    for case in CASES:
        pairs = list(zip(_checked(case, samples[case]), _checked(case, measured[case]), strict=True))
        gaps = {name: sum(a[i] != b[i] for a, b in pairs) for i, name in enumerate(FIELDS[:11])}
        gaps["mapDigest"] = sum(a[11:] != b[11:] for a, b in pairs)
        first = next((a[0] for a, b in pairs if a != b), None)
        report[case] = dict(count=len(pairs), changedRows=sum(a != b for a, b in pairs), first=first,
                            different=gaps, movement=sum(a[8] for a, _ in pairs), closure=sum(a[9] for a, _ in pairs),
                            managedMovement=sum(b[8] for _, b in pairs), finalCells=pairs[-1][0][10])
    return report


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    table = []
    for case, item in report.items():
        rows = samples[case]
        active = max(r[10] for r in rows if r[1] in (6, 8, 10))
        table.append(f"| {case.removeprefix('slidame-exit-')} | {rows[0][0]}–{rows[-1][0]} | "
                     f"{item['count']} | {item['movement']} / {item['managedMovement']} | {item['closure']} | "
                     f"{active} / {item['finalCells']} | {item['changedRows']} |")
    grid = "\n".join(table)
    text = f"""# X2 Slidame field motion and terrain reset

The two implementations agree on the measured fields for all five
placements and five interrupted Intro branches, a total of **1,049
visit comparisons**. Each comparison includes the cumulative foreground
edits at that visit. The additional clock control changes two movement
requests on one visit.

| Variant or exit visit | Visits | Rows | Movement CPU / managed | Closure | Cells before / after reset | Different rows |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
{grid}

## Scope and reproduction

The [body](../native-code/x2/x2-actor-slidame.md) accepts the player on
visit zero. [The fields](../native-code/x2/x2-pool-f59a-03.md) are
allocated on visits 179, 228, 249, 249 and 286. Each trial includes all
five layers of state used by this comparison. They are the body, the
pair of side devices, the field count, the two CPU command sites and
the edited foreground. The table counts movement and closure requests
without evaluating audio output. Coordinates use 1/256 pixel units.

* `test_x2_slidame_exit.py` starts at one actual marker per run and
  supplies the stage foreground, the associated map pointers, the
  player's integer coordinates at (X−73,Y) and the camera at
  (X−128,Y−128). X and Y denote the marker. The player does not
  participate in collision. Each visit starts with the supplied clock
  and drained presentation cursors. The field scan precedes the body,
  then the two devices. The small-object pass follows them.
* The .NET fixture calls `AdvanceSlidameEncounter` in the existing
  integration host. It enables original slot limits, uses a 16 by 28
  scene test world, installs the expected map IDs and places two solid
  stops at X−96 and X+80 on the side row. Positions are absolute.
  The player has NoClip. Test scene and map identities exercise the
  actual controller and placement functions. No level artwork, pixel
  output or music is involved in the comparison.
* The supplied logic clock starts at 51 except for variant 2, which
  starts at 115 to align movement and closure requests with the
  [stage 09 probe](../../enemies/native/slidame-encounter-source.json).
  Camera X changes to X−385 at arrival plus 215. The five ordinary
  comparisons run from allocation through body retirement.

## Ordered updates

* Stage 09 variant 3 begins at (640,1904). On visit 344 the right
  field in slot $1638 reaches 648.5 and its integer X equals the
  shifted endpoint 648. The body clears the lone low stop bit and
  retains $80. On 345 the second left record at $1548 reaches 632
  and blocks the next record, still at 631.5. Both flags end at $81.
  The pair renews the closure request from 345 through 384, giving
  40 requests. Each other placement has eight.
* $2A:A8C4 writes 459, 456, 524, 376 and 544 cells during the field
  phase, with repeats. The script compares the Intro's 244 distinct
  cells with the archived translated digest. The restoration programs
  from $06:BB99 execute 16, 33, 40, 40 and 40 groups. Their 288, 432,
  512, 456 and 512 stores match all five archived group-order hashes.
  The managed comparison takes the last write per cell at each visit.
  It cannot establish order between overlapping stores within a visit.
* The CPU copies the full Intro state before visits 221, 299, 313,
  314 and 315. Each copy changes only the camera position and keeps
  the ordinary clock. Managed trials run the same prefixes again.
  The table includes one visit before the camera change and 30 after.
  On 221 the fields move before the exit and run once more before
  removal on 222. The body retires after 18 visits. Both side bursts
  occur after 27, nine visits after the body is gone. At 299 the
  near-target path shortens the burst delay to five.
* A camera change on 313 or 314 causes two bursts one visit later.
  With the change on 315 the narrow screen test parks the body first.
  The reset starts on 316, fields survive until the update on 317
  and the two bursts are absent. The CPU tests check the burst and
  teardown requests in addition to the shared comparison columns.

## Dispatcher clock control

On interrupted runs the managed dispatcher is created with the host
clock at zero. The `221-late` control creates it immediately before the
gate, with the previous host clock of 271. `X2ActorDispatcher.OnSpawn`
sets the counter origin there, so host visit 272 reads 1 instead of
16. The fixture checks both readings. The two movement requests on
visit 221 are absent with the later creation. The native schedule
remains unchanged. This differentiates fixture timing from an engine
difference under matching clocks. No full stage admission sequence
was simulated.

Run `python -B tools/parity/native_slidame_exit.py` to check the
saved results, or add `--compare-managed` for new measurements.
[managed.csv](managed.csv) begins with the trial key followed by
{', '.join(FIELDS)}. State is the body phase using native codes.
A missing side has X=−1. Body coordinates after release are retained
values. Cells count distinct edited 16-pixel coordinates. The eight
remaining signed big-endian words encode SHA-256 of sorted
`row,column,mapId` records joined by LF without a final newline.
[comparison.json](comparison.json) identifies the pinned input and
reports disagreements by column."""

    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

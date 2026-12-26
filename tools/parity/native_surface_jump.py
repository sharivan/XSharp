"""Measure X3 surface jump admission, impulse timing and the first seven visits."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x3_bank01_pickups import foreground
from test_x3_player_actions import surface_jump


DEST = asm.ROOT / "docs/parity/native-surface-jump"
FILES = (
    "XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/PlayerWaterEffects.cs", "XSharp/Engine/Collision/SpriteCollider.cs",
    "XSharp/Engine/Collision/CollisionChecker.cs", "XSharpShared/Engine/PlayerPhysicsProfile.cs",
    "XSharpShared/Engine/MegaManX3PhysicsProfile.cs", "XSharpShared/Engine/Collision/CollisionData.cs",
    "XSharpShared/Engine/Collision/CollisionFlags.cs", "XSharpShared/Engine/Consts.cs",
    "XSharp.Physics/VerticalPhysics.cs", "XSharp.Tests/LadderGapPhysicsTests.cs", "XSharp.Tests/PlayerTerrainMotionTests.cs",
    "XSharp.Tests/PlayerWaterEffectTests.cs", "tools/parity/test_x3_player_actions.py",
    "tools/parity/test_x3_bank01_pickups.py", "tools/parity/native_surface_jump.py",
)
CASES = tuple([f"hold{y}" for y in (912, *range(936, 1001), 1024)] + ["tap950", "none950"])
FILTER = "FullyQualifiedName~ResearchSurfaceJump"
MANAGED = "tick x y vy surface underwater floor press held jump rise fall mask exact".split()
CS_NAME = "SurfaceJumpResearch.cs"
FIXTURE = r"""
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public static IEnumerable<object[]> SurfaceJumpCases()
    {
        yield return ["hold", 912];
        for (int y = 936; y <= 1000; y++) yield return ["hold", y];
        yield return ["hold", 1024];
        yield return ["tap", 950];
        yield return ["none", 950];
    }

    [Theory]
    [MemberData(nameof(SurfaceJumpCases))]
    public void ResearchSurfaceJump(string jump, int y)
    {
        var player = WaterPlayer();
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
        var layout = engine.World.ForegroundLayout;
        for (int x = 112; x <= 144; x += 16)
        {
            layout.AddMap((x, 224), CollisionData.WATER_SURFACE);
            for (int row = 240; row <= 320; row += 16)
                layout.AddMap((x, row), CollisionData.WATER);
        }
        player.Origin = (136, y - 736);
        player.Velocity = Vector.NULL_VECTOR;
        player.ClearFloorContact();
        player.Fall();
        player.PushKeys(Keys.NONE);
        player.PushKeys(Keys.NONE);
        Assert.False(player.Landed);
        Assert.True(player.Falling);

        static int Sub(FixedSingle value) => value.RawValue >> 8;
        static int Bit(bool value) => value ? 1 : 0;
        var rows = new List<int[]>();
        for (int tick = 0; tick <= 6; tick++)
        {
            var mask = player.WorldCollider.InnerMaskFlags;
            bool surface = player.WorldCollider.TouchingWaterSurface;
            bool underwater = player.Underwater;
            bool landed = player.Landed;
            bool held = jump == "hold" || jump == "tap" && tick == 0;
            player.Tick(held ? Keys.JUMP : Keys.NONE);
            rows.Add([tick, Sub(player.Origin.X) + 2528 * 256, Sub(player.Origin.Y) + 736 * 256,
                      Sub(player.Velocity.Y), Bit(surface), Bit(underwater), Bit(landed),
                      Bit(player.PressedJump), Bit(player.PressingJump),
                      Bit(player.NormalJumping), Bit(player.GoingUp), Bit(player.Falling),
                      (int)mask, Bit(mask.IsWaterSurface())]);
        }
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, jump + y + ".json"), JsonSerializer.Serialize(rows));
    }
}
"""

NATIVE = "tick x y vy gravity action script delay flag floor samples selected launch".split()


def parameters(name):
    command = name.rstrip("0123456789")
    return int(name[len(command):]), command


def native():
    image = asm.load_game("X3")
    base = foreground(image, 4, 4)
    samples = {}
    for name in CASES:
        y, command = parameters(name)
        samples[name] = [[int(row[key]) for key in NATIVE]
                         for row in surface_jump(image, y, jump=command, base=base)]
    return samples


def _rows(data, columns):
    return [dict(zip(columns, row)) for row in visits.require_visits(data, 7, len(columns), first=0)]


def _first(rows, predicate):
    return next((r["tick"] for r in rows if predicate(r)), None)


def _stats(rows, initial):
    return dict(firstMotion=_first(rows, lambda r: r["y"] != initial),
                firstImpulse=_first(rows, lambda r: r["vy"] < 0),
                firstRise=_first(rows, lambda r: r["y"] < initial),
                endDeltaY=rows[-1]["y"] - initial)


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Missing or extra surface trials")
    result = {}
    for name in CASES:
        y, command = parameters(name)
        a = _rows(samples[name], NATIVE)
        b = _rows(observations[name], MANAGED)
        if any(r["x"] != 2664 * 256 or r["floor"] for r in (*a, *b)):
            raise ValueError(f"Unexpected floor contact or horizontal motion in {name}")
        for r in b:
            if any(r[k] not in (0, 1) for k in MANAGED[4:] if k != "mask"):
                raise ValueError(f"Invalid flags in {name}")
            holding = command == "hold" or command == "tap" and r["tick"] == 0
            if bool(r["held"]) != holding or bool(r["press"]) != (holding and r["tick"] == 0):
                raise ValueError(f"Unexpected input in {name}")
        if a[0]["samples"] not in ((0,) if command == "none" else (1, 2)):
            raise ValueError(f"Unexpected native sample count in {name}")
        cpu = _stats(a, y * 256)
        managed = _stats(b, y * 256)
        cpu.update(samples=a[0]["samples"], selected=a[0]["selected"], launch=_first(a, lambda r: r["launch"]))
        managed.update(surface=b[0]["surface"], underwater=b[0]["underwater"],
                       mask=b[0]["mask"], exact=b[0]["exact"],
                       jump=_first(b, lambda r: r["jump"] or r["rise"]))
        delta = [r["y"] - l["y"] for l, r in zip(a, b)]
        result[name] = dict(y=y, command=command, cpu=cpu, managed=managed,
                            unequalY=[i for i, difference in enumerate(delta) if difference],
                            unequalVY=[i for i, (l, r) in enumerate(zip(a, b)) if l["vy"] != r["vy"]],
                            maxAbsDeltaY=max(map(abs, delta)))
    return result

def ranges(rows):
    groups = []
    for value in sorted(set(rows)):
        if groups and value == groups[-1][1] + 1:
            groups[-1][1] = value
        else:
            groups.append([value, value])
    return ", ".join(str(a) if a == b else f"{a}–{b}" for a, b in groups) or "none"


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    held = [r for r in report.values() if r["command"] == "hold"]
    cpu = [r["y"] for r in held if r["cpu"]["firstRise"] is not None]
    managed = [r["y"] for r in held if r["managed"]["firstRise"] is not None]
    exact = [r["y"] for r in held if r["managed"]["exact"]]
    pure = [r["y"] for r in held if r["managed"]["mask"] == 16 and r["managed"]["surface"]]
    mismatches = sum(len(r["unequalY"]) for r in report.values())
    head = []
    for name in ("hold912", "hold943", "hold944", "hold950", "hold959", "hold960", "hold975",
                 "hold976", "hold992", "hold993", "hold994", "hold1000", "hold1024", "tap950", "none950"):
        info = report[name]
        a, b = info["cpu"], info["managed"]

        def pair(key):
            return " / ".join(str(side[key]) if side[key] is not None else "–" for side in (a, b))

        first = info["unequalY"][0] if info["unequalY"] else "–"
        head.append(f"| {name} | {a['samples']} | {b['mask']} | {b['surface']} | {b['exact']} | "
                    f"{pair('firstImpulse')} | {pair('firstRise')} | {first} | {pair('endDeltaY')} |")

    def path(key):
        left = _rows(samples[key], NATIVE)
        right = _rows(observations[key], MANAGED)
        start = parameters(key)[0] * 256
        return "\n".join(
            f"| {l['tick']} | `${l['action'] & 255:02X}/${l['action'] >> 8:02X}` | "
            f"{l['delay']} | {l['vy']} / {r['vy']} | {l['y'] - start} / {r['y'] - start} |"
            for l, r in zip(left, right))
    message = f"""# X3 surface jump from fall

A fresh Jump at X=2664 with no wall or floor contact exposes two different
decisions. One is whether to admit the jump. The other is when the impulse
first moves the player. Each row starts in fall with zero vertical speed.
The CPU uses X3 USA stage 04. The managed run uses the X3 physics profile
on a translated copy of the tested collision cells.

## Which heights admit a jump?

Holding Jump produces a rise at {len(cpu)} of {len(held)} sampled starting
heights on the CPU and {len(managed)} in C#. The scan covers every integer
Y from 936 to 1000, with additional controls at 912 and 1024. Ranges below
include both ends.

| Observation on the first visit | Initial Y, pixels |
| --- | --- |
| CPU surface selection followed by a rise | {ranges(cpu)} |
| C# rise | {ranges(managed)} |
| C# inner mask has both WATER and SHIFT1 | {ranges(exact)} |
| C# surface predicate true with only WATER | {ranges(pure)} |
| C# rise outside CPU window with both bits | {ranges((set(managed) - set(cpu)) & set(exact))} |

The CPU checks exact material $0E at Y+16 and then, if needed, Y.
At this X, the original cells start at Y=960 for $0E and Y=976 for $0D.
This explains the two halves of the CPU interval. The marker used by
PlayerWaterEffects and the range used for color math have different jobs.
See the [action $48 trace](../native-code/x3/x3-shared-0493d9.md).

The C# fixture observes two sources of extra admissions.

1. The inner collider can still overlap a surface cell when both sampled
   points are below it. The raw mask is 48 at Y=976 through Y=992.
2. `CollisionFlags.WATER_SURFACE` combines WATER (16) and SHIFT1 (32).
   `SpriteCollider.TouchingWaterSurface` checks for any common bit.
   With only WATER present its result is true and
   `CollisionFlagsExtensions.IsWaterSurface` is false. The Y=1024
   trial isolates this from overlap with the $0E row.

Checking both mask bits alone would still leave the first group. These
measurements apply to this falling route with no wall latch, no fresh
ground contact and player +$3C clear. Other actions can bypass the test.

## Timing at Y=950

On the CPU, $04:8570 selects action $48 at t=0. The first visit to $04:93D9
initializes a two-count timer and consumes its first count at t=1.
The next visit clears +$55 and takes $04:A6FE. Holding Jump moves the player
up for the first time at t=3. In Player.cs, surface contact can enter the
ordinary GroundJumpPhysics preparation on the press visit. In these runs
it produces the same 1363-subpixel impulse at t=0 and the first rise at t=1.
The managed first step uses water gravity 33. The first native step consumes
64. With a one-visit tap both launches are canceled before any rise.

Numbers in paired cells are CPU / C#. Vertical velocity and displacement
use 256 units per pixel and increase downwards. The CPU action column is
action/phase and the delay is the raw +$4E byte.

| Held Jump | CPU action | Delay | Velocity | Y change since start |
| ---: | --- | ---: | ---: | ---: |
{path('hold950')}

| One-visit tap | CPU action | Delay | Velocity | Y change since start |
| ---: | --- | ---: | ---: | ---: |
{path('tap950')}

The no-input trial at Y=950 and the controls outside the window also
measure gravity. The CPU starts in $08/00, loading the ordinary fall
row before the final terrain pass can publish water gravity. This initial
state matters for the first downward step. The dry control at Y=912
checks the same fall with no nearby water.

## Selected cases

The first three managed columns show the raw inner mask, the surface
property and the extension method at t=0. The CPU samples column counts the material
comparisons for the surface jump. The last column measures displacement
through t=6. A dash means the event did not occur in these seven visits.

| Trial | CPU samples | Mask | Property | Method | First upward speed | First rise | First unequal Y | Final change in Y |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(head)}

Across all {len(samples)} paired trials, {mismatches} out of {7 * len(samples)}
post-update Y coordinates differ. This count describes a targeted sample of
boundary and gravity controls. The [per-case data](comparison.json) retain the unequal visits and
source fingerprints. [Native rows](native.csv) have a header.
[Managed rows](managed.csv) use `case,{','.join(MANAGED)}`.
Mask, surface, underwater and floor describe the pre-update managed
collider. The three state flags and velocities follow player physics.

## Reproduction and scope

The native run calls $00:D957 including the final terrain pass at $04:B58A.
It keeps the camera at (2560,832), supplies the mapped buttons at +$37 and
+$3B and resets output cursors between visits. All other pools start empty.
CPU flags mark the samples and launch instructions actually executed.

The .NET 9 case calls LadderGapPhysicsTests.WaterPlayer for its asset-free
test setup, captures MegaManX3 physics, clears saved floor contact, selects
Fall, resets velocity and supplies two neutral input samples. Its three
adjacent tile columns at X=112,128,144 and rows at Y=224 for the marker
and Y=240..320 for water map to the verified native cells by adding
(2528,736). The fixture's original floor at Y=128 is above the path.
Each Tick pushes input, runs OnThink and performs physics. The recording
used the same XSharp.Tests sources and fixture against prebuilt matching
assemblies in a reduced .NET project. A fresh full run is available
through the shared comparison tool.

Use the pinned image through XSHARP_TEST_ROM_X3 and run
`python -B tools/parity/native_surface_jump.py` from the repository root.
Add `--compare-managed` to repeat the managed measurement or
`--compare-managed --write` to record a fresh comparison.
No full stage route, PPU output, wall jump or other title is claimed.
"""
    files = visits.pack(("X3",), FILES, CASES, observations, report, message, hashes)
    files["native.csv"] = visits.table(["case", *NATIVE],
                                      ([key, *row] for key in CASES for row in samples[key]))
    return files


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

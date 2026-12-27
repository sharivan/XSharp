"""Compare X1 Sea Attacker contacts at both original body descriptors."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x1_sea_attackers as sea


DEST = asm.ROOT / "docs/parity/native-sea-attacker-contact"
FILES = (
    "XSharp.Enemies.X1/Enemies/Functional/SeaAttacker.cs",
    "XSharp.Enemies.X1/Enemies/Functional/SeaAttackerSpawner.cs",
    "XSharp.Enemies.X1/Assets/Enemies/SeaAttacker.json",
    "XSharpShared/Engine/Enemies/X1/X1SeaAttackerControl.cs",
    "XSharpShared/Engine/Enemies/X1/X1SeaAttackerData.g.cs",
    "XSharp.Enemies.Common/ContentEnemy.cs", "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/Camera.cs", "XSharp/Engine/BaseEngine.cs", "XSharpShared/Engine/Consts.cs",
    "XSharpShared/Math/Fixed/Geometry/Vector.cs", "XSharpShared/Math/Fixed/Geometry/Box.cs",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp.Tests/X1SeaAttackerReviewTests.cs", "XSharp.Tests/X1SeaAttackerControlTests.cs",
    "tools/parity/native_probe.py", "tools/parity/native_placements.py", "tools/parity/annotated_routines.py",
    "tools/parity/native_camera_preload.py", "tools/parity/native_layouts.py", "tools/parity/native_object_programs.py",
    "tools/parity/test_x1_stage_admission.py", "tools/parity/native_x1_stage_composition.py",
    "tools/parity/test_x1_bank81_effects.py", "tools/parity/test_x1_bank81_successors.py",
    "tools/parity/test_x1_bee_capacity.py", "tools/parity/test_x1_carrier_readers.py",
    "tools/parity/test_x1_bomb_slot_order.py", "tools/parity/test_x1_sea_attackers.py",
    "tools/parity/native_sea_attacker_contact.py",
)
CS_NAME = "SeaAttackerContactResearch.cs"
FILTER = "FullyQualifiedName~ResearchSeaAttackerContact"
ROUTES = {f"sea_route{last}": last for last in sea.TARGETS}
EDGES = tuple(f"sea_{shape}_{direction}" for shape in ("tall", "sphere") for direction in ("left", "right"))
CASES = (*ROUTES, *EDGES)
COLUMNS = sea.COLUMNS

FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class SeaAttackerContactResearch
{
    const BindingFlags Local = BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly Type Host = typeof(CommonEnemyIntegrationTests);

    [Theory]
    [InlineData("route33", 1803, 168, 649, 147)]
    [InlineData("route34", 1805, 32, 648, 146)]
    [InlineData("route35", 1806, 152, 648, 146)]
    [InlineData("tall_left", 1805, 32, 648, 56)]
    [InlineData("tall_right", 2009, 32, 648, 56)]
    [InlineData("sphere_left", 1805, 32, 648, 84)]
    [InlineData("sphere_right", 2009, 32, 648, 84)]
    public void ResearchSeaAttackerContact(string scenario, int px, int fraction, int py, int end)
    {
        using var host = new CommonEnemyIntegrationTests();
        var engine = BaseEngine.Engine;
        typeof(BaseEngine).GetField("playerProfile", Local)!.SetValue(engine, PlayerProfile.X1);
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        Host.GetMethod("PrepareEventSpawning", Local)!.Invoke(host, null);
        Host.GetMethod("Prepare", Local, null, [typeof(Type)], null)!.Invoke(host, [typeof(SeaAttacker)]);
        var player = (Player)Host.GetMethod("Target", Local)!.Invoke(host, null)!;
        player.Origin = new Vector(px + fraction / 256.0, py);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((px, 665), false);
        Assert.Equal(px - 128, engine.Camera.Left.Floor());
        Assert.Equal(537, engine.Camera.Top.Floor());
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        clock.SetValue(engine, 55L);
        SeaAttacker body = engine.Entities.Create<SeaAttacker>(new
        {
            Origin = new Vector(1907, 664), ExtendedRise = true,
            RiseBand = SeaAttackerRiseBand.Low, KillOnOffscreen = true
        });
        body.Spawn();
        Host.GetMethod("FinishSpawn", Local)!.Invoke(host, [body]);
        var control = body.OriginalControl;
        Assert.True(body.Alive && control.Alive);
        var update = typeof(SeaAttacker).GetMethod("UpdateController", Local)!;
        var check = typeof(Entity).GetMethod("CheckTouching", Local)!;
        var rows = new List<int[]>();
        void Sample(int visit, bool eligible)
        {
            bool touching = (bool)check.Invoke(body, [player])!;
            Assert.Equal(body.IntersectsHitboxes(player), touching);
            Assert.True(body.Visible);
            rows.Add([visit, control.Phase, control.Subphase, control.Wait, control.Spherical ? 1 : 0,
                control.Right ? 1 : 0, body.Origin.X.RawValue >> 8, body.Origin.Y.RawValue >> 8,
                control.Horizontal, control.Upward, player.Origin.X.RawValue >> 8, player.Origin.Y.RawValue >> 8,
                eligible ? (touching ? 1 : 0) : -1]);
        }
        bool route = scenario.StartsWith("route");
        for (int t = 55; t <= end; t++)
        {
            if (t != 55)
            {
                clock.SetValue(engine, (long)t);
                update.Invoke(body, null);
            }
            if (route)
                Sample(t, t > 55);
        }
        if (!route)
        {
            bool sphere = scenario.StartsWith("sphere"), right = scenario.EndsWith("right");
            Assert.Equal(sphere, control.Spherical);
            Assert.Equal(right, control.Right);
            int dx = sphere ? 0 : right ? -2 : 2, dy = sphere ? 1 : -3;
            int rx = sphere ? 14 : 13, ry = sphere ? 22 : 33;
            int trial = 0;
            foreach (int sx in new[] { -1, 0, 1 })
            foreach (int sy in new[] { -1, 0, 1 })
            {
                if (sx == 0 && sy == 0)
                    continue;
                foreach (int delta in new[] { -1, 0, 1 })
                {
                    player.Origin = body.Origin + new Vector(dx + sx * (rx + delta) + fraction / 256.0,
                                                             dy + sy * (ry + delta));
                    Sample(++trial, true);
                }
            }
        }
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            $"sea_{scenario}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    return sea.scenarios(asm.load_game("X1"))


def _check(key, rows):
    if key in ROUTES:
        x, fraction, y, terminal = sea.TARGETS[ROUTES[key]]
        visits.require_visits(rows, terminal - 54, len(COLUMNS), 55)
        if any(r[10:12] != [x*256 + fraction, y*256] for r in rows):
            raise ValueError("Route target changed")
    else:
        visits.require_visits(rows, 24, len(COLUMNS))
        sphere = int("sphere" in key)
        right = int(key.endswith("right"))
        if any(r[4:6] != [sphere, right] for r in rows):
            raise ValueError("Wrong edge trial")
    for row in rows:
        if row[1] not in (2, 4) or row[4] not in (0, 1) or row[5] not in (0, 1):
            raise ValueError("Invalid actor state")
        suppressed = key in ROUTES and row[0] == 55
        if row[-1] not in ((-1,) if suppressed else (0, 1)):
            raise ValueError("Invalid contact eligibility")


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Missing or unexpected scenario")
    result = {}
    for key in CASES:
        a, b = samples[key], observations[key]
        _check(key, a)
        _check(key, b)
        if any(native_row[10:12] != managed_row[10:12] for native_row, managed_row in zip(a, b)):
            raise ValueError("Unpaired target coordinates")
        differences = [(r, s) for r, s in zip(a, b) if r != s]
        result[key] = dict(rows=len(a), differences=len(differences),
                           fields={name: sum(r[i] != s[i] for r, s in differences)
                                   for i, name in enumerate(COLUMNS)},
                           nativeHits=[r[0] for r in a if r[-1] == 1],
                           managedHits=[s[0] for s in b if s[-1] == 1],
                           changed=[r[0] for r, _ in differences])
    return result


def documents(samples, observations, hashes=None):
    result = analyze(samples, observations)
    lines = [
        "# X1 Sea Attacker contact at the descriptor change and during swimming", "",
        "The stage 01 route starts at the camera admission of Launch Octopus marker 14 at "
        "$85:8618, with player (1760,656), camera (1632,537) and random seed $1234. The ROM "
        "executes the original movement and actor code. Each row below uses the last Right "
        "visit, followed by neutral input. Marker 14 reserves slots $0E68 and $0EA8 together. "
        "The comparison follows the lower body at $0EA8 through its first entry to $84:9D07.", "",
        "| Right through | Player (X, Y) | Last visit | Body (X, Y) | Integer ΔX | ROM contact | "
        "XSharp contact | Unequal rows |",
        "| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for key, last in ROUTES.items():
        item = result[key]
        r, s = samples[key][-1], observations[key][-1]
        lines.append(f"| {last} | {r[10]/256:.12g}, {r[11]/256:.12g} | {r[0]} | "
                     f"{r[6]/256:.12g}, {r[7]/256:.12g} | {r[6]//256 - r[10]//256} | "
                     f"{r[-1]} | {s[-1]} | {item['differences']} / {item['rows']} |")
    lines.extend([
        "", "On the middle route integer X is 1819 against 1805. The spherical body has radius "
        "8, the player 6. The subtraction at $84:9CAB keeps carry on equality. The vertical "
        "gap also passes. The engine's Entity.IntersectsHitboxes rounds the two origins down "
        "before using Box.IsOverlaping. Its default intervals exclude the opposite endpoint.", "",
        "Both records first store $CB24 into +$20 at $82:A1F7 on visit 55. Previous visibility "
        "is zero, so the comparison starts at 56. At visit 84, $82:A27D stores $CB29 before "
        "$84:9B1F reads the changed descriptor during that same update. On 124 the second "
        "facing test selects left. Movement begins on 125 at four pixels per visit.", "",
        "## Artificial position controls", "",
        "These independent branches start at the same pending slot. The player is placed on "
        "one side before initialization. The chosen actor runs through visit 56 for the tall "
        "body or 84 for the sphere. Only the contact sample varies the target relative to the "
        "body. For each side and corner, use one pixel inside, exact equality, then one outside. "
        "Counts below include all eight directions in each triplet.", "",
        "| Body | Facing | ROM accepted (inside / equal / outside) | XSharp accepted | "
        "Changed contacts |",
        "| --- | --- | ---: | ---: | ---: |",
    ])
    for key in EDGES:
        _, shape, facing = key.split("_")
        item = result[key]

        def totals(field):
            return " / ".join(str(sum((t-1) % 3 == r for t in item[field])) for r in range(3))

        lines.append(f"| {shape} | {facing} | {totals('nativeHits')} | {totals('managedHits')} | "
                     f"{item['fields']['contact']} |")
    lines.extend([
        "", "In pixel units the tall body uses center (+2,−4) facing left and (−2,−4) facing "
        "right with radii (7,19). The sphere uses (0,0) and (8,8). The player descriptor "
        "$86:A552 uses (0,−1) and (6,14). The controls retain player fraction 32/256. "
        "They do not require changing a native descriptor or seeding an enemy pointer.", "",
        "## Measurement limits", "",
        "The original right-edge scanner is run for this column alone. Its earlier camera "
        "history, object set 1 metadata, stock player state and window limits are initial "
        "conditions. The scheduler runs a bounded player movement path, terrain, actor and "
        "camera passes. No later positions are written on these routes. The three targets "
        "have settled by the first actor call. The foreground comes from the approved "
        "stage 01 image. Tests also cover the four other markers and the separate rising effect.", "",
        "The .NET 9 fixture initializes a real SeaAttacker in the integration host. It supplies "
        "the stationary player and measured camera, advances UpdateController and calls "
        "Entity.CheckTouching, checking its result against IntersectsHitboxes. The first "
        "sample carries −1 to exclude contact before the native visibility gate opens. "
        "The comparison covers the predicate. Scene admission, spatial partition filtering, "
        "the complete engine update order, actual damage and invulnerability are outside it.", "",
        "Both CSV files use the header in `native.csv`. The first field identifies the case. "
        "Positions and speeds use 1/256 pixel with rightward VX and upward speed positive. "
        "For an edge test the visit column counts trials in nested X and Y order −1, 0, +1 "
        "with the center omitted. `comparison.json` identifies the measured code, hit visits "
        "and differences by field. Set `XSHARP_TEST_ROM_X1` for a native replay. A fresh "
        "managed run also needs .NET 9.", "",
        "```sh",
        "python -B tools/parity/native_sea_attacker_contact.py",
        "python -B tools/parity/native_sea_attacker_contact.py --compare-managed",
        "python -B -m unittest discover -s tools/parity -p test_native_sea_attacker_contact.py",
        "```", "",
    ])
    docs = visits.pack(["X1"], FILES, CASES, observations, result, "\n".join(lines), hashes)
    docs["native.csv"] = visits.table(["case", *COLUMNS],
                                      ([name, *r] for name in CASES for r in samples[name]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

"""Compare the Rideroid G pilot, fist boundaries and movement decisions in X2 USA."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x2_bank03_rideroid import boarding_race_samples, fist_overlap_samples, wall_jump_samples


DEST = asm.ROOT / "docs/parity/native-rideroid-contact"
ACTORS = "XSharp.Enemies.X2/Enemies/Functional/"
FILES = (ACTORS+"RideroidGMotion.cs", ACTORS+"RideroidG.cs", ACTORS+"RideroidGAnimation.cs",
         "XSharpShared/Engine/Consts.cs", "XSharpShared/Math/Fixed/Geometry/Box.cs",
         "tools/parity/test_x2_bank03_rabbit.py", "tools/parity/test_x2_bank03_rideroid.py",
         "tools/parity/native_rideroid_contact.py")
CASES = ["rider-0", "rider-2"]
FILTER = "FullyQualifiedName~ResearchRiderVisits"
CS_NAME = "RiderResearch.cs"
FIXTURE = r"""
using System.Text.Json;
using XSharp.Engine;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class RiderResearch
{
    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void ResearchRiderVisits(int side)
    {
        var output = new List<int[]>();
        int dx = side * 32, landing = side < 0 ? 94 : 96;
        foreach (bool claimed in new[] {false, true})
        {
            var actor = new RideroidGMotion(false, side > 0);
            for (int t = 1; t <= landing; t++)
                actor.Advance((592,1871), (592+dx,1871), 3, claimed && t == landing,
                    t <= 62 || t == landing, false, false, false, () => throw new Exception());
            output.Add([0, dx, claimed ? 1 : 0, landing, (int)actor.Action, actor.Mounted ? 1 : 0,
                        actor.Delta.X.RawValue >> 8, actor.Delta.Y.RawValue >> 8]);
        }
        Vector pilot = (100,100);
        foreach (int reach in new[] {6,35,37})
        {
            int radius = reach == 37 ? 13 : 9;
            var fist = pilot + new Box(side * reach - radius, -3, radius * 2, 14);
            void Point(int x, int y)
            {
                int offsetX = side * reach + x, offsetY = 5 + y;
                Vector player = (100+offsetX,100+offsetY);
                bool hit = fist.IsOverlaping(player + Consts.HITBOX);
                output.Add([1, side, reach, offsetX, offsetY, hit ? 1 : 0]);
            }
            for (int a = -20; a <= 20; a++) Point(a, 0);
            for (int a = -22; a <= 22; a++) if (a != 0) Point(0, a);
            foreach (int x in new[] {-radius-6,radius+6})
                foreach (int y in new[] {-21,21}) Point(x,y);
        }
        if (side > 0)
        foreach (int seed in new[] {0x013E,0x023B})
            foreach (int y in new[] {76,77})
                foreach (bool wall in new[] {false,true})
                    foreach (bool shot in new[] {false,true})
                    {
                        var actor = new RideroidGMotion(true,false);
                        Vector pos = pilot;
                        int draws = 0;
                        ushort Draw()
                        {
                            int value = (seed, draws++) switch
                            {
                                (0x013E,0) => 0x0341, (0x023B,0) => 0x0641,
                                (0x013E,1) => 0x094A, (0x023B,1) => 0x1253,
                                _ => throw new InvalidOperationException()
                            };
                            return (ushort)value;
                        }
                        for (int t = 1; t <= 3; ++t)
                        {
                            int prior = draws;
                            actor.Advance(pos, (178,y), 48, false, true, false,
                                          t == 2 && wall, t == 2 && shot, Draw);
                            pos += actor.Delta;
                            output.Add([2, seed, y, wall ? 1 : 0, shot ? 1 : 0, t,
                                        (int)actor.Action, actor.Delta.X.RawValue >> 8,
                                        actor.Delta.Y.RawValue >> 8, draws-prior]);
                        }
                    }

        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, $"rider-{side+1}.json"), JsonSerializer.Serialize(output));
    }
}

"""


def native():
    image = asm.load_game("X2")
    return dict(board=boarding_race_samples(image), fist=fist_overlap_samples(image),
                walk=wall_jump_samples(image))


def cases(observations):
    board, fist, walk = {}, {}, {}
    for key, side in zip(CASES, (-1, 1)):
        for row in observations[key]:
            if not row or any(type(x) is not int for x in row):
                raise ValueError("Invalid observation")
            if row[0] == 0 and len(row) == 8:
                _, dx, occupied, visit, action, mounted, x, y = row
                valid = dx == side*32 and occupied in (0, 1) and mounted in (0, 1)
                group, control, result = board, (dx, bool(occupied)), (visit, action, mounted, x, y)
            elif row[0] == 1 and len(row) == 6:
                _, direction, reach, x, y, hit = row
                valid = direction == side and hit in (0, 1)
                group, control, result = fist, (direction, reach, x, y), hit
            elif row[0] == 2 and len(row) == 10:
                _, seed, y, wall, shot, t, action, dx, dy, draws = row
                valid = side == 1 and wall in (0, 1) and shot in (0, 1) and draws >= 0
                group, control = walk, (seed, y, bool(wall), bool(shot), t)
                result = (action, dx, dy, draws)
            else:
                raise ValueError("Unknown sample")
            if not valid or control in group:
                raise ValueError(f"Invalid or repeated input {control}")
            group[control] = result
    return board, fist, walk


def analyze(samples, observations):
    board, fist, walk = cases(observations)
    if set(board) != set(samples["board"]) or set(fist) != set(samples["fist"]):
        raise ValueError("Missing landing or overlap point")
    paths = {(seed, y, wall, shot, t): (action, dx, dy, draws)
             for (seed, y, wall, shot), visits_ in samples["walk"].items()
             for t, action, dx, dy, force, draws, rng in visits_}
    if set(walk) != set(paths) or (len(board), len(fist), len(walk)) != (4, 534, 48):
        raise ValueError("Incomplete motion matrix")
    landings, contacts, steps = [], [], []
    for control, r in sorted(samples["board"].items()):
        dx, taken = control
        ref = (r["tick"], r["action"], int(r["action"] == 4), *r["delta"])
        actual = board[control]
        landings.append([dx, int(taken), *ref, *actual])
    for control, hp in sorted(samples["fist"].items()):
        if hp not in (16, 0x8C):
            raise ValueError("Unexpected player health")
        contacts.append([*control, hp, int(hp == 0x8C), fist[control]])
    for control, expected in sorted(paths.items()):
        steps.append([*map(int, control), *expected, *walk[control]])
    result = dict(landings=len(landings), landingDifferences=[r for r in landings if r[2:7] != r[7:]],
                  contactPoints=len(contacts), nativeHit=sum(r[-2] for r in contacts),
                  managedHit=sum(r[-1] for r in contacts),
                  contactDifferences=[r for r in contacts if r[-2] != r[-1]],
                  motionVisits=len(steps), motionDifferences=[r for r in steps if r[5:9] != r[9:]])
    return result, landings, contacts, steps


def documents(samples, observations, hashes=None):
    r, landings, contacts, steps = analyze(samples, observations)
    shot_first = sum(q[8] != q[12] for q in steps)
    reversed_jump = sum(q[6] != q[10] for q in steps)
    lines = [
        "# Rideroid G boarding and the edge of a punch", "",
        "This check pairs X2 USA CPU visits with `RideroidGMotion` and the standing-player "
        "box test called by `RideroidG`. Coordinates are integer pixels. Motion deltas use "
        "signed units of 1/256 pixel. The CSV files put the native values before the managed values.", "",
        "## Armor claimed on the landing visit", "",
        "At [the boarding branch](../native-code/x2/x2-actor-rideroid-g.md) compare the first "
        "landing at visit 94 for the player 32 pixels to the left and 96 for the player 32 to "
        "the right. With free armor both CPU paths select `$04` and subtract eight pixels. "
        "If X claims it on that visit, the pilot selects `$14` and keeps the last arc step. "
        "The landing poll calls `$00:D919`. Compare requested movement before the following "
        "terrain pass snaps integer Y. This is separate from the player's occupancy bit.", "",
        f"Of four [landing comparisons](landing.csv), {len(r['landingDifferences'])} differ in "
        "visit, action, boarding decision or requested delta.", "",
        "## Fist edges", "",
        "The [fist helper](../native-code/x2/x2-shared-039d5c.md) tests both sides with "
        "centers 6, 35 or 37 pixels from the pilot. Relative to the pilot the player's "
        "origin must be within 21 of Y=5 and within 15, 15 or 19 of the horizontal center, "
        "including equality. The player begins with 16 HP and a hit leaves `$8C`. The C# "
        "fixture builds the same rectangles as the actor and asks `Box.IsOverlaping` with "
        "`Consts.HITBOX`. It measures contact eligibility before damage processing.", "",
        f"Across [534 locations](contact.csv) there are {r['nativeHit']} native contacts and "
        f"{r['managedHit']} positive box tests. {len(r['contactDifferences'])} outcomes differ. "
        "Compare the two endpoints of each axis and the four corner contacts per facing and reach.", "",
        "## Three motion visits", "",
        "From (100,100) position X at (178,76) or (178,77). For each of two initial RNG words "
        "`$013E` and `$023B`, supply the wall bit and a new shot independently on visit two. "
        "A height difference of 24 forces the jump. At 23 a simultaneous shot and wall permit "
        "the extra random draw on the CPU while the wall alone forces forward motion. "
        "The measured C# Walk path sets forcedJump from height or wall without consulting shot. "
        "Compare action, "
        "both movement components and random call count, including the visits before the jump.", "",
        f"The [48 motion records](motion.csv) contain {len(r['motionDifferences'])} differences. "
        f"Random call counts differ on {shot_first} visits, horizontal movement on {reversed_jump}. "
        "Check the two visit-three rows with wall and shot, Y=77. The CPU draws again. "
        "Seed 318 yields an even second word and a step of −376. Seed 571 gives an odd "
        "word and +376. A matching position can hide a different RNG state.", "",
        "The test supplies the returned random words and terrain bits. Live collision scheduling, "
        "nonstanding boxes, image assembly and rendering remain outside this comparison.", "",
        "## Reproduction", "",
        "With the pinned X2 USA image configured, run `python -B tools/parity/native_rideroid_contact.py`. "
        "Add `--compare-managed` to run a fresh .NET fixture. Add `--write` to that command "
        "to replace the recorded comparison after review.",
    ]
    out = visits.pack(("X2",), FILES, CASES, observations, r, "\n".join(lines), hashes)
    out["landing.csv"] = visits.table(
        "playerDX claimed tick action mounted dx dy csTick csAction csMounted csDX csDY".split(), landings)
    out["contact.csv"] = visits.table("side reach playerDX playerDY rawHP hit csOverlap".split(), contacts)
    out["motion.csv"] = visits.table(
        "seed playerY wall shot t action dx dy draws csAction csDX csDY csDraws".split(), steps)
    return out


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

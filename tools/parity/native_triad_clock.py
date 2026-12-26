"""Compare X3 charged Triad Thunder from launch through the first floor and field retirement."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x3_dispatch_boundaries import triad_clock


DEST = asm.ROOT / "docs/parity/native-triad-clock"
FILES = (
    "XSharp/Engine/NativeTriadThunder.cs", "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/PlayerTriadThunder.cs", "XSharp/Engine/Entities/Weapons/X3TriadThunderWeapon.cs",
    "XSharp/Engine/Players/X3TriadCharged.cs", "XSharp/Engine/PlayerWeapons.cs",
    "XSharpShared/Engine/Players/NativeWeaponEnergyCost.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Tests/X3SpecialWeaponSlotTests.cs", "XSharp.Tests/TriadThunderPlayerTests.cs",
    "tools/parity/test_x3_dispatch_boundaries.py", "tools/parity/test_x3_bank01_pickups.py",
    "tools/parity/native_triad_clock.py")
CASES = ("ground", "air", "edge5", "edge6")
FILTER = "FullyQualifiedName~ResearchTriadClock"
MANAGED = "tick x y vy landed waiting pose marker casting damage removed shake energy left right".split()
CS_NAME = "TriadClockResearch.cs"
FIXTURE = r"""
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("ground", 0, 144, false)]
    [InlineData("air", 97, 144, true)]
    [InlineData("edge5", 5, 144, false)]
    [InlineData("edge6", 6, 144, false)]
    public void ResearchTriadClock(string scenario, int gap, int cameraY, bool helmet)
    {
        PrepareSpecialSlots(3);
        RegisterTriadForSlotTests();
        engine.Camera.LeftTop = (0, cameraY);
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3);
        Set("player", engine.Entities.GetReferenceTo<XSharp.Engine.Entities.Player>(player));
        player.PushKeys(Keys.NONE);
        player.PushKeys(Keys.NONE);
        player.Tick(Keys.NONE, true);
        Assert.True(player.Landed);
        if (helmet)
            engine.EquipArmor(ArmorParts.Helmet, new ArmorPartEquipment(OriginalGame.X3));
        if (gap != 0)
        {
            player.Tick(Keys.JUMP);
            player.Origin = (72, 303.75 - gap);
            Assert.False(player.Landed);
        }
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var parts = engine.Entities.OfType<X3TriadThunderWeapon>().OrderBy(w => w.PartIndex).ToArray();
        Assert.Equal(3, parts.Length);
        foreach (var part in parts)
        {
            part.CreateResources();
            part.NotifySpawn();
            part.PostSpawn();
        }

        static int Sub(FixedSingle value) => value.RawValue >> 8;
        static int Bit(bool value) => value ? 1 : 0;
        var field = parts[0];
        var output = new List<int[]>();
        for (int tick = 0; tick <= 256; tick++)
        {
            if (tick > 0)
            {
                player.Tick(Keys.NONE);
                if (!field.MarkedToRemove)
                    AdvanceSpecialSlot(field);
                foreach (var side in parts.Skip(1))
                {
                    if (side.MarkedToRemove) continue;
                    side.PreThink();
                    side.DoFrame();
                    side.PostThink();
                }
            }
            var flags = field.CastPose;
            output.Add([tick, Sub(player.Origin.X), Sub(player.Origin.Y), Sub(player.Velocity.Y),
                        Bit(player.Landed), Bit(field.WaitingForFloor),
                        flags.HasValue ? flags.Value.Image : -1, flags.HasValue ? flags.Value.Flags : -1,
                        Bit(field.Casting), Bit(field.Damage > 0), Bit(field.MarkedToRemove),
                        Bit(field.CameraShakeActive), engine.GetWeaponEnergy(BaseEngine.TriadThunderWeaponId),
                        Bit(parts[1].Visible), Bit(parts[2].Visible)]);
            if (field.MarkedToRemove) break;
        }
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, scenario + ".json"), JsonSerializer.Serialize(output));
    }
}
"""

# Each launch starts after preparing idle or a falling action once. The gap is
# measured against the final contact row before applying either motion probe.
TRIALS = {"ground": (0, 0, 0), "air": (97, 1, 28), "edge5": (5, 0, 0), "edge6": (6, 0, 2)}
NATIVE = "tick x y vy published floor action assembly pose marker count field damage shake actor energy left right".split()


def native():
    image = asm.load_game("X3")
    data = {}
    for name, (gap, equipment, delay) in TRIALS.items():
        rows = []
        for row in triad_clock(image, air=bool(gap), air_y=1439 - gap, equipment=equipment, final=212 + delay):
            row["x"] *= 256
            row["y"] = 256 * row["y"] + row.pop("fraction")
            row["left"], row["right"] = row.pop("arcs")
            row["damage"], row["shake"] = int(row["damage"]), int(row["shake"])
            rows.append([row[key] for key in NATIVE])
        data[name] = rows
    return data

MILESTONES = ("contact", "firstPose", "marker20", "active", "marker40", "left", "right", "terminal", "exit", "removed")


def _first(rows, test, label):
    for row in rows:
        if test(row):
            return row["tick"]
    raise ValueError(f"No {label} in recorded visits")


def _milestones(rows, cpu):
    def first(name, condition):
        return _first(rows, condition, name)

    contact = first("published floor", lambda r: (r["published"] & 4) if cpu else r["landed"])
    pose = first("ground pose", lambda r: r["action"] == 0x0472 if cpu else r["casting"] and not r["waiting"])
    side = {name: first(name, lambda r: r[name] == (0x0202 if cpu else 1)) for name in ("left", "right")}
    result = dict(contact=contact, firstPose=pose,
                  marker20=first("marker 20", lambda r: r["marker"] == 32),
                  active=first("contact enabled", lambda r: r["damage"]),
                  marker40=first("marker 40", lambda r: r["marker"] == 64), **side,
                  terminal=first("terminal marker", lambda r: r["marker"] == 128),
                  exit=first("cast exit", lambda r: r["action"] == 0 if cpu else not r["casting"]),
                  removed=first("retirement", lambda r: not r["actor"] if cpu else r["removed"]))
    if result["removed"] != len(rows) - 1:
        raise ValueError("Expected the last visit to retire the field")
    if any(r["energy"] != rows[0]["energy"] for r in rows):
        raise ValueError("Unexpected second energy debit")
    if any(r["x"] != rows[0]["x"] for r in rows):
        raise ValueError("Horizontal drift invalidates the floor control")
    enabled = [r["tick"] for r in rows if r["damage"]]
    return dict(**result, enabled=len(enabled), energy=rows[0]["energy"],
                firstY=rows[0]["y"], contactY=rows[contact]["y"],
                relative={key: result[key] - contact for key in MILESTONES[1:]})


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Expected ground, air and two adjacent boundary controls")
    report = {}
    for name in CASES:
        gap, helmet, delay = TRIALS[name]
        raw = visits.require_visits(samples[name], 213 + delay, len(NATIVE), first=0)
        clean = visits.require_visits(observations[name], len(observations[name]), len(MANAGED), first=0)
        cpu = [dict(zip(NATIVE, row)) for row in raw]
        managed = [dict(zip(MANAGED, row)) for row in clean]
        if not managed or managed[0]["casting"] != 1 or cpu[0]["action"] != 0x72:
            raise ValueError("Missing charged shot launch")
        if cpu[0]["energy"] != 7168 - (512 if helmet else 768):
            raise ValueError("Unexpected CPU debit")
        if any(r[k] not in (0, 1) for r in managed for k in
               ("landed", "waiting", "casting", "damage", "removed", "shake", "left", "right")):
            raise ValueError("Expected binary managed flags")
        a, b = _milestones(cpu, True), _milestones(managed, False)
        # Exclude the immediate contact visit itself. The CPU has consumed
        # the deferred action by contact+1, so script cells can be compared.
        limit = min(a["exit"] - a["contact"], b["exit"] - b["contact"])
        differences = {}
        for key in ("pose", "marker", "damage"):
            differences[key] = [k for k in range(1, limit)
                                if cpu[a["contact"] + k][key] != managed[b["contact"] + k][key]]
        delta_y = [right["y"] + 1136 * 256 - left["y"] for left, right in zip(cpu, managed)]
        movement = dict(firstUnequalY=next((i for i, y in enumerate(delta_y) if y), None),
                        launchDeltaY=delta_y[0], maxAbsDeltaY=max(map(abs, delta_y)),
                        atCpuContact=delta_y[a["contact"]])
        report[name] = dict(gap=gap, helmet=helmet, cpu=a, managed=b, movement=movement,
                            managedMinusCpu={key: b[key] - a[key] for key in MILESTONES},
                            differentAfterContact=differences)
    return report

def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    event_table, movement_table = [], []
    for key, data in report.items():
        a, b = data["cpu"], data["managed"]
        def pair(k):
            return f"{a[k]} / {b[k]}"
        event_table.append(" | ".join([f"| {key}", pair("contact"), pair("firstPose"), pair("marker20"),
                                       pair("active"), pair("marker40"), pair("terminal"), pair("exit"),
                                       pair("removed") + " |"]))
        move = data["movement"]
        first = move["firstUnequalY"]
        movement_table.append(f"| {key} | {data['gap']} | {first if first is not None else 'none'} | "
                              f"{move['launchDeltaY']} | {move['atCpuContact']} | {move['maxAbsDeltaY']} |")
    pairs = sum(min(d[side]["exit"] - d[side]["contact"] for side in ("cpu", "managed")) - 1 for d in report.values())
    bad = sum(sum(len(rows) for rows in d["differentAfterContact"].values()) for d in report.values())
    md = f"""# Charged Triad Thunder in X3

Measure the cast from the visit that launches the field, then align both
clocks on their first floor observation. The four controls give
{sum(map(len, samples.values()))} [CPU visits](native.csv) and
{sum(map(len, observations.values()))} [managed visits](managed.csv).
Each timeline cell lists CPU / C# and starts at zero.

| Trial | Floor | First ground pose | Flag $20 | Field enabled | Flag $40 | Flag $80 | Action exits | Field retires |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
{chr(10).join(event_table)}

## Contact and action order

The CPU runs the player before the weapon scan and publishes terrain
contact afterwards. At the first contact, $09D8+$2B already has bit 2.
The falling action sees the floor snapshot at +$5E on the following
visit. That visit selects $22 and consumes its first animation tick.
The field and its two arcs can see each newly written marker later on
the same visit. $04:A305 acts on the prior negative marker. Action exit
leaves the field in routine $0A until the next scan.

On the managed side, the field reads Landed after player physics.
Its first ground pose has clock zero. Compare the next visit to the CPU
visit that has just consumed the first animation tick. From contact + 1
up to the earlier exit, {pairs} aligned visits give {bad} unequal values
across pose, marker and contact enable. See the [per-case report](comparison.json)
for the clock changes relative to contact. Each arc's first visible
visit is compared to the first CPU arc step $02 after initialization.
No target takes damage in this test.

## Vertical movement

Both positions use 256 units per pixel. Add 1136 pixels to the managed Y
to align the standing rows at 1439 and 303. Differences below are C#
minus CPU at the same visit. Gap is the integer starting row difference
before the CPU floor check. For an airborne launch the trial sets the
managed Y to 303.75 minus the gap. A CPU probe may snap to the floor at
launch. Initial velocities intentionally reflect each launch path.

| Trial | Gap, px | First different Y | Launch ΔY | ΔY at CPU contact | Maximum absolute ΔY |
| --- | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(movement_table)}

The CPU installs zero speed on its first action-$72 visit after launch.
It then accelerates by 64 per visit up to 1472. Managed BeginTriadCast
cancels ascent at launch. Compare the raw motion rows even when both
clocks reach the floor on the same visit. Their velocity signs differ.
The CPU uses negative downward speed and can keep a stored speed after
the floor correction without integrating that speed again.

The adjacent 5- and 6-pixel controls bracket a terrain threshold.
On this stage-01 column, the separate CPU test varies the gap from 0
through 7 pixels with velocity $FF80 and descriptor $B404. The player
pass sets $1F2E=$80. At $04:C185 this selects a reach of six, resolving
gaps 0..5. With $1F2E clear, gaps 0..3 resolve. A nonzero +$2F disables
the extra reach. This control isolates a CPU condition. Different
managed launch order, floor geometry and contact rules also influence
the two-host comparison.

## Setup and limits

The CPU fixture in [test_x3_dispatch_boundaries.py](../../../tools/parity/test_x3_dispatch_boundaries.py)
uses the pinned USA image, stage 01 foreground, X=2495 and a fixed
camera at (2304,1280). The fall or idle action is initialized once
before the charged request. Each ordinary scan covers $00:D98B through
$00:DA07. It does not replay a whole stage or a button sequence.
The [assembly review](../native-code/x3/x3-shared-04a6bf.md) describes the
player dispatch and both equipment paths.

The first .NET 9 measurement linked the fixture and game test sources
into a temporary XSharp.Tests assembly against the project DLLs from
the device-free build. It ran only the four selected xUnit cases.
The fixture uses the production X3 player profile, a flat floor
in LadderGapPhysicsTests, three free slots and the same weapon registration
as X3SpecialWeaponSlotTests. X starts at 72. Airborne trials initiate a
jump and reposition before firing. Only the 97-pixel trial equips the
X3 helmet. The field updates after Player.Tick, then the two sides in
part order. This is an isolated controller comparison. It does not
establish complete scene scheduling, arc collisions or rendering parity.

The native CSV has a header. The managed CSV columns are
`case {' '.join(MANAGED)}`. CPU left and right are routine/substate
words. Managed left and right are visibility flags. CPU shake counts
requests and managed shake reports ongoing activity. Neither column
equivalence nor a visual comparison is implied.

Run `python -B tools/parity/native_triad_clock.py` to replay CPU evidence
against the recorded managed observations. Add `--compare-managed` to
measure the same fixture in a temporary test project. Use `--write`
with that option to update the record. The [regression tests](../../../tools/parity/test_native_triad_clock.py)
also check timing, measurements and the separate terrain controls.
"""
    docs = visits.pack(("X3",), FILES, CASES, observations, report, md, hashes)
    docs["native.csv"] = visits.table(["case", *NATIVE], (
        [key, *row] for key in CASES for row in samples[key]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

"""Compare Spark Mandrill leap and freeze under controlled Shotgun Ice contacts."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x1_mandrill_ice as ice
import test_x1_mandrill_climb as room


DEST = asm.ROOT / "docs/parity/native-mandrill-ice"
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
    "tools/parity/test_x1_bee_capacity.py", "tools/parity/test_x1_mandrill_ice.py",
    "tools/parity/test_x1_mandrill_climb.py", "tools/parity/test_x1_bank83_weapons.py",
    "tools/parity/native_mandrill_ice.py",
)
CS_NAME = "MandrillIceResearch.cs"
FILTER = "FullyQualifiedName~ResearchMandrillIce"
CASES = tuple(f"ice_{name}_live" for name in ice.WINDOWS) + ("ice_ground_fields", "ice_air_fields")
COLUMNS = ice.COLUMNS

FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using XSharp.Bosses.X1;
using XSharp.Engine.Collision;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X1;
using Phase = XSharp.Bosses.X1.SparkMandrillState;
using Xunit;

namespace XSharp.Tests;

public sealed class MandrillIceResearch
{
    const BindingFlags Local = BindingFlags.Instance | BindingFlags.NonPublic;

    sealed class Host(SparkMandrillControl control, bool fields) : IMandrillFrame
    {
        readonly NativeSpriteAnimation animation = new();
        readonly List<(int X, int Y)> probes = new();
        SparkMandrillContact result;
        int oldX, oldY, drawn, receiver, column;

        public byte Draw() => 3;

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
            if (step.UsedRandom) drawn = (int)control.Action * 2;
            receiver = control.ReceiverRow;
            // This fixture supplies a contact at the native visit. No collision
            // predicate or weapon lifetime is executed by the managed side.
            if (column < 0 || receiver == 5) return input;
            return input with { AcceptedDamage = MandrillContact.Damage[column], WeaponColumn = (byte)column };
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
            Assert.True(control.State is Phase.LeapFlight or Phase.FreezeFall);
            var box = MandrillContact.Collider(control.State, animation.Flags);
            if (fields) box = new(0, 0, 18, 29, 8);
            return result = MandrillContact.Resolve(control.X, control.Y, oldX, oldY,
                control.VelocityY, control.Airborne, control.FacingRight, box, Sample, out _);
        }

        public int[] Visit(int t, int contactColumn)
        {
            oldX = control.X;
            oldY = control.Y;
            column = contactColumn;
            drawn = receiver = -1;
            probes.Clear();
            result = default;
            var step = control.Advance(new(7576) { BeforeAdvance = animation.Flags,
                Frame = this, FreeEffectSlots = 16 });
            Assert.Equal(step.UsedRandom, drawn >= 0);
            int sub = control.State switch
            {
                Phase.LeapStart or Phase.FreezeStart => 0,
                Phase.LeapWindup or Phase.FreezeFall => 2,
                Phase.LeapFlight or Phase.Frozen => 4,
                Phase.Land or Phase.Thaw => 6, Phase.Recovery or Phase.ThawRecovery => 8,
                _ => throw new InvalidOperationException("Unexpected Mandrill action")
            };
            Assert.InRange(probes.Count, 0, 6);
            var coords = new int[12];
            for (int i = 0; i < probes.Count; i++)
                (coords[2*i], coords[2*i+1]) = probes[i];
            return [t, control.X, control.Y, control.VelocityX, control.VelocityY,
                control.Airborne ? 1 : 0, (int)control.Action * 2, sub, control.Timer, control.HitTimer,
                control.Health, receiver, animation.Flags, drawn, step.VerticalShake, step.IceFragmentCount,
                result.Floor ? 1 : 0, probes.Count, .. coords];
        }
    }

    [Theory]
    [InlineData("ground", 430, 654)]
    [InlineData("air", 430, 564)]
    [InlineData("charged", 430, 654)]
    [InlineData("empty", 550, 550)]
    [InlineData("buster", 550, 550)]
    [InlineData("again609", 609, 609)]
    [InlineData("again610", 610, 610)]
    [InlineData("again653", 653, 653)]
    [InlineData("again654", 654, 654)]
    public void ResearchMandrillIce(string name, int first, int last)
    {
        foreach (bool fields in new[] { false, true })
        {
            if (fields && name is not ("ground" or "air")) continue;
            var control = new SparkMandrillControl(SparkMandrillEncounter.PowerPlant, 7632 << 8, (930 << 8) + 128);
            var type = typeof(SparkMandrillControl);
            type.GetProperty("VelocityY")!.SetValue(control, (short)-1728);
            type.GetProperty("Health")!.SetValue(control, 32);
            type.GetMethod("Begin", Local)!.Invoke(control, [SparkMandrillAction.Leap]);
            var host = new Host(control, fields);
            var rows = new List<int[]>();
            for (int t = 430; t <= last; t++)
            {
                int column = -1;
                if (name == "air")
                    column = t == 460 ? 14 : -1;
                else if (t == 550)
                    column = name switch { "empty" => -1, "buster" => 0, "charged" => 23, _ => 14 };
                else if (name.StartsWith("again", StringComparison.Ordinal) && t == last)
                    column = 14;
                var row = host.Visit(t, column);
                if (t >= first) rows.Add(row);
            }
            string key = "ice_" + name + (fields ? "_fields" : "_live");
            File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
                key + ".json"), JsonSerializer.Serialize(rows));
        }
    }
}
"""


def native():
    image = asm.load_game("X1")
    room.check_cells(image)
    ground, _, forks = ice.leap_and_freeze(image, "ground")
    traces = {"ground": ground}
    for name in ("air", "charged"):
        traces[name] = ice.leap_and_freeze(image, name)[0]
    for name, (row, _) in ice.second_checks(forks).items():
        traces[name] = [row]
    return {case: traces[case.split("_")[1]] for case in CASES}


def _check(rows, name):
    start, end = ice.WINDOWS[name]
    visits.require_visits(rows, end-start+1, len(COLUMNS), start)
    for r in rows:
        if (r[5] not in (0, 1) or r[6] not in (6, 10) or r[7] not in (0, 2, 4, 6, 8) or
                not 0 <= r[8] <= 60 or not 0 <= r[9] < 60 or not 0 < r[10] <= 32 or
                r[11] not in (5, 10) or not 0 <= r[12] < 256 or r[13] not in (-1, 6) or
                r[14] not in (0, 30) or not 0 <= r[15] <= 16 or r[16] not in (0, 1)):
            raise ValueError("Unexpected ice state")
        if not 0 <= r[17] <= 6 or any(r[18+2*r[17]:]) or (not r[17] and r[16]):
            raise ValueError("Invalid terrain samples")
        for point in range(r[17]):
            room.material(*r[18+2*point:20+2*point])
    if start == end:
        return
    if rows[0][1:8] != [7632*256, 930*256+128, -224, 1805, 0, 6, 2]:
        raise ValueError("Unexpected leap setup")
    if len([r for r in rows if r[14]]) != 1 or len([r for r in rows if r[15]]) != 1:
        raise ValueError("Missing or repeated landing or burst")


def _summary(rows):
    def first(predicate):
        return next((r[0] for r in rows if predicate(r)), None)
    return dict(choice=[r[0] for r in rows if r[13] >= 0],
                startFreeze=first(lambda r: r[6:8] == [10, 0]),
                startThaw=first(lambda r: r[6:8] == [10, 6]),
                landing=first(lambda r: r[16]), burst=first(lambda r: r[15]),
                last={key: value for key, value in zip(COLUMNS, rows[-1]) if key in
                      ("visit", "action", "substate", "timer", "hitTimer", "health", "receiver", "draw")})


def _inputs(name):
    # These are the controls and branch boundaries of the experiment.
    controls = dict(seedBefore429=3, playerX=7576, playerY=840 if name == "air" else 930,
                    launch=459 if name == "air" else 550, request=4 if name == "charged" else 0,
                    weapon=0 if name == "buster" else 16, energy=0xC0FF if name == "empty" else 0xDC00,
                    repeat=ice.WINDOWS[name][0] if name.startswith("again") else None)
    column = {"empty": None, "buster": 0, "charged": 23}.get(name, 14)
    contacts = {} if column is None else {"460" if name == "air" else "550": column}
    if controls["repeat"]:
        contacts[str(controls["repeat"])] = 14
    return dict(native=controls, managedContactColumns=contacts,
                managedDraw=3, managedFreeEffects=16, firstRecorded=ice.WINDOWS[name][0])


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Missing or unexpected ice scenario")
    result = {}
    for case in CASES:
        _, name, mode = case.split("_")
        a, b = samples[case], observations[case]
        _check(a, name)
        _check(b, name)
        if mode == "fields":
            if a != samples[f"ice_{name}_live"]:
                raise ValueError("Different native histories across controls")
            if b[:21] != observations[f"ice_{name}_live"][:21]:
                raise ValueError("Diagnostic altered the windup")
        pairs = list(zip(a, b))
        result[case] = dict(rows=len(a), controls=_inputs(name), native=_summary(a), managed=_summary(b),
                            differentVisits=sum(r != s for r, s in pairs),
                            firstDifference=next((r[0] for r, s in pairs if r != s), None),
                            firstStateDifference=next((r[0] for r, s in pairs if r[:18] != s[:18]), None),
                            fields={key: sum(r[i] != s[i] for r, s in pairs) for i, key in enumerate(COLUMNS)})
    return result


def documents(samples, observations, hashes=None):
    result = analyze(samples, observations)
    lines = [
        "# X1 Spark Mandrill leap and Shotgun Ice", "",
        "On visit 550 the boss selects another leap. An ordinary or charged Shotgun Ice "
        "request in the same visit replaces that choice with freeze. A second ordinary "
        "shot can deal damage while the boss is still frozen. The first chance to "
        "freeze him again in this sequence is visit 654.", "",
        "## Independent contacts", "",
        "Each repeat starts from the original single-hit timeline. The table compares "
        "the last visit of each branch. HP excludes the high status bit. The receiver "
        "column is the row selected before decrementing the hit timer. The action pair "
        "is the final numeric action and substate in decimal.", "",
        "| Case | Visit | Receiver | Native HP | Managed HP | Native action | Managed action | Different visits |",
        "|---|---:|---:|---:|---:|---|---|---:|",
    ]
    for case, data in result.items():
        a, b = (data[side]["last"] for side in ("native", "managed"))
        lines.append(f"| {case} | {a['visit']} | {a['receiver']} | {a['health']} | {b['health']} | "
                     f"{a['action']}/{a['substate']} | {b['action']}/{b['substate']} | "
                     f"{data['differentVisits']} / {data['rows']} |")
    lines.extend([
        "", "## Native sequence", "",
        "The stage 06 room and entrance run through visit 428. With seed word 3 "
        "before 429 the boss chooses the [leap](../native-code/x1/x1-shared-88a17d.md). "
        "Starting at X=7632 with fixed player X=7576, horizontal speed is −224 "
        "subpixels. The marker sets airborne on 450. The first step occurs on 451. "
        "The floor at (7583,963) ends flight on 506. The landing pose sets a "
        "32-visit recovery on 518.", "",
        "For ground, charged, empty and buster, the controlled player position is "
        "(7576,930). The real request helper at $81:93A8 receives A=0 and a supplied "
        "weapon, charge request and pose. Starting from $DC00, weapon $10 with "
        "request zero leaves $DB00 and creates ID $0E. Request four leaves $DA80 "
        "and creates $17. The two shots start at (7592,927). With only $C0FF the "
        "ordinary request has no whole energy point. No weapon activates. A buster "
        "in the same position deals one without canceling the choice.", "",
        "The normal weapon loop $80:D3F3 and trail loop $80:D450 run before "
        "the regular actor. The draw at $88:A37D writes $06. The collision call "
        "at $88:9DA5 then detects the new shot, dealing three or four HP. "
        "$88:9E0D writes $0A and clears the substate. The hit timer ends the visit "
        "at 59. [Freeze](../native-code/x1/x1-shared-88a275.md) loads its separate "
        "60-visit hold on 551. Thaw begins at 612 and releases 16 fragments on 624.", "",
        "| Second request | Hit result in the original routine |",
        "|---:|---|",
        "| 609 | Old hit timer 1 selects row 5. HP stays at 29. The timer reaches zero. |",
        "| 610 | Row 10 deals three. The active freeze keeps substate 4 and timer 1. |",
        "| 653 | Three damage. Thaw recovery still owns action $0A, substate 8. |",
        "| 654 | Three damage. The draw has replaced $0A with $06, so freeze starts over. |", "",
        "For air, the player remains at the entry fixture's (7576,840). A primary "
        "on 459 moves from (7592,837) to (7600,837) for the hit on 460. Velocity "
        "clears on 461. Landing on 482 leaves 39 hold visits. Thaw and the burst "
        "occur at 522 and 534. A separate synthetic timer of zero before 462 "
        "confirms that even an expired hold cannot skip the floor check.", "",
        "## Managed comparison", "",
        "The .NET 9 fixture uses SparkMandrillControl.Advance, IMandrillFrame, "
        "MandrillAtlas, MandrillContact.Damage and MandrillContact.Resolve. It "
        "supplies the initial action, material function checked against the stage, "
        "the draw sample 3, 16 free effect slots, and the column at each measured "
        "contact. The host suppresses damage on receiver row 5. The managed "
        "player, weapon geometry, damage admission callback and effect allocator "
        "are outside the comparison. Timer and state agreement applies after these inputs.", "",
        "On the 3f93d11e build, every recorded state and ordered contact count agrees. "
        "The live controller's second and third side Y samples still differ. "
        "The temporary descriptor at $88:A1BD is $CFB8. Using fields +5..9 gives "
        "the same center and extents as the managed collider, but an inset of eight "
        "at $86:CFC1. At the first step the side X is 7613. The original Y sequence "
        "is 923, 902, 944. The managed sequence is 923, 894, 952. The same two Y "
        "samples differ on 49 visits in each full leap and nine in the interrupted "
        "flight. The fields control changes only that inset and matches every sample. "
        "The stationary frozen fall never reads the inset.", "",
        "## Replay limits", "",
        "The native fixture holds camera and player position, gates damage to the "
        "player and supplies the request at its helper. It runs the first boss slot "
        "and the subsequent small-effect loop after launch. Rendering requests use "
        "fresh queues. It does not run player travel, charge accumulation or the full "
        "scene scheduler. These visits have no claimed conversion to video frames.", "",
        "The two CSV files share the header of native.csv. Positions and speeds use "
        "256 subpixels per pixel, with Y positive down and upward velocity positive up. "
        "Draw holds the action written before weapon contact, or −1 if absent. Each "
        "probe pair is an integer point. The samples column counts valid pairs. "
        "Single-row controls replay from 430 and retain only the selected endpoint. "
        "comparison.json includes the input schedule, field differences and source hashes.", "",
        "Set XSHARP_TEST_ROM_X1 to the approved private image. The managed replay also needs .NET 9.", "",
        "~~~sh",
        "python -B tools/parity/native_mandrill_ice.py",
        "python -B tools/parity/native_mandrill_ice.py --compare-managed",
        "python -B -m unittest discover -s tools/parity -p 'test*mandrill*ice.py'",
        "~~~", "",
    ])
    docs = visits.pack(["X1"], FILES, CASES, observations, result, "\n".join(lines), hashes)
    docs["native.csv"] = visits.table(["case", *COLUMNS],
                                      ([name, *r] for name in CASES for r in samples[name]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

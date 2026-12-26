"""X1 rescue weapon admission and two X2 effect and removal schedules."""
import sys

import annotated_routines as asm
import native_visit_reports as visits


DEST = asm.ROOT / "docs/parity/native-event-gates"
FILES = ("XSharp.Enemies.X1/Enemies/Functional/IntroRescue.cs",
         "XSharp.Enemies.X1/Enemies/Functional/IntroRescueMotion.cs",
         "XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs",
         "XSharp.Enemies.X2/Enemies/Functional/PararoidS38Arena.cs",
         "XSharp.Enemies.X2/X2ActorDispatcher.cs", "XSharp/Engine/RNG.cs",
         "XSharp.Bosses.X2/Controllers/OverdriveRocketControl.cs", "XSharp.Bosses.X2/OverdriveRocket.cs",
         "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/NativeEventActivationTests.cs",
         "XSharp.Tests/RoadAttackerSpawnTests.cs", "docs/parity/x1-intro/rescue.csv",
         "tools/parity/test_x1_bank83_riders.py", "tools/parity/test_x2_bank01_actors.py",
         "tools/parity/test_x2_bank01_rocket.py", "tools/parity/native_event_gates.py")
BUSY = (0, 7, 8)
WHITE = (1, 0, 254)
DEFEAT = (0, 13)
CASES = ([f"rescue-{n}" for n in BUSY] + [f"white-{t}" for t in WHITE] +
         [f"defeat-{t}" for t in DEFEAT])
CS_NAME = "EventResearch.cs"
FILTER = ("FullyQualifiedName~ResearchWhiteVisits|FullyQualifiedName~ResearchDefeatVisits|"
          "FullyQualifiedName~ResearchRescueVisits")
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Rocket = XSharp.Bosses.X2.OverdriveRocketControl;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void WriteResearchVisits(string name, List<int[]> rows)
    {
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, name + ".json"), JsonSerializer.Serialize(rows));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(0)]
    [InlineData(254)]
    public void ResearchWhiteVisits(int first)
    {
        var rider = new Rocket.Input(7784, 4972, 7680, 1, OnLaunchPad: true);
        var rocket = new Rocket();
        rocket.Initialize((7424, 5040));
        rocket.Advance(rider);
        for (int i = 0; i < 33; i++) rocket.Advance(rider);
        Assert.Equal(Rocket.State.WaitingForBoarding, rocket.Mode);
        rocket.Advance(rider);
        for (int i = 0; i < 120; i++) rocket.Advance(rider);
        Assert.Equal(Rocket.State.Accelerating, rocket.Mode);
        for (int i = 0; i < 511; i++) rocket.Advance(rider);
        Assert.Equal(Rocket.State.Whitening, rocket.Mode);
        var rng = engine.RNG;
        rng.UpdateSeed(0x1234);
        var rows = new List<int[]>();
        int visits = 0;
        rng.Advanced += (_, _) => visits++;
        for (int i = 0; i < 64; ++i)
        {
            int tick = (first + i) & 255;
            var output = rocket.Advance(new Rocket.Input(7822, 4972, 7679, tick));
            int before = rng.Value;
            visits = 0;
            int command = 0;
            if (output.ExplosionSound)
                command = (rng.NextValue() & 1) == 0 ? 0x23 : 0x26;
            if (output.Explosion)
            {
                rng.NextValue();
                rng.NextValue();
            }
            rows.Add([i+1, tick, before, rng.Value, visits, output.Explosion ? 1 : 0,
                      command, rocket.WhiteLevel, output.Transfer ? 1 : 0,
                      output.PlayerDestination.X.Floor(), output.PlayerDestination.Y.Floor(),
                      output.CameraDestination.X.Floor(), output.CameraDestination.Y.Floor()]);
        }
        WriteResearchVisits($"white-{first}", rows);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void ResearchDefeatVisits(int first)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        Prepare(typeof(PararoidS38));
        PrepareEnemyExplosion();
        // The expanded defeat path can create a life drop at the final visit.
        // Supply the in-memory test sheet so no device or sound bank is opened.
        PrepareDropSheet(typeof(XSharp.Engine.Entities.Items.LifeUp));
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        actions[typeof(PararoidS38Arena).AssemblyQualifiedName!] = new(typeof(PararoidS38Arena)) { Called = true };
        var body = engine.Entities.Create<PararoidS38>().Target;
        body.Alive = true;
        body.Origin = (4000,1888);
        var arena = engine.Entities.Create<PararoidS38Arena>().Target;
        arena.Initialize(body);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        var small = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; ++i)
            Assert.True(small.TryAllocate(1000 + i, out _));
        var wram = new byte[0x2000];
        wram[0x9CC] = (byte)((first - 1) & 255);
        dispatcher.ImportInitialEnemyPool(wram);
        engine.RNG.UpdateSeed(0x1234);
        var rows = new List<int[]>();
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        arena.BeginDefeat();
        arena.AdvanceDefeat(body);
        Assert.True(arena.Defeating);
        Assert.Equal(0, draws);
        var frame = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        var field = typeof(PararoidS38Arena).GetField("defeatRemaining", BindingFlags.NonPublic | BindingFlags.Instance)!;
        for (int i = 0; i < 180; i++)
        {
            frame.SetValue(engine, engine.FrameCounter + 1);
            int tick = dispatcher.CurrentLogicCounter;
            Assert.Equal((first + i) & 255, tick);
            draws = 0;
            int before = engine.RNG.Value;
            arena.AdvanceDefeat(body);
            rows.Add([i+1, tick, before, engine.RNG.Value, draws, (int)field.GetValue(arena)!,
                      body.MarkedToRemove ? 1 : 0]);
        }
        WriteResearchVisits($"defeat-{first}", rows);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    [InlineData(8)]
    public void ResearchRescueVisits(int busy)
    {
        PrepareEventSpawning();
        PrepareSupport();
        engine.UseOriginalObjectSlots = true;
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8).Pool;
        for (int i = 0; i < busy; i++)
            Assert.True(slots.TryAllocate(5000 + i, out _));
        var armor = new IntroArmorCombat(new RoadAttackerArrival((1887036/256.0, 106052/256.0)))
        {
            Phase = 26, Horizontal = -376, Upward = -1389, Image = 32, ImageTime = 6
        };
        var rescue = new IntroRescueMotion(armor, (1876592/256.0, 106938/256.0), 7203, (.25,.9375));
        var rows = new List<int[]>();
        IntroRescueShot? blast = null;
        for (int age = 1; age <= 300; age++)
        {
            rescue.Advance(armor, p => p.Y >= 448 ? (byte)CollisionData.SOLID : (byte)0, 7459);
            if (rescue.Fired) blast = IntroRescueShot.Launch(rescue);
            rows.Add([age, rescue.Fired ? 1 : 0, blast != null ? 1 : 0, rescue.ShotActive ? 1 : 0,
                      rescue.HitThisUpdate ? 1 : 0, rescue.AllyPhase, rescue.AllyStep, slots.FreeCount,
                      (int)rescue.Shot.X, (int)rescue.Shot.Y]);
            if (age == 201 && busy > 0) slots.Release(5000, Vector.NULL_VECTOR);
        }
        WriteResearchVisits($"rescue-{busy}", rows);
    }
}
"""


def rescue_admission(image, busy):
    from test_x1_bank83_riders import ACTOR, SMALL, WEAPON, actor, fixture, level, updates, visit

    if busy not in (0, 7, 8):
        raise ValueError("Expected zero, seven or eight busy weapon slots")
    rows = fixture("rescue")
    first = rows[0]
    p = level(image, 0)
    armor, ally = ACTOR + 64, ACTOR + 128
    p.put(0x1E4D, 7203, 2)
    p.put(0x1E50, 256, 2)
    p.put(0x1F26, 1)
    for address in (0x0BAA, 0x0BD8, 0x0C16):
        p.put(address, 48)
    actor(p, ACTOR, 0x1A, 7490*256, 320*256)
    actor(p, armor, 0x32, *first[4:6])
    visit(p, 105, armor)
    p.put(ally+4, 64)
    p.put(ally+7, 240)
    p.put(WEAPON+4, 192)
    for offset, value in ((2, 26), (3, 8), (39, 125), (23, 160), (19, 6), (43, 4)):
        p.put(armor+offset, value)
    p.put(armor+26, first[6] & 65535, 2)
    p.put(armor+28, first[7] & 65535, 2)
    for i in range(31):
        p.put(SMALL+32*i, 1)
    for i in range(8-busy, 8):
        p.put(WEAPON+64*i, 1)
    result = []
    for age, row in enumerate(updates(rows)):
        frame, clock = row[:2]
        p.put(0x00A3, 0)
        p.put(0x1F25, 0)
        p.put(0x0BAC, row[10], 3)
        p.put(0x0BAF, row[11], 3)
        if p.byte(WEAPON) and p.byte(WEAPON+10) == 0x1C:
            visit(p, clock, WEAPON, 0x80D439)
        visit(p, clock, armor)
        hit = int(0x83CFE1 in p.trace)
        visit(p, clock, ally)
        if age:
            attempt = int(0x88A744 in p.trace)
            active = int(p.byte(WEAPON) and p.byte(WEAPON+10) == 0x1C)
            result.append([age, attempt, int(0x88A74A in p.trace), active, hit, p.byte(ally+2),
                           p.byte(ally+3), p.byte(ally+59), frame, clock])
        if age == 201 and busy:
            p.put(WEAPON+(8-busy)*64, 0, 2)
        if age == 300:
            break
    return result


def native():
    from test_x2_bank01_actors import pararoid_defeat_samples
    from test_x2_bank01_rocket import rocket_whiten_samples
    x1, x2 = asm.load_game("X1"), asm.load_game("X2")
    data = {f"rescue-{n}": rescue_admission(x1, n) for n in BUSY}
    data.update({f"white-{t}": rocket_whiten_samples(x2, t) for t in WHITE})
    data.update({f"defeat-{t}": pararoid_defeat_samples(x2, t, full_effect_pool=True) for t in DEFEAT})
    return data


def analyze(observed, measured):
    if set(observed) != set(CASES) or set(measured) != set(CASES):
        raise ValueError("Test all three pool sizes, three rocket clocks and two defeat clocks")
    report = {"rescue": [], "white": [], "defeat": []}
    for n in BUSY:
        key = f"rescue-{n}"
        left = visits.require_visits(observed[key], 300, 10)
        right = visits.require_visits(measured[key], 300, 10)
        def summary(rows):
            attempts = [r[0] for r in rows if r[1]]
            return dict(attempts=attempts, launches=[r[0] for r in rows if r[1] and r[2]],
                        hits=[r[0] for r in rows if r[4]], final=rows[-1][5:7],
                        active=sum(r[3] for r in rows), activeAtAttempt=[r[3] for r in rows if r[1]])
        a, b = summary(left), summary(right)
        report["rescue"].append(dict(busy=n, native=a, managed=b,
                                     firstStateDiff=next((l[0] for l, r in zip(left, right, strict=True)
                                                          if l[5:7] != r[5:7]), None)))
    for kind, starts, length, width in (("white", WHITE, 64, 13), ("defeat", DEFEAT, 180, 7)):
        for first in starts:
            key = f"{kind}-{first}"
            old = observed[key]
            new = visits.require_visits(measured[key], length, width)
            if len(old) != length:
                raise ValueError("Missing native clock sample")
            prior = [0x1234, 0x1234]
            changes = {}
            def compare(field, left, right):
                if left != right:
                    changes.setdefault(field, []).append(t)
            for t, (a, b) in enumerate(zip(old, new, strict=True), 1):
                if (a["visit"] != t or a["tick"] != b[1] or a["tick"] != (first+t-1) & 255
                        or [a["before"], b[2]] != prior or a["draws"] < 0 or b[4] < 0):
                    raise ValueError("Unaligned clock or discontinuous seed")
                prior = [a["seed"], b[3]]
                compare("draws", a["draws"], b[4])
                compare("seed", a["seed"], b[3])
                if kind == "white":
                    for col, name in enumerate(("effect", "command", "white", "transfer"), 5):
                        compare(name, a[name], b[col])
                    if a["transfer"] and b[8]:
                        compare("destination", [a[k] for k in ("playerX", "playerY", "cameraX", "cameraY")], b[9:])
                else:
                    compare("remaining", a["remaining"], b[5])
                    compare("retired", 1 - int(bool(a["occupied"])), b[6])
            row = dict(firstTick=first, nativeDraws=sum(r["draws"] for r in old),
                       managedDraws=sum(r[4] for r in new), seeds=prior, differences=changes)
            if kind == "white":
                row.update(nativeEffects=sum(r["effect"] for r in old), managedEffects=sum(r[5] for r in new),
                           nativeCommands=sum(bool(r["command"]) for r in old),
                           managedCommands=sum(bool(r[6]) for r in new))
            report[kind].append(row)
    return report


def originals(observed):
    tables = {}
    tables["rescue.csv"] = visits.table(
        "busy age attempt allocated active hit allyPhase allyStep signal frame clock".split(),
        ([n, *row] for n in BUSY for row in observed[f"rescue-{n}"]))
    for kind, starts, cols in (
        ("white", WHITE, "visit tick before seed draws effect gate command white step transfer playerX playerY cameraX cameraY background"),
        ("defeat", DEFEAT, "visit tick before seed draws drop remaining occupied submit command item subtype itemX itemY")
    ):
        records = []
        for first in starts:
            for row in observed[f"{kind}-{first}"]:
                records.append([first, *(row[k] for k in cols.split()), *row.get("bounds", [])])
        extra = ["minX", "maxX", "minY", "maxY"] if kind == "defeat" else []
        tables[kind+".csv"] = visits.table(["firstTick", *cols.split(), *extra], records)
    return tables


def documents(observed, measured, hashes=None):
    report = analyze(observed, measured)

    def numbers(values):
        return ", ".join(map(str, values)) or "–"

    def first(row, field):
        return row["differences"].get(field, ["–"])[0]

    lines = [
        "# Event timing and resource availability in X1 and X2", "",
        f"Compare {sum(map(len, measured.values())):,} visits in eight independent trials. "
        "Each pair in these tables gives the native result first and the managed result second. "
        "A dash means that no event or difference occurred within the trial.", "",
        "## X1 rescue with a busy weapon pool", "",
        "Start with the recorded armor and player coordinates in [rescue.csv](../x1-intro/rescue.csv). "
        "Hold camera left at 7203. The [native attempt](../native-code/x1/x1-shared-88a708.md) "
        "uses eight weapon slots at `$1228`. Make the last 0, 7 or 8 slots unavailable. "
        "After age 201, release one of the initially busy slots if present. "
        "Advance weapon, armor and ally in order, with the recorded player position each visit.", "",
        "| Busy slots | Attempt ages | Admitted ages | Impact ages | Active visits | First different ally state | Final phase and step |",
        "| ---: | --- | --- | --- | --- | ---: | --- |",
    ]
    for row in report["rescue"]:
        a, b = row["native"], row["managed"]
        fields = [numbers(a[k])+" / "+numbers(b[k]) for k in ("attempts", "launches", "hits")]
        fields.extend([f"{a['active']} / {b['active']}", str(row["firstStateDiff"] or "–"),
                       f"{a['final'][0]},{a['final'][1]} / {b['final'][0]},{b['final'][1]}"])
        lines.append(f"| {row['busy']} | "+" | ".join(fields)+" |")
    lines += [
        "", "The [native log](rescue.csv) counts admission at `$88:A74A`, occupancy of weapon 1C "
        "and an impact at `$83:CFE1`. The C# trial uses `IntroRescueMotion.Advance` with a flat floor at Y=448 "
        "and attempts `IntroRescueShot.Launch` when requested. The fixture keeps the returned reference "
        "and does not tick a separate shot entity. Read admission only at an attempt and subsequent activity "
        "as the controller's shot state. Compare the impact signal before diagnosing the ally's later transition.", "",
        "## X2 Rocket white transition", "",
        "Use the [post-braking entry](../native-code/x2/x2-shared-01cc61.md) in the image. "
        "In C# board, wait, fly for 511 updates and enter Whitening. Start the 64 visits at three "
        "different low-byte clocks with seed `$1234`. On visits 3–64 the native gate `$08:E10B` "
        "tests the logic clock. A multiple of 16 consumes one draw for a command before the two "
        "effect draws on each multiple of four. The [native log](white.csv) records calls, color level, "
        "step, transfer coordinates and background displacement.", "",
        "| First tick | Effects | Commands | Draws | Final seeds | First draw difference | First level difference | First transfer difference | First destination difference |",
        "| ---: | --- | --- | --- | --- | ---: | ---: | ---: | ---: |",
    ]
    for row in report["white"]:
        a, b = row["seeds"]
        lines.append(f"| {row['firstTick']} | {row['nativeEffects']} / {row['managedEffects']} "
                     f"| {row['nativeCommands']} / {row['managedCommands']} "
                     f"| {row['nativeDraws']} / {row['managedDraws']} | {a:04X} / {b:04X} "
                     f"| {first(row, 'draws')} | {first(row, 'white')} | {first(row, 'transfer')} "
                     f"| {first(row, 'destination')} |")
    lines += [
        "", "`OverdriveRocketControl.Advance` supplies the effect and command flags. The fixture follows "
        "the draw order in `OverdriveRocket.cs` using the engine RNG. It does not execute the host effects. "
        "Compare player (6127,96) and camera (5984,0) only on a common transfer. The native transfer occurs "
        "on visit 64. Color levels measure logic, without observing the screen.", "",
        "## X2 Pararoid S-38 defeat", "",
        "Start at (4000,1888) with seed `$1234` and a full small-effect pool. Skip the initial uncounted "
        "call in `PararoidS38Arena.AdvanceDefeat`. Observe 180 counted visits in each trial.", "",
        "| First tick | Draws | Final seeds | First draw difference | First counter difference | First retirement difference |",
        "| ---: | --- | --- | ---: | ---: | ---: |",
    ]
    for row in report["defeat"]:
        a, b = row["seeds"]
        lines.append(f"| {row['firstTick']} | {row['nativeDraws']} / {row['managedDraws']} "
                     f"| {a:04X} / {b:04X} | {first(row, 'draws')} | {first(row, 'remaining')} "
                     f"| {first(row, 'retired')} |")
    lines += [
        "", "The [native defeat log](defeat.csv) includes the three restored arena bounds and the "
        "[final item call](../native-code/x2/x2-shared-01c9b1.md) at `$08:DFF5`. With these seeds an available "
        "slot receives item 04 at (4000,1888). The C# probe creates a live body and an arena without encounter "
        "bounds and observes the real RNG event, counter and removal flag. It does not count item entities, "
        "run the ordinary opening or compare the restored camera limits.", "",
        "## Reproduce the observations", "",
        "Run `python -B tools/parity/native_event_gates.py` with the pinned X1 and X2 images. "
        "Use `--compare-managed` to repeat eight temporary .NET 9 tests and `--write` with it to "
        "replace reviewed observations. The [comparison](comparison.json) includes source hashes and "
        "the visits where each field differs. [Managed rows](managed.csv) start with the case key, "
        "then visit number and the fields below.", "",
        "- `rescue-N` records attempt, returned reference, active controller, impact, phase, step, "
        "free slot count and integer shot X and Y.",
        "- `white-T` records tick, seed before and after, draws, effect, command, white level, transfer, "
        "player X and Y, camera X and Y.",
        "- `defeat-T` records tick, seed before and after, draws, remaining visits and removal flag.", "",
        "These are isolated mechanics. All native inputs come from controlled CPU probes. "
        "No trial establishes whole-scene parity.",
    ]
    docs = visits.pack(["X1", "X2"], FILES, CASES, measured, report, "\n".join(lines), hashes)
    docs.update(originals(observed))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

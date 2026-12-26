"""Compare the two grounded X2 arm stocks and the held direction on the first terminal visit."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x2_bank08_stored_ground import CASES as SEQUENCES, arm_ground_samples


DEST = asm.ROOT / "docs/parity/native-buffer-turn"
FILES = ("XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/PlayerArmFiring.cs",
         "XSharp/Engine/Entities/PlayerBusterCharge.cs", "XSharp/Engine/PlayerX2ArmBuster.cs",
         "XSharp/Engine/Players/SnesBusterChargeControl.cs", "XSharp/Engine/Players/SnesArmFiringControl.cs",
         "XSharp/Engine/Entities/Weapons/X2StoredBuster.cs", "XSharp/Engine/Entities/Weapons/X2PurpleBuster.cs",
         "XSharpShared/Engine/Players/X2/X2ArmBusterControl.cs", "XSharp.Tests/PlayerArmFiringTests.cs",
         "XSharp.Tests/PlayerCaptureTests.cs", "XSharp.Tests/PlayerBusterChargeTests.cs",
         "XSharp.Tests/LadderGapPhysicsTests.cs", "XSharp.Tests/ArmorAirDashTests.cs",
         "tools/parity/test_x2_crab_rematch.py", "tools/parity/test_x2_bank01_pickups.py",
         "tools/parity/test_x2_bank01_buster.py", "tools/parity/test_x2_bank08_stored_ground.py",
         "tools/parity/native_buffer_turn.py")
CASES = ["x2arm-%d-%d-%d" % case for case in SEQUENCES]
COMMON = "t x y facing first second state".split()
FIRST = "firstId firstPose firstX firstY".split()
SECOND = "parts secondPose secondX secondY".split()
MANAGED = [*COMMON, "pending", *FIRST, *SECOND]
NATIVE = [*COMMON, "raw", "step", "flags", "image", "active", "buffered", "readFacing", "emit", *FIRST, *SECOND]
CS_NAME = "X2BufferTurnResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2BufferTurn"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2BufferTurnResearch
{
    [Theory]
    [InlineData(141, 2, 16)]
    [InlineData(201, 2, 15)]
    [InlineData(201, 2, 16)]
    [InlineData(201, 2, 17)]
    [InlineData(201, 16, 16)]
    [InlineData(201, 17, 16)]
    public void ResearchX2BufferTurn(int held, int edge, int turn)
    {
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        using var host = new LadderGapPhysicsTests();
        var engine = BaseEngine.Engine;
        var type = typeof(LadderGapPhysicsTests);
        var player = (LadderGapPhysicsTests.Probe) type.GetMethod("PrepareEquippedX3Arms", hidden)!
            .Invoke(host, ["x2"])!;
        engine.EquipArmor(ArmorParts.Legs, null);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        typeof(Player).GetMethod("ApplyConsolePhysics", hidden)!.Invoke(player, [engine.PlayerPhysics]);
        player.Direction = Direction.RIGHT;
        var tick = player.GetType().GetMethod("Tick", hidden)!;
        var charge = typeof(Player).GetProperty("NativeBusterChargeState", hidden)!;
        var arm = typeof(Player).GetProperty("NativeArmFiringState", hidden)!;
        var rows = new List<int[]>();
        for (int i = 0; i < held; i++)
            tick.Invoke(player, [Keys.SHOT, true]);
        var initial = (SnesBusterChargeControl.State)charge.GetValue(player)!;
        Assert.Equal(held == 141 ? 1 : 2, initial.FirstStored);
        Assert.Equal(initial.FirstStored, initial.SecondStored);
        Assert.True(player.Landed);
        Assert.Equal(128, player.Origin.X.Floor());
        int offset = 943 - player.Origin.Y.Floor();
        for (int t = 0; t <= 44; t++)
        {
            var keys = (t == edge ? Keys.SHOT : Keys.NONE) | (t == turn ? Keys.LEFT : Keys.NONE);
            tick.Invoke(player, [keys, true]);
            var stock = (SnesBusterChargeControl.State)charge.GetValue(player)!;
            var action = (SnesArmFiringControl.State)arm.GetValue(player)!;
            var first = engine.Entities.OfType<X2StoredBuster>().SingleOrDefault();
            var parts = engine.Entities.OfType<X2PurpleBuster>().ToArray();
            var second = parts.SingleOrDefault(p => p.Variant == 0);
            rows.Add([t, player.Origin.X.Floor(), player.Origin.Y.Floor() + offset, player.Direction == Direction.RIGHT ? 64 : 0,
                stock.FirstStored, stock.SecondStored, action.Active ? (action.Second ? 76 : 74) : 0, action.PendingSelector,
                first?.WeaponId ?? 0, first?.PoseIndex ?? 0, first?.Origin.X.Floor() ?? 0,
                first == null ? 0 : first.Origin.Y.Floor() + offset, parts.Length,
                second?.PoseIndex ?? 0, second?.Origin.X.Floor() ?? 0, second == null ? 0 : second.Origin.Y.Floor() + offset]);
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"x2arm-{held}-{edge}-{turn}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def flatten(r):
    """Keep shot properties only at reservation, ahead of independent projectile motion."""
    values = {k: int(r[k]) for k in NATIVE if k in r}
    launches = [s for s in r["slots"] if s[0] in (1, 3)] if r["emit"] == 1 else []
    parts = [s for s in r["slots"] if s[0] == 29] if r["emit"] == 2 else []
    if len(launches) != (r["emit"] == 1) or len(parts) != 3 * (r["emit"] == 2):
        raise ValueError("Unexpected arm parts in CPU reservation")
    values.update(zip(FIRST, launches[0] if launches else (0, 0, 0, 0), strict=True))
    values.update(zip(SECOND, [len(parts), *parts[0][1:]] if parts else (0, 0, 0, 0), strict=True))
    return values


def native():
    return {case: [flatten(r) for r in rows]
            for case, rows in arm_ground_samples(asm.load_game("X2")).items()}


def summarize(rows, held):
    level = 1 if held == 141 else 2
    if [rows[0][k] for k in COMMON] != [0, 128, 943, 64, level, level, 74]:
        raise ValueError("Unexpected release position, stocks or state")
    for r in rows:
        if r["facing"] not in (0, 64) or r["state"] not in (0, 74, 76):
            raise ValueError("Invalid facing or action")
        if r["parts"] not in (0, 3) or r["firstId"] not in (0, 1, 3):
            raise ValueError("Invalid number of parts or weapon identifier")
        if "raw" in r:
            if (r["emit"] not in (0, 1, 2) or (r["emit"] == 1) != bool(r["firstId"])
                    or (r["emit"] == 2) != bool(r["parts"])):
                raise ValueError("Unexpected CPU launch markers")
        elif r["pending"] not in (0, 35):
            raise ValueError("Unexpected managed selector")
    def launch(stock, columns):
        armed = [r["t"] for r in rows if r[columns[0]]]
        if not armed:
            raise ValueError("Missing arm projectile")
        tick = armed[0]
        expected = [tick] if "raw" in rows[0] else list(range(tick, 45))
        if armed != expected or [r[stock] for r in rows] != [level] * tick + [0] * (45 - tick):
            raise ValueError("Unexpected consumption or reservation lifetime")
        return {k: rows[tick][k] for k in ("t", *columns)}
    return dict(first=launch("first", FIRST), second=launch("second", SECOND))


def analyze(samples, observations):
    if set(samples) != set(SEQUENCES) or set(observations) != set(CASES):
        raise ValueError("Expected all six arm sequences")
    result = {}
    for case, key in zip(SEQUENCES, CASES, strict=True):
        held, edge, turn = case
        raw = visits.require_visits(observations[key], 45, len(MANAGED), first=0)
        host = [dict(zip(MANAGED, r, strict=True)) for r in raw]
        cpu = samples[case]
        visits.require_visits([[r[k] for k in NATIVE] for r in cpu], 45, len(NATIVE), first=0)
        for t, r in enumerate(cpu):
            if r["raw"] != ((0x4000 if t == edge else 0) | (0x200 if t == turn else 0)):
                raise ValueError("CPU input differs from scenario")
        native_result = summarize(cpu, held)
        managed_result = summarize(host, held)
        changed = {}
        for a, b in zip(cpu, host, strict=True):
            for field in COMMON[1:]:
                if a[field] != b[field]:
                    changed.setdefault(field, []).append(a["t"])
        for weapon in ("first", "second"):
            a, b = native_result[weapon], managed_result[weapon]
            for field in a:
                if a[field] != b[field]:
                    changed[weapon + "Visit" if field == "t" else field] = sorted({a["t"], b["t"]})
        result[key] = dict(held=held, edge=edge, turn=turn, directionRead=[r["t"] for r in cpu if r["readFacing"]],
                           deferred=[r["t"] for r in host if r["pending"]], cpu=native_result, managed=managed_result,
                           differentVisits=changed)
    return result


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    table = []
    for r in report.values():
        a, b = r["cpu"]["second"], r["managed"]["second"]
        first = min((min(ts) for ts in r["differentVisits"].values()), default="—")
        table.append(f'| {r["held"]} | {r["edge"]} | {r["turn"]} | {a["t"]} | {b["t"]} | '
                     f'{a["secondX"]} | {b["secondX"]} | {first} |')
    text = f"""# X2 turning between grounded arm shots

[ROM notes](../native-code/x2/x2-shared-08a7cf.md) ·
[CPU test](../../../tools/parity/test_x2_bank08_stored_ground.py) ·
[.NET test](../../../tools/parity/native_buffer_turn.py) ·
[Comparison](comparison.json)

Begin facing right at (128,943). Hold Y for the specified visit count,
release on visit 0, press Y again for one visit and press Left for one
visit. No other buttons are held. Coordinates below are integer pixels.

| Hold | Y edge | Left | ROM shot 2 visit | C# visit | ROM shot 2 X | C# X | First difference |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(table)}

## When the direction changes

The first shot leaves at visit 7, at (152,940). At the end of visit 15
the player marker is $95. A new shot edge through visit 16 can still set
the buffer before the first action checks the marker. On that path the
ROM calls $08:B96A from $08:A820 and tests held Left then Right. Left
on visit 16 changes +$69 from 64 to zero. The request for action $4C
follows. No displacement is required. Visit 17 installs selector $23.
The second shot leaves from (104,940) on visit 24.

In the recorded player run, SnesArmFiringControl.Step schedules that same
selector. AdvanceNativeArmFiring returns after applying DeferredMotion
with the existing Direction. The first changed value is facing on visit
16. At the second launch, FireX2StoredArmShot takes the current direction
and places the root at (152,940). Check the buffered ground branch before
changing the gun offsets. The earlier and later Left controls agree.
Delaying the Y edge to visit 17 also agrees. That request follows the idle
transition, uses selector $2F and launches on visit 26.

## Reproduction and limits

- The [CPU samples](native.csv) use X2 USA, stage 12 checkpoint zero
  with 40 neutral visits and arm equipment at $1FD0. Stage selection,
  map preparation, video queue draining and clock assumptions follow
  the [pad fixture](../../../tools/parity/test_x2_crab_rematch.py).
  Track the first projectile and three purple parts on their creation
  visits. CPU launch columns are zero otherwise.
- The [managed samples](managed.csv) use the production X2 profile
  and arm equipment, a flat solid floor and the existing in-memory
  player host. Step player input, animation and physics. Translate Y to
  the release height. Compare subsequent displacement and gun offsets.
  The weapon entities are allocated but receive no independent updates.
  Compare each root only on its creation visit. The columns following
  the case name are `{' '.join(MANAGED)}`.
- State 74 is the first ground action, 76 the second and zero inactive.
  Facing 64 means right. Each visit compares facing, normalized player
  coordinates, both stocks and active action. Compare the two launch
  visits, type of first shot, count of second parts, root poses and root
  origins separately. The pending selector belongs to the controller.
  Enemy hits, shot flight, video, audio and interrupt timing are open.

Run `python -B tools/parity/native_buffer_turn.py` with
`XSHARP_TEST_ROM_X2` configured. Pass `--compare-managed` to run the
.NET 9 test again and add `--write` to refresh the evidence.
"""
    docs = visits.pack(("X2",), FILES, CASES, observations, report, text, hashes)
    docs["native.csv"] = visits.table(["case", *NATIVE], (
        [key, *(r[k] for k in NATIVE)] for key, case in zip(CASES, SEQUENCES, strict=True)
        for r in samples[case]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

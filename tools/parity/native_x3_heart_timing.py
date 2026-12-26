"""Compare X3 Heart Tank acquisition with the BaseEngine screen clock."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x3_life_successors as cpu


DEST = asm.ROOT / "docs/parity/native-x3-heart-timing"
FILES = (
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/PlayerProfiles.cs", "XSharp/Engine/Players/PlayerProfile.cs",
    "XSharp/Engine/FrameAdmission.cs", "XSharp/Engine/Entities/Items/HeartTank.cs",
    "XSharp/Engine/Entities/Items/Item.cs", "XSharp/Engine/Games/GameManager.cs", "XSharp/Engine/PlayerHealth.cs",
    "XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/Sprite.cs",
    "XSharp.Tests/PlayerWeaponSchedulingTests.cs", "XSharp.Tests/X1HeartTankTimingTests.cs",
    "tools/parity/test_x3_bank01_pickups.py", "tools/parity/test_x3_life_successors.py",
    "tools/parity/native_x3_heart_timing.py",
)
CASES = tuple(cpu.HEART_CASES)
CS_NAME = "X3HeartTimingResearch.cs"
FILTER = "FullyQualifiedName~ResearchX3HeartTiming"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3HeartTimingResearch
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    [Fact]
    public void ResearchX3HeartTiming()
    {
        var owner = typeof(PlayerWeaponSchedulingTests);
        var prepare = owner.GetMethod("PrepareScreenClock", Private)!;
        var advance = owner.GetMethod("AdvanceScreenClock", Private)!;
        var begin = typeof(BaseEngine).GetMethod("BeginEntityUpdateFrame", Private)!;
        var start = typeof(BaseEngine).GetMethod("StartHeartTankAcquiring", Private)!;
        foreach (var (key, health, capacity) in new (string, int, int)[] {
            ("heart-partial", 8, 16), ("heart-full", 16, 16), ("heart-last", 30, 30),
            ("heart-odd", 8, 31), ("heart-capped", 8, 32) })
        {
            using var host = new PlayerWeaponSchedulingTests();
            var engine = (BaseEngine)owner.GetField("engine", Private)!.GetValue(host)!;
            typeof(BaseEngine).GetProperty("PlayerProfile")!.SetValue(engine, PlayerProfile.X3);
            engine.HealthCapacity = capacity;
            engine.Player.Health = health;
            prepare.Invoke(host, null);
            Assert.Same(PlayerProfile.X3, engine.PlayerProfile);
            Assert.False(engine.Freezing);
            start.Invoke(engine, null);
            List<int[]> lines = [];
            for (int t = 0; t <= 91; t++)
            {
                if (t > 0)
                {
                    begin.Invoke(engine, null);
                    advance.Invoke(host, null);
                }
                lines.Add([t, (int)engine.Player.Health, (int)engine.HealthCapacity, engine.Freezing ? 1 : 0]);
            }
            string dest = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
            File.WriteAllText(Path.Combine(dest, key + ".json"), JsonSerializer.Serialize(lines));
        }
    }
}
"""

def native():
    return cpu.heart_runs(asm.load_game("X3"))


def _events(name, rows):
    for _, hp, capacity, lock in visits.require_visits(rows, 92, 4, 0):
        if not 1 <= hp <= 127 or not 1 <= capacity <= 255 or lock not in (0, 1):
            raise ValueError("Unexpected life or hold sample")
    if tuple(rows[0][1:3]) != cpu.HEART_CASES[name]:
        raise ValueError("Wrong initial health or capacity")
    return dict(hpChanges=[t for t, hp, _, _ in rows[1:] if hp != rows[t - 1][1]],
                capacityChanges=[t for t, _, cap, _ in rows[1:] if cap != rows[t - 1][2]],
                held=sum(row[3] for row in rows), firstFree=next((t for t, _, _, lock in rows if not lock), None),
                final=list(rows[-1][1:3]))


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Expected five matching case names")
    result = {}
    for key in CASES:
        source, measured = samples[key], observations[key]
        row = dict(native=_events(key, source), managed=_events(key, measured))
        for column, field in enumerate(("hp", "capacity", "hold"), 1):
            delta = [(a[0], a[column], b[column]) for a, b in zip(source, measured) if a[column] != b[column]]
            row[field] = dict(different=len(delta), first=list(delta[0]) if delta else None)
        result[key] = row
    return result


def _events_text(row):
    def times(key):
        return ", ".join(map(str, row[key])) or "none"
    return (f"{times('hpChanges')} | {times('capacityChanges')} | "
            f"{row['firstFree'] if row['firstFree'] is not None else 'held'} | "
            f"{row['final'][0]}/{row['final'][1]}")


def documents(samples, observations, hashes=None):
    results = analyze(samples, observations)
    clocks = []
    collisions = []
    for key, data in results.items():
        hp, cap = cpu.HEART_CASES[key]
        for side, label in (("native", "SNES CPU"), ("managed", "XSharp")):
            clocks.append(f"| {key} | {hp}/{cap} | {label} | {_events_text(data[side])} |")
        delta = []
        for field in ("hp", "capacity", "hold"):
            r = data[field]
            first = str(r["first"][0]) if r["first"] else "none"
            delta.append(f"{r['different']} ({first})")
        collisions.append("| " + key + " | " + " | ".join(delta) + " |")
    message = f"""# X3 Heart Tank acquisition

The stage 01 Heart Tank is compared at the acquisition boundary.
Visit 0 ends the contact pass or the call that starts acquisition.
Each later row samples one item pass or one screen-clock update.
The five inputs provide 460 observations on each side.

| Case | Start HP/max | Side | HP changes | Capacity changes | First free | End HP/max |
| --- | --- | --- | --- | --- | --- | --- |
{chr(10).join(clocks)}

Differences are counts of unequal visits with the first such visit in
parentheses. The hold compares a single native area flag with the engine
freeze flag. It cannot establish whether every actor or input was serviced.

| Case | HP | Capacity | Hold |
| --- | --- | --- | --- |
{chr(10).join(collisions)}

## Interpreting the boundaries

- In the reviewed X3 image, acquisition tests the low seven HP bits and
  commits the ownership mask before testing capacity. Below 32 it waits
  80 visits, then counts down four visits per award. Capacity changes
  before current HP. The area hold is released on the next visit.
  See [the motion and contact controls](../native-code/x3/x3-shared-01e8ed.md)
  and [the acquisition handlers](../native-code/x3/x3-life-cycle.md).
- In the recorded managed path, HeartTank.OnCollecting calls
  StartHeartTankAcquiring. The X3 profile uses Freeze(84), then Freeze(4).
  The initial counter is zero. HandleScreenEffects checks its threshold
  before incrementing and the callback restarts the counter. The second
  callback does not schedule a separate release visit. HeartTankAcquiringStep
  increments current HP before capacity. The full case checks whether
  both points still reach current HP.
- The last ordinary gain starts at 30. Odd capacity and an additional
  unowned item at 32 are explicit stress inputs. The recorded generic
  callback has no 32-point guard. Normal campaign capacity can be derived
  from a count of distinct Heart Tanks in two-point steps. Item.OnStartTouch
  and GameManager.TryCollect can reject previously collected IDs. These
  tests enter after that decision and do not demonstrate a natural ninth
  pickup or odd capacity.

## Reproduce

1. The native test uses stage 01 event 86 at (5856,1096). Drive the
   camera-column loader, run 14 player-free item passes, then supply a
   standing player at (5856,1095). Run the item scheduler through visit
   91. Only the seven observed CX4 attribute bytes read back prior stores.
   No interrupts, chip execution or player motion are simulated.
2. The managed test reuses PlayerWeaponSchedulingTests, sets the X3
   profile and supplies the same current and maximum HP. Call
   StartHeartTankAcquiring once, then BeginEntityUpdateFrame and
   AdvanceScreenClock once per later visit. This isolates the method and
   its callbacks from collision, campaign inventory, scene updates and
   rendering. The initial recording used existing research assemblies
   and a separately compiled .NET 9 test fixture.
3. Set `XSHARP_TEST_ROM_X3` and run
   `python -B tools/parity/native_x3_heart_timing.py`. Add
   `--compare-managed` to execute the .NET fixture. Include `--write`
   only when replacing the recorded result.

CSV rows have no header. Columns are case, visit, HP, capacity and hold
(0 or 1). In comparison.json each first difference gives the visit,
native value and managed value, or null when equal.
"""
    docs = visits.pack(("X3",), FILES, CASES, observations, results, message, hashes)
    docs["native.csv"] = "".join(
        ",".join(map(str, (name, *row))) + "\n" for name in CASES for row in samples[name])
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

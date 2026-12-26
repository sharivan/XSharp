"""Compare X2 charge fields across a held shoulder change and the following release."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x2_bank08_charge_switch import NATIVE, SCENARIOS, selection_samples


DEST = asm.ROOT / "docs/parity/native-charge-switch"
FILES = ("XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/PlayerBusterCharge.cs",
         "XSharp/Engine/Entities/PlayerWeaponChargeSwitch.cs", "XSharp/Engine/Entities/PlayerSpecialWeaponCharge.cs",
         "XSharp/Engine/Entities/PlayerSaber.cs", "XSharp/Engine/Players/SnesBusterChargeControl.cs",
         "XSharp/Engine/Players/X3BusterChargeControl.cs", "XSharp/Engine/PlayerWeapons.cs",
         "XSharp/Engine/PlayerWeaponPolicy.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
         "XSharp.Tests/WeaponChargeSwitchingTests.cs", "XSharp.Tests/PlayerArmFiringTests.cs",
         "XSharp.Tests/PlayerCaptureTests.cs", "XSharp.Tests/PlayerBusterChargeTests.cs",
         "XSharp.Tests/ArmorAirDashTests.cs", "tools/parity/test_x2_bank08_charge_switch.py",
         "tools/parity/native_charge_switch.py")
CASES = ["chargeswitch-%d-%d" % case for case in SCENARIOS]
MANAGED = "t selection counter phase level timer index first second released".split()
CS_NAME = "X2ChargeSwitchResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2ChargeSwitch"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class ChargeSwitchResearch
{
    public static IEnumerable<object[]> Scenarios()
    {
        foreach (int source in new[] { 0, 2, 4 })
            foreach (int count in new[] { 19, 20, 49, 79, 80, 99, 139, 140, 199, 200 })
                if (source == 0 || count is 49 or 99 or 140 or 200)
                    yield return [source, count];
    }

    [Theory]
    [MemberData(nameof(Scenarios))]
    public void ResearchX2ChargeSwitch(int source, int count)
    {
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        using var host = new LadderGapPhysicsTests();
        var shots = new List<bool>();
        var player = (LadderGapPhysicsTests.Probe)typeof(LadderGapPhysicsTests)
            .GetMethod("ChargeSwitchPlayer", hidden)!.Invoke(host, [OriginalGame.X2, (Action<bool>)shots.Add])!;
        var engine = BaseEngine.Engine;
        Assert.True(engine.PreserveChargeOnWeaponSwitch);
        if (source != 0)
            Assert.True(engine.TrySelectWeapon(source == 2 ? "charge-a" : "charge-b"));
        var tick = typeof(LadderGapPhysicsTests).GetMethod("TickOnlyWeaponInput",
            BindingFlags.NonPublic | BindingFlags.Static)!;
        var charge = typeof(Player).GetProperty("NativeBusterChargeState", hidden)!;
        for (int i = 0; i <= count; i++)
            tick.Invoke(null, [player, Keys.SHOT]);
        var rows = new List<int[]>();
        for (int t = 0; t <= 7; t++)
        {
            if (t != 0)
            {
                var buttons = t == 7 ? Keys.NONE : Keys.SHOT;
                if (t == 1)
                    buttons |= source == 0 ? Keys.RWS : source == 4 ? Keys.LWS : Keys.NONE;
                tick.Invoke(null, [player, buttons]);
            }
            var v = (SnesBusterChargeControl.State)charge.GetValue(player)!;
            int selection = engine.SelectedSpecialWeapon?.Id switch
            {
                null => 0, "charge-a" => 2, "charge-b" => 4, _ => -1
            };
            rows.Add([t, selection, v.Counter, v.Phase, v.PaletteLevel, v.PaletteTimer, v.PaletteIndex,
                v.FirstStored, v.SecondStored, shots.Count == 0 ? 0 : shots.Single() ? 2 : 1]);
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"chargeswitch-{source}-{count}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    return selection_samples(asm.load_game("X2"))


def describe(rows):
    for r in rows:
        if r["released"] not in (0, 1, 2) or r["phase"] not in (0, 2, 4, 6, 8, 10):
            raise ValueError("Invalid release classification or phase")
        if any(r[k] not in (0, 1, 2) for k in ("first", "second")):
            raise ValueError("Expected stock bytes from zero to two")
    return dict(selection=rows[1]["selection"], blink=[rows[1][k] for k in ("level", "timer", "index")],
                stock=[rows[1][k] for k in ("first", "second")], released=rows[-1]["released"])


def analyze(samples, observations):
    if set(samples) != set(SCENARIOS) or set(observations) != set(CASES):
        raise ValueError("Missing or unexpected switch case")
    result = {}
    for case, key in zip(SCENARIOS, CASES, strict=True):
        source, count = case
        cpu = samples[case]
        visits.require_visits([[r[k] for k in NATIVE] for r in cpu], 8, len(NATIVE), first=0)
        measured = visits.require_visits(observations[key], 8, len(MANAGED), first=0)
        managed = [dict(zip(MANAGED, row, strict=True)) for row in measured]
        if (cpu[0]["selection"], cpu[0]["counter"]) != case:
            raise ValueError("Wrong native entry fields")
        changes = {}
        for a, b in zip(cpu, managed, strict=True):
            for k in MANAGED:
                if a[k] != b[k]:
                    changes.setdefault(k, []).append(a["t"])
        result[key] = dict(source=source, count=count, cpu=describe(cpu), managed=describe(managed),
                           differentVisits=changes)
    return result


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    table = []
    for r in report.values():
        cpu, managed = r["cpu"], r["managed"]
        def pair(k):
            return " / ".join(",".join(map(str, row[k])) for row in (cpu, managed))
        changes = r["differentVisits"]
        first = next(iter(changes), None)
        diff = f"{first} at {changes[first][0]}" if first else "—"
        release = " / ".join(("none", "regular", "charged")[row["released"]] for row in (cpu, managed))
        table.append(f'| {r["source"]} | {r["count"]} | {pair("blink")} | {pair("stock")} | {release} | {diff} |')
    text = f"""# X2 held charge through weapon selection

[Selection](../native-code/x2/x2-shared-08bf56.md) ·
[Shot admission](../native-code/x2/x2-shared-08c4f0.md) ·
[CPU fixture](../../../tools/parity/test_x2_bank08_charge_switch.py) ·
[.NET fixture](../../../tools/parity/native_charge_switch.py) ·
[Input hashes and differences](comparison.json)

With X2 arms equipped, start with Shot held and change to the first
special. Source 0 presses R from the buster. Source 4 presses L from
the second special. Source 2 stays on the first special with no shoulder
input. Visit 0 records the initial state after arming and the indicated
number of charge increments. The shoulder edge is on visit 1. Continue
holding Shot through visit 6 and release on 7.

Paired columns show X2 USA / historical C#. Blink lists interval,
countdown and next selector in decimal. Stock lists the two marker
bytes. The first difference includes visit 0 when the held special
already differs before the edge.

| Source | Start counter | Blink at 1 | Stock at 1 | Release | First difference |
| ---: | ---: | --- | --- | --- | --- |
{chr(10).join(table)}

## Timing of the change

- With source 0 and counter 49, the initial interval, countdown and next
  selector are 4,1,2. $08:946D handles the switch before $08:BBD1.
  The first stock byte is zero. $08:BF5E calls $08:BD44 and the next
  three stores clear the interval, countdown and second marker. The
  palette timer at $08:BE18 now has no work. The held count still
  advances to 50. In the historical managed run, ChangeWeaponSelection
  retains the timer. It expires in that same update and toggles the
  next selector. The same difference occurs from source 4. Source 2
  at 49 and 99 agrees throughout.
- At counter 79 the switch still clears both fields. The subsequent
  increment to 80 writes 2,2 in the same visit. Comparing only those
  bytes misses the difference in the next selector. At counter 140,
  +$8E is already nonzero. The ROM skips the restore and clear, then
  processes the normal timer. The historical special controller
  clears the stock markers. The selection and release checks below
  separate this internal difference from the delivered shot.
- The selected slot, counter, phase and release class agree in all
  18 cases. With the first special selected, requests 2 and 8 both
  allocate weapon 7 and debit one unit. Request 4 allocates weapon
  16 and debits two. The registered C# callbacks distinguish ordinary
  and charged releases only. They do not validate actor type or cost.

## Reproduction and limits

[CPU visits](native.csv) start the common clock at $08:BBD1 with
held Shot, no fresh shot edge and two owned specials. This isolates
the buildup from weapon-specific repeat behavior. The following
visits enter $08:9428, including selection, charge and admission.
Each visit starts with drained presentation queues. The columns
restore, bind and toggle count calls to $08:BD44, calls to $01:8011
and writes at $08:BE56. Energy is the raw word at $1FBA.

[Managed visits](managed.csv) use the existing ChargeSwitchPlayer
setup with preservation enabled and the two test registrations.
TickOnlyWeaponInput pushes the same button pattern and runs the
production weapon-input handler. Columns are
`{' '.join(MANAGED)}`. In both logs released is 0 for no shot, 1
for regular and 2 for charged. The clock and next selector describe
internal state. This test does not compare rendered colors, audio
output, active projectile switching or a complete stage route.

Run `python -B tools/parity/native_charge_switch.py` with
`XSHARP_TEST_ROM_X2` configured. Add `--compare-managed` for a new
.NET 9 run and `--write` to update the recording.
"""
    docs = visits.pack(("X2",), FILES, CASES, observations, report, text, hashes)
    docs["native.csv"] = visits.table(["case", *NATIVE], (
        [key, *(r[k] for k in NATIVE)] for key, case in zip(CASES, SCENARIOS, strict=True)
        for r in samples[case]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

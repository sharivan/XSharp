"""Compare the X2 Wire Sponge landing timer and all ten guard links."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x2_bank03_wire_order import scheduled_guard_link_samples
from test_x2_bank03_wire import entry_hook_samples, guard_link_samples


DEST = asm.ROOT / "docs/parity/native-wire-handoff"
FILES = ("XSharp.Bosses.X2/Controllers/WireSpongeControl.cs",
         "XSharp.Bosses.X2/Controllers/WireSpongeHook.cs",
         "tools/parity/test_x2_bank03_wire.py", "tools/parity/test_x2_bank03_wire_order.py",
         "tools/parity/native_wire_handoff.py")
CASES = ["wire-entry", "wire-guard", "wire-scheduled"]
FILTER = "FullyQualifiedName~ResearchWireVisits"
CS_NAME = "WireResearch.cs"
FIXTURE = r"""
using System.Text.Json;
using XSharp.Bosses.X2;
using static XSharp.Bosses.X2.WireSpongeControl;
using Hook = XSharp.Bosses.X2.WireSpongeHook;
using Xunit;

namespace XSharp.Tests;

public sealed class WireResearch
{
    private static void Store(string name, List<int[]> rows)
    {
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, "wire-" + name + ".json"), JsonSerializer.Serialize(rows));
    }

    [Fact]
    public void ResearchWireVisitsEntry()
    {
        var rows = new List<int[]>();
        var body = new WireSpongeControl();
        var input = new Input(150);
        body.Advance(input);
        var births = body.Advance(input).Children;
        var hook = new Hook(births[0]);
        var last = new Hook(births[1], false, 0);
        for (int i = 0; i <= 173; i++)
        {
            if (i > 0 && i < 67)
                body.Advance(input);
            if (i == 67)
                body.Advance(input with { Resolve = _ => new(Floor: true, CorrectedY: 159) });
            if (i == 68)
                body.Advance(input with { Marker = true });
            if (i == 94)
                body.Advance(input with { End = hook.LandingEnd });
            if (!hook.Removed)
                hook.Advance(body, 0, 0);
            if (i <= 67)
                last.Advance(body, 0, 0, hook: hook);
            if (i >= 91)
                rows.Add([i-93, (int)hook.State, hook.Timer, hook.X, hook.Y,
                    hook.LandingEnd ? 1 : 0, hook.Visible ? 1 : 0, hook.Removed ? 1 : 0, hook.Script]);
        }
        Store("entry", rows);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ResearchWireVisitsGuard(bool projectileFirst)
    {
        var rows = new List<int[]>();
        var body = new WireSpongeControl();
        var input = new Input(150);
        void Tick(int n)
        {
            for (int i = 0; i < n; i++)
                body.Advance(input);
        }
        Tick(22);
        body.Advance(input with { Resolve = _ => new(Floor: true, CorrectedY: 160) });
        body.Advance(input with { Marker = true });
        body.Advance(input with { End = true });
        Tick(80);
        body.Advance(input with { Marker = true });
        Tick(66);
        var guard = input with { NextRandom = () => 11 };
        body.Advance(guard);
        var hook = new Hook(Assert.Single(body.Advance(guard).Children), body.FacingRight);
        if (projectileFirst)
        {
            // Spin while the owner waits. At the marker the projectile sees GuardCast.
            for (int i = 0; i < 119; i++)
            {
                hook.Advance(body, 0, 0);
                body.Advance(input);
            }
            hook.Advance(body, 0, 0);
        }
        else
        {
            hook.Advance(body, 0, 0);
            Tick(119);
            hook.Advance(body, 0, 0);
        }
        var burst = Assert.Single(body.Advance(input with { Marker = true }).Children);
        var parts = Enumerable.Range(0, 10).Select(i => new Hook(burst, body.FacingRight, i)).ToArray();
        for (int n = 0; n <= (projectileFirst ? 42 : 41); n++)
        {
            if (projectileFirst)
            {
                if (n > 0)
                {
                    hook.Advance(body, 0, 0);
                    body.Advance(input with { LinkSignal = hook.LinkSignal, NextRandom = () => 11 });
                }
            }
            else
            {
                if (n == 41)
                    body.Advance(input with { LinkSignal = hook.LinkSignal });
                hook.Advance(body, 0, 0);
            }
            foreach (var link in parts)
                if (!link.Removed)
                    link.Advance(body, 0, 0, hook: hook);
            rows.Add([n, hook.Removed ? -1 : hook.X, hook.Extension, hook.LinkSignal,
                      .. parts.Select(link => link.Removed ? -1 : link.X)]);
        }
        Store(projectileFirst ? "scheduled" : "guard", rows);
    }
}
"""


def native():
    image = asm.load_game("X2")
    return dict(entry=entry_hook_samples(image), guard=guard_link_samples(image),
                scheduled=scheduled_guard_link_samples(image))


def analyze(samples, observations):
    entry = visits.require_visits(observations[CASES[0]], 83, 9, first=-2)
    guard = visits.require_visits(observations[CASES[1]], 42, 14, first=0)
    if list(samples["entry"]) != list(range(-2, 81)) or list(samples["guard"]) != list(range(42)):
        raise ValueError("Missing event or visit in native traces")
    pairs, lines = [], []
    for n, phase, ticks, x, y, marker, draw, removed, script in entry:
        a = samples["entry"][n]
        if any(v not in (0, 1) for v in (marker, draw, removed)):
            raise ValueError("Invalid landing marker, visibility or removal")
        pairs.append([n, a["timer"], ticks, int(a["draw"]), draw, int(a["removed"]), removed])
        lines.append([n, a["phase"], a["timer"], a["x"], a["y"], int(a["snapped"]),
                      int(a["draw"]), int(a["removed"])])
    entry_result = dict(firstTimerDifference=next((p for p in pairs if p[1] != p[2]), None),
                        visibilityDifferences=[p[0] for p in pairs if p[3] != p[4]],
                        removalDifferences=[p[0] for p in pairs if p[5] != p[6]],
                        positionDifferences=[r[0] for r, a in zip(entry, lines) if r[3:5] != a[3:5]],
                        markerDifferences=[r[0] for r, a in zip(entry, lines) if r[5] != a[5]])
    scheduled = visits.require_visits(observations[CASES[2]], 43, 14, first=0)
    if list(samples["scheduled"]) != list(range(43)):
        raise ValueError("Missing a projectile-first visit")
    isolated, trace = compare_guard(samples["guard"], guard)
    ordered, _ = compare_guard(samples["scheduled"], scheduled)
    return dict(entry=entry_result, scheduled=ordered, **isolated), lines, trace


def compare_guard(samples, guard):
    changes, hook_differences, trace = [], [], []
    for n, x, extent, signal, *links in guard:
        a = samples[n]
        if len(a["links"]) != 10 or any(v < -1 for v in [x, *links]):
            raise ValueError("Expected ten positions or the retirement sentinel")
        actual = [-1 if v is None else v for v in [a["hook"], *a["links"]]]
        cpu = actual[1:]
        row = [n, actual[0], a["extension"], a["signal"], *cpu]
        trace.append(row)
        if row[1:4] != [x, extent, signal]:
            hook_differences.append(n)
        changed = [k for k in range(10) if cpu[k] != links[k]]
        if changed:
            changes.append(dict(visit=n, links=changed, native=cpu, managed=links))
    return dict(hookDifferences=hook_differences, linkChanges=changes,
                linkDifferences=sum(len(c["links"]) for c in changes)), trace


def documents(samples, observations, hashes=None):
    report, entry, guard = analyze(samples, observations)
    scheduled = report["scheduled"]
    _, ordered = compare_guard(samples["scheduled"], observations[CASES[2]])
    diffs = report["entry"]
    t = diffs["firstTimerDifference"]
    note = (f"First timer difference at n={t[0]}. CPU {t[1]}, C# {t[2]}." if t
            else "No timer difference.")
    lines = [
        "# X2 Wire Sponge landing and guard links", "",
        "[Landing](../native-code/x2/x2-shared-049a56.md) · "
        "[Guard](../native-code/x2/x2-shared-03ee4f.md) · "
        "[Controller](../../../XSharp.Bosses.X2/Controllers/WireSpongeHook.cs) · "
        "[Paired results](comparison.json)", "",
        "## Landing", "",
        "Hook admission is visit 0 of the setup. Set the corrected floor to Y=159 on 67 "
        "and give the owner its marker on 68. Hold the owner while the hook advances. "
        "In the table n=0 is visit 93. Consume the landing acknowledgement before n=1 "
        "and leave the owner in its pause. The comparison uses the original hook "
        "instruction order and the same inputs as the controller test.", "",
        note + f" There are {len(diffs['positionDifferences'])} position differences "
        f"and {len(diffs['markerDifferences'])} landing signal differences in 83 samples. "
        "CPU draw means submission to the draw routine. C# reports its Visible field. "
        "Neither proves the final pixel.", "",
        "| n | Y | Timer CPU / C# | Draw CPU / C# | Removed CPU / C# |",
        "| ---: | ---: | --- | --- | --- |",
    ]
    for i in (-2, -1, 0, 1, 18, 19, 20, 21, 78, 79, 80):
        a, b = entry[i+2], observations[CASES[0]][i+2]
        lines.append(f"| {i} | {a[4]} | {a[2]} / {b[2]} | {a[6]} / {b[6]} | {a[7]} / {b[7]} |")
    lines += [
        "", "At `$03:D9E6` the branch to `$03:DA01` returns before the decrement. "
        "The hold lasts 20 subsequent visits. In the measured source, Entry reaches "
        "Hold on the alignment visit itself.", "",
        "## Guard reversal with the hook after the marker", "",
        "Start the owner at (208,160) in Choose with player X=150 and roll 11. "
        "Allow all ten links and no wall collision. Match the native cast marker at "
        "visit 144 to n=0. Update the hook before its links, in index order. "
        "Consume signal 2 before the final hook update. A retired slot is −1.", "",
        f"The hook X, extension and signal differ on {len(report['hookDifferences'])} "
        f"of 42 visits. {report['linkDifferences']} of the 420 link X or retirement "
        f"comparisons differ across {len(report['linkChanges'])} visits.", "",
        "| n | Hook X | Signal | Link 0 CPU / C# | Link 5 CPU / C# | Link 9 CPU / C# |",
        "| ---: | ---: | ---: | --- | --- | --- |",
    ]
    for i in (0, 19, 20, 21, 22, 23, 30, 39, 40, 41):
        a, b = guard[i], observations[CASES[1]][i]
        lines.append(f"| {i} | {a[1]} | {a[3]} | {a[4]} / {b[4]} | "
                     f"{a[9]} / {b[9]} | {a[13]} / {b[13]} |")
    lines += [
        "", "At n=21 all ten native X coordinates advance by seven. "
        "The dispatch table at `$03:EDBA` routes state 6 to `$03:EE60`. "
        "The isolated code at `$03:EE3D` is outside this observed path. "
        "Check GuardLink's wait for the extension to reach each index.",
        "", "## Projectile, owner and then small effects", "",
        "Run [the scheduler](../native-code/x2/x2-shared-04a1be.md) from `$00:CED4`. "
        "The regular projectile scan reaches the hook before the body sees its marker. "
        "The ten link slots receive their first visit later in the same pass. In C# call "
        "the hook first, pass its signal to the body, then update the ten links. Keep "
        "the player at X=150, the body at (208,160), roll 11 and all slots available. "
        "This is a controlled call order, independent of how a live scene schedules the controllers.",
        "",
        "The native hook stays at X=208 on the cast visit. Native visits 1–40 now agree "
        "with visits 0–39 above. On 41 the body consumes signal 2 and releases the last link, "
        "then on 42 the hook retires. Counting from the marker without respecting this "
        "ordering can introduce a one-visit error before a single link reverses.",
        "",
        f"The scheduled comparison has {len(scheduled['hookDifferences'])} differing hook "
        f"rows and {scheduled['linkDifferences']} differing link coordinates or retirements "
        f"of 430. See [the complete sequence](scheduled.csv).", "",
        "| n | Hook X CPU / C# | Signal CPU / C# | Link 0 CPU / C# | Link 5 CPU / C# | Link 9 CPU / C# |",
        "| ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for i in (0, 1, 20, 21, 22, 23, 31, 40, 41, 42):
        a, b = ordered[i], observations[CASES[2]][i]
        lines.append(f"| {i} | " + " | ".join(f"{a[k]} / {b[k]}" for k in (1, 3, 4, 9, 13)) + " |")
    lines += [
        "", "The [entry trace](entry.csv) and [guard trace](guard.csv) use native "
        "state numbers. In [managed.csv](managed.csv) each row begins with the case. "
        "The remaining columns follow the corresponding trace with the managed "
        "enum in place of the native phase and an extra script number for entry.",
        "", "Recheck with `python -B tools/parity/native_wire_handoff.py`. "
        "Add `--compare-managed` to exercise the checkout, and `--write` with "
        "that flag to deliberately replace a measurement.", "",
    ]
    docs = visits.pack(("X2",), FILES, CASES, observations, report, "\n".join(lines), hashes)
    docs["entry.csv"] = visits.table("n phase timer x y marker draw removed".split(), entry)
    docs["guard.csv"] = visits.table(["n", "hookX", "extension", "signal"] +
                                      [f"x{i}" for i in range(10)], guard)
    docs["scheduled.csv"] = visits.table(["n", "hookX", "extension", "signal"] +
                                          [f"x{i}" for i in range(10)], ordered)
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

"""Contrast a one-update Start pulse with the X3 clock and equipment controller in isolation."""
import csv
import json
from pathlib import Path
import sys
from zipfile import ZipFile

import annotated_routines as asm
import linux_x3_pause_staging as original
import native_visit_reports as visits


DEST = asm.ROOT / "docs/parity/native-x3-pause-clock"
OBSERVATION = "docs/parity/native-x3-pause-staging/paired.json"
TABLE = "docs/parity/pause-menus/x3-restore-contexts.csv"
PACKAGE = "XSharp.Assets.X3/Menus/equipment.xmenu"
CS_NAME = "ResearchX3PausePulse.cs"
FILTER = "FullyQualifiedName~ResearchX3PausePulse"
CASES = ("x3_pulse", "x3_blocked", "x3_single")
FILES = (
    "tools/parity/native_x3_pause_clock.py", "tools/parity/linux_x3_pause_staging.py",
    "XSharpShared/Engine/Menus/NativePauseMenuClock.cs",
    "XSharpShared/Engine/Menus/NativePauseMenuContracts.cs",
    "XSharpShared/Engine/Menus/X3PauseMenuController.cs",
    "XSharpShared/Engine/Menus/X3PauseMenuRaster.cs",
    "XSharp/Engine/NativePauseMenu.cs", "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/PauseEquipmentMenu.cs",
    "XSharp.Tests/NativePauseMenuClockTests.cs", "XSharp.Tests/X3PauseMenuTests.cs",
    OBSERVATION, TABLE, PACKAGE,
)

FIXTURE = r"""
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using XSharp.Engine.Menus;
using Xunit;

namespace XSharp.Tests;

public sealed class ResearchX3PausePulse
{
    [Theory]
    [InlineData("x3_pulse", 126)]
    [InlineData("x3_blocked", 126)]
    [InlineData("x3_single", 127)]
    public void OpeningAndReturn(string key, int pulse)
    {
        var timing = NativePauseMenuTiming.X3.WithResourceRestore(59, 142, 205).WithSceneBrightness(15);
        var clock = new NativePauseMenuClock(timing);
        var controller = new X3PauseMenuController();
        var view = new X3PauseMenuView { Health = 22, HealthCapacity = 22 };
        controller.Open(0);
        clock.Open();
        int held = 0, previous = 0, pressed = 0;
        var rows = new List<int[]>();
        for (int f = 80; f <= 255; ++f)
        {
            if (f != 80) clock.Advance();
            var raw = f is >= 80 and <= 82 || f == pulse || f is >= 160 and <= 162 ? 0x1000 : 0;
            bool sample = clock.SamplesMappedInput;
            bool accept = clock.AcceptsMenuInput;
            if (sample)
            {
                previous = held;
                held = raw;
                pressed = held & ~previous;
            }
            bool close = false;
            if (accept)
            {
                var result = controller.Update((ushort)pressed, view, false);
                close = result.Action == NativePauseMenuAction.Close;
                if (close) clock.Close();
            }
            rows.Add([f, raw, sample ? 1 : 0, accept ? 1 : 0, held, previous, pressed, close ? 1 : 0,
                      (int)clock.Phase, clock.Brightness, clock.Snapshot.Frame]);
            if (clock.Phase == NativePauseMenuPhase.Gameplay) break;
        }
        Assert.Equal(NativePauseMenuPhase.Gameplay, clock.Phase);
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!, key+".json"),
                          JsonSerializer.Serialize(rows));
    }
}
"""


COLUMNS = ("frame", "raw", "sample", "accept", "pad", "history", "pressed", "close",
           "phase", "brightness", "phaseFrame")


def timing():
    key = (5, 2, 0)
    with ZipFile(asm.ROOT/PACKAGE) as archive:
        manifest = json.loads(archive.read("manifest.json"))
    if manifest["Game"] != "X3" or manifest["RomSha1"].lower() != asm.REVISIONS["X3"].lower():
        raise ValueError("Unexpected X3 resource package")
    row, = [entry for entry in manifest["RestoreTimings"]
            if tuple(entry[k] for k in ("Stage", "ObjectTile", "BackgroundTile")) == key]
    times = [row[k] for k in ("RestoredAt", "ExitLoadInputAt", "ExitReadyAt")]
    with (asm.ROOT/TABLE).open(encoding="utf-8", newline="") as stream:
        repeats = [list(map(int, r[3:])) for r in list(csv.reader(stream))[1:] if tuple(map(int, r[:3])) == key]
    if repeats != [[1, 59, 60], [2, 59, 60]] or times != [59, 142, 205]:
        raise ValueError("Review the stage-5 timing supplied to the managed test")
    return times


def native():
    timing()
    return original.validate(json.loads((asm.ROOT/OBSERVATION).read_bytes()))


def intervals(numbers):
    spans = []
    for i in numbers:
        if spans and spans[-1][1] == i-1:
            spans[-1][1] = i
        else:
            spans.append([i, i])
    return spans


def analyze(data, managed):
    original.validate(data)
    if set(managed) != set(CASES):
        raise ValueError("Expected three managed trials")
    results = {}
    for key in CASES:
        branch = key.removeprefix("x3_")
        record = data["branches"][branch]
        samples = original.frames(data, branch)
        rows = managed[key]
        visits.require_visits(rows, len(rows), len(COLUMNS), first=80)
        if not rows or rows[-1][8] != 0 or any(r[8] == 0 for r in rows[:-1]):
            raise ValueError("Expected a complete menu transaction")
        trace = {r[0]: dict(zip(COLUMNS, r, strict=True)) for r in rows}
        for f, s in trace.items():
            if (s["raw"] != original.pad(branch, f)*4096 or not 0 <= s["brightness"] <= 15
                    or any(s[name] not in (0, 1) for name in ("sample", "accept", "close"))
                    or s["phase"] not in (0, 1, 2, 3)):
                raise ValueError(f"Unexpected clock input or state at {f}")
        closing, = [f for f, s in trace.items() if s["close"]]
        active = next((f for f, s in trace.items() if s["phase"] == 2), None)
        first = next((f for f, s in trace.items() if s["accept"]), None)
        if first is None or active is None or not trace[closing]["accept"] or not trace[closing]["pressed"]:
            raise ValueError("Missing active interval or close command")
        overlap = range(80, min(max(samples), max(trace))+1)
        native_close = record["close"]
        delta = {field: intervals(f for f in overlap if samples[f][field] != trace[f][field])
                 for field in ("pad", "history", "pressed")}
        delta["brightness"] = intervals(f for f in overlap if (samples[f]["brightness"] & 15) != trace[f]["brightness"])
        delta["accept"] = intervals(f for f in overlap if int(record["firstInput"] <= f <= native_close)
                                    != trace[f]["accept"])
        results[key] = dict(
            original=[record["firstInput"]-1, record["firstInput"], native_close, record["restore"]+1, max(samples)],
            managed=[active, first, closing, next(f for f in trace if f > closing+8 and trace[f]["brightness"]),
                     max(trace)],
            closeDelta=closing-native_close, commonSteps=len(overlap), differences=delta,
            forcedBlank=[f for f in overlap if samples[f]["brightness"] & 0x80],
            keySampleFrames=[f for f in trace if trace[f]["sample"]])
    return results


def describe(reports):
    rows = []
    for key in CASES:
        r = reports[key]
        before = " / ".join(map(str, r["original"]))
        after = " / ".join(map(str, r["managed"]))
        rows.append(f"| {key[3:]} | {before} | {after} | {r['closeDelta']:+d} | {r['commonSteps']} |")
    table = "\n".join(rows)
    return f"""# X3 equipment input at the opening boundary

The [paired observations](../native-x3-pause-staging/README.md) and the
managed test both use Start to open at 80. Stage 05 uses object tile 2,
background tile 0 and brightness 15. The managed fixture checks the
tracked equipment manifest and both rows of the existing
[restore table](../pause-menus/x3-restore-contexts.csv) before reporting.
It supplies `WithResourceRestore(59, 142, 205)` and `WithSceneBrightness(15)`.
Only the normal close runs here. The latter two resource arguments belong
to Escape and have no timing claim in this experiment.

Each sequence gives active phase, first eligible menu input, closing
command, first returning brightness and end of observation. The final
marker is the next RNG change on the SNES and entry into Gameplay on
the managed clock. The two markers are independent.

| Branch | SNES | Managed | Close shift | Common steps |
|---|---|---|---:|---:|
{table}

- **blocked** follows the explicit unavailable-Zero policy of
  `NativePauseMenuTiming.X3`. The two histories, pressed edges, low four
  brightness bits and eligibility agree on all 116 common steps. The
  clock changes to Active at 125. Active frame zero rejects input.
  At 126 both accept Start. The next sampling step is 127. The normal
  close first brightens at 186, then the clock reaches Gameplay at 195.
- **single** leaves the movie's availability unchanged. The managed
  brightness starts rising one step earlier and differs on 117–124.
  Previous mapped input differs only at 117. The clock would admit a
  command on 126, but the raw pulse arrives on 127, so the closing
  commands and both return markers agree.
- **pulse** has exactly the same raw pad sequence as **blocked**.
  The managed policy again accepts 126. On the original page, the
  command misses the first input visit at 127 and close waits for
  the next pulse at 160. The 34-step difference depends on the next
  supplied edge. The fixed loading difference is one step. Avoid
  shifting every X3 menu or encoding a recording-specific offset.

## Evidence and boundary

The temporary .NET test runs `NativePauseMenuClock` and
`X3PauseMenuController.Update` with a full-health view and selection
zero. It applies `Advance` before inspecting `SamplesMappedInput` and
`AcceptsMenuInput` and computes the rising edge from the sampled keys.
This models the ordering in `AdvanceNativePauseInput`. On the Gameplay
return the fixture samples once, as the normal input path would. It
does not run the level, the actual player, a device, video queue, sound,
or a Zero gameplay implementation. The phase boundary is a policy
difference. Full gameplay parity remains open.

[comparison.json](comparison.json) includes inclusive difference intervals
only through the earlier terminal marker. The separate forced-blank list
retains bit 7 of the SNES brightness register. The clock provides only
the four-bit intensity. [managed.csv](managed.csv) is headerless. Columns
are case, {", ".join(COLUMNS)}. Eligibility is observed before the action.
The phase and its local clock follow the action. The companion receipt
contains every change of the selected native fields.

Run `tools/parity/native_x3_pause_clock.py` to check the recorded result,
`--compare-managed` to build a fresh fixture, or `--compare-managed --write`
to refresh the managed documents. Regenerate the native receipt separately
with the private, revision-matched inputs.
"""


def documents(data, managed, hashes=None):
    result = analyze(data, managed)
    return visits.pack(("X3",), FILES, CASES, managed, result, describe(result), hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

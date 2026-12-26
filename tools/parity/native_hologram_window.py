"""Compare X2 hologram and capsule-window timing at the first transfer gate."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x2_bank29_hologram import MESSAGES, capsule_visits, events


DEST = asm.ROOT / "docs/parity/native-hologram-window"
FILES = ("XSharp/Engine/Players/X2ArmorCapsuleHologramControl.cs",
         "XSharp/Engine/Players/X2CapsuleHologramData.g.cs",
         "XSharp/Engine/Players/X3CapsuleDialogueWindowControl.cs",
         "XSharp/Engine/Players/X3CapsuleDialogueTextControl.cs",
         "XSharp/Engine/Entities/HUD/X2CapsuleDialogueHUD.cs",
         "XSharp/Engine/Entities/HUD/X2CapsulePortraitHUD.cs",
         "XSharp/Engine/Entities/Effects/X2ArmorCapsuleHologramEffect.cs",
         "XSharp/Engine/Entities/Objects/ArmorCapsule.X2.cs",
         "tools/parity/native_dialogue_programs.py", "tools/parity/native_probe.py",
         "tools/parity/test_x2_bank29_hologram.py", "tools/parity/native_hologram_window.py")
INPUTS = [(stage, 1) for stage in MESSAGES] + [(1, 221)]
CASES = [f"hologram-{stage}-{busy}-{hold}" for stage, hold in INPUTS for busy in (0, 1)]
COLUMNS = ("stage message request font backup initialize text portrait firstFace lastFace closing "
           "unlock leaveSpeech fade cue restore textDone remove worldDraws faceDraws").split()
CS_NAME = "X2HologramWindowResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2HologramWindow"
FIXTURE = r"""
using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Hologram = XSharp.Engine.Players.X2ArmorCapsuleHologramControl;
using Window = XSharp.Engine.Players.X3CapsuleDialogueWindowControl;
using TextTask = XSharp.Engine.Players.X3CapsuleDialogueTextControl;
using Xunit;

namespace XSharp.Tests;

public sealed class HologramWindowResearch
{
    [Theory]
    [InlineData(1, false, 1)]
    [InlineData(6, false, 1)]
    [InlineData(7, false, 1)]
    [InlineData(8, false, 1)]
    [InlineData(11, false, 1)]
    [InlineData(1, true, 1)]
    [InlineData(6, true, 1)]
    [InlineData(7, true, 1)]
    [InlineData(8, true, 1)]
    [InlineData(11, true, 1)]
    [InlineData(1, false, 221)]
    [InlineData(1, true, 221)]
    public void ResearchX2HologramWindow(int stage, bool busy, int startHeldFrom)
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"));
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        var world = new Hologram(stage);
        Hologram portrait = null;
        Window window = null;
        TextTask text = null;
        int Address(int selector) => 0x130000 + BinaryPrimitives.ReadUInt16LittleEndian(rom.AsSpan(0x13D800 + 2 * selector));
        int message = 0, spawn = 0, font = 0, backup = 0, initialize = 0, start = 0, speaking = 0;
        int portraitFirst = 0, portraitLast = 0, closing = 0, finish = 0, release = 0, fade = 0;
        int cue = 0, restore = 0, last = 0, done = 0, drawn = 0, faces = 0;
        bool printing = false;
        for (int t = 1; t <= 800; t++)
        {
            var signals = new Hologram.Dialogue((text?.Snapshot.Visible ?? 0) != 0, printing,
                text?.Snapshot.Mouth ?? 0, text?.Active == true);
            var w = world.Advance(signals);
            if (w.Draw) drawn++;
            if (w.DialogueMessage is { } id)
            {
                message = id;
                spawn = t;
                window = new Window();
                printing = true;
            }
            if (w.CreatePortrait)
            {
                speaking = t;
                portrait = new Hologram(stage, true);
            }
            if (world.Snapshot.Phase == Hologram.Phase.DematerializeStart) release = t;
            if (w.AudioControlCommand == 0xF5) fade = t;
            if (w.AudioControlCommand == 0xF1 && cue == 0) cue = t;
            if (w.RestorePlayerAndCamera) restore = t;
            if (portrait?.Active == true)
            {
                var step = portrait.Advance(signals);
                if (step.Draw)
                {
                    if (portraitFirst == 0) portraitFirst = t;
                    portraitLast = t;
                    faces++;
                }
            }
            if (window?.Active == true)
            {
                var update = window.Advance(new Window.Input(ResourceBusy: busy && t == spawn,
                    TextRunning: text?.Active == true));
                if (update.RequestFont) font = t;
                if (update.BackupPalette) backup = t;
                if (update.InitializeWindow) initialize = t;
                if (update.BeginText)
                {
                    start = t;
                    int a = Address(message);
                    text = new TextTask(rom.AsSpan(a, Address(message + 1) - a));
                }
                if (window.Snapshot.Phase == Window.Phase.Closing && closing == 0) closing = t;
                if (update.FinishPrinting) { printing = false; finish = t; }
            }
            if (text?.Active == true)
            {
                text.Advance(new TextTask.Input(AdvanceRequested: t >= startHeldFrom,
                    StartHeld: t >= startHeldFrom, Frame: (byte) t));
                if (!text.Active) done = t;
            }
            if (w.Remove) { last = t; break; }
        }
        Assert.NotEqual(0, last);
        int[][] rows = [[stage, message, spawn, font, backup, initialize, start, speaking, portraitFirst,
            portraitLast, closing, finish, release, fade, cue, restore, done, last, drawn, faces]];
        string path = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS"),
            $"hologram-{stage}-{(busy ? 1 : 0)}-{startHeldFrom}.json");
        File.WriteAllText(path, JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    image = asm.load_game("X2")
    return {(stage, hold): [stage, MESSAGES[stage], *events(capsule_visits(image, stage, start_held_from=hold))]
            for stage, hold in INPUTS}


def validate(row, stage):
    if len(row) != len(COLUMNS) or any(type(i) is not int or i <= 0 for i in row):
        raise ValueError("Malformed or absent event")
    if row[:2] != [stage, MESSAGES[stage]]:
        raise ValueError("Stage or message mismatch")
    d = dict(zip(COLUMNS, row))
    if not (d["request"] <= d["font"] < d["backup"] < d["initialize"] < d["text"]
            < d["portrait"] < d["firstFace"] <= d["lastFace"] < d["remove"]
            and d["text"] < d["textDone"] < d["closing"] < d["unlock"] < d["leaveSpeech"]
            < d["fade"] < d["cue"] < d["restore"] < d["remove"]
            and d["worldDraws"] < d["remove"] and d["faceDraws"] <= d["lastFace"] - d["firstFace"] + 1):
        raise ValueError("Out-of-order event or impossible draw count")


def analyze(samples, measured):
    if set(samples) != set(INPUTS) or set(measured) != set(CASES):
        raise ValueError("Unexpected stage or gate scenarios")
    result = {}
    for key in CASES:
        stage, busy, hold = map(int, key.split("-")[1:])
        a = samples[stage, hold]
        if len(measured[key]) != 1:
            raise ValueError("Expected a single event record per trial")
        b = measured[key][0]
        validate(a, stage)
        validate(b, stage)
        changes = {column: y - x for column, x, y in zip(COLUMNS, a, b) if x != y}
        result[key] = dict(stage=stage, startHeldFrom=hold, busyAtRequest=bool(busy),
                           firstDifference=next(iter(changes), None), managedMinusNative=changes)
    return result


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    overview = []
    for (stage, hold), row in samples.items():
        def triple(column):
            i = COLUMNS.index(column)
            values = [row[i], *(measured[f"hologram-{stage}-{busy}-{hold}"][0][i] for busy in (0, 1))]
            return " / ".join(map(str, values))
        overview.append(f'| {stage:02X} | ${row[1]:02X} | {hold} | {triple("font")} | {triple("text")} | '
                        f'{triple("portrait")} | {triple("textDone")} | {triple("restore")} | {triple("remove")} |')
    rows = "\n".join(overview)
    early = sum(r["firstDifference"] == "font" for r in report.values() if not r["busyAtRequest"])
    equal = sum(not r["managedMinusNative"] for r in report.values() if r["busyAtRequest"])
    text = f"""# X2 · Hologram pose transfer and dialogue opening

Count the first initialization of the type-three $5C world actor as
visit one. All five capsule selectors request their small $2A window at
38. The same visit stages two transfers through [$08:C9B8](../native-code/x2/x2-service-08c9b8.md).
The writes at $08:CA01 raise $1F38 from zero to eight and then sixteen.
The small actor sees that nonzero count at $02:E521 and waits. The next
visit starts the font request. An independent BSNESv115+ check in
Moth Stage (reaching the capsule) observed both increments on frame 493
and the font call on 494. The movie observations are recorded separately
in `movie.md`.

## Three timings per cell

Each cell lists CPU / managed with the HUD's default resource input /
managed with that input busy only on 38. Stages and messages are hex.
All clocks use decimal visits. The synthetic input keeps Start held
from the indicated visit through task completion. In the stage 01
recording the word at $0A0E is zero on frames 493–675, $1000 on
676–787 and zero on 788. Only the span through text completion at 758
is compared to the delayed input. No later button state is inferred.

| Stage | Message | Start from | Font | Text task | Portrait request | Task ends | Player restore | World removal |
| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{rows}

In {early} of {len(INPUTS)} default-input trials the first differing
event is the font request. Supplying the observed busy input on the
request visit gives agreement in {equal} of {len(INPUTS)} trials on
the 18 timing and count fields. Clearing $1F38 artificially between
the CPU world and small scans on 38 advances the stage 01 result by one
visit for both input schedules. The delayed Start case holds the same
input transition at 221 across both orderings.

## What runs

- The [native probe](../../../tools/parity/test_x2_bank29_hologram.py)
  runs the original $29:97BF allocation with a controlled parent, then
  $00:CEE4 through the instruction before $00:CF3C each visit. The
  capsule and first small slot are reserved without dispatch. World,
  portrait and window use $0D58, $0D98 and $1838. Presentation queues
  are consumed between visits. The signed window lock and the text
  worker lifetime are separate. The test replays task signals captured
  at the real suspension sites of the [dialogue worker](../native-code/x2/x2-shared-00ea07.md).
  It checks the worker's queue gate before the task starts.
- The [hologram clock](../native-code/x2/x2-shared-29b41f.md) submits
  a visible pose before decrementing its blink counter. Hidden visits
  still process transfers. The [world mouth latch](../native-code/x2/x2-shared-29b4be.md)
  consumes the worker's prior signal even while its slot is idle and
  the window is closing. A later portrait slot starts during the
  request pass and first draws on the next one.
- The .NET 9 fixture uses
  [X2ArmorCapsuleHologramControl](../../../XSharp/Engine/Players/X2ArmorCapsuleHologramControl.cs)
  for the world and portrait, followed by
  [X3CapsuleDialogueWindowControl](../../../XSharp/Engine/Players/X3CapsuleDialogueWindowControl.cs)
  and [X3CapsuleDialogueTextControl](../../../XSharp/Engine/Players/X3CapsuleDialogueTextControl.cs).
  It reads the selected program in memory from the pinned X2 image.
  The [ordinary HUD](../../../XSharp/Engine/Entities/HUD/X2CapsuleDialogueHUD.cs)
  supplies TextRunning and defaults ResourceBusy to false. The delayed
  case changes only that resource input at the opening request.

The fixture controls the order explicitly and does not run the managed
entity scheduler. It excludes other actors' uploads, visual output,
audio output and device timing. For integration, check the pending
resource count before the first $2A action, then follow font, text and
release as separate events. A blanket delay on unrelated windows would
not follow from these samples.

## Reproduce

Run `python -B tools/parity/native_hologram_window.py` with
`XSHARP_TEST_ROM_X2` configured. Add `--compare-managed` for fresh .NET
measurements, then `--write` to refresh the report.

[Native clocks](native.csv) and [managed clocks](managed.csv) use a case
label then `{' '.join(COLUMNS)}`. The native label ends in stage and
Start visit. Managed labels insert a 0 or 1 for the busy input between
them. The first two numeric columns use decimal IDs. The next sixteen
are event visits. The last two count world and portrait submissions.
`request` creates the window, `portrait` requests the child, `closing`
marks the window noticing task termination, `unlock` clears $1F3F bit
seven, and `cue` is the fade command marker. The [difference record](comparison.json)
stores managed minus native for every changed column.
"""
    docs = visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)
    docs["native.csv"] = visits.table(["case", *COLUMNS],
                                      ([f"hologram-{s}-{h}", *samples[s, h]] for s, h in INPUTS))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])

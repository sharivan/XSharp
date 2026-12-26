# X2 · Hologram pose transfer and dialogue opening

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
| 01 | $0D | 1 | 39 / 38 / 39 | 130 / 129 / 130 | 132 / 131 / 132 | 215 / 214 / 215 | 303 / 302 / 303 | 304 / 303 / 304 |
| 06 | $0C | 1 | 39 / 38 / 39 | 130 / 129 / 130 | 132 / 131 / 132 | 268 / 267 / 268 | 356 / 355 / 356 | 357 / 356 / 357 |
| 07 | $0B | 1 | 39 / 38 / 39 | 130 / 129 / 130 | 132 / 131 / 132 | 248 / 247 / 248 | 336 / 335 / 336 | 337 / 336 / 337 |
| 08 | $0E | 1 | 39 / 38 / 39 | 130 / 129 / 130 | 132 / 131 / 132 | 261 / 260 / 261 | 349 / 348 / 349 | 350 / 349 / 350 |
| 0B | $19 | 1 | 39 / 38 / 39 | 130 / 129 / 130 | 132 / 131 / 132 | 206 / 205 / 206 | 294 / 293 / 294 | 295 / 294 / 295 |
| 01 | $0D | 221 | 39 / 38 / 39 | 130 / 129 / 130 | 132 / 131 / 132 | 303 / 302 / 303 | 391 / 390 / 391 | 392 / 391 / 392 |

In 6 of 6 default-input trials the first differing
event is the font request. Supplying the observed busy input on the
request visit gives agreement in 6 of 6 trials on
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
label then `stage message request font backup initialize text portrait firstFace lastFace closing unlock leaveSpeech fade cue restore textDone remove worldDraws faceDraws`. The native label ends in stage and
Start visit. Managed labels insert a 0 or 1 for the busy input between
them. The first two numeric columns use decimal IDs. The next sixteen
are event visits. The last two count world and portrait submissions.
`request` creates the window, `portrait` requests the child, `closing`
marks the window noticing task termination, `unlock` clears $1F3F bit
seven, and `cue` is the fade command marker. The [difference record](comparison.json)
stores managed minus native for every changed column.

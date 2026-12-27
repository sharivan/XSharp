# Importing a suspended X3 pause return

This partial regression covers a normal stage resume with X already initialized.
The X3 USA recording in [the movie manifest](movies.json) named *Frost Shield*
starts in that state. The import uses the initial low WRAM from the supported
BizHawk savestate. Subsequent movie input and comparison data play no part in
choosing or advancing the return.

## Why gameplay waits

The [task scheduler](../native-code/x3/x3-shared-00816e.md) keeps the
descriptor at $30 in state 2. Byte $31 is its remaining delay, $34 is the
saved stack pointer and $36 is the stack boundary. The task scan advances
$09CB even when the worker is sleeping. The ordinary [stage
dispatcher](../native-code/x3/x3-life-cycle.md) checks $1F37 at $00:9C48
before entering $D957. While the menu owns this path, X, the actors, the
gameplay clock $09CC and the gameplay RNG stay put. The existing player
remains available for drawing.

* The [reconstruction worker](../native-code/x3/x3-shared-00cc88.md)
  reaches $00:CCDC after its transfers and yields for sixteen scans.
  Its saved return is $CCDE. With no more lists to decode, the last
  countdown step reaches the [menu close](../native-code/x3/x3-pause-open.md)
  at $00:CB35. The normal close publishes $80 at $1F37 and returns through
  the stage loop. The saved return at the next yield is $998E.
* [Stage restore](../native-code/x3/x3-shared-00a370.md) sets $1F71,
  restores the display lists, clears $1F37 and enters the shared fade at
  $00:9CD5 with X=1 and Y=2. The [brightness loop](../native-code/x3/x3-shared-008669.md)
  stores the updated $B4 and yields at $00:863B, including on saturation.
  Full brightness with saved return $863D still has a stage-loop yield ahead.
* Full brightness with return $998E and $1F71=1 is that last yield.
  The next ordinary update runs gameplay and clears $1F71 at $00:9C5D.
  Neither the active player's spawn nor the READY sequence runs again.

## Independent checks

[The pause timing capture](../pause-menus/x3-base-timing.csv) gives the
closing schedule used by `NativePauseMenuClock`. During this tail the mapped
controller history changes only at the first brightness increase and again
on the first gameplay update. The logical brightness below is the CPU
shadow. Presentation uses the previous update as in the existing openings.

| Initial plus input count | Closing step | $09CB | $09CC | RNG | $B4 | Stand timer |
| --- | --- | --- | --- | --- | --- | --- |
| 0 | 53 | 116 | 25 | 10815 | 0 | 35 |
| 1–2 | 54–55 | 117–118 | 25 | 10815 | 0 | 35 |
| 3 | 56 | 119 | 25 | 10815 | 0 | 35 |
| 4–10 | 57–63 | 120–126 | 25 | 10815 | 2, 4, 6, 8, 10, 12, 14 | 35 |
| 11 | 64 | 127 | 25 | 10815 | 15 | 35 |
| 12 | 65 | 128 | 25 | 10815 | 15 | 35 |
| 13 | Gameplay | 129 | 26 | 32445 | 15 | 34 |

The original idle script stays at $CEC9 through input 46 (timer 1), then
moves to $CECC at 47 (timer 4). A dispatch during each of the twelve
suspended scans would instead advance the image at 35.

`X3MoviePauseReturnTests.cs` exercises the countdown limits, intermediate
calls, both full-brightness yields, counter wrap, input sampling, cancellation
and rejection of unrelated callers. The worker import deliberately excludes
pending resource lists that can add decoder waits. Stage two has its own
brightness target, and the exit-stage route has a separate lifecycle.
These cases remain outside this import. This check does not certify the
full recording, the contents of the video buffers or native menu audio.

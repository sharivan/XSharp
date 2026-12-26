# X2 Sea Canthller searchlight at the viewport edges

[CPU sweep and gate](../native-code/x2/x2-shared-03924f.md) ·
[Managed control](../../../XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerSearchlight.cs) ·
[Probe](../../../tools/parity/native_searchlight_bounds.py)

The command and phase differ in **8 of 20** tests.
The center must satisfy `1 ≤ screenX ≤ 256` and `1 ≤ screenY ≤ 224`
before the CPU samples the player. A center directly on the left or top
camera coordinate is outside. Both positive far boundaries are inside.
Each trial starts from its own copy of the prepared sweep.

| Player | X | Y | CPU aim | Phase CPU / C# | Command CPU / C# | Cue CPU / C# | Heading CPU / C# | Turn CPU / C# |
| --- | ---: | ---: | ---: | --- | --- | --- | --- | --- |
| Right | 0 | 100 | 0 | 2 / 4 | -1 / 64 | 0 / 0 | 223 / 32 | -1 / 2 |
| Right | 1 | 100 | 1 | 4 / 4 | 64 / 64 | 115 / 115 | 32 / 32 | 2 / 2 |
| Right | 256 | 100 | 1 | 4 / 4 | 64 / 64 | 115 / 115 | 32 / 32 | 2 / 2 |
| Right | 257 | 100 | 0 | 2 / 4 | -1 / 64 | 0 / 0 | 223 / 32 | -1 / 2 |
| Right | 100 | 0 | 0 | 2 / 4 | -1 / 64 | 0 / 0 | 223 / 32 | -1 / 2 |
| Right | 100 | 1 | 1 | 4 / 4 | 64 / 64 | 115 / 115 | 32 / 32 | 2 / 2 |
| Right | 100 | 224 | 1 | 4 / 4 | 64 / 64 | 115 / 115 | 32 / 32 | 2 / 2 |
| Right | 100 | 225 | 0 | 2 / 4 | -1 / 64 | 0 / 0 | 223 / 32 | -1 / 2 |
| Right | 1 | 1 | 1 | 4 / 4 | 64 / 64 | 115 / 115 | 32 / 32 | 2 / 2 |
| Right | 256 | 224 | 1 | 4 / 4 | 64 / 64 | 115 / 115 | 32 / 32 | 2 / 2 |
| Left | 0 | 100 | 0 | 2 / 4 | -1 / 64 | 0 / 0 | 32 / 224 | -1 / -2 |
| Left | 1 | 100 | 1 | 4 / 4 | 64 / 64 | 115 / 115 | 224 / 224 | -2 / -2 |
| Left | 256 | 100 | 1 | 4 / 4 | 64 / 64 | 115 / 115 | 224 / 224 | -2 / -2 |
| Left | 257 | 100 | 0 | 2 / 4 | -1 / 64 | 0 / 0 | 32 / 224 | -1 / -2 |
| Left | 100 | 0 | 0 | 2 / 4 | -1 / 64 | 0 / 0 | 32 / 224 | -1 / -2 |
| Left | 100 | 1 | 1 | 4 / 4 | 64 / 64 | 115 / 115 | 224 / 224 | -2 / -2 |
| Left | 100 | 224 | 1 | 4 / 4 | 64 / 64 | 115 / 115 | 224 / 224 | -2 / -2 |
| Left | 100 | 225 | 0 | 2 / 4 | -1 / 64 | 0 / 0 | 32 / 224 | -1 / -2 |
| Left | 1 | 1 | 1 | 4 / 4 | 64 / 64 | 115 / 115 | 224 / 224 | -2 / -2 |
| Left | 256 | 224 | 1 | 4 / 4 | 64 / 64 | 115 / 115 | 224 / 224 | -2 / -2 |

At `$03:924F` the wide pass has already prepared the beam. A failed
`$03:94E6` test takes `BNE` at `$03:9252`. The CPU skips the cue and
the `$03:9596` aim calculation together. On tick zero the reference
controller suppresses the cue outside the rectangle but still requests
`$40` and switches to phase 4. Assert the body command as well as the
cue. A command of −1 in this report means no write or no request.

## Repeat

Set the beam center to (400,400) and subtract the offsets in the table
to obtain the camera origin. For the target at (523,463), sample the
first sweep update after initialization. For (323,463), prepare the
other side by advancing visits 1–191 with the target at (323,379).
Both acquisition trials set the logic clock to zero. These are prepared
controller states. The probes do not place this actor at every coordinate
in a normal stage traversal or test the resulting HDMA image.

Use `python -B tools/parity/native_searchlight_bounds.py` with the pinned
X2 ROM. Add `--compare-managed` for a fresh .NET run. Add `--write` to
that invocation to refresh the [comparison](comparison.json).
The [managed rows](managed.csv) contain scenario, visit, X, Y, phase,
command, cue, heading, turn, draw heading, visible, narrow, hit and
random draw count. The [CPU rows](native.csv) include entry to the
aim routine as an additional control. The visual and collision fields
from C# are context only.

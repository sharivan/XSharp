# X3 Catfish · Requests from the playing stage

The [camera sequence](../../../XSharp.Tests/X3CameraSequenceTests.cs)
starts the muted packaged stage with the same saved load. Every
physical display consumes one input through `AdvanceMovieLogic`.
The stage has no paired capture. Tests compare its task and logic
counters, RNG, camera and three resource selectors at all 2,545
inputs on the two Heart Tank routes and the climb. These include the
eight blocked posts. The independent scheduler still decides when a
second physical input is required.

## Material requests

The package default is provisional. Reading it before opening the
saved state yielded two false loads, group 3 at Heart Tank and group
2 on the climb. Read the resource state after startup and verify the
initial selection against the embedded save. Each later object tile
change requests the new group once. The observed group in the private
camera file is only an assertion.

| Route | Inputs | Group changes | Player visits |
| --- | ---: | --- | ---: |
| Heart Tank | 481 | 2 at 305 | 481 |
| Neons to Heart Tank | 701 | 2 at 433 and 3 at 620 | 701 |
| Climb | 1,363 | 4 at 528 | 1,355 |

## Dialogue

Removing all $2A records before the old startup check left no owner
for the first active descriptor. The
[window projection](p04-x3-capsule-window-task.md) now gets the
slot and message ID from the running capsule HUD. Before the
projection, the test erases that record and the same intermediate
tables and tasks as before. At every visit it compares the projected
window state, slot and lifetime to the live HUD.

The stage controls neither the CPU clock nor its acknowledgements.
The test still supplies measured actor work, the remaining producer
memory and placement links. It uses the original timing files and
keeps the [display check](p04-x3-capsule-window-display.md) separate
from this logic-only pass.
